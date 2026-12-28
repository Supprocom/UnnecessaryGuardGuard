using System;
using System.Collections.Generic;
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

        private enum FoldFrameKind : byte
        {
            Eval,
            NegateBool,
            NegateNumber,
            Binary,
            Pattern,
        }

        private readonly struct FoldFrame
        {
            public FoldFrame(FoldFrameKind kind, IOperation? operation, IPatternOperation? pattern, BinaryOperatorKind operatorKind)
            {
                Kind = kind;
                Operation = operation;
                Pattern = pattern;
                OperatorKind = operatorKind;
            }

            public FoldFrameKind Kind { get; }

            public IOperation? Operation { get; }

            public IPatternOperation? Pattern { get; }

            public BinaryOperatorKind OperatorKind { get; }
        }

        /// <summary>The value of <paramref name="operation"/> when <paramref name="variable"/> holds <paramref name="value"/>.</summary>
        public static Folded Of(IOperation operation, ISymbol variable, Folded value)
        {
            var frames = new List<FoldFrame> { new(FoldFrameKind.Eval, operation, null, BinaryOperatorKind.None) };
            var values = new List<Folded>();
            while (frames.Count > 0)
            {
                int last = frames.Count - 1;
                var frame = frames[last];
                frames.RemoveAt(last);
                if (frame.Kind == FoldFrameKind.Eval)
                {
                    ExpandFoldNode(
                        frame.Operation ?? throw new System.Diagnostics.UnreachableException("An Eval fold frame always carries an operation."),
                        variable,
                        value,
                        frames,
                        values);
                }
                else
                {
                    ApplyFoldFrame(frame, values);
                }
            }

            return values.Count > 0 ? values[0] : Folded.Unknown;
        }

        private static void ExpandFoldNode(IOperation operation, ISymbol variable, Folded value, List<FoldFrame> frames, List<Folded> values)
        {
            var constant = Folded.OfConstant(operation.Type, operation.ConstantValue);
            if (constant.IsKnown)
            {
                values.Add(constant);
                return;
            }

            switch (operation)
            {
                case ILocalReferenceOperation local when SymbolEqualityComparer.Default.Equals(local.Local, variable):
                    values.Add(value);
                    break;
                case IParameterReferenceOperation parameter when SymbolEqualityComparer.Default.Equals(parameter.Parameter, variable):
                    values.Add(value);
                    break;
                case IConversionOperation conversion:
                    frames.Add(new FoldFrame(FoldFrameKind.Eval, conversion.Operand, null, BinaryOperatorKind.None));
                    break;
                case IParenthesizedOperation parenthesized:
                    frames.Add(new FoldFrame(FoldFrameKind.Eval, parenthesized.Operand, null, BinaryOperatorKind.None));
                    break;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    frames.Add(new FoldFrame(FoldFrameKind.NegateBool, null, null, BinaryOperatorKind.None));
                    frames.Add(new FoldFrame(FoldFrameKind.Eval, not.Operand, null, BinaryOperatorKind.None));
                    break;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus } minus:
                    frames.Add(new FoldFrame(FoldFrameKind.NegateNumber, null, null, BinaryOperatorKind.None));
                    frames.Add(new FoldFrame(FoldFrameKind.Eval, minus.Operand, null, BinaryOperatorKind.None));
                    break;
                case IBinaryOperation binary:
                    frames.Add(new FoldFrame(FoldFrameKind.Binary, null, null, binary.OperatorKind));
                    frames.Add(new FoldFrame(FoldFrameKind.Eval, binary.RightOperand, null, BinaryOperatorKind.None));
                    frames.Add(new FoldFrame(FoldFrameKind.Eval, binary.LeftOperand, null, BinaryOperatorKind.None));
                    break;
                case IIsPatternOperation isPattern:
                    frames.Add(new FoldFrame(FoldFrameKind.Pattern, null, isPattern.Pattern, BinaryOperatorKind.None));
                    frames.Add(new FoldFrame(FoldFrameKind.Eval, isPattern.Value, null, BinaryOperatorKind.None));
                    break;
                default:
                    values.Add(Folded.Unknown);
                    break;
            }
        }

        private static void ApplyFoldFrame(FoldFrame frame, List<Folded> values)
        {
            int last = values.Count - 1;
            var right = values[last];
            values.RemoveAt(last);
            switch (frame.Kind)
            {
                case FoldFrameKind.NegateBool:
                    values.Add(right.IsBoolean ? Folded.OfBoolean(!right.Truth) : Folded.Unknown);
                    break;
                case FoldFrameKind.NegateNumber:
                    values.Add(right.IsNumber ? Folded.OfNumber(-right.Number) : Folded.Unknown);
                    break;
                case FoldFrameKind.Pattern:
                    values.Add(
                        right.IsKnown
                            ? Pattern(
                                frame.Pattern ?? throw new System.Diagnostics.UnreachableException("A Pattern fold frame always carries a pattern."),
                                right)
                            : Folded.Unknown);
                    break;
                case FoldFrameKind.Binary:
                    last = values.Count - 1;
                    var left = values[last];
                    values.RemoveAt(last);
                    values.Add(Binary(frame.OperatorKind, left, right));
                    break;
                default:
                    values.Add(Folded.Unknown);
                    break;
            }
        }

        private static Folded Binary(BinaryOperatorKind operatorKind, Folded left, Folded right)
        {
            if (left.IsBoolean && right.IsBoolean)
            {
                return operatorKind switch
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
                return operatorKind switch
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
                return operatorKind switch
                {
                    BinaryOperatorKind.Equals => Folded.OfBoolean(same),
                    BinaryOperatorKind.NotEquals => Folded.OfBoolean(!same),
                    _ => Folded.Unknown,
                };
            }

            return Folded.Unknown;
        }

        private static Folded Pattern(IPatternOperation initialPattern, Folded subject)
        {
            var frames = new List<(FoldFrameKind Kind, IPatternOperation? Pattern, BinaryOperatorKind Op)>
            {
                (FoldFrameKind.Pattern, initialPattern, BinaryOperatorKind.None),
            };
            var values = new List<Folded>();
            while (frames.Count > 0)
            {
                int last = frames.Count - 1;
                var (kind, pattern, op) = frames[last];
                frames.RemoveAt(last);
                if (kind == FoldFrameKind.Pattern)
                {
                    ExpandPatternNode(
                        pattern ?? throw new System.Diagnostics.UnreachableException("A Pattern frame always carries a pattern."),
                        subject,
                        frames,
                        values);
                }
                else
                {
                    ApplyPatternFrame(kind, op, values);
                }
            }

            return values.Count > 0 ? values[0] : Folded.Unknown;
        }

        private static void ExpandPatternNode(
            IPatternOperation pattern,
            Folded subject,
            List<(FoldFrameKind Kind, IPatternOperation? Pattern, BinaryOperatorKind Op)> frames,
            List<Folded> values)
        {
            switch (pattern)
            {
                case IConstantPatternOperation constantPattern:
                    var expected = Folded.OfConstant(constantPattern.Value.Type, constantPattern.Value.ConstantValue);
                    values.Add(Same(subject, expected));
                    break;
                case IRelationalPatternOperation relational:
                    values.Add(EvaluateRelationalPattern(relational, subject));
                    break;
                case INegatedPatternOperation negated:
                    frames.Add((FoldFrameKind.NegateBool, null, BinaryOperatorKind.None));
                    frames.Add((FoldFrameKind.Pattern, negated.Pattern, BinaryOperatorKind.None));
                    break;
                case IBinaryPatternOperation combined when combined.OperatorKind is BinaryOperatorKind.And or BinaryOperatorKind.Or:
                    frames.Add((FoldFrameKind.Binary, null, combined.OperatorKind));
                    frames.Add((FoldFrameKind.Pattern, combined.RightPattern, BinaryOperatorKind.None));
                    frames.Add((FoldFrameKind.Pattern, combined.LeftPattern, BinaryOperatorKind.None));
                    break;
                default:
                    values.Add(Folded.Unknown);
                    break;
            }
        }

        private static Folded EvaluateRelationalPattern(IRelationalPatternOperation relational, Folded subject)
        {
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
        }

        private static void ApplyPatternFrame(FoldFrameKind kind, BinaryOperatorKind op, List<Folded> values)
        {
            int last = values.Count - 1;
            var right = values[last];
            values.RemoveAt(last);
            if (kind == FoldFrameKind.NegateBool)
            {
                values.Add(right.IsBoolean ? Folded.OfBoolean(!right.Truth) : Folded.Unknown);
                return;
            }

            last = values.Count - 1;
            var left = values[last];
            values.RemoveAt(last);
            if (!left.IsBoolean || !right.IsBoolean)
            {
                values.Add(Folded.Unknown);
                return;
            }

            values.Add(Folded.OfBoolean(op == BinaryOperatorKind.And ? left.Truth && right.Truth : left.Truth || right.Truth));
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
