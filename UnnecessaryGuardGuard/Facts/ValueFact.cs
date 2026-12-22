using System;

namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// Everything known about one tracked value: null state, integer range, float class and float range, small set and the
    /// range of its length (always at least 0).
    /// </summary>
    internal sealed class ValueFact
    {
        /// <summary>Builds a fact with no float range.</summary>
        public ValueFact(NullState nullness, Interval range, FloatClass floats, SmallSet set, Interval length)
            : this(nullness, range, floats, FloatInterval.Top, set, length)
        {
        }

        /// <summary>
        /// Builds a fact; the length range is cut to lengths of 0 or more. The float classes and the float range are made to
        /// agree: a class the range excludes goes, and an end the classes exclude moves in.
        /// </summary>
        public ValueFact(NullState nullness, Interval range, FloatClass floats, FloatInterval floatRange, SmallSet set, Interval length, long? nonNegativeFloor = null)
        {
            Nullness = nullness;
            if (!range.IsEmpty && range.Lo is >= 0 && nonNegativeFloor is { } floor && floor > range.Lo)
            {
                range = range.Meet(Interval.AtLeast(floor));
            }

            Range = range;
            NonNegativeFloor = !range.IsEmpty && range.Lo is < 0 && nonNegativeFloor is > 0 ? nonNegativeFloor : null;
            (Floats, FloatRange) = Reduce(floats, floatRange);
            Set = set;
            Length = length.Meet(Interval.AtLeast(0));
        }

        /// <summary>Nothing is known.</summary>
        public static ValueFact Top { get; } =
            new(NullState.Either, Interval.Top, FloatClass.All, SmallSet.Top, Interval.Top);

        /// <summary>The null state.</summary>
        public NullState Nullness { get; }

        /// <summary>The integer range.</summary>
        public Interval Range { get; }

        /// <summary>Least non-negative integer possible when negative sentinel values are excluded, or null.</summary>
        public long? NonNegativeFloor { get; }

        /// <summary>The float classes.</summary>
        public FloatClass Floats { get; }

        /// <summary>The range of the float value, apart from NaN (which the classes tell).</summary>
        public FloatInterval FloatRange { get; }

        /// <summary>The small set of possible values.</summary>
        public SmallSet Set { get; }

        /// <summary>The range of Length or Count.</summary>
        public Interval Length { get; }

        /// <summary>True when any component has no possible value.</summary>
        public bool IsEmpty =>
            Nullness.IsEmpty() || Range.IsEmpty || Floats.IsEmpty || Set.IsEmpty || Length.IsEmpty;

        private long? EffectiveNonNegativeFloor =>
            Range.IsEmpty ? null : Range.Lo is > 0 ? Range.Lo : Range.Hi is < 0 ? null : NonNegativeFloor;

        /// <summary>What is known when both facts hold.</summary>
        public ValueFact Meet(ValueFact other) =>
            new(
                Nullness.Meet(other.Nullness),
                Range.Meet(other.Range),
                Floats.Intersect(other.Floats),
                FloatRange.Meet(other.FloatRange),
                Set.Meet(other.Set),
                Length.Meet(other.Length),
                MeetFloor(NonNegativeFloor, other.NonNegativeFloor));

        /// <summary>What is known when either fact may hold.</summary>
        public ValueFact Join(ValueFact other) =>
            new(
                Nullness.Join(other.Nullness),
                Range.Join(other.Range),
                Floats.Union(other.Floats),
                FloatRange.Join(other.FloatRange),
                Set.Join(other.Set),
                Length.Join(other.Length),
                JoinFloor(this, other));

        private static long? MeetFloor(long? first, long? second) =>
            (first, second) switch
            {
                ({ } a, { } b) => Math.Max(a, b),
                ({ } a, null) => a,
                (null, { } b) => b,
                _ => null,
            };

        private static long? JoinFloor(ValueFact first, ValueFact second)
        {
            if (first.Range.IsEmpty)
            {
                return second.EffectiveNonNegativeFloor;
            }

            if (second.Range.IsEmpty)
            {
                return first.EffectiveNonNegativeFloor;
            }

            bool firstOnlyNeg = first.Range.Hi is < 0;
            bool secondOnlyNeg = second.Range.Hi is < 0;
            if (firstOnlyNeg && secondOnlyNeg)
            {
                return null;
            }

            if (firstOnlyNeg)
            {
                return second.EffectiveNonNegativeFloor;
            }

            if (secondOnlyNeg)
            {
                return first.EffectiveNonNegativeFloor;
            }

            return first.EffectiveNonNegativeFloor is { } a && second.EffectiveNonNegativeFloor is { } b ? Math.Min(a, b) : null;
        }

        /// <summary>The same fact with another null state.</summary>
        public ValueFact WithNullness(NullState nullness) =>
            nullness == Nullness ? this : new(nullness, Range, Floats, FloatRange, Set, Length, NonNegativeFloor);

        /// <summary>The same fact with another integer range.</summary>
        public ValueFact WithRange(Interval range) =>
            range == Range && NonNegativeFloor is null ? this : new(Nullness, range, Floats, FloatRange, Set, Length, NonNegativeFloor);

        /// <summary>The same fact with other float classes.</summary>
        public ValueFact WithFloats(FloatClass floats) =>
            floats == Floats ? this : new(Nullness, Range, floats, FloatRange, Set, Length, NonNegativeFloor);

        /// <summary>The same fact with another float range.</summary>
        public ValueFact WithFloatRange(FloatInterval floatRange) =>
            floatRange == FloatRange ? this : new(Nullness, Range, Floats, floatRange, Set, Length, NonNegativeFloor);

        /// <summary>The same fact with another small set.</summary>
        public ValueFact WithSet(SmallSet set) =>
            set.SameAs(Set) ? this : new(Nullness, Range, Floats, FloatRange, set, Length, NonNegativeFloor);

        /// <summary>The same fact with another length range.</summary>
        public ValueFact WithLength(Interval length)
        {
            Interval clamped = length.Meet(Interval.AtLeast(0));
            return clamped == Length ? this : new(Nullness, Range, Floats, FloatRange, Set, clamped, NonNegativeFloor);
        }

        /// <summary>True when both facts hold the same components.</summary>
        public bool SameAs(ValueFact other) =>
            Nullness == other.Nullness
            && Range == other.Range
            && NonNegativeFloor == other.NonNegativeFloor
            && Floats == other.Floats
            && FloatRange == other.FloatRange
            && Set.SameAs(other.Set)
            && Length == other.Length;

        /// <inheritdoc />
        public override string ToString() =>
            "{null: " + Nullness + ", range: " + Range + ", floats: " + Floats + ", float range: " + FloatRange + ", set: " + Set + ", length: " + Length + "}";

        // The classes a value in the range can have; NaN is not in any range, so it is always allowed.
        private static FloatClass ClassesIn(FloatInterval range)
        {
            var allowed = FloatClass.NaN;
            if (double.IsNegativeInfinity(range.Lo))
            {
                allowed = allowed.Union(FloatClass.NegativeInfinity);
            }

            if (range.Lo < 0 && range.Hi > double.NegativeInfinity)
            {
                allowed = allowed.Union(FloatClass.Negative);
            }

            if (range.Lo <= 0 && range.Hi >= 0)
            {
                allowed = allowed.Union(FloatClass.Zero);
            }

            if (range.Hi > 0 && range.Lo < double.PositiveInfinity)
            {
                allowed = allowed.Union(FloatClass.Positive);
            }

            if (double.IsPositiveInfinity(range.Hi))
            {
                allowed = allowed.Union(FloatClass.PositiveInfinity);
            }

            return allowed;
        }

        private static (FloatClass Floats, FloatInterval Range) Reduce(FloatClass floats, FloatInterval range)
        {
            if (range.IsEmpty)
            {
                return (floats.Intersect(FloatClass.NaN), range);
            }

            var allowed = ClassesIn(range);
            var reduced = floats.Intersect(allowed);
            var lo = range.Lo;
            var hi = range.Hi;
            if (reduced.Intersect(FloatClass.Positive.Union(FloatClass.PositiveInfinity)).IsEmpty)
            {
                hi = Math.Min(hi, 0);
            }

            if (reduced.Intersect(FloatClass.Negative.Union(FloatClass.NegativeInfinity)).IsEmpty)
            {
                lo = Math.Max(lo, 0);
            }

            if (reduced.Intersect(FloatClass.PositiveInfinity).IsEmpty)
            {
                hi = Math.Min(hi, double.MaxValue);
            }

            if (reduced.Intersect(FloatClass.NegativeInfinity).IsEmpty)
            {
                lo = Math.Max(lo, -double.MaxValue);
            }

            if (reduced.Intersect(FloatClass.Finite.Union(FloatClass.NegativeInfinity).Union(FloatClass.PositiveInfinity)).IsEmpty)
            {
                return (reduced, FloatInterval.Empty);
            }

            return (reduced, new FloatInterval(lo, hi));
        }
    }
}
