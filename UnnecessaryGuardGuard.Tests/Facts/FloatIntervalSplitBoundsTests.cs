using System;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Tests.Soundness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Facts
{
    /// <summary>
    /// The operand and product bounds of the exact-product test (a Dekker split) come from double.MaxValue, the split factor 2^27 + 1 and the
    /// smallest normal double. Each is tested on both sides: the largest operand accepted keeps every split product finite and the next double
    /// up does not; below the smallest product the answer is refused.
    /// </summary>
    public sealed class FloatIntervalSplitBoundsTests
    {
        private const double SplitFactor = 134217729.0;

        private static bool SplitProductsAreFinite(double x)
        {
            var c = SplitFactor * x;
            var high = c - (c - x);
            var low = x - high;
            return double.IsFinite(c) && double.IsFinite(high * high) && double.IsFinite(high * low) && double.IsFinite(low * low) && double.IsFinite(x * x);
        }

        [Fact]
        public void TheLargestAcceptedOperandKeepsEverySplitProductFiniteAndTheNextDoubleDoesNot()
        {
            var largest = FloatInterval.LargestSplitOperand;

            Assert.True(SplitProductsAreFinite(largest));
            Assert.False(SplitProductsAreFinite(Math.BitIncrement(largest)));
            Assert.True(FloatInterval.ExactProduct(largest, 1.0, largest));
            Assert.False(FloatInterval.ExactProduct(Math.BitIncrement(largest), 1.0, Math.BitIncrement(largest)));
        }

        [Fact]
        public void TheOperandBoundIsAtMostTheSquareRootOfMaxValueAndNotBelowItsPredecessorsByMoreThanTheSplitRounding()
        {
            var root = Math.Sqrt(double.MaxValue);

            Assert.True(FloatInterval.LargestSplitOperand <= root);
            Assert.True(FloatInterval.LargestSplitOperand >= root * 0.999999);
        }

        [Fact]
        public void TheBoundFoundByHalvingIsTheOneSteppingDownFromTheSquareRootFinds()
        {
            var stepped = Math.Sqrt(double.MaxValue);
            while (!SplitProductsAreFinite(stepped))
            {
                stepped = Math.BitDecrement(stepped);
            }

            Assert.Equal(stepped, FloatInterval.LargestSplitOperand);
        }

        [Fact]
        public void TheSmallestExactProductIsTheSmallestNormalOverTheSquareOfTheUnitInTheLastPlace()
        {
            var ulp = Math.BitIncrement(1.0) - 1.0;
            var smallestNormal = double.Epsilon / ulp;

            Assert.Equal(smallestNormal / (ulp * ulp), FloatInterval.SmallestExactProduct);
            Assert.False(FloatInterval.ExactProduct(1.0, Math.BitDecrement(FloatInterval.SmallestExactProduct), Math.BitDecrement(FloatInterval.SmallestExactProduct)));
        }

        [Fact]
        public void TheAnswerAgreesWithTheFusedMultiplyAddWithinTheBounds()
        {
            var random = new SoundnessRandom(20261219UL);
            var checkedCount = 0;
            for (var i = 0; i < 20000; i++)
            {
                var a = Math.ScaleB(random.NextUnit() + 0.5, random.Next(800) - 300);
                var b = Math.ScaleB(random.NextUnit() + 0.5, random.Next(800) - 300);
                var product = a * b;
                if (double.IsInfinity(product) || Math.Abs(product) < FloatInterval.SmallestExactProduct || a > FloatInterval.LargestSplitOperand || b > FloatInterval.LargestSplitOperand)
                {
                    continue;
                }

                var exact = Math.FusedMultiplyAdd(a, b, -product) == 0;
                Assert.Equal(exact, FloatInterval.ExactProduct(a, b, product));
                checkedCount++;
            }

            Assert.True(checkedCount > 5000, "checked " + checkedCount);
        }
    }
}
