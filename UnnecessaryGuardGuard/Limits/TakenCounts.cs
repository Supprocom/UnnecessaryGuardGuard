using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// The count of Take(n), and of TakeLast(n), is the smaller of n and the count of the whole. A comparison of it with a constant that
    /// answers the same for every count of n or more as it does for n says what the whole count would say: the Take loses nothing, and
    /// neither n nor the constant limits anything.
    /// </summary>
    internal static class TakenCounts
    {
        /// <summary>True when <paramref name="compared"/> is such a count, compared only where nothing is lost.</summary>
        public static bool AsksOnlyAboutTheTaken(IOperation compared) =>
            ValidityTests.StripConversions(compared) is IInvocationOperation count
            && IsCountOfAll(count)
            && ValidityTests.StripConversions(ArgumentOf(count, "source")) is IInvocationOperation take
            && LosesNothing(take);

        /// <summary>True when the only use of <paramref name="take"/> is such a comparison of its count.</summary>
        public static bool LosesNothing(IInvocationOperation take) =>
            IsLinq(take, "Take", "TakeLast")
            && TakenBy(take) is { } taken
            && Above(take) is IArgumentOperation { Parent: IInvocationOperation count }
            && IsCountOfAll(count)
            && Above(count) switch
            {
                IBinaryOperation binary => AnswersAlike(binary, count, taken),
                IIsPatternOperation isPattern => AnswersAlike(isPattern.Pattern, taken),
                _ => false,
            };

        // A count with a predicate looks for its items past the ones taken, so it is none of these.
        private static bool IsCountOfAll(IInvocationOperation invocation) =>
            IsLinq(invocation, "Count", "LongCount") && ArgumentOf(invocation, "predicate") is null;

        private static IOperation? ArgumentOf(IInvocationOperation invocation, string parameter) =>
            invocation.Arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, parameter, StringComparison.Ordinal))?.Value;

        private static bool IsLinq(IInvocationOperation invocation, string name, string other) =>
            (string.Equals(invocation.TargetMethod.Name, name, StringComparison.Ordinal) || string.Equals(invocation.TargetMethod.Name, other, StringComparison.Ordinal))
            && WellKnown.IsLibraryType(invocation.TargetMethod.ContainingType, "System.Linq.Enumerable", "System.Linq.Queryable");

        // The n of the Take, when it is a constant; a Take of a range has none.
        private static long? TakenBy(IInvocationOperation take) =>
            ArgumentOf(take, "count") is { } argument && Literals.IntegerValue(argument) is { } taken && taken >= 0 ? taken : null;

        private static IOperation? Above(IOperation operation)
        {
            var above = operation.Parent;
            while (above is IConversionOperation or IParenthesizedOperation)
            {
                above = above.Parent;
            }

            return above;
        }

        private static bool AnswersAlike(IBinaryOperation binary, IOperation count, long taken)
        {
            var countIsLeft = ReferenceEquals(ValidityTests.StripConversions(binary.LeftOperand), count);
            var other = countIsLeft ? binary.RightOperand : binary.LeftOperand;
            return Literals.IntegerValue(other) is { } number
                && AnswersAlike(countIsLeft ? binary.OperatorKind : Turned(binary.OperatorKind), number, taken);
        }

        private static bool AnswersAlike(IPatternOperation pattern, long taken) =>
            pattern switch
            {
                IRelationalPatternOperation relational =>
                    Literals.IntegerValue(relational.Value) is { } number && AnswersAlike(relational.OperatorKind, number, taken),
                IConstantPatternOperation constant =>
                    Literals.IntegerValue(constant.Value) is { } number && AnswersAlike(BinaryOperatorKind.Equals, number, taken),
                INegatedPatternOperation negated => AnswersAlike(negated.Pattern, taken),
                IBinaryPatternOperation both => AnswersAlike(both.LeftPattern, taken) && AnswersAlike(both.RightPattern, taken),
                _ => false,
            };

        // "count kind number" is one answer for every count of taken or more.
        private static bool AnswersAlike(BinaryOperatorKind kind, long number, long taken) =>
            kind switch
            {
                BinaryOperatorKind.GreaterThanOrEqual or BinaryOperatorKind.LessThan => number <= taken,
                BinaryOperatorKind.GreaterThan or BinaryOperatorKind.LessThanOrEqual
                    or BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals => number < taken,
                _ => false,
            };

        // The kind with its sides changed over: "number < count" is "count > number".
        private static BinaryOperatorKind Turned(BinaryOperatorKind kind) =>
            kind switch
            {
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThan,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThanOrEqual,
                _ => kind,
            };
    }
}
