using System;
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
            context.RegisterOperationBlockAction(blockContext => AnalyzeBlocks(blockContext, state));

        private static void AnalyzeBlocks(OperationBlockAnalysisContext context, UggCompilationState state)
        {
            using var dials = state.Dials.Enter();
            foreach (var block in context.OperationBlocks)
            {
                if (!state.IsAnalyzed(block.Syntax.SyntaxTree) || block.SemanticModel is not { } model)
                {
                    continue;
                }

                var (guards, _) = state.FindGuards(block, model, context.OwningSymbol);
                if (guards.IsEmpty || !guards.Any(guard => InnermostLoop(guard.Operation) is not null))
                {
                    continue;
                }

                IOperation top = block;
                while (top.Parent is { } parent)
                {
                    top = parent;
                }

                var engines = new Dictionary<IOperation, MethodFacts?>();
                MethodFacts? FactsFor(IOperation operation)
                {
                    IOperation function = EnclosingFunction(operation) ?? top;
                    if (!engines.TryGetValue(function, out MethodFacts? facts))
                    {
                        facts = CreateFacts(function, context.OwningSymbol, state);
                        engines[function] = facts;
                    }

                    return facts;
                }

                foreach (var guard in guards)
                {
                    if (InnermostLoop(guard.Operation) is { } loop && IsInvariantAndHoistable(guard, loop, () => FactsFor(loop), state.Facts))
                    {
                        state.Sink.Report(CreateDiagnostic(guard, loop), context.ReportDiagnostic);
                    }
                }
            }
        }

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

        private static MethodFacts? CreateFacts(IOperation function, ISymbol owner, UggCompilationState state)
        {
            IMethodSymbol? symbol = function switch
            {
                IAnonymousFunctionOperation lambda => lambda.Symbol,
                ILocalFunctionOperation local => local.Symbol,
                _ => owner as IMethodSymbol,
            };
            if (symbol is null)
            {
                return null;
            }

            MethodFacts? facts = state.GetOrCreateStrictMethodFacts(symbol, function);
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

        private static bool IsInvariantAndHoistable(GuardSite guard, ILoopOperation loop, Func<MethodFacts?> factsProvider, ISymbolFacts? symbolFacts = null)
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
                    || (RunsBeforeAnyExitOrThrow(guard, loop, factsProvider) && SafeOnZeroTrips(guard, loop, factsProvider));
            }

            return DivertingActionIsHoistable(guard, loop, writes, symbolFacts)
                && RunsBeforeAnyExitOrThrow(guard, loop, factsProvider, symbolFacts)
                && SafeOnZeroTrips(guard, loop, factsProvider);
        }

        private static bool IsInsideProtectedRegionOfLoop(SyntaxNode guardNode, SyntaxNode loopBodySyntax) =>
            SameGuardInMethod.ProtectedRegionOf(guardNode) is { } region && loopBodySyntax.Span.Contains(region.Span);

        private static bool DivertingActionIsHoistable(GuardSite guard, ILoopOperation loop, LoopWrites writes, ISymbolFacts? symbolFacts)
        {
            switch (guard.Operation)
            {
                case IInvocationOperation { Parent: IExpressionStatementOperation } when guard.Kind == GuardKind.Refuse:
                    return true;
                case IConditionalOperation conditional when guard.Node is IfStatementSyntax:
                    IOperation? diverting = guard.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
                    return diverting is not null && IfBranchIsHoistable(guard, diverting, loop, writes, symbolFacts);
                case ICoalesceOperation or IConditionalOperation when guard.Kind == GuardKind.Refuse:
                    return !ReadsLoopWrittenSymbol(guard.Operation, writes);
                default:
                    return false;
            }
        }

        private static bool IfBranchIsHoistable(GuardSite guard, IOperation diverting, ILoopOperation loop, LoopWrites writes, ISymbolFacts? symbolFacts)
        {
            IOperation single = diverting is IBlockOperation { Operations: [var only] } ? only : diverting;
            if (guard.Kind == GuardKind.Refuse)
            {
                if (single is IThrowOperation thrown)
                {
                    return thrown.Exception is null || ThrownExpressionIsPureAndInvariant(thrown.Exception, writes, symbolFacts);
                }

                return single is IExpressionStatementOperation { Operation: IInvocationOperation call }
                    && PureCalls.IsAllowed(call, symbolFacts)
                    && ExpressionIsPureAndInvariant(call, writes, symbolFacts);
            }

            if (single is IReturnOperation { Kind: OperationKind.Return } returned)
            {
                return returned.ReturnedValue is null || ExpressionIsPureAndInvariant(returned.ReturnedValue, writes, symbolFacts);
            }

            return guard.Kind == GuardKind.Replace && FallThroughReplaceIsHoistable(guard, diverting, loop, writes, symbolFacts);
        }

        private static bool ThrownExpressionIsPureAndInvariant(IOperation exception, LoopWrites writes, ISymbolFacts? symbolFacts)
        {
            IOperation? stripped = ValidityTests.StripConversions(exception);
            if (stripped is IObjectCreationOperation creation)
            {
                return (creation.Initializer is null || creation.Initializer.Initializers.IsEmpty)
                    && creation.Arguments.All(argument => ExpressionIsPureAndInvariant(argument.Value, writes, symbolFacts));
            }

            return ExpressionIsPureAndInvariant(exception, writes, symbolFacts);
        }

        private static bool FallThroughReplaceIsHoistable(GuardSite guard, IOperation diverting, ILoopOperation loop, LoopWrites writes, ISymbolFacts? symbolFacts)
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
                    || !ExpressionIsPureAndInvariant(assignment.Value, writes, symbolFacts)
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

        private static bool ExpressionIsPureAndInvariant(IOperation expression, LoopWrites writes, ISymbolFacts? symbolFacts = null)
        {
            foreach (IOperation node in expression.DescendantsAndSelf())
            {
                bool impure = node switch
                {
                    IInvocationOperation invocation => !PureCalls.IsAllowed(invocation, symbolFacts),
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
                // UGG override: UGG3002
                // Drop: a compile-time constant is not looked at for variables the loop writes.
                // Trace: a constant reads no variable, so it can never make the guard vary between iterations; nothing needs to show it.
                if (node.ConstantValue.HasValue)
                {
                    continue;
                }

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

                // UGG override: UGG3002
                // Drop: a clamp whose sub-operation can throw is not offered for hoisting.
                // Trace: the clamp stays where it is and is reported as it is today; hoisting it could move a throw, so UGG says less, never more.
                if (NodeCanThrow(node, () => (facts, GetPreState())))
                {
                    return false;
                }
            }

            if (clampOperation is IInvocationOperation { TargetMethod.Name: "Clamp" } call)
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

        private static bool RunsBeforeAnyExitOrThrow(GuardSite guard, ILoopOperation loop, Func<MethodFacts?> factsProvider, ISymbolFacts? symbolFacts = null)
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
                // Drop: the statements after the one that holds the guard are not scanned.
                // Trace: they run after the guard, so they cannot bypass it; the order inside the holding statement is checked right here by GuardRunsUnconditionallyFirstInStatement.
                if (statement.Syntax.Span.Contains(guard.Node.Span))
                {
                    return GuardRunsUnconditionallyFirstInStatement(guard, statement, LazyBodyState);
                }

                // UGG override: UGG3002
                // Drop: a guard that an earlier statement can bypass (exit, branch or throw) is not offered for hoisting.
                // Trace: the guard stays and is reported as it is today; hoisting it would make it run when the loop would have left first, so UGG says less, never more.
                if (!StatementSafety.IsStraightLine(statement)
                    || StatementHasObservablePreGuardEffect(statement, loop, symbolFacts)
                    || statement.DescendantsAndSelf().Any(node => NodeCanThrow(node, LazyBodyState)))
                {
                    return false;
                }
            }

            return false;
        }

        private static bool StatementHasObservablePreGuardEffect(IOperation statement, ILoopOperation loop, ISymbolFacts? symbolFacts)
        {
            foreach (IOperation node in statement.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IInvocationOperation invocation when !PureCalls.IsAllowed(invocation, symbolFacts):
                    case IObjectCreationOperation or IArrayCreationOperation or IDynamicInvocationOperation or IDynamicObjectCreationOperation:
                        return true;
                    case IAssignmentOperation assignment:
                        if (SymbolOf(assignment.Target) is not ILocalSymbol writtenLocal || !LoopDeclares(loop, writtenLocal))
                        {
                            return true;
                        }

                        break;
                    case IIncrementOrDecrementOperation increment:
                        if (SymbolOf(increment.Target) is not ILocalSymbol incrementedLocal || !LoopDeclares(loop, incrementedLocal))
                        {
                            return true;
                        }

                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                        if (SymbolOf(argument.Value) is not ILocalSymbol outLocal || !LoopDeclares(loop, outLocal))
                        {
                            return true;
                        }

                        break;
                    default:
                        break;
                }
            }

            return false;
        }

        private static bool GuardRunsUnconditionallyFirstInStatement(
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
                // UGG override: UGG3002
                // Drop: the guard's own operation and what it contains are not tested as things that bypass the guard.
                // Trace: they are the guard, not something around it; the guard's own condition is checked separately by GuardCannotFireOnZeroTrip and ClampCannotThrow.
                if (ReferenceEquals(node, guard.Operation) || guard.Operation.Syntax.Span.Contains(node.Syntax.Span))
                {
                    continue;
                }

                bool canBypass = node.Kind is OperationKind.Conditional or OperationKind.Coalesce or OperationKind.CoalesceAssignment
                    or OperationKind.ConditionalAccess or OperationKind.SwitchExpression or OperationKind.AnonymousFunction
                    or OperationKind.LocalFunction or OperationKind.Throw or OperationKind.Return or OperationKind.Branch
                    || node is ILoopOperation
                    || node is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr };
                // UGG override: UGG3002
                // Drop: a guard with a branching or short-circuiting node around it is not offered for hoisting.
                // Trace: the guard may not run on every iteration, so hoisting it would change when it fires; it stays and is reported as it is today, and UGG says less, never more.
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
                    && (NodeCanThrow(node, stateProvider)
                        || (node is IInvocationOperation earlierCall && !PureCalls.IsAllowed(earlierCall))))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool SafeOnZeroTrips(GuardSite guard, ILoopOperation loop, Func<MethodFacts?> factsProvider) =>
            LoopEntersAtLeastOnce(loop, factsProvider) || GuardCannotFireOnZeroTrip(guard, loop, factsProvider);

        private static bool GuardCannotFireOnZeroTrip(GuardSite guard, ILoopOperation loop, Func<MethodFacts?> factsProvider)
        {
            if (factsProvider() is not { } facts || ZeroTripStateOf(loop, facts, factsProvider) is not { } zeroTrip)
            {
                return false;
            }

            if (zeroTrip.IsBottom)
            {
                return true;
            }

            foreach (IOperation partOp in guard.FireConditionParts)
            {
                foreach (IOperation node in partOp.DescendantsAndSelf())
                {
                    if (ReferenceEquals(node, guard.Operation) && node is IInvocationOperation)
                    {
                        continue;
                    }

                    // UGG override: UGG3002
                    // Drop: a guard whose condition can throw when the loop runs zero times is not offered for hoisting.
                    // Trace: hoisting would run the condition on a path that never ran it; the guard stays and is reported as it is today, and UGG says less, never more.
                    if (NodeCanThrow(node, () => (facts, zeroTrip)))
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
                Budgets.CountClassOneExhausted();
                return false;
            }
        }

        private static FactState? ZeroTripStateOf(ILoopOperation loop, MethodFacts facts, Func<MethodFacts?> factsProvider)
        {
            switch (loop)
            {
                case IWhileLoopOperation { ConditionIsTop: false }:
                    return facts.EntryState.AsBottom();
                case IWhileLoopOperation { ConditionIsTop: true, Condition: { } whileCond }:
                    return facts.PreHeaderFacts(whileCond) is { IsBottom: false } preWhile
                        && !whileCond.DescendantsAndSelf().Any(node => NodeCanThrow(node, () => (facts, preWhile)))
                            ? facts.Assume(preWhile, whileCond, truth: false)
                            : null;
                case IForLoopOperation { Condition: { } forCond } forLoop when ForBeforeCannotThrow(forLoop, factsProvider):
                    return facts.PreHeaderFacts(forCond) is { IsBottom: false } preFor
                        && !forCond.DescendantsAndSelf().Any(node => NodeCanThrow(node, () => (facts, preFor)))
                            ? facts.Assume(preFor, forCond, truth: false)
                            : null;
                case IForEachLoopOperation forEach:
                    return ZeroTripForEachState(forEach, facts);
                default:
                    return null;
            }
        }

        private static bool IsKnownNonThrowingSequence(ITypeSymbol? collectionType) =>
            collectionType is not null
            && (collectionType is IArrayTypeSymbol
                || collectionType.SpecialType == SpecialType.System_String
                || (collectionType.TypeKind != TypeKind.Interface && FactTypes.IsInSystemNamespace(collectionType)));

        private static FactState? ZeroTripForEachState(IForEachLoopOperation forEach, MethodFacts facts)
        {
            ITypeSymbol? collectionType = forEach.Collection.Type;
            bool knownSequence = IsKnownNonThrowingSequence(collectionType);
            if (!knownSequence || collectionType is null || facts.PreHeaderFacts(forEach.Collection) is not { IsBottom: false } preState)
            {
                return null;
            }

            if (forEach.Collection.DescendantsAndSelf().Any(node => NodeCanThrow(node, () => (facts, preState))))
            {
                return null;
            }

            ValueFact collectionFact = facts.Evaluate(preState, forEach.Collection);
            return collectionType.IsValueType || collectionFact.Nullness == NullState.NotNull ? preState : null;
        }

        private static bool LoopEntersAtLeastOnce(ILoopOperation loop, Func<MethodFacts?> factsProvider)
        {
            switch (loop)
            {
                case IWhileLoopOperation { ConditionIsTop: false } doLoop:
                    return factsProvider() is not { } doFacts || doFacts.PreHeaderFacts(doLoop) is not { IsBottom: true };
                case IWhileLoopOperation { ConditionIsTop: true } whileLoop:
                    return ConditionHoldsOnEntry(whileLoop.Condition, factsProvider);
                case IForLoopOperation forLoop:
                    return ForBeforeCannotThrow(forLoop, factsProvider) && ConditionHoldsOnEntry(forLoop.Condition, factsProvider);
                case IForEachLoopOperation forEach:
                    return ForEachEntersAtLeastOnce(forEach, factsProvider);
                default:
                    return false;
            }
        }

        private static bool ForBeforeCannotThrow(IForLoopOperation forLoop, Func<MethodFacts?> factsProvider)
        {
            if (forLoop.Before.IsEmpty)
            {
                return true;
            }

            MethodFacts? facts = factsProvider();
            FactState? preState = facts?.PreHeaderFacts(forLoop);
            return forLoop.Before.All(op =>
                StatementSafety.IsStraightLine(op)
                && !op.DescendantsAndSelf().Any(node => NodeCanThrow(node, () => (facts, preState))));
        }

        private static bool ConditionHoldsOnEntry(IOperation? condition, Func<MethodFacts?> factsProvider)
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
                && !condition.DescendantsAndSelf().Any(node => NodeCanThrow(node, () => (facts, preState)))
                && facts.Assume(preState, condition, truth: false).IsBottom;
        }

        private static bool ForEachEntersAtLeastOnce(IForEachLoopOperation forEach, Func<MethodFacts?> factsProvider)
        {
            ITypeSymbol? collectionType = forEach.Collection.Type;
            bool knownSequence = IsKnownNonThrowingSequence(collectionType);
            if (!knownSequence || collectionType is null || factsProvider() is not { } facts)
            {
                return false;
            }

            if (facts.PreHeaderFacts(forEach.Collection) is not { IsBottom: false } preState
                || forEach.Collection.DescendantsAndSelf().Any(node => NodeCanThrow(node, () => (facts, preState))))
            {
                return false;
            }

            ValueFact collectionFact = facts.Evaluate(preState, forEach.Collection);
            return (collectionType.IsValueType || collectionFact.Nullness == NullState.NotNull)
                && collectionFact.Length.Lo is > 0;
        }

        private static bool NodeCanThrow(IOperation node, Func<(MethodFacts? Facts, FactState? State)> stateProvider)
        {
            switch (node)
            {
                case IFieldReferenceOperation { Instance: { } fieldInstance } when fieldInstance is not IInstanceReferenceOperation:
                    return !InstanceIsKnownNonNull(fieldInstance, stateProvider);
                case IPropertyReferenceOperation propRef
                    when !propRef.Property.IsIndexer
                        && propRef.Instance is { } propInstance
                        && propInstance is not IInstanceReferenceOperation
                        && (FactCalls.IsLibraryProperty(propRef.Property) || FactCalls.IsPlainAutoProperty(propRef.Property)):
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
            // Why: the words follow the count of names: "it" for one, "them" for several, " and " for exactly two. The text is approved message text.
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
