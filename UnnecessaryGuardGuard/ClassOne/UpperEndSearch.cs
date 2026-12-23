using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// A shortcut ahead of a binary search: <c>if (F(upper) &lt;= budget) return upper;</c>. When F never falls as its argument rises,
    /// F at the upper end being within the budget puts every value of F within it, so every pass of the search moves its lower end up
    /// and the search returns the upper end itself.
    /// </summary>
    internal static class UpperEndSearch
    {
        /// <summary>True when the statements below the guard search up to the value the guard returns and end at it.</summary>
        public static bool Holds(MethodFacts facts, GuardScope scope, IConditionalOperation guard)
        {
            if (scope.Site.FiresWhenConditionFalse
                || scope.List is not { } list
                || facts.Context.CompilationFacts is not { } compilation
                || Test(guard.Condition) is not { } shortcut
                || ReturnedConstant(guard.WhenTrue) is not { } upper)
            {
                return false;
            }

            IOperation[] below = list.Operations.SkipWhile(operation => operation != scope.Statement).Where(operation => operation != scope.Statement).ToArray();
            IVariableDeclaratorOperation[] declared = below.TakeWhile(static statement => statement is IVariableDeclarationGroupOperation)
                .OfType<IVariableDeclarationGroupOperation>()
                .SelectMany(static group => group.Declarations)
                .SelectMany(static declaration => declaration.Declarators)
                .ToArray();
            if (below.SkipWhile(static statement => statement is IVariableDeclarationGroupOperation).ToArray()
                is not [IWhileLoopOperation { ConditionIsTop: true, Body: IBlockOperation body, Condition: { } condition }, IReturnOperation { ReturnedValue: { } result }])
            {
                return false;
            }

            // UGG override: UGG7001
            // Why: the 2 is the two ends of a binary search, low and high; the 1 is its loop body, which declares the midpoint alone, in a declaration with one declarator.
            if (Strip(condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } open
                || Strip(open.LeftOperand) is not ILocalReferenceOperation { Local: var low }
                || Strip(open.RightOperand) is not ILocalReferenceOperation { Local: var high }
                || declared is not [var one, var other]
                || Initial(one, other, low) is not { } start
                || Initial(one, other, high) != upper
                || start < 0 || start > upper
                || !Reads(result, low)
                || body.Operations is not [IVariableDeclarationGroupOperation { Declarations: [{ Declarators: [var middle] }] }, IConditionalOperation step]
                || middle.GetVariableInitializer()?.Value is not { } halfway
                || !IsAboveLowUpToHigh(halfway, low, high, upper - start)
                || Test(step.Condition) is not { } probe
                || Single(step.WhenTrue) is not IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { Target: ILocalReferenceOperation raised } assignment }
                || !SymbolEqualityComparer.Default.Equals(raised.Local, low)
                || !Reads(assignment.Value, middle.Symbol))
            {
                return false;
            }

            return SameTestAt(shortcut, probe, upper, middle.Symbol) is { } rising
                && RisingCall.Holds(compilation, shortcut.Call.TargetMethod, rising, start, upper);
        }

        // "F(...) <= budget" or "F(...) < budget", the budget a local or a parameter.
        private static (BinaryOperatorKind Kind, IInvocationOperation Call, ISymbol Budget)? Test(IOperation condition) =>
            Strip(condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.LessThan, OperatorMethod: null } test
            && Strip(test.LeftOperand) is IInvocationOperation { Instance: null } call
            && VariableOf(test.RightOperand) is { } budget
                ? (test.OperatorKind, call, budget)
                : null;

        // The parameter that the guard gives the upper end and the search its middle, every other argument being the same value.
        private static IParameterSymbol? SameTestAt(
            (BinaryOperatorKind Kind, IInvocationOperation Call, ISymbol Budget) shortcut,
            (BinaryOperatorKind Kind, IInvocationOperation Call, ISymbol Budget) probe,
            long upper,
            ILocalSymbol middle)
        {
            if (shortcut.Kind != probe.Kind
                || !SymbolEqualityComparer.Default.Equals(shortcut.Budget, probe.Budget)
                || !SymbolEqualityComparer.Default.Equals(shortcut.Call.TargetMethod, probe.Call.TargetMethod))
            {
                return null;
            }

            IParameterSymbol? rising = null;
            foreach (IArgumentOperation argument in shortcut.Call.Arguments)
            {
                IArgumentOperation? twin = probe.Call.Arguments.FirstOrDefault(each => SymbolEqualityComparer.Default.Equals(each.Parameter, argument.Parameter));
                if (twin is null || argument.Parameter is not { RefKind: RefKind.None } parameter)
                {
                    return null;
                }

                if (rising is null && Constant(argument.Value) == upper && Reads(twin.Value, middle))
                {
                    rising = parameter;
                }
                else if (VariableOf(argument.Value) is not { } variable || !SymbolEqualityComparer.Default.Equals(variable, VariableOf(twin.Value)))
                {
                    return null;
                }
            }

            return rising;
        }

        // "low + (high - low + offset) / divisor", where the smallest gap, one, gives a step of one: then every gap gives a step
        // of at least one and no more than the gap, and the sum inside stays in its type.
        private static bool IsAboveLowUpToHigh(IOperation middle, ILocalSymbol low, ILocalSymbol high, long widestGap) =>
            Strip(middle) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, IsChecked: false } sum
            && Reads(sum.LeftOperand, low)
            && Strip(sum.RightOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Divide } half
            && Constant(half.RightOperand) is { } divisor && divisor > 0
            && Strip(half.LeftOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, IsChecked: false } raisedGap
            && Constant(raisedGap.RightOperand) is { } offset && offset >= 0
            && decimal.Truncate((decimal.One + offset) / divisor) == decimal.One
            && Strip(raisedGap.LeftOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract, IsChecked: false } gap
            && Reads(gap.LeftOperand, high)
            && Reads(gap.RightOperand, low)
            && FactTypes.TryGetRange(raisedGap.Type, out Facts.Interval range)
            && range.Hi is { } most
            && (decimal)widestGap + offset <= most;

        private static long? Initial(IVariableDeclaratorOperation one, IVariableDeclaratorOperation other, ILocalSymbol local)
        {
            IVariableDeclaratorOperation declarator = SymbolEqualityComparer.Default.Equals(one.Symbol, local) ? one : other;
            return SymbolEqualityComparer.Default.Equals(declarator.Symbol, local) && declarator.GetVariableInitializer()?.Value is { } value
                ? Constant(value)
                : null;
        }

        private static long? ReturnedConstant(IOperation arm) =>
            Single(arm) is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } value } ? Constant(value) : null;

        // UGG override: UGG7001
        // Why: the 1 is what a braced arm needs to be the same as an unbraced one: it holds that statement and no other.
        private static IOperation? Single(IOperation arm) =>
            arm is IBlockOperation block ? block.Operations is [var only] ? only : null : arm;

        private static long? Constant(IOperation operation) =>
            operation.ConstantValue is { HasValue: true, Value: var value } ? ConstantReads.IntegerOfConstant(value) : null;

        // The value under conversions that keep it.
        private static IOperation Strip(IOperation operation) => FactContext.Unwrap(operation);

        private static ISymbol? VariableOf(IOperation operation) =>
            Strip(operation) switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => null,
            };

        private static bool Reads(IOperation operation, ISymbol variable) => SymbolEqualityComparer.Default.Equals(VariableOf(operation), variable);
    }
}
