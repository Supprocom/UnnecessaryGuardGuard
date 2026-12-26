using System;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    /// <summary>Under <c>ugg report --inject</c> a finding has the severity the project's package build gives it, and none is hidden.</summary>
    public sealed class ReportSeverityTests
    {
        private const string Example = "#nullable enable\npublic static class Fees\n{\n    public static decimal Fee(decimal? rate) => TakerFee(rate);\n\n    private static decimal TakerFee(decimal? rate) => rate ?? 0m;\n}\n";

        private static async Task<DiagnosticSeverity> SeverityAsync(HarnessOptions options)
        {
            var all = await AnalyzerHarness.RunAsync(options, new UggAnalyzer(), Example).ConfigureAwait(true);
            return Assert.Single(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).Severity;
        }

        private static HarnessOptions Injected(string? setting) => new()
        {
            NarrowingLocked = true,
            InjectedLock = true,
            AnalyzerConfig = setting is null ? null : "dotnet_diagnostic.UGG7001.severity = " + setting + "\n",
        };

        [Theory]
        [InlineData(null, DiagnosticSeverity.Warning)]
        [InlineData("none", DiagnosticSeverity.Warning)]
        [InlineData("silent", DiagnosticSeverity.Warning)]
        [InlineData("suggestion", DiagnosticSeverity.Info)]
        [InlineData("error", DiagnosticSeverity.Error)]
        public async Task AnInjectedReportGivesTheBuildsSeverityAsync(string? setting, DiagnosticSeverity expected) =>
            Assert.Equal(expected, await SeverityAsync(Injected(setting)).ConfigureAwait(true));

        [Fact]
        public async Task ALimitThePackageBuildGivesIsAWarningAsync() =>
            Assert.Equal(DiagnosticSeverity.Warning, await SeverityAsync(HarnessOptions.Default).ConfigureAwait(true));

        [Fact]
        public async Task AProjectThatLocksItselfKeepsTheErrorAsync() =>
            Assert.Equal(DiagnosticSeverity.Error, await SeverityAsync(new HarnessOptions { NarrowingLocked = true }).ConfigureAwait(true));

        [Fact]
        public void BothInjectedTargetsMarkTheirOwnLock()
        {
            const string Mark = "<UnnecessaryGuardGuardInjectedLock Condition=\"'$(UnnecessaryGuardGuardNarrowingLocked)' != 'true'\">true</UnnecessaryGuardGuardInjectedLock>";
            Assert.Contains(Mark, ReportCommand.ReportTargets("/tmp/work", "/tool/a.dll", "/tool/a.targets"), StringComparison.Ordinal);
            Assert.Contains(Mark, WorkspaceReport.InjectTargetsXml("/tool/a.dll", "/tool/a.targets"), StringComparison.Ordinal);
        }
    }
}
