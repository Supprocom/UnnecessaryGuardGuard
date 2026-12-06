using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Baseline;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.OverrideComments;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Baseline
{
    public sealed class BaselineTests
    {
        private static readonly Dictionary<string, string> Guards = new(StringComparer.Ordinal) { ["UGG3101"] = "Guard:" };

        private static string Line(string condition, string kind, int ordinal) =>
            new BaselineEntry("File0.cs", "C.M", kind, StableHash.OfCondition(condition), ordinal).Format() + "\n";

        [Fact]
        public async Task AMatchingLineHidesTheDiagnostic()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        if (x > 0) { }
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(Guards), Line("x > 0", "refuse", 0)).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(diagnostics));
            Assert.Contains("baseline loud 1, silent 0", ProbeRun.Summary(diagnostics), StringComparison.Ordinal);
        }

        [Fact]
        public Task WithoutABaselineFileTheDiagnosticIsReported() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    if ({|UGG3101:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnGuards(Guards));

        [Fact]
        public async Task AnEditedConditionDoesNotMatchItsOldLine()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        if (x > 1) { }
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(Guards), Line("x > 0", "refuse", 0)).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3101", "UGG9001");
        }

        [Fact]
        public async Task WhitespaceInTheConditionDoesNotChangeTheMatch()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        if (x   >   0) { }
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(Guards), Line("x > 0", "refuse", 0)).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(diagnostics));
        }

        [Fact]
        public async Task OrdinalsSeparateEqualEntries()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        if (x > 0) { }
                        if (x > 0) { }
                    }
                }
                """;
            var both = Line("x > 0", "refuse", 0) + Line("x > 0", "refuse", 1);
            var bothHidden = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(Guards), both).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(bothHidden));

            // Only ordinal 1 is listed, so the first (ordinal 0) is reported and the second is hidden.
            var second = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(Guards), Line("x > 0", "refuse", 1)).ConfigureAwait(true);
            var reported = Assert.Single(second, d => string.Equals(d.Id, "UGG3101", StringComparison.Ordinal));
            Assert.Equal(source.IndexOf("x > 0", StringComparison.Ordinal), reported.Location.SourceSpan.Start);
            Assert.DoesNotContain(second, d => string.Equals(d.Id, "UGG9001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task AnUnmatchedLineGivesUgg9001AtThatLine()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        int y = x;
                    }
                }
                """;
            var baseline = "\n" + Line("x > 0", "refuse", 0);
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(Guards), baseline).ConfigureAwait(true);
            var stale = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG9001", StringComparison.Ordinal));
            var span = stale.Location.GetLineSpan();
            Assert.EndsWith(BuildProperties.BaselineFileName, span.Path, StringComparison.Ordinal);
            Assert.Equal(1, span.StartLinePosition.Line);
        }

        [Fact]
        public async Task TheSummaryCountsTheBaselineByKindOverridesBoundariesAndGeneratorFiles()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG1002
                        // Why: fast-math build
                        if (x > 0) { }
                    }
                }
                """;
            var required = new Dictionary<string, string>(StringComparer.Ordinal) { ["UGG1002"] = "Why:", ["UGG3101"] = "Guard:", ["UGG3002"] = "Drop:;Trace:" };
            var probe = ProbeAnalyzer.OnGuards(required).WithBoundaries("B.Parse", "A.Load");
            var baseline = Line("x > 0", "refuse", 0) + Line("x > 0", "drop", 0);
            var options = new HarnessOptions { Baseline = baseline, GeneratedTrees = new[] { 1 } };
            var diagnostics = await AnalyzerHarness.RunAsync(options, probe, source, "class G { }").ConfigureAwait(true);
            Assert.Equal(
                "UnnecessaryGuardGuard: narrowings: loud 0, silent 0; baseline loud 1, silent 1; overrides UGG1002 x1; boundaries 2 (A.Load, B.Parse); generator files not analyzed 1.",
                ProbeRun.Summary(diagnostics));
        }
    }
}
