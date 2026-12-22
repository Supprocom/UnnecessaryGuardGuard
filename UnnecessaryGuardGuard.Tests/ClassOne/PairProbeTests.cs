using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Tests.CanonicalCases;
using UnnecessaryGuardGuard.Tests.FactEngine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>Probe only, to be taken out again: writes the steps of the pointer pair and the inert walk.</summary>
    [Collection("CounterProbe")]
    public sealed class PairProbeTests
    {
        [Fact]
        public async Task WriteThePairStepsAsync()
        {
            var steps = new List<string>();
            void Add(string line)
            {
                lock (steps)
                {
                    steps.Add(string.Create(CultureInfo.InvariantCulture, $"[{Environment.CurrentManagedThreadId}] {line}"));
                }
            }

            CounterPartition.Trace = Add;
            try
            {
                var pairs = new NullCountPairTests();
                await RunAsync(Add, "CC-1015", new CanonicalCasesBatch22Tests().CC1015Async).ConfigureAwait(true);
                await RunAsync(Add, "pair cleared together", () => pairs.ANullPointerHasTheCountZero("_slots = null; _capacity = 0;", true)).ConfigureAwait(true);
                await RunAsync(Add, "pair cleared through another", () => pairs.ANullPointerHasTheCountZero("P other = this; other._slots = null; other._capacity = 0;", true)).ConfigureAwait(true);
                await RunAsync(Add, "CC-1134", new CanonicalCasesBatch24Tests().CC1134Async).ConfigureAwait(true);
                await RunAsync(Add, "inert walk", new InertWalkTests().AShortcutPastAWalkThatFindsNothingIsReportedAsync).ConfigureAwait(true);
            }
            finally
            {
                CounterPartition.Trace = null;
                await File.WriteAllLinesAsync("/home/claude/data/unnecessaryguardguard/b4-d21/pair-steps.txt", steps).ConfigureAwait(true);
            }
        }

        private static async Task RunAsync(Action<string> add, string name, Func<Task> test)
        {
            add("=== " + name);
            try
            {
                await test().ConfigureAwait(true);
                add("=== " + name + " passed");
            }
            catch (Exception failure)
            {
                add("=== " + name + " failed: " + failure.Message);
            }
        }
    }
}
