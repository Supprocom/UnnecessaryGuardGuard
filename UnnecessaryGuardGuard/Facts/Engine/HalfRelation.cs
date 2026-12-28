using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.CrossMethod;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The relation <c>k + k &lt;= n</c> that a store of <c>Min(x, n - x)</c> into <c>k</c> leaves (both arms of the Min: <c>k &lt;= x</c> and
    /// <c>k &lt;= n - x</c>, which add up to <c>2k &lt;= x + (n - x) = n</c>). When the Min was computed in IEEE-754 single or double precision,
    /// the relation is used only where <c>k</c> is bounded strictly below the type's exact-integer ceiling (<c>2^24</c> for <c>float</c>,
    /// <c>2^53</c> for <c>double</c>), guaranteeing zero rounding error on the winning arm.
    /// </summary>
    internal static class HalfRelation
    {
        // UGG override: UGG7001
        // Why: the source of 16777216 (2^24) is IEEE 754 binary32: its significand is 24 bits wide (23 stored and one implicit), so every integer up to 2^24 is exactly a float; .NET has no named constant for it.
        private const long SingleExactCeiling = 16_777_216;

        // UGG override: UGG7001
        // Why: the source of 9007199254740992 (2^53) is IEEE 754 binary64: its significand is 53 bits wide (52 stored and one implicit), so every integer up to 2^53 is exactly a double; .NET has no named constant for it.
        private const long DoubleExactCeiling = 9_007_199_254_740_992;

        /// <summary>The tag a store of <paramref name="value"/> into <paramref name="key"/> leaves in the state, or null when the store is not such a Min.</summary>
        public static PredicateKey? TagOfStore(FactContext context, FactEvaluator evaluator, FactState before, TrackedValue key, IOperation value)
        {
            if (key.Kind is not (TrackedKind.Local or TrackedKind.Parameter) || FactTypes.FamilyOf(key.Type) != FactFamily.Integer)
            {
                return null;
            }

            IOperation core = UnderIntegerConversions(value);
            if (core is not IInvocationOperation invocation)
            {
                return null;
            }

            var (candidate, isMin) = ReadMinOrPick(context, invocation);
            if (candidate is not { } read)
            {
                return null;
            }

            // Any two of the values may be x and n - x. A Min is within both of them; a pick is within n only when every value it can
            // hand back is that x or that difference.
            IOperation[] values = read.Values.Select(UnwrapNumeric).ToArray();
            if (!TryFindDifference(context, values, out TrackedValue? small, out TrackedValue? total, out IBinaryOperation? difference)
                || total.Equals(key)
                || total.Kind is not (TrackedKind.Local or TrackedKind.Parameter))
            {
                return null;
            }

            if (!isMin && !values.All(value => IsOneOf(context, value, small, total, difference)))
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

            if (!isMin)
            {
                // total - small is within total as small is not negative; small itself must be within it.
                return before.HoldsDifferenceAtMost(small, total, 0)
                    ? PredicateKey.CreateUpperBound(read.Min, key, total, read.MaxExactExclusive)
                    : null;
            }

            Interval minimum = MinRangeOf(evaluator, before, values);
            if (read.MaxExactExclusive is null && !FactTypes.FitsInType(minimum, key.Type))
            {
                return null;
            }

            return PredicateKey.CreateHalfRelation(read.Min, key, total, read.MaxExactExclusive);
        }

        private static bool TryFindDifference(
            FactContext context,
            IOperation[] values,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out TrackedValue? small,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out TrackedValue? total,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IBinaryOperation? difference)
        {
            small = null;
            total = null;
            difference = null;
            foreach (IOperation one in values)
            {
                foreach (IOperation other in values)
                {
                    if (difference is null && TryMatch(context, one, other, out TrackedValue? matched, out TrackedValue? whole, out IBinaryOperation? subtraction))
                    {
                        (small, total, difference) = (matched, whole, subtraction);
                    }
                }
            }

            return small is not null && total is not null && difference is not null;
        }

        // The value under the conversions that give an integer from an integer or a floating-point value.
        private static IOperation UnderIntegerConversions(IOperation value)
        {
            IOperation core = value;
            while (core is IConversionOperation { IsTryCast: false, OperatorMethod: null } conversion
                && FactTypes.FamilyOf(conversion.Type) == FactFamily.Integer
                && FactTypes.FamilyOf(conversion.Operand.Type) is FactFamily.Integer or FactFamily.Float)
            {
                core = conversion.Operand;
            }

            return core;
        }

        // The values the call picks between: a Min's, or else those of a call that hands back one of its arguments.
        private static ((IMethodSymbol Min, ImmutableArray<IOperation> Values, long? MaxExactExclusive)? Call, bool IsMin) ReadMinOrPick(
            FactContext context,
            IInvocationOperation invocation)
        {
            // A call that is not known to be a Min but hands back one of its arguments still stays below a bound both are within.
            var candidate = ReadMin(context, invocation);
            var isMin = candidate is not null;
            if (!isMin
                && MayPickAnArgument(invocation.TargetMethod)
                && IsArgumentPick(context, invocation.TargetMethod))
            {
                candidate = (invocation.TargetMethod.OriginalDefinition, ValuesOf(invocation), ExactCeilingOf(invocation.TargetMethod.ReturnType));
            }

            return (candidate, isMin);
        }

        private static ImmutableArray<IOperation> ValuesOf(IInvocationOperation invocation) =>
            invocation.Arguments.Select(static argument => argument.Value).ToImmutableArray();

        // The cheap part of the question, from the signature alone.
        private static bool MayPickAnArgument(IMethodSymbol method) =>
            method is { IsStatic: true, Parameters.IsEmpty: false }
            && method.Parameters.All(parameter => SymbolEqualityComparer.Default.Equals(parameter.Type, method.ReturnType));

        // The answer rests on another method's body, which the solve's receipt does not name: the solve is not to be reused.
        private static bool IsArgumentPick(FactContext context, IMethodSymbol method)
        {
            SolveReceipt.NoteUncacheable();
            return context.CompilationFacts?.IsArgumentPick(method) == true;
        }

        private static IOperation UnwrapNumeric(IOperation operation)
        {
            IOperation cur = FactContext.Unwrap(operation);
            while (cur is IConversionOperation { IsTryCast: false, OperatorMethod: null } conv
                && FactTypes.FamilyOf(conv.Type) == FactFamily.Float
                && FactTypes.FamilyOf(conv.Operand.Type) == FactFamily.Integer)
            {
                cur = FactContext.Unwrap(conv.Operand);
            }

            return cur;
        }

        private static long? ExactCeilingOf(ITypeSymbol returnType) =>
            FactTypes.FamilyOf(returnType) == FactFamily.Float
                ? (FactTypes.IsSingle(returnType) ? SingleExactCeiling : DoubleExactCeiling)
                : null;

        private static Interval MinRangeOf(FactEvaluator evaluator, FactState before, IOperation[] values)
        {
            Interval? minimum = null;
            foreach (IOperation item in values)
            {
                Interval range = evaluator.Evaluate(before, item).Range;
                minimum = minimum is { } current ? FactArithmetic.MinRange(current, range) : range;
            }

            return minimum ?? Interval.Empty;
        }

        private static (IMethodSymbol Min, ImmutableArray<IOperation> Values, long? MaxExactExclusive)? ReadMin(FactContext context, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (FactCalls.IsMathType(method.ContainingType))
            {
                return IsIntegerMathMin(method)
                    ? (method.OriginalDefinition, MinValuesOf(invocation), ExactCeilingOf(method.ReturnType))
                    : null;
            }

            if (context.SymbolFacts.ForwardedReturnOf(method.OriginalDefinition) is IInvocationOperation inner
                && IsIntegerMathMin(inner.TargetMethod))
            {
                var values = ImmutableArray.CreateBuilder<IOperation>(inner.Arguments.Length);
                foreach (IArgumentOperation forwarded in inner.Arguments)
                {
                    if (FactContext.Unwrap(forwarded.Value) is not IParameterReferenceOperation read
                        || !SymbolEqualityComparer.Default.Equals(read.Parameter.ContainingSymbol, method.OriginalDefinition)
                        || invocation.Arguments.FirstOrDefault(argument => SymbolEqualityComparer.Default.Equals(argument.Parameter?.OriginalDefinition, read.Parameter))?.Value is not { } value)
                    {
                        return null;
                    }

                    values.Add(value);
                }

                return (inner.TargetMethod.OriginalDefinition, values.ToImmutable(), ExactCeilingOf(inner.TargetMethod.ReturnType));
            }

            return null;
        }

        private static bool IsIntegerMathMin(IMethodSymbol method) =>
            FactCalls.IsMathType(method.ContainingType)
            && FactCalls.NameIs(method.Name, "Min")
            && FactTypes.FamilyOf(method.ReturnType) == FactFamily.Integer;

        // Nested integer Math.Min calls flatten to all of their operands because Math.Min is associative and implicit integer
        // widenings preserve every value.
        private static ImmutableArray<IOperation> MinValuesOf(IInvocationOperation invocation)
        {
            var values = ImmutableArray.CreateBuilder<IOperation>();
            var pending = new Stack<IInvocationOperation>();
            pending.Push(invocation);
            while (pending.Count > 0)
            {
                IInvocationOperation current = pending.Pop();
                foreach (IArgumentOperation argument in current.Arguments)
                {
                    if (FactContext.Unwrap(argument.Value) is IInvocationOperation inner && IsIntegerMathMin(inner.TargetMethod))
                    {
                        pending.Push(inner);
                    }
                    else
                    {
                        values.Add(argument.Value);
                    }
                }
            }

            return values.ToImmutable();
        }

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

        // True when the value is x, n - x or n itself: each is within n.
        private static bool IsOneOf(FactContext context, IOperation value, TrackedValue small, TrackedValue total, IBinaryOperation difference) =>
            context.TryGetKey(value) is { } key && (key.Equals(small) || key.Equals(total))
            || (TryMatch(context, FactContext.Unwrap(difference.RightOperand), value, out _, out TrackedValue? whole, out _) && total.Equals(whole));

        private static bool HoldsExactHalfRelation(FactState state, TrackedValue small, TrackedValue total, Interval smallRange)
        {
            long? ceiling = null;
            bool matched = state.HasPredicate(tag => tag.IsHalfRelation(small, total, out ceiling));
            return matched && (ceiling is not { } maxExact || (smallRange.Hi is { } hi && hi < maxExact));
        }

        private static bool HoldsExactUpperBound(FactState state, TrackedValue small, TrackedValue total, Interval smallRange)
        {
            long? ceiling = null;
            bool matched = state.HasPredicate(tag => tag.IsUpperBound(small, total, out ceiling));
            return matched && (ceiling is not { } maxExact || (smallRange.Hi is { } hi && hi < maxExact));
        }

        /// <summary>
        /// For <c>(n - k) + v</c> (either order of the sum) when the state holds <c>k + k &lt;= n</c> and <c>v - k &lt;= 0</c>: the sum is at most
        /// <c>n</c> and so does not overflow, and it is at least the least <c>k</c> plus the least <c>v</c>. Null when the state does not hold both.
        /// </summary>
        public static Interval? SumRange(FactContext context, FactEvaluator evaluator, FactState state, IBinaryOperation sum)
        {
            if (!state.HasPredicates || sum.OperatorMethod is not null || FactTypes.FamilyOf(sum.Type) != FactFamily.Integer)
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
                || !state.HoldsDifferenceAtMost(value, small, 0))
            {
                return null;
            }

            Interval least = evaluator.Evaluate(state, subtract.RightOperand).Range;
            Interval addedRange = evaluator.Evaluate(state, added).Range;
            Interval totalRange = evaluator.Evaluate(state, subtract.LeftOperand).Range;
            if (addedRange.Lo is not { } addedLow)
            {
                return null;
            }

            long smallLow;
            if (HoldsExactHalfRelation(state, small, total, least))
            {
                if (least.Lo is not { } low || low < 0)
                {
                    return null;
                }

                smallLow = low;
            }
            else if (addedLow >= 0 && HoldsExactUpperBound(state, small, total, least))
            {
                // The added value is at most small and not negative, so small is not negative and total - small is at least 0.
                smallLow = 0;
            }
            else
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
            if (!state.HasPredicates
                || subtract.OperatorMethod is not null
                || FactTypes.FamilyOf(subtract.Type) != FactFamily.Integer
                || context.TryGetKey(FactContext.Unwrap(subtract.LeftOperand)) is not { } total
                || context.TryGetKey(FactContext.Unwrap(subtract.RightOperand)) is not { } small)
            {
                return null;
            }

            Interval least = evaluator.Evaluate(state, subtract.RightOperand).Range;
            return HoldsExactHalfRelation(state, small, total, least) && least.Lo is { } low && low >= 0 ? Interval.AtLeast(low) : null;
        }
    }
}
