using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Arithmetic and conversions on facts.</summary>
    internal static class FactArithmetic
    {
        /// <summary>The fact of <c>left op right</c> for a result of the given type.</summary>
        public static ValueFact Binary(BinaryOperatorKind kind, ValueFact left, ValueFact right, ITypeSymbol? type, bool isChecked)
        {
            ValueFact typed = FactTypes.TopOfExpression(type);
            ValueFact result = FactTypes.FamilyOf(type) switch
            {
                FactFamily.Integer => IntegerBinary(kind, left, right, type, isChecked, typed),
                FactFamily.Float => FloatBinary(kind, left, right, typed, FactTypes.IsSingle(type)),
                FactFamily.Other => typed,
                _ => throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here."),
            };

            bool bothNotNull = left.Nullness == NullState.NotNull && right.Nullness == NullState.NotNull;
            return FactTypes.IsNullableValue(type) ? result.WithNullness(bothNotNull ? NullState.NotNull : NullState.Either) : result;
        }

        /// <summary>The fact of <c>-operand</c>.</summary>
        public static ValueFact Negate(ValueFact operand, ITypeSymbol? type, bool isChecked)
        {
            ValueFact typed = FactTypes.TopOfExpression(type);
            ValueFact result = FactTypes.FamilyOf(type) switch
            {
                FactFamily.Integer => typed.WithRange(FactTypes.Clip(operand.Range.Negate(), type, isChecked)),
                FactFamily.Float => typed.WithFloats(FloatOps.Negate(operand.Floats)).WithFloatRange(FloatInterval.Negate(operand.FloatRange)),
                FactFamily.Other => typed,
                _ => throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here."),
            };

            return FactTypes.IsNullableValue(type) ? result.WithNullness(operand.Nullness == NullState.NotNull ? NullState.NotNull : NullState.Either) : result;
        }

        /// <summary>The fact of a numeric conversion from one type to another (nullability is the caller's).</summary>
        public static ValueFact Convert(ValueFact source, ITypeSymbol from, ITypeSymbol to, bool isChecked)
        {
            FactFamily fromFamily = FactTypes.FamilyOf(from);
            FactFamily toFamily = FactTypes.FamilyOf(to);
            ValueFact typed = FactTypes.TopOfExpression(to);
            if (fromFamily == FactFamily.Integer && toFamily == FactFamily.Integer)
            {
                Interval clipped = FactTypes.Clip(source.Range, to, isChecked);
                ValueFact converted = typed.WithRange(clipped);
                return clipped == source.Range ? converted.WithSet(source.Set) : converted;
            }

            if (fromFamily == FactFamily.Integer && toFamily == FactFamily.Float)
            {
                return typed.WithFloats(ClassesOf(source.Range)).WithFloatRange(FloatInterval.FromIntegers(source.Range, FactTypes.IsSingle(to)));
            }

            if (fromFamily == FactFamily.Float && toFamily == FactFamily.Integer && FactTypes.TryGetRange(to, out Interval targetRange))
            {
                return typed.WithRange(CastFloatToInteger(source, targetRange));
            }

            if (fromFamily == FactFamily.Float && toFamily == FactFamily.Float)
            {
                bool narrows = FactTypes.IsSingle(to) && !FactTypes.IsSingle(from);
                ValueFact narrowed = typed.WithFloats(narrows ? NarrowToSingle(source.Floats) : source.Floats);
                return narrowed.WithFloatRange(narrows ? source.FloatRange.ToSingle() : source.FloatRange);
            }

            return typed;
        }

        /// <summary>
        /// The integers a float can convert to. A float that is not NaN and lies strictly between the one below the type's smallest value and
        /// the one above its largest converts by truncation toward zero (the conversion is monotone), so the range of the truncated ends holds
        /// it; any other float converts to an unspecified integer, and the whole range of the type is kept.
        /// </summary>
        public static Interval CastFloatToInteger(ValueFact source, Interval targetRange)
        {
            Interval whole = FloatOps.CastToInteger(source.Floats, targetRange);
            FloatInterval range = source.FloatRange;
            if (whole.IsEmpty
                || !source.Floats.Intersect(FloatClass.NaN).IsEmpty
                || range.IsEmpty
                || targetRange.Lo is not { } smallest
                || targetRange.Hi is not { } largest
                || !(range.Lo > (double)smallest - 1.0)
                || !(range.Hi < (double)largest + 1.0))
            {
                return whole;
            }

            // Both ends are inside (smallest - 1, largest + 1), so their truncations are integers of the type.
            return Interval.Range((long)Math.Truncate(range.Lo), (long)Math.Truncate(range.Hi)).Meet(targetRange);
        }

        /// <summary>The float classes of the integers in a range.</summary>
        public static FloatClass ClassesOf(Interval range)
        {
            if (range.IsEmpty)
            {
                return FloatClass.Empty;
            }

            FloatClass result = FloatClass.Empty;
            if (range.Lo is not { } lo || lo < 0)
            {
                result = result.Union(FloatClass.Negative);
            }

            if (range.Contains(0))
            {
                result = result.Union(FloatClass.Zero);
            }

            if (range.Hi is not { } hi || hi > 0)
            {
                result = result.Union(FloatClass.Positive);
            }

            return result;
        }

        /// <summary>The integer range of <c>Min(a, b)</c>.</summary>
        public static Interval MinRange(Interval a, Interval b)
        {
            if (a.IsEmpty || b.IsEmpty)
            {
                return Interval.Empty;
            }

            Interval lower = a.Lo is { } al && b.Lo is { } bl ? Interval.AtLeast(Math.Min(al, bl)) : Interval.Top;
            Interval upper = (a.Hi, b.Hi) switch
            {
                ({ } ah, { } bh) => Interval.AtMost(Math.Min(ah, bh)),
                ({ } ah, null) => Interval.AtMost(ah),
                (null, { } bh) => Interval.AtMost(bh),
                _ => Interval.Top,
            };
            return lower.Meet(upper);
        }

        /// <summary>The integer range of <c>Max(a, b)</c>.</summary>
        public static Interval MaxRange(Interval a, Interval b)
        {
            if (a.IsEmpty || b.IsEmpty)
            {
                return Interval.Empty;
            }

            Interval upper = a.Hi is { } ah && b.Hi is { } bh ? Interval.AtMost(Math.Max(ah, bh)) : Interval.Top;
            Interval lower = (a.Lo, b.Lo) switch
            {
                ({ } al, { } bl) => Interval.AtLeast(Math.Max(al, bl)),
                ({ } al, null) => Interval.AtLeast(al),
                (null, { } bl) => Interval.AtLeast(bl),
                _ => Interval.Top,
            };
            return lower.Meet(upper);
        }

        /// <summary>The integer range of <c>Abs(a)</c>; an overflow throws, so it is not a result.</summary>
        public static Interval AbsRange(Interval a)
        {
            if (a.IsEmpty)
            {
                return Interval.Empty;
            }

            if (a.Lo is >= 0)
            {
                return a;
            }

            if (a.Hi is <= 0)
            {
                return a.Negate().Meet(Interval.AtLeast(0));
            }

            if (a.Lo is { } lo && a.Hi is { } hi && lo != long.MinValue)
            {
                return Interval.Range(0, Math.Max(-lo, hi));
            }

            return Interval.AtLeast(0);
        }

        private static FloatClass NarrowToSingle(FloatClass source)
        {
            FloatClass result = source.Intersect(FloatClass.NonFinite.Union(FloatClass.Zero));
            if (source.Contains(FloatClass.Negative))
            {
                result = result.Union(FloatClass.Negative).Union(FloatClass.Zero).Union(FloatClass.NegativeInfinity);
            }

            if (source.Contains(FloatClass.Positive))
            {
                result = result.Union(FloatClass.Positive).Union(FloatClass.Zero).Union(FloatClass.PositiveInfinity);
            }

            return result;
        }

        private static ValueFact FloatBinary(BinaryOperatorKind kind, ValueFact left, ValueFact right, ValueFact typed, bool single)
        {
            FloatClass l = left.Floats;
            FloatClass r = right.Floats;
            FloatInterval a = left.FloatRange;
            FloatInterval b = right.FloatRange;
            return kind switch
            {
                BinaryOperatorKind.Add => typed.WithFloats(FloatOps.Add(l, r)).WithFloatRange(FloatInterval.Add(a, b, single)),
                BinaryOperatorKind.Subtract => typed.WithFloats(FloatOps.Subtract(l, r)).WithFloatRange(FloatInterval.Subtract(a, b, single)),
                BinaryOperatorKind.Multiply => typed.WithFloats(FloatOps.Multiply(l, r)).WithFloatRange(FloatInterval.Multiply(a, b, single)),
                BinaryOperatorKind.Divide => typed.WithFloats(FloatOps.Divide(l, r)).WithFloatRange(FloatInterval.Divide(a, b, single)),
                BinaryOperatorKind.Remainder => typed.WithFloats(FloatOps.Remainder(l, r)),
                _ => typed,
            };
        }

        private static ValueFact IntegerBinary(BinaryOperatorKind kind, ValueFact left, ValueFact right, ITypeSymbol? type, bool isChecked, ValueFact typed)
        {
            Interval a = left.Range;
            Interval b = right.Range;
            Interval? mathematical = kind switch
            {
                BinaryOperatorKind.Add => a.Add(b),
                BinaryOperatorKind.Subtract => a.Subtract(b),
                BinaryOperatorKind.Multiply => a.Multiply(b),
                BinaryOperatorKind.Divide => DivideRange(a, b),
                BinaryOperatorKind.Remainder => RemainderRange(a, b),
                BinaryOperatorKind.And => AndRange(a, b),
                BinaryOperatorKind.RightShift => ShiftRightRange(a, b, type),
                BinaryOperatorKind.LeftShift => ShiftLeftRange(a, b, type),
                _ => null,
            };

            ValueFact result = mathematical is { } range ? typed.WithRange(FactTypes.Clip(range, type, isChecked)) : typed;
            if (kind == BinaryOperatorKind.And && !left.Set.IsTop && b.IsPoint && b.Lo is { } mask)
            {
                SmallSet mapped = MapBitwiseAndSet(left.Set, mask);
                return FactReduction.Reduce(result.WithSet(mapped));
            }

            return result;
        }

        private static SmallSet MapBitwiseAndSet(SmallSet source, long mask)
        {
            if (source.Values is not { } values)
            {
                return SmallSet.Top;
            }

            SmallSet result = SmallSet.Empty;
            foreach (long member in values)
            {
                result = result.Join(SmallSet.Of(member & mask));
            }

            return result;
        }

        private static Interval? ShiftLeftRange(Interval value, Interval count, ITypeSymbol? type)
        {
            int width = type?.SpecialType switch
            {
                SpecialType.System_Int32 or SpecialType.System_UInt32 => sizeof(int) * Limits.LimitsCollector.BitsPerByte,
                SpecialType.System_Int64 => sizeof(long) * Limits.LimitsCollector.BitsPerByte,
                _ => 0,
            };
            if (width == 0 || !value.IsPoint || !count.IsPoint || value.Lo is not { } v || count.Lo is not { } c || c < 0 || c >= width)
            {
                return null;
            }

            long shifted = width == sizeof(int) * Limits.LimitsCollector.BitsPerByte
                ? (type?.SpecialType == SpecialType.System_UInt32 ? (uint)v << (int)c : unchecked((int)v << (int)c))
                : unchecked(v << (int)c);
            return Interval.Point(shifted);
        }

        // The range of a right shift by a known count: monotone in the value (an arithmetic shift of a signed value, a plain one of an unsigned one),
        // so the ends map to the ends. Only the 32 and 64 bit widths, whose shift count is masked to 31 and 63 and is in range here.
        private static Interval? ShiftRightRange(Interval value, Interval count, ITypeSymbol? type)
        {
            int width;
            switch (type?.SpecialType)
            {
                case SpecialType.System_Int32 or SpecialType.System_UInt32:
                    width = sizeof(int) * Limits.LimitsCollector.BitsPerByte;
                    break;
                case SpecialType.System_Int64:
                    width = sizeof(long) * Limits.LimitsCollector.BitsPerByte;
                    break;
                default:
                    return null;
            }

            if (count.Lo is not { } low || count.Hi is not { } high || low != high || low < 0 || low >= width
                || value.Lo is not { } valueLo || value.Hi is not { } valueHi)
            {
                return null;
            }

            return Interval.Range(valueLo >> (int)low, valueHi >> (int)low);
        }

        private static Interval DivideRange(Interval a, Interval b)
        {
            if (a.Lo is not { } lo || a.Hi is not { } hi || lo == long.MinValue || b.IsEmpty)
            {
                return Interval.Top;
            }

            // A divisor that is never zero and keeps one sign: the quotient truncates toward zero, is monotone in the dividend and, for a
            // dividend, monotone in the divisor, so its extremes are at the corners.
            if (b.Lo is { } divisorLo && b.Hi is { } divisorHi && divisorLo != long.MinValue && (divisorLo > 0 || divisorHi < 0))
            {
                long first = lo / divisorLo;
                long second = lo / divisorHi;
                long third = hi / divisorLo;
                long fourth = hi / divisorHi;
                return Interval.Range(Math.Min(Math.Min(first, second), Math.Min(third, fourth)), Math.Max(Math.Max(first, second), Math.Max(third, fourth)));
            }

            long magnitude = Math.Max(Math.Abs(lo), Math.Abs(hi));
            return lo >= 0 && b.Lo is > 0 ? Interval.Range(0, magnitude) : Interval.Range(-magnitude, magnitude);
        }

        internal static Interval RemainderRange(Interval a, Interval b)
        {
            if (b.Lo is not { } blo || b.Hi is not { } bhi || blo == long.MinValue || bhi == long.MinValue)
            {
                return a.Lo is >= 0 && a.Hi is not null ? Interval.Range(0, a.Hi.Value) : Interval.Top;
            }

            long limit = Math.Max(Math.Abs(blo), Math.Abs(bhi)) - 1;
            if (limit < 0)
            {
                return Interval.Top;
            }

            if (a.Lo is >= 0)
            {
                return Interval.Range(0, a.Hi is { } ahi ? Math.Min(ahi, limit) : limit);
            }

            if (a.Hi is <= 0)
            {
                return Interval.Range(a.Lo is { } alo ? Math.Max(alo, -limit) : -limit, 0);
            }

            return Interval.Range(-limit, limit);
        }

        private static Interval AndRange(Interval a, Interval b)
        {
            long? bound = null;
            if (a.Lo is >= 0 && a.Hi is { } ah)
            {
                bound = ah;
            }

            if (b.Lo is >= 0 && b.Hi is { } bh)
            {
                bound = bound is { } existing ? Math.Min(existing, bh) : bh;
            }

            return bound is { } top ? Interval.Range(0, top) : Interval.Top;
        }
    }
}
