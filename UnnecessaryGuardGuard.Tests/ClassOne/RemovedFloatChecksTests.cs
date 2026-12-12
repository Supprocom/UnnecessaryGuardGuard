using System;
using System.Collections.Generic;
using System.Globalization;
using UnnecessaryGuardGuard.Facts;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// The NaN and infinity checks that ca5db79 removed from FloatInterval.Step(double) and Step(float): no input reaches them,
    /// because Bound sends NaN and every infinity back before Step, and a finite double cast to float is never NaN. These feed
    /// NaN-producing and overflowing ends through every operation and check that no end of a result is NaN.
    /// </summary>
    [Trait("Area", "FloatAndAssertions")]
    public sealed class RemovedFloatChecksTests
    {
        private static readonly double[] Ends =
        {
            double.NegativeInfinity, -1e300, -3.5e38, -1.1, 0, 1.1, 3.5e38, 1e300, double.PositiveInfinity,
        };

        private readonly ITestOutputHelper _output;

        public RemovedFloatChecksTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void NoOperationOnNonFiniteOrOverflowingEndsGivesANaNEnd(bool isFloat)
        {
            var results = new List<(string Name, FloatInterval Value)>();
            foreach (var x in Ends)
            {
                results.Add(("ToSingle(" + x.ToString("R", CultureInfo.InvariantCulture) + ")", FloatInterval.Point(x).ToSingle()));
                results.Add(("Sqrt(" + x.ToString("R", CultureInfo.InvariantCulture) + ")", FloatInterval.Sqrt(FloatInterval.Point(x), isFloat)));
                foreach (var y in Ends)
                {
                    var a = FloatInterval.Point(x);
                    var b = FloatInterval.Point(y);
                    var range = FloatInterval.Range(Math.Min(x, y), Math.Max(x, y));
                    var pair = x.ToString("R", CultureInfo.InvariantCulture) + "," + y.ToString("R", CultureInfo.InvariantCulture);
                    results.Add(("Add(" + pair + ")", FloatInterval.Add(a, b, isFloat)));
                    results.Add(("Subtract(" + pair + ")", FloatInterval.Subtract(a, b, isFloat)));
                    results.Add(("Multiply(" + pair + ")", FloatInterval.Multiply(a, b, isFloat)));
                    results.Add(("Divide(" + pair + ")", FloatInterval.Divide(a, b, isFloat)));
                    results.Add(("MultiplyRange(" + pair + ")", FloatInterval.Multiply(range, b, isFloat)));
                }
            }

            foreach (var (name, value) in results)
            {
                if (value.IsEmpty)
                {
                    continue;
                }

                Assert.False(double.IsNaN(value.Lo) || double.IsNaN(value.Hi), name + " (isFloat: " + isFloat + ") gave " + value);
                Assert.True(value.Lo <= value.Hi, name + " (isFloat: " + isFloat + ") gave " + value);
            }

            _output.WriteLine("operations checked: " + results.Count.ToString(CultureInfo.InvariantCulture) + " (isFloat: " + isFloat + ")");
        }

        [Fact]
        public void ADoubleOverflowingAFloatEndRoundsToTheFloatEdgeAndInfinityNotToNaN()
        {
            var result = FloatInterval.Range(1e300, 1e300).ToSingle();
            _output.WriteLine("ToSingle([1e300, 1e300]) = " + result);
            Assert.Equal(float.MaxValue, result.Lo);
            Assert.Equal(double.PositiveInfinity, result.Hi);

            var negative = FloatInterval.Range(-1e300, -1e300).ToSingle();
            _output.WriteLine("ToSingle([-1e300, -1e300]) = " + negative);
            Assert.Equal(double.NegativeInfinity, negative.Lo);
            Assert.Equal(-(double)float.MaxValue, negative.Hi);
        }

        [Fact]
        public void InfinityPlusMinusInfinityGivesTheWholeRangeNotNaN()
        {
            var result = FloatInterval.Add(FloatInterval.Point(double.PositiveInfinity), FloatInterval.Point(double.NegativeInfinity), single: false);
            _output.WriteLine("Add(+inf, -inf) = " + result);
            Assert.True(result.IsTop);
        }
    }
}
