using System.Collections.Generic;
using System.Linq;
using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    public sealed class SmallSetTests
    {
        private static readonly long[] OneTwoThree = { 3, 1, 2, 2 };
        private static readonly long[] TwoThreeFour = { 2, 3, 4 };
        private static readonly long[] Expected123 = { 1, 2, 3 };
        private static readonly long[] Expected23 = { 2, 3 };
        private static readonly long[] Expected1234 = { 1, 2, 3, 4 };
        private static readonly long[] Expected2 = { 2 };
        private static readonly long[] Expected9 = { 9 };
        private static readonly long[] Expected13 = { 1, 3 };

        [Fact]
        public void SetsAreSortedAndDistinct()
        {
            SmallSet set = SmallSet.Of(OneTwoThree);
            Assert.Equal(Expected123, set.Values);
            Assert.True(set.Contains(2));
            Assert.False(set.Contains(5));
            Assert.False(set.IsTop);
            Assert.False(set.IsEmpty);
        }

        [Fact]
        public void TopContainsEverythingAndEmptyNothing()
        {
            Assert.True(SmallSet.Top.IsTop);
            Assert.True(SmallSet.Top.Contains(long.MinValue));
            Assert.Null(SmallSet.Top.Values);
            Assert.True(SmallSet.Empty.IsEmpty);
            Assert.False(SmallSet.Empty.Contains(0));
        }

        [Fact]
        public void MoreThanSixtyFourValuesBecomeTop()
        {
            Assert.False(SmallSet.Of(Enumerable.Range(0, UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.SmallSetSize).Select(static i => (long)i)).IsTop);
            Assert.True(SmallSet.Of(Enumerable.Range(0, UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.SmallSetSize + 1).Select(static i => (long)i)).IsTop);
        }

        [Fact]
        public void MeetIsTheIntersection()
        {
            SmallSet a = SmallSet.Of(OneTwoThree);
            SmallSet b = SmallSet.Of(TwoThreeFour);
            Assert.Equal(Expected23, a.Meet(b).Values);
            Assert.True(a.Meet(SmallSet.Top).SameAs(a));
            Assert.True(SmallSet.Top.Meet(a).SameAs(a));
            Assert.True(a.Meet(SmallSet.Empty).IsEmpty);
            Assert.True(SmallSet.Of(1).Meet(SmallSet.Of(2)).IsEmpty);
        }

        [Fact]
        public void JoinIsTheUnionAndTopAbsorbs()
        {
            SmallSet a = SmallSet.Of(OneTwoThree);
            SmallSet b = SmallSet.Of(TwoThreeFour);
            Assert.Equal(Expected1234, a.Join(b).Values);
            Assert.True(a.Join(SmallSet.Top).IsTop);
            Assert.True(a.Join(SmallSet.Empty).SameAs(a));

            IEnumerable<long> low = Enumerable.Range(0, 40).Select(static i => (long)i);
            IEnumerable<long> high = Enumerable.Range(100, 40).Select(static i => (long)i);
            Assert.True(SmallSet.Of(low).Join(SmallSet.Of(high)).IsTop);
        }

        [Fact]
        public void MeetAndJoinObeyTheLatticeLawsOnSamples()
        {
            SmallSet[] samples =
            {
                SmallSet.Top,
                SmallSet.Empty,
                SmallSet.Of(1),
                SmallSet.Of(OneTwoThree),
                SmallSet.Of(TwoThreeFour),
            };

            foreach (SmallSet a in samples)
            {
                Assert.True(a.Meet(a).SameAs(a));
                Assert.True(a.Join(a).SameAs(a));
                Assert.True(a.Meet(SmallSet.Top).SameAs(a));
                Assert.True(a.Join(SmallSet.Empty).SameAs(a));

                foreach (SmallSet b in samples)
                {
                    Assert.True(a.Meet(b).SameAs(b.Meet(a)));
                    Assert.True(a.Join(b).SameAs(b.Join(a)));
                    Assert.True(a.Meet(a.Join(b)).SameAs(a));
                    Assert.True(a.Join(a.Meet(b)).SameAs(a));
                }
            }
        }

        [Fact]
        public void EqualityNarrowsToTheConstantOrEmpties()
        {
            SmallSet set = SmallSet.Of(OneTwoThree);
            Assert.Equal(Expected2, set.AssumeEqual(2).Values);
            Assert.True(set.AssumeEqual(9).IsEmpty);
            Assert.Equal(Expected9, SmallSet.Top.AssumeEqual(9).Values);
        }

        [Fact]
        public void InequalityRemovesTheConstant()
        {
            SmallSet set = SmallSet.Of(OneTwoThree);
            Assert.Equal(Expected13, set.AssumeNotEqual(2).Values);
            Assert.True(set.AssumeNotEqual(9).SameAs(set));
            Assert.True(SmallSet.Of(4).AssumeNotEqual(4).IsEmpty);
            Assert.True(SmallSet.Top.AssumeNotEqual(4).IsTop);
        }

        [Fact]
        public void DisplayTextListsTheValues()
        {
            Assert.Equal("{1, 2, 3}", SmallSet.Of(OneTwoThree).ToString());
            Assert.Equal("any", SmallSet.Top.ToString());
        }
    }
}
