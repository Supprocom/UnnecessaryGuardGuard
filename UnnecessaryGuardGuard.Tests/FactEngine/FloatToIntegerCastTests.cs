using System.Globalization;
using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A float converts to an integer by truncation toward zero when the value is in range; the fact says exactly the truncated ends.</summary>
    [Trait("Area", "FloatToIntegerCast")]
    public sealed class FloatToIntegerCastTests
    {
        private static readonly Interval FullInt = Interval.Range(int.MinValue, int.MaxValue);

        [Theory]
        [InlineData("0.0", 0)]
        [InlineData("-0.0", 0)]
        [InlineData("2.7", 2)]
        [InlineData("-2.7", -2)]
        [InlineData("0.9999999", 0)]
        [InlineData("-0.9999999", 0)]
        [InlineData("2147483647.9", int.MaxValue)]
        [InlineData("-2147483648.9", int.MinValue)]
        public void APointFloatGivesTheTruncatedPoint(string literal, int expected)
        {
            var probe = FactProbe.Create("static void M() { double d = " + literal + "; Probe((int)d); }");
            Assert.Equal(Interval.Point(expected), probe.At(0).Range);
            // The run agrees with the fact.
            Assert.Equal(expected, (int)double.Parse(literal, CultureInfo.InvariantCulture));
        }

        [Theory]
        [InlineData("2147483648.0")]
        [InlineData("-2147483649.0")]
        [InlineData("1e300")]
        public void APointFloatOutsideTheTypeKeepsTheWholeRange(string literal)
        {
            var probe = FactProbe.Create("static void M() { double d = " + literal + "; Probe((int)d); }");
            Assert.Equal(FullInt, probe.At(0).Range);
        }

        [Fact]
        public void ARangeGivesTheTruncatedEnds()
        {
            var probe = FactProbe.Create("static void M(double x) { if (x >= -1.5 && x <= 2.5) Probe((int)x); }");
            Assert.Equal(Interval.Range(-1, 2), probe.At(0).Range);
        }

        [Fact]
        public void ARangeAroundZeroTruncatesToZero()
        {
            var probe = FactProbe.Create("static void M(float x) { if (x > -0.9f && x < 0.9f) Probe((int)x); }");
            Assert.Equal(Interval.Point(0), probe.At(0).Range);
        }

        [Fact]
        public void ARangeReachingPastTheTypeKeepsTheWholeRange()
        {
            var probe = FactProbe.Create("static void M(double x) { if (x >= 0 && x < 3e9) Probe((int)x); }");
            Assert.Equal(FullInt, probe.At(0).Range);
        }

        [Fact]
        public void ARangeWithAnOpenEndKeepsTheWholeRange()
        {
            var probe = FactProbe.Create("static void M(double x) { if (x < 10.0) Probe((int)x); }");
            Assert.Equal(FullInt, probe.At(0).Range);
        }

        [Fact]
        public void AFloatThatMayBeNaNKeepsTheWholeRange()
        {
            var probe = FactProbe.Create("static void M(double x) { Probe((int)x); }");
            Assert.Equal(FullInt, probe.At(0).Range);
        }

        [Fact]
        public void AFloatCastToAByteUsesTheByteRange()
        {
            var probe = FactProbe.Create("static void M(double x) { if (x >= 0.0 && x < 256.0) Probe((byte)x); if (x >= 0.0 && x < 300.0) Probe((byte)x); }");
            Assert.Equal(Interval.Range(0, 255), probe.At(0).Range);
            Assert.Equal(Interval.Range(0, 255), probe.At(1).Range);
        }
    }
}
