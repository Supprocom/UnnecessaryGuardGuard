using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// A cross-method depth hit belongs to every request whose own walk reaches the cap, whether or not an earlier request already walked
    /// the same callees: three guards fed by the same chain, longer than the depth, are three hits, in whatever order the guards come.
    /// </summary>
    public sealed class DialHitReuseTests
    {
        private const string Chain = "static int Step5() => 5;\n static int Step4() => Step5();\n static int Step3() => Step4();\n static int Step2() => Step3();\n static int Step1() => Step2();\n";

        private const string Callees =
            "static void CalleeA(int x) { if (x < 0) throw new ArgumentException(\"x\"); }\n"
            + "static void CalleeB(int x) { if (x < 0) throw new ArgumentException(\"x\"); }\n"
            + "static void CalleeC(int x) { if (x < 0) throw new ArgumentException(\"x\"); }\n";

        private const string Caller = "static void Caller() { CalleeA(Step1()); CalleeB(Step1()); CalleeC(Step1()); }\n";

        private static string[] Expected => new[] { "C.CalleeA(int)", "C.CalleeB(int)", "C.CalleeC(int)", "C.Step1()" };

        private static async Task<string[]> DepthHitMembersAsync(string members)
        {
            var source = "using System;\nclass C\n{\n" + members + "}\n";
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            var seen = new ConcurrentQueue<NarrowingSite>();
            var analyzer = new UggAnalyzer(seen.Enqueue, AnalysisLimits.Defaults with { CrossMethodDepth = 3 });
            _ = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, analyzer).ConfigureAwait(true);
            return SiteRows.From(compilation, seen, Enumerable.Empty<UnnecessaryGuardGuard.Guards.UnreportedSite>(), "/src")
                .Where(row => string.Equals(row.Kind, "dial", StringComparison.Ordinal) && string.Equals(row.Form, "cross-method depth", StringComparison.Ordinal))
                .Select(row => row.Member)
                .OrderBy(member => member, StringComparer.Ordinal)
                .ToArray();
        }

        [Fact]
        public async Task EveryGuardWhoseOwnWalkReachesTheDepthCapIsListedAsync() =>
            Assert.Equal(Expected, await DepthHitMembersAsync(Chain + Callees + Caller).ConfigureAwait(true));

        [Fact]
        public async Task TheSameHitsComeWhateverOrderTheMethodsAreDeclaredInAsync() =>
            Assert.Equal(Expected, await DepthHitMembersAsync(Caller + Callees.Replace("CalleeA", "CalleeX", StringComparison.Ordinal).Replace("CalleeC", "CalleeA", StringComparison.Ordinal).Replace("CalleeX", "CalleeC", StringComparison.Ordinal) + Chain).ConfigureAwait(true));
    }
}
