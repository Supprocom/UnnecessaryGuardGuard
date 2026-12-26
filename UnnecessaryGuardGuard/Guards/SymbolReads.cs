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

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<string, Lazy<Dictionary<ISymbol, List<IdentifierNameSyntax>>>>> ByText = new();

        /// <summary>True when <paramref name="symbol"/> is read outside <paramref name="writingStatement"/> or is visible outside the assembly.</summary>
        public static bool IsObserved(Compilation compilation, ISymbol symbol, SyntaxNode writingStatement) =>
            IsVisibleOutside(symbol)
            || ReadsOutside(compilation, symbol, writingStatement).Any();

        /// <summary>Follows <paramref name="symbol"/> outside <paramref name="writingStatement"/> to determine whether it reaches a loud sink.</summary>
        public static LoudSinkOutcome EvaluateLoudSink(Compilation compilation, ISymbol symbol, SyntaxNode writingStatement)
        {
            var state = new TraversalState();
            return FollowSymbol(compilation, symbol, writingStatement, state, depth: 0);
        }

        /// <summary>Follows a value expression (such as a tuple member read) to determine whether it reaches a loud sink.</summary>
        public static LoudSinkOutcome EvaluateExpressionLoudSink(Compilation compilation, SyntaxNode expressionSyntax)
        {
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, expressionSyntax.SyntaxTree);
            if (model.GetOperation(expressionSyntax) is not { } operation)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var state = new TraversalState();
            return EvaluateOperationSink(compilation, operation, state, depth: 0);
        }

        private sealed class TraversalState
        {
            public HashSet<ISymbol> Active { get; } = new(SymbolEqualityComparer.Default);

            public Dictionary<ISymbol, LoudSinkOutcome> Memo { get; } = new(SymbolEqualityComparer.Default);

            public Dictionary<IMethodSymbol, LoudSinkOutcome> MethodReturnMemo { get; } = new(SymbolEqualityComparer.Default);

            public HashSet<IMethodSymbol> ActiveMethods { get; } = new(SymbolEqualityComparer.Default);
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

        private static LoudSinkOutcome FollowSymbol(
            Compilation compilation,
            ISymbol symbol,
            SyntaxNode excludedSyntax,
            TraversalState state,
            int depth)
        {
            if (depth > AnalysisLimits.Current.CrossMethodDepth)
            {
                return new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.HopCap);
            }

            var definition = symbol.OriginalDefinition;
            if (depth > 0 && state.Memo.TryGetValue(definition, out var cached))
            {
                return cached;
            }

            if (!state.Active.Add(definition))
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            try
            {
                var best = LoudSinkOutcome.ProvenSilent;
                foreach (var read in ReadsOutside(compilation, definition, excludedSyntax))
                {
                    best = Max(best, EvaluateReadSyntax(compilation, read, state, depth));
                    if (best == LoudSinkOutcome.ProvenLoud)
                    {
                        break;
                    }
                }

                if (best != LoudSinkOutcome.ProvenLoud
                    && definition is IParameterSymbol parameter
                    && (parameter.RefKind is RefKind.Out or RefKind.Ref || parameter.Type.IsReferenceType))
                {
                    best = Max(best, FollowCallerArgumentsOfParameter(compilation, parameter, state, depth));
                }

                if (depth > 0)
                {
                    state.Memo[definition] = best;
                }

                return best;
            }
            finally
            {
                state.Active.Remove(definition);
            }
        }

        private static LoudSinkOutcome FollowCallerArgumentsOfParameter(
            Compilation compilation,
            IParameterSymbol parameter,
            TraversalState state,
            int depth)
        {
            if (parameter.ContainingSymbol is not IMethodSymbol method)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var callSyntax in CallSitesOf(compilation, method))
            {
                var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, callSyntax.SyntaxTree);
                if (model.GetOperation(callSyntax) is not IInvocationOperation invocation)
                {
                    continue;
                }

                var matching = invocation.Arguments.FirstOrDefault(arg => SymbolEqualityComparer.Default.Equals(arg.Parameter?.OriginalDefinition, parameter));
                if (matching is not null && ExtractArgumentSymbol(matching.Value) is { } callerSymbol)
                {
                    best = Max(best, FollowSymbol(compilation, callerSymbol, callSyntax, state, depth + 1));
                    if (best == LoudSinkOutcome.ProvenLoud)
                    {
                        return LoudSinkOutcome.ProvenLoud;
                    }
                }
            }

            return best;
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

        private static LoudSinkOutcome EvaluateReadSyntax(
            Compilation compilation,
            SyntaxNode readSyntax,
            TraversalState state,
            int depth)
        {
            var operationNode = readSyntax.Parent is MemberAccessExpressionSyntax access && access.Name == readSyntax
                ? access
                : readSyntax;
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, operationNode.SyntaxTree);
            if (model.GetOperation(operationNode) is not { } operation)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            return EvaluateOperationSink(compilation, operation, state, depth);
        }

        private static LoudSinkOutcome EvaluateOperationSink(
            Compilation compilation,
            IOperation start,
            TraversalState state,
            int depth)
        {
            var top = ClimbValueChain(start);
            return top.Parent switch
            {
                IThrowOperation => LoudSinkOutcome.ProvenLoud,
                IArgumentOperation argument => EvaluateArgumentSink(compilation, argument, state, depth),
                IConditionalOperation conditional when ReferenceEquals(conditional.Condition, top) => EvaluateConditionalSink(compilation, conditional, state, depth),
                ISwitchOperation switchOp when ReferenceEquals(switchOp.Value, top) => EvaluateSwitchSink(compilation, switchOp, state, depth),
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => FollowSymbol(compilation, declarator.Symbol, declarator.Syntax, state, depth + 1),
                IVariableDeclaratorOperation declarator => FollowSymbol(compilation, declarator.Symbol, declarator.Syntax, state, depth + 1),
                IAssignmentOperation assignment when ReferenceEquals(assignment.Value, top) => FollowAssignedTargets(compilation, assignment, state, depth),
                IFieldInitializerOperation fieldInit => FollowAll(compilation, fieldInit.InitializedFields, fieldInit.Syntax, state, depth),
                IPropertyInitializerOperation propInit => FollowAll(compilation, propInit.InitializedProperties, propInit.Syntax, state, depth),
                IReturnOperation { Kind: OperationKind.Return } => EvaluateEnclosingMemberReturn(compilation, top.Syntax, state, depth),
                IBlockOperation or IMethodBodyBaseOperation or IPropertyReferenceOperation => EvaluatePossibleExpressionBody(compilation, top.Syntax, state, depth),
                _ => EvaluatePossibleExpressionBody(compilation, top.Syntax, state, depth),
            };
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

        private static LoudSinkOutcome EvaluateArgumentSink(
            Compilation compilation,
            IArgumentOperation argument,
            TraversalState state,
            int depth)
        {
            if (argument.Parent is IObjectCreationOperation creation)
            {
                return EvaluateCreationArgument(compilation, argument, creation.Syntax, state, depth);
            }

            if (argument.Parent is not IInvocationOperation call)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            if (SiteColumnRules.IsThrowing(compilation, call)
                || SiteColumnRules.IsLogging(compilation, call)
                || SiteColumnRules.IsDiagnosticReport(compilation, call))
            {
                return LoudSinkOutcome.ProvenLoud;
            }

            if (CollectionStores.IsStore(compilation, call.TargetMethod)
                && SiteColumnRules.SymbolOfCollection(call.Instance) is { } collectionSymbol)
            {
                return FollowSymbol(compilation, collectionSymbol, call.Syntax, state, depth + 1);
            }

            return EvaluateForwardedCallArgument(compilation, call, argument, state, depth);
        }

        private static LoudSinkOutcome EvaluateCreationArgument(
            Compilation compilation,
            IArgumentOperation argument,
            SyntaxNode creationSyntax,
            TraversalState state,
            int depth)
        {
            if (argument.Parameter is not { } parameter)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var stored = ResultReason.StoredMembersOfParameter(compilation, parameter.OriginalDefinition);
            var followed = stored.IsEmpty ? LoudSinkOutcome.ProvenSilent : FollowAll(compilation, stored.Members, creationSyntax, state, depth);
            return stored.Unknown ? Max(followed, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, Kind: UnprovenKind.Reason)) : followed;
        }

        private static LoudSinkOutcome EvaluateForwardedCallArgument(
            Compilation compilation,
            IInvocationOperation call,
            IArgumentOperation argument,
            TraversalState state,
            int depth)
        {
            var best = LoudSinkOutcome.ProvenSilent;
            if (argument.Parameter is { } parameter)
            {
                var stored = ResultReason.StoredMembersOfParameter(compilation, parameter.OriginalDefinition);
                if (!stored.IsEmpty)
                {
                    best = Max(best, FollowAll(compilation, stored.Members, call.Syntax, state, depth));
                }

                if (SiteColumnRules.HasInspectableBody(compilation, call.TargetMethod))
                {
                    return Max(best, FollowSymbol(compilation, parameter.OriginalDefinition, call.Syntax, state, depth + 1));
                }
            }

            if (best == LoudSinkOutcome.ProvenLoud)
            {
                return LoudSinkOutcome.ProvenLoud;
            }

            // A callee UGG can't read is opaque: whether it reports what it is given is unknown, whichever library it is in.
            return Max(best, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, call.TargetMethod));
        }

        private static LoudSinkOutcome EvaluateConditionalSink(
            Compilation compilation,
            IConditionalOperation conditional,
            TraversalState state,
            int depth)
        {
            var thenOutcome = EvaluateBranchSink(compilation, conditional.WhenTrue, state, depth);
            if (thenOutcome == LoudSinkOutcome.ProvenLoud || conditional.WhenFalse is null)
            {
                return thenOutcome;
            }

            return Max(thenOutcome, EvaluateBranchSink(compilation, conditional.WhenFalse, state, depth));
        }

        private static LoudSinkOutcome EvaluateSwitchSink(
            Compilation compilation,
            ISwitchOperation switchOperation,
            TraversalState state,
            int depth)
        {
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var section in switchOperation.Cases)
            {
                foreach (var statement in section.Body)
                {
                    best = Max(best, EvaluateBranchSink(compilation, statement, state, depth));
                    if (best == LoudSinkOutcome.ProvenLoud)
                    {
                        return LoudSinkOutcome.ProvenLoud;
                    }
                }
            }

            return best;
        }

        private static LoudSinkOutcome EvaluateBranchSink(
            Compilation compilation,
            IOperation branch,
            TraversalState state,
            int depth)
        {
            var nodes = SiteColumnRules.Nodes(branch).ToList();
            if (nodes.Any(node => SiteColumnRules.IsThrowing(compilation, node))
                || nodes.OfType<IInvocationOperation>().Any(call => SiteColumnRules.IsLogging(compilation, call) || SiteColumnRules.IsDiagnosticReport(compilation, call)))
            {
                return LoudSinkOutcome.ProvenLoud;
            }

            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var node in nodes)
            {
                if (WrittenBranchSymbol(node) is { } target)
                {
                    best = Max(best, FollowSymbol(compilation, target, branch.Syntax, state, depth + 1));
                    if (best == LoudSinkOutcome.ProvenLoud)
                    {
                        return LoudSinkOutcome.ProvenLoud;
                    }
                }
            }

            return best;
        }

        private static ISymbol? WrittenBranchSymbol(IOperation node) =>
            node switch
            {
                IAssignmentOperation assignment => ExtractArgumentSymbol(assignment.Target),
                IIncrementOrDecrementOperation increment => ExtractArgumentSymbol(increment.Target),
                _ => null,
            };

        private static LoudSinkOutcome FollowAssignedTargets(
            Compilation compilation,
            IAssignmentOperation assignment,
            TraversalState state,
            int depth)
        {
            if (ExtractArgumentSymbol(assignment.Target) is { } single)
            {
                return FollowSymbol(compilation, single, assignment.Syntax, state, depth + 1);
            }

            var targets = assignment.Target.DescendantsAndSelf()
                .Select(ExtractArgumentSymbol)
                .OfType<ISymbol>()
                .Distinct(SymbolEqualityComparer.Default)
                .ToList();
            return FollowAll(compilation, targets, assignment.Syntax, state, depth);
        }

        private static LoudSinkOutcome FollowAll(
            Compilation compilation,
            IEnumerable<ISymbol> symbols,
            SyntaxNode excluded,
            TraversalState state,
            int depth)
        {
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var target in symbols)
            {
                best = Max(best, FollowSymbol(compilation, target, excluded, state, depth + 1));
                if (best == LoudSinkOutcome.ProvenLoud)
                {
                    return LoudSinkOutcome.ProvenLoud;
                }
            }

            return best;
        }

        private static LoudSinkOutcome EvaluatePossibleExpressionBody(
            Compilation compilation,
            SyntaxNode syntax,
            TraversalState state,
            int depth) =>
            syntax.Parent is ArrowExpressionClauseSyntax
                ? EvaluateEnclosingMemberReturn(compilation, syntax, state, depth)
                : LoudSinkOutcome.ProvenSilent;

        private static LoudSinkOutcome EvaluateEnclosingMemberReturn(
            Compilation compilation,
            SyntaxNode syntax,
            TraversalState state,
            int depth)
        {
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, syntax.SyntaxTree);
            var enclosing = model.GetEnclosingSymbol(syntax.SpanStart);
            if (enclosing is IPropertySymbol property)
            {
                return FollowSymbol(compilation, property, syntax, state, depth + 1);
            }

            if (enclosing is IMethodSymbol { AssociatedSymbol: IPropertySymbol associatedProperty })
            {
                return FollowSymbol(compilation, associatedProperty, syntax, state, depth + 1);
            }

            if (enclosing is not IMethodSymbol method)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var methodDef = method.OriginalDefinition;
            if (state.MethodReturnMemo.TryGetValue(methodDef, out var cached))
            {
                return cached;
            }

            if (!state.ActiveMethods.Add(methodDef))
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            try
            {
                var outcome = EvaluateMethodCallers(compilation, methodDef, state, depth);
                state.MethodReturnMemo[methodDef] = outcome;
                return outcome;
            }
            finally
            {
                state.ActiveMethods.Remove(methodDef);
            }
        }

        private static LoudSinkOutcome EvaluateMethodCallers(
            Compilation compilation,
            IMethodSymbol methodDef,
            TraversalState state,
            int depth)
        {
            var calls = CallSitesOf(compilation, methodDef);
            if (calls.Count == 0)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var allCallers = LoudSinkOutcome.ProvenLoud;
            foreach (var call in calls)
            {
                var callModel = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, call.SyntaxTree);
                var outcome = callModel.GetOperation(call) is { } callOp
                    ? EvaluateOperationSink(compilation, callOp, state, depth + 1)
                    : LoudSinkOutcome.ProvenSilent;
                allCallers = Min(allCallers, outcome);
                if (allCallers == LoudSinkOutcome.ProvenSilent)
                {
                    return LoudSinkOutcome.ProvenSilent;
                }
            }

            return allCallers;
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
            right.Level > left.Level ? right : left;

        internal static LoudSinkOutcome Min(LoudSinkOutcome left, LoudSinkOutcome right) =>
            right.Level < left.Level ? right : left;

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

            var byText = ByText.GetValue(compilation, static _ => new ConcurrentDictionary<string, Lazy<Dictionary<ISymbol, List<IdentifierNameSyntax>>>>(StringComparer.Ordinal));
            var referred = byText.GetOrAdd(definition.Name, text => new Lazy<Dictionary<ISymbol, List<IdentifierNameSyntax>>>(() => Referred(compilation, text))).Value;
            return referred.TryGetValue(definition, out var references) ? references : new List<IdentifierNameSyntax>();
        }

        // What every simple name with this text refers to. All of them are bound once: binding them again for each symbol of the
        // same name cost one binding per symbol and name, and common names have many of both.
        private static Dictionary<ISymbol, List<IdentifierNameSyntax>> Referred(Compilation compilation, string text)
        {
            var referred = new Dictionary<ISymbol, List<IdentifierNameSyntax>>(SymbolEqualityComparer.Default);
            if (ProgramIndex.Of(compilation).Names.TryGetValue(text, out var candidates))
            {
                foreach (var name in candidates)
                {
                    if (CompilationModels.Of(compilation, name.SyntaxTree).GetSymbolInfo(name).Symbol?.OriginalDefinition is { } symbol)
                    {
                        if (!referred.TryGetValue(symbol, out var names))
                        {
                            names = new List<IdentifierNameSyntax>();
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
