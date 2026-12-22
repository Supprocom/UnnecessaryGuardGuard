using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// No pairs means at most one element, and spans every call cuts to one length have one length, so the pair loops below a
    /// guard on the pair count do nothing. Each twin breaks one of the two facts by one detail.
    /// </summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class PairCountTests
    {
        private static string Method(string pairs, string secondLength) =>
            $$"""
            public float Run(System.ReadOnlySpan<float> x, System.ReadOnlySpan<float> y, int width) =>
                Core(x.Slice(0, width), y.Slice(0, {{secondLength}}));
            private static float Core(System.ReadOnlySpan<float> a, System.ReadOnlySpan<float> b)
            {
                var pairs = {{pairs}};
                if (pairs == 0) return float.NaN;
                var found = 0;
                for (var i = 0; i < a.Length; i++)
                {
                    var first = b[i];
                    for (var j = i + 1; j < a.Length; j++)
                        if (a[j] != first) found++;
                }
                if (found == 0) return float.NaN;
                return found;
            }
            """;

        private const string Checked = "checked((int)((long)a.Length * (a.Length - 1L) / 2L))";

        [Theory]
        [InlineData(Checked, "width", true)]
        [InlineData(Checked, "width - 1", false)]
        [InlineData("unchecked(a.Length * (a.Length - 1) / 2)", "width", false)]
        [InlineData("checked((int)((long)a.Length * (a.Length - 2L) / 3L))", "width", false)]
        [InlineData("checked((int)((float)a.Length * (a.Length - 1f) / 2f))", "width", false)]
        public async Task TheGuardOnNoPairsIsReportedOnlyWhereBothFactsHoldAsync(string pairs, string secondLength, bool reported)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Method(pairs, secondLength))).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG1002"));
        }

        // The body of Core, for callers and declarations written around it.
        private static string Body()
        {
            string method = Method(Checked, "width");
            return method.Substring(method.IndexOf('{', System.StringComparison.Ordinal));
        }

        private const string Signature = "float Core(System.ReadOnlySpan<float> a, System.ReadOnlySpan<float> b)";

        private const string Spans = "System.ReadOnlySpan<float> x, System.ReadOnlySpan<float> y";

        public static TheoryData<string> CallersThatNeedTheCheck() => new()
        {
            // Run cuts both alike, but Other, through the interface, can pass one element and an empty b: without the check b[0] is read.
            "internal interface I { " + Signature + "; } internal sealed class Impl : I { public " + Signature + "\n" + Body() + " }\n"
                + "public float Run(" + Spans + ", int width) => new Impl().Core(x.Slice(0, width), y.Slice(0, width));\n"
                + "public float Other(" + Spans + ") => ((I)new Impl()).Core(x, y);",

            // The call on a B runs D's override for a D, and can pass one element and an empty b.
            "internal class A { internal virtual " + Signature + " => 0; } internal class B : A { internal override " + Signature + " => 1; }\n"
                + "internal sealed class D : B { internal override " + Signature + "\n" + Body() + " }\n"
                + "public float Run(" + Spans + ", int width) => new D().Core(x.Slice(0, width), y.Slice(0, width));\n"
                + "public float Other(" + Spans + ") { B d = new D(); return d.Core(x, y); }",

            // Next writes width between the two cuts, so a can have one element and b none.
            "internal static class K\n{\n"
                + "public static float Run(" + Spans + ", int width) => Core(x.Slice(0, width), y.Slice(Next(ref width), width));\n"
                + "private static int Next(ref int width) { width = 0; return 0; }\n"
                + "private static " + Signature + "\n" + Body() + "\n}",

            // Impl has no interface of its own; D gives its Core to I, and the call through I can pass one element and an empty b.
            "internal interface I { " + Signature + "; } internal class Impl { public " + Signature + "\n" + Body() + " }\n"
                + "internal sealed class D : Impl, I { }\n"
                + "public float Run(" + Spans + ", int width) => new Impl().Core(x.Slice(0, width), y.Slice(0, width));\n"
                + "public float Other(" + Spans + ") => ((I)new D()).Core(x, y);",

            // m is another name for width, handed back by Same: the second cut is given none.
            "public float Run(" + Spans + ", int width) { ref int m = ref Same(ref width); return Core(x.Slice(0, width), y.Slice(m = 0, width)); }\n"
                + "private static ref int Same(ref int value) => ref value;\n"
                + "private static " + Signature + "\n" + Body(),
        };

        [Theory]
        [MemberData(nameof(CallersThatNeedTheCheck))]
        public async Task ACallThatMakesTheCheckMatterKeepsItAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1002");
        }

        // A ref local is another name for the parameter: writing through it changes the parameter's length.
        [Fact]
        public async Task AParameterTakenByReferenceHasNoLengthFromItsCallersAsync()
        {
            string method = Method(Checked, "width").Replace(
                "var found = 0;",
                "ref System.ReadOnlySpan<float> alias = ref b; alias = alias.Slice(1); var found = 0;",
                System.StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(method)).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1002");
        }

        // The method is the same text both times and only its caller differs: a solve kept from the first must not answer the second.
        [Fact]
        public async Task TheSameMethodWithAnotherCallerIsSolvedForThatCallerAsync()
        {
            var equal = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Method(Checked, "width"))).ConfigureAwait(true);
            var unequal = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Method(Checked, "width - 1"))).ConfigureAwait(true);
            Assert.Contains(equal, d => d.Id is "UGG1002");
            Assert.DoesNotContain(unequal, d => d.Id is "UGG1002");
        }
    }
}
