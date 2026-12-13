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
    /// The operands of a part and whether their own facts already decide it: a comparison of two values whose facts cannot meet,
    /// or a null test of a value known to be (not) null. Anything that needs a relation between two values, or a fact the state
    /// holds for a value the part only reaches through another, is not decided here.
    /// </summary>
    internal static class OperandProof
    {
        /// <summary>
        /// The operands a part reads: the sides of each comparison, through <c>&amp;&amp;</c>, <c>||</c>, <c>!</c> and conversions,
        /// the value of an <c>is</c> test, and any other boolean expression as it stands. The arguments of a call are not walked.
        /// </summary>
        public static IEnumerable<IOperation> OperandsOf(IOperation condition)
        {
            IOperation operation = ValidityTests.StripConversions(condition) ?? condition;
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

        /// <summary>True when the facts of the operands alone make <paramref name="condition"/> impossible to have the truth <paramref name="truth"/>.</summary>
        public static bool Excludes(MethodFacts facts, FactState state, IOperation condition, bool truth)
        {
            IOperation operation = ValidityTests.StripConversions(condition) ?? condition;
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
                default:
                    return false;
            }
        }

        private static bool ExcludesComparison(MethodFacts facts, FactState state, IBinaryOperation comparison, bool truth)
        {
            IOperation left = Strip(comparison.LeftOperand);
            IOperation right = Strip(comparison.RightOperand);
            bool equality = comparison.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals;
            if (equality && (IsNullConstant(left) || IsNullConstant(right)))
            {
                IOperation tested = IsNullConstant(right) ? left : right;
                NullState nullness = facts.Evaluate(state, tested).Nullness;
                return (comparison.OperatorKind == BinaryOperatorKind.Equals) == truth
                    ? nullness == NullState.NotNull
                    : nullness == NullState.Null;
            }

            bool integers = FactTypes.FamilyOf(left.Type) == FactFamily.Integer
                && FactTypes.FamilyOf(right.Type) == FactFamily.Integer
                && !FactTypes.IsNullableValue(left.Type)
                && !FactTypes.IsNullableValue(right.Type);
            if (!integers)
            {
                return false;
            }

            BinaryOperatorKind kind = truth ? comparison.OperatorKind : FactRelations.Negate(comparison.OperatorKind);
            ValueFact leftFact = facts.Evaluate(state, left);
            ValueFact rightFact = facts.Evaluate(state, right);
            return FactReduction.NarrowInteger(leftFact, kind, rightFact, lifted: false).IsEmpty
                || FactReduction.NarrowInteger(rightFact, FactRelations.Mirror(kind), leftFact, lifted: false).IsEmpty;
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
