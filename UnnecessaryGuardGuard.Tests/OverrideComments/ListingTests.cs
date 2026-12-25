using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Overrides;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.OverrideComments
{
    public sealed class ListingTests
    {
        private const string Source = """
            class C
            {
                void M(int x)
                {
                    // UGG override: UGG1002, UGG2001
                    // Why: reason one
                    if (x > 0) { }
                }
            }
            """;

        private static readonly Dictionary<string, ReportDiagnostic> OnlyUggo1002 = new(StringComparer.Ordinal) { ["UGGO1002"] = ReportDiagnostic.Warn };

        private static readonly string[] BothIds = { "UGGO1002", "UGGO2001" };

        private static readonly Dictionary<string, ReportDiagnostic> BothOn = new(StringComparer.Ordinal)
        {
            ["UGGO1002"] = ReportDiagnostic.Warn,
            ["UGGO2001"] = ReportDiagnostic.Warn,
        };

        private static Task<ImmutableArray<Diagnostic>> RunListingAsync(HarnessOptions options, string source = Source) =>
            AnalyzerHarness.RunAsync(options, new OverrideListingAnalyzer(), source);

        private static IEnumerable<Diagnostic> Listed(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics.Where(d => d.Id.StartsWith("UGGO", StringComparison.Ordinal));

        [Fact]
        public async Task WithoutConfigurationEveryListingDiagnosticIsASuggestion()
        {
            var diagnostics = await RunListingAsync(HarnessOptions.Default).ConfigureAwait(true);
            Assert.Equal(2, diagnostics.Length);
            Assert.All(diagnostics, d => Assert.Equal(DiagnosticSeverity.Info, d.Severity));
        }

        [Fact]
        public async Task WarningsAsErrorsAndLockedModeNeverRaiseListingSuggestionsToErrors()
        {
            var options = new HarnessOptions
            {
                TreatWarningsAsErrors = true,
                NarrowingLocked = true,
                GeneralDiagnosticOption = ReportDiagnostic.Error,
            };
            var diagnostics = await RunListingAsync(options).ConfigureAwait(true);
            Assert.Equal(2, diagnostics.Length);
            Assert.All(diagnostics, d => Assert.Equal(DiagnosticSeverity.Info, d.Severity));
        }

        [Fact]
        public void EveryListingDescriptorIsAConfigurableSuggestionThatIsEnabled()
        {
            Assert.All(ListingDescriptors.All, d =>
            {
                Assert.Equal(DiagnosticSeverity.Info, d.DefaultSeverity);
                Assert.True(d.IsEnabledByDefault);
                Assert.DoesNotContain(WellKnownDiagnosticTags.NotConfigurable, d.CustomTags, StringComparer.Ordinal);
                Assert.DoesNotContain(WellKnownDiagnosticTags.Compiler, d.CustomTags, StringComparer.Ordinal);
            });
        }

        [Fact]
        public async Task AClassSwitchedOnThroughACategorySeverityRaisesItsIdsOnly()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG1002, UGG3103
                        // Why: reason one
                        if (x > 0) { }
                    }
                }
                """;
            var options = new HarnessOptions { AnalyzerConfig = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Overrides.Class1.severity = warning" };
            var diagnostics = await RunListingAsync(options, source).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, Assert.Single(diagnostics, d => string.Equals(d.Id, "UGGO1002", StringComparison.Ordinal)).Severity);
            Assert.Equal(DiagnosticSeverity.Info, Assert.Single(diagnostics, d => string.Equals(d.Id, "UGGO3103", StringComparison.Ordinal)).Severity);
        }

        [Fact]
        public async Task OneIdSwitchedOnThroughAnEditorconfigSeverityIsRaisedWhileAnotherStaysASuggestion()
        {
            var options = new HarnessOptions { AnalyzerConfig = "dotnet_diagnostic.UGGO1002.severity = warning" };
            var diagnostics = await RunListingAsync(options).ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Warning, Assert.Single(diagnostics, d => string.Equals(d.Id, "UGGO1002", StringComparison.Ordinal)).Severity);
            Assert.Equal(DiagnosticSeverity.Info, Assert.Single(diagnostics, d => string.Equals(d.Id, "UGGO2001", StringComparison.Ordinal)).Severity);
        }

        [Fact]
        public async Task OneIdSwitchedOnIsListedAtTheHeaderWhileAnotherStaysASuggestion()
        {
            var options = new HarnessOptions { SpecificDiagnosticOptions = OnlyUggo1002 };
            var diagnostics = (await RunListingAsync(options).ConfigureAwait(true)).Where(d => d.Severity == DiagnosticSeverity.Warning).ToList();
            var listed = Assert.Single(diagnostics);
            Assert.Equal("UGGO1002", listed.Id);
            Assert.Equal(DiagnosticSeverity.Warning, listed.Severity);
            Assert.Equal("Override of UGG1002: reason one", listed.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
            Assert.Equal(Source.IndexOf("// UGG override:", StringComparison.Ordinal), listed.Location.SourceSpan.Start);
        }

        [Fact]
        public async Task ABlockNamingTwoIdsGivesTwoWarningsWhenBothAreOn()
        {
            var options = new HarnessOptions { SpecificDiagnosticOptions = BothOn };
            var diagnostics = await RunListingAsync(options).ConfigureAwait(true);
            Assert.Equal(BothIds, diagnostics.Select(d => d.Id).OrderBy(id => id, StringComparer.Ordinal), StringComparer.Ordinal);
            Assert.All(diagnostics, d => Assert.Equal(DiagnosticSeverity.Warning, d.Severity));
        }

        [Fact]
        public async Task ABlockWithoutAReasonLineSaysSo()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG1002
                        // other text
                        if (x > 0) { }
                    }
                }
                """;
            var options = new HarnessOptions { SpecificDiagnosticOptions = OnlyUggo1002 };
            var diagnostics = await RunListingAsync(options, source).ConfigureAwait(true);
            var listed = Assert.Single(diagnostics);
            Assert.Equal("Override of UGG1002: (no reason line)", listed.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        }

        [Fact]
        public async Task UnknownAndNonOverridableIdsListNothing()
        {
            const string source = """
                class C
                {
                    void M(int x)
                    {
                        // UGG override: UGG7777, UGG3003, UGG9001
                        // Why: not listed
                        if (x > 0) { }
                    }
                }
                """;
            var all = ListingDescriptors.All.ToDictionary(d => d.Id, _ => ReportDiagnostic.Warn, StringComparer.Ordinal);
            var diagnostics = await RunListingAsync(new HarnessOptions { SpecificDiagnosticOptions = all }, source).ConfigureAwait(true);
            Assert.Empty(Listed(diagnostics));
        }

        [Fact]
        public async Task TheMainAnalyzerReportsTheSameWithOrWithoutTheListingAnalyzer()
        {
            var options = new HarnessOptions { SpecificDiagnosticOptions = BothOn, OwnReferences = true };
            var alone = await AnalyzerHarness.RunAsync(options, new UggAnalyzer(), Source).ConfigureAwait(true);
            var together = await AnalyzerHarness.RunAsync(
                options,
                ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(), new OverrideListingAnalyzer()),
                Source).ConfigureAwait(true);

            Assert.Equal(2, Listed(together).Count());
            Assert.Empty(Listed(alone));
            Assert.Equal(Summarize(alone), Summarize(together.Where(d => !d.Id.StartsWith("UGGO", StringComparison.Ordinal))), StringComparer.Ordinal);
            Assert.Contains(alone, d => string.Equals(d.Id, "UGG3004", StringComparison.Ordinal));
        }

        private static IEnumerable<string> Summarize(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics.Select(d => d.Id + "@" + d.Location.SourceSpan.Start + ":" + d.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
    }
}
