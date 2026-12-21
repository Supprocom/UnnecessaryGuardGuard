using System;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// A set of float classes: NaN, negative infinity, negative finite (including the smallest subnormals), zero
    /// (+0 and -0), positive finite and positive infinity.
    /// </summary>
    internal readonly struct FloatClass : IEquatable<FloatClass>
    {
        // UGG override: UGG7001
        // Why: the source of the 1 is the partition of IEEE 754 float values into six classes in ascending order (NaN, -inf, negative, zero, positive, +inf): NaN is the bit at its position in that list, 1 shifted left by the class's index.
        internal const int NaNBit = 1;
        // UGG override: UGG7001
        // Why: the source of the 2 is the partition of IEEE 754 float values into six classes in ascending order (NaN, -inf, negative, zero, positive, +inf): negative infinity is the bit at its position in that list, 1 shifted left by the class's index.
        internal const int NegativeInfinityBit = 2;
        // UGG override: UGG7001
        // Why: the source of the 4 is the partition of IEEE 754 float values into six classes in ascending order (NaN, -inf, negative, zero, positive, +inf): negative finite values is the bit at its position in that list, 1 shifted left by the class's index.
        internal const int NegativeBit = 4;
        // UGG override: UGG7001
        // Why: the source of the 8 is the partition of IEEE 754 float values into six classes in ascending order (NaN, -inf, negative, zero, positive, +inf): zero (+0 and -0) is the bit at its position in that list, 1 shifted left by the class's index.
        internal const int ZeroBit = 8;
        // UGG override: UGG7001
        // Why: the source of the 16 is the partition of IEEE 754 float values into six classes in ascending order (NaN, -inf, negative, zero, positive, +inf): positive finite values is the bit at its position in that list, 1 shifted left by the class's index.
        internal const int PositiveBit = 16;
        // UGG override: UGG7001
        // Why: the source of the 32 is the partition of IEEE 754 float values into six classes in ascending order (NaN, -inf, negative, zero, positive, +inf): positive infinity is the bit at its position in that list, 1 shifted left by the class's index.
        internal const int PositiveInfinityBit = 32;
        // UGG override: UGG7001
        // Why: the source of the 63 is the six float classes above: the mask with one bit for each class, (1 << 6) - 1; the count is of the classes of the type.
        internal const int AllBits = 63;

        /// <summary>Each class bit, in ascending order.</summary>
        internal static readonly int[] EachBit = { NaNBit, NegativeInfinityBit, NegativeBit, ZeroBit, PositiveBit, PositiveInfinityBit };

        private FloatClass(int bits) => Bits = bits & AllBits;

        /// <summary>The members as a bit mask.</summary>
        internal int Bits { get; }

        /// <summary>No class at all: no value is possible.</summary>
        public static FloatClass Empty => new(0);

        /// <summary>Only NaN.</summary>
        public static FloatClass NaN => new(NaNBit);

        /// <summary>Only negative infinity.</summary>
        public static FloatClass NegativeInfinity => new(NegativeInfinityBit);

        /// <summary>Only finite values below zero.</summary>
        public static FloatClass Negative => new(NegativeBit);

        /// <summary>Only +0 and -0.</summary>
        public static FloatClass Zero => new(ZeroBit);

        /// <summary>Only finite values above zero.</summary>
        public static FloatClass Positive => new(PositiveBit);

        /// <summary>Only positive infinity.</summary>
        public static FloatClass PositiveInfinity => new(PositiveInfinityBit);

        /// <summary>NaN, negative infinity and positive infinity.</summary>
        public static FloatClass NonFinite => new(NaNBit | NegativeInfinityBit | PositiveInfinityBit);

        /// <summary>Negative, zero and positive.</summary>
        public static FloatClass Finite => new(NegativeBit | ZeroBit | PositiveBit);

        /// <summary>Every class.</summary>
        public static FloatClass All => new(AllBits);

        /// <summary>True when no class is in the set.</summary>
        public bool IsEmpty => Bits == 0;

        /// <summary>Builds a set from a bit mask; bits outside the six classes are dropped.</summary>
        internal static FloatClass FromBits(int bits) => new(bits);

        /// <summary>The class of a double value.</summary>
        public static FloatClass Of(double value)
        {
            if (double.IsNaN(value))
            {
                return NaN;
            }

            if (double.IsNegativeInfinity(value))
            {
                return NegativeInfinity;
            }

            if (double.IsPositiveInfinity(value))
            {
                return PositiveInfinity;
            }

            if (value < 0)
            {
                return Negative;
            }

            return value > 0 ? Positive : Zero;
        }

        /// <summary>The class of a float value.</summary>
        public static FloatClass Of(float value) => Of((double)value);

        /// <summary>The classes in either set.</summary>
        public FloatClass Union(FloatClass other) => new(Bits | other.Bits);

        /// <summary>The classes in both sets.</summary>
        public FloatClass Intersect(FloatClass other) => new(Bits & other.Bits);

        /// <summary>True when every class of <paramref name="other"/> is in this set.</summary>
        public bool Contains(FloatClass other) => (other.Bits & ~Bits) == 0;

        /// <inheritdoc />
        public bool Equals(FloatClass other) => Bits == other.Bits;

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is FloatClass other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => Bits;

        /// <summary>Equality of two sets.</summary>
        public static bool operator ==(FloatClass left, FloatClass right) => left.Equals(right);

        /// <summary>Inequality of two sets.</summary>
        public static bool operator !=(FloatClass left, FloatClass right) => !left.Equals(right);

        /// <inheritdoc />
        public override string ToString()
        {
            if (IsEmpty)
            {
                return "{}";
            }

            if (Bits == AllBits)
            {
                return "any";
            }

            var parts = new List<string>();
            AddPart(parts, NaNBit, "NaN");
            AddPart(parts, NegativeInfinityBit, "-inf");
            AddPart(parts, NegativeBit, "negative");
            AddPart(parts, ZeroBit, "zero");
            AddPart(parts, PositiveBit, "positive");
            AddPart(parts, PositiveInfinityBit, "+inf");
            return "{" + string.Join(", ", parts) + "}";
        }

        private void AddPart(List<string> parts, int bit, string text)
        {
            if ((Bits & bit) != 0)
            {
                parts.Add(text);
            }
        }
    }
}
