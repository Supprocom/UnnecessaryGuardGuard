using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A literal const is a Class 7 site at its declaration when some use of it bounds or decides something (Overwatch 20 Dec, L1a).</summary>
    public sealed class ConstDeclarationSiteTests
    {
        private static async Task<(int Warnings, int Infos)> CountAsync(string members)
        {
            var diagnostics = (await RunAsync(members).ConfigureAwait(true)).Where(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).ToList();
            return (diagnostics.Count(d => d.Severity == DiagnosticSeverity.Warning), diagnostics.Count(d => d.Severity == DiagnosticSeverity.Info));
        }

        [Fact]
        public async Task ABoundingUseFiveCallsDeepMakesTheConstASiteAsync()
        {
            var counts = await CountAsync("""
                private const int Cap = 4096;
                private static byte[] Step1(int n) => Step2(n);
                private static byte[] Step2(int n) => Step3(n);
                private static byte[] Step4(int n) => Step5(n);
                private static byte[] Step3(int n) => Step4(n);
                private static byte[] Step5(int n) => new byte[n];
                public byte[] M() => Step1(Cap);
                """).ConfigureAwait(true);
            Assert.Equal((1, 0), counts);
        }

        [Fact]
        public async Task AConstUsedAsALoopStepOrAScaleFactorIsASiteAsync()
        {
            var counts = await CountAsync("""
                private const int Step = 8;
                private const int Divisor = 4;
                public int M(int total)
                {
                    var n = 0;
                    for (var i = 0; i < total; i += Step) { n++; }
                    var scale = total;
                    while (scale > n) { scale /= Divisor; n++; }
                    return n;
                }
                """).ConfigureAwait(true);
            Assert.Equal((2, 0), counts);
        }

        [Fact]
        public async Task ACycleOfCallsThatBoundsNothingIsNoSiteAsync()
        {
            var counts = await CountAsync("""
                private const int Cap = 4096;
                private static int A(int n) => B(n);
                private static int B(int n) => A(n);
                public int M() => A(Cap);
                """).ConfigureAwait(true);
            Assert.Equal((0, 0), counts);
        }

        [Fact]
        public async Task AConstStoredToAPublicFieldNobodyReadsIsASiteAsync()
        {
            var counts = await CountAsync("""
                private const int Cap = 4096;
                public static int Escaped;
                public void M() { Escaped = Cap; }
                """).ConfigureAwait(true);
            Assert.Equal((1, 0), counts);
        }

        [Fact]
        public async Task AConstStoredToAPrivateFieldThatIsOnlyComparedForIdentityIsNoFindingAsync()
        {
            var counts = await CountAsync("""
                private const int Cap = 4096;
                private static int tag;
                public bool M() { tag = Cap; return tag == Cap; }
                """).ConfigureAwait(true);
            Assert.Equal((0, 0), counts);
        }

        [Fact]
        public async Task AConstStoredToAPrivateFieldWithANonIdentityReadIsASiteAsync()
        {
            var counts = await CountAsync("""
                private const int Cap = 4096;
                private static int held;
                public int M() { held = Cap; return held + 1; }
                """).ConfigureAwait(true);
            Assert.Equal((1, 0), counts);
        }

        [Fact]
        public async Task AConstPassedOnlyToAnOpaqueExternalCalleeIsNoSiteAsync()
        {
            var counts = await CountAsync("""
                private const int Cap = 4096;
                public int M() { return Math.Abs(Cap); }
                """).ConfigureAwait(true);
            Assert.Equal((0, 0), counts);
        }

        [Fact]
        public async Task AConstStoredToAPublicFieldThatTheAnalysedCodeReadsAsABoundIsASiteAsync()
        {
            var counts = await CountAsync("""
                private const int Cap = 4096;
                public static int Held;
                public void M(int n) { Held = Cap; if (n > Held) { } }
                """).ConfigureAwait(true);
            Assert.Equal((1, 0), counts);
        }

        [Fact]
        public async Task AConstUsedOnlyAsAFormulaOperandOrHashedIsNoSiteAsync()
        {
            var counts = await CountAsync("""
                private const double Z = 1.959963984540054;
                private const int Seed = 150000;
                public double M(double x) { var z2 = Z * Z; return x * z2; }
                public string H() => string.Join(",", Seed.ToString(System.Globalization.CultureInfo.InvariantCulture), 1);
                public object B() => (object)Seed;
                """).ConfigureAwait(true);
            Assert.Equal((0, 0), counts);
        }
    }
}
