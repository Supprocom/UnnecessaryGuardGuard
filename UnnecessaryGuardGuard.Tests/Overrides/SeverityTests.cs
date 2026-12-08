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
        // A skip (UGG3105, silent), a refuse (UGG3101, loud), an untyped read (UGG4002) and a guard that never fires (UGG1001).
        private const string Members =
            "public void Skip(int x) { if (x < 0) return; Use(); }\n"
            + "public void Refuse(int x) { if (x < 0) throw new ArgumentException(); Use(); }\n"
            + "public string? Read(object o) => o.ToString();\n"
            + "public void Twice(int x) { if (x < 0) throw new ArgumentException(); Use(); if (x < 0) throw new ArgumentException(); }\n";

        public static TheoryData<string, string, DiagnosticSeverity> Requests() => new()
        {
            { "dotnet_diagnostic.UGG3105.severity = error", "UGG3105", DiagnosticSeverity.Error },
            { "dotnet_diagnostic.UGG3105.severity = warning", "UGG3105", DiagnosticSeverity.Warning },
            { "dotnet_diagnostic.UGG3105.severity = suggestion", "UGG3105", DiagnosticSeverity.Info },
            { "dotnet_diagnostic.UGG3105.severity = silent", "UGG3105", DiagnosticSeverity.Info },
            { "dotnet_diagnostic.UGG3105.severity = none", "UGG3105", DiagnosticSeverity.Info },
            { "dotnet_diagnostic.UGG4002.severity = warning", "UGG4002", DiagnosticSeverity.Warning },
            { "dotnet_diagnostic.UGG4002.severity = none", "UGG4002", DiagnosticSeverity.Info },
            { "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = error", "UGG3105", DiagnosticSeverity.Error },
            { "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = error", "UGG3101", DiagnosticSeverity.Warning },
            { "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Loud.severity = none", "UGG3101", DiagnosticSeverity.Info },
            { "dotnet_analyzer_diagnostic.severity = none", "UGG3105", DiagnosticSeverity.Info },
            { "dotnet_analyzer_diagnostic.severity = none", "UGG4002", DiagnosticSeverity.Info },
            { "dotnet_analyzer_diagnostic.severity = error", "UGG3101", DiagnosticSeverity.Error },
            { "dotnet_diagnostic.UGG1001.severity = none", "UGG1001", DiagnosticSeverity.Error },
            { "dotnet_analyzer_diagnostic.severity = suggestion", "UGG1001", DiagnosticSeverity.Error },
            { "dotnet_diagnostic.UGG3105.severity = error\ndotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = none", "UGG3105", DiagnosticSeverity.Error },
        };

        [Fact]
        public async Task WithoutSettingsNarrowingsAreWarningsAndOtherFindingsErrorsAsync()
        {
            var severities = await SeveritiesAsync(HarnessOptions.Default).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, severities["UGG3105"]);
            Assert.Equal(DiagnosticSeverity.Warning, severities["UGG3101"]);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG4002"]);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG1001"]);
        }

        [Theory]
        [MemberData(nameof(Requests))]
        public async Task TheChosenSeverityIsAppliedAndNeverHidesAFindingAsync(string config, string id, DiagnosticSeverity expected)
        {
            var severities = await SeveritiesAsync(new HarnessOptions { AnalyzerConfig = config }).ConfigureAwait(true);
            Assert.Equal(expected, severities[id]);
        }

        [Theory]
        [InlineData(ReportDiagnostic.Suppress, DiagnosticSeverity.Info)]
        [InlineData(ReportDiagnostic.Hidden, DiagnosticSeverity.Info)]
        [InlineData(ReportDiagnostic.Error, DiagnosticSeverity.Error)]
        public async Task ARulesetOrNoWarnIsAppliedAndNeverHidesAFindingAsync(ReportDiagnostic option, DiagnosticSeverity expected)
        {
            var options = new HarnessOptions { SpecificDiagnosticOptions = new Dictionary<string, ReportDiagnostic>(StringComparer.Ordinal) { ["UGG3105"] = option } };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(expected, severities["UGG3105"]);
        }

        [Fact]
        public async Task TreatWarningsAsErrorsRaisesEveryWarningAsync()
        {
            var severities = await SeveritiesAsync(new HarnessOptions { TreatWarningsAsErrors = true }).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3105"]);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3101"]);
        }

        [Fact]
        public async Task WarningsNotAsErrorsKeepsTheNamedIdAWarningAsync()
        {
            var severities = await SeveritiesAsync(new HarnessOptions { TreatWarningsAsErrors = true, WarningsNotAsErrors = "CS1591;UGG3105" }).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, severities["UGG3105"]);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3101"]);
        }

        [Fact]
        public async Task WarningsAsErrorsRaisesTheNamedIdOnlyAsync()
        {
            var severities = await SeveritiesAsync(new HarnessOptions { WarningsAsErrors = "UGG3105" }).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3105"]);
            Assert.Equal(DiagnosticSeverity.Warning, severities["UGG3101"]);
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
            Assert.Equal(DiagnosticSeverity.Info, severities["UGG3101"]);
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
        public async Task APragmaDoesNotHideANarrowingAsync()
        {
            const string members = "public void Skip(int x)\n{\n#pragma warning disable UGG3105\n    if (x < 0) return;\n#pragma warning restore UGG3105\n    Use();\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var skip = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.False(skip.IsSuppressed);
            Assert.Equal(DiagnosticSeverity.Warning, skip.Severity);
        }

        [Fact]
        public async Task ASuppressMessageAttributeDoesNotHideANarrowingAsync()
        {
            const string members = "[System.Diagnostics.CodeAnalysis.SuppressMessage(\"UnnecessaryGuardGuard.Narrowing.Silent\", \"UGG3105\")]\npublic void Skip(int x) { if (x < 0) return; Use(); }\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var skip = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal));
            Assert.False(skip.IsSuppressed);
        }

        [Fact]
        public async Task TheTierWordStartsTheMessageAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Members)).ConfigureAwait(true);
            Assert.StartsWith("[silent narrowing] ", Message(diagnostics, "UGG3105"), StringComparison.Ordinal);
            Assert.StartsWith("[loud narrowing] ", Message(diagnostics, "UGG3101"), StringComparison.Ordinal);
        }

        [Fact]
        public async Task TheSummaryCountsTheNarrowingsByTierAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Members)).ConfigureAwait(true);
            Assert.Contains("narrowings: loud 3, silent 1;", Message(diagnostics, DiagnosticIds.Summary), StringComparison.Ordinal);
        }

        [Fact]
        public async Task WarningsNotAsErrorsWithCompilerSpecificWarnDoesNotDowngradeAnErrorOrCategoryRaiseAsync()
        {
            // MSBuild passes /warnaserror-:ID alongside WarningsNotAsErrors, setting SpecificDiagnosticOptions[ID] = Warn.
            var options = new HarnessOptions
            {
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
        public async Task WarningsAsErrorsWithCompilerSpecificErrorDoesNotRaiseACategorySuggestionAsync()
        {
            // MSBuild passes /warnaserror+:ID alongside WarningsAsErrors, setting SpecificDiagnosticOptions[ID] = Error.
            var options = new HarnessOptions
            {
                WarningsAsErrors = "UGG3105",
                SpecificDiagnosticOptions = new Dictionary<string, ReportDiagnostic>(StringComparer.Ordinal)
                {
                    ["UGG3105"] = ReportDiagnostic.Error,
                },
                AnalyzerConfig = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Narrowing.Silent.severity = suggestion",
            };
            var severities = await SeveritiesAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Info, severities["UGG3105"]);
        }

        [Fact]
        public async Task WarningLevelZeroAndGeneralSuppressDoNotHideANarrowingAsync()
        {
            var options = new HarnessOptions
            {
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
            Assert.Equal(DiagnosticSeverity.Error, severities["UGG3101"]);
        }

        [Fact]
        public async Task LockedModeLocksEverySilentNarrowingIncludingDropsAndLeavesLoudNarrowingsConfigurableAsync()
        {
            const string allKinds =
                "public void Refuse(int x) { if (x < 0) throw new ArgumentException(); Use(); }\n"
                + "public bool Reject(int x) { if (x < 0) return false; Use(); return true; }\n"
                + "public int Replace(int x) { if (x < 0) return 0; Use(); return x; }\n"
                + "public int Clamp(int x, int hi) => Math.Clamp(x, 0, hi);\n"
                + "public void Skip(int x) { if (x < 0) return; Use(); }\n"
                + "public void Swallow() { try { Use(); } catch (InvalidOperationException) { } }\n"
                + "public void Drop(int[] xs, System.Func<int, bool> skip) { foreach (var x in xs) { if (skip(x)) continue; Use(); } }\n";
            var options = new HarnessOptions { NarrowingLocked = true, AnalyzerConfig = "dotnet_analyzer_diagnostic.severity = none" };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Wrap(allKinds)).ConfigureAwait(true);
            foreach (var silentId in new[] { "UGG3103", "UGG3104", "UGG3105", "UGG3106", "UGG3002" })
            {
                Assert.Equal(DiagnosticSeverity.Warning, Assert.Single(diagnostics, d => string.Equals(d.Id, silentId, StringComparison.Ordinal)).Severity);
            }

            foreach (var loudId in new[] { "UGG3101", "UGG3102" })
            {
                Assert.Equal(DiagnosticSeverity.Info, Assert.Single(diagnostics, d => string.Equals(d.Id, loudId, StringComparison.Ordinal)).Severity);
            }
        }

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
