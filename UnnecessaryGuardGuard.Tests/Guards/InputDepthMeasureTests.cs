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
    /// What <c>ugg_limit_input_depth</c> 0, 3 and 4 give on a fixture whose skips reach
    /// their input only through a chain of locals. A lower depth reports every site the default reports (none disappears); the three lists are printed with the sites' kind, rule and status.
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

        // What is said about a site beyond that (for example "cap reached") may differ.
        private static bool Covers(string[] sites, string[] of) =>
            of.All(site => sites.Any(other => string.Equals(Identity(other), Identity(site), StringComparison.Ordinal)));

        // A site is its line, its ID and whether it is reported; a site that stops being reported at a lower depth does not count as kept.
        private static string Identity(string site) =>
            string.Join(" ", site.Split(' ').Take(3)) + (site.Contains("| reported", StringComparison.Ordinal) ? " reported" : " not reported");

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
        public async Task ALowerInputDepthKeepsEverySiteOfTheDefaultAndPrintsTheLists()
        {
            var at4 = await SitesAtAsync(4);
            var at3 = await SitesAtAsync(3);
            var at0 = await SitesAtAsync(0);
            var text = "=== input_depth 4 (default): " + at4.Length + " site(s)\n" + string.Join("\n", at4)
                + "\n=== input_depth 3: " + at3.Length + " site(s)\n" + string.Join("\n", at3)
                + "\n=== input_depth 0: " + at0.Length + " site(s)\n" + string.Join("\n", at0)
                + "\n=== superset of the sites at 4: depth 3 " + Covers(at3, at4) + ", depth 0 " + Covers(at0, at4) + "\n";
            TestContext.Current.SendDiagnosticMessage("{0}", text);
            TestContext.Current.TestOutputHelper?.WriteLine(text);
            Assert.NotEmpty(at4);
            Assert.True(Covers(at3, at4), text);
            Assert.True(Covers(at0, at4), text);
        }
    }
}
