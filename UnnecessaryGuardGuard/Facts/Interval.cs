using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// An integer range [lo, hi] over <see cref="long"/> where either end may be unbounded (<c>null</c>). The default
    /// value is the unbounded range. Arithmetic is on mathematical integers: an end that cannot be represented becomes
    /// unbounded, which only widens the range. Narrowing to the width of the program's integer type is the caller's.
    /// </summary>
    [StructLayout(LayoutKind.Auto)]
    internal readonly struct Interval : IEquatable<Interval>
    {
        private Interval(long? lo, long? hi)
        {
            Lo = lo;
            Hi = hi;
        }

        /// <summary>The lower end, or null when unbounded.</summary>
        public long? Lo { get; }

        /// <summary>The upper end, or null when unbounded.</summary>
        public long? Hi { get; }

        /// <summary>Every integer.</summary>
        public static Interval Top => default;

        /// <summary>No integer.</summary>
        public static Interval Empty => new(1, 0);

        /// <summary>True when no integer is in the range.</summary>
        public bool IsEmpty => Lo is { } lo && Hi is { } hi && lo > hi;

        /// <summary>True when exactly one integer is in the range.</summary>
        public bool IsPoint => Lo is { } lo && Hi is { } hi && lo == hi;

        /// <summary>True when every integer is in the range.</summary>
        public bool IsTop => Lo is null && Hi is null;

        /// <summary>The range holding only <paramref name="value"/>.</summary>
        public static Interval Point(long value) => new(value, value);

        /// <summary>The range [lo, hi], empty when lo is above hi.</summary>
        public static Interval Range(long lo, long hi) => lo > hi ? Empty : new Interval(lo, hi);

        /// <summary>The range [lo, +inf).</summary>
        public static Interval AtLeast(long lo) => new(lo, hi: null);

        /// <summary>The range (-inf, hi].</summary>
        public static Interval AtMost(long hi) => new(lo: null, hi);

        /// <summary>True when the range holds <paramref name="value"/>.</summary>
        public bool Contains(long value) =>
            !IsEmpty && (Lo is not { } lo || value >= lo) && (Hi is not { } hi || value <= hi);

        /// <summary>The smallest range holding both ranges.</summary>
        public Interval Join(Interval other)
        {
            if (IsEmpty)
            {
                return other;
            }

            if (other.IsEmpty)
            {
                return this;
            }

            return new Interval(LowerOfBoth(Lo, other.Lo), UpperOfBoth(Hi, other.Hi));
        }

        /// <summary>The integers in both ranges.</summary>
        public Interval Meet(Interval other)
        {
            if (IsEmpty || other.IsEmpty)
            {
                return Empty;
            }

            return Normalize(Larger(Lo, other.Lo), Smaller(Hi, other.Hi));
        }

        /// <summary>The sums a + b for a in this range and b in <paramref name="other"/>.</summary>
        public Interval Add(Interval other)
        {
            if (IsEmpty || other.IsEmpty)
            {
                return Empty;
            }

            return new Interval(AddBound(Lo, other.Lo), AddBound(Hi, other.Hi));
        }

        /// <summary>The negations -a for a in this range.</summary>
        public Interval Negate()
        {
            if (IsEmpty)
            {
                return Empty;
            }

            return new Interval(NegateBound(Hi), NegateBound(Lo));
        }

        /// <summary>The differences a - b for a in this range and b in <paramref name="other"/>.</summary>
        public Interval Subtract(Interval other) => Add(other.Negate());

        /// <summary>The products a * b for a in this range and b in <paramref name="other"/>.</summary>
        public Interval Multiply(Interval other)
        {
            if (IsEmpty || other.IsEmpty)
            {
                return Empty;
            }

            if (IsZeroPoint || other.IsZeroPoint)
            {
                return Point(0);
            }

            if (Lo is { } a && Hi is { } b && other.Lo is { } c && other.Hi is { } d)
            {
                return MultiplyBounded(a, b, c, d);
            }

            if (IsNonNegative && other.IsNonNegative)
            {
                return MultiplyNonNegative(other);
            }

            return Top;
        }

        /// <summary>The values x of this range for which x &lt; y holds for some y in <paramref name="other"/>.</summary>
        public Interval AssumeLess(Interval other)
        {
            if (IsEmpty || other.IsEmpty)
            {
                return Empty;
            }

            if (other.Hi is not { } hi)
            {
                return this;
            }

            return hi == long.MinValue ? (Lo is null ? Meet(AtMost(long.MinValue)) : Empty) : Meet(AtMost(hi - 1));
        }

        /// <summary>The values x of this range for which x &lt;= y holds for some y in <paramref name="other"/>.</summary>
        public Interval AssumeLessOrEqual(Interval other)
        {
            if (IsEmpty || other.IsEmpty)
            {
                return Empty;
            }

            return other.Hi is { } hi ? Meet(AtMost(hi)) : this;
        }

        /// <summary>The values x of this range for which x &gt; y holds for some y in <paramref name="other"/>.</summary>
        public Interval AssumeGreater(Interval other)
        {
            if (IsEmpty || other.IsEmpty)
            {
                return Empty;
            }

            if (other.Lo is not { } lo)
            {
                return this;
            }

            return lo == long.MaxValue ? (Hi is null ? Meet(AtLeast(long.MaxValue)) : Empty) : Meet(AtLeast(lo + 1));
        }

        /// <summary>The values x of this range for which x &gt;= y holds for some y in <paramref name="other"/>.</summary>
        public Interval AssumeGreaterOrEqual(Interval other)
        {
            if (IsEmpty || other.IsEmpty)
            {
                return Empty;
            }

            return other.Lo is { } lo ? Meet(AtLeast(lo)) : this;
        }

        /// <summary>The values x of this range for which x == y holds for some y in <paramref name="other"/>.</summary>
        public Interval AssumeEqual(Interval other) => Meet(other);

        /// <summary>The values x of this range for which x != y holds for some y in <paramref name="other"/>.</summary>
        public Interval AssumeNotEqual(Interval other)
        {
            if (IsEmpty || other.IsEmpty)
            {
                return Empty;
            }

            if (!other.IsPoint || other.Lo is not { } p)
            {
                return this;
            }

            if (IsPoint && Lo == p)
            {
                return Empty;
            }

            if (Lo == p)
            {
                return p == long.MaxValue ? (Hi is null ? this : Empty) : new Interval(p + 1, Hi);
            }

            if (Hi == p)
            {
                return p == long.MinValue ? (Lo is null ? this : Empty) : new Interval(Lo, p - 1);
            }

            return this;
        }

        /// <summary>Narrows by <c>x &lt; value</c>.</summary>
        public Interval AssumeLess(long value) => AssumeLess(Point(value));

        /// <summary>Narrows by <c>x &lt;= value</c>.</summary>
        public Interval AssumeLessOrEqual(long value) => AssumeLessOrEqual(Point(value));

        /// <summary>Narrows by <c>x &gt; value</c>.</summary>
        public Interval AssumeGreater(long value) => AssumeGreater(Point(value));

        /// <summary>Narrows by <c>x &gt;= value</c>.</summary>
        public Interval AssumeGreaterOrEqual(long value) => AssumeGreaterOrEqual(Point(value));

        /// <summary>Narrows by <c>x == value</c>.</summary>
        public Interval AssumeEqual(long value) => AssumeEqual(Point(value));

        /// <summary>Narrows by <c>x != value</c>.</summary>
        public Interval AssumeNotEqual(long value) => AssumeNotEqual(Point(value));

        /// <inheritdoc />
        public bool Equals(Interval other)
        {
            bool thisEmpty = IsEmpty;
            bool otherEmpty = other.IsEmpty;
            if (thisEmpty || otherEmpty)
            {
                return thisEmpty && otherEmpty;
            }

            return Lo == other.Lo && Hi == other.Hi;
        }

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is Interval other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode()
        {
            if (IsEmpty)
            {
                return 0;
            }

            return unchecked((Lo.GetHashCode() * 31) + Hi.GetHashCode());
        }

        /// <summary>Equality of two ranges; all empty ranges are equal.</summary>
        public static bool operator ==(Interval left, Interval right) => left.Equals(right);

        /// <summary>Inequality of two ranges.</summary>
        public static bool operator !=(Interval left, Interval right) => !left.Equals(right);

        /// <inheritdoc />
        public override string ToString()
        {
            if (IsEmpty)
            {
                return "{}";
            }

            string lo = Lo is { } l ? l.ToString(CultureInfo.InvariantCulture) : "-inf";
            string hi = Hi is { } h ? h.ToString(CultureInfo.InvariantCulture) : "+inf";
            return "[" + lo + ", " + hi + "]";
        }

        private bool IsZeroPoint => Lo == 0 && Hi == 0;

        private bool IsNonNegative => Lo is >= 0;

        private static Interval Normalize(long? lo, long? hi) =>
            lo is { } l && hi is { } h && l > h ? Empty : new Interval(lo, hi);

        private static long? LowerOfBoth(long? a, long? b) =>
            a is { } x && b is { } y ? Math.Min(x, y) : null;

        private static long? UpperOfBoth(long? a, long? b) =>
            a is { } x && b is { } y ? Math.Max(x, y) : null;

        private static long? Larger(long? a, long? b)
        {
            if (a is not { } x)
            {
                return b;
            }

            return b is { } y ? Math.Max(x, y) : a;
        }

        private static long? Smaller(long? a, long? b)
        {
            if (a is not { } x)
            {
                return b;
            }

            return b is { } y ? Math.Min(x, y) : a;
        }

        private static long? AddBound(long? a, long? b)
        {
            if (a is not { } x || b is not { } y)
            {
                return null;
            }

            long sum = unchecked(x + y);
            return ((x ^ sum) & (y ^ sum)) < 0 ? null : sum;
        }

        private static long? NegateBound(long? a) => a is { } x && x != long.MinValue ? -x : null;

        private static bool TryMultiply(long a, long b, out long product)
        {
            product = 0;
            if (a == 0 || b == 0)
            {
                return true;
            }

            // UGG override: UGG7001
            // Why: long.MinValue times -1 overflows (the negation of MinValue does not fit in a long); -1 is the one multiplier that does it.
            if ((a == -1 && b == long.MinValue) || (b == -1 && a == long.MinValue))
            {
                return false;
            }

            product = unchecked(a * b);
            return product / b == a;
        }

        private static Interval MultiplyBounded(long a, long b, long c, long d)
        {
            if (!TryMultiply(a, c, out long p1) || !TryMultiply(a, d, out long p2)
                || !TryMultiply(b, c, out long p3) || !TryMultiply(b, d, out long p4))
            {
                return Top;
            }

            long lo = Math.Min(Math.Min(p1, p2), Math.Min(p3, p4));
            long hi = Math.Max(Math.Max(p1, p2), Math.Max(p3, p4));
            return new Interval(lo, hi);
        }

        private Interval MultiplyNonNegative(Interval other)
        {
            // Both lower ends are known and >= 0 here. A lower end that overflows is replaced by 0, which is smaller.
            long lo = Lo is { } a && other.Lo is { } c && TryMultiply(a, c, out long product) ? product : 0;
            long? hi = null;
            if (Hi is { } b && other.Hi is { } d && TryMultiply(b, d, out long top))
            {
                hi = top;
            }

            return new Interval(lo, hi);
        }
    }
}
