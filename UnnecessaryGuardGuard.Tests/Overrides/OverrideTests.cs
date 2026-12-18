using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.OverrideComments
{
    public sealed class OverrideTests
    {
        private const string GuardLines = "Guard:;From:;Not fixed there:;Proof:;Trace:";

        [Fact]
        public async Task ACoveredDiagnosticIsNotReportedAndIsCounted()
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
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG1002")).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(diagnostics));
            Assert.Contains("overrides: UGG1002 x1", ProbeRun.Summary(diagnostics), System.StringComparison.Ordinal);
        }

        [Fact]
        public Task ABlockWithoutTheHeaderCoversNothing() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    // Why: fast-math build
                    if ({|UGG1002:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1002"));

        [Fact]
        public Task AHeaderThatIsNotTheFirstLineCoversNothing() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    // note
                    // UGG override: UGG1002
                    // Why: fast-math build
                    if ({|UGG1002:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1002"));

        [Fact]
        public Task ABlockSeparatedByABlankLineCoversNothing() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    {|UGG3004:// UGG override: UGG1002|}
                    // Why: fast-math build

                    if ({|UGG1002:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1002"));

        [Fact]
        public Task ABlockAboveAnOuterStatementDoesNotCoverAnInnerOne() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    // UGG override: UGG1002
                    // Why: fast-math build
                    if (x > 0)
                    {
                        if ({|UGG1002:x > 1|}) { }
                    }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1002"));

        [Fact]
        public async Task ABlockAboveATopLevelStatementCoversIt()
        {
            const string source = """
                int x = 1;
                // UGG override: UGG1002
                // Why: top-level program
                if (x > 0) { }
                if (x > 1) { }
                """;
            var options = new Harness.HarnessOptions { OutputKind = Microsoft.CodeAnalysis.OutputKind.ConsoleApplication };
            var diagnostics = await Harness.AnalyzerHarness.RunAsync(options, ProbeAnalyzer.OnIfConditions("UGG1002"), source).ConfigureAwait(true);
            var reported = Assert.Single(ProbeRun.Ids(diagnostics));
            Assert.Equal("UGG1002", reported);
            var diagnostic = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG1002", System.StringComparison.Ordinal));
            Assert.Equal(source.IndexOf("x > 1", System.StringComparison.Ordinal), diagnostic.Location.SourceSpan.Start);
        }

        [Fact]
        public async Task SeveralIdsInOneHeaderAreEachCovered()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG1002, UGG1003
                        // Why: fast-math build
                        if (x > 0) { }
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG1002", "UGG1003")).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(diagnostics));
            Assert.Contains("overrides: UGG1002 x1, UGG1003 x1", ProbeRun.Summary(diagnostics), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task EachIdNeedsItsOwnRequiredLines()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG3101, UGG3002
                        // Guard: g
                        // From: f
                        // Not fixed there: n
                        // Proof: P.T
                        // Trace: t
                        if (x > 0) { }
                    }
                }
                """;
            var required = new Dictionary<string, string>(StringComparer.Ordinal) { ["UGG3101"] = GuardLines, ["UGG3002"] = "Drop:;Trace:" };
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(required)).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3003");
            var message = ProbeRun.MessageOf(diagnostics, "UGG3003");
            Assert.Contains("UGG3002", message, System.StringComparison.Ordinal);
            Assert.Contains("Drop:", message, System.StringComparison.Ordinal);
            Assert.DoesNotContain("UGG3101", message, System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task AllLinesOfEveryIdPresentGivesNoFinding()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG3101, UGG3002
                        // Trace: t
                        // Drop: d
                        // Proof: P.T
                        // Not fixed there: n
                        // From: f
                        // Guard: g
                        if (x > 0) { }
                    }
                }
                """;
            var required = new Dictionary<string, string>(StringComparer.Ordinal) { ["UGG3101"] = GuardLines, ["UGG3002"] = "Drop:;Trace:" };
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(required)).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(diagnostics));
        }

        [Fact]
        public Task AMissingWhyLineGivesUgg3003AtTheHeader() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    {|UGG3003:// UGG override: UGG1002|}
                    // some other line
                    if (x > 0) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1002"));

        [Fact]
        public async Task AMissingTraceLineGivesUgg3003()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG3101
                        // Guard: g
                        // From: f
                        // Not fixed there: n
                        // Proof: P.T
                        if (x > 0) { }
                    }
                }
                """;
            var required = new Dictionary<string, string>(StringComparer.Ordinal) { ["UGG3101"] = GuardLines };
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(required)).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3003");
            var message = ProbeRun.MessageOf(diagnostics, "UGG3003");
            Assert.Contains("UGG3101", message, System.StringComparison.Ordinal);
            Assert.Contains("Trace:", message, System.StringComparison.Ordinal);
            Assert.Contains("overrides: UGG3101 x1", ProbeRun.Summary(diagnostics), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnIdNoDiagnosticMatchesGivesUgg3004()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG1002
                        // Why: nothing is reported here
                        int y = x;
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG1001")).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3004");
            Assert.Contains("names UGG1002, but no UGG1002 is reported at this statement", ProbeRun.MessageOf(diagnostics, "UGG3004"), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnUnknownIdGivesUgg3004()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG7777
                        // Why: not an ID
                        int y = x;
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG1001")).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3004");
            Assert.Contains("unknown ID", ProbeRun.MessageOf(diagnostics, "UGG3004"), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task ARetiredUgg3001IdGivesUgg3004()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG3001
                        // Guard: g
                        // From: f
                        // Not fixed there: n
                        // Proof: P.T
                        if (x < 0) throw new System.ArgumentException();
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG3101")).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3004", "UGG3101");
            Assert.Contains("unknown ID ('UGG3001')", ProbeRun.MessageOf(diagnostics, "UGG3004"), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task AnIdThatCannotBeOverriddenGivesUgg3004()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG9002
                        // Why: switch the tool's input check off
                        int y = x;
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG1001")).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3004");
            Assert.Contains("can't be overridden", ProbeRun.MessageOf(diagnostics, "UGG3004"), System.StringComparison.Ordinal);
        }

        [Fact]
        public Task AnOverrideNamingUgg3004CannotCoverIt() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    {|UGG3004:// UGG override: UGG3004|}
                    // Why: hide the stale override error
                    if ({|UGG3004:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG3004"));

        [Fact]
        public Task AnOverrideNamingUgg3003CannotCoverIt() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    {|UGG3004:// UGG override: UGG3003|}
                    // Why: hide the missing line error
                    if ({|UGG3003:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG3003"));

        [Fact]
        public async Task ABlockAboveANullableDirectiveTargetsTheDirective()
        {
            const string source = """
                // UGG override: UGG4003
                // Why: generated-style legacy file
                #nullable disable
                class C
                {
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnNullableDirectives("UGG4003")).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(diagnostics));
            Assert.Contains("overrides: UGG4003 x1", ProbeRun.Summary(diagnostics), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task ADirectiveWithoutABlockIsReported()
        {
            const string source = """
                #nullable disable
                class C
                {
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnNullableDirectives("UGG4003")).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG4003");
        }
    }
}
