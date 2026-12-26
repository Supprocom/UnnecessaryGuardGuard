using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Tests.CrossMethod;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    public sealed class ContractFactTests
    {
        [Fact]
        public void FiniteParameterIsAFactInsideTheMethod()
        {
            var probe = CrossProbe.Create("static void M([Finite] float x) { Probe(x); }", after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.Finite, probe.At("M", 0).Floats);
        }

        [Fact]
        public void InRangeParameterGivesItsIntervalAndFloatClasses()
        {
            var probe = CrossProbe.Create("static void M([InRange(2, 9)] int n, [InRange(0, 1)] float f) { Probe(n); Probe(f); }", after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(Interval.Range(2, 9), probe.At("M", 0).Range);
            var fact = probe.At("M", 1);
            Assert.Equal(FloatClass.Zero.Union(FloatClass.Positive), fact.Floats);
            Assert.Equal(new FloatInterval(0, 1), fact.FloatRange);
        }

        [Fact]
        public void InRangeBetweenNineEighteenAndTwoToTheSixtyThreeNowBoundsALong()
        {
            // The ends are compared with long's own limits (2^63 and -2^63); the old literals 9.0e18 and -9.0e18 left these ranges unbounded.
            var probe = CrossProbe.Create("static void M([InRange(-9.1e18, 9.1e18)] long n) { Probe(n); }", after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(Interval.Range((long)-9.1e18, (long)9.1e18), probe.At("M", 0).Range);
        }

        [Fact]
        public void NotEmptyParameterGivesALengthOfAtLeastOne()
        {
            var probe = CrossProbe.Create("static void M([NotEmpty] string s, [NotEmpty] int[] a) { Probe(s); Probe(a); }", after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(Interval.AtLeast(1), probe.At("M", 0).Length);
            Assert.Equal(Interval.AtLeast(1), probe.At("M", 1).Length);
        }

        [Fact]
        public void FiniteArrayParameterGivesFiniteElements()
        {
            var probe = CrossProbe.Create("static void M([Finite] float[] v, int i) { Probe(v[i]); }", after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.Finite, probe.At("M", 0).Floats);
        }

        [Fact]
        public void ParameterOfAPublicMemberGivesNoFactInsideWhileInternalDoes()
        {
            const string Members = "public static void M([Finite] float x) { Probe(x); } internal static void N([Finite] float x) { Probe(x); }";
            var packable = CrossProbe.Create(Members, isPackable: true, after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.All, packable.At("M", 0).Floats);
            Assert.Equal(FloatClass.Finite, packable.At("N", 0).Floats);
            var ordinary = CrossProbe.Create(Members, isPackable: false, after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.All, ordinary.At("M", 0).Floats);
            Assert.Equal(FloatClass.Finite, ordinary.At("N", 0).Floats);
        }

        [Fact]
        public void FieldAndPropertyContractsAreFactsForEveryReader()
        {
            var probe = CrossProbe.Create(
                "[Finite] float _f; [InRange(1, 4)] public int P { get; set; } = 1; float M(C other) { Probe(_f); Probe(other.P); Probe(P); return 0f; }",
                after: Attributes,
                usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.Finite, probe.At("M", 0).Floats);
            Assert.Equal(Interval.Range(1, 4), probe.At("M", 1).Range);
            Assert.Equal(Interval.Range(1, 4), probe.At("M", 2).Range);
        }

        [Fact]
        public void ReturnContractIsAFactForTheCaller()
        {
            var probe = CrossProbe.Create("[return: Finite] static float F(float x) => x; static void M(float y) { Probe(F(y)); }", after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.Finite, probe.At("M", 0).Floats);
        }

        [Fact]
        public void PropagatingCallWithANonFiniteArgumentIsNonFinite()
        {
            var probe = CrossProbe.Create(
                "[System.Runtime.InteropServices.DllImport(\"native\")] static extern float Ext([PropagatesNonFinite] float v); static void M(float x) { if (float.IsFinite(x)) return; Probe(Ext(x)); Probe(Ext(1f)); }",
                after: Attributes,
                usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.NonFinite, probe.At("M", 0).Floats);
            Assert.Equal(FloatClass.All, probe.At("M", 1).Floats);
        }

        [Fact]
        public void NonFiniteTimesAPositiveConstantIsNonFinite()
        {
            var probe = CrossProbe.Create("static void M(float p) { if (float.IsFinite(p)) return; Probe(p * 2f); }");
            Assert.Equal(FloatClass.NonFinite, probe.At("M", 0).Floats);
        }

        private const string Usings = "using UnnecessaryGuardGuard;\n";

        [Fact]
        public void FieldArrayElementsDieAfterACallThatReceivesTheArray()
        {
            var probe = CrossProbe.Create(
                "[Finite] double[] _xs = new double[2]; static void Fill(double[] z) { } void M(int i) { Probe(_xs[i]); Fill(_xs); Probe(_xs[i]); }",
                after: Attributes,
                usings: Usings);
            Assert.Equal(FloatClass.Finite, probe.At("M", 0).Floats);
            Assert.Equal(FloatClass.All, probe.At("M", 1).Floats);
        }

        [Fact]
        public void ParameterArrayElementsSurviveACallWhoseParameterHasTheSameContract()
        {
            var probe = CrossProbe.Create(
                "static void Keep([Finite] double[] z) { } static void M([Finite] double[] v, int i) { Keep(v); Probe(v[i]); }",
                after: Attributes,
                usings: Usings);
            Assert.Equal(FloatClass.Finite, probe.At("M", 0).Floats);
        }

        [Fact]
        public void FieldArrayElementsDieAfterAnyCallAtAll()
        {
            var probe = CrossProbe.Create(
                "[Finite] double[] _xs = new double[2]; static void Other() { } void M(int i) { Probe(_xs[i]); Other(); Probe(_xs[i]); }",
                after: Attributes,
                usings: Usings);
            Assert.Equal(FloatClass.Finite, probe.At("M", 0).Floats);
            Assert.Equal(FloatClass.All, probe.At("M", 1).Floats);
        }

        [Fact]
        public void ParameterArrayElementsDieAfterACallAnAliasOrAReceiver()
        {
            var probe = CrossProbe.Create(
                "static void Fill(double[] z) { } static void A([Finite] double[] v, int i) { Fill(v); Probe(v[i]); } static void B([Finite] double[] v, int i) { var b = v; Probe(v[i]); } static void D([Finite] double[] v, int i) { Probe(v[i]); Probe(v.Length); }",
                after: Attributes,
                usings: Usings);
            Assert.Equal(FloatClass.All, probe.At("A", 0).Floats);
            Assert.Equal(FloatClass.All, probe.At("B", 0).Floats);
            Assert.Equal(FloatClass.Finite, probe.At("D", 0).Floats);
        }

        [Fact]
        public void AWriteBeforeACallWithTheSameContractIsForgottenButTheContractStays()
        {
            var probe = CrossProbe.Create(
                "static void Keep([Finite] double[] z) { } static void M([Finite] double[] v, int i) { v[i] = 0.5; Keep(v); Probe(v[i]); }",
                after: Attributes,
                usings: Usings);
            var fact = probe.At("M", 0);
            Assert.Equal(FloatClass.Finite, fact.Floats);
            Assert.NotEqual(new FloatInterval(0.5, 0.5), fact.FloatRange);
        }

        [Fact]
        public void AFloatRangeFollowsDivisionAndTheTestsOnTheValue()
        {
            var probe = CrossProbe.Create("static void M(float x) { if (x < 0f || x > 1f) return; Probe(x); Probe(x / 2f); }");
            Assert.Equal(new FloatInterval(0, 1), probe.At("M", 0).FloatRange);
            Assert.Equal(new FloatInterval(0, 0.5), probe.At("M", 1).FloatRange);
        }

        [Fact]
        public void AnInexactResultIsRoundedOutwardAnExactOneIsNot()
        {
            var probe = CrossProbe.Create(
                "static void M([InRange(0, 1)] double x) { Probe(x * 0.5); Probe(x / 3.0); Probe(x + 0.1); }",
                after: Attributes,
                usings: Usings);
            Assert.Equal(new FloatInterval(0, 0.5), probe.At("M", 0).FloatRange);
            var third = probe.At("M", 1).FloatRange;
            Assert.True(third.Lo <= 0 && third.Hi > 1.0 / 3.0 && third.Hi < 0.3334);
            var shifted = probe.At("M", 2).FloatRange;
            Assert.True(shifted.Lo <= 0.1 && shifted.Lo > 0.0999 && shifted.Hi >= 1.1 && shifted.Hi < 1.1001);
        }

        [Fact]
        public void AbsMinMaxAndSqrtGiveRanges()
        {
            var probe = CrossProbe.Create(
                "static void M([InRange(-2, 1)] double x, [InRange(4, 9)] double y) { Probe(Math.Abs(x)); Probe(Math.Min(x, y)); Probe(Math.Max(x, y)); Probe(Math.Sqrt(y)); Probe(-x); Probe(x - y); Probe(x * y); }",
                after: Attributes,
                usings: Usings);
            Assert.Equal(new FloatInterval(0, 2), probe.At("M", 0).FloatRange);
            Assert.Equal(new FloatInterval(-2, 1), probe.At("M", 1).FloatRange);
            Assert.Equal(new FloatInterval(4, 9), probe.At("M", 2).FloatRange);
            Assert.Equal(new FloatInterval(2, 3), probe.At("M", 3).FloatRange);
            Assert.Equal(new FloatInterval(-1, 2), probe.At("M", 4).FloatRange);
            Assert.Equal(new FloatInterval(-11, -3), probe.At("M", 5).FloatRange);
            Assert.Equal(new FloatInterval(-18, 9), probe.At("M", 6).FloatRange);
        }
    }
}
