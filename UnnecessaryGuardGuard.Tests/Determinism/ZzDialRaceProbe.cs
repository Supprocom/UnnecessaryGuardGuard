using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Determinism
{
    // Not committed: lists the dial hits of repeated concurrent runs on UGG's own source, to find the ones that come and go.
    public sealed class ZzDialRaceProbe
    {
        [Fact]
        public async Task DumpAsync()
        {
            var compilation = (Compilation)typeof(DeterminismLaneTests).GetMethod("OwnSource", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, null)!;
            var options = HarnessOptions.Default with { IsPackable = true, AssemblyName = "UnnecessaryGuardGuard" };
            for (int run = 0; run < 8; run++)
            {
                var seen = new ConcurrentQueue<NarrowingSite>();
                var found = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer(seen.Enqueue)).ConfigureAwait(true);
                var rows = seen.Where(s => s.Dial is not null)
                    .Select(s => s.Dial!.DialName + " " + s.Dial.Location.GetLineSpan().ToString())
                    .Concat(found.Select(d => d.Id + " " + d.Severity + " " + d.Location.GetLineSpan() + " " + d.GetMessage(CultureInfo.InvariantCulture)))
                    .OrderBy(x => x, StringComparer.Ordinal);
                File.WriteAllLines("/home/claude/data/unnecessaryguardguard/b4-d22/depth/race-" + run.ToString(CultureInfo.InvariantCulture) + ".txt", rows);
            }
        }
    }
}
