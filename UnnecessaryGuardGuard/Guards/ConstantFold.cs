using System;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Folds a condition to a constant with one variable replaced by a constant (the default of a <c>??</c>): Roslyn's own constants, comparisons,
    /// <c>!</c>, <c>&amp;&amp;</c>, <c>||</c>, arithmetic and constant patterns over numbers, strings and booleans. Unknown when anything else decides it.
    /// </summary>
    internal static class ConstantFold
    {
        private enum Kind
        {
            Unknown,
            Boolean,
            Number,
            Text,
        }

        /// <summary>One folded value, typed: no object to type-test.</summary>
        internal readonly record struct Folded
        {
            internal static Folded Unknown => default;

            internal bool IsKnown => Kind != Kind.Unknown;

            internal bool IsTrue => Kind == Kind.Boolean && Truth;

            internal bool IsBoolean => Kind == Kind.Boolean;

            internal bool IsNumber => Kind == Kind.Number;

            internal bool IsText => Kind == Kind.Text;

            internal double Number { get; init; }

            internal string Text { get; init; }

            internal bool Truth { get; init; }

            private Kind Kind { get; init; }

            internal static Folded OfBoolean(bool value) => new() { Kind = Kind.Boolean, Truth = value, Text = string.Empty };

            internal static Folded OfNumber(double value) => new() { Kind = Kind.Number, Number = value, Text = string.Empty };

            internal static Folded OfText(string value) => new() { Kind = Kind.Text, Text = value };

            /// <summary>Roslyn's constant of an expression of the given type, or unknown when it is not a boolean, a number or a string.</summary>
            internal static Folded OfConstant(ITypeSymbol? type, Optional<object?> constant)
            {
                if (!constant.HasValue || type is null)
                {
                    return Unknown;
                }

                return type.SpecialType switch
                {
                    SpecialType.System_Boolean => OfBoolean(Convert.ToBoolean(constant.Value, CultureInfo.InvariantCulture)),
                    SpecialType.System_String => OfText(Convert.ToString(constant.Value, CultureInfo.InvariantCulture) ?? string.Empty),
                    SpecialType.System_Char or SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
                        or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
                        or SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal =>
                        OfNumber(type.SpecialType == SpecialType.System_Char ? Convert.ToInt32(constant.Value, CultureInfo.InvariantCulture) : Convert.ToDouble(constant.Value, CultureInfo.InvariantCulture)),
                    _ => Unknown,
                };
            }
        }

        /// <summary>The value of <paramref name="operation"/> when <paramref name="variable"/> holds <paramref name="value"/>.</summary>
        public static Folded Of(IOperation operation, ISymbol variable, Folded value)
        {
            var constant = Folded.OfConstant(operation.Type, operation.ConstantValue);
            if (constant.IsKnown)
            {
                return constant;
            }

            switch (operation)
            {
                case ILocalReferenceOperation local when SymbolEqualityComparer.Default.Equals(local.Local, variable):
                    return value;
                case IParameterReferenceOperation parameter when SymbolEqualityComparer.Default.Equals(parameter.Parameter, variable):
                    return value;
                case IConversionOperation conversion:
                    return Of(conversion.Operand, variable, value);
                case IParenthesizedOperation parenthesized:
                    return Of(parenthesized.Operand, variable, value);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    var inner = Of(not.Operand, variable, value);
                    return inner.IsBoolean ? Folded.OfBoolean(!inner.Truth) : Folded.Unknown;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus } minus:
                    var operand = Of(minus.Operand, variable, value);
                    return operand.IsNumber ? Folded.OfNumber(-operand.Number) : Folded.Unknown;
                case IBinaryOperation binary:
                    return Binary(binary, variable, value);
                case IIsPatternOperation isPattern:
                    var subject = Of(isPattern.Value, variable, value);
                    return subject.IsKnown ? Pattern(isPattern.Pattern, subject) : Folded.Unknown;
                default:
                    return Folded.Unknown;
            }
        }

        private static Folded Binary(IBinaryOperation binary, ISymbol variable, Folded value)
        {
            var left = Of(binary.LeftOperand, variable, value);
            var right = Of(binary.RightOperand, variable, value);
            if (left.IsBoolean && right.IsBoolean)
            {
                return binary.OperatorKind switch
                {
                    BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.And => Folded.OfBoolean(left.Truth && right.Truth),
                    BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.Or => Folded.OfBoolean(left.Truth || right.Truth),
                    BinaryOperatorKind.Equals => Folded.OfBoolean(left.Truth == right.Truth),
                    BinaryOperatorKind.NotEquals => Folded.OfBoolean(left.Truth != right.Truth),
                    _ => Folded.Unknown,
                };
            }

            if (left.IsNumber && right.IsNumber)
            {
                var (a, b) = (left.Number, right.Number);
                return binary.OperatorKind switch
                {
                    BinaryOperatorKind.LessThan => Folded.OfBoolean(a < b),
                    BinaryOperatorKind.LessThanOrEqual => Folded.OfBoolean(a <= b),
                    BinaryOperatorKind.GreaterThan => Folded.OfBoolean(a > b),
                    BinaryOperatorKind.GreaterThanOrEqual => Folded.OfBoolean(a >= b),
                    BinaryOperatorKind.Equals => Folded.OfBoolean(a == b),
                    BinaryOperatorKind.NotEquals => Folded.OfBoolean(a != b),
                    BinaryOperatorKind.Add => Folded.OfNumber(a + b),
                    BinaryOperatorKind.Subtract => Folded.OfNumber(a - b),
                    BinaryOperatorKind.Multiply => Folded.OfNumber(a * b),
                    _ => Folded.Unknown,
                };
            }

            if (left.IsText && right.IsText)
            {
                var same = string.Equals(left.Text, right.Text, StringComparison.Ordinal);
                return binary.OperatorKind switch
                {
                    BinaryOperatorKind.Equals => Folded.OfBoolean(same),
                    BinaryOperatorKind.NotEquals => Folded.OfBoolean(!same),
                    _ => Folded.Unknown,
                };
            }

            return Folded.Unknown;
        }

        private static Folded Pattern(IPatternOperation pattern, Folded subject)
        {
            switch (pattern)
            {
                case IConstantPatternOperation constantPattern:
                    var expected = Folded.OfConstant(constantPattern.Value.Type, constantPattern.Value.ConstantValue);
                    return Same(subject, expected);
                case IRelationalPatternOperation relational:
                    var bound = Folded.OfConstant(relational.Value.Type, relational.Value.ConstantValue);
                    if (!subject.IsNumber || !bound.IsNumber)
                    {
                        return Folded.Unknown;
                    }

                    return relational.OperatorKind switch
                    {
                        BinaryOperatorKind.LessThan => Folded.OfBoolean(subject.Number < bound.Number),
                        BinaryOperatorKind.LessThanOrEqual => Folded.OfBoolean(subject.Number <= bound.Number),
                        BinaryOperatorKind.GreaterThan => Folded.OfBoolean(subject.Number > bound.Number),
                        BinaryOperatorKind.GreaterThanOrEqual => Folded.OfBoolean(subject.Number >= bound.Number),
                        _ => Folded.Unknown,
                    };
                case INegatedPatternOperation negated:
                    var inner = Pattern(negated.Pattern, subject);
                    return inner.IsBoolean ? Folded.OfBoolean(!inner.Truth) : Folded.Unknown;
                case IBinaryPatternOperation combined when combined.OperatorKind is BinaryOperatorKind.And or BinaryOperatorKind.Or:
                    var l = Pattern(combined.LeftPattern, subject);
                    var r = Pattern(combined.RightPattern, subject);
                    if (!l.IsBoolean || !r.IsBoolean)
                    {
                        return Folded.Unknown;
                    }

                    return Folded.OfBoolean(combined.OperatorKind == BinaryOperatorKind.And ? l.Truth && r.Truth : l.Truth || r.Truth);
                default:
                    return Folded.Unknown;
            }
        }

        private static Folded Same(Folded subject, Folded expected)
        {
            if (subject.IsNumber && expected.IsNumber)
            {
                return Folded.OfBoolean(subject.Number == expected.Number);
            }

            return subject.IsText && expected.IsText ? Folded.OfBoolean(string.Equals(subject.Text, expected.Text, StringComparison.Ordinal)) : Folded.Unknown;
        }
    }
}
