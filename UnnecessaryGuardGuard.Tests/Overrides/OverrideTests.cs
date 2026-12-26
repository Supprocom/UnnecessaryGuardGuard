using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.OverrideComments
{
    public sealed class OverrideTests
    {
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
                    {|UGG3004:// UGG override: UGG1002|}
                    // Why: fast-math build
                    if ({|UGG1002:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1002"));

        [Fact]
        public Task AHeaderThatIsNotTheFirstLineAndNamesAnUnknownIdIsReported() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    // note
                    {|UGG3004:// UGG override: UGG0099|}
                    // Why: fast-math build
                    if ({|UGG1002:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1002"));

        [Fact]
        public Task AHeaderAfterCodeOnItsLineIsReportedAndCoversNothing() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    x++; {|UGG3004:// UGG override: UGG1002|}
                    if ({|UGG1002:x > 0|}) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1002"));

        [Fact]
        public async Task AMisplacedHeaderSaysWhereItStands()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // note
                        // UGG override: UGG1002
                        // Why: fast-math build
                        x++; // UGG override: UGG1002
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG1002")).ConfigureAwait(true);
            var messages = diagnostics.Where(d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal))
                .OrderBy(d => d.Location.SourceSpan.Start)
                .Select(d => d.GetMessage(System.Globalization.CultureInfo.InvariantCulture))
                .ToList();
            Assert.Equal(2, messages.Count);
            Assert.Contains("isn't the first line of its comment.", messages[0], StringComparison.Ordinal);
            Assert.Contains("stands after code on its line", messages[1], StringComparison.Ordinal);
        }

        // What the message says to do: both IDs on the first line, one Why: for the two.
        [Fact]
        public Task TwoIdsOnTheFirstLineShareOneWhyAsync() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    // UGG override: UGG1001, UGG1002
                    // Why: fast-math build
                    if (x > 0) { }
                }
            }
            """,
            ProbeAnalyzer.OnIfConditions("UGG1001", "UGG1002"));

        [Fact]
        public async Task ASecondHeaderSaysToPutItsIdOnTheFirstLineAsync()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG1002
                        // Why: fast-math build
                        // UGG override: UGG7001
                        if (x > 0) { }
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG1002")).ConfigureAwait(true);
            var reported = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
            Assert.Contains("a comment block has one header. Put its ID on the first line", reported.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        private static readonly int[] ExpectedMisplacedLines = { 6, 11 };

        [Fact]
        public async Task OnlyABlockThatCoversNothingIsReportedAsMisplaced()
        {
            const string source = """
                class C
                {
                    /// <summary>Write '// UGG override: UGG1002' above the statement.</summary>
                    void M(int x)
                    {
                        // Write "// UGG override: UGG1002" above the statement.
                        // UGG override: UGG1002
                        x++;

                        // UGG override: UGG1002
                        // Why: fast-math build
                        // UGG override: UGG1002
                        if (x > 0) { }
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG1002")).ConfigureAwait(true);
            var lines = diagnostics.Where(d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal))
                .Select(d => d.Location.GetLineSpan().StartLinePosition.Line)
                .OrderBy(line => line);
            Assert.Equal(ExpectedMisplacedLines, lines);
        }

        // Only the first line's IDs are read, so a second header under it covers nothing though the first one covers.
        [Fact]
        public Task ASecondHeaderInABlockIsReportedAndTheFirstStillCoversAsync() => ProbeRun.VerifyAsync(
            """
            class C
            {
                void M(int x)
                {
                    // UGG override: UGG1002
                    // Why: fast-math build
                    {|UGG3004:// UGG override: UGG7001|}
                    // Why: fixed by the format
                    if (x > 0) { }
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

        public static IEnumerable<object[]> OverridableIds() =>
            UnnecessaryGuardGuard.UggDescriptors.All
                .Select(descriptor => descriptor.Id)
                .Where(UnnecessaryGuardGuard.Analysis.UggDiagnosticSink.IsOverridable)
                .Select(id => new object[] { id });

        [Theory]
        [MemberData(nameof(OverridableIds))]
        public async Task AHeaderAndAWhyLineCoverEveryOverridableId(string id)
        {
            var source = "class C\n{\n    void M(int x)\n    {\n        // UGG override: " + id + "\n        // Why: a reason\n        if (x > 0) { }\n    }\n}\n";
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(id)).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(diagnostics));
        }

        [Theory]
        [MemberData(nameof(OverridableIds))]
        public async Task AHeaderWithoutAWhyLineStillGivesUgg3003ForEveryOverridableId(string id)
        {
            var source = "class C\n{\n    void M(int x)\n    {\n        // UGG override: " + id + "\n        // a plain comment\n        if (x > 0) { }\n    }\n}\n";
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards(id)).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3003");
            Assert.Contains("Why:", ProbeRun.MessageOf(diagnostics, "UGG3003"), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task OtherLinesInTheBlockAreIgnored()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG3102
                        // Note: g
                        // Where: P.T
                        // Why: a reason
                        if (x > 0) { }
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnGuards("UGG3102")).ConfigureAwait(true);
            Assert.Empty(ProbeRun.Ids(diagnostics));
        }

        // The real analyzer, not the probe: each narrowing ID is covered by a header and a Why: line alone.
        [Theory]
        [InlineData("UGG3103", "public int M(int i)\n{\n    // UGG override: UGG3103\n    // Why: a reason\n    if (i < 0) return 0;\n    return i;\n}\n")]
        [InlineData("UGG3104", "public int M(int x)\n{\n    // UGG override: UGG3104\n    // Why: a reason\n    return System.Math.Clamp(x, 0, 100);\n}\n")]
        [InlineData("UGG3105", "public void M(int[] values)\n{\n    foreach (var v in values)\n    {\n        // UGG override: UGG3105\n        // Why: a reason\n        if (v < 0) continue;\n        Use(v);\n    }\n}\nprivate static int _observed;\nprivate static void Use(int v) { _observed += v; }\n")]
        [InlineData("UGG3102", "public bool M(object? o)\n{\n    // UGG override: UGG3102\n    // Why: a reason\n    if (o == null) return false;\n    return true;\n}\n")]
        [InlineData("UGG3106", "public void M()\n{\n    // UGG override: UGG3106\n    // Why: a reason\n    try\n    {\n        Environment.GetEnvironmentVariable(\"A\");\n    }\n    catch (Exception)\n    {\n    }\n}\n")]
        [InlineData("UGG3002", "public void M(System.Collections.Generic.List<Row> rows)\n{\n    foreach (var row in rows)\n    {\n        // UGG override: UGG3002\n        // Why: a reason\n        if (row.IsPadding) continue;\n    }\n}\npublic sealed class Row { public bool IsPadding { get; init; } }\n")]
        public async Task ANarrowingIdIsCoveredByAHeaderAndAWhyLineAlone(string id, string members)
        {
            var source = "using System;\npublic class C\n{\n" + members + "}\n";
            var diagnostics = await Harness.AnalyzerHarness.RunAsync(Harness.HarnessOptions.Default, null, source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, id, StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG3003", StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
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
                        // Why: g
                        if (x < 0) throw new System.ArgumentException();
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG3102")).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3004", "UGG3102");
            Assert.Contains("unknown ID ('UGG3001')", ProbeRun.MessageOf(diagnostics, "UGG3004"), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheRemovedUgg7005IdGivesUgg3004()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG7005
                        // Why: g
                        if (x < 0) throw new System.ArgumentException();
                    }
                }
                """;
            var diagnostics = await ProbeRun.RunAsync(source, ProbeAnalyzer.OnIfConditions("UGG3102")).ConfigureAwait(true);
            ProbeRun.AssertIds(diagnostics, "UGG3004", "UGG3102");
            Assert.Contains("unknown ID ('UGG7005')", ProbeRun.MessageOf(diagnostics, "UGG3004"), System.StringComparison.Ordinal);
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
