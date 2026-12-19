using System.Collections.Concurrent;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// The observer a test sets to read the reasons of its own run must not see the reasons of another compilation analyzed in the same
    /// process at the same time (the fast suite runs test classes in parallel, and ReasonTextProbeTests collected a reason of another
    /// test's source: "Checker.Check(3) throws when n &lt; 1: the facts at this point ...").
    /// </summary>
    public sealed class ProofObserverScopeTests
    {
        private const string OtherCompilation = """
            using System;
            class Checker
            {
                static int Check(int n) { if (n < 1) throw new ArgumentException("n"); return n; }
                static int Use() => Check(3);
            }
            """;

        [Fact]
        public async Task AnObserverSetForOneRunDoesNotSeeTheReasonsOfAnotherCompilationAsync()
        {
            var mine = new ConcurrentQueue<ProofReason>();
            var analyzerOfTheProbe = new UggAnalyzer(mine.Enqueue);

            await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, OtherCompilation).ConfigureAwait(true);

            Assert.Empty(mine);

            await AnalyzerHarness.RunAsync(HarnessOptions.Default, analyzerOfTheProbe, OtherCompilation).ConfigureAwait(true);

            Assert.NotEmpty(mine);
        }
    }
}
