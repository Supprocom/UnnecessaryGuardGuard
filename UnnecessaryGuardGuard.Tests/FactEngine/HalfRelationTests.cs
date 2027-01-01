using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Tests.CrossMethod;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>k = Min(x, n - x) leaves k + k &lt;= n, and so n - k is at least k (as arithmetic, with nothing wrapped).</summary>
    [Trait("Area", "HalfRelation")]
    public sealed class HalfRelationTests
    {
        [Fact]
        public void TheDifferenceIsAtLeastTheSmallerPart()
        {
            var probe = FactProbe.Create("static void M(int k, long n) { if (k < 0 || k > n) return; k = (int)Math.Min(k, n - k); if (k >= 600) Probe(n - k); }");
            Assert.True(probe.At(0).Range.Lo >= 600, probe.At(0).Range.ToString());
        }

        [Fact]
        public void TheDifferencePlusACounterBelowTheSmallerPartDoesNotOverflow()
        {
            var probe = FactProbe.Create("static void M(int k, long n) { if (k < 0 || k > n) return; k = (int)Math.Min(k, n - k); if (k < 1 || k >= 600) return; for (var i = 1; i <= k; i++) { Probe(n - k + i); Probe(i + (n - k)); } }");
            Assert.True(probe.At(0).Range.Lo >= 2, probe.At(0).Range.ToString());
            Assert.True(probe.At(1).Range.Lo >= 2, probe.At(1).Range.ToString());
        }

        [Fact]
        public void TheDifferencePlusAValueNotBelowTheSmallerPartIsNotRaised()
        {
            var probe = FactProbe.Create("static void M(int k, int j, long n) { if (k < 0 || k > n || j < 1) return; k = (int)Math.Min(k, n - k); if (k >= 1) Probe(n - k + j); }");
            Assert.True(probe.At(0).Range.Lo is not { } low || low < 2, probe.At(0).Range.ToString());
        }

        [Fact]
        public void TheOtherOrderOfTheArgumentsGivesTheSame()
        {
            var probe = FactProbe.Create("static void M(int k, long n) { if (k < 0 || k > n) return; k = (int)Math.Min(n - k, k); if (k >= 600) Probe(n - k); }");
            Assert.True(probe.At(0).Range.Lo >= 600, probe.At(0).Range.ToString());
        }

        [Fact]
        public void ANegativeStartLeavesNoRelationBecauseTheDifferenceCanWrap()
        {
            var probe = FactProbe.Create("static void M(int k, long n) { k = (int)Math.Min(k, n - k); if (k >= 600) Probe(n - k); }");
            Assert.True(probe.At(0).Range.Lo is not { } low || low < 600, probe.At(0).Range.ToString());
        }

        [Fact]
        public void AWriteToTheTotalEndsTheRelation()
        {
            var probe = FactProbe.Create("static void M(int k, long n) { if (k < 0 || k > n) return; k = (int)Math.Min(k, n - k); n = n - 1000; if (k >= 600) Probe(n - k); }");
            Assert.True(probe.At(0).Range.Lo is not { } low || low < 600, probe.At(0).Range.ToString());
        }

        [Fact]
        public void AFloatMinOfTheValueAndTheDifferenceLeavesNoRelation()
        {
            // A single-precision Min(float, float): n - k rounds to a float above 2^24, so k + k <= n does not follow (k = 16777219, n = 33554438 gives k' = 16777220).
            var probe = FactProbe.Create("static void M(int k, long n) { if (k < 0 || k > n) return; k = (int)MathF.Min(k, n - k); if (k >= 600) Probe(n - k); }");
            Assert.True(probe.At(0).Range.Lo is not { } low || low < 600, probe.At(0).Range.ToString());
        }

        // A pick is read from the body of the method called, which takes the facts across methods.
        private const string LeastOfThree = "static long Least(long a, long b, long c) => a < b ? (a < c ? a : c) : (b < c ? b : c); ";

        [Fact]
        public void APickAmongThreeValuesThatAreAllWithinTheTotalKeepsTheBound()
        {
            var probe = CrossProbe.Create(LeastOfThree + "static void M(int k, long n) { if (k < 0 || k > n) return; k = (int)Least(k, n - k, n); if (k < 1 || k >= 600) return; for (var i = 1; i <= k; i++) { Probe(n - k + i); } }");
            Assert.True(probe.At("M", 0).Range.Lo >= 1, probe.At("M", 0).Range.ToString());
        }

        [Fact]
        public void APickAmongThreeValuesOneOfWhichIsNotWithinTheTotalKeepsNoBound()
        {
            var probe = CrossProbe.Create(LeastOfThree + "static void M(int k, long m, long n) { if (k < 0 || k > n) return; k = (int)Least(k, n - k, m); if (k < 1 || k >= 600) return; for (var i = 1; i <= k; i++) { Probe(n - k + i); } }");
            Assert.True(probe.At("M", 0).Range.Lo is not { } low || low < 1, probe.At("M", 0).Range.ToString());
        }

        [Fact]
        public void ADifferenceOfOtherValuesIsNotRaised()
        {
            var probe = FactProbe.Create("static void M(int k, int j, long n) { if (k < 0 || k > n) return; k = (int)Math.Min(k, n - k); if (j >= 600) Probe(n - j); }");
            Assert.True(probe.At(0).Range.Lo is not { } low || low < 600, probe.At(0).Range.ToString());
        }
    }
}
