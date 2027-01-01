using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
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
    /// sink (a throw, console output, a logger at any level but None, or a non-Hidden reported diagnostic).
    /// </summary>
    internal static class SymbolReads
    {

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<ISymbol, List<SimpleNameSyntax>>> ReferenceCache = new();

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<ISymbol, ReadList>> Reads = new();

        private static readonly ConditionalWeakTable<IMethodSymbol, string> CalleeTexts = new();

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<string, Lazy<Dictionary<ISymbol, List<SimpleNameSyntax>>>>> ByText = new();

        /// <summary>True when <paramref name="symbol"/> is read outside <paramref name="writingStatement"/> or is visible outside the assembly.</summary>
        public static bool IsObserved(Compilation compilation, ISymbol symbol, SyntaxNode writingStatement) =>
            IsVisibleOutside(symbol)
            || ReadsOutside(compilation, symbol, writingStatement).Any();

        /// <summary>Follows <paramref name="symbol"/> outside <paramref name="writingStatement"/> to determine whether it reaches a loud sink.</summary>
        public static LoudSinkOutcome EvaluateLoudSink(Compilation compilation, ISymbol symbol, SyntaxNode writingStatement)
        {
            var walk = new Traversal(compilation);
            walk.Follow(walk.Root, symbol, writingStatement, depth: 0);
            return walk.Answer();
        }

        /// <summary>
        /// Follows a count <paramref name="symbol"/> outside <paramref name="writingStatement"/> to determine whether it reaches a loud sink.
        /// A branch gated by the count counts as a trace only when the branch itself throws, logs, or reports a diagnostic; transitive writes
        /// inside the branch do not count.
        /// </summary>
        public static LoudSinkOutcome EvaluateCountLoudSink(Compilation compilation, ISymbol symbol, SyntaxNode writingStatement)
        {
            var walk = new Traversal(compilation, followBranchWrites: false, readsCount: true);
            walk.Follow(walk.Root, symbol, writingStatement, depth: 0);
            return walk.Answer();
        }

        public static LoudSinkOutcome EvaluateExpressionLoudSink(Compilation compilation, SyntaxNode expressionSyntax) =>
            EvaluateExpression(new Traversal(compilation), compilation, expressionSyntax);

        /// <summary>The same for a read of a count: a branch that runs only when the count is zero says nothing of it.</summary>
        public static LoudSinkOutcome EvaluateCountReadSink(Compilation compilation, SyntaxNode read) =>
            EvaluateExpression(new Traversal(compilation, readsCount: true), compilation, read);

        private static LoudSinkOutcome EvaluateExpression(Traversal walk, Compilation compilation, SyntaxNode expressionSyntax)
        {
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, expressionSyntax.SyntaxTree);
            if (model.GetOperation(expressionSyntax) is not { } operation)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            EvaluateOperationSink(walk, walk.Root, operation, depth: 0);
            return walk.Answer();
        }

        // One question: what a symbol reaches (the best of its reads), what one read or one call of a returning method reaches (the
        // best of what takes the value), or, with a tally of parts, what a method's return reaches (the worst of its calls).
        private sealed class Question
        {
            private List<Question>? _users;

            public Question(bool everyPart = false) => Parts = everyPart ? new SortedDictionary<LoudSinkOutcome, int>(OutcomeOrder.Instance) : null;

            public LoudSinkOutcome Value { get; set; } = LoudSinkOutcome.ProvenSilent;

            // How many parts of a question that needs every part have each answer; null for a question that takes the best.
            public SortedDictionary<LoudSinkOutcome, int>? Parts { get; }

            // What is done when its turn comes, and the fewest calls from the start to here.
            public Action<Question>? Ask { get; set; }

            public int Depth { get; set; } = int.MaxValue;

            public bool Asked { get; set; }

            // Every call of a question that needs every part is in the tally; until then it has no answer.
            public bool Complete { get; set; }

            // Something this question waits for can still raise it.
            public bool Waits { get; set; }

            public List<Question> Users => _users ??= new List<Question>();

            public bool HasUsers => _users is not null;

            public void Count(LoudSinkOutcome part, int change)
            {
                var tally = Parts ?? throw new System.Diagnostics.UnreachableException("Count is only called on questions created with everyPart.");
                tally.TryGetValue(part, out var count);
                if (count + change == 0)
                {
                    tally.Remove(part);
                }
                else
                {
                    tally[part] = count + change;
                }
            }
        }

        private sealed class OutcomeOrder : IComparer<LoudSinkOutcome>
        {
            public static readonly OutcomeOrder Instance = new();

            public int Compare(LoudSinkOutcome x, LoudSinkOutcome y) => SymbolReads.Compare(x, y);
        }

        // What one start knows of one symbol. A statement that writes the symbol and reads it too leaves its own reads out, and there
        // may be as many such statements as reads: so each read is one question of its own, and the answer for a statement joins the
        // best of the reads before it and the best of the reads after it.
        private sealed class Subject
        {
            private readonly Dictionary<int, Question> _read = new();
            private readonly List<Question> _before = new();
            private readonly List<Question> _after = new();

            public Subject(ISymbol symbol, ReadList reads)
            {
                Symbol = symbol;
                Reads = reads;
            }

            public ISymbol Symbol { get; }

            public ReadList Reads { get; }

            public Dictionary<(int From, int To), Question> Without { get; } = new();

            // The reads below Next are evaluated, but for those in LeftOut.
            public int Next { get; set; }

            public List<int> LeftOut { get; } = new();

            public Question? Callers { get; set; }

            public Question Read(int index)
            {
                if (!_read.TryGetValue(index, out var question))
                {
                    question = new Question();
                    _read.Add(index, question);
                }

                return question;
            }

            // The best of the reads below end.
            public Question Before(Traversal walk, int end)
            {
                while (_before.Count <= end)
                {
                    var next = new Question();
                    if (_before.Count > 0)
                    {
                        Traversal.Join(next, _before[_before.Count - 1]);
                        Traversal.Join(next, Read(_before.Count - 1));
                    }

                    _before.Add(next);
                }

                return _before[end];
            }

            // The best of the reads from start on.
            public Question After(Traversal walk, int start)
            {
                var count = Reads.All.Count;
                while (_after.Count <= count - start)
                {
                    var next = new Question();
                    if (_after.Count > 0)
                    {
                        Traversal.Join(next, _after[_after.Count - 1]);
                        Traversal.Join(next, Read(count - _after.Count));
                    }

                    _after.Add(next);
                }

                return _after[count - start];
            }
        }

        // The questions of one start, asked breadth first, so that each is asked once, at its fewest calls from the start. All start at
        // silent and answers only go up, so the result is the least one: it depends on no order of files, reads or calls, and a circle
        // costs each of its questions once.
        private sealed class Traversal
        {
            private readonly Dictionary<ISymbol, Subject> _symbols = new(SymbolEqualityComparer.Default);

            private readonly Dictionary<IMethodSymbol, Question> _returns = new(SymbolEqualityComparer.Default);

            private readonly SortedDictionary<int, Queue<Question>> _open = new();

            public Traversal(Compilation compilation, bool followBranchWrites = true, bool readsCount = false)
            {
                ReadsCount = readsCount;
                Compilation = compilation;
                FollowBranchWrites = followBranchWrites;
            }

            public Compilation Compilation { get; }

            public bool FollowBranchWrites { get; }

            public bool ReadsCount { get; }

            public Question Root { get; } = new();

            // Nothing is above loud, so nothing more is asked once the start has it.
            public bool Settled => Root.Value == LoudSinkOutcome.ProvenLoud;

            public LoudSinkOutcome Answer()
            {
                while (!Settled && _open.Count > 0)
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
                        var ask = question.Ask ?? throw new System.Diagnostics.UnreachableException("Every queued question is given an Ask action before Open is called.");
                        ask(question);
                    }
                }

                return Root.Value;
            }

            // The reads of a symbol outside the statement that writes it.
            public void Follow(Question user, ISymbol symbol, SyntaxNode excluded, int depth)
            {
                var definition = symbol.OriginalDefinition;
                if (!_symbols.TryGetValue(definition, out var subject))
                {
                    subject = new Subject(definition, ReadListOf(Compilation, definition));
                    _symbols.Add(definition, subject);
                }

                var within = subject.Reads.Within(excluded);
                if (!subject.Without.TryGetValue(within, out var question))
                {
                    question = new Question { Ask = asked => AskReads(this, subject, within, asked) };
                    subject.Without.Add(within, question);
                }

                Open(question, depth);
                Join(user, question);
            }

            // Where the value a method returns goes: every call must record it.
            public void FollowReturn(Question user, IMethodSymbol method, int depth)
            {
                if (!_returns.TryGetValue(method, out var question))
                {
                    question = new Question(everyPart: true) { Ask = asked => AskCallers(this, method, asked) };
                    _returns.Add(method, question);
                }

                Open(question, depth);
                Join(user, question);
            }

            public static void Join(Question user, Question part)
            {
                user.Waits = true;
                part.Users.Add(user);
                if (user.Parts is not null)
                {
                    user.Count(part.Value, 1);
                }
                else
                {
                    Raise(user, part.Value);
                }
            }

            public static void Raise(Question question, LoudSinkOutcome outcome)
            {
                if (Compare(outcome, question.Value) <= 0)
                {
                    return;
                }

                var raised = new Stack<(Question Target, LoudSinkOutcome Outcome)>();
                raised.Push((question, outcome));
                while (raised.Count > 0)
                {
                    var (target, offered) = raised.Pop();
                    var held = target.Value;
                    if (Compare(offered, held) <= 0)
                    {
                        continue;
                    }

                    target.Value = offered;
                    if (!target.HasUsers)
                    {
                        continue;
                    }

                    foreach (var user in target.Users)
                    {
                        if (user.Parts is null)
                        {
                            raised.Push((user, offered));
                            continue;
                        }

                        user.Count(held, -1);
                        user.Count(offered, 1);
                        if (user.Complete)
                        {
                            raised.Push((user, user.Parts.Keys.First()));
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

        // Questions are asked nearest first, so a read is evaluated at the fewest calls of any question that holds it.
        private static void AskReads(Traversal walk, Subject subject, (int From, int To) without, Question question)
        {
            var depth = question.Depth;
            if (depth > AnalysisLimits.Current.CrossMethodDepth)
            {
                Traversal.Raise(question, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.HopCap));
                return;
            }

            EvaluatePendingReads(walk, subject, without, question, depth);
            if (walk.Settled)
            {
                return;
            }

            var reads = subject.Reads.All;
            if (without.From < without.To)
            {
                Traversal.Join(question, subject.Before(walk, without.From));
                Traversal.Join(question, subject.After(walk, without.To));
            }
            else
            {
                Traversal.Join(question, subject.Before(walk, reads.Count));
            }

            if (subject.Symbol is IParameterSymbol parameter
                && (parameter.RefKind is RefKind.Out or RefKind.Ref || parameter.Type.IsReferenceType))
            {
                if (subject.Callers is null)
                {
                    subject.Callers = new Question();
                    FollowCallerArgumentsOfParameter(walk, subject.Callers, parameter, depth);
                }

                Traversal.Join(question, subject.Callers);
            }
        }

        private static void EvaluatePendingReads(Traversal walk, Subject subject, (int From, int To) without, Question question, int depth)
        {
            var reads = subject.Reads.All;
            for (var i = subject.LeftOut.Count - 1; i >= 0 && !walk.Settled; i--)
            {
                var index = subject.LeftOut[i];
                if (index < without.From || index >= without.To)
                {
                    subject.LeftOut.RemoveAt(i);
                    Evaluate(index);
                }
            }

            while (subject.Next < reads.Count && !walk.Settled)
            {
                var index = subject.Next++;
                if (index >= without.From && index < without.To)
                {
                    subject.LeftOut.Add(index);
                }
                else
                {
                    Evaluate(index);
                }
            }

            // Raised here at once, so that a loud read ends the start before anything is built over the other reads.
            void Evaluate(int index)
            {
                var read = subject.Read(index);
                EvaluateReadSyntax(walk, read, reads[index], depth);
                Traversal.Raise(question, read.Value);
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
            while (walk.ReadsCount && top.Parent is IIsPatternOperation test)
            {
                top = ClimbValueChain(test);
            }

            switch (top.Parent)
            {
                case IThrowOperation:
                    Traversal.Raise(into, LoudSinkOutcome.ProvenLoud);
                    break;
                case IArgumentOperation argument:
                    EvaluateArgumentSink(walk, into, argument, depth);
                    break;
                case IConditionalOperation conditional when ReferenceEquals(conditional.Condition, top):
                    EvaluateConditionalSink(walk, into, conditional, start, depth);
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
                Traversal.Raise(into, LoudSinkOutcome.ProvenLoud);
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
                Traversal.Raise(into, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, Kind: UnprovenKind.Reason));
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

                if (SiteColumnRules.HasInspectableBody(walk.Compilation, call.TargetMethod))
                {
                    walk.Follow(into, parameter.OriginalDefinition, call.Syntax, depth + 1);
                    return;
                }
            }

            // A callee UGG can't read is opaque: whether it reports what it is given is unknown, whichever library it is in.
            Traversal.Raise(into, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, call.TargetMethod));
        }

        private static void EvaluateConditionalSink(
            Traversal walk,
            Question into,
            IConditionalOperation conditional,
            IOperation value,
            int depth)
        {
            if (!walk.ReadsCount || !HoldsOnlyAtZero(conditional.Condition, value, truth: true))
            {
                EvaluateBranchSink(walk, into, conditional.WhenTrue, depth);
            }

            if (conditional.WhenFalse is { } whenFalse && (!walk.ReadsCount || !HoldsOnlyAtZero(conditional.Condition, value, truth: false)))
            {
                EvaluateBranchSink(walk, into, whenFalse, depth);
            }
        }

        // Whether the condition comes out as `truth` only when the count `value` is zero.
        private static bool HoldsOnlyAtZero(IOperation condition, IOperation value, bool truth)
        {
            switch (condition)
            {
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                    return HoldsOnlyAtZero(negation.Operand, value, !truth);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.And or BinaryOperatorKind.ConditionalAnd } both:
                    return truth
                        ? HoldsOnlyAtZero(both.LeftOperand, value, truth) || HoldsOnlyAtZero(both.RightOperand, value, truth)
                        : HoldsOnlyAtZero(both.LeftOperand, value, truth) && HoldsOnlyAtZero(both.RightOperand, value, truth);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Or or BinaryOperatorKind.ConditionalOr } either:
                    return truth
                        ? HoldsOnlyAtZero(either.LeftOperand, value, truth) && HoldsOnlyAtZero(either.RightOperand, value, truth)
                        : HoldsOnlyAtZero(either.LeftOperand, value, truth) || HoldsOnlyAtZero(either.RightOperand, value, truth);
                case IBinaryOperation comparison when IsValue(comparison.LeftOperand, value):
                    return ComparisonOnlyAtZero(comparison.OperatorKind, comparison.RightOperand, truth);
                case IBinaryOperation comparison when IsValue(comparison.RightOperand, value):
                    return ComparisonOnlyAtZero(Mirrored(comparison.OperatorKind), comparison.LeftOperand, truth);
                case IIsPatternOperation test when IsValue(test.Value, value):
                    return PatternOnlyAtZero(test.Pattern, truth);
                default:
                    return false;
            }
        }

        private static bool IsValue(IOperation operand, IOperation value) => ReferenceEquals(ValidityTests.StripConversions(operand), value);

        private static bool PatternOnlyAtZero(IPatternOperation pattern, bool truth) =>
            pattern switch
            {
                INegatedPatternOperation negated => PatternOnlyAtZero(negated.Pattern, !truth),
                IConstantPatternOperation constant => ComparisonOnlyAtZero(BinaryOperatorKind.Equals, constant.Value, truth),
                IRelationalPatternOperation relation => ComparisonOnlyAtZero(relation.OperatorKind, relation.Value, truth),
                _ => false,
            };

        // `count <kind> bound`, for a count that is never below zero.
        private static bool ComparisonOnlyAtZero(BinaryOperatorKind kind, IOperation bound, bool truth)
        {
            if (ValidityTests.StripConversions(bound)?.ConstantValue is not { HasValue: true, Value: int or long or uint or ulong or short or ushort or byte or sbyte } constant)
            {
                return false;
            }

            var limit = Convert.ToDecimal(constant.Value, CultureInfo.InvariantCulture);
            return kind switch
            {
                BinaryOperatorKind.Equals or BinaryOperatorKind.LessThanOrEqual => truth && limit == decimal.Zero,
                BinaryOperatorKind.NotEquals or BinaryOperatorKind.GreaterThan => !truth && limit == decimal.Zero,
                BinaryOperatorKind.LessThan => truth && limit == decimal.One,
                BinaryOperatorKind.GreaterThanOrEqual => !truth && limit == decimal.One,
                _ => false,
            };
        }

        private static BinaryOperatorKind Mirrored(BinaryOperatorKind kind) =>
            kind switch
            {
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThan,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThanOrEqual,
                _ => kind,
            };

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
                Traversal.Raise(into, LoudSinkOutcome.ProvenLoud);
                return;
            }

            if (!walk.FollowBranchWrites)
            {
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
        private static void AskCallers(Traversal walk, IMethodSymbol method, Question question)
        {
            var calls = CallSitesOf(walk.Compilation, method);
            foreach (var call in calls)
            {
                var part = new Question();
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

                Traversal.Join(question, part);
            }

            if (calls.Count > 0)
            {
                var parts = question.Parts ?? throw new System.Diagnostics.UnreachableException("AskCallers is only used for questions created with everyPart.");
                question.Complete = true;
                Traversal.Raise(question, parts.Keys.First());
            }
        }

        internal static List<InvocationExpressionSyntax> CallSitesOf(Compilation compilation, IMethodSymbol method) =>
            ReferencesTo(compilation, method)
                .Select(CallOf)
                .OfType<InvocationExpressionSyntax>()
                .ToList();

        private static InvocationExpressionSyntax? CallOf(SimpleNameSyntax name)
        {
            SyntaxNode callee = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
            return callee.Parent is InvocationExpressionSyntax call && call.Expression == callee ? call : null;
        }

        internal static LoudSinkOutcome Max(LoudSinkOutcome left, LoudSinkOutcome right) =>
            Compare(right, left) > 0 ? right : left;

        internal static LoudSinkOutcome Min(LoudSinkOutcome left, LoudSinkOutcome right) =>
            Compare(right, left) < 0 ? right : left;

        // A callee as text, made once, and only when two answers differ in nothing but the callee.
        private static string TextOf(IMethodSymbol? callee) =>
            callee is null ? string.Empty : CalleeTexts.GetValue(callee, static method => method.ToDisplayString());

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

            order = SymbolEqualityComparer.Default.Equals(left.Callee, right.Callee) ? 0 : string.CompareOrdinal(TextOf(left.Callee), TextOf(right.Callee));
            return order != 0 ? order : Nullable.Compare(left.Kind, right.Kind);
        }

        private static List<SyntaxNode> ReadsOf(Compilation compilation, ISymbol symbol) => ReadListOf(compilation, symbol).All;

        private static ReadList ReadListOf(Compilation compilation, ISymbol symbol)
        {
            var cache = Reads.GetValue(compilation, _ => new ConcurrentDictionary<ISymbol, ReadList>(SymbolEqualityComparer.Default));
            return cache.GetOrAdd(symbol, key => new ReadList(FindReads(compilation, key)));
        }

        private static IEnumerable<SyntaxNode> FindReads(Compilation compilation, ISymbol symbol) =>
            ReferencesTo(compilation, symbol).Where(name => !IsOnlyWritten(compilation, name));

        // The reads of one symbol, those of one tree together and by their place in it, so that the reads inside a statement are one run.
        private sealed class ReadList
        {
            private readonly Dictionary<SyntaxTree, (int Start, int End)> _trees = new();

            public ReadList(IEnumerable<SyntaxNode> reads)
            {
                var all = new List<SyntaxNode>();
                foreach (var tree in reads.GroupBy(read => read.SyntaxTree))
                {
                    var start = all.Count;
                    all.AddRange(tree.OrderBy(read => read.SpanStart));
                    _trees.Add(tree.Key, (start, all.Count));
                }

                All = all;
            }

            public List<SyntaxNode> All { get; }

            /// <summary>The run of reads inside <paramref name="statement"/>, its end excluded; (0, 0) when it holds none.</summary>
            public (int From, int To) Within(SyntaxNode statement)
            {
                if (!_trees.TryGetValue(statement.SyntaxTree, out var tree))
                {
                    return (0, 0);
                }

                var from = FirstFrom(tree.Start, tree.End, statement.SpanStart);
                var to = FirstFrom(from, tree.End, statement.Span.End);
                return from == to ? (0, 0) : (from, to);
            }

            // The first read in the range that starts at or after the position; high when there is none.
            private int FirstFrom(int low, int high, int position)
            {
                while (low < high)
                {
                    var middle = low + ((high - low) / 2);
                    if (All[middle].SpanStart < position)
                    {
                        low = middle + 1;
                    }
                    else
                    {
                        high = middle;
                    }
                }

                return low;
            }
        }

        /// <summary>Every simple name in the compilation that refers to <paramref name="symbol"/>, written or read.</summary>
        internal static List<SimpleNameSyntax> ReferencesTo(Compilation compilation, ISymbol symbol)
        {
            var cache = ReferenceCache.GetValue(compilation, _ => new ConcurrentDictionary<ISymbol, List<SimpleNameSyntax>>(SymbolEqualityComparer.Default));
            return cache.GetOrAdd(symbol.OriginalDefinition, key => ComputeReferencesTo(compilation, key));
        }

        private static List<SimpleNameSyntax> ComputeReferencesTo(Compilation compilation, ISymbol definition)
        {
            if (ScopedSearchRoots(compilation, definition) is { } scopedRoots)
            {
                return FindReferencesInRoots(compilation, definition, scopedRoots);
            }

            var byText = ByText.GetValue(compilation, static _ => new ConcurrentDictionary<string, Lazy<Dictionary<ISymbol, List<SimpleNameSyntax>>>>(StringComparer.Ordinal));
            var referred = byText.GetOrAdd(definition.Name, text => new Lazy<Dictionary<ISymbol, List<SimpleNameSyntax>>>(() => Referred(compilation, text))).Value;
            return referred.TryGetValue(definition, out var references) ? references : new List<SimpleNameSyntax>();
        }

        // What every simple name with this text refers to. All of them are bound once: binding them again for each symbol of the
        // same name cost one binding per symbol and name, and common names have many of both.
        private static Dictionary<ISymbol, List<SimpleNameSyntax>> Referred(Compilation compilation, string text)
        {
            var referred = new Dictionary<ISymbol, List<SimpleNameSyntax>>(SymbolEqualityComparer.Default);
            if (ProgramIndex.Of(compilation).Names.TryGetValue(text, out var candidates))
            {
                foreach (var name in candidates)
                {
                    if (CompilationModels.Of(compilation, name.SyntaxTree).GetSymbolInfo(name).Symbol?.OriginalDefinition is { } symbol)
                    {
                        if (!referred.TryGetValue(symbol, out var names))
                        {
                            names = new List<SimpleNameSyntax>();
                            referred[symbol] = names;
                        }

                        names.Add(name);
                    }
                }
            }

            return referred;
        }

        private static List<SyntaxNode>? ScopedSearchRoots(Compilation compilation, ISymbol definition)
        {
            ImmutableArray<SyntaxReference> decls;
            if (definition is ILocalSymbol or IParameterSymbol)
            {
                decls = definition.ContainingSymbol?.DeclarationsIn(compilation) ?? ImmutableArray<SyntaxReference>.Empty;
            }
            else if (definition.DeclaredAccessibility == Accessibility.Private && definition.ContainingType is { } owner)
            {
                decls = owner.DeclarationsIn(compilation);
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

        private static List<SimpleNameSyntax> FindReferencesInRoots(Compilation compilation, ISymbol definition, List<SyntaxNode> roots)
        {
            string targetName = definition.Name;
            ProgramIndex index = ProgramIndex.Of(compilation);
            var references = new List<SimpleNameSyntax>();
            foreach (SyntaxNode root in roots)
            {
                IReadOnlyList<SimpleNameSyntax> candidates = index.NamesInTree(root.SyntaxTree, targetName);
                if (candidates.Count > 0)
                {
                    SemanticModel model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, root.SyntaxTree);
                    Microsoft.CodeAnalysis.Text.TextSpan rootSpan = root.Span;
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        SimpleNameSyntax name = candidates[i];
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
        internal static bool IsOnlyWritten(Compilation compilation, SimpleNameSyntax name)
        {
            SyntaxNode node = WriteTargets.Naming(name);
            return node.Parent switch
            {
                AssignmentExpressionSyntax assignment => assignment.Left == node,
                PrefixUnaryExpressionSyntax prefix => prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression),
                PostfixUnaryExpressionSyntax postfix => postfix.IsKind(SyntaxKind.PostIncrementExpression) || postfix.IsKind(SyntaxKind.PostDecrementExpression),
                ArgumentSyntax argument => argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword) || IsDiscardedInterlockedMutation(compilation, argument),
                MemberAccessExpressionSyntax receiver => receiver.Expression == node
                    && CollectionStores.MayBeStore(receiver.Name.Identifier.ValueText)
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
            // Only these names can be the members asked for below, so no other needs binding.
            && member.Name.Identifier.ValueText is "Increment" or "Decrement" or "Add" or "Exchange" or "CompareExchange"
            && UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, member.SyntaxTree).GetSymbolInfo(member).Symbol is IMethodSymbol mutation
                && WellKnown.IsSdkType(compilation, mutation.ContainingType, "System.Threading.Interlocked")
                && mutation.Name is "Increment" or "Decrement" or "Add" or "Exchange" or "CompareExchange";
    }
}
