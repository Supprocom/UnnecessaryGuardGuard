using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The operands of a part and whether their own facts already decide it: a comparison or pattern whose operand facts cannot
    /// meet, or a null test of a value known to be (not) null. Anything that needs a relation between two values is not decided
    /// here; the engine's own comparisons of facts are used, not a second set of rules.
    /// </summary>
    internal static class OperandProof
    {
        /// <summary>
        /// The operands a part reads: the sides of each comparison, through <c>&amp;&amp;</c>, <c>||</c>, <c>!</c> and conversions,
        /// the value of an <c>is</c> test, and any other boolean expression as it stands. The arguments of a call are not walked.
        /// </summary>
        public static IEnumerable<IOperation> OperandsOf(IOperation condition)
        {
            if (!Analysis.DeepStack.HasSufficientExecutionStack())
            {
                return OperandsOfOnFreshStack(condition);
            }

            IOperation operation = Strip(condition);
            switch (operation)
            {
                case IBinaryOperation logical when IsLogical(logical):
                    return OperandsOf(logical.LeftOperand).Concat(OperandsOf(logical.RightOperand));
                case IBinaryOperation comparison when FactRelations.IsComparison(comparison.OperatorKind):
                    return new[] { Strip(comparison.LeftOperand), Strip(comparison.RightOperand) };
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                    return OperandsOf(negation.Operand);
                case IIsPatternOperation test:
                    return new[] { Strip(test.Value) };
                default:
                    return new[] { operation };
            }
        }

        /// <summary>
        /// The fact of an operand: its value, or for the length of a tracked value (<c>s.Length</c>, <c>list.Count</c>) the length
        /// the state holds for that value.
        /// </summary>
        public static ValueFact FactOf(MethodFacts facts, FactState state, IOperation operand) =>
            facts.Context.TryGetTarget(operand, FactFamily.Integer) is { IsLength: true } target
                ? FactTypes.TopOfExpression(operand.Type).WithRange(state.Get(target.Key).Length)
                : KeyOf(facts, state, operand) is { } key ? RefineFloatClasses(facts, state, key, state.Get(key)) : facts.Evaluate(state, operand);

        // A definition in the state (such as v1 = Math.Tanh(a[i]) after v1 was narrowed to NaN) can rule out float classes of an
        // operand without having narrowed the operand's stored entry yet; testing each class through the definitions recovers it.
        private static ValueFact RefineFloatClasses(MethodFacts facts, FactState state, TrackedValue key, ValueFact stored)
        {
            if (FactTypes.FamilyOf(key.Type) != FactFamily.Float || !state.Definitions.Any())
            {
                return stored;
            }

            int surviving = FloatClass.EachBit
                .Where(bit => (stored.Floats.Bits & bit) != 0 && !facts.Refine(state.With(key, WithSingleFloatClass(stored, bit))).IsBottom)
                .Aggregate(0, static (acc, bit) => acc | bit);
            return surviving == stored.Floats.Bits ? stored : stored.WithFloats(FloatClass.FromBits(surviving));
        }

        private static ValueFact WithSingleFloatClass(ValueFact stored, int bit) =>
            bit switch
            {
                FloatClass.NegativeInfinityBit => stored.WithFloats(FloatClass.NegativeInfinity).WithFloatRange(stored.FloatRange.Meet(FloatInterval.Range(double.NegativeInfinity, double.NegativeInfinity))),
                FloatClass.PositiveInfinityBit => stored.WithFloats(FloatClass.PositiveInfinity).WithFloatRange(stored.FloatRange.Meet(FloatInterval.Range(double.PositiveInfinity, double.PositiveInfinity))),
                _ => stored.WithFloats(FloatClass.FromBits(bit)),
            };

        /// <summary>
        /// The tracked value an operand is: the value a flow capture is a copy of, while the state still holds that copy, or the
        /// operand's own key. Null when the engine does not track the operand.
        /// </summary>
        public static TrackedValue? KeyOf(MethodFacts facts, FactState state, IOperation operand) =>
            facts.Context.TryGetKey(operand) is { } key
                ? key.Kind == TrackedKind.Capture ? state.AliasOf(key.Capture) ?? key : key
                : null;

        /// <summary>True when the facts of the operands alone make <paramref name="condition"/> impossible to have the truth <paramref name="truth"/>.</summary>
        public static bool Excludes(MethodFacts facts, FactState state, IOperation condition, bool truth)
        {
            if (!Analysis.DeepStack.HasSufficientExecutionStack())
            {
                return ExcludesOnFreshStack(facts, state, condition, truth);
            }

            IOperation operation = Strip(condition);
            switch (operation)
            {
                case IBinaryOperation logical when IsAnd(logical):
                    return truth
                        ? Excludes(facts, state, logical.LeftOperand, true) || Excludes(facts, state, logical.RightOperand, true)
                        : Excludes(facts, state, logical.LeftOperand, false) && Excludes(facts, state, logical.RightOperand, false);
                case IBinaryOperation logical when IsOr(logical):
                    return truth
                        ? Excludes(facts, state, logical.LeftOperand, true) && Excludes(facts, state, logical.RightOperand, true)
                        : Excludes(facts, state, logical.LeftOperand, false) || Excludes(facts, state, logical.RightOperand, false);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                    return Excludes(facts, state, negation.Operand, !truth);
                case IBinaryOperation comparison when FactRelations.IsComparison(comparison.OperatorKind):
                    return ExcludesComparison(facts, state, comparison, truth);
                case IIsPatternOperation test:
                    return ExcludesPattern(facts, state, Strip(test.Value), test.Pattern, truth);
                default:
                    return operation.Type?.SpecialType == SpecialType.System_Boolean
                        && facts.Evaluate(state, operation).Range is { IsPoint: true, Lo: { } settled }
                        && settled == (truth ? 0 : 1);
            }
        }

        /// <summary>
        /// The operands whose facts make <paramref name="condition"/> impossible to have the truth <paramref name="truth"/>: for
        /// <c>a &amp;&amp; b</c> the operands of the side that is impossible, not of both. Null when the operands' facts do not decide it.
        /// </summary>
        public static IEnumerable<IOperation>? Deciding(MethodFacts facts, FactState state, IOperation condition, bool truth)
        {
            if (!Analysis.DeepStack.HasSufficientExecutionStack())
            {
                return DecidingOnFreshStack(facts, state, condition, truth);
            }

            if (!Excludes(facts, state, condition, truth))
            {
                return null;
            }

            IOperation operation = Strip(condition);
            switch (operation)
            {
                case IBinaryOperation logical when IsAnd(logical):
                    return truth
                        ? Deciding(facts, state, Excludes(facts, state, logical.LeftOperand, true) ? logical.LeftOperand : logical.RightOperand, true)
                        : Both(facts, state, logical, false);
                case IBinaryOperation logical when IsOr(logical):
                    return truth
                        ? Both(facts, state, logical, true)
                        : Deciding(facts, state, Excludes(facts, state, logical.LeftOperand, false) ? logical.LeftOperand : logical.RightOperand, false);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                    return Deciding(facts, state, negation.Operand, !truth);
                default:
                    return OperandsOf(operation);
            }
        }

        // Apart from the walkers, so their closures are only allocated when the stack is low.
        private static IEnumerable<IOperation> OperandsOfOnFreshStack(IOperation condition) =>
            Analysis.DeepStack.RunOnSufficientStack(() => OperandsOf(condition));

        private static bool ExcludesOnFreshStack(MethodFacts facts, FactState state, IOperation condition, bool truth) =>
            Analysis.DeepStack.RunOnSufficientStack(() => Excludes(facts, state, condition, truth));

        private static IEnumerable<IOperation>? DecidingOnFreshStack(MethodFacts facts, FactState state, IOperation condition, bool truth) =>
            Analysis.DeepStack.RunOnSufficientStack(() => Deciding(facts, state, condition, truth));

        private static IEnumerable<IOperation> Both(MethodFacts facts, FactState state, IBinaryOperation logical, bool truth) =>
            (Deciding(facts, state, logical.LeftOperand, truth) ?? OperandsOf(logical.LeftOperand))
                .Concat(Deciding(facts, state, logical.RightOperand, truth) ?? OperandsOf(logical.RightOperand));

        /// <summary>The value, when its nullness alone makes "is (not) null" impossible; otherwise null.</summary>
        public static IEnumerable<IOperation>? DecidingNull(MethodFacts facts, FactState state, IOperation value, bool wantNull) =>
            ExcludesNull(facts.Evaluate(state, value).Nullness, wantNull) ? new[] { value } : null;

        /// <summary>The value, when it is known to be neither null nor empty (so <c>IsNullOrEmpty</c> is impossible); otherwise null.</summary>
        public static IEnumerable<IOperation>? DecidingNotEmpty(MethodFacts facts, FactState state, IOperation value)
        {
            ValueFact fact = facts.Evaluate(state, value);
            return fact.Nullness == NullState.NotNull && fact.Length.Lo is > 0 ? new[] { value } : null;
        }

        /// <summary>The two operands, when their facts alone make <c>left kind right</c> impossible; otherwise null.</summary>
        public static IEnumerable<IOperation>? DecidingRelation(MethodFacts facts, FactState state, IOperation left, BinaryOperatorKind kind, IOperation right, bool truth) =>
            ExcludesRelation(facts, state, Strip(left), kind, FactOf(facts, state, Strip(right)), Strip(right), truth) ? new[] { left, right } : null;

        private static bool ExcludesComparison(MethodFacts facts, FactState state, IBinaryOperation comparison, bool truth)
        {
            IOperation left = Strip(comparison.LeftOperand);
            IOperation right = Strip(comparison.RightOperand);
            bool equality = comparison.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals;
            if (equality && (IsNullConstant(left) || IsNullConstant(right)))
            {
                IOperation tested = IsNullConstant(right) ? left : right;
                return ExcludesNull(facts.Evaluate(state, tested).Nullness, wantNull: (comparison.OperatorKind == BinaryOperatorKind.Equals) == truth);
            }

            return ExcludesRelation(facts, state, left, comparison.OperatorKind, FactOf(facts, state, right), right, truth);
        }

        private static bool ExcludesPattern(MethodFacts facts, FactState state, IOperation value, IPatternOperation pattern, bool truth)
        {
            switch (pattern)
            {
                case INegatedPatternOperation negated:
                    return ExcludesPattern(facts, state, value, negated.Pattern, !truth);
                case IBinaryPatternOperation { OperatorKind: BinaryOperatorKind.Or } either:
                    return truth
                        ? ExcludesPattern(facts, state, value, either.LeftPattern, true) && ExcludesPattern(facts, state, value, either.RightPattern, true)
                        : ExcludesPattern(facts, state, value, either.LeftPattern, false) || ExcludesPattern(facts, state, value, either.RightPattern, false);
                case IBinaryPatternOperation { OperatorKind: BinaryOperatorKind.And } both:
                    return truth
                        ? ExcludesPattern(facts, state, value, both.LeftPattern, true) || ExcludesPattern(facts, state, value, both.RightPattern, true)
                        : ExcludesPattern(facts, state, value, both.LeftPattern, false) && ExcludesPattern(facts, state, value, both.RightPattern, false);
                case IConstantPatternOperation constant when IsNullConstant(constant.Value):
                    return ExcludesNull(facts.Evaluate(state, value).Nullness, wantNull: truth);
                case IConstantPatternOperation constant:
                    return ExcludesRelation(facts, state, value, BinaryOperatorKind.Equals, FactOf(facts, state, constant.Value), constant.Value, truth);
                case IRelationalPatternOperation relational:
                    return ExcludesRelation(facts, state, value, relational.OperatorKind, FactOf(facts, state, relational.Value), relational.Value, truth);
                default:
                    return false;
            }
        }

        private static bool ExcludesNull(NullState nullness, bool wantNull) =>
            wantNull ? nullness == NullState.NotNull : nullness == NullState.Null;

        // The engine's own narrowing of a fact by a comparison: integers by range and small set, floats by class and range.
        private static bool ExcludesRelation(MethodFacts facts, FactState state, IOperation left, BinaryOperatorKind comparison, ValueFact rightFact, IOperation right, bool truth)
        {
            FactFamily family = FactTypes.FamilyOf(left.Type);
            if (family != FactTypes.FamilyOf(right.Type) || FactTypes.IsNullableValue(left.Type) || FactTypes.IsNullableValue(right.Type))
            {
                return false;
            }

            ValueFact leftFact = FactOf(facts, state, left);
            switch (family)
            {
                case FactFamily.Integer:
                    BinaryOperatorKind kind = truth ? comparison : FactRelations.Negate(comparison);
                    return FactReduction.NarrowInteger(leftFact, kind, rightFact, lifted: false).IsEmpty
                        || FactReduction.NarrowInteger(rightFact, FactRelations.Mirror(kind), leftFact, lifted: false).IsEmpty;
                case FactFamily.Float:
                    return FactRelations.NarrowFloat(leftFact.Floats, comparison, rightFact.Floats, truth).IsEmpty
                        || FactRelations.NarrowFloat(rightFact.Floats, FactRelations.Mirror(comparison), leftFact.Floats, truth).IsEmpty
                        || leftFact.FloatRange.Meet(FactAssumer.RangeAllowed(truth ? comparison : FactRelations.Negate(comparison), rightFact.FloatRange)).IsEmpty
                        || rightFact.FloatRange.Meet(FactAssumer.RangeAllowed(FactRelations.Mirror(truth ? comparison : FactRelations.Negate(comparison)), leftFact.FloatRange)).IsEmpty;
                default:
                    return false;
            }
        }

        private static IOperation Strip(IOperation operation) => ValidityTests.StripConversions(operation) ?? operation;

        private static bool IsNullConstant(IOperation operation) => operation.ConstantValue is { HasValue: true, Value: null };

        private static bool IsAnd(IBinaryOperation binary) =>
            binary.OperatorKind == BinaryOperatorKind.ConditionalAnd
            || (binary.OperatorKind == BinaryOperatorKind.And && binary.Type?.SpecialType == SpecialType.System_Boolean);

        private static bool IsOr(IBinaryOperation binary) =>
            binary.OperatorKind == BinaryOperatorKind.ConditionalOr
            || (binary.OperatorKind == BinaryOperatorKind.Or && binary.Type?.SpecialType == SpecialType.System_Boolean);

        private static bool IsLogical(IBinaryOperation binary) => IsAnd(binary) || IsOr(binary);
    }
}
