using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.MutualGuards
{
    public sealed class MutualGuardsTests
    {
        private readonly ITestOutputHelper _out;
        public MutualGuardsTests(ITestOutputHelper o) { _out = o; }

        private static async Task<string> ReportAsync(string members)
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            return string.Join("\n", all
                .Where(d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal))
                .OrderBy(d => d.Location.SourceSpan.Start)
                .Select(d => d.Id + " " + d.Severity + " L" + (d.Location.GetLineSpan().StartLinePosition.Line) + " " + d.GetMessage(CultureInfo.InvariantCulture)));
        }

        [Fact]
        public async Task Probe()
        {
            System.IO.File.WriteAllText("/home/claude/data/unnecessaryguardguard/c7-probe.txt", await ReportAsync("""
                static int Sum(int[] x)
                {
                    if (x.Length <= 1) return 0;
                    return x[0] + x[1];
                }
                static int Run(int[] a)
                {
                    if (a.Length <= 1) return -1;
                    return Sum(a);
                }
                public static int Main2() => Run(new int[] { 1, 2, 3 }) + Run(new int[1]);
                """).ConfigureAwait(true));
        }
    }
}
