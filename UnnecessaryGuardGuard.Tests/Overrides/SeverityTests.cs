using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.OverrideComments
{
    /// <summary>
    /// Spec 5a: a project chooses a finding's severity (error, warning, suggestion) and no setting hides it; warnings-as-errors
    /// raises warnings; Class 1 and 2 are always errors; spec 5, locked mode: a silent narrowing is at least a warning.
    /// </summary>
    public sealed class SeverityTests
    {
        // A skip over the method's own constants (UGG3105, silent, a checked loss), a refuse (UGG3101, loud), an untyped read (UGG4002) and a guard that never fires (UGG1001).
        private const string Members =
            "public void Skip(int? only) { int[] sizes = [16, 64]; foreach (int size in sizes) { if (only is not null && only.Value != size) continue; Use(); } }\n"
            + "public void Refuse(int x) { if (x < 0) throw new ArgumentException(); Use(); }\n"
            + "public string? Read(object o) => o.ToString();\n"
            + "public void Twice(int x) { if (x < 0) throw new ArgumentException(); Use(); if (x < 0) throw new ArgumentException(); }\n";

        public static TheoryData<string, string, DiagnosticSeverity> Requests() => new()
        {
            { "dotnet_diagnostic.UGG3105.severity = error", "UGG3105", DiagnosticSeverity.Error },
            { "dotnet_diagnostic.UGG3105.severity = warning", "UGG3105", DiagnosticSeverity.Warning },
            { "dotnet_diagnostic.UGG3105.severity = suggestion", "UGG3105", DiagnosticSeverity.Warning },
            { "dotnet_diagnostic.UGG3105.severity = silent", "UGG3105", DiagnosticSeverity.Warning },
            { "dotnet_diagnostic.UGG3105.severity = none", "UGG3105", DiagnosticSeverity.Warning },
            { "dotnet_diagnostic.UGG4002.severity = warning", "UGG4002", DiagnosticSeverity.Warning },
            { "dotnet_diagnostic.UGG4002.severity = none", "UGG4002", DiagnosticSeverity.Info },
            { "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = error", "UGG3105", DiagnosticSeverity.Error },
            { "dotnet_analyzer_diagnostic.severity = none", "UGG3105", DiagnosticSeverity.Warning },
            { "dotnet_analyzer_diagnostic.severity = none", "UGG4002", DiagnosticSeverity.Info },
            { "dotnet_diagnostic.UGG1001.severity = none", "UGG1001", DiagnosticSeverity.Error },
            // A setting for a removed ID does no harm.
            { "dotnet_diagnostic.UGG7005.severity = error", "UGG3105", DiagnosticSeverity.Warning },
            { "dotnet_analyzer_diagnostic.severity = suggestion", "UGG1001", DiagnosticSeverity.Error },
            { "dotnet_diagnostic.UGG3105.severity = error\ndotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = none", "UGG3105", DiagnosticSeverity.Error },
        };

        [Fact]
        public async Task WithoutSettingsNarrowingsAreWarningsAndOtherFindingsErrorsAsync()
        {
            var severities = await SeveritiesAsync(HarnessOptions.Default).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, severities["UGG3105"]);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG4002"]);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG1001"]);
        }

        [Theory]
        [MemberData(nameof(Requests))]
        public async Task TheChosenSeverityIsAppliedAndNeverHidesAFindingInLockedModeAsync(string config, string id, DiagnosticSeverity expected)
        {
            var severities = await SeveritiesAsync(new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = config }).ConfigureAwait(true);
            Assert.Equal(expected, severities[id]);
        }

        [Theory]
        [InlineData(ReportDiagnostic.Suppress, DiagnosticSeverity.Warning)]
        [InlineData(ReportDiagnostic.Hidden, DiagnosticSeverity.Warning)]
        [InlineData(ReportDiagnostic.Error, DiagnosticSeverity.Error)]
        public async Task ARulesetOrNoWarnIsAppliedAndNeverHidesAFindingInLockedModeAsync(ReportDiagnostic option, DiagnosticSeverity expected)
        {
            var options = new HarnessOptions { NarrowingLocked = true, SpecificDiagnosticOptions = new Dictionary<string, ReportDiagnostic>(StringComparer.Ordinal) { ["UGG3105"] = option } };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(expected, severities["UGG3105"]);
        }

        [Fact]
        public async Task TreatWarningsAsErrorsRaisesEveryWarningAsync()
        {
            var severities = await SeveritiesAsync(new HarnessOptions { TreatWarningsAsErrors = true }).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3105"]);
        }

        [Fact]
        public async Task WarningsNotAsErrorsKeepsTheNamedIdAWarningAsync()
        {
            var severities = await SeveritiesAsync(new HarnessOptions { TreatWarningsAsErrors = true, WarningsNotAsErrors = "CS1591;UGG3105" }).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, severities["UGG3105"]);
        }

        [Fact]
        public async Task WarningsAsErrorsRaisesTheNamedIdOnlyAsync()
        {
            var severities = await SeveritiesAsync(new HarnessOptions { WarningsAsErrors = "UGG3105" }).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3105"]);
        }

        [Fact]
        public async Task WarningsAsErrorsDoesNotRaiseASuggestionAsync()
        {
            var options = new HarnessOptions { TreatWarningsAsErrors = true, AnalyzerConfig = "dotnet_diagnostic.UGG3105.severity = suggestion" };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Info, severities["UGG3105"]);
        }

        [Fact]
        public async Task LockedModeKeepsASilentNarrowingAtLeastAWarningAsync()
        {
            var options = new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = "dotnet_analyzer_diagnostic.severity = none" };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, severities["UGG3105"]);
        }

        [Fact]
        public async Task LockedModeFollowsWarningsAsErrorsAsync()
        {
            var options = new HarnessOptions { NarrowingLocked = true, TreatWarningsAsErrors = true, AnalyzerConfig = "dotnet_diagnostic.UGG3105.severity = none" };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3105"]);
        }

        [Fact]
        public async Task LockedModeKeepsARequestToRaiseAsync()
        {
            var options = new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = "dotnet_diagnostic.UGG3105.severity = error" };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3105"]);
        }

        [Fact]
        public async Task APragmaDoesNotHideANarrowingInLockedModeAsync()
        {
            const string members = "public void Skip(int? only)\n{\n    int[] sizes = [16, 64];\n    foreach (int size in sizes)\n    {\n#pragma warning disable UGG3105\n        if (only is not null && only.Value != size) continue;\n#pragma warning restore UGG3105\n        Use();\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(new HarnessOptions { NarrowingLocked = true }, null, Wrap(members)).ConfigureAwait(true);
            var skip = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.False(skip.IsSuppressed);
            Assert.Equal(DiagnosticSeverity.Warning, skip.Severity);
        }

        [Fact]
        public async Task ASuppressMessageAttributeDoesNotHideANarrowingInLockedModeAsync()
        {
            const string members = "[System.Diagnostics.CodeAnalysis.SuppressMessage(\"UnnecessaryGuardGuard.Narrowing.Silent\", \"UGG3105\")]\npublic void Skip(int x) { if (x < 0) return; Use(); }\n";
            var diagnostics = await AnalyzerHarness.RunAsync(new HarnessOptions { NarrowingLocked = true }, null, Wrap(members)).ConfigureAwait(true);
            var skip = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.False(skip.IsSuppressed);
        }

        [Fact]
        public async Task TheTierWordStartsTheMessageAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Members)).ConfigureAwait(true);
            Assert.StartsWith("[silent narrowing] ", Message(diagnostics, "UGG3105"), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheSummaryCountsTheNarrowingsByKindAndTraceAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Members)).ConfigureAwait(true);
            Assert.Contains("silent narrowings reported: skip 1; narrowings that leave a record: throws 3; assertions: 0;", Message(diagnostics, DiagnosticIds.Summary), StringComparison.Ordinal);
        }

        [Fact]
        public async Task WarningsNotAsErrorsWithCompilerSpecificWarnDoesNotDowngradeAnErrorOrCategoryRaiseAsync()
        {
            // MSBuild passes /warnaserror-:ID alongside WarningsNotAsErrors, setting SpecificDiagnosticOptions[ID] = Warn.
            var options = new HarnessOptions
            {
                NarrowingLocked = true,
                TreatWarningsAsErrors = true,
                WarningsNotAsErrors = "UGG4002;UGG3105",
                SpecificDiagnosticOptions = new Dictionary<string, ReportDiagnostic>(StringComparer.Ordinal)
                {
                    ["UGG4002"] = ReportDiagnostic.Warn,
                    ["UGG3105"] = ReportDiagnostic.Warn,
                },
                AnalyzerConfig = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = error",
            };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG4002"]);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3105"]);
        }

        [Fact]
        public async Task WarningsAsErrorsWithCompilerSpecificErrorDoesNotRaiseACategorySuggestionInLockedModeAsync()
        {
            // MSBuild passes /warnaserror+:ID alongside WarningsAsErrors, setting SpecificDiagnosticOptions[ID] = Error.
            var options = new HarnessOptions
            {
                NarrowingLocked = true,
                WarningsAsErrors = "UGG4002",
                SpecificDiagnosticOptions = new Dictionary<string, ReportDiagnostic>(StringComparer.Ordinal)
                {
                    ["UGG4002"] = ReportDiagnostic.Error,
                },
                AnalyzerConfig = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.severity = suggestion",
            };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Info, severities["UGG4002"]);
        }

        [Fact]
        public async Task WarningLevelZeroAndGeneralSuppressDoNotHideANarrowingAsync()
        {
            var options = new HarnessOptions
            {
                NarrowingLocked = true,
                WarningLevel = 0,
                GeneralDiagnosticOption = ReportDiagnostic.Suppress,
            };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Wrap(Members)).ConfigureAwait(true);
            var skip = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.False(skip.IsSuppressed);
            Assert.Equal(DiagnosticSeverity.Warning, skip.Severity);
        }

        [Fact]
        public async Task CompilerGeneralErrorOptionRaisesWarningsUnlessExemptAsync()
        {
            var options = new HarnessOptions
            {
                GeneralDiagnosticOption = ReportDiagnostic.Error,
                SpecificDiagnosticOptions = new Dictionary<string, ReportDiagnostic>(StringComparer.Ordinal)
                {
                    ["UGG3105"] = ReportDiagnostic.Warn,
                },
            };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, severities["UGG3105"]);
        }

        [Fact]
        public async Task LockedModeListsEveryTracelessNarrowingIncludingDropsAsInfoAsync()
        {
            const string allKinds =
                "public void Refuse(int x) { if (x < 0) throw new ArgumentException(); Use(); }\n"
                + "public bool Reject(int x) { if (x < 0) return false; Use(); return true; }\n"
                + "public int Replace(int x) { if (x < 0) return 0; Use(); return x; }\n"
                + "public int Clamp(int x, int hi) => Math.Clamp(x, 0, hi);\n"
                + "public void Skip(int x) { if (x < 0) return; Use(); }\n"
                + "public void Swallow() { try { Use(); } catch (InvalidOperationException) { } }\n"
                + "private static int _cap;\n"
                + "public int SwallowFallback(int b) { int v; try { v = checked(_cap * 2); } catch (OverflowException) { v = b; } Use(); return v; }\n"
                + "public void Drop(int[] xs, System.Func<int, bool> skip) { foreach (var x in xs) { if (skip(x)) continue; Use(); } }\n";
            var options = new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = "dotnet_analyzer_diagnostic.severity = none" };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Wrap(allKinds)).ConfigureAwait(true);
            foreach (var silentId in new[] { "UGG3103", "UGG3104", "UGG3105", "UGG3002" })
            {
                Assert.Equal(DiagnosticSeverity.Info, Assert.Single(diagnostics, d => string.Equals(d.Id, silentId, StringComparison.Ordinal)).Severity);
            }

            // Two swallows. The empty catch only leaves, a proven silent loss: a Warning (swallow ruling, 21 Dec; CC-0940, recorded verdict RIGHT).
            // The catch that assigns a fallback from a field nothing in the code writes is unproven: Info (CC-0923/0930, recorded verdict INFO).
            var swallows = diagnostics.Where(d => string.Equals(d.Id, "UGG3106", StringComparison.Ordinal)).ToList();
            Assert.Equal(2, swallows.Count);
            Assert.Single(swallows, d => d.Severity == DiagnosticSeverity.Warning);
            Assert.Single(swallows, d => d.Severity == DiagnosticSeverity.Info);
        }

        private const string LimitsMembers = "public void M(System.Collections.Generic.IEnumerable<int> seq) { var r = seq.Take(16); }\n";

        private static readonly Dictionary<string, (HarnessOptions Options, DiagnosticSeverity Expected)> LimitsRouteTable = new(StringComparer.Ordinal)
        {
                        ["id suggestion"] = (new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGG7001.severity = suggestion" }, DiagnosticSeverity.Warning),
                        ["id none"] = (new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGG7001.severity = none" }, DiagnosticSeverity.Warning),
                        ["id silent"] = (new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGG7001.severity = silent" }, DiagnosticSeverity.Warning),
                        ["category"] = (new HarnessOptions { AnalyzerConfig = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.severity = none" }, DiagnosticSeverity.Warning),
                        ["bulk"] = (new HarnessOptions { AnalyzerConfig = "dotnet_analyzer_diagnostic.severity = none" }, DiagnosticSeverity.Warning),
                        ["ruleset suppress"] = (new HarnessOptions { SpecificDiagnosticOptions = Specific("UGG7001", ReportDiagnostic.Suppress) }, DiagnosticSeverity.Warning),
                        ["ruleset hidden"] = (new HarnessOptions { SpecificDiagnosticOptions = Specific("UGG7001", ReportDiagnostic.Hidden) }, DiagnosticSeverity.Warning),
                        ["TreatWarningsAsErrors"] = (new HarnessOptions { TreatWarningsAsErrors = true }, DiagnosticSeverity.Error),
                        ["WarningsAsErrors"] = (new HarnessOptions { WarningsAsErrors = "UGG7001" }, DiagnosticSeverity.Error),
                        ["WarningsNotAsErrors"] = (new HarnessOptions { TreatWarningsAsErrors = true, WarningsNotAsErrors = "UGG7001" }, DiagnosticSeverity.Warning),
                        ["id warning"] = (new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGG7001.severity = warning" }, DiagnosticSeverity.Warning),
                        ["no request"] = (HarnessOptions.Default, DiagnosticSeverity.Error),
        };

        public static TheoryData<string> LimitsRoutes() => new(LimitsRouteTable.Keys);

        public static TheoryData<string> StaleRoutes() => new(StaleRouteTable.Keys);

        [Theory]
        [MemberData(nameof(LimitsRoutes))]
        public async Task ALimitsFindingIsAtLeastAWarningInLockedModeAsync(string route)
        {
            var (options, expected) = LimitsRouteTable[route];
            var diagnostics = await AnalyzerHarness.RunAsync(options with { NarrowingLocked = true }, null, Limits.LimitsTestSupport.Wrap(LimitsMembers)).ConfigureAwait(true);
            var finding = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
            Assert.True(expected == finding.Severity, route + ": " + finding.Severity);
            Assert.False(finding.IsSuppressed);
        }

        [Fact]
        public async Task ALimitsFindingIsReportedAtWarningWhenNoWarnNamesItInLockedModeAsync()
        {
            var options = new HarnessOptions { NarrowingLocked = true, SpecificDiagnosticOptions = Specific("UGG7001", ReportDiagnostic.Suppress), WarningLevel = 0 };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Limits.LimitsTestSupport.Wrap(LimitsMembers)).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).Severity);
        }

        private static readonly Dictionary<string, HarnessOptions> StaleRouteTable = new(StringComparer.Ordinal)
        {
                        ["id suggestion"] = new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGG3004.severity = suggestion" },
                        ["id none"] = new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGG3004.severity = none" },
                        ["id silent"] = new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGG3004.severity = silent" },
                        ["category"] = new HarnessOptions { AnalyzerConfig = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.severity = none" },
                        ["bulk"] = new HarnessOptions { AnalyzerConfig = "dotnet_analyzer_diagnostic.severity = none" },
                        ["ruleset suppress"] = new HarnessOptions { SpecificDiagnosticOptions = Specific("UGG3004", ReportDiagnostic.Suppress) },
                        ["ruleset hidden"] = new HarnessOptions { SpecificDiagnosticOptions = Specific("UGG3004", ReportDiagnostic.Hidden) },
                        ["ruleset warn"] = new HarnessOptions { SpecificDiagnosticOptions = Specific("UGG3004", ReportDiagnostic.Warn) },
                        ["id warning"] = new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGG3004.severity = warning" },
                        ["WarningsNotAsErrors"] = new HarnessOptions { TreatWarningsAsErrors = true, WarningsNotAsErrors = "UGG3004" },
        };

        [Theory]
        [MemberData(nameof(StaleRoutes))]
        public async Task AStaleOverrideIsAlwaysAnErrorInLockedModeAsync(string route)
        {
            var options = StaleRouteTable[route] with { NarrowingLocked = true };
            const string members = "public void M(int x)\n{\n// UGG override: UGG1002\n// Why: nothing is reported here\nint y = x;\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Limits.LimitsTestSupport.Wrap(members)).ConfigureAwait(true);
            var finding = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
            Assert.True(finding.Severity == DiagnosticSeverity.Error, route + ": " + finding.Severity);
        }

        [Fact]
        public async Task AMultiIdOverrideReportsOnlyTheIdThatNoLongerFiresAsync()
        {
            const string members =
                "public void M(System.Collections.Generic.IEnumerable<int> seq)\n{\n"
                + "// UGG override: UGG3103, UGG7001\n// Why: the format fixes the size.\n"
                + "var r = seq.Take(16);\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Limits.LimitsTestSupport.Wrap(members)).ConfigureAwait(true);
            var stale = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
            var message = stale.GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("UGG3103", message, StringComparison.Ordinal);
            Assert.DoesNotContain("UGG7001", message, StringComparison.Ordinal);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ASingleIdOverrideThatMatchesNothingGivesAStaleOverrideAsync()
        {
            const string members =
                "public void M(System.Collections.Generic.IEnumerable<int> seq)\n{\n"
                + "// UGG override: UGG7001\n// Why: nothing fires here.\n"
                + "var r = seq.Count();\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Limits.LimitsTestSupport.Wrap(members)).ConfigureAwait(true);
            var stale = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
            Assert.Contains("UGG7001", stale.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        private static Dictionary<string, ReportDiagnostic> Specific(string id, ReportDiagnostic value) =>
            new(StringComparer.Ordinal) { [id] = value };

        private static string Message(IEnumerable<Diagnostic> diagnostics, string id) =>
            diagnostics.First(d => string.Equals(d.Id, id, StringComparison.Ordinal)).GetMessage(System.Globalization.CultureInfo.InvariantCulture);

        private static async Task<IReadOnlyDictionary<string, DiagnosticSeverity>> SeveritiesAsync(HarnessOptions options)
        {
            ImmutableArray<Diagnostic> diagnostics = await AnalyzerHarness.RunAsync(options, null, Wrap(Members)).ConfigureAwait(true);
            var severities = new Dictionary<string, DiagnosticSeverity>(StringComparer.Ordinal);
            foreach (var group in diagnostics.Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal)).GroupBy(d => d.Id, StringComparer.Ordinal))
            {
                var distinct = group.Select(d => d.Severity).Distinct().ToList();
                Assert.True(distinct.Count == 1, group.Key + " is reported at more than one severity");
                severities[group.Key] = distinct[0];
            }

            return severities;
        }
    }
}
