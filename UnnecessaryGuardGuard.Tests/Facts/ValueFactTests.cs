using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    public sealed class ValueFactTests
    {
        private static ValueFact Sample(NullState nullness, Interval range, FloatClass floats, SmallSet set, Interval length) =>
            new(nullness, range, floats, set, length);

        private static bool Same(ValueFact a, ValueFact b) =>
            a.Nullness == b.Nullness
            && a.Range == b.Range
            && a.Floats == b.Floats
            && a.Set.SameAs(b.Set)
            && a.Length == b.Length;

        [Fact]
        public void TopIsNotEmptyAndLengthIsNonNegative()
        {
            Assert.False(ValueFact.Top.IsEmpty);
            Assert.Equal(NullState.Either, ValueFact.Top.Nullness);
            Assert.Equal(Interval.AtLeast(0), ValueFact.Top.Length);
            Assert.True(ValueFact.Top.Range.IsTop);
            Assert.Equal(FloatClass.All, ValueFact.Top.Floats);
            Assert.True(ValueFact.Top.Set.IsTop);
        }

        [Fact]
        public void EveryEmptyComponentMakesTheFactEmpty()
        {
            ValueFact top = ValueFact.Top;
            Assert.True(Sample(NullState.Empty, top.Range, top.Floats, top.Set, top.Length).IsEmpty);
            Assert.True(Sample(top.Nullness, Interval.Empty, top.Floats, top.Set, top.Length).IsEmpty);
            Assert.True(Sample(top.Nullness, top.Range, FloatClass.Empty, top.Set, top.Length).IsEmpty);
            Assert.True(Sample(top.Nullness, top.Range, top.Floats, SmallSet.Empty, top.Length).IsEmpty);
            Assert.True(Sample(top.Nullness, top.Range, top.Floats, top.Set, Interval.Empty).IsEmpty);
        }

        [Fact]
        public void NegativeLengthIsEmpty()
        {
            ValueFact top = ValueFact.Top;
            Assert.True(Sample(top.Nullness, top.Range, top.Floats, top.Set, Interval.Range(-5, -1)).IsEmpty);
        }

        [Fact]
        public void NullMeetNotNullEmptiesTheFact()
        {
            ValueFact isNull = Sample(NullState.Null, Interval.Top, FloatClass.All, SmallSet.Top, Interval.Top);
            ValueFact notNull = Sample(NullState.NotNull, Interval.Top, FloatClass.All, SmallSet.Top, Interval.Top);
            Assert.True(isNull.Meet(notNull).IsEmpty);
            Assert.False(isNull.Meet(ValueFact.Top).IsEmpty);
        }

        [Fact]
        public void MeetIsComponentWise()
        {
            ValueFact a = Sample(NullState.Either, Interval.Range(0, 10), FloatClass.Finite, SmallSet.Of(1), Interval.Range(0, 8));
            ValueFact b = Sample(NullState.NotNull, Interval.Range(5, 20), FloatClass.NonFinite.Union(FloatClass.Zero), SmallSet.Top, Interval.AtLeast(3));
            ValueFact met = a.Meet(b);
            Assert.Equal(NullState.NotNull, met.Nullness);
            Assert.Equal(Interval.Range(5, 10), met.Range);
            Assert.Equal(FloatClass.Zero, met.Floats);
            Assert.True(met.Set.SameAs(SmallSet.Of(1)));
            Assert.Equal(Interval.Range(3, 8), met.Length);
        }

        [Fact]
        public void MeetObeysTheLawsOnSamples()
        {
            ValueFact[] samples =
            {
                ValueFact.Top,
                Sample(NullState.Null, Interval.Point(0), FloatClass.Zero, SmallSet.Of(0), Interval.Point(0)),
                Sample(NullState.NotNull, Interval.Range(1, 9), FloatClass.Positive, SmallSet.Of(3), Interval.AtLeast(1)),
                Sample(NullState.Either, Interval.AtLeast(0), FloatClass.Finite, SmallSet.Top, Interval.Range(0, 4)),
            };

            foreach (ValueFact a in samples)
            {
                Assert.True(Same(a, a.Meet(a)));
                Assert.True(Same(a, a.Meet(ValueFact.Top)));

                foreach (ValueFact b in samples)
                {
                    Assert.True(Same(a.Meet(b), b.Meet(a)));
                    foreach (ValueFact c in samples)
                    {
                        Assert.True(Same(a.Meet(b).Meet(c), a.Meet(b.Meet(c))));
                    }
                }
            }
        }

        [Fact]
        public void JoinIsComponentWise()
        {
            ValueFact a = Sample(NullState.Null, Interval.Range(0, 3), FloatClass.Zero, SmallSet.Of(1), Interval.Point(0));
            ValueFact b = Sample(NullState.NotNull, Interval.Range(5, 9), FloatClass.Positive, SmallSet.Of(2), Interval.Point(4));
            ValueFact joined = a.Join(b);
            Assert.Equal(NullState.Either, joined.Nullness);
            Assert.Equal(Interval.Range(0, 9), joined.Range);
            Assert.Equal(FloatClass.Zero.Union(FloatClass.Positive), joined.Floats);
            Assert.Equal(Interval.Range(0, 4), joined.Length);
            Assert.True(Same(a, a.Join(a)));
            Assert.True(Same(joined, b.Join(a)));
        }

        [Fact]
        public void WithMethodsChangeOneComponent()
        {
            ValueFact top = ValueFact.Top;
            Assert.Equal(NullState.Null, top.WithNullness(NullState.Null).Nullness);
            Assert.Equal(Interval.Point(3), top.WithRange(Interval.Point(3)).Range);
            Assert.Equal(FloatClass.NaN, top.WithFloats(FloatClass.NaN).Floats);
            Assert.True(top.WithSet(SmallSet.Of(4)).Set.SameAs(SmallSet.Of(4)));
            Assert.Equal(Interval.Point(2), top.WithLength(Interval.Point(2)).Length);
            Assert.True(top.SameAs(ValueFact.Top));
            Assert.False(top.SameAs(top.WithRange(Interval.Point(3))));
        }
    }
}
