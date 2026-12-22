using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The exit-equivalence proof (owner, 15 Dec: a guard that drops nothing is reported as unnecessary). A part of an
    /// <c>if</c> that leaves by <c>return</c>, <c>return value</c> or <c>continue</c> is unnecessary when the code that follows
    /// the guard, run from the state where the part is true, ends in the same way the part's exit does and changes nothing a caller
    /// can see: it writes no field, element or argument, calls nothing outside the operation table, cannot throw, and every
    /// <c>return</c> it can reach gives the very value the exit gives. Every block the run reaches is checked; nothing is read from
    /// the code's shape.
    /// </summary>
    internal static class ExitEquivalence
    {

        /// <summary>The finding for a part whose exit is the same as what the code below does, or null.</summary>
        public static ClassOneFinding? Check(ProofContext context, GuardScope scope, FactState start, FirePart part, IReadOnlyList<FirePart> remaining)
        {
            CounterPartition.Trace?.Invoke($"check: {scope.Site?.Node}".Split('\n')[0]);
            if (scope.Site is not { Operation: IConditionalOperation conditional, Node: IfStatementSyntax ifStatement }
                || scope.List is null
                || scope.Index < 0
                || !GuardActions.ContinuesImmediately(scope.Site)
                || ExitOf(scope.Site, conditional) is not { } exit)
            {
                CounterPartition.Trace?.Invoke("check: not an exit this proof reads");
                return null;
            }

            ILoopOperation? loop = exit.Kind == ExitKind.Break ? LoopLeftByBreak(conditional) : null;
// UGG override: UGG7001
// Why: the source of the 1 is the position arithmetic of a statement list: the code below the guard is the next element of the same list, at scope.Index + 1, so the 1 is the distance to the next element.
            if ((exit.Kind == ExitKind.Break && loop is null) || (exit.Kind != ExitKind.Break && scope.Index + 1 >= scope.List.Operations.Length))
            {
                return null;
            }

            FactState seed = AfterTheConditionsRead(context.Facts, conditional.Condition, part.Assume(context, start, truth: true));
            foreach (FirePart other in remaining.Where(other => !ReferenceEquals(other, part)))
            {
                seed = other.Assume(context, seed, truth: false);
            }

            MethodFacts facts = context.Facts;
            CounterPartition.Trace?.Invoke($"check: exit={exit.Kind} seed bottom={seed.IsBottom}");
            if (CounterPartition.Trace is { } counts && facts.Context.Method is { } solved)
            {
                counts($"check: in {solved.Name} listParent={scope.List.Parent?.Kind} after the check: {string.Join(" ", solved.Parameters.Select(p => $"{p.Name}={seed.Get(TrackedValue.ForParameter(p)).Range}"))}");
            }

            if (!seed.IsBottom && CoveredWithoutARun(facts, scope, conditional, loop, exit.Kind, seed, part))
            {
                CounterPartition.Trace?.Invoke("check: covered without a run");
                return Covered(part, exit);
            }

            seed = CounterPartition.Seed(facts, scope, seed);
            if (seed.IsBottom || !TryFindBlocks(facts, scope, ifStatement, loop, seed, out int seedBlock, out int fireBlock))
            {
                CounterPartition.Trace?.Invoke($"check: no run, seed bottom={seed.IsBottom} or blocks not found");
                return null;
            }

            CounterPartition.Trace?.Invoke("check: blocks found");
            TextSpan? written = WrittenSpanOf(exit.Kind, ifStatement);
            if (exit.Kind != ExitKind.ReturnVoid && exit.Kind != ExitKind.ReturnConstant && exit.Kind != ExitKind.ReturnEmptyArray && written is null)
            {
                return null;
            }

            KnownTypes? known = KnownTypes.Of(part, scope.Site.FiresWhenConditionFalse, ifStatement.Condition);
            Func<BasicBlock, bool>? canReachBlock = known is null
                ? block => !facts.IsInCatch(block.Ordinal) && BlockCanEverBeQuiet(block, facts, exit, written)
                : null;
            MethodFacts.ForwardRun? run = facts.RunForward(seedBlock, seed, fireBlock, canReachBlock);
            if (CounterPartition.Trace is { } trace)
            {
                trace($"run: converged={run?.Converged} seedBlock={seedBlock} fireBlock={fireBlock}");
                if (run is { Converged: true })
                {
                    TraceBlocks(trace, facts, run, exit, written, seedBlock, known);
                }
            }

            if (run is not { Converged: true } || !Equivalent(facts, run, exit, written, seedBlock, known, loop, seed))
            {
                CounterPartition.Trace?.Invoke($"check: not equivalent, converged={run?.Converged} stopped={run?.Stopped.Count}");
                return null;
            }

            return Covered(part, exit);
        }

        // A guard that compares a property of a parameter has read it when its exit is taken, so the parameter is not null there.
        // Only the left side of one comparison: that one is read whatever else the condition holds.
        private static FactState AfterTheConditionsRead(MethodFacts facts, IOperation condition, FactState seed) =>
            condition is IBinaryOperation
            {
                OperatorKind: not (BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr),
                LeftOperand: IPropertyReferenceOperation { Instance: IParameterReferenceOperation } read,
            }
            && !FactCalls.IsKillingCall(read, facts.Context.Compilation)
                ? facts.TransferOne(seed, read)
                : seed;

        // The proofs about one shape of code below, tried before the run forward from the guard.
        private static bool CoveredWithoutARun(
            MethodFacts facts, GuardScope scope, IConditionalOperation conditional, ILoopOperation? loop, ExitKind kind, FactState seed, FirePart part) =>
            (loop is not null && FalseLoopConditionExit.Holds(facts, scope, conditional, loop, seed))
            || (kind == ExitKind.ReturnConstant && (UpperEndSearch.Holds(facts, scope, conditional) || BitBoundedShortcut.Holds(facts, scope, conditional)))
            || (LeavesAllThatFollows(kind, scope) && InertWalk.Holds(facts, scope, part.Source));

        // The statements after the guard in its list are all the exit skips: the list is a loop's body, or a method's with a bare return.
        private static bool LeavesAllThatFollows(ExitKind kind, GuardScope scope) =>
            kind switch
            {
                ExitKind.Continue => scope.List?.Parent is ILoopOperation,
                ExitKind.ReturnVoid => scope.List?.Parent is IMethodBodyOperation,
                _ => false,
            };

        private static ClassOneFinding Covered(FirePart part, Exit exit) =>
            new(
                DiagnosticIds.CoveredByLaterCheck,
                part,
                "'" + part.Text + "' is covered by the code below it: when it is true, that code " + exit.Describe() + " too.",
                Removal.Delete);

        // The block of the code that follows the guard and the block the guard's own exit leads to. A break leaves to the statement after its loop,
        // and only a loop that ends by itself is a loop the guard can be compared with.
        private static bool TryFindBlocks(MethodFacts facts, GuardScope scope, IfStatementSyntax ifStatement, ILoopOperation? loop, FactState seed, out int seedBlock, out int fireBlock)
        {
            seedBlock = -1;
            fireBlock = -1;
            if (loop is not null)
            {
                return FollowingStatement(loop) is { } afterLoop
                    && facts.TryFindExitsByFire(ifStatement.Condition.Span, afterLoop, out seedBlock, out fireBlock)
                    && LoopTerminates(loop, facts, seed);
            }

            return scope.List is { } list && facts.TryFindExits(ifStatement.Condition.Span, list.Operations[scope.Index + 1].Syntax, out seedBlock, out fireBlock);
        }

        private static Exit? ExitOf(GuardSite site, IConditionalOperation conditional)
        {
            IOperation? fire = site.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            while (fire is IBlockOperation { Operations: [var only] })
            {
                fire = only;
            }

            switch (fire)
            {
                case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: null }:
                    return new Exit(ExitKind.ReturnVoid, null);
                case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { ConstantValue: { HasValue: true } constant } value }:
                    return new Exit(ExitKind.ReturnConstant, new ConstantExit(constant.Value, value.Type));
                case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } retExpr } when IsEmptyArrayExpression(retExpr):
                    return new Exit(ExitKind.ReturnEmptyArray, null);
                case IBranchOperation { BranchKind: BranchKind.Continue }:
                    return new Exit(ExitKind.Continue, null);
                case IBranchOperation { BranchKind: BranchKind.Break }:
                    return new Exit(ExitKind.Break, null);
                default:
                    return null;
            }
        }

        internal static bool IsEmptyArrayExpression(IOperation expr)
        {
            IOperation core = expr is IConversionOperation conv ? conv.Operand : expr;
            return core switch
            {
                ICollectionExpressionOperation { Elements.IsEmpty: true } => expr.Type is IArrayTypeSymbol,
                IArrayCreationOperation { DimensionSizes: var dims } when dims.Length == sizeof(byte) =>
                    dims[0].ConstantValue is { HasValue: true, Value: 0 },
                IInvocationOperation { TargetMethod: { Name: "Empty", IsStatic: true } emptyMethod } =>
                    ArgumentsIsEmpty(emptyMethod, core) && WellKnown.IsLibraryType(emptyMethod.ContainingType, "System.Array"),
                _ => false,
            };
        }

        private static bool ArgumentsIsEmpty(IMethodSymbol method, IOperation callOp) =>
            method.Parameters.IsEmpty && callOp is IInvocationOperation { Arguments.IsEmpty: true };

        // The innermost loop a `break` of the guard leaves: the first loop on the way up, with no switch, lambda or local function between.
        private static ILoopOperation? LoopLeftByBreak(IOperation guard)
        {
            for (IOperation? parent = guard.Parent; parent is not null; parent = parent.Parent)
            {
                switch (parent)
                {
                    case ILoopOperation loop:
                        return loop;
                    case ISwitchOperation or IAnonymousFunctionOperation or ILocalFunctionOperation:
                        return null;
                    default:
                        break;
                }
            }

            return null;
        }

        // The statement that follows the loop in its block: where `break` goes.
        private static StatementSyntax? FollowingStatement(ILoopOperation loop)
        {
            if (loop.Syntax is not StatementSyntax statement || statement.Parent is not BlockSyntax block)
            {
                return null;
            }

            int index = block.Statements.IndexOf(statement);
            // UGG override: UGG7001
            // Why: the source of the 1 is the position arithmetic of a statement list: the statement a break leaves to is the next element of the loop's own block, at index + 1.
            return index >= 0 && index + 1 < block.Statements.Count ? block.Statements[index + 1] : null;
        }

        // True when the loop ends whatever its guard does: a for loop that counts one local up by one against a bound nothing in the loop
        // writes, the counter written nowhere else, no other loop or jump inside, and the bound below the largest value of the counter's
        // type (so the counter never wraps).
        private static bool LoopTerminates(ILoopOperation loop, MethodFacts facts, FactState seed)
        {
            // UGG override: UGG7001
            // Why: the source of the 1 is the shape being recognised: a counting for loop has exactly one step, the counter's increment (IForLoopOperation.AtLoopBottom lists the step expressions).
            if (loop is not IForLoopOperation { Condition: { } condition, AtLoopBottom: { Length: 1 } bottom } forLoop
                || FactContext.Unwrap(condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual } comparison
                || FactContext.Unwrap(comparison.LeftOperand) is not ILocalReferenceOperation counter
                || bottom[0] is not IExpressionStatementOperation { Operation: IIncrementOrDecrementOperation { Kind: OperationKind.Increment, Target: ILocalReferenceOperation incremented } }
                || !SymbolEqualityComparer.Default.Equals(counter.Local, incremented.Local)
                || !FactTypes.TryGetRange(counter.Local.Type, out Interval typeRange)
                || typeRange.Hi is not { } largest)
            {
                return false;
            }

            if (!TryCollectWrites(forLoop, bottom[0], counter.Local, out HashSet<ISymbol>? written))
            {
                return false;
            }

            foreach (IOperation node in comparison.RightOperand.DescendantsAndSelf())
            {
                switch (node)
                {
                    case ILiteralOperation or IConversionOperation or IBinaryOperation or IUnaryOperation or IParenthesizedOperation:
                        break;
                    case ILocalReferenceOperation local when !written.Contains(local.Local):
                        break;
                    case IParameterReferenceOperation parameter when !written.Contains(parameter.Parameter):
                        break;
                    default:
                        return false;
                }
            }

            Interval bound = facts.Evaluate(seed, comparison.RightOperand).Range;
            return bound.Hi is { } hi && hi < largest;
        }

        // The locals the loop writes, or false when a nested loop, a jump or an await is in it or the counter is written other than once.
        private static bool TryCollectWrites(IForLoopOperation loop, IOperation step, ILocalSymbol counter, out HashSet<ISymbol> written)
        {
            written = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var countedWrites = 0;
            foreach (IOperation node in loop.Body.DescendantsAndSelf().Concat(step.DescendantsAndSelf()))
            {
                if (node is ILoopOperation or ILabeledOperation or IBranchOperation { BranchKind: BranchKind.GoTo } or IAwaitOperation or IReturnOperation { Kind: OperationKind.YieldReturn })
                {
                    return false;
                }

                foreach (ILocalReferenceOperation target in WriteTargets.TargetsOf(node).OfType<ILocalReferenceOperation>())
                {
                    written.Add(target.Local);
                    if (SymbolEqualityComparer.Default.Equals(target.Local, counter))
                    {
                        countedWrites++;
                    }
                }
            }

            // UGG override: UGG7001
            // Why: the source of the 1 is the rule being checked: a counting loop writes its counter once, by its own increment.
            return countedWrites == 1;
        }

        private static TextSpan? WrittenSpanOf(ExitKind kind, IfStatementSyntax guard) =>
            kind switch
            {
                ExitKind.Continue => LoopBodyOf(guard),
                ExitKind.Break => MethodBodyOf(guard),
                _ => null,
            };

        private static bool Equivalent(MethodFacts facts, MethodFacts.ForwardRun run, Exit exit, TextSpan? written, int seedBlock, KnownTypes? known, ILoopOperation? loop, FactState seed)
        {
            foreach (MethodFacts.ForwardBlock reached in KnownTypes.Live(run, seedBlock, known))
            {
                if (facts.IsInCatch(reached.Block.Ordinal) || !BlockIsQuiet(facts, reached, exit, written))
                {
                    return false;
                }
            }

            if (exit.Kind == ExitKind.Break)
            {
                // UGG override: UGG7001
                // Why: the source of the 1 is the run being judged: the run must arrive at the code after the loop in one block (the stop block), so one arrival is counted.
                return loop is not null && run.Stopped.Count == 1 && BreakStateMatches(facts, run, seed, loop, run.Stopped[0]);
            }

            return exit.Kind != ExitKind.Continue || run.Stopped.Count > 0;
        }

        // Where the run arrives after the loop, every value the loop wrote (that outlives it) is one single value, the one the break
        // leaves: so leaving the loop at the break or at its end is the same.
        private static bool BreakStateMatches(MethodFacts facts, MethodFacts.ForwardRun run, FactState atBreak, ILoopOperation loop, MethodFacts.ForwardBlock arrival)
        {
            FactState arrived = arrival.In;
            foreach (MethodFacts.ForwardBlock reached in run.Reached)
            {
                IEnumerable<IOperation> operations = reached.Block.BranchValue is { } branchValue ? reached.Block.Operations.Append(branchValue) : reached.Block.Operations;
                foreach (IOperation node in operations.SelectMany(static o => o.DescendantsAndSelf()))
                {
                    if (WrittenAssignmentTargetOf(node) is { } target)
                    {
                        if (facts.Context.TryGetKey(target) is not { Symbol: ILocalSymbol local } key)
                        {
                            return false;
                        }

                        if (!local.DeclaringSyntaxReferences.Any(reference => loop.Syntax.Span.Contains(reference.Span)))
                        {
                            ValueFact leaving = atBreak.Get(key);
                            ValueFact arriving = arrived.Get(key);
                            if (!IsOneValue(leaving, key.Type) || !IsOneValue(arriving, key.Type) || !SameOneValue(leaving, arriving, key.Type))
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        private static IOperation? WrittenAssignmentTargetOf(IOperation node) =>
            node switch
            {
                IAssignmentOperation assignment => assignment.Target,
                IIncrementOrDecrementOperation increment => increment.Target,
                _ => null,
            };

        // True when the fact leaves exactly one value (a float zero is not one: its sign is not tracked, and NaN has many bit patterns).
        private static bool IsOneValue(ValueFact fact, ITypeSymbol? type)
        {
            switch (FactTypes.FamilyOf(type))
            {
                case FactFamily.Integer:
                    return !fact.Range.IsEmpty && fact.Range.IsPoint;
                case FactFamily.Float:
                    return fact.Floats == FloatClass.PositiveInfinity
                        || fact.Floats == FloatClass.NegativeInfinity
                        || (!fact.FloatRange.IsEmpty && fact.FloatRange.Lo == fact.FloatRange.Hi && fact.FloatRange.Lo != 0 && fact.Floats.Intersect(FloatClass.NaN.Union(FloatClass.Zero)).IsEmpty);
                default:
                    return false;
            }
        }

        // Two facts that are each one value hold the same one.
        private static bool SameOneValue(ValueFact first, ValueFact second, ITypeSymbol? type) =>
            FactTypes.FamilyOf(type) switch
            {
                FactFamily.Integer => first.Range == second.Range,
                FactFamily.Float => first.Floats == second.Floats
                    && (first.Floats == FloatClass.PositiveInfinity || first.Floats == FloatClass.NegativeInfinity || first.FloatRange == second.FloatRange),
                _ => false,
            };

        private static TextSpan? MethodBodyOf(SyntaxNode node)
        {
            for (SyntaxNode? parent = node.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax)
                {
                    return parent.Span;
                }
            }

            return null;
        }

        private static TextSpan? LoopBodyOf(SyntaxNode node)
        {
            for (SyntaxNode? parent = node.Parent; parent is not null; parent = parent.Parent)
            {
                switch (parent)
                {
                    case ForEachStatementSyntax loop:
                        return loop.Statement.Span;
                    case ForStatementSyntax loop:
                        return loop.Statement.Span;
                    case WhileStatementSyntax loop:
                        return loop.Statement.Span;
                    case DoStatementSyntax loop:
                        return loop.Statement.Span;
                    case AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax:
                        return null;
                    default:
                        break;
                }
            }

            return null;
        }

        private static bool BlockCanEverBeQuiet(BasicBlock block, MethodFacts facts, Exit exit, TextSpan? writable)
        {
            if (!BranchExitCanEverMatch(block.FallThroughSuccessor, block, exit)
                || !BranchExitCanEverMatch(block.ConditionalSuccessor, block, exit))
            {
                return false;
            }

            foreach (IOperation operation in block.Operations)
            {
                if (!OperationCanEverBeQuiet(operation, facts, writable))
                {
                    return false;
                }
            }

            return block.BranchValue is not { } branchValue || OperationCanEverBeQuiet(branchValue, facts, writable);
        }

        private static bool BranchExitCanEverMatch(ControlFlowBranch? branch, BasicBlock block, Exit exit)
        {
            if (branch is null)
            {
                return true;
            }

            switch (branch.Semantics)
            {
                case ControlFlowBranchSemantics.Throw or ControlFlowBranchSemantics.Rethrow or ControlFlowBranchSemantics.Error or ControlFlowBranchSemantics.StructuredExceptionHandling:
                    return false;
                case ControlFlowBranchSemantics.Return:
                    return exit.Kind switch
                    {
                        ExitKind.ReturnVoid => block.BranchValue is null,
                        ExitKind.ReturnConstant => block.BranchValue is { } value && exit.Constant is { } constant
                            && FactTypes.FamilyOf(value.Type ?? constant.Type) is FactFamily.Integer or FactFamily.Float,
                        ExitKind.ReturnEmptyArray => block.BranchValue is { Type: IArrayTypeSymbol },
                        _ => false,
                    };
                default:
                    return branch.Destination is not { Kind: BasicBlockKind.Exit } || exit.Kind == ExitKind.ReturnVoid;
            }
        }

        private static bool OperationCanEverBeQuiet(IOperation operation, MethodFacts facts, TextSpan? writable)
        {
            foreach (IOperation node in operation.DescendantsAndSelf())
            {
                if (!NodeCanEverBeQuiet(node, facts, writable))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool NodeCanEverBeQuiet(IOperation node, MethodFacts facts, TextSpan? writable)
        {
            switch (node)
            {
                case ILiteralOperation or ILocalReferenceOperation or IParameterReferenceOperation or IInstanceReferenceOperation
                    or IDefaultValueOperation or IVariableDeclaratorOperation or IVariableDeclarationOperation or IVariableDeclarationGroupOperation
                    or IExpressionStatementOperation or IFlowCaptureOperation or IFlowCaptureReferenceOperation or IDiscardOperation
                    or IPatternOperation or IIsPatternOperation or IParenthesizedOperation or IUnaryOperation { IsChecked: false } or ITupleOperation
                    or IConstantPatternOperation or ISymbolInitializerOperation or ITypeOfOperation or IIsTypeOperation
                    or IDelegateCreationOperation or IMethodReferenceOperation or IDeclarationExpressionOperation
                    or IFieldReferenceOperation or IArrayElementReferenceOperation:
                    return true;
                case ISimpleAssignmentOperation simpleAssignment:
                    return !simpleAssignment.IsRef && (IsWritableLocal(simpleAssignment.Target, writable) || ExitModels.CanBeSelfSliceShape(simpleAssignment));
                case IAssignmentOperation assignment:
                    return IsWritableLocal(assignment.Target, writable);
                case IIncrementOrDecrementOperation increment:
                    return IsWritableLocal(increment.Target, writable);
                case IBinaryOperation binary:
                    return binary.OperatorMethod is null || FactCalls.IsOperationTable(binary.OperatorMethod);
                case IUnaryOperation unary:
                    return unary.OperatorMethod is null;
                case IConversionOperation conversion:
                    return conversion.OperatorMethod is null || StatementSafety.IsSpanImplicitConversion(conversion);
                case IPropertyReferenceOperation property:
                    return FactContext.IsSpanIndexer(property)
                        || (property.Arguments.IsEmpty
                            && (FactCalls.IsLibraryProperty(property.Property, facts.Context.Compilation ?? WellKnown.CompilationOf(property))
                                || FactCalls.IsPlainAutoProperty(property.Property)));
                case IArrayCreationOperation arrayCreate:
                    return arrayCreate.DimensionSizes.Length == sizeof(byte);
                case IObjectCreationOperation objectCreate:
                    return WellKnown.IsLibraryType(objectCreate.Type, "System.Collections.Generic.List`1")
                        && (objectCreate.Initializer is null || objectCreate.Initializer.Initializers.IsEmpty)
                        && objectCreate.Arguments.Length <= sizeof(byte);
                case IInvocationOperation invocation:
                    return InvocationCanEverBeQuiet(invocation);
                case IArgumentOperation argument:
                    return argument.Parameter is not { RefKind: RefKind.Ref or RefKind.Out }
                        || IsWritableLocal(CalleeEffects.Unwrap(argument.Value), writable);
                default:
                    return false;
            }
        }

        private static bool InvocationCanEverBeQuiet(IInvocationOperation invocation) =>
            FactCalls.IsOperationTable(invocation.TargetMethod)
            || WellKnown.IsLibraryType(invocation.TargetMethod.ContainingType, "System.MemoryExtensions", "System.BitConverter", "System.Runtime.Intrinsics.Vector128")
            || ExitModels.CanBeQuietModelledCallShape(invocation)
            || ((invocation.Instance is null || invocation.Instance is IInstanceReferenceOperation)
                && !invocation.TargetMethod.OriginalDefinition.DeclaringSyntaxReferences.IsEmpty);

        // Probe only: each reached block, the first operation in it that is not quiet, and what it returns.
        private static void TraceBlocks(System.Action<string> trace, MethodFacts facts, MethodFacts.ForwardRun run, Exit exit, TextSpan? written, int seedBlock, KnownTypes? known)
        {
            foreach (MethodFacts.ForwardBlock reached in KnownTypes.Live(run, seedBlock, known))
            {
                FactState state = reached.In;
                IEnumerable<IOperation> operations = reached.Block.BranchValue is { } branch ? reached.Block.Operations.Append(branch) : reached.Block.Operations;
                foreach (IOperation operation in operations)
                {
                    bool quiet = IsQuiet(operation, facts, state, written);
                    string node = quiet ? string.Empty : string.Join(" / ", operation.DescendantsAndSelf().Where(n => !IsQuietNode(n, facts, state, written)).Select(n => $"{n.Kind} {n.Syntax}"));
                    trace($"  block {reached.Block.Ordinal} quiet={quiet} [{operation.Syntax}] {node}");
                    foreach (IOperation read in operation.DescendantsAndSelf().Where(static n => n is IFieldReferenceOperation or ILocalReferenceOperation))
                    {
                        TrackedValue? key = facts.Context.TryGetKey(read);
                        string fact = key is null ? "no key" : $"{key.Kind} {key.Symbol?.Name} of={key.Instance?.Symbol?.Name} range={state.Get(key).Range}";
                        trace($"    before: {read.Syntax}: {fact}");
                    }
                    if (ReferenceEquals(operation, reached.Block.BranchValue))
                    {
                        trace($"  block {reached.Block.Ordinal} value={facts.Evaluate(state, operation)}");
                    }

                    state = facts.TransferOne(state, operation);
                }

                trace($"  block {reached.Block.Ordinal} quietBlock={BlockIsQuiet(facts, reached, exit, written)}");
            }
        }

        private static bool BlockIsQuiet(MethodFacts facts, MethodFacts.ForwardBlock reached, Exit exit, TextSpan? writable)
        {
            BasicBlock block = reached.Block;
            FactState state = reached.In;
            foreach (IOperation operation in block.Operations)
            {
                if (!IsQuiet(operation, facts, state, writable))
                {
                    return false;
                }

                state = facts.TransferOne(state, operation);
            }

            // The state before the returned value runs: a call is read with what it is passed here, before the call is applied.
            FactState beforeValue = state;
            if (block.BranchValue is { } branchValue)
            {
                if (!IsQuiet(branchValue, facts, state, writable))
                {
                    return false;
                }

                state = facts.TransferOne(state, branchValue);
            }

            return ExitIsTheSame(block, facts, state, beforeValue, exit);
        }

        private static bool ExitIsTheSame(BasicBlock block, MethodFacts facts, FactState state, FactState beforeValue, Exit exit) =>
            BranchExitIsTheSame(block.FallThroughSuccessor, block, facts, state, beforeValue, exit)
            && BranchExitIsTheSame(block.ConditionalSuccessor, block, facts, state, beforeValue, exit);

        private static bool BranchExitIsTheSame(ControlFlowBranch? branch, BasicBlock block, MethodFacts facts, FactState state, FactState beforeValue, Exit exit)
        {
            if (branch is null)
            {
                return true;
            }

            switch (branch.Semantics)
            {
                case ControlFlowBranchSemantics.Throw or ControlFlowBranchSemantics.Rethrow or ControlFlowBranchSemantics.Error or ControlFlowBranchSemantics.StructuredExceptionHandling:
                    return false;
                case ControlFlowBranchSemantics.Return:
                    return ReturnIsTheSame(block, facts, state, beforeValue, exit);
                default:
                    return branch.Destination is not { Kind: BasicBlockKind.Exit } || exit.Kind == ExitKind.ReturnVoid;
            }
        }

        private static bool ReturnIsTheSame(BasicBlock block, MethodFacts facts, FactState state, FactState beforeValue, Exit exit)
        {
            switch (exit.Kind)
            {
                case ExitKind.ReturnVoid:
                    return block.BranchValue is null;
                case ExitKind.ReturnConstant when block.BranchValue is { } value && exit.Constant is { } constant:
                    return constant.Matches(ReturnedFact(facts, state, beforeValue, value), value.Type);
                case ExitKind.ReturnEmptyArray when block.BranchValue is { Type: IArrayTypeSymbol } arrValue:
                    ValueFact returnedArray = ReturnedFact(facts, state, beforeValue, arrValue);
                    return returnedArray.Nullness == NullState.NotNull && returnedArray.Length.Equals(Interval.Point(0));
                default:
                    return false;
            }
        }

        // The fact of a returned value. A call of a method whose body is in the code is read with its parameters at what the call passes in this state.
        private static ValueFact ReturnedFact(MethodFacts facts, FactState state, FactState beforeValue, IOperation value)
        {
            if (FactContext.Unwrap(value) is IInvocationOperation { Instance: null or IInstanceReferenceOperation } call
                && call.TargetMethod.OriginalDefinition.Parameters.Length == call.Arguments.Length)
            {
                var passed = new ValueFact[call.Arguments.Length];
                foreach (IArgumentOperation argument in call.Arguments)
                {
                    if (argument.Parameter is not { } parameter || parameter.Ordinal >= passed.Length)
                    {
                        return facts.Evaluate(state, value);
                    }

                    passed[parameter.Ordinal] = facts.Evaluate(beforeValue, argument.Value);
                }

                if (facts.Context.SymbolFacts.ReturnFactOfCall(call.TargetMethod, System.Collections.Immutable.ImmutableArray.Create(passed)) is { } returned)
                {
                    return returned;
                }
            }

            return facts.Evaluate(state, value);
        }

        // True when the operation, run in the state, changes nothing outside the locals that may be written and can't throw.
        private static bool IsQuiet(IOperation operation, MethodFacts facts, FactState state, TextSpan? writable)
        {
            foreach (IOperation node in operation.DescendantsAndSelf())
            {
                if (!IsQuietNode(node, facts, state, writable))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsQuietNode(IOperation node, MethodFacts facts, FactState state, TextSpan? writable)
        {
            if (ExitModels.IsQuietModelled(node, facts, state))
            {
                return true;
            }

            switch (node)
            {
                case ILiteralOperation or ILocalReferenceOperation or IParameterReferenceOperation or IInstanceReferenceOperation
                    or IDefaultValueOperation or IVariableDeclaratorOperation or IVariableDeclarationOperation or IVariableDeclarationGroupOperation
                    or IExpressionStatementOperation or IFlowCaptureOperation or IFlowCaptureReferenceOperation or IDiscardOperation
                    or IPatternOperation or IIsPatternOperation or IParenthesizedOperation or IUnaryOperation { IsChecked: false } or ITupleOperation
                    or IConstantPatternOperation or ISymbolInitializerOperation or ITypeOfOperation or IIsTypeOperation:
                    return true;
                case IAssignmentOperation assignment:
                    return assignment is not ISimpleAssignmentOperation { IsRef: true } && IsWritableLocal(assignment.Target, writable);
                case IIncrementOrDecrementOperation increment:
                    return IsWritableLocal(increment.Target, writable);
                case IBinaryOperation binary:
                    return (binary.OperatorMethod is null || FactCalls.IsOperationTable(binary.OperatorMethod))
                        && !StatementSafety.MayThrowInState(binary, facts, state);
                case IUnaryOperation unary:
                    return unary.OperatorMethod is null && !StatementSafety.MayThrowInState(unary, facts, state);
                case IConversionOperation conversion:
                    return (conversion.OperatorMethod is null || StatementSafety.IsSpanImplicitConversion(conversion))
                        && !StatementSafety.MayThrowInState(conversion, facts, state);
                case IFieldReferenceOperation field:
                    return ReceiverIsNotNull(field.Instance, facts, state);
                case IPropertyReferenceOperation property:
                    return (FactContext.IsSpanIndexer(property) && StatementSafety.SpanIndexIsInRange(property, facts, state))
                        || (property.Arguments.IsEmpty
                            && (FactCalls.IsLibraryProperty(property.Property, facts.Context.Compilation ?? WellKnown.CompilationOf(property)) || FactCalls.IsPlainAutoProperty(property.Property))
                            && ReceiverIsNotNull(property.Instance, facts, state));
                case IArrayElementReferenceOperation element:
                    return StatementSafety.IndexIsInRange(element, facts, state);
                case IArrayCreationOperation arrayCreate:
                    return arrayCreate.DimensionSizes.Length == sizeof(byte)
                        && facts.Evaluate(state, arrayCreate.DimensionSizes[0]).Range.Lo is >= 0;
                case IObjectCreationOperation objectCreate:
                    return IsNewEmptyList(objectCreate, facts, state);
                case IDelegateCreationOperation or IMethodReferenceOperation:
                    return true;
                case IInvocationOperation invocation:
                    return (!StatementSafety.MayThrowInState(invocation, facts, state)
                            && (FactCalls.IsOperationTable(invocation.TargetMethod)
                                || WellKnown.IsLibraryType(invocation.TargetMethod.ContainingType, "System.MemoryExtensions", "System.BitConverter", "System.Runtime.Intrinsics.Vector128")))
                        || ((invocation.Instance is null || invocation.Instance is IInstanceReferenceOperation)
                            && ((facts.Context.Compilation is { } compilation && CalleeEffects.IsSilent(compilation, invocation.TargetMethod))
                                || CalleeEffects.IsSilentInState(invocation, facts, state)));
                case IDeclarationExpressionOperation:
                    return true;
                case IArgumentOperation argument:
                    return argument.Parameter is not { RefKind: RefKind.Ref or RefKind.Out }
                        || IsWritableLocal(CalleeEffects.Unwrap(argument.Value), writable);
                default:
                    return false;
            }
        }

        // `new List<T>()`, or with a capacity that is not negative: it throws for no input and changes nothing.
        private static bool IsNewEmptyList(IObjectCreationOperation creation, MethodFacts facts, FactState state) =>
            WellKnown.IsLibraryType(creation.Type, "System.Collections.Generic.List`1")
            && (creation.Initializer is null || creation.Initializer.Initializers.IsEmpty)
            && (creation.Arguments.IsEmpty
                || (creation.Arguments.Length == sizeof(byte) && facts.Evaluate(state, creation.Arguments[0].Value).Range.Lo is >= 0));

        private static bool ReceiverIsNotNull(IOperation? instance, MethodFacts facts, FactState state) =>
            instance is null
            || instance is IInstanceReferenceOperation
            || instance.Type is { IsValueType: true }
            || facts.Evaluate(state, instance).Nullness == NullState.NotNull;

        private static bool IsWritableLocal(IOperation target, TextSpan? writable) =>
            target switch
            {
                ILocalReferenceOperation local => writable is not { } span
                    || local.Local.DeclaringSyntaxReferences.Any(reference => span.Contains(reference.Span)),
                IParameterReferenceOperation parameter => writable is null && parameter.Parameter.RefKind == RefKind.None,
                IDiscardOperation => true,
                _ => false,
            };

        // True when the fact says the value is exactly the constant. A float zero is never said to be the same: its sign is not tracked.
        private static bool Same(ValueFact fact, object? value, ITypeSymbol? type)
        {
            switch (FactTypes.FamilyOf(type))
            {
                case FactFamily.Integer:
                    return ConstantReads.IntegerOfConstant(value) is { } wanted && !fact.Range.IsEmpty && fact.Range.IsPoint && fact.Range.Lo == wanted;
                case FactFamily.Float:
                    if (ConstantReads.DoubleOfValue(value) is not { } number)
                    {
                        return false;
                    }

                    if (double.IsNaN(number))
                    {
                        // Every NaN is the same value here; the fact says the value can only be NaN.
                        return fact.Floats == FloatClass.NaN;
                    }

                    if (double.IsInfinity(number))
                    {
                        // An infinity is one value, with no sign of zero to lose: the fact must hold that infinity and nothing else.
                        return fact.Floats == FloatClass.Of(number);
                    }

                    return number != 0 && !double.IsNaN(number)
                        && !fact.FloatRange.IsEmpty && fact.FloatRange.Lo == number && fact.FloatRange.Hi == number
                        && fact.Floats == FloatClass.Of(number);
                default:
                    return false;
            }
        }

        private enum ExitKind
        {
            ReturnVoid,
            ReturnConstant,
            ReturnEmptyArray,
            Continue,
            Break,
        }

        private sealed record ConstantExit(object? Value, ITypeSymbol? Type)
        {
            public bool Matches(ValueFact fact, ITypeSymbol? returnedType) => Same(fact, Value, returnedType ?? Type);
        }

        private sealed record Exit(ExitKind Kind, ConstantExit? Constant)
        {
            public string Describe() => Kind switch
            {
                ExitKind.ReturnVoid => "returns without doing anything",
                ExitKind.ReturnConstant or ExitKind.ReturnEmptyArray => "returns the same value, with nothing else done",
                ExitKind.Break => "leaves the loop with the same values, with nothing else done",
                _ => "goes on to the next element without doing anything",
            };
        }
    }
}
