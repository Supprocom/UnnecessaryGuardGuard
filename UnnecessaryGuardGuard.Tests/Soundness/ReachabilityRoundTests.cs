using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>The reachability round: a guard behind an earlier guard that always exits is checked in the program without that guard.</summary>
    [Trait("Area", "LaneVacuous")]
    public sealed class ReachabilityRoundTests
    {
        private static readonly string[] ExitParts = { "q > 5", "q != k[i]", "q == k[i]" };
        private static readonly string[] LaterParts = { "s == null", "s.Length > 2", "s.Length < 1" };

        [Fact]
        public async Task AGuardBehindAnAlwaysExitingGuardPassesInContextAsync()
        {
            // The shape of the generated loop-pattern-variables program P43: `o` is k[i] boxed, so `q == k[i]` is always true and
            // the first guard always continues; the guard on `s` is never reached by any input.
            var program = new ProgramSpec(
                "P43",
                "double",
                new List<ProgramItem>
                {
                    new RawItem("object o = k[i];"),
                    new NestedItem(
                        "if (o is int q)",
                        new List<ProgramItem> { new GuardItem(ExitParts, "continue;"), new RawItem("result[i] = (double)(result[i] + q);") },
                        string.Empty),
                    new RawItem("string s = k[i] > 0 ? \"a\" : \"bb\";"),
                    new GuardItem(LaterParts, "valid = 0;"),
                })
            {
                Shape = "loop-pattern-variables",
            };
            var edit = new ProgramEdit(1, new HashSet<int> { 0 }, onlyWhen: null);

            ReachResult result = await ReachabilityRound.RunAsync(
                program,
                removed: null,
                edit,
                "UGG1001",
                async (source, spans) => (await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true)).ToList(),
                new SoundnessRandom(7)).ConfigureAwait(true);

            Assert.Equal(ReachClass.PassInContext, result.Class);
            Assert.Contains("guard 0", result.Detail, System.StringComparison.Ordinal);
            Assert.Null(result.Failure);
        }
    }
}
