using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Measurement (asserts only that the run works): what <c>ugg_limit_input_depth</c> 0, 3 and 4 give on a fixture whose skips reach
    /// their input only through a chain of locals. The three lists are printed with the sites' kind, rule and status.
    /// </summary>
    [Trait("Area", "CapAudit")]
    public sealed class InputDepthMeasureTests
    {
        private const string Fixture = """
            using System;
            public class C
            {
                public void Long(string s)
                {
                    var a = s; var b = a; var c = b; var d = c; var e = d;
                    if (e == null) return;
                    Console.WriteLine(e);
                }

                public void Short(string s)
                {
                    var a = s;
                    if (a == null) return;
                    Console.WriteLine(a);
                }

                public void Direct(string s)
                {
                    if (s == null) return;
                    Console.WriteLine(s);
                }

                public void Chain3(string s)
                {
                    var a = s; var b = a; var c = b;
                    if (c == null) return;
                    Console.WriteLine(c);
                }
            }
            """;

        private static async Task<string[]> SitesAtAsync(int inputDepth)
        {
            var seen = new ConcurrentQueue<NarrowingSite>();
            var analyzer = new UggAnalyzer(seen.Enqueue, AnalysisLimits.Defaults with { InputDepth = inputDepth });
            await AnalyzerHarness.RunAsync(HarnessOptions.Default, analyzer, Fixture).ConfigureAwait(true);
            return seen
                .OrderBy(site => site.Diagnostic.Location.SourceSpan.Start)
                .Select(site => string.Create(CultureInfo.InvariantCulture, $"line {site.Diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1} {site.Diagnostic.Id} {site.Rule ?? site.Diagnostic.Properties[DiagnosticProperties.SiteRule]} | {site.Status}"))
                .ToArray();
        }

        [Fact]
        public async Task PrintTheSitesAtInputDepth0And3And4()
        {
            var at4 = await SitesAtAsync(4);
            var at3 = await SitesAtAsync(3);
            var at0 = await SitesAtAsync(0);
            var text = "=== input_depth 4 (default): " + at4.Length + " site(s)\n" + string.Join("\n", at4)
                + "\n=== input_depth 3: " + at3.Length + " site(s)\n" + string.Join("\n", at3)
                + "\n=== input_depth 0: " + at0.Length + " site(s)\n" + string.Join("\n", at0)
                + "\n=== superset of the sites at 4: depth 3 " + at4.All(site => at3.Contains(site, StringComparer.Ordinal)) + ", depth 0 " + at4.All(site => at0.Contains(site, StringComparer.Ordinal)) + "\n";
            TestContext.Current.SendDiagnosticMessage("{0}", text);
            TestContext.Current.TestOutputHelper?.WriteLine(text);
            Assert.NotEmpty(at4);
        }
    }
}
