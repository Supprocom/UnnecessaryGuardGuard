using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>The walk over the callers of a bound's parameter stops at the cross-method depth, and the summary counts the hit.</summary>
    public sealed class CallerDepthHitTests
    {
        [Theory]
        [InlineData(3, false)]
        [InlineData(10, true)]
        public async Task ACallerChainCutAtTheDepthIsADialHit(int methods, bool expected)
        {
            var members = new StringBuilder();
            members.Append("private static readonly List<int> Sink = new List<int>();\npublic void Run(Settings s) { M1(s.Max); }\n");
            for (var i = 1; i < methods; i++)
            {
                members.Append(CultureInfo.InvariantCulture, $"private void M{i}(int x) {{ Sink.Add(x); M{i + 1}(x); }}\n");
            }

            members.Append(CultureInfo.InvariantCulture, $"private void M{methods}(int x) {{ for (int i = 0; i < x; i++) {{ Sink.Add(i); }} }}\n");

            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), LimitsTestSupport.Wrap(members.ToString())).ConfigureAwait(true);

            var summary = all.Single(d => string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            Assert.Equal(expected, summary.Contains("cross-method depth ", StringComparison.Ordinal) && summary.Contains("dial hits: ", StringComparison.Ordinal));
        }
    }
}
