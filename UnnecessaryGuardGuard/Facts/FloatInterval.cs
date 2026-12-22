using System;
using System.Runtime.InteropServices;

namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// A closed range [lo, hi] of the non-NaN values of a float or double, ends included, either end possibly infinite. Every
    /// result of arithmetic is rounded outward: an end that the operation computed exactly stays, any other end moves out by
    /// one unit in the last place of the type (a float's, for a float), so the range stays sound.
    /// </summary>
    [StructLayout(LayoutKind.Auto)]
    internal readonly struct FloatInterval : IEquatable<FloatInterval>
    {
        private const double SplitFactor = 134217729.0;

        public FloatInterval(double lo, double hi)
        {
            Lo = lo;
            Hi = hi;
        }

        public double Lo { get; }

        public double Hi { get; }

        /// <summary>Every value.</summary>
        public static FloatInterval Top => new(double.NegativeInfinity, double.PositiveInfinity);

        /// <summary>No value.</summary>
        public static FloatInterval Empty => new(1, 0);

        public bool IsEmpty => Lo > Hi;

        public bool IsTop => double.IsNegativeInfinity(Lo) && double.IsPositiveInfinity(Hi);

        public static FloatInterval Point(double value) => double.IsNaN(value) ? Top : new FloatInterval(value, value);

        public static FloatInterval Range(double lo, double hi) => double.IsNaN(lo) || double.IsNaN(hi) ? Top : new FloatInterval(lo, hi);

        public FloatInterval Join(FloatInterval other) =>
            IsEmpty ? other : other.IsEmpty ? this : new FloatInterval(Math.Min(Lo, other.Lo), Math.Max(Hi, other.Hi));

        public FloatInterval Meet(FloatInterval other) =>
            IsEmpty || other.IsEmpty ? Empty : new FloatInterval(Math.Max(Lo, other.Lo), Math.Min(Hi, other.Hi));

        /// <summary>True when every value of this range is in the other.</summary>
        public bool IsWithin(double lo, double hi) => !IsEmpty && Lo >= lo && Hi <= hi;

        /// <summary>The integers of an integer range as floats, rounded outward where the integer is not exact.</summary>
        public static FloatInterval FromIntegers(Interval range, bool single)
        {
            if (range.IsEmpty)
            {
                return Empty;
            }

            var lo = range.Lo is { } low ? Bound(low, IsExact(low, single), single, up: false) : double.NegativeInfinity;
            var hi = range.Hi is { } high ? Bound(high, IsExact(high, single), single, up: true) : double.PositiveInfinity;
            return new FloatInterval(lo, hi);
        }

        /// <summary>The range of the same values held in a float: rounding to nearest is monotone, so the ends round.</summary>
        public FloatInterval ToSingle()
        {
            if (IsEmpty)
            {
                return this;
            }

            return new FloatInterval(Bound(Lo, Lo == (float)Lo, single: true, up: false), Bound(Hi, Hi == (float)Hi, single: true, up: true));
        }

        public static FloatInterval Add(FloatInterval a, FloatInterval b, bool single)
        {
            if (a.IsEmpty || b.IsEmpty)
            {
                return Empty;
            }

            return Rounded(a.Lo + b.Lo, ExactSum(a.Lo, b.Lo), a.Hi + b.Hi, ExactSum(a.Hi, b.Hi), single);
        }

        public static FloatInterval Subtract(FloatInterval a, FloatInterval b, bool single) => Add(a, Negate(b), single);

        public static FloatInterval Negate(FloatInterval a) => a.IsEmpty ? a : new FloatInterval(-a.Hi, -a.Lo);

        public static FloatInterval Multiply(FloatInterval a, FloatInterval b, bool single)
        {
            if (a.IsEmpty || b.IsEmpty)
            {
                return Empty;
            }

            return FromFour(a, b, single, static (x, y) => x * y, ExactProduct);
        }

        public static FloatInterval Divide(FloatInterval a, FloatInterval b, bool single)
        {
            if (a.IsEmpty || b.IsEmpty)
            {
                return Empty;
            }

            if (b.Lo <= 0 && b.Hi >= 0)
            {
                return Top;
            }

            return FromFour(a, b, single, static (x, y) => x / y, ExactQuotient);
        }

        public static FloatInterval Abs(FloatInterval a)
        {
            if (a.IsEmpty || a.Lo >= 0)
            {
                return a;
            }

            return a.Hi <= 0 ? new FloatInterval(-a.Hi, -a.Lo) : new FloatInterval(0, Math.Max(-a.Lo, a.Hi));
        }

        public static FloatInterval Min(FloatInterval a, FloatInterval b) =>
            a.IsEmpty || b.IsEmpty ? Empty : new FloatInterval(Math.Min(a.Lo, b.Lo), Math.Min(a.Hi, b.Hi));

        public static FloatInterval Max(FloatInterval a, FloatInterval b) =>
            a.IsEmpty || b.IsEmpty ? Empty : new FloatInterval(Math.Max(a.Lo, b.Lo), Math.Max(a.Hi, b.Hi));

        public static FloatInterval Ceiling(FloatInterval a) =>
            a.IsEmpty ? Empty : new FloatInterval(Math.Ceiling(a.Lo), Math.Ceiling(a.Hi));

        /// <summary>The square roots of the non-negative part of the range (a negative operand gives NaN, which no range holds).</summary>
        public static FloatInterval Sqrt(FloatInterval a, bool single)
        {
            if (a.IsEmpty || a.Hi < 0)
            {
                return Empty;
            }

            var lo = Math.Sqrt(Math.Max(a.Lo, 0));
            var hi = Math.Sqrt(a.Hi);
            return new FloatInterval(
                Bound(lo, !double.IsInfinity(lo) && ExactProduct(lo, lo, Math.Max(a.Lo, 0)) && IsExact(lo, single), single, up: false),
                Bound(hi, double.IsInfinity(hi) || (ExactProduct(hi, hi, a.Hi) && IsExact(hi, single)), single, up: true));
        }

        /// <inheritdoc />
        public bool Equals(FloatInterval other) => (IsEmpty && other.IsEmpty) || (Lo.Equals(other.Lo) && Hi.Equals(other.Hi));

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is FloatInterval other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => IsEmpty ? 0 : Lo.GetHashCode() ^ (Hi.GetHashCode() * 31);

        public static bool operator ==(FloatInterval left, FloatInterval right) => left.Equals(right);

        public static bool operator !=(FloatInterval left, FloatInterval right) => !left.Equals(right);

        /// <inheritdoc />
        public override string ToString() => IsEmpty ? "[]" : "[" + Lo.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + ", " + Hi.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "]";

        // The range of the four combinations of the ends, with each end rounded outward unless it was exact.
        private static FloatInterval FromFour(FloatInterval a, FloatInterval b, bool single, Func<double, double, double> operation, Func<double, double, double, bool> exact)
        {
            var lo = double.PositiveInfinity;
            var hi = double.NegativeInfinity;
            foreach (var x in new[] { a.Lo, a.Hi })
            {
                foreach (var y in new[] { b.Lo, b.Hi })
                {
                    var result = operation(x, y);
                    if (double.IsNaN(result))
                    {
                        return Top;
                    }

                    var isExact = double.IsInfinity(result) || exact(x, y, result);
                    lo = Math.Min(lo, Bound(result, isExact && IsExact(result, single), single, up: false));
                    hi = Math.Max(hi, Bound(result, isExact && IsExact(result, single), single, up: true));
                }
            }

            return new FloatInterval(lo, hi);
        }

        private static FloatInterval Rounded(double lo, bool loExact, double hi, bool hiExact, bool single) =>
            new(Bound(lo, loExact && IsExact(lo, single), single, up: false), Bound(hi, hiExact && IsExact(hi, single), single, up: true));

        // The end of a range for a computed value: itself when exact, else one unit in the last place further out.
        private static double Bound(double value, bool exact, bool single, bool up)
        {
            if (double.IsNaN(value))
            {
                return up ? double.PositiveInfinity : double.NegativeInfinity;
            }

            if (double.IsInfinity(value) || exact)
            {
                return value;
            }

            return single ? Step((float)value, up) : Step(value, up);
        }

        // Exact in the type: a float must be one of the floats.
        private static bool IsExact(double value, bool single) => !single || double.IsInfinity(value) || value == (float)value;

        private static bool IsExact(long value, bool single)
        {
            if (value == 0)
            {
                return true;
            }

            ulong magnitude = value < 0 ? unchecked((ulong)(-value)) : (ulong)value;
            while ((magnitude & 1UL) == 0)
            {
                // UGG override: UGG7001
                // Why: the source of the 1 is binary representation: each iteration strips one trailing zero bit from the significand.
                magnitude >>= 1;
            }

            ulong maxSignificand = single ? (1UL << 24) - 1UL : (1UL << 53) - 1UL;
            return magnitude <= maxSignificand;
        }

        private static double Step(double value, bool up)
        {
            if (value == 0)
            {
                return up ? double.Epsilon : -double.Epsilon;
            }

            var bits = BitConverter.DoubleToInt64Bits(value);
            bits += (value > 0) == up ? 1 : -1;
            return BitConverter.Int64BitsToDouble(bits);
        }

        private static double Step(float value, bool up)
        {
            if ((up && float.IsPositiveInfinity(value)) || (!up && float.IsNegativeInfinity(value)))
            {
                return value;
            }

            if (value == 0)
            {
                return up ? float.Epsilon : -float.Epsilon;
            }

            var bits = SingleBits(value);
            bits += (value > 0) == up ? 1 : -1;
            return BitsSingle(bits);
        }

        private static int SingleBits(float value) => BitConverter.ToInt32(BitConverter.GetBytes(value), 0);

        private static float BitsSingle(int bits) => BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);

        // Error-free transformations: the operation was exact when its rounding error is zero.
        private static bool ExactSum(double a, double b)
        {
            if (double.IsInfinity(a) || double.IsInfinity(b))
            {
                return true;
            }

            var sum = a + b;
            var virtualB = sum - a;
            var error = (a - (sum - virtualB)) + (b - virtualB);
            return error == 0 && !double.IsInfinity(sum);
        }

        internal static bool ExactProduct(double a, double b, double product)
        {
            if (!IsSafeForSplit(a) || !IsSafeForSplit(b) || double.IsInfinity(product) || (product != 0 && Math.Abs(product) < SmallestExactProduct))
            {
                return false;
            }

            Split(a, out var ah, out var al);
            Split(b, out var bh, out var bl);
            var error = (((ah * bh) - product) + (ah * bl) + (al * bh)) + (al * bl);
            return error == 0;
        }

        private static bool ExactQuotient(double a, double b, double quotient)
        {
            if (double.IsInfinity(a) || double.IsInfinity(b) || double.IsInfinity(quotient) || b == 0)
            {
                return double.IsInfinity(quotient);
            }

            var product = quotient * b;
            return product == a && ExactProduct(quotient, b, product);
        }

        /// <summary>
        /// The largest operand whose Dekker split keeps every product finite: the factor 2^27 + 1 times the operand, and the squares and cross
        /// products of its two halves, as the product of two such operands needs them. It is found from double.MaxValue (the square root is the
        /// first guess), not chosen.
        /// </summary>
        internal static double LargestSplitOperand { get; } = FindLargestSplitOperand();

        /// <summary>
        /// The smallest product whose error terms stay out of the denormals: the least term of the exact product of two doubles weighs the product
        /// times the square of the unit in the last place, and it must not be smaller than the smallest normal double.
        /// </summary>
        internal static double SmallestExactProduct { get; } = SmallestNormal() / (UnitInLastPlace() * UnitInLastPlace());

        private static bool IsSafeForSplit(double value) => !double.IsNaN(value) && !double.IsInfinity(value) && Math.Abs(value) <= LargestSplitOperand;

        // Below the bound every split product is finite and above it none is (rounding to the upper half never falls as the operand
        // rises), so the bound is found by halving the bit patterns between 1 and the square root; stepping down one double at a time
        // took millions of steps.
        private static double FindLargestSplitOperand()
        {
            var finite = BitConverter.DoubleToInt64Bits(1.0);
            var tooLarge = BitConverter.DoubleToInt64Bits(Math.Sqrt(double.MaxValue));
            if (SplitProductsAreFinite(BitConverter.Int64BitsToDouble(tooLarge)))
            {
                return BitConverter.Int64BitsToDouble(tooLarge);
            }

            while (tooLarge - finite > 1)
            {
                var middle = finite + ((tooLarge - finite) >> 1);
                if (SplitProductsAreFinite(BitConverter.Int64BitsToDouble(middle)))
                {
                    finite = middle;
                }
                else
                {
                    tooLarge = middle;
                }
            }

            return BitConverter.Int64BitsToDouble(finite);
        }

        private static bool SplitProductsAreFinite(double value)
        {
            var scaled = SplitFactor * value;
            if (double.IsInfinity(scaled))
            {
                return false;
            }

            Split(value, out var high, out var low);
            return IsFinite(high * high) && IsFinite(high * low) && IsFinite(low * low) && IsFinite(value * value);
        }

        private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

        // The gap above 1: the smallest power of two that still changes 1 when added to it.
        private static double UnitInLastPlace()
        {
            var gap = 1.0;
            while (1.0 + (gap / 2.0) != 1.0)
            {
                // UGG override: UGG7001
                // Why: the source of the 2.0 is IEEE-754 binary radix 2: each iteration halves the candidate ULP gap.
                gap /= 2.0;
            }

            return gap;
        }

        // The smallest normal double is the smallest subnormal times 2^52, that is, divided by the unit in the last place.
        private static double SmallestNormal() => double.Epsilon / UnitInLastPlace();

        private static void Split(double value, out double high, out double low)
        {
            var c = SplitFactor * value;
            high = c - (c - value);
            low = value - high;
        }
    }
}
