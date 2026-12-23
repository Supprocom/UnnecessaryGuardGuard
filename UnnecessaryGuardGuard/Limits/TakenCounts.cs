using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Numbers that limit nothing because they only shorten or compare a count. Take(n) and TakeLast(n) keep the smaller of n and the
    /// count of the whole: where all that is ever asked of what they keep has the answer the whole would give, n loses nothing. A count
    /// compared so as to tell none, one and several apart is not a limit either.
    /// </summary>
    internal static class TakenCounts
    {
        // UGG override: UGG7001
        // Why: the source of the 2 is the meaning of "several", more than one; no .NET member or setting gives it, and it limits nothing.
        private const long Several = 2;

        // A constant (no symbol), or a local, parameter or readonly field with a constant added.
        private readonly record struct Term(ISymbol? Of, long Plus);

        /// <summary>True when nothing the code asks of what <paramref name="take"/> keeps differs from what the whole would answer.</summary>
        public static bool LosesNothing(IInvocationOperation take) =>
            IsLinq(take, "Take", "TakeLast")
            && TermOf(ArgumentOf(take, "count")) is { } taken
            && (taken.Of is not null || taken.Plus >= 0)
            && OnlyAsked(take, taken, fromStart: IsLinq(take, "Take"), stored: false);

        /// <summary>True when <paramref name="number"/> is what a count is compared with, to tell none, one and several apart.</summary>
        public static bool TellsNoneOneSeveralApart(IOperation? number) =>
            number is not null
            && Literals.IntegerValue(number) is { } value
            && Above(number) switch
            {
                IBinaryOperation binary => ReferenceEquals(ValidityTests.StripConversions(binary.LeftOperand), ValidityTests.StripConversions(number))
                    ? IsCount(binary.RightOperand) && AnswersAlike(Turned(binary.OperatorKind), value, Several)
                    : IsCount(binary.LeftOperand) && AnswersAlike(binary.OperatorKind, value, Several),
                IRelationalPatternOperation relational => IsCount(SubjectOf(relational)) && AnswersAlike(relational.OperatorKind, value, Several),
                IConstantPatternOperation constant => IsCount(SubjectOf(constant)) && AnswersAlike(BinaryOperatorKind.Equals, value, Several),
                ISingleValueCaseClauseOperation { Parent: ISwitchCaseOperation { Parent: ISwitchOperation switched } } =>
                    IsCount(switched.Value) && AnswersAlike(BinaryOperatorKind.Equals, value, Several),
                _ => false,
            };

        // Everything done with the kept items (the operation) is a question the whole would answer alike.
        private static bool OnlyAsked(IOperation items, Term taken, bool fromStart, bool stored) =>
            Above(items) switch
            {
                IArgumentOperation { Parent: IInvocationOperation call } => OnlyAskedBy(call, taken, fromStart, stored),
                IPropertyReferenceOperation property when IsSizeOfAll(property) => OnlyCompared(property, taken, stored),
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declared } =>
                    EveryRead(declared, read => OnlyAsked(read, taken, fromStart, stored: true)),
                _ => false,
            };

        // A predicate looks for its items past the ones kept, so a call with one is none of these.
        private static bool OnlyAskedBy(IInvocationOperation call, Term taken, bool fromStart, bool stored)
        {
            if (ArgumentOf(call, "predicate") is not null)
            {
                return false;
            }

            if (IsLinq(call, "ToList", "ToArray"))
            {
                return OnlyAsked(call, taken, fromStart, stored);
            }

            if (IsLinq(call, "Count", "LongCount"))
            {
                return OnlyCompared(call, taken, stored);
            }

            var keeps = taken.Of is null ? taken.Plus : 0;
            if (IsLinq(call, "Any"))
            {
                return keeps > 0;
            }

            // The first of the last n items depends on n; the first of the first n does not.
            if (IsLinq(call, "First", "FirstOrDefault"))
            {
                return fromStart && keeps > 0;
            }

            return IsLinq(call, "Single", "SingleOrDefault") && keeps >= Several;
        }

        private static bool OnlyCompared(IOperation count, Term taken, bool stored) =>
            Above(count) switch
            {
                IBinaryOperation binary => AnswersAlike(binary, count, taken, stored),
                IIsPatternOperation isPattern => taken.Of is null && AnswersAlike(isPattern.Pattern, taken.Plus),
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declared } =>
                    EveryRead(declared, read => OnlyCompared(read, taken, stored: true)),
                _ => false,
            };

        // The local is read, and each read passes.
        private static bool EveryRead(IVariableDeclaratorOperation declared, Func<ILocalReferenceOperation, bool> passes)
        {
            var reads = ReadsOf(declared.Symbol, declared);
            return reads.Any() && reads.All(passes);
        }

        private static System.Collections.Generic.IEnumerable<ILocalReferenceOperation> ReadsOf(ILocalSymbol local, IOperation from)
        {
            var root = from;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return root.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Where(read => SymbolEqualityComparer.Default.Equals(read.Local, local));
        }

        private static bool IsCount(IOperation? compared) =>
            ValidityTests.StripConversions(compared) switch
            {
                IInvocationOperation call => IsLinq(call, "Count", "LongCount"),
                IPropertyReferenceOperation property => IsSizeOfAll(property),
                ILocalReferenceOperation local => IsStoredCount(local),
                _ => false,
            };

        // A local that is set to a count where it is declared and never written again.
        private static bool IsStoredCount(ILocalReferenceOperation read)
        {
            IOperation root = read;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return root.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>()
                    .FirstOrDefault(declared => SymbolEqualityComparer.Default.Equals(declared.Symbol, read.Local)) is { Initializer.Value: { } value } declarator
                && IsCount(value)
                && !ReadsOf(read.Local, declarator).Any(IsWritten);
        }

        private static bool IsWritten(ILocalReferenceOperation reference) =>
            reference.Parent switch
            {
                IAssignmentOperation assignment => ReferenceEquals(assignment.Target, reference),
                IIncrementOrDecrementOperation => true,
                IArgumentOperation argument => argument.Parameter?.RefKind is RefKind.Ref or RefKind.Out,
                _ => false,
            };

        private static bool IsSizeOfAll(IPropertyReferenceOperation property) =>
            property.SemanticModel is { } model
            && IdentityUse.PropertyFact(property.Property, property.Instance?.Type, model.Compilation) is "array-length" or "collection-count";

        // What a pattern is matched against: of an is-expression, a switch arm or a case.
        private static IOperation? SubjectOf(IPatternOperation pattern)
        {
            var above = pattern.Parent;
            while (above is IPatternOperation)
            {
                above = above.Parent;
            }

            return above switch
            {
                IIsPatternOperation isPattern => isPattern.Value,
                ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation switched } => switched.Value,
                IPatternCaseClauseOperation { Parent: ISwitchCaseOperation { Parent: ISwitchOperation switched } } => switched.Value,
                _ => null,
            };
        }

        private static Term? TermOf(IOperation? operation)
        {
            var value = ValidityTests.StripConversions(operation);
            if (value is null)
            {
                return null;
            }

            if (Literals.IntegerValue(value) is { } number)
            {
                return new Term(null, number);
            }

            return value switch
            {
                ILocalReferenceOperation local => new Term(local.Local, 0),
                IParameterReferenceOperation parameter => new Term(parameter.Parameter, 0),
                IFieldReferenceOperation { Field.IsReadOnly: true } field => new Term(field.Field, 0),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum => SumOf(sum),
                _ => null,
            };
        }

        private static Term? SumOf(IBinaryOperation sum)
        {
            var subtracts = sum.OperatorKind == BinaryOperatorKind.Subtract;
            if (Literals.IntegerValue(sum.RightOperand) is { } added && TermOf(sum.LeftOperand) is { } left)
            {
                return left with { Plus = subtracts ? left.Plus - added : left.Plus + added };
            }

            return !subtracts && Literals.IntegerValue(sum.LeftOperand) is { } first && TermOf(sum.RightOperand) is { } right
                ? right with { Plus = right.Plus + first }
                : null;
        }

        private static bool IsLinq(IInvocationOperation invocation, params string[] names) =>
            names.Contains(invocation.TargetMethod.Name, StringComparer.Ordinal)
            && WellKnown.IsLibraryType(invocation.TargetMethod.ContainingType, "System.Linq.Enumerable", "System.Linq.Queryable");

        private static IOperation? ArgumentOf(IInvocationOperation invocation, string parameter) =>
            invocation.Arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, parameter, StringComparison.Ordinal))?.Value;

        private static IOperation? Above(IOperation operation)
        {
            var above = operation.Parent;
            while (above is IConversionOperation or IParenthesizedOperation)
            {
                above = above.Parent;
            }

            return above;
        }

        // Both sides are compared as a constant, or as the same symbol with a constant; a stored count only with a constant.
        private static bool AnswersAlike(IBinaryOperation binary, IOperation count, Term taken, bool stored)
        {
            var countIsLeft = ReferenceEquals(ValidityTests.StripConversions(binary.LeftOperand), count);
            return TermOf(countIsLeft ? binary.RightOperand : binary.LeftOperand) is { } number
                && SymbolEqualityComparer.Default.Equals(number.Of, taken.Of)
                && !(stored && taken.Of is not null)
                && AnswersAlike(countIsLeft ? binary.OperatorKind : Turned(binary.OperatorKind), number.Plus, taken.Plus);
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
