using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Answers whether what a branch writes (a counter, a reason field, a collection) is observed, and whether it reaches a loud
    /// sink (a throw, console output, a logger at Information or above, or a non-Hidden reported diagnostic).
    /// </summary>
    internal static class SymbolReads
    {

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<ISymbol, List<IdentifierNameSyntax>>> ReferenceCache = new();

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<ISymbol, List<SyntaxNode>>> Reads = new();

        /// <summary>True when <paramref name="symbol"/> is read outside <paramref name="writingStatement"/> or is visible outside the assembly.</summary>
        public static bool IsObserved(Compilation compilation, ISymbol symbol, SyntaxNode writingStatement) =>
            IsVisibleOutside(symbol)
            || ReadsOutside(compilation, symbol, writingStatement).Any();

        /// <summary>Follows <paramref name="symbol"/> outside <paramref name="writingStatement"/> to determine whether it reaches a loud sink.</summary>
        public static LoudSinkOutcome EvaluateLoudSink(Compilation compilation, ISymbol symbol, SyntaxNode writingStatement)
        {
            var walk = new Traversal(compilation);
            var root = new Question(everyPart: false);
            walk.Follow(root, symbol, writingStatement, depth: 0);
            return walk.Answer(root);
        }

        public static LoudSinkOutcome EvaluateExpressionLoudSink(Compilation compilation, SyntaxNode expressionSyntax)
        {
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, expressionSyntax.SyntaxTree);
            if (model.GetOperation(expressionSyntax) is not { } operation)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var walk = new Traversal(compilation);
            var root = new Question(everyPart: false);
            EvaluateOperationSink(walk, root, operation, depth: 0);
            return walk.Answer(root);
        }

        // One question: what a symbol reaches (the best of its reads), what one call of a returning method reaches (the best of what
        // takes its value), or, with EveryPart, what a method's return reaches (the worst of its calls).
        private sealed class Question
        {
            public Question(bool everyPart) => EveryPart = everyPart;

            public bool EveryPart { get; }

            public LoudSinkOutcome Value { get; set; } = LoudSinkOutcome.ProvenSilent;

            // The fewest calls from the start to here.
            public int Depth { get; set; } = int.MaxValue;

            public bool Asked { get; set; }

            // Every call of an EveryPart question is in Parts; until then it has no answer.
            public bool Complete { get; set; }

            // Something this question waits for can still raise it.
            public bool Waits { get; set; }

            public ISymbol? Subject { get; set; }

            public SyntaxNode? Excluded { get; set; }

            public List<Question> Parts { get; } = new();

            public List<Question> Users { get; } = new();
        }

        private sealed class SymbolKeyComparer : IEqualityComparer<(ISymbol Symbol, SyntaxNode? Excluded)>
        {
            public static readonly SymbolKeyComparer Instance = new();

            public bool Equals((ISymbol Symbol, SyntaxNode? Excluded) x, (ISymbol Symbol, SyntaxNode? Excluded) y) =>
                ReferenceEquals(x.Excluded, y.Excluded) && SymbolEqualityComparer.Default.Equals(x.Symbol, y.Symbol);

            public int GetHashCode((ISymbol Symbol, SyntaxNode? Excluded) obj) =>
                unchecked((SymbolEqualityComparer.Default.GetHashCode(obj.Symbol) * 397) ^ RuntimeHelpers.GetHashCode(obj.Excluded));
        }

        // The questions of one start, asked breadth first, so that each is asked once, at its fewest calls from the start. All start at
        // silent and answers only go up, so the result is the least one: it depends on no order of files, reads or calls, and a circle
        // costs each of its questions once.
        private sealed class Traversal
        {
            private readonly Dictionary<(ISymbol Symbol, SyntaxNode? Excluded), Question> _symbols = new(SymbolKeyComparer.Instance);

            private readonly Dictionary<IMethodSymbol, Question> _returns = new(SymbolEqualityComparer.Default);

            private readonly SortedDictionary<int, Queue<Question>> _open = new();

            public Traversal(Compilation compilation) => Compilation = compilation;

            public Compilation Compilation { get; }

            public LoudSinkOutcome Answer(Question root)
            {
                while (root.Value != LoudSinkOutcome.ProvenLoud && _open.Count > 0)
                {
                    var nearest = _open.First();
                    var question = nearest.Value.Dequeue();
                    if (nearest.Value.Count == 0)
                    {
                        _open.Remove(nearest.Key);
                    }

                    if (!question.Asked)
                    {
                        question.Asked = true;
                        if (question.EveryPart)
                        {
                            AskCallers(this, question);
                        }
                        else
                        {
                            AskReads(this, question);
                        }
                    }
                }

                return root.Value;
            }

            // The reads of a symbol outside the statement that writes it.
            public void Follow(Question user, ISymbol symbol, SyntaxNode excluded, int depth)
            {
                var definition = symbol.OriginalDefinition;

                // A statement that holds no read of the symbol excludes nothing: the same question as from any other such statement.
                var within = ReadsOf(Compilation, definition).Any(read => read.SyntaxTree == excluded.SyntaxTree && excluded.Span.Contains(read.Span)) ? excluded : null;
                if (!_symbols.TryGetValue((definition, within), out var question))
                {
                    question = new Question(everyPart: false) { Subject = definition, Excluded = within };
                    _symbols.Add((definition, within), question);
                }

                Open(question, depth);
                Join(user, question);
            }

            // Where the value a method returns goes: every call must record it.
            public void FollowReturn(Question user, IMethodSymbol method, int depth)
            {
                if (!_returns.TryGetValue(method, out var question))
                {
                    question = new Question(everyPart: true) { Subject = method };
                    _returns.Add(method, question);
                }

                Open(question, depth);
                Join(user, question);
            }

            public void Join(Question user, Question part)
            {
                user.Waits = true;
                part.Users.Add(user);
                if (user.EveryPart)
                {
                    user.Parts.Add(part);
                }
                else
                {
                    Raise(user, part.Value);
                }
            }

            public void Raise(Question question, LoudSinkOutcome outcome)
            {
                var raised = new Stack<(Question Question, LoudSinkOutcome Outcome)>();
                raised.Push((question, outcome));
                while (raised.Count > 0)
                {
                    var (target, offered) = raised.Pop();
                    if (Compare(offered, target.Value) > 0)
                    {
                        target.Value = offered;
                        foreach (var user in target.Users)
                        {
                            if (!user.EveryPart)
                            {
                                raised.Push((user, offered));
                            }
                            else if (user.Complete)
                            {
                                raised.Push((user, Least(user.Parts)));
                            }
                        }
                    }
                }
            }

            private void Open(Question question, int depth)
            {
                if (!question.Asked && depth < question.Depth)
                {
                    question.Depth = depth;
                    if (!_open.TryGetValue(depth, out var queue))
                    {
                        queue = new Queue<Question>();
                        _open.Add(depth, queue);
                    }

                    queue.Enqueue(question);
                }
            }
        }

        private static LoudSinkOutcome Least(List<Question> parts) => parts.Select(part => part.Value).Aggregate(Min);

        // An out or ref parameter reaches the caller; a field or property does when it and every type around it is public or protected.
        internal static bool IsVisibleOutside(ISymbol symbol) =>
            symbol is IParameterSymbol { RefKind: RefKind.Out or RefKind.Ref }
            || (symbol is IFieldSymbol or IPropertySymbol && IsExposed(symbol));

        /// <summary>True when the symbol and every type around it is public or protected.</summary>
        internal static bool IsExposed(ISymbol? symbol) =>
            symbol is null or INamespaceSymbol
            || (symbol.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal && IsExposed(symbol.ContainingType));

        internal static IEnumerable<SyntaxNode> ReadsOutside(Compilation compilation, ISymbol symbol, SyntaxNode excluded) =>
            ReadsOf(compilation, symbol).Where(read => !(read.SyntaxTree == excluded.SyntaxTree && excluded.Span.Contains(read.Span)));

        private static void AskReads(Traversal walk, Question question)
        {
            if (question.Depth > AnalysisLimits.Current.CrossMethodDepth)
            {
                walk.Raise(question, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.HopCap));
                return;
            }

            var definition = question.Subject!;
            var reads = question.Excluded is { } excluded ? ReadsOutside(walk.Compilation, definition, excluded) : ReadsOf(walk.Compilation, definition);
            foreach (var read in reads)
            {
                if (question.Value == LoudSinkOutcome.ProvenLoud)
                {
                    return;
                }

                EvaluateReadSyntax(walk, question, read, question.Depth);
            }

            if (definition is IParameterSymbol parameter
                && (parameter.RefKind is RefKind.Out or RefKind.Ref || parameter.Type.IsReferenceType))
            {
                FollowCallerArgumentsOfParameter(walk, question, parameter, question.Depth);
            }
        }

        private static void FollowCallerArgumentsOfParameter(
            Traversal walk,
            Question into,
            IParameterSymbol parameter,
            int depth)
        {
            if (parameter.ContainingSymbol is not IMethodSymbol method)
            {
                return;
            }

            foreach (var callSyntax in CallSitesOf(walk.Compilation, method))
            {
                var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(walk.Compilation, callSyntax.SyntaxTree);
                if (model.GetOperation(callSyntax) is not IInvocationOperation invocation)
                {
                    continue;
                }

                var matching = invocation.Arguments.FirstOrDefault(arg => SymbolEqualityComparer.Default.Equals(arg.Parameter?.OriginalDefinition, parameter));
                if (matching is not null && ExtractArgumentSymbol(matching.Value) is { } callerSymbol)
                {
                    walk.Follow(into, callerSymbol, callSyntax, depth + 1);
                }
            }
        }

        private static ISymbol? ExtractArgumentSymbol(IOperation value)
        {
            var stripped = ValidityTests.StripConversions(value) ?? value;
            if (stripped is IDeclarationExpressionOperation declaration)
            {
                stripped = ValidityTests.StripConversions(declaration.Expression) ?? declaration.Expression;
            }

            return stripped switch
            {
                ILocalReferenceOperation local => local.Local,
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation property => property.Property,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => null,
            };
        }

        private static void EvaluateReadSyntax(
            Traversal walk,
            Question into,
            SyntaxNode readSyntax,
            int depth)
        {
            var operationNode = readSyntax.Parent is MemberAccessExpressionSyntax access && access.Name == readSyntax
                ? access
                : readSyntax;
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(walk.Compilation, operationNode.SyntaxTree);
            if (model.GetOperation(operationNode) is { } operation)
            {
                EvaluateOperationSink(walk, into, operation, depth);
            }
        }

        private static void EvaluateOperationSink(
            Traversal walk,
            Question into,
            IOperation start,
            int depth)
        {
            var top = ClimbValueChain(start);
            switch (top.Parent)
            {
                case IThrowOperation:
                    walk.Raise(into, LoudSinkOutcome.ProvenLoud);
                    break;
                case IArgumentOperation argument:
                    EvaluateArgumentSink(walk, into, argument, depth);
                    break;
                case IConditionalOperation conditional when ReferenceEquals(conditional.Condition, top):
                    EvaluateConditionalSink(walk, into, conditional, depth);
                    break;
                case ISwitchOperation switchOp when ReferenceEquals(switchOp.Value, top):
                    EvaluateSwitchSink(walk, into, switchOp, depth);
                    break;
                case IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator }:
                    walk.Follow(into, declarator.Symbol, declarator.Syntax, depth + 1);
                    break;
                case IVariableDeclaratorOperation declarator:
                    walk.Follow(into, declarator.Symbol, declarator.Syntax, depth + 1);
                    break;
                case IAssignmentOperation assignment when ReferenceEquals(assignment.Value, top):
                    FollowAssignedTargets(walk, into, assignment, depth);
                    break;
                case IFieldInitializerOperation fieldInit:
                    FollowAll(walk, into, fieldInit.InitializedFields, fieldInit.Syntax, depth);
                    break;
                case IPropertyInitializerOperation propInit:
                    FollowAll(walk, into, propInit.InitializedProperties, propInit.Syntax, depth);
                    break;
                case IReturnOperation { Kind: OperationKind.Return }:
                    EvaluateEnclosingMemberReturn(walk, into, top.Syntax, depth);
                    break;
                default:
                    EvaluatePossibleExpressionBody(walk, into, top.Syntax, depth);
                    break;
            }
        }

        private static IOperation ClimbValueChain(IOperation start)
        {
            var current = start;
            while (current.Parent is { } parent && ContinuesValueChain(current, parent))
            {
                current = parent;
            }

            return current;
        }

        private static bool ContinuesValueChain(IOperation current, IOperation parent) =>
            parent switch
            {
                IConversionOperation or IParenthesizedOperation or IUnaryOperation or IBinaryOperation => true,
                IInterpolatedStringContentOperation or IInterpolationOperation or IInterpolatedStringOperation => true,
                ICoalesceOperation or IAwaitOperation => true,
                IConditionalOperation conditional => !ReferenceEquals(conditional.Condition, current),
                IMemberReferenceOperation member => ReferenceEquals(member.Instance, current),
                IArrayElementReferenceOperation element => ReferenceEquals(element.ArrayReference, current),
                IArgumentOperation { Parent: IInvocationOperation transform } => IsValueTransformCall(transform),
                IInvocationOperation call when ReferenceEquals(call.Instance, current) => IsValueQueryOnReceiver(call),
                IInvocationOperation transformCall => IsValueTransformCall(transformCall),
                _ => false,
            };

        private static bool IsValueQueryOnReceiver(IInvocationOperation call) =>
            !call.TargetMethod.ReturnsVoid
            && call.Parent is not IExpressionStatementOperation
            && !CollectionStores.IsStore(call);

        private static bool IsValueTransformCall(IInvocationOperation call)
        {
            if (call.TargetMethod.ReturnsVoid || call.Parent is IExpressionStatementOperation)
            {
                return false;
            }

            var owner = call.TargetMethod.ContainingType;
            if ((WellKnown.IsSdkType(call, owner, "System.Threading.Interlocked") || WellKnown.IsSdkType(call, owner, "System.Threading.Volatile"))
                && string.Equals(call.TargetMethod.Name, "Read", StringComparison.Ordinal))
            {
                return true;
            }

            return call.TargetMethod.ContainingType?.SpecialType == SpecialType.System_String
                && call.TargetMethod.Name is "Join" or "Concat" or "Format" or "Create";
        }

        private static void EvaluateArgumentSink(
            Traversal walk,
            Question into,
            IArgumentOperation argument,
            int depth)
        {
            if (argument.Parent is IObjectCreationOperation creation)
            {
                EvaluateCreationArgument(walk, into, argument, creation.Syntax, depth);
                return;
            }

            if (argument.Parent is not IInvocationOperation call)
            {
                return;
            }

            if (SiteColumnRules.IsThrowing(walk.Compilation, call)
                || SiteColumnRules.IsLogging(walk.Compilation, call)
                || SiteColumnRules.IsDiagnosticReport(walk.Compilation, call))
            {
                walk.Raise(into, LoudSinkOutcome.ProvenLoud);
                return;
            }

            if (CollectionStores.IsStore(walk.Compilation, call.TargetMethod)
                && SiteColumnRules.SymbolOfCollection(call.Instance) is { } collectionSymbol)
            {
                walk.Follow(into, collectionSymbol, call.Syntax, depth + 1);
                return;
            }

            EvaluateForwardedCallArgument(walk, into, call, argument, depth);
        }

        private static void EvaluateCreationArgument(
            Traversal walk,
            Question into,
            IArgumentOperation argument,
            SyntaxNode creationSyntax,
            int depth)
        {
            if (argument.Parameter is not { } parameter)
            {
                return;
            }

            var stored = ResultReason.StoredMembersOfParameter(walk.Compilation, parameter.OriginalDefinition);
            if (!stored.IsEmpty)
            {
                FollowAll(walk, into, stored.Members, creationSyntax, depth);
            }

            if (stored.Unknown)
            {
                walk.Raise(into, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, Kind: UnprovenKind.Reason));
            }
        }

        private static void EvaluateForwardedCallArgument(
            Traversal walk,
            Question into,
            IInvocationOperation call,
            IArgumentOperation argument,
            int depth)
        {
            if (argument.Parameter is { } parameter)
            {
                var stored = ResultReason.StoredMembersOfParameter(walk.Compilation, parameter.OriginalDefinition);
                if (!stored.IsEmpty)
                {
                    FollowAll(walk, into, stored.Members, call.Syntax, depth);
                }

                if (SiteColumnRules.CanInspectHelperBody(walk.Compilation, call.TargetMethod, out _))
                {
                    walk.Follow(into, parameter.OriginalDefinition, call.Syntax, depth + 1);
                    return;
                }
            }

            // A callee UGG can't read is opaque: whether it reports what it is given is unknown, whichever library it is in.
            walk.Raise(into, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, call.TargetMethod));
        }

        private static void EvaluateConditionalSink(
            Traversal walk,
            Question into,
            IConditionalOperation conditional,
            int depth)
        {
            EvaluateBranchSink(walk, into, conditional.WhenTrue, depth);
            if (conditional.WhenFalse is { } whenFalse)
            {
                EvaluateBranchSink(walk, into, whenFalse, depth);
            }
        }

        private static void EvaluateSwitchSink(
            Traversal walk,
            Question into,
            ISwitchOperation switchOperation,
            int depth)
        {
            foreach (var section in switchOperation.Cases)
            {
                foreach (var statement in section.Body)
                {
                    EvaluateBranchSink(walk, into, statement, depth);
                }
            }
        }

        private static void EvaluateBranchSink(
            Traversal walk,
            Question into,
            IOperation branch,
            int depth)
        {
            var nodes = SiteColumnRules.Nodes(branch).ToList();
            if (nodes.Any(node => SiteColumnRules.IsThrowing(walk.Compilation, node))
                || nodes.OfType<IInvocationOperation>().Any(call => SiteColumnRules.IsLogging(walk.Compilation, call) || SiteColumnRules.IsDiagnosticReport(walk.Compilation, call)))
            {
                walk.Raise(into, LoudSinkOutcome.ProvenLoud);
                return;
            }

            foreach (var node in nodes)
            {
                if (WrittenBranchSymbol(node) is { } target)
                {
                    walk.Follow(into, target, branch.Syntax, depth + 1);
                }
            }
        }

        private static ISymbol? WrittenBranchSymbol(IOperation node) =>
            node switch
            {
                IAssignmentOperation assignment => ExtractArgumentSymbol(assignment.Target),
                IIncrementOrDecrementOperation increment => ExtractArgumentSymbol(increment.Target),
                _ => null,
            };

        private static void FollowAssignedTargets(
            Traversal walk,
            Question into,
            IAssignmentOperation assignment,
            int depth)
        {
            if (ExtractArgumentSymbol(assignment.Target) is { } single)
            {
                walk.Follow(into, single, assignment.Syntax, depth + 1);
                return;
            }

            var targets = assignment.Target.DescendantsAndSelf()
                .Select(ExtractArgumentSymbol)
                .OfType<ISymbol>()
                .Distinct(SymbolEqualityComparer.Default)
                .ToList();
            FollowAll(walk, into, targets, assignment.Syntax, depth);
        }

        private static void FollowAll(
            Traversal walk,
            Question into,
            IEnumerable<ISymbol> symbols,
            SyntaxNode excluded,
            int depth)
        {
            foreach (var target in symbols)
            {
                walk.Follow(into, target, excluded, depth + 1);
            }
        }

        private static void EvaluatePossibleExpressionBody(
            Traversal walk,
            Question into,
            SyntaxNode syntax,
            int depth)
        {
            if (syntax.Parent is ArrowExpressionClauseSyntax)
            {
                EvaluateEnclosingMemberReturn(walk, into, syntax, depth);
            }
        }

        private static void EvaluateEnclosingMemberReturn(
            Traversal walk,
            Question into,
            SyntaxNode syntax,
            int depth)
        {
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(walk.Compilation, syntax.SyntaxTree);
            var enclosing = model.GetEnclosingSymbol(syntax.SpanStart);
            if (enclosing is IPropertySymbol property)
            {
                walk.Follow(into, property, syntax, depth + 1);
            }
            else if (enclosing is IMethodSymbol { AssociatedSymbol: IPropertySymbol associatedProperty })
            {
                walk.Follow(into, associatedProperty, syntax, depth + 1);
            }
            else if (enclosing is IMethodSymbol method)
            {
                walk.FollowReturn(into, method.OriginalDefinition, depth);
            }
        }

        // One part for each call, each the best of what takes the value there; the method's answer is the worst of them.
        private static void AskCallers(Traversal walk, Question question)
        {
            foreach (var call in CallSitesOf(walk.Compilation, (IMethodSymbol)question.Subject!))
            {
                var part = new Question(everyPart: false);
                var callModel = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(walk.Compilation, call.SyntaxTree);
                if (callModel.GetOperation(call) is { } callOp)
                {
                    EvaluateOperationSink(walk, part, callOp, question.Depth + 1);
                }

                // A call that drops the value and waits for nothing settles it: the answer stays silent.
                if (!part.Waits && part.Value == LoudSinkOutcome.ProvenSilent)
                {
                    return;
                }

                walk.Join(question, part);
            }

            if (question.Parts.Count > 0)
            {
                question.Complete = true;
                walk.Raise(question, Least(question.Parts));
            }
        }

        internal static List<InvocationExpressionSyntax> CallSitesOf(Compilation compilation, IMethodSymbol method) =>
            ReferencesTo(compilation, method)
                .Select(CallOf)
                .OfType<InvocationExpressionSyntax>()
                .ToList();

        private static InvocationExpressionSyntax? CallOf(IdentifierNameSyntax name)
        {
            SyntaxNode callee = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
            return callee.Parent is InvocationExpressionSyntax call && call.Expression == callee ? call : null;
        }

        internal static LoudSinkOutcome Max(LoudSinkOutcome left, LoudSinkOutcome right) =>
            Compare(right, left) > 0 ? right : left;

        internal static LoudSinkOutcome Min(LoudSinkOutcome left, LoudSinkOutcome right) =>
            Compare(right, left) < 0 ? right : left;

        // By level. Two unproven answers are told apart too, so that which one a message gives doesn't depend on which was found first.
        private static int Compare(LoudSinkOutcome left, LoudSinkOutcome right)
        {
            var order = left.Level.CompareTo(right.Level);
            if (order != 0 || left.Level != LoudLevel.Unproven)
            {
                return order;
            }

            order = Nullable.Compare(right.Reason, left.Reason);
            if (order != 0)
            {
                return order;
            }

            order = string.CompareOrdinal(left.Callee?.ToDisplayString(), right.Callee?.ToDisplayString());
            return order != 0 ? order : Nullable.Compare(left.Kind, right.Kind);
        }

        private static List<SyntaxNode> ReadsOf(Compilation compilation, ISymbol symbol)
        {
            var cache = Reads.GetValue(compilation, _ => new ConcurrentDictionary<ISymbol, List<SyntaxNode>>(SymbolEqualityComparer.Default));
            return cache.GetOrAdd(symbol, key => FindReads(compilation, key));
        }

        private static List<SyntaxNode> FindReads(Compilation compilation, ISymbol symbol) =>
            ReferencesTo(compilation, symbol).Where(name => !IsOnlyWritten(compilation, name)).Cast<SyntaxNode>().ToList();

        /// <summary>Every simple name in the compilation that refers to <paramref name="symbol"/>, written or read.</summary>
        internal static List<IdentifierNameSyntax> ReferencesTo(Compilation compilation, ISymbol symbol)
        {
            var cache = ReferenceCache.GetValue(compilation, _ => new ConcurrentDictionary<ISymbol, List<IdentifierNameSyntax>>(SymbolEqualityComparer.Default));
            return cache.GetOrAdd(symbol.OriginalDefinition, key => ComputeReferencesTo(compilation, key));
        }

        private static List<IdentifierNameSyntax> ComputeReferencesTo(Compilation compilation, ISymbol definition)
        {
            if (ScopedSearchRoots(compilation, definition) is { } scopedRoots)
            {
                return FindReferencesInRoots(compilation, definition, scopedRoots);
            }

            var index = ProgramIndex.Of(compilation).Names;
            var references = new List<IdentifierNameSyntax>();
            if (!index.TryGetValue(definition.Name, out var candidates))
            {
                return references;
            }

            foreach (var name in candidates)
            {
                var referenced = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, name.SyntaxTree).GetSymbolInfo(name).Symbol;
                if (SymbolEqualityComparer.Default.Equals(referenced?.OriginalDefinition, definition))
                {
                    references.Add(name);
                }
            }

            return references;
        }

        private static List<SyntaxNode>? ScopedSearchRoots(Compilation compilation, ISymbol definition)
        {
            ImmutableArray<SyntaxReference> decls;
            if (definition is ILocalSymbol or IParameterSymbol)
            {
                decls = definition.ContainingSymbol?.DeclaringSyntaxReferences ?? ImmutableArray<SyntaxReference>.Empty;
            }
            else if (definition.DeclaredAccessibility == Accessibility.Private && definition.ContainingType is { } owner)
            {
                decls = owner.DeclaringSyntaxReferences;
            }
            else
            {
                return null;
            }

            if (decls.IsEmpty)
            {
                return null;
            }

            var roots = new List<SyntaxNode>(decls.Length);
            foreach (var decl in decls)
            {
                var syntax = decl.GetSyntax();
                if (!compilation.ContainsSyntaxTree(syntax.SyntaxTree))
                {
                    return null;
                }

                roots.Add(syntax);
            }

            return roots;
        }

        private static List<IdentifierNameSyntax> FindReferencesInRoots(Compilation compilation, ISymbol definition, List<SyntaxNode> roots)
        {
            string targetName = definition.Name;
            ProgramIndex index = ProgramIndex.Of(compilation);
            var references = new List<IdentifierNameSyntax>();
            foreach (SyntaxNode root in roots)
            {
                IReadOnlyList<IdentifierNameSyntax> candidates = index.NamesInTree(root.SyntaxTree, targetName);
                if (candidates.Count > 0)
                {
                    SemanticModel model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, root.SyntaxTree);
                    Microsoft.CodeAnalysis.Text.TextSpan rootSpan = root.Span;
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        IdentifierNameSyntax name = candidates[i];
                        if (rootSpan.Contains(name.Span)
                            && IsStrictDescendant(name, root)
                            && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, definition))
                        {
                            references.Add(name);
                        }
                    }
                }
            }

            return references;
        }

        private static bool IsStrictDescendant(SyntaxNode node, SyntaxNode ancestor)
        {
            for (SyntaxNode? current = node.Parent; current is not null; current = current.Parent)
            {
                if (ReferenceEquals(current, ancestor))
                {
                    return true;
                }
            }

            return false;
        }

        // A use that only writes the symbol (the assigned target, a counted operand, an out argument, a discarded Interlocked
        // mutation) or feeds it (the receiver of Add, Enqueue or Push) is not a read.
        private static bool IsOnlyWritten(Compilation compilation, IdentifierNameSyntax name)
        {
            SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
            return node.Parent switch
            {
                AssignmentExpressionSyntax assignment => assignment.Left == node,
                PrefixUnaryExpressionSyntax prefix => prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression),
                PostfixUnaryExpressionSyntax postfix => postfix.IsKind(SyntaxKind.PostIncrementExpression) || postfix.IsKind(SyntaxKind.PostDecrementExpression),
                ArgumentSyntax argument => argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword) || IsDiscardedInterlockedMutation(compilation, argument),
                MemberAccessExpressionSyntax receiver => receiver.Expression == node
                    && UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, receiver.SyntaxTree).GetSymbolInfo(receiver).Symbol is IMethodSymbol stores
                    && CollectionStores.IsStore(compilation, stores),
                null => false,
                SyntaxNode => false,
            };
        }

        private static bool IsDiscardedInterlockedMutation(Compilation compilation, ArgumentSyntax argument) =>
            argument.RefKindKeyword.IsKind(SyntaxKind.RefKeyword)
            && argument.Parent is ArgumentListSyntax list
            && list.Arguments.Count > 0
            && list.Arguments[0] == argument
            && list.Parent is InvocationExpressionSyntax { Parent: ExpressionStatementSyntax, Expression: MemberAccessExpressionSyntax member }
            && UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, member.SyntaxTree).GetSymbolInfo(member).Symbol is IMethodSymbol mutation
                && WellKnown.IsSdkType(compilation, mutation.ContainingType, "System.Threading.Interlocked")
                && mutation.Name is "Increment" or "Decrement" or "Add" or "Exchange" or "CompareExchange";
    }
}
