using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The relation <c>k + k &lt;= n</c> that a store of <c>Math.Min(x, n - x)</c> into <c>k</c> leaves (both arms of the Min: <c>k &lt;= x</c> and
    /// <c>k &lt;= n - x</c>, which add up to <c>2k &lt;= x + (n - x) = n</c>). It is kept as a tag of the state, with the Min method and the two keys,
    /// and dies with a write to either key like any other tag. It is made only where <c>n - x</c> cannot overflow (both are at least 0) and the
    /// result fits the stored type, so the relation holds as arithmetic, not as wrapped arithmetic.
    /// </summary>
    internal static class HalfRelation
    {
        /// <summary>The tag a store of <paramref name="value"/> into <paramref name="key"/> leaves in the state, or null when the store is not such a Min.</summary>
        public static PredicateKey? TagOfStore(FactContext context, FactEvaluator evaluator, FactState before, TrackedValue key, IOperation value)
        {
            if (key.Kind is not (TrackedKind.Local or TrackedKind.Parameter) || FactTypes.FamilyOf(key.Type) != FactFamily.Integer)
            {
                return null;
            }

            IOperation core = value;
            while (core is IConversionOperation { IsTryCast: false, OperatorMethod: null } conversion
                && FactTypes.FamilyOf(conversion.Type) == FactFamily.Integer
                && FactTypes.FamilyOf(conversion.Operand.Type) == FactFamily.Integer)
            {
                core = conversion.Operand;
            }

            if (core is not IInvocationOperation invocation
                || !HasTwoArguments(invocation)
                || ReadMin(context, invocation) is not { } read)
            {
                return null;
            }

            IMethodSymbol minMethod = read.Min;
            IOperation first = FactContext.Unwrap(read.First);
            IOperation second = FactContext.Unwrap(read.Second);
            if (!TryMatch(context, first, second, out TrackedValue? small, out TrackedValue? total, out IBinaryOperation? difference)
                && !TryMatch(context, second, first, out small, out total, out difference))
            {
                return null;
            }

            if (small is null || total is null || difference is null || total.Equals(key) || total.Kind is not (TrackedKind.Local or TrackedKind.Parameter))
            {
                return null;
            }

            ValueFact smallFact = evaluator.Evaluate(before, difference.RightOperand);
            ValueFact totalFact = evaluator.Evaluate(before, difference.LeftOperand);
            if (smallFact.Range.Lo is not { } smallLow || smallLow < 0
                || totalFact.Range.Lo is not { } totalLow || totalLow < 0
                || !FactTypes.TryGetRange(difference.Type, out Interval typeRange) || typeRange.Lo is not < 0)
            {
                return null;
            }

            Interval minimum = FactArithmetic.MinRange(smallFact.Range, evaluator.Evaluate(before, difference).Range);
            if (!FactTypes.FitsInType(minimum, key.Type))
            {
                return null;
            }

            return new PredicateKey(
                minMethod,
                System.Collections.Immutable.ImmutableArray.Create<TrackedValue?>(key, total),
                System.Collections.Immutable.ImmutableArray.Create<object?>(null, null));
        }

        // The call is System.Math's Min, or a method of this compilation whose whole body returns such a Min of its own two parameters: then
        // the two arguments of the Min, as written at the call.

        // UGG override: UGG7001
        // Why: the source of the 2 is the .NET signature: Math.Min(a, b) takes two arguments; the count is of the call's arguments.
        private static bool HasTwoArguments(IInvocationOperation invocation) => invocation.Arguments.Length == 2;

        private static (IMethodSymbol Min, IOperation First, IOperation Second)? ReadMin(FactContext context, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (FactCalls.IsMathType(method.ContainingType))
            {
                return FactCalls.NameIs(method.Name, "Min") && FactTypes.FamilyOf(method.ReturnType) == FactFamily.Integer
                    ? (method.OriginalDefinition, invocation.Arguments[0].Value, invocation.Arguments[1].Value)
                    : null;
            }

            if (context.SymbolFacts.ForwardedReturnOf(method.OriginalDefinition) is not IInvocationOperation inner
                || !HasTwoArguments(inner)
                || !FactCalls.IsMathType(inner.TargetMethod.ContainingType)
                || !FactCalls.NameIs(inner.TargetMethod.Name, "Min")
                || FactTypes.FamilyOf(inner.TargetMethod.ReturnType) != FactFamily.Integer
                || FactContext.Unwrap(inner.Arguments[0].Value) is not IParameterReferenceOperation firstParameter
                || FactContext.Unwrap(inner.Arguments[1].Value) is not IParameterReferenceOperation secondParameter
                || !SymbolEqualityComparer.Default.Equals(firstParameter.Parameter.ContainingSymbol, method.OriginalDefinition)
                || !SymbolEqualityComparer.Default.Equals(secondParameter.Parameter.ContainingSymbol, method.OriginalDefinition))
            {
                return null;
            }

            IArgumentOperation? firstActual = invocation.Arguments.FirstOrDefault(argument => SymbolEqualityComparer.Default.Equals(argument.Parameter?.OriginalDefinition, firstParameter.Parameter));
            IArgumentOperation? secondActual = invocation.Arguments.FirstOrDefault(argument => SymbolEqualityComparer.Default.Equals(argument.Parameter?.OriginalDefinition, secondParameter.Parameter));
            return firstActual is null || secondActual is null ? null : (inner.TargetMethod.OriginalDefinition, firstActual.Value, secondActual.Value);
        }

        // value is a tracked integer x and other is n - x, both through value-keeping conversions.
        private static bool TryMatch(FactContext context, IOperation value, IOperation other, out TrackedValue? small, out TrackedValue? total, out IBinaryOperation? difference)
        {
            small = null;
            total = null;
            difference = null;
            if (context.TryGetKey(value) is not { Kind: TrackedKind.Local or TrackedKind.Parameter } valueKey
                || other is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract, OperatorMethod: null, IsChecked: false } subtract
                || FactTypes.FamilyOf(subtract.Type) != FactFamily.Integer
                || context.TryGetKey(FactContext.Unwrap(subtract.LeftOperand)) is not { } totalKey
                || context.TryGetKey(FactContext.Unwrap(subtract.RightOperand)) is not { } rightKey
                || !rightKey.Equals(valueKey))
            {
                return false;
            }

            small = valueKey;
            total = totalKey;
            difference = subtract;
            return true;
        }

        /// <summary>
        /// For <c>(n - k) + v</c> (either order of the sum) when the state holds <c>k + k &lt;= n</c> and <c>v - k &lt;= 0</c>: the sum is at most
        /// <c>n</c> and so does not overflow, and it is at least the least <c>k</c> plus the least <c>v</c>. Null when the state does not hold both.
        /// </summary>
        public static Interval? SumRange(FactContext context, FactEvaluator evaluator, FactState state, IBinaryOperation sum)
        {
            if (sum.OperatorMethod is not null || FactTypes.FamilyOf(sum.Type) != FactFamily.Integer)
            {
                return null;
            }

            IOperation left = FactContext.Unwrap(sum.LeftOperand);
            IOperation right = FactContext.Unwrap(sum.RightOperand);
            return SumRangeOf(context, evaluator, state, left, right) ?? SumRangeOf(context, evaluator, state, right, left);
        }

        private static Interval? SumRangeOf(FactContext context, FactEvaluator evaluator, FactState state, IOperation difference, IOperation added)
        {
            if (difference is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Subtract, OperatorMethod: null } subtract
                || context.TryGetKey(FactContext.Unwrap(subtract.LeftOperand)) is not { } total
                || context.TryGetKey(FactContext.Unwrap(subtract.RightOperand)) is not { } small
                || context.TryGetKey(added) is not { Kind: TrackedKind.Local or TrackedKind.Parameter } value
                || FactTypes.FamilyOf(value.Type) != FactFamily.Integer
                || !state.HasPredicate(tag => tag.IsHalfRelation(small, total))
                || !state.HoldsDifferenceAtMost(value, small, 0))
            {
                return null;
            }

            Interval least = evaluator.Evaluate(state, subtract.RightOperand).Range;
            Interval addedRange = evaluator.Evaluate(state, added).Range;
            Interval totalRange = evaluator.Evaluate(state, subtract.LeftOperand).Range;
            if (least.Lo is not { } smallLow || smallLow < 0 || addedRange.Lo is not { } addedLow)
            {
                return null;
            }

            if (addedLow > 0 && smallLow > long.MaxValue - addedLow)
            {
                return null;
            }

            Interval floor = Interval.AtLeast(smallLow + addedLow);
            return totalRange.Hi is { } totalHigh ? floor.Meet(Interval.AtMost(totalHigh)) : floor;
        }

        /// <summary>
        /// For <c>n - k</c>: when the state holds <c>k + k &lt;= n</c> and <c>k</c> is at least 0, the difference is at least <c>k</c> (and does not
        /// overflow: it lies between k and n). Null when the state holds no such relation.
        /// </summary>
        public static Interval? DifferenceFloor(FactContext context, FactEvaluator evaluator, FactState state, IBinaryOperation subtract)
        {
            if (subtract.OperatorMethod is not null
                || FactTypes.FamilyOf(subtract.Type) != FactFamily.Integer
                || context.TryGetKey(FactContext.Unwrap(subtract.LeftOperand)) is not { } total
                || context.TryGetKey(FactContext.Unwrap(subtract.RightOperand)) is not { } small
                || !state.HasPredicate(tag => tag.IsHalfRelation(small, total)))
            {
                return null;
            }

            return evaluator.Evaluate(state, subtract.RightOperand).Range.Lo is { } low && low >= 0 ? Interval.AtLeast(low) : null;
        }
    }
}
