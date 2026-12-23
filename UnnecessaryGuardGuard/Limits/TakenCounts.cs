using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Take(n) and TakeLast(n) keep the smaller of n and the count of the whole: where all that is ever asked of what they keep has the
    /// answer the whole would give, n loses nothing and limits nothing. What a count is compared with is judged on its own.
    /// </summary>
    internal static class TakenCounts
    {
        // A constant (no symbol), or a local, parameter or readonly field with a constant added.
        private readonly record struct Term(ISymbol? Of, long Plus);

        /// <summary>True when nothing the code asks of what <paramref name="take"/> keeps differs from what the whole would answer.</summary>
        public static bool LosesNothing(IInvocationOperation take) =>
            IsLinq(take, "Take", "TakeLast")
            && TermOf(ArgumentOf(take, "count")) is { } taken
            && (taken.Of is not null || taken.Plus >= 0)
            && OnlyAsked(take, taken, fromStart: IsLinq(take, "Take"), stored: false);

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

            // UGG override: UGG7001
            // Why: the source of the 1 is the meaning of Single and SingleOrDefault: they tell one item from several, so what is kept has to be able to hold more than one; no .NET member or setting gives the number.
            return IsLinq(call, "Single", "SingleOrDefault") && keeps > 1;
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
            var reads = ReadsOf(declared.Symbol, declared).ToList();
            return reads.Count > 0 && reads.All(passes);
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

        private static bool IsSizeOfAll(IPropertyReferenceOperation property) =>
            property.SemanticModel is { } model
            && IdentityUse.PropertyFact(property.Property, property.Instance?.Type, model.Compilation) is "array-length" or "collection-count";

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
