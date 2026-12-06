using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    internal sealed class FloatClassTests
    {
        [Fact]
        public void DoublesAreClassified()
        {
            Assert.Equal(FloatClass.NaN, FloatClass.Of(double.NaN));
            Assert.Equal(FloatClass.NegativeInfinity, FloatClass.Of(double.NegativeInfinity));
            Assert.Equal(FloatClass.Negative, FloatClass.Of(-double.Epsilon));
            Assert.Equal(FloatClass.Zero, FloatClass.Of(0.0));
            Assert.Equal(FloatClass.Zero, FloatClass.Of(-0.0));
            Assert.Equal(FloatClass.Positive, FloatClass.Of(double.Epsilon));
            Assert.Equal(FloatClass.Positive, FloatClass.Of(double.MaxValue));
            Assert.Equal(FloatClass.PositiveInfinity, FloatClass.Of(double.PositiveInfinity));
        }

        [Fact]
        public void FloatsAreClassified()
        {
            Assert.Equal(FloatClass.NaN, FloatClass.Of(float.NaN));
            Assert.Equal(FloatClass.NegativeInfinity, FloatClass.Of(float.NegativeInfinity));
            Assert.Equal(FloatClass.Negative, FloatClass.Of(-float.Epsilon));
            Assert.Equal(FloatClass.Zero, FloatClass.Of(-0.0f));
            Assert.Equal(FloatClass.Positive, FloatClass.Of(float.Epsilon));
            Assert.Equal(FloatClass.PositiveInfinity, FloatClass.Of(float.PositiveInfinity));
        }

        [Fact]
        public void ConstantsAreTheDocumentedSets()
        {
            Assert.True(FloatClass.Empty.IsEmpty);
            Assert.Equal(FloatClass.NaN.Union(FloatClass.NegativeInfinity).Union(FloatClass.PositiveInfinity), FloatClass.NonFinite);
            Assert.Equal(FloatClass.Negative.Union(FloatClass.Zero).Union(FloatClass.Positive), FloatClass.Finite);
            Assert.Equal(FloatClass.NonFinite.Union(FloatClass.Finite), FloatClass.All);
            Assert.True(FloatClass.NonFinite.Intersect(FloatClass.Finite).IsEmpty);
        }

        [Fact]
        public void ContainsIsTheSubsetTest()
        {
            Assert.True(FloatClass.All.Contains(FloatClass.NonFinite));
            Assert.True(FloatClass.NonFinite.Contains(FloatClass.NaN));
            Assert.False(FloatClass.NonFinite.Contains(FloatClass.Zero));
            Assert.True(FloatClass.Zero.Contains(FloatClass.Empty));
        }

        [Fact]
        public void DisplayTextNamesTheClasses()
        {
            Assert.Equal("{}", FloatClass.Empty.ToString());
            Assert.Equal("any", FloatClass.All.ToString());
            Assert.Equal("{NaN, -inf, +inf}", FloatClass.NonFinite.ToString());
            Assert.Equal("{negative, zero, positive}", FloatClass.Finite.ToString());
        }
    }
}
