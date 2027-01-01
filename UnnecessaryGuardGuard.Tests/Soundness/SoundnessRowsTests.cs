using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Emit;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A write from a task between a check and a use, and enough paired UGG1005 programs on every seed.</summary>
    [Trait("Lane", "Soundness")]
    [Trait("Slow", "true")]
    public sealed class SoundnessRowsTests
    {
        private const int ProgramsAtOnce = 20;

        private const string SecondGuard = "if (_f != 1) { return -2; }";

        private const string WritesBetween = """
            using System.Threading.Tasks;
            public sealed class Racer
            {
                private int _f;
                public async Task<int> RunAsync()
                {
                    _f = 1;
                    if (_f != 1) { return -1; }
                    await Task.Run(() => { _f = 2; });
                    if (_f != 1) { return -2; }
                    return _f * 10;
                }
            }
            """;

        public static TheoryData<ulong> Seeds => new() { 319004312UL, 2885332523UL, 1951452023UL };

        [Fact]
        public async Task AGuardATaskMakesFireBetweenCheckAndUseIsNotCalledUnnecessaryAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, WritesBetween).ConfigureAwait(true);
            int at = WritesBetween.IndexOf(SecondGuard, StringComparison.Ordinal);

            Assert.DoesNotContain(diagnostics, found => found.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005"
                && found.Location.SourceSpan.Start >= at
                && found.Location.SourceSpan.Start < at + SecondGuard.Length);
            Assert.Equal(-2, await RunAsync(WritesBetween).ConfigureAwait(true));
            Assert.Equal(20, await RunAsync(WritesBetween.Replace(SecondGuard, string.Empty, StringComparison.Ordinal)).ConfigureAwait(true));
        }

        [Theory]
        [MemberData(nameof(Seeds))]
        public async Task FiftyProgramsOfTheSeedGetAnAlwaysTrueReportAndBehaveTheSameWhenEditedAsync(ulong seed)
        {
            var generator = new ProgramGenerator(new SoundnessRandom(seed));
            var inputRandom = new SoundnessRandom(seed ^ 0xA5A5A5A5UL);
            var tally = new LaneTally();
            var reported = new HashSet<string>(StringComparer.Ordinal);
            using (await HeavyTestGate.AcquireAsync(TestContext.Current.CancellationToken).ConfigureAwait(true))
            {
                int generated = 0;
                while (reported.Count < SoundnessLaneTests.MinimumProgramsPerRow && generated < SoundnessLaneTests.FullLanePrograms)
                {
                    var batch = new List<ProgramSpec>();
                    while (batch.Count < ProgramsAtOnce && generated < SoundnessLaneTests.FullLanePrograms)
                    {
                        ProgramSpec program = generator.Next();
                        generated++;
                        if (string.Equals(program.Shape, "always-true", StringComparison.Ordinal))
                        {
                            batch.Add(program);
                        }
                    }

                    var counts = new LaneTally();
                    await SoundnessLaneTests.CheckBatchAsync(batch, inputRandom, counts).ConfigureAwait(true);
                    tally.MergeFrom(counts);
                    reported.UnionWith(counts.Verdicts
                        .Select(line => line.Split('\t'))
                        .Where(fields => fields is [_, "UGG1005", ..])
                        .Select(fields => fields[0]));
                }
            }

            Assert.True(tally.Failures.Count == 0, string.Join("\n\n----\n\n", tally.Failures.Take(3)));
            Assert.True(tally.InputGaps == 0, tally.GapItems());
            Assert.True(reported.Count >= SoundnessLaneTests.MinimumProgramsPerRow, tally.PairSummary());
        }

        private static async Task<int> RunAsync(string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            using var stream = new MemoryStream();
            EmitResult emitted = compilation.Emit(stream);
            Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics.Where(found => found.Severity == DiagnosticSeverity.Error)));
            stream.Position = 0;
            var context = new AssemblyLoadContext("writesbetween", isCollectible: true);
            Assembly assembly = context.LoadFromStream(stream);
            Type type = assembly.GetType("Racer") ?? throw new InvalidOperationException("No type Racer");
            object instance = Activator.CreateInstance(type) ?? throw new InvalidOperationException("No instance of Racer");
            object result = type.GetMethod("RunAsync")!.Invoke(instance, null) ?? throw new InvalidOperationException("No result");
            return await ((Task<int>)result).ConfigureAwait(true);
        }
    }
}
