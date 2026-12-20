using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Overrides;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RouteRule
{
    /// <summary>
    /// The Info UGG1004 is an Info by default. A project may raise it, by its ID or through the one category every route and smell Info shares;
    /// nothing lowers it below an Info or hides it. The override listing IDs keep their own categories.
    /// </summary>
    [Trait("Area", "RouteRule")]
    public sealed class RouteInfoSeverityTests
    {
        private const string Category = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Uncertainty.severity";

        private static string Source { get; } = RouteRuleRows.All.Single(row => string.Equals(row.Name, "unresolved-delegate/G3-proves", StringComparison.Ordinal)).Source
            + "class Listed\n{\n    void M(int x)\n    {\n        // UGG override: UGG1002\n        // Why: a reason\n        if (x > 0) { }\n    }\n}\n";

        private static async Task<ImmutableArray<Diagnostic>> RunAsync(string? config, bool locked = false)
        {
            var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(), new OverrideListingAnalyzer());
            return await AnalyzerHarness.RunAsync(new HarnessOptions { AnalyzerConfig = config, NarrowingLocked = locked }, analyzers, Source).ConfigureAwait(false);
        }

        [Theory]
        [InlineData(null, DiagnosticSeverity.Info)]
        [InlineData(Category + " = error", DiagnosticSeverity.Error)]
        [InlineData(Category + " = warning", DiagnosticSeverity.Warning)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = error", DiagnosticSeverity.Error)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = warning", DiagnosticSeverity.Warning)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = none", DiagnosticSeverity.Info)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = silent", DiagnosticSeverity.Info)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = suggestion", DiagnosticSeverity.Info)]
        [InlineData(Category + " = none", DiagnosticSeverity.Info)]
        [InlineData("dotnet_analyzer_diagnostic.severity = none", DiagnosticSeverity.Info)]
        public async Task InLockedModeAProjectMayRaiseTheInfoAndNeverLowerItAsync(string? config, DiagnosticSeverity expected)
        {
            var diagnostics = await RunAsync(config, locked: true).ConfigureAwait(true);
            Diagnostic info = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal));
            Assert.Equal(expected, info.Severity);
        }

        [Theory]
        [InlineData(Category + " = error", DiagnosticSeverity.Error)]
        [InlineData(Category + " = warning", DiagnosticSeverity.Warning)]
        [InlineData(Category + " = suggestion", DiagnosticSeverity.Info)]
        [InlineData(Category + " = silent", DiagnosticSeverity.Hidden)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = error", DiagnosticSeverity.Error)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = warning", DiagnosticSeverity.Warning)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = suggestion", DiagnosticSeverity.Info)]
        [InlineData("dotnet_diagnostic.UGG1004.severity = silent", DiagnosticSeverity.Hidden)]
        public async Task WithoutLockedModeTheInfoHonoursARaisingAndALoweringSettingAsync(string config, DiagnosticSeverity expected)
        {
            var diagnostics = await RunAsync(config, locked: false).ConfigureAwait(true);
            Diagnostic info = Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal));
            Assert.Equal(expected, info.Severity);
        }

        [Theory]
        [InlineData(Category + " = none")]
        [InlineData("dotnet_diagnostic.UGG1004.severity = none")]
        [InlineData("dotnet_analyzer_diagnostic.severity = none")]
        public async Task WithoutLockedModeTheInfoHonoursNoneAsync(string config)
        {
            var diagnostics = await RunAsync(config, locked: false).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal));
        }

        [Fact]
        public async Task WithoutLockedModeTheInfoHonoursSuppressionAsync()
        {
            var suppressed = await RunAsync("dotnet_diagnostic.UGG1004.severity = none", locked: false).ConfigureAwait(true);
            Assert.DoesNotContain(suppressed, d => string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal));
        }

        [Fact]
        public async Task OneCategoryLineRaisesTheInfoAndLeavesTheOverrideListingAnInfoAsync()
        {
            var diagnostics = await RunAsync(Category + " = error").ConfigureAwait(true);
            Assert.Equal(DiagnosticSeverity.Error, Assert.Single(diagnostics, d => string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal)).Severity);
            var listed = diagnostics.Where(d => d.Id.StartsWith("UGGO", StringComparison.Ordinal)).ToList();
            Assert.NotEmpty(listed);
            Assert.All(listed, d => Assert.Equal(DiagnosticSeverity.Info, d.Severity));
        }

        [Fact]
        public async Task AnOverrideOnTheGuardHidesTheInfoAndIsListedAsync()
        {
            const string Guard = "if (_n < 0) throw new InvalidOperationException();";
            RouteRow row = RouteRuleRows.All.Single(candidate => string.Equals(candidate.Name, "unresolved-delegate/G3-proves", StringComparison.Ordinal));
            Assert.Equal(row.Source.IndexOf(Guard, StringComparison.Ordinal), row.Source.LastIndexOf(Guard, StringComparison.Ordinal));
            string source = row.Source.Replace(Guard, "\n        // UGG override: UGG1004\n        // Why: the start of the delegate is intended.\n        " + Guard + "\n", StringComparison.Ordinal);
            var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(), new OverrideListingAnalyzer());
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, analyzers, source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal));
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, DiagnosticIds.StaleOverride, StringComparison.Ordinal));
            Diagnostic listed = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGGO1004", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, listed.Severity);
        }

        [Fact]
        public void TheInfoShareItsCategoryWithNothingThatIsAlwaysAnError()
        {
            DiagnosticDescriptor descriptor = UggDescriptors.PotentiallyNecessary;
            Assert.Equal(UggDescriptors.UncertaintyCategory, descriptor.Category);
            Assert.Equal(DiagnosticSeverity.Info, descriptor.DefaultSeverity);
            Assert.False(DiagnosticIds.IsAlwaysError(DiagnosticIds.PotentiallyNecessary));
            Assert.All(
                UggDescriptors.All.Where(d => !string.Equals(d.Id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal)),
                other => Assert.False(string.Equals(UggDescriptors.UncertaintyCategory, other.Category, StringComparison.Ordinal), other.Id));
            Assert.All(ListingDescriptors.All, listing => Assert.False(string.Equals(UggDescriptors.UncertaintyCategory, listing.Category, StringComparison.Ordinal), listing.Id));
        }
    }
}
