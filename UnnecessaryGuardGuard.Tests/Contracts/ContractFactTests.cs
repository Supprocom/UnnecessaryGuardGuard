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
            Assert.Equal(Interval.Range(0, 1), fact.Range);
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
        public void ParameterOfAPublicMemberOfAPackableProjectGivesNoFactInside()
        {
            const string Members = "public static void M([Finite] float x) { Probe(x); } static void N([Finite] float x) { Probe(x); }";
            var packable = CrossProbe.Create(Members, isPackable: true, after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.All, packable.At("M", 0).Floats);
            Assert.Equal(FloatClass.Finite, packable.At("N", 0).Floats);
            var ordinary = CrossProbe.Create(Members, isPackable: false, after: Attributes, usings: "using UnnecessaryGuardGuard;\n");
            Assert.Equal(FloatClass.Finite, ordinary.At("M", 0).Floats);
        }

        [Fact]
        public void FieldAndPropertyContractsAreFactsForEveryReader()
        {
            var probe = CrossProbe.Create(
                "[Finite] float _f; [InRange(1, 4)] public int P { get; set; } float M(C other) { Probe(_f); Probe(other.P); Probe(P); return 0f; }",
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
    }
}
