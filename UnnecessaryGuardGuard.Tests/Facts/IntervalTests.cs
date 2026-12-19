using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    public sealed class IntervalTests
    {
        private static readonly Interval[] Samples =
        {
            Interval.Top,
            Interval.Empty,
            Interval.Point(0),
            Interval.Point(-7),
            Interval.Range(-5, 5),
            Interval.Range(10, 20),
            Interval.Range(-20, -10),
            Interval.AtLeast(3),
            Interval.AtMost(-3),
            Interval.AtLeast(0),
            Interval.Range(long.MinValue, long.MaxValue),
        };

        [Fact]
        public void EmptyAndTopAreRecognised()
        {
            Assert.True(Interval.Empty.IsEmpty);
            Assert.True(Interval.Range(3, 2).IsEmpty);
            Assert.False(Interval.Top.IsEmpty);
            Assert.True(Interval.Top.IsTop);
            Assert.True(Interval.Point(4).IsPoint);
            Assert.True(Interval.Range(1, 3).Contains(3));
            Assert.False(Interval.Range(1, 3).Contains(4));
            Assert.False(Interval.Empty.Contains(0));
            Assert.Equal(Interval.Empty, Interval.Range(9, 1));
        }

        [Fact]
        public void JoinAndMeetObeyTheLatticeLaws()
        {
            foreach (Interval a in Samples)
            {
                Assert.Equal(a, a.Join(a));
                Assert.Equal(a, a.Meet(a));
                Assert.Equal(a, a.Join(Interval.Empty));
                Assert.Equal(a, a.Meet(Interval.Top));
                Assert.True(a.Meet(Interval.Empty).IsEmpty);

                foreach (Interval b in Samples)
                {
                    Assert.Equal(a.Join(b), b.Join(a));
                    Assert.Equal(a.Meet(b), b.Meet(a));
                    Assert.Equal(a, a.Meet(a.Join(b)));
                    Assert.Equal(a, a.Join(a.Meet(b)));
                }
            }
        }

        [Fact]
        public void JoinIsTheHullAndMeetIsTheOverlap()
        {
            Assert.Equal(Interval.Range(-5, 20), Interval.Range(-5, 5).Join(Interval.Range(10, 20)));
            Assert.True(Interval.Range(-5, 5).Meet(Interval.Range(10, 20)).IsEmpty);
            Assert.Equal(Interval.Range(0, 5), Interval.Range(-5, 5).Meet(Interval.AtLeast(0)));
            Assert.Equal(Interval.AtLeast(-5), Interval.Range(-5, 5).Join(Interval.AtLeast(3)));
        }

        [Fact]
        public void AddAndSubtractAreExactWhenBounded()
        {
            Assert.Equal(Interval.Range(9, 25), Interval.Range(-5, 5).Add(Interval.Range(14, 20)));
            Assert.Equal(Interval.Range(-2, 9), Interval.Range(0, 10).Subtract(Interval.Range(1, 2)));
            Assert.Equal(Interval.AtLeast(1), Interval.AtLeast(0).Add(Interval.Point(1)));
            Assert.Equal(Interval.Range(-5, 5), Interval.Range(-5, 5).Negate());
            Assert.Equal(Interval.Range(-20, -10), Interval.Range(10, 20).Negate());
            Assert.True(Interval.Empty.Add(Interval.Top).IsEmpty);
        }

        [Fact]
        public void OverflowWidensToUnbounded()
        {
            Interval nearMax = Interval.Range(long.MaxValue - 1, long.MaxValue);
            Assert.Equal(Interval.Top, nearMax.Add(Interval.Point(5)));
            Assert.Equal(Interval.Top, Interval.Point(long.MinValue).Negate());
            Assert.Equal(Interval.Top, Interval.Point(long.MaxValue).Multiply(Interval.Point(2)));
            Assert.Equal(Interval.Top, Interval.Point(long.MinValue).Multiply(Interval.Point(-1)));
        }

        [Fact]
        public void MinusOneTimesLongMinValueIsTopInEitherOrderAndItsNeighboursAreExact()
        {
            // -1 * long.MinValue is 2^63, which does not fit in a long (and the check product / b would itself overflow): the one product the guard is for.
            Assert.Equal(Interval.Top, Interval.Point(-1).Multiply(Interval.Point(long.MinValue)));
            Assert.Equal(Interval.Top, Interval.Point(long.MinValue).Multiply(Interval.Point(-1)));
            Assert.Equal(Interval.Point(long.MaxValue), Interval.Point(-1).Multiply(Interval.Point(long.MinValue + 1)));
            Assert.Equal(Interval.Point(long.MinValue), Interval.Point(1).Multiply(Interval.Point(long.MinValue)));
        }

        [Fact]
        public void MultiplyHandlesSignsAndUnboundedEnds()
        {
            Assert.Equal(Interval.Range(-10, 15), Interval.Range(-2, 3).Multiply(Interval.Range(4, 5)));
            Assert.Equal(Interval.Range(-15, 10), Interval.Range(-5, -4).Multiply(Interval.Range(-2, 3)));
            Assert.Equal(Interval.AtLeast(0), Interval.AtLeast(0).Multiply(Interval.AtLeast(2)));
            Assert.Equal(Interval.Point(0), Interval.Top.Multiply(Interval.Point(0)));
            Assert.Equal(Interval.Top, Interval.Top.Multiply(Interval.Range(1, 2)));
            Assert.True(Interval.Empty.Multiply(Interval.Top).IsEmpty);
        }

        [Fact]
        public void ComparisonWithAConstantNarrows()
        {
            Interval x = Interval.Range(0, 10);
            Assert.Equal(Interval.Range(0, 4), x.AssumeLess(5));
            Assert.Equal(Interval.Range(0, 5), x.AssumeLessOrEqual(5));
            Assert.Equal(Interval.Range(6, 10), x.AssumeGreater(5));
            Assert.Equal(Interval.Range(5, 10), x.AssumeGreaterOrEqual(5));
            Assert.Equal(Interval.Point(5), x.AssumeEqual(5));
            Assert.True(x.AssumeEqual(11).IsEmpty);
            Assert.True(x.AssumeLess(0).IsEmpty);
            Assert.True(x.AssumeGreater(10).IsEmpty);
            Assert.Equal(Interval.AtMost(-1), Interval.Top.AssumeLess(0));
            Assert.Equal(Interval.AtLeast(1), Interval.Top.AssumeGreater(0));
        }

        [Fact]
        public void ComparisonNeverOverflowsAtTheEnds()
        {
            Assert.True(Interval.Range(long.MinValue, long.MaxValue).AssumeLess(long.MinValue).IsEmpty);
            Assert.True(Interval.Range(long.MinValue, long.MaxValue).AssumeGreater(long.MaxValue).IsEmpty);
            Assert.Equal(Interval.AtMost(long.MinValue), Interval.Top.AssumeLess(long.MinValue));
            Assert.Equal(Interval.AtLeast(long.MaxValue), Interval.Top.AssumeGreater(long.MaxValue));
            Assert.Equal(Interval.AtMost(long.MaxValue - 1), Interval.Top.AssumeLess(long.MaxValue));
        }

        [Fact]
        public void NotEqualTrimsAnEndOrEmptiesAPoint()
        {
            Interval x = Interval.Range(0, 10);
            Assert.Equal(Interval.Range(1, 10), x.AssumeNotEqual(0));
            Assert.Equal(Interval.Range(0, 9), x.AssumeNotEqual(10));
            Assert.Equal(x, x.AssumeNotEqual(5));
            Assert.True(Interval.Point(3).AssumeNotEqual(3).IsEmpty);
            Assert.Equal(Interval.Top, Interval.Top.AssumeNotEqual(3));
            Assert.Equal(Interval.AtLeast(4), Interval.AtLeast(3).AssumeNotEqual(3));
            Assert.True(Interval.Point(long.MaxValue).AssumeNotEqual(long.MaxValue).IsEmpty);
            Assert.Equal(Interval.AtLeast(long.MaxValue), Interval.AtLeast(long.MaxValue).AssumeNotEqual(long.MaxValue));
        }

        [Fact]
        public void ComparisonWithAnotherIntervalNarrowsBothSides()
        {
            Interval x = Interval.Range(0, 10);
            Interval y = Interval.Range(5, 6);
            Assert.Equal(Interval.Range(0, 5), x.AssumeLess(y));
            Assert.Equal(Interval.Range(0, 6), x.AssumeLessOrEqual(y));
            Assert.Equal(Interval.Range(5, 6), y.AssumeGreater(x));
            Assert.Equal(Interval.Range(5, 6), x.AssumeEqual(y));
            Assert.Equal(Interval.Range(1, 10), x.AssumeGreater(Interval.Range(0, 3)));
            Assert.Equal(Interval.Range(0, 10), x.AssumeGreaterOrEqual(Interval.Range(-4, 3)));
            Assert.True(x.AssumeLess(Interval.Empty).IsEmpty);
        }
    }
}
