using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>
    /// Spec section 12: every route that could switch off a UnnecessaryGuardGuard error, tried against a probe analyzer that
    /// reports a shipped descriptor (Error, NotConfigurable, Compiler). Each route leaves one unsuppressed Error, as
    /// GetAnalyzerDiagnosticsAsync, GetAllDiagnosticsAsync and GetAnalysisResultAsync return it, with suppressed
    /// diagnostics reported or not.
    /// </summary>
    public sealed class SuppressionRouteTests
    {
        public static TheoryData<string> RouteNames => Routes.Names();

        [Theory]
        [MemberData(nameof(RouteNames))]
        public async Task EveryRouteLeavesAnUnsuppressedError(string route)
        {
            var outcome = await RouteRunner.RunAsync(Routes.Get(route), UggDescriptors.NeverFires);

            Assert.True(outcome.IsUnsuppressedErrorFromBoth, outcome.Summary);
        }

        [Theory]
        [MemberData(nameof(RouteNames))]
        public async Task EveryRouteLeavesAnUnsuppressedErrorWhenSuppressedDiagnosticsAreReported(string route)
        {
            var outcome = await RouteRunner.RunAsync(Routes.Get(route), UggDescriptors.NeverFires, reportSuppressed: true);

            Assert.True(outcome.IsUnsuppressedErrorFromBoth, outcome.Summary);
        }
    }
}
