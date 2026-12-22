using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Tests.CanonicalCases;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    [CollectionDefinition("CounterProbe", DisableParallelization = true)]
    public sealed class CounterProbeCollection
    {
    }

    /// <summary>Probe only, to be taken out again: writes each step of the counter proof for the failing sources.</summary>
    [Collection("CounterProbe")]
    public sealed class CounterProbeTests
    {
        [Fact]
        public async Task WriteTheStepsAsync()
        {
            var steps = new List<string>();
            CounterPartition.Trace = line =>
            {
                lock (steps)
                {
                    steps.Add(line);
                }
            };
            try
            {
                var batch = new CanonicalCasesBatch12Tests();
                await RunAsync(steps, "CC-0514", batch.CC0514Async).ConfigureAwait(true);
                await RunAsync(steps, "CC-0525", batch.CC0525Async).ConfigureAwait(true);
                await RunAsync(steps, "CounterPartition", new CounterPartitionTests().AGuardOnTheEmptyPartOfAPartitionIsReportedAsync).ConfigureAwait(true);
                await RunAsync(steps, "ZeroWorkCallee", new ZeroWorkCalleeTests().ACalleeThatOnlyMakesADelegateIsSilentAsync).ConfigureAwait(true);
                await RunAsync(steps, "PairCount", new PairCountTests().TheSameMethodWithAnotherCallerIsSolvedForThatCallerAsync).ConfigureAwait(true);
            }
            finally
            {
                CounterPartition.Trace = null;
                await File.WriteAllLinesAsync("/home/claude/data/unnecessaryguardguard/b4-d20/counter-steps.txt", steps).ConfigureAwait(true);
            }
        }

        private static async Task RunAsync(List<string> steps, string name, Func<Task> test)
        {
            lock (steps)
            {
                steps.Add("=== " + name);
            }

            try
            {
                await test().ConfigureAwait(true);
                steps.Add("=== " + name + " passed");
            }
            catch (Exception failure)
            {
                steps.Add("=== " + name + " failed: " + failure.Message.Split('\n')[0]);
            }
        }
    }
}
