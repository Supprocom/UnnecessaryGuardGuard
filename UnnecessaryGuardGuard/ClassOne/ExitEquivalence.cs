using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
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
// UGG override: UGG7001
// Why: the source of the 1 is the position arithmetic of a statement list: the code below the guard is the next element of the same list, at scope.Index + 1, so the 1 is the distance to the next element.
            if (scope.Site is not { Operation: IConditionalOperation conditional, Node: IfStatementSyntax ifStatement }
                || scope.List is null
                || scope.Index < 0
                || scope.Index + 1 >= scope.List.Operations.Length
                || !GuardActions.ContinuesImmediately(scope.Site)
                || ExitOf(scope.Site, conditional) is not { } exit)
            {
                return null;
            }

            FactState seed = part.Assume(context, start, truth: true);
            foreach (FirePart other in remaining.Where(other => !ReferenceEquals(other, part)))
            {
                seed = other.Assume(context, seed, truth: false);
            }

            MethodFacts facts = context.Facts;
            SyntaxNode after = scope.List.Operations[scope.Index + 1].Syntax;
            if (seed.IsBottom || !facts.TryFindExits(ifStatement.Condition.Span, after, out int seedBlock, out int fireBlock))
            {
                return null;
            }

            MethodFacts.ForwardRun? run = facts.RunForward(seedBlock, seed, fireBlock);
            if (run is not { Converged: true } || !Equivalent(facts, run, exit, ifStatement, seedBlock, KnownTypes.Of(part, scope.Site.FiresWhenConditionFalse, ifStatement.Condition)))
            {
                return null;
            }

            return new ClassOneFinding(
                DiagnosticIds.CoveredByLaterCheck,
                part,
                "'" + part.Text + "' is covered by the code below it: when it is true, that code " + exit.Describe() + " too. Delete this check.");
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
                case IBranchOperation { BranchKind: BranchKind.Continue }:
                    return new Exit(ExitKind.Continue, null);
                default:
                    return null;
            }
        }

        private static bool Equivalent(MethodFacts facts, MethodFacts.ForwardRun run, Exit exit, IfStatementSyntax guard, int seedBlock, KnownTypes? known)
        {
            TextSpan? written = exit.Kind == ExitKind.Continue ? LoopBodyOf(guard) : null;
            if (exit.Kind == ExitKind.Continue && written is null)
            {
                return false;
            }

            foreach (MethodFacts.ForwardBlock reached in KnownTypes.Live(run, seedBlock, known))
            {
                if (facts.IsInCatch(reached.Block.Ordinal) || !BlockIsQuiet(facts, reached, exit, written))
                {
                    return false;
                }
            }

            return exit.Kind != ExitKind.Continue || run.Stopped.Count > 0;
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

                state = facts.TransferThrough(state, new[] { operation });
            }

            if (block.BranchValue is { } branchValue)
            {
                if (!IsQuiet(branchValue, facts, state, writable))
                {
                    return false;
                }

                state = facts.TransferThrough(state, new[] { branchValue });
            }

            return ExitIsTheSame(block, facts, state, exit);
        }

        private static bool ExitIsTheSame(BasicBlock block, MethodFacts facts, FactState state, Exit exit)
        {
            foreach (ControlFlowBranch? branch in new[] { block.FallThroughSuccessor, block.ConditionalSuccessor })
            {
                if (branch is null)
                {
                    continue;
                }

                switch (branch.Semantics)
                {
                    case ControlFlowBranchSemantics.Throw or ControlFlowBranchSemantics.Rethrow or ControlFlowBranchSemantics.Error or ControlFlowBranchSemantics.StructuredExceptionHandling:
                        return false;
                    case ControlFlowBranchSemantics.Return:
                        if (!ReturnIsTheSame(block, facts, state, exit))
                        {
                            return false;
                        }

                        break;
                    default:
                        if (branch.Destination is { Kind: BasicBlockKind.Exit })
                        {
                            // The body ends: the same as `return;` and not the same as a continue.
                            if (exit.Kind != ExitKind.ReturnVoid)
                            {
                                return false;
                            }
                        }

                        break;
                }
            }

            return true;
        }

        private static bool ReturnIsTheSame(BasicBlock block, MethodFacts facts, FactState state, Exit exit)
        {
            switch (exit.Kind)
            {
                case ExitKind.ReturnVoid:
                    return block.BranchValue is null;
                case ExitKind.ReturnConstant when block.BranchValue is { } value && exit.Constant is { } constant:
                    return constant.Matches(facts.Evaluate(state, value), value.Type);
                default:
                    return false;
            }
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
                    or IConstantPatternOperation or ISymbolInitializerOperation or ITypeOfOperation:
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
                    return conversion.OperatorMethod is null && !StatementSafety.MayThrowInState(conversion, facts, state);
                case IFieldReferenceOperation field:
                    return ReceiverIsNotNull(field.Instance, facts, state);
                case IPropertyReferenceOperation property:
                    return property.Arguments.IsEmpty
                        && (FactCalls.IsLibraryProperty(property.Property) || FactCalls.IsPlainAutoProperty(property.Property))
                        && ReceiverIsNotNull(property.Instance, facts, state);
                case IArrayElementReferenceOperation element:
                    return StatementSafety.IndexIsInRange(element, facts, state);
                case IInvocationOperation invocation:
                    return FactCalls.IsOperationTable(invocation.TargetMethod) && !StatementSafety.MayThrowInState(invocation, facts, state);
                case IArgumentOperation argument:
                    return argument.Parameter is not { RefKind: RefKind.Ref or RefKind.Out };
                default:
                    return false;
            }
        }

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
                case FactFamily.Integer when value is not null:
                    long wanted = value is bool flag ? (flag ? 1 : 0) : value is char letter ? letter : value is ulong big ? unchecked((long)big) : Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture);
                    return !fact.Range.IsEmpty && fact.Range.IsPoint && fact.Range.Lo == wanted && !(value is ulong over && over > long.MaxValue);
                case FactFamily.Float when value is not null:
                    double number = Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
                    return number != 0 && !double.IsNaN(number) && !double.IsInfinity(number)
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
            Continue,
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
                ExitKind.ReturnConstant => "returns the same value, with nothing else done",
                _ => "goes on to the next element without doing anything",
            };
        }
    }
}
