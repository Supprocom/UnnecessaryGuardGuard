using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2001 (spec 4): a guard inside a loop body whose condition reads nothing the loop changes and has no side effect
    /// belongs before the loop. It reports in addition to UGG3101-UGG3106; an override of UGG3101-UGG3106 does not cover it.
    /// </summary>
    internal sealed class LoopInvariantArea : UggArea
    {
        // Math.Clamp(value, min, max): the positions of min and max among the parameters.
        private const int ClampMinOrdinal = 1;
        private const int ClampMaxOrdinal = 2;

        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            state.EnsureOperationBlocksRegistered(context);

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            List<LoopCandidate> ordered = CollectOrderedLoopCandidates(state);
            if (ordered.Count == 0)
            {
                return;
            }

            using var dials = state.Dials.Enter();

            // The candidates of one operation tree share its engines and stay on one thread; the trees run in parallel.
            var hoistable = new bool[ordered.Count];
            var byTop = Enumerable.Range(0, ordered.Count).GroupBy(index => ordered[index].Top).Select(group => group.ToArray()).ToList();
            ProgramIndex.InParallel(byTop, indices => Decide(indices, ordered, state, hoistable));
            for (var index = 0; index < ordered.Count; index++)
            {
                if (hoistable[index])
                {
                    state.Sink.Report(CreateDiagnostic(ordered[index].Guard, ordered[index].Loop), context.ReportDiagnostic);
                }
            }
        }

        private static List<LoopCandidate> CollectOrderedLoopCandidates(UggCompilationState state)
        {
            IReadOnlyList<RecordedOperationBlockBatch> batches = state.GetOrderedOperationBlockBatches();
            if (batches.Count == 0)
            {
                return new List<LoopCandidate>();
            }

            var list = new List<LoopCandidate>();
            for (int i = 0; i < batches.Count; i++)
            {
                RecordedOperationBlockBatch batch = batches[i];
                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(batch.PrimaryTree));
                using var dials = state.Dials.Enter();
                AddBatchLoopCandidates(batch, state, list);
            }

            return list
                .OrderBy(static candidate => candidate.Block.Syntax.SyntaxTree.FilePath, StringComparer.Ordinal)
                .ThenBy(static candidate => candidate.Guard.Location.SourceSpan.Start)
                .ToList();
        }

        private static void AddBatchLoopCandidates(RecordedOperationBlockBatch batch, UggCompilationState state, List<LoopCandidate> list)
        {
            foreach (IOperation block in batch.OperationBlocks)
            {
                if (state.IsAnalyzed(block.Syntax.SyntaxTree) && block.SemanticModel is { } model)
                {
                    var (guards, _) = state.FindGuards(block, model, batch.OwningSymbol);
                    if (!guards.IsEmpty)
                    {
                        IOperation top = block;
                        while (top.Parent is { } parent)
                        {
                            top = parent;
                        }

                        foreach (GuardSite guard in guards)
                        {
                            if (InnermostLoop(guard.Operation) is { } loop)
                            {
                                list.Add(new LoopCandidate(block, top, batch.OwningSymbol, guard, loop));
                            }
                        }
                    }
                }
            }
        }

        private static bool Decide(int[] indices, List<LoopCandidate> ordered, UggCompilationState state, bool[] hoistable)
        {
            var askedByFunction = new Dictionary<IOperation, List<IOperation>>();
            foreach (var index in indices)
            {
                LoopCandidate item = ordered[index];
                AddLoopAsked(askedByFunction, EnclosingFunction(item.Loop) ?? item.Top, item.Guard, item.Loop);
            }

            var engines = new Dictionary<IOperation, MethodFacts?>();
            foreach (var index in indices)
            {
                LoopCandidate candidate = ordered[index];
                using var limitScope = AnalysisLimits.Enter(state.LimitsFor(candidate.Block.Syntax.SyntaxTree));
                MethodFacts? FactsFor(IOperation operation)
                {
                    IOperation function = EnclosingFunction(operation) ?? candidate.Top;
                    if (!engines.TryGetValue(function, out MethodFacts? facts))
                    {
                        askedByFunction.TryGetValue(function, out List<IOperation>? asked);
                        facts = CreateCurrentFacts(function, candidate.Owner, state, asked);
                        engines[function] = facts;
                    }

                    return facts;
                }

                hoistable[index] = IsInvariantAndHoistable(state.Compilation, candidate.Guard, candidate.Loop, () => FactsFor(candidate.Loop), state.CurrentFacts);
            }

            return true;
        }

        private sealed record LoopCandidate(IOperation Block, IOperation Top, ISymbol Owner, GuardSite Guard, ILoopOperation Loop);

        private static IOperation? EnclosingFunction(IOperation operation)
        {
            for (IOperation? parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return parent;
                }
            }

            return null;
        }

        private static IMethodSymbol? FunctionSymbolOf(IOperation function, ISymbol owner) =>
            function switch
            {
                IAnonymousFunctionOperation lambda => lambda.Symbol,
                ILocalFunctionOperation local => local.Symbol,
                _ => owner as IMethodSymbol,
            };

        private static void AddLoopAsked(Dictionary<IOperation, List<IOperation>> askedByFunction, IOperation function, GuardSite guard, ILoopOperation loop)
        {
            if (!askedByFunction.TryGetValue(function, out List<IOperation>? list))
            {
                list = new List<IOperation>();
                askedByFunction[function] = list;
            }

            list.Add(guard.Operation);
            list.Add(loop);
            list.Add(loop.Body);
            switch (loop)
            {
                case IWhileLoopOperation { Condition: { } whileCondition }:
                    list.Add(whileCondition);
                    break;
                case IForLoopOperation { Condition: { } forCondition }:
                    list.Add(forCondition);
                    break;
                case IForEachLoopOperation forEach:
                    list.Add(forEach.Collection);
                    break;
                default:
                    break;
            }
        }

        private static MethodFacts? CreateCurrentFacts(IOperation function, ISymbol owner, UggCompilationState state, IReadOnlyList<IOperation>? asked)
        {
            if (FunctionSymbolOf(function, owner) is not { } symbol)
            {
                return null;
            }

            MethodFacts? facts = state.GetOrCreateCurrentStrictMethodFacts(symbol, function, asked);
            return facts is { Converged: true } ? facts : null;
        }

        /// <summary>The innermost loop whose body holds the operation, without leaving a lambda or local function.</summary>
        private static ILoopOperation? InnermostLoop(IOperation operation)
        {
            var child = operation;
            for (var parent = child.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return null;
                }

                if (parent is ILoopOperation loop && ReferenceEquals(loop.Body, child))
                {
                    return loop;
                }

                child = parent;
            }

            return null;
        }

        private static bool IsInvariantAndHoistable(Compilation compilation, GuardSite guard, ILoopOperation loop, Func<MethodFacts?> factsProvider, ISymbolFacts? symbolFacts = null)
        {
            // A catch clause has no condition to read.
            if (guard.FireConditionParts.IsEmpty)
            {
                return false;
            }

            var reads = ConditionReads.Of(guard, symbolFacts);
            if (!reads.IsPure)
            {
                return false;
            }

            var writes = LoopWrites.Of(loop, symbolFacts);
            bool conditionInvariant = !reads.Symbols.Any(writes.Writes)
                && !reads.ArrayElementTypes.Any(writes.WritesArrayElementOf)
                && !(reads.ReadsFieldOrProperty && writes.HasUnknownCall);
            if (!conditionInvariant || IsInsideProtectedRegionOfLoop(guard.Node, loop.Body.Syntax))
            {
                return false;
            }

            if (guard.Kind == GuardKind.Clamp)
            {
                if (!ExpressionReadsAreInvariant(guard.Operation, writes))
                {
                    return false;
                }

                return ClampCannotThrow(guard.Operation, loop, factsProvider)
                    || (RunsBeforeAnyExitOrThrow(compilation, guard, loop, factsProvider) && SafeOnZeroTrips(compilation, guard, loop, factsProvider));
            }

            return DivertingActionIsHoistable(compilation, guard, loop, writes, symbolFacts)
                && RunsBeforeAnyExitOrThrow(compilation, guard, loop, factsProvider, symbolFacts)
                && SafeOnZeroTrips(compilation, guard, loop, factsProvider);
        }

        private static bool IsInsideProtectedRegionOfLoop(SyntaxNode guardNode, SyntaxNode loopBodySyntax) =>
            SameGuardInMethod.ProtectedRegionOf(guardNode) is { } region && loopBodySyntax.Span.Contains(region.Span);

        private static bool DivertingActionIsHoistable(Compilation compilation, GuardSite guard, ILoopOperation loop, LoopWrites writes, ISymbolFacts? symbolFacts)
        {
            switch (guard.Operation)
            {
                case IInvocationOperation { Parent: IExpressionStatementOperation } when guard.Kind == GuardKind.Refuse:
                    return true;
                case IConditionalOperation conditional when guard.Node is IfStatementSyntax:
                    IOperation? diverting = guard.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
                    return diverting is not null && IfBranchIsHoistable(compilation, guard, diverting, loop, writes, symbolFacts);
                case ICoalesceOperation or IConditionalOperation when guard.Kind == GuardKind.Refuse:
                    return !ReadsLoopWrittenSymbol(guard.Operation, writes);
                default:
                    return false;
            }
        }

        private static bool IfBranchIsHoistable(Compilation compilation, GuardSite guard, IOperation diverting, ILoopOperation loop, LoopWrites writes, ISymbolFacts? symbolFacts)
        {
            // UGG override: UGG7001
            // Why: the source of the 1 is the meaning of "a block of one statement": a braced single-statement guard branch unwraps to its lone statement; no .NET symbol or setting defines this AST shape.
            IOperation single = diverting is IBlockOperation { Operations: [var only] } ? only : diverting;
            if (guard.Kind == GuardKind.Refuse)
            {
                if (single is IThrowOperation thrown)
                {
                    return thrown.Exception is null || ThrownExpressionIsPureAndInvariant(compilation, thrown.Exception, writes, symbolFacts);
                }

                return single is IExpressionStatementOperation { Operation: IInvocationOperation call }
                    && PureCalls.IsAllowed(call, symbolFacts, compilation)
                    && ExpressionIsPureAndInvariant(compilation, call, writes, symbolFacts);
            }

            if (single is IReturnOperation { Kind: OperationKind.Return } returned)
            {
                return returned.ReturnedValue is null || ExpressionIsPureAndInvariant(compilation, returned.ReturnedValue, writes, symbolFacts);
            }

            return guard.Kind == GuardKind.Replace && FallThroughReplaceIsHoistable(compilation, guard, diverting, loop, writes, symbolFacts);
        }

        private static bool ThrownExpressionIsPureAndInvariant(Compilation compilation, IOperation exception, LoopWrites writes, ISymbolFacts? symbolFacts)
        {
            IOperation? stripped = ValidityTests.StripConversions(exception);
            if (stripped is IObjectCreationOperation creation)
            {
                return (creation.Initializer is null || creation.Initializer.Initializers.IsEmpty)
                    && creation.Arguments.All(argument => ExpressionIsPureAndInvariant(compilation, argument.Value, writes, symbolFacts));
            }

            return ExpressionIsPureAndInvariant(compilation, exception, writes, symbolFacts);
        }

        private static bool FallThroughReplaceIsHoistable(Compilation compilation, GuardSite guard, IOperation diverting, ILoopOperation loop, LoopWrites writes, ISymbolFacts? symbolFacts)
        {
            ImmutableArray<IOperation> statements = diverting is IBlockOperation block ? block.Operations : ImmutableArray.Create(diverting);
            if (statements.IsEmpty)
            {
                return false;
            }

            var writtenOutsideGuard = WrittenSymbols.Of(loop, new HashSet<IOperation> { guard.Operation });
            var targets = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (IOperation statement in statements)
            {
                if (statement is not IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment }
                    || SymbolOf(assignment.Target) is not { } target
                    || LoopDeclares(loop, target)
                    || writtenOutsideGuard.Contains(target)
                    || !ExpressionIsPureAndInvariant(compilation, assignment.Value, writes, symbolFacts)
                    || ReadsSymbol(assignment.Value, target))
                {
                    return false;
                }

                targets.Add(target);
            }

            // Nothing in the loop body before the guard may read a target that hoisting would overwrite earlier.
            foreach (IOperation node in loop.Body.DescendantsAndSelf())
            {
                if (node.Syntax.Span.End <= guard.Node.SpanStart
                    && SymbolOf(node) is { } read
                    && targets.Contains(read))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool LoopDeclares(ILoopOperation loop, ISymbol symbol) =>
            symbol is ILocalSymbol local
            && local.DeclaringSyntaxReferences.Length > 0
            && loop.Syntax.Span.Contains(local.DeclaringSyntaxReferences[0].Span);

        private static bool ExpressionIsPureAndInvariant(Compilation compilation, IOperation expression, LoopWrites writes, ISymbolFacts? symbolFacts = null)
        {
            foreach (IOperation node in expression.DescendantsAndSelf())
            {
                bool impure = node switch
                {
                    IInvocationOperation invocation => !PureCalls.IsAllowed(invocation, symbolFacts, compilation),
                    IAssignmentOperation or IIncrementOrDecrementOperation or IAwaitOperation or IObjectCreationOperation
                        or IAnonymousFunctionOperation or IDynamicInvocationOperation or IDynamicObjectCreationOperation => true,
                    IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } => true,
                    IFieldReferenceOperation { Field.IsVolatile: true } => true,
                    _ => false,
                };
                if (impure)
                {
                    return false;
                }
            }

            return ExpressionReadsAreInvariant(expression, writes);
        }

        private static bool ExpressionReadsAreInvariant(IOperation expression, LoopWrites writes)
        {
            foreach (IOperation node in expression.DescendantsAndSelf())
            {
                switch (node)
                {
                    case ILocalReferenceOperation local when writes.Writes(local.Local):
                    case IParameterReferenceOperation parameter when writes.Writes(parameter.Parameter):
                        return false;
                    case IFieldReferenceOperation field
                        when writes.Writes(field.Field.OriginalDefinition) || (!field.Field.IsReadOnly && writes.HasUnknownCall):
                        return false;
                    case IPropertyReferenceOperation property
                        when writes.Writes(property.Property) || (!IsGetOnlyAutoProperty(property.Property) && writes.HasUnknownCall):
                        return false;
                    case IArrayElementReferenceOperation { ArrayReference.Type: IArrayTypeSymbol array }
                        when writes.WritesArrayElementOf(array.ElementType):
                        return false;
                    default:
                        break;
                }
            }

            return true;
        }

        private static bool ReadsLoopWrittenSymbol(IOperation operation, LoopWrites writes)
        {
            foreach (IOperation node in operation.DescendantsAndSelf())
            {
                if (!node.ConstantValue.HasValue && SymbolOf(node) is { } symbol && writes.Writes(symbol))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ReadsSymbol(IOperation operation, ISymbol target) =>
            operation.DescendantsAndSelf().Any(node => !node.ConstantValue.HasValue && SymbolOf(node) is { } symbol && SymbolEqualityComparer.Default.Equals(symbol, target));

        private static ISymbol? SymbolOf(IOperation operation) =>
            operation switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field.OriginalDefinition,
                IPropertyReferenceOperation property => property.Property.OriginalDefinition,
                _ => null,
            };

        private static bool IsGetOnlyAutoProperty(IPropertySymbol property) =>
            property.SetMethod is null
            && property.ContainingType is { } owner
            && owner.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property.OriginalDefinition));

        private static bool ClampCannotThrow(IOperation clampOperation, ILoopOperation loop, Func<MethodFacts?> factsProvider)
        {
            MethodFacts? facts = null;
            FactState? preState = null;
            var loadedFacts = false;
            FactState? GetPreState()
            {
                if (!loadedFacts)
                {
                    loadedFacts = true;
                    facts = factsProvider();
                    preState = facts?.PreHeaderFacts(loop);
                }

                return preState;
            }

            foreach (IOperation node in clampOperation.DescendantsAndSelf())
            {
                if (ReferenceEquals(node, clampOperation) && node is IInvocationOperation)
                {
                    continue;
                }

            }

            if (clampOperation is IInvocationOperation call && Guards.ClampCalls.IsClamp(call))
            {
                IOperation? minOp = call.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == ClampMinOrdinal)?.Value;
                IOperation? maxOp = call.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == ClampMaxOrdinal)?.Value;
                if (minOp is null || maxOp is null)
                {
                    return false;
                }

                if (ConstantMinAtMostMax(minOp, maxOp))
                {
                    return true;
                }

                FactState? state = GetPreState();
                return facts is not null
                    && state is { IsBottom: false }
                    && facts.AssumeRelation(state, minOp, BinaryOperatorKind.GreaterThan, maxOp, truth: true).IsBottom;
            }

            return true;
        }

        private static bool ConstantMinAtMostMax(IOperation minOp, IOperation maxOp) =>
            minOp.ConstantValue.HasValue
            && maxOp.ConstantValue.HasValue
            && ConstantReads.CompareNumbers(minOp.ConstantValue.Value, maxOp.ConstantValue.Value) is <= 0;

        private static bool RunsBeforeAnyExitOrThrow(Compilation compilation, GuardSite guard, ILoopOperation loop, Func<MethodFacts?> factsProvider, ISymbolFacts? symbolFacts = null)
        {
            ImmutableArray<IOperation> statements = loop.Body is IBlockOperation block ? block.Operations : ImmutableArray.Create(loop.Body);
            MethodFacts? facts = null;
            FactState? bodyEntry = null;
            var loaded = false;
            (MethodFacts? Facts, FactState? State) LazyBodyState()
            {
                if (!loaded)
                {
                    loaded = true;
                    facts = factsProvider();
                    bodyEntry = facts?.FactsBefore(loop.Body);
                }

                return (facts, bodyEntry);
            }

            foreach (IOperation statement in statements)
            {
                // UGG override: UGG3002
                // Why: the statements after the one that holds the guard are not scanned; they run after the guard, so they cannot bypass it; the order inside the holding statement is checked right here by GuardRunsUnconditionallyFirstInStatement.
                if (statement.Syntax.Span.Contains(guard.Node.Span))
                {
                    return GuardRunsUnconditionallyFirstInStatement(compilation, guard, statement, LazyBodyState);
                }

                if (!StatementBeforeGuardIsInert(compilation, statement, loop, LazyBodyState, symbolFacts))
                {
                    return false;
                }
            }

            return false;
        }

        /// <summary>
        /// A statement of the loop body that runs before the guard's statement may not exit the loop body (break, continue, return, throw,
        /// goto, yield), may not throw, and may have no effect another reader could see: moving the guard up would skip the exit
        /// or run the guard ahead of the effect. It may write only locals declared inside the loop, and call only pure methods.
        /// </summary>
        private static bool StatementBeforeGuardIsInert(Compilation compilation, 
            IOperation statement,
            ILoopOperation loop,
            Func<(MethodFacts? Facts, FactState? State)> stateProvider,
            ISymbolFacts? symbolFacts)
        {
            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IVariableDeclaratorOperation or IVariableDeclarationOperation or IVariableDeclarationGroupOperation
                        or IExpressionStatementOperation or IBlockOperation or IEmptyOperation or IConditionalOperation:
                        break;
                    case IAssignmentOperation assignment:
                        if (SymbolOf(assignment.Target) is not ILocalSymbol assigned || !LoopDeclares(loop, assigned))
                        {
                            return false;
                        }

                        break;
                    case IIncrementOrDecrementOperation increment:
                        if (SymbolOf(increment.Target) is not ILocalSymbol incremented || !LoopDeclares(loop, incremented))
                        {
                            return false;
                        }

                        break;
                    case IInvocationOperation call:
                        if (!PureCalls.IsAllowed(call, symbolFacts, compilation) || NodeCanThrow(compilation, call, stateProvider))
                        {
                            return false;
                        }

                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out }:
                    case IObjectCreationOperation or IAnonymousFunctionOperation or ILocalFunctionOperation or ILoopOperation
                        or ITryOperation or ILockOperation or IUsingOperation or ISwitchOperation or IAwaitOperation
                        or IThrowOperation or IReturnOperation or IBranchOperation or ILabeledOperation or IDynamicInvocationOperation
                        or IDynamicObjectCreationOperation:
                        return false;
                    default:
                        if (NodeCanThrow(compilation, node, stateProvider) || node is IFieldReferenceOperation { Field.IsVolatile: true })
                        {
                            return false;
                        }

                        break;
                }
            }

            return true;
        }

        private static bool GuardRunsUnconditionallyFirstInStatement(Compilation compilation, 
            GuardSite guard,
            IOperation statement,
            Func<(MethodFacts? Facts, FactState? State)> stateProvider)
        {
            if (ReferenceEquals(statement, guard.Operation)
                || (statement is IExpressionStatementOperation expression && ReferenceEquals(expression.Operation, guard.Operation)))
            {
                return true;
            }

            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                bool canBypass = node.Kind is OperationKind.Conditional or OperationKind.Coalesce or OperationKind.CoalesceAssignment
                    or OperationKind.ConditionalAccess or OperationKind.SwitchExpression or OperationKind.AnonymousFunction
                    or OperationKind.LocalFunction or OperationKind.Throw or OperationKind.Return or OperationKind.Branch
                    || node is ILoopOperation
                    || node is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr };
                if (canBypass && !node.Syntax.Span.Contains(guard.Operation.Syntax.Span))
                {
                    return false;
                }

                if (canBypass && node.Syntax.Span.Contains(guard.Operation.Syntax.Span))
                {
                    // Guard is nested inside a short-circuiting or conditional expression; only safe if it is the condition/left side evaluated first.
                    bool runsFirst = node switch
                    {
                        IConditionalOperation cond => cond.Condition.Syntax.Span.Contains(guard.Operation.Syntax.Span),
                        ICoalesceOperation coal => coal.Value.Syntax.Span.Contains(guard.Operation.Syntax.Span),
                        IBinaryOperation bin => bin.LeftOperand.Syntax.Span.Contains(guard.Operation.Syntax.Span),
                        _ => false,
                    };
                    if (!runsFirst)
                    {
                        return false;
                    }
                }

                if (node.Syntax.Span.End <= guard.Operation.Syntax.SpanStart
                    && (NodeCanThrow(compilation, node, stateProvider)
                        || (node is IInvocationOperation earlierCall && !PureCalls.IsAllowed(earlierCall))))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool SafeOnZeroTrips(Compilation compilation, GuardSite guard, ILoopOperation loop, Func<MethodFacts?> factsProvider) =>
            LoopEntersAtLeastOnce(compilation, loop, factsProvider) || GuardCannotFireOnZeroTrip(compilation, guard, loop, factsProvider);

        private static bool GuardCannotFireOnZeroTrip(Compilation compilation, GuardSite guard, ILoopOperation loop, Func<MethodFacts?> factsProvider)
        {
            if (factsProvider() is not { } facts || ZeroTripStateOf(compilation, loop, facts, factsProvider) is not { } zeroTrip)
            {
                return false;
            }

            if (zeroTrip.IsBottom)
            {
                return true;
            }

            // The hoisted condition runs where the original never ran it: on the zero-trip path it must be proven not to throw and to have no effect.
            foreach (IOperation partOp in guard.FireConditionParts)
            {
                foreach (IOperation node in partOp.DescendantsAndSelf())
                {
                    if (NodeCanThrow(compilation, node, () => (facts, zeroTrip))
                        || (node is IInvocationOperation call && !PureCalls.IsAllowed(call))
                        || node is IAssignmentOperation or IIncrementOrDecrementOperation or IAwaitOperation or IObjectCreationOperation
                        || node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out }
                        || node is IFieldReferenceOperation { Field.IsVolatile: true })
                    {
                        return false;
                    }
                }
            }

            ImmutableArray<FirePart> parts = FireParts.Build(guard);
            if (parts.IsEmpty)
            {
                return false;
            }

            var context = new ProofContext(facts);
            try
            {
                return parts.All(part => part.Assume(context, zeroTrip, truth: true).IsBottom);
            }
            catch (ProofBudgetException)
            {
                Budgets.CountClassOneExhausted(guard.Operation.Syntax);
                return false;
            }
        }

        private static FactState? ZeroTripStateOf(Compilation compilation, ILoopOperation loop, MethodFacts facts, Func<MethodFacts?> factsProvider)
        {
            switch (loop)
            {
                case IWhileLoopOperation { ConditionIsTop: false }:
                    return facts.EntryState.AsBottom();
                case IWhileLoopOperation { ConditionIsTop: true, Condition: { } whileCond }:
                    return facts.PreHeaderFacts(whileCond) is { IsBottom: false } preWhile
                        && !whileCond.DescendantsAndSelf().Any(node => NodeCanThrow(compilation, node, () => (facts, preWhile)))
                            ? facts.Assume(preWhile, whileCond, truth: false)
                            : null;
                case IForLoopOperation { Condition: { } forCond } forLoop when ForBeforeCannotThrow(compilation, forLoop, factsProvider):
                    return facts.PreHeaderFacts(forCond) is { IsBottom: false } preFor
                        && !forCond.DescendantsAndSelf().Any(node => NodeCanThrow(compilation, node, () => (facts, preFor)))
                            ? facts.Assume(preFor, forCond, truth: false)
                            : null;
                case IForEachLoopOperation forEach:
                    return ZeroTripForEachState(compilation, forEach, facts);
                default:
                    return null;
            }
        }

        private static bool IsKnownNonThrowingSequence(ITypeSymbol? collectionType, Compilation? compilation) =>
            collectionType is not null
            && (collectionType is IArrayTypeSymbol
                || collectionType.SpecialType == SpecialType.System_String
                || (collectionType.TypeKind != TypeKind.Interface && compilation is not null && DotNetAssemblies.ShipsWithSdk(compilation, collectionType)));

        private static FactState? ZeroTripForEachState(Compilation compilation, IForEachLoopOperation forEach, MethodFacts facts)
        {
            ITypeSymbol? collectionType = forEach.Collection.Type;
            bool knownSequence = IsKnownNonThrowingSequence(collectionType, WellKnown.CompilationOf(forEach));
            if (!knownSequence || collectionType is null || facts.PreHeaderFacts(forEach.Collection) is not { IsBottom: false } preState)
            {
                return null;
            }

            if (forEach.Collection.DescendantsAndSelf().Any(node => NodeCanThrow(compilation, node, () => (facts, preState))))
            {
                return null;
            }

            ValueFact collectionFact = facts.Evaluate(preState, forEach.Collection);
            return collectionType.IsValueType || collectionFact.Nullness == NullState.NotNull ? preState : null;
        }

        private static bool LoopEntersAtLeastOnce(Compilation compilation, ILoopOperation loop, Func<MethodFacts?> factsProvider)
        {
            switch (loop)
            {
                case IWhileLoopOperation { ConditionIsTop: false } doLoop:
                    return factsProvider() is not { } doFacts || doFacts.PreHeaderFacts(doLoop) is not { IsBottom: true };
                case IWhileLoopOperation { ConditionIsTop: true } whileLoop:
                    return ConditionHoldsOnEntry(compilation, whileLoop.Condition, factsProvider);
                case IForLoopOperation forLoop:
                    return ForBeforeCannotThrow(compilation, forLoop, factsProvider) && ConditionHoldsOnEntry(compilation, forLoop.Condition, factsProvider);
                case IForEachLoopOperation forEach:
                    return ForEachEntersAtLeastOnce(compilation, forEach, factsProvider);
                default:
                    return false;
            }
        }

        private static bool ForBeforeCannotThrow(Compilation compilation, IForLoopOperation forLoop, Func<MethodFacts?> factsProvider)
        {
            if (forLoop.Before.IsEmpty)
            {
                return true;
            }

            MethodFacts? facts = factsProvider();
            FactState? preState = facts?.PreHeaderFacts(forLoop);
            return forLoop.Before.All(op =>
                StatementSafety.IsStraightLine(op)
                && !op.DescendantsAndSelf().Any(node => NodeCanThrow(compilation, node, () => (facts, preState))));
        }

        private static bool ConditionHoldsOnEntry(Compilation compilation, IOperation? condition, Func<MethodFacts?> factsProvider)
        {
            if (condition is null)
            {
                return true;
            }

            if (condition.ConstantValue is { HasValue: true, Value: bool constant })
            {
                return constant;
            }

            return factsProvider() is { } facts
                && facts.PreHeaderFacts(condition) is { IsBottom: false } preState
                && !condition.DescendantsAndSelf().Any(node => NodeCanThrow(compilation, node, () => (facts, preState)))
                && facts.Assume(preState, condition, truth: false).IsBottom;
        }

        private static bool ForEachEntersAtLeastOnce(Compilation compilation, IForEachLoopOperation forEach, Func<MethodFacts?> factsProvider)
        {
            ITypeSymbol? collectionType = forEach.Collection.Type;
            bool knownSequence = IsKnownNonThrowingSequence(collectionType, WellKnown.CompilationOf(forEach));
            if (!knownSequence || collectionType is null || factsProvider() is not { } facts)
            {
                return false;
            }

            if (facts.PreHeaderFacts(forEach.Collection) is not { IsBottom: false } preState
                || forEach.Collection.DescendantsAndSelf().Any(node => NodeCanThrow(compilation, node, () => (facts, preState))))
            {
                return false;
            }

            ValueFact collectionFact = facts.Evaluate(preState, forEach.Collection);
            return (collectionType.IsValueType || collectionFact.Nullness == NullState.NotNull)
                && collectionFact.Length.Lo is > 0;
        }

        private static bool NodeCanThrow(Compilation compilation, IOperation node, Func<(MethodFacts? Facts, FactState? State)> stateProvider)
        {
            switch (node)
            {
                case IFieldReferenceOperation { Instance: { } fieldInstance } when fieldInstance is not IInstanceReferenceOperation:
                    return !InstanceIsKnownNonNull(fieldInstance, stateProvider);
                case IPropertyReferenceOperation propRef
                    when !propRef.Property.IsIndexer
                        && propRef.Instance is { } propInstance
                        && propInstance is not IInstanceReferenceOperation
                        && (FactCalls.IsLibraryProperty(propRef.Property, compilation) || FactCalls.IsPlainAutoProperty(propRef.Property, compilation)):
                    return !InstanceIsKnownNonNull(propInstance, stateProvider);
                default:
                    return StatementSafety.CanThrow(node);
            }
        }

        private static bool InstanceIsKnownNonNull(IOperation instance, Func<(MethodFacts? Facts, FactState? State)> stateProvider)
        {
            if (instance.Type is { IsValueType: true })
            {
                return true;
            }

            var (facts, state) = stateProvider();
            return facts is not null && state is { IsBottom: false } && facts.Evaluate(state, instance).Nullness == NullState.NotNull;
        }

        private static Diagnostic CreateDiagnostic(GuardSite guard, ILoopOperation loop)
        {
            var line = loop.Syntax.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
            var names = ReadNames(guard);
            // UGG override: UGG7001
            // Why: the source of the 1 and the 2 is English grammar in the approved message text: "it" for one name, "them" for several, " and " between exactly two; the count is names.Count of this loop's reads.
            var reads = names.Count == 0
                ? "the loop never writes the values it reads"
                : "it reads only " + string.Join(names.Count == 2 ? " and " : ", ", names) + ", and the loop never writes " + (names.Count == 1 ? "it" : "them");
            return Diagnostic.Create(
                UggDescriptors.LoopInvariant,
                guard.Location,
                string.Format(
                    CultureInfo.InvariantCulture,
                    "'{0}' gives the same answer on every pass: {1}. Move it before the loop at line {2}.",
                    guard.ConditionText,
                    reads,
                    line));
        }

        // The variables, parameters and fields the condition reads, by name: for 'options.Strict' that is options.
        private static List<string> ReadNames(GuardSite guard)
        {
            var roots = guard.FireConditionParts.IsEmpty ? new[] { guard.Operation } : guard.FireConditionParts.ToArray();
            var names = new List<string>();
            foreach (var root in roots)
            {
                foreach (var node in root.DescendantsAndSelf())
                {
                    string? name = node switch
                    {
                        ILocalReferenceOperation local => local.Local.Name,
                        IParameterReferenceOperation parameter => parameter.Parameter.Name,
                        IFieldReferenceOperation { Instance: null or IInstanceReferenceOperation, Field.IsConst: false } field => field.Field.Name,
                        IPropertyReferenceOperation { Instance: null or IInstanceReferenceOperation } property => property.Property.Name,
                        _ => null,
                    };
                    if (name is not null && !names.Contains(name))
                    {
                        names.Add(name);
                    }
                }
            }

            return names;
        }
    }
}
