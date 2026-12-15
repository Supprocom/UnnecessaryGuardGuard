using Microsoft.CodeAnalysis;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>
    /// Spec section 12: in locked mode (<c>UnnecessaryGuardGuardNarrowingLocked=true</c>), every route that could switch off a
    /// UnnecessaryGuardGuard error is tried against a probe analyzer that reports a locked descriptor
    /// (<c>Error, NotConfigurable, Compiler</c>). Each route leaves one unsuppressed Error, while in default unlocked mode the
    /// configurable descriptor honours standard compiler and editorconfig suppression routes.
    /// </summary>
    public sealed class SuppressionRouteTests
    {
        private static DiagnosticDescriptor LockedNeverFires =>
            UggDescriptors.ForLocked(DiagnosticIds.NeverFires, DiagnosticSeverity.Error);

        public static TheoryData<string> RouteNames => Routes.Names();

        public static TheoryData<string> UnlockedSuppressionRouteNames => new()
        {
            "pragma warning disable around the if",
            "SuppressMessage on the method",
            "SpecificDiagnosticOptions Suppress (NoWarn, ruleset, /nowarn)",
            "editorconfig severity none",
            "globalconfig severity none",
        };

        [Theory]
        [MemberData(nameof(RouteNames))]
        public async Task EveryRouteLeavesAnUnsuppressedErrorInLockedMode(string route)
        {
            var outcome = await RouteRunner.RunAsync(Routes.Get(route), LockedNeverFires);

            Assert.True(outcome.IsUnsuppressedErrorFromBoth, outcome.Summary);
        }

        [Theory]
        [MemberData(nameof(RouteNames))]
        public async Task EveryRouteLeavesAnUnsuppressedErrorWhenSuppressedDiagnosticsAreReportedInLockedMode(string route)
        {
            var outcome = await RouteRunner.RunAsync(Routes.Get(route), LockedNeverFires, reportSuppressed: true);

            Assert.True(outcome.IsUnsuppressedErrorFromBoth, outcome.Summary);
        }

        [Theory]
        [MemberData(nameof(UnlockedSuppressionRouteNames))]
        public async Task DefaultUnlockedDescriptorHonoursStandardSuppressionRoutes(string route)
        {
            var outcome = await RouteRunner.RunAsync(Routes.Get(route), UggDescriptors.NeverFires);

            Assert.Empty(outcome.AllDiagnostics);
            Assert.Empty(outcome.AnalyzerDiagnostics);
        }
    }
}
