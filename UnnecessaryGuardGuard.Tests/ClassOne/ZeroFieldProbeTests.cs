using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Tests.CanonicalCases;
using UnnecessaryGuardGuard.Tests.FactEngine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>Probe only, to be taken out again: writes each step of the zero-field proof for the failing sources.</summary>
    [Collection("CounterProbe")]
    public sealed class ZeroFieldProbeTests
    {
        private const string Created = "int count = slots; nuint bytes = checked(stride * (nuint)count); Pages[index] = new Page(bytes, index, count);";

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
                var rows = new StructZeroFieldTests();
                await RunAsync(steps, "struct row", () => rows.ASizeOfZeroHasTheCountZero(Created, string.Empty, true)).ConfigureAwait(true);
                await RunAsync(steps, "default row", () => rows.ASizeOfZeroHasTheCountZero("Pages[index] = default;", string.Empty, true)).ConfigureAwait(true);
                await RunAsync(steps, "CC-1054", new CanonicalCasesBatch23Tests().CC1054Async).ConfigureAwait(true);
            }
            finally
            {
                CounterPartition.Trace = null;
                Directory.CreateDirectory("/home/claude/data/unnecessaryguardguard/b4-d22");
                await File.WriteAllLinesAsync("/home/claude/data/unnecessaryguardguard/b4-d22/zero-field-steps.txt", steps).ConfigureAwait(true);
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
