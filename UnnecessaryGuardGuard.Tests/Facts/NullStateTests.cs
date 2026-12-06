using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    internal sealed class NullStateTests
    {
        private static readonly NullState[] All =
        {
            NullState.Empty,
            NullState.Null,
            NullState.NotNull,
            NullState.Either,
        };

        [Fact]
        public void NullMeetNotNullIsExplicitlyEmpty()
        {
            Assert.Equal(NullState.Empty, NullState.Null.Meet(NullState.NotNull));
            Assert.True(NullState.Null.Meet(NullState.NotNull).IsEmpty());
            Assert.False(NullState.Either.IsEmpty());
        }

        [Fact]
        public void MeetAndJoinObeyTheLatticeLaws()
        {
            foreach (NullState a in All)
            {
                Assert.Equal(a, a.Meet(a));
                Assert.Equal(a, a.Join(a));
                Assert.Equal(a, a.Meet(NullState.Either));
                Assert.Equal(a, a.Join(NullState.Empty));
                Assert.Equal(NullState.Empty, a.Meet(NullState.Empty));

                foreach (NullState b in All)
                {
                    Assert.Equal(a.Meet(b), b.Meet(a));
                    Assert.Equal(a.Join(b), b.Join(a));
                    Assert.Equal(a, a.Meet(a.Join(b)));
                    Assert.Equal(a, a.Join(a.Meet(b)));
                }
            }
        }

        [Fact]
        public void JoinOfNullAndNotNullIsEither()
        {
            Assert.Equal(NullState.Either, NullState.Null.Join(NullState.NotNull));
            Assert.Equal(NullState.Null, NullState.Either.Meet(NullState.Null));
        }
    }
}
