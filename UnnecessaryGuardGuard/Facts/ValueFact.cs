namespace UnnecessaryGuardGuard.Facts
{
    /// <summary>
    /// Everything known about one tracked value: null state, integer range, float class, small set and the range of
    /// its length (always at least 0).
    /// </summary>
    internal sealed class ValueFact
    {
        /// <summary>Builds a fact; the length range is cut to lengths of 0 or more.</summary>
        public ValueFact(NullState nullness, Interval range, FloatClass floats, SmallSet set, Interval length)
        {
            Nullness = nullness;
            Range = range;
            Floats = floats;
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

        /// <summary>The float classes.</summary>
        public FloatClass Floats { get; }

        /// <summary>The small set of possible values.</summary>
        public SmallSet Set { get; }

        /// <summary>The range of Length or Count.</summary>
        public Interval Length { get; }

        /// <summary>True when any component has no possible value.</summary>
        public bool IsEmpty =>
            Nullness.IsEmpty() || Range.IsEmpty || Floats.IsEmpty || Set.IsEmpty || Length.IsEmpty;

        /// <summary>What is known when both facts hold.</summary>
        public ValueFact Meet(ValueFact other) =>
            new(
                Nullness.Meet(other.Nullness),
                Range.Meet(other.Range),
                Floats.Intersect(other.Floats),
                Set.Meet(other.Set),
                Length.Meet(other.Length));

        /// <summary>What is known when either fact may hold.</summary>
        public ValueFact Join(ValueFact other) =>
            new(
                Nullness.Join(other.Nullness),
                Range.Join(other.Range),
                Floats.Union(other.Floats),
                Set.Join(other.Set),
                Length.Join(other.Length));

        /// <summary>The same fact with another null state.</summary>
        public ValueFact WithNullness(NullState nullness) => new(nullness, Range, Floats, Set, Length);

        /// <summary>The same fact with another integer range.</summary>
        public ValueFact WithRange(Interval range) => new(Nullness, range, Floats, Set, Length);

        /// <summary>The same fact with other float classes.</summary>
        public ValueFact WithFloats(FloatClass floats) => new(Nullness, Range, floats, Set, Length);

        /// <summary>The same fact with another small set.</summary>
        public ValueFact WithSet(SmallSet set) => new(Nullness, Range, Floats, set, Length);

        /// <summary>The same fact with another length range.</summary>
        public ValueFact WithLength(Interval length) => new(Nullness, Range, Floats, Set, length);

        /// <summary>True when both facts hold the same components.</summary>
        public bool SameAs(ValueFact other) =>
            Nullness == other.Nullness
            && Range == other.Range
            && Floats == other.Floats
            && Set.SameAs(other.Set)
            && Length == other.Length;

        /// <inheritdoc />
        public override string ToString() =>
            "{null: " + Nullness + ", range: " + Range + ", floats: " + Floats + ", set: " + Set + ", length: " + Length + "}";
    }
}
