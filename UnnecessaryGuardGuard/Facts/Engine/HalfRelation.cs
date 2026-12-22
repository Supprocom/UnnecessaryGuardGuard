using System.Collections.Generic;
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

            IOperation core = value;
            while (core is IConversionOperation { IsTryCast: false, OperatorMethod: null } conversion
                && FactTypes.FamilyOf(conversion.Type) == FactFamily.Integer
                && FactTypes.FamilyOf(conversion.Operand.Type) is FactFamily.Integer or FactFamily.Float)
            {
                core = conversion.Operand;
            }

            if (core is not IInvocationOperation invocation
                || !HasTwoArguments(invocation)
                || ReadMin(context, invocation) is not { } read)
            {
                return null;
            }

            IOperation first = UnwrapNumeric(read.First);
            IOperation second = UnwrapNumeric(read.Second);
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
            if (read.MaxExactExclusive is null && !FactTypes.FitsInType(minimum, key.Type))
            {
                return null;
            }

            return PredicateKey.CreateHalfRelation(read.Min, key, total, read.MaxExactExclusive);
        }

        // UGG override: UGG7001
        // Why: the source of the 2 is the .NET signature: Math.Min(a, b) takes two arguments; the count is of the call's arguments.
        private static bool HasTwoArguments(IInvocationOperation invocation) => invocation.Arguments.Length == 2;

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

        private static (IMethodSymbol Min, IOperation First, IOperation Second, long? MaxExactExclusive)? ReadMin(FactContext context, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (FactCalls.IsMathType(method.ContainingType))
            {
                return FactCalls.NameIs(method.Name, "Min") && FactTypes.FamilyOf(method.ReturnType) is FactFamily.Integer or FactFamily.Float
                    ? (method.OriginalDefinition, invocation.Arguments[0].Value, invocation.Arguments[1].Value, ExactCeilingOf(method.ReturnType))
                    : null;
            }

            if (context.SymbolFacts.ForwardedReturnOf(method.OriginalDefinition) is IInvocationOperation inner
                && HasTwoArguments(inner)
                && FactCalls.IsMathType(inner.TargetMethod.ContainingType)
                && FactCalls.NameIs(inner.TargetMethod.Name, "Min")
                && FactTypes.FamilyOf(inner.TargetMethod.ReturnType) is FactFamily.Integer or FactFamily.Float
                && FactContext.Unwrap(inner.Arguments[0].Value) is IParameterReferenceOperation firstParameter
                && FactContext.Unwrap(inner.Arguments[1].Value) is IParameterReferenceOperation secondParameter
                && SymbolEqualityComparer.Default.Equals(firstParameter.Parameter.ContainingSymbol, method.OriginalDefinition)
                && SymbolEqualityComparer.Default.Equals(secondParameter.Parameter.ContainingSymbol, method.OriginalDefinition))
            {
                IArgumentOperation? a0 = invocation.Arguments.FirstOrDefault(argument => SymbolEqualityComparer.Default.Equals(argument.Parameter?.OriginalDefinition, firstParameter.Parameter));
                IArgumentOperation? a1 = invocation.Arguments.FirstOrDefault(argument => SymbolEqualityComparer.Default.Equals(argument.Parameter?.OriginalDefinition, secondParameter.Parameter));
                return a0 is null || a1 is null ? null : (inner.TargetMethod.OriginalDefinition, a0.Value, a1.Value, ExactCeilingOf(inner.TargetMethod.ReturnType));
            }

            return context.CompilationFacts is { } compFacts && IsNonNegativeMinBody(compFacts, method.OriginalDefinition, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default))
                ? (method.OriginalDefinition, invocation.Arguments[0].Value, invocation.Arguments[1].Value, ExactCeilingOf(method.ReturnType))
                : null;
        }

        private static bool IsNonNegativeMinBody(CompilationFacts compFacts, IMethodSymbol method, HashSet<IMethodSymbol> visited)
        {
            bool replaceable = method.IsAbstract || method.IsVirtual || (method.IsOverride && !method.IsSealed);
            if (replaceable
                || !method.IsStatic
                || method.Parameters.Length != 2
                || FactTypes.FamilyOf(method.ReturnType) is not (FactFamily.Integer or FactFamily.Float)
                || compFacts.BodyRootOf(method) is not { } body)
            {
                return false;
            }

            if (!visited.Add(method))
            {
                return true;
            }

            IParameterSymbol p0 = method.Parameters[0];
            IParameterSymbol p1 = method.Parameters[1];
            var returns = body.DescendantsAndSelf().OfType<IReturnOperation>().ToList();
            return returns.Count > 0 && returns.All(r => r.ReturnedValue is not null && IsReturnOfNonNegativeMin(compFacts, r, r.ReturnedValue, p0, p1, visited));
        }

        private static bool IsReturnOfNonNegativeMin(
            CompilationFacts compFacts,
            IReturnOperation retOp,
            IOperation expr,
            IParameterSymbol p0,
            IParameterSymbol p1,
            HashSet<IMethodSymbol> visited)
        {
            if (retOp.Parent is IConditionalOperation { WhenFalse: null } guardIf
                && ReferenceEquals(guardIf.WhenTrue, retOp)
                && IsNanCheckCondition(compFacts, guardIf.Condition))
            {
                return true;
            }

            IOperation u = FactContext.Unwrap(expr);
            switch (u)
            {
                case IInvocationOperation call when HasTwoArguments(call):
                    bool forwardsParams = (IsParam(call.Arguments[0].Value, p0) && IsParam(call.Arguments[1].Value, p1))
                        || (IsParam(call.Arguments[0].Value, p1) && IsParam(call.Arguments[1].Value, p0));
                    return forwardsParams
                        && ((FactCalls.IsMathType(call.TargetMethod.ContainingType) && FactCalls.NameIs(call.TargetMethod.Name, "Min"))
                            || IsNonNegativeMinBody(compFacts, call.TargetMethod.OriginalDefinition, visited));
                case IConditionalOperation { WhenFalse: { } wf } cond:
                    if (IsNanCheckCondition(compFacts, cond.Condition))
                    {
                        return IsReturnOfNonNegativeMin(compFacts, retOp, wf, p0, p1, visited);
                    }

                    return IsOrderedTernaryMin(compFacts, cond.Condition, cond.WhenTrue, wf, p0, p1);
                default:
                    return false;
            }
        }

        private static bool IsOrderedTernaryMin(CompilationFacts compFacts, IOperation condition, IOperation whenTrue, IOperation whenFalse, IParameterSymbol p0, IParameterSymbol p1)
        {
            if (FactContext.Unwrap(condition) is not IBinaryOperation cmp)
            {
                return false;
            }

            if (cmp.OperatorKind is BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.LessThan)
            {
                return (IsOrderKeyOf(compFacts, cmp.LeftOperand, p0) && IsOrderKeyOf(compFacts, cmp.RightOperand, p1) && IsParam(whenTrue, p0) && IsParam(whenFalse, p1))
                    || (IsOrderKeyOf(compFacts, cmp.LeftOperand, p1) && IsOrderKeyOf(compFacts, cmp.RightOperand, p0) && IsParam(whenTrue, p1) && IsParam(whenFalse, p0));
            }

            return false;
        }

        private static bool IsOrderKeyOf(CompilationFacts compFacts, IOperation expr, IParameterSymbol param)
        {
            if (IsParam(expr, param))
            {
                return true;
            }

            return FactContext.Unwrap(expr) is IInvocationOperation keyCall
                && keyCall.Arguments.Length == 1
                && IsParam(keyCall.Arguments[0].Value, param)
                && IsMonotoneNonNegativeFloatKey(compFacts, keyCall.TargetMethod.OriginalDefinition);
        }

        private static bool IsMonotoneNonNegativeFloatKey(CompilationFacts compFacts, IMethodSymbol method) =>
            compFacts.BodyRootOf(method) is { } body
            && body.DescendantsAndSelf().OfType<IInvocationOperation>().Any(inv =>
                WellKnown.IsLibraryType(inv.TargetMethod.ContainingType, "System.BitConverter")
                && inv.TargetMethod.Name is "SingleToInt32Bits" or "DoubleToInt64Bits")
            && body.DescendantsAndSelf().OfType<IReturnOperation>().All(r =>
                r.ReturnedValue is IConditionalOperation { Condition: IBinaryOperation { OperatorKind: BinaryOperatorKind.GreaterThanOrEqual }, WhenTrue: ILocalReferenceOperation });

        private static bool IsNanCheckCondition(CompilationFacts compFacts, IOperation condition)
        {
            IOperation u = FactContext.Unwrap(condition);
            if (u is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } orOp)
            {
                return IsNanCheckCondition(compFacts, orOp.LeftOperand) && IsNanCheckCondition(compFacts, orOp.RightOperand);
            }

            return u is IInvocationOperation call
                && ((call.TargetMethod.ContainingType.SpecialType is SpecialType.System_Single or SpecialType.System_Double
                        && FactCalls.NameIs(call.TargetMethod.Name, "IsNaN"))
                    || (compFacts.ForwardedReturnOf(call.TargetMethod.OriginalDefinition) is { } body && ExprTestsNan(compFacts, body)));
        }

        private static bool ExprTestsNan(CompilationFacts compFacts, IOperation expr) =>
            expr.DescendantsAndSelf().OfType<IInvocationOperation>().Any(inv =>
                (inv.TargetMethod.ContainingType.SpecialType is SpecialType.System_Single or SpecialType.System_Double && FactCalls.NameIs(inv.TargetMethod.Name, "IsNaN"))
                || (WellKnown.IsLibraryType(inv.TargetMethod.ContainingType, "System.BitConverter") && inv.TargetMethod.Name is "SingleToInt32Bits" or "DoubleToInt64Bits")
                || (compFacts.ForwardedReturnOf(inv.TargetMethod.OriginalDefinition) is { } inner && ExprTestsNan(compFacts, inner)));

        private static bool IsParam(IOperation expr, IParameterSymbol param) =>
            FactContext.Unwrap(expr) is IParameterReferenceOperation p && SymbolEqualityComparer.Default.Equals(p.Parameter.OriginalDefinition, param);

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

        private static bool HoldsExactHalfRelation(FactState state, TrackedValue small, TrackedValue total, Interval smallRange)
        {
            long? ceiling = null;
            bool matched = state.HasPredicate(tag => tag.IsHalfRelation(small, total, out ceiling));
            return matched && (ceiling is not { } maxExact || (smallRange.Hi is { } hi && hi < maxExact));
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
                || !state.HoldsDifferenceAtMost(value, small, 0))
            {
                return null;
            }

            Interval least = evaluator.Evaluate(state, subtract.RightOperand).Range;
            if (!HoldsExactHalfRelation(state, small, total, least))
            {
                return null;
            }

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
                || context.TryGetKey(FactContext.Unwrap(subtract.RightOperand)) is not { } small)
            {
                return null;
            }

            Interval least = evaluator.Evaluate(state, subtract.RightOperand).Range;
            return HoldsExactHalfRelation(state, small, total, least) && least.Lo is { } low && low >= 0 ? Interval.AtLeast(low) : null;
        }
    }
}
