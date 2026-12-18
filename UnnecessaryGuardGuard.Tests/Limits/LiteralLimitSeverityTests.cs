using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    public sealed class LiteralLimitSeverityTests
    {
        private const string TakeFifty = """
            using System.Collections.Generic;
            using System.Linq;

            public static class C
            {
                public static IEnumerable<int> M(IEnumerable<int> seq) => seq.Take(50);

                public static IEnumerable<int> D(IEnumerable<int> seq, int count = 25) => seq.Take(count);
            }
            """;

        private static async Task<DiagnosticSeverity> SeverityOfAsync(string id, string? configuration)
        {
            var options = configuration is null ? HarnessOptions.Default : HarnessOptions.Default with { AnalyzerConfig = configuration };
            var found = await AnalyzerHarness.RunAsync(options, null, TakeFifty).ConfigureAwait(true);
            return Assert.Single(found.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal))).Severity;
        }

        [Fact]
        public async Task ALiteralTakeIsAWarningWithoutConfiguration() =>
            Assert.Equal(DiagnosticSeverity.Warning, await SeverityOfAsync("UGG7001", null));

        [Fact]
        public async Task ALiteralParameterDefaultIsAWarningWithoutConfiguration() =>
            Assert.Equal(DiagnosticSeverity.Warning, await SeverityOfAsync("UGG7002", null));

        [Fact]
        public async Task TheDevelopersConfigurationRaisesALiteralTakeToAnError() =>
            Assert.Equal(DiagnosticSeverity.Error, await SeverityOfAsync("UGG7001", "dotnet_diagnostic.UGG7001.severity = error"));

        [Fact]
        public async Task TheDevelopersConfigurationLowersALiteralTakeToInfo() =>
            Assert.Equal(DiagnosticSeverity.Info, await SeverityOfAsync("UGG7001", "dotnet_diagnostic.UGG7001.severity = suggestion"));
    }
}
