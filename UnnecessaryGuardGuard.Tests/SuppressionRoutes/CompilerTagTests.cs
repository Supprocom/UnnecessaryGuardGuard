using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SuppressionRoutes
{
    /// <summary>
    /// Plan A (errors tagged NotConfigurable and Compiler) against plan B (NotConfigurable only), spec section 12: the same
    /// probe, once with each descriptor, every route, and every observable property compared. These tests pin what was seen.
    /// </summary>
    public sealed class CompilerTagTests
    {
        private static DiagnosticDescriptor LockedNeverFires =>
            UggDescriptors.ForLocked(DiagnosticIds.NeverFires, DiagnosticSeverity.Error);

        private static readonly DiagnosticDescriptor NotConfigurableOnly = new(
            DiagnosticIds.NeverFires,
            UggDescriptors.NeverFires.Title,
            UggDescriptors.NeverFires.MessageFormat,
            UggDescriptors.Category,
            DiagnosticSeverity.Error,
            isEnabledByDefault: true,
            customTags: new[] { WellKnownDiagnosticTags.NotConfigurable });

        public static TheoryData<string> RouteNames => Routes.Names();

        private static bool IsSuppressMessageRoute(string route) =>
            route.Contains("SuppressMessage", StringComparison.Ordinal);

        [Fact]
        public void TheTwoDescriptorsDifferOnlyInTheCompilerTag()
        {
            var planA = LockedNeverFires;

            Assert.Equal(new[] { WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.Compiler }, planA.CustomTags, StringComparer.Ordinal);
            Assert.Equal(new[] { WellKnownDiagnosticTags.NotConfigurable }, NotConfigurableOnly.CustomTags, StringComparer.Ordinal);
            Assert.Equal(planA.IsEnabledByDefault, NotConfigurableOnly.IsEnabledByDefault);
            Assert.Equal(planA.DefaultSeverity, NotConfigurableOnly.DefaultSeverity);
            Assert.Equal(planA.Category, NotConfigurableOnly.Category);
        }

        [Theory]
        [MemberData(nameof(RouteNames))]
        public async Task OnlySuppressMessageRoutesDependOnTheCompilerTag(string route)
        {
            var setup = Routes.Get(route);
            foreach (var reportSuppressed in new[] { false, true })
            {
                var planA = await RouteRunner.RunAsync(setup, LockedNeverFires, reportSuppressed);
                var planB = await RouteRunner.RunAsync(setup, NotConfigurableOnly, reportSuppressed);

                Assert.True(planA.IsUnsuppressedErrorFromBoth, planA.Summary);
                if (IsSuppressMessageRoute(route))
                {
                    Assert.False(string.Equals(planA.Summary, planB.Summary, StringComparison.Ordinal), planA.Summary);
                }
                else
                {
                    Assert.Equal(planA.Summary, planB.Summary);
                }
            }
        }

        [Theory]
        [MemberData(nameof(RouteNames))]
        public async Task WithoutTheCompilerTagSuppressMessageSuppressesTheError(string route)
        {
            if (!IsSuppressMessageRoute(route))
            {
                return;
            }

            var setup = Routes.Get(route);
            var hidden = await RouteRunner.RunAsync(setup, NotConfigurableOnly);
            var reported = await RouteRunner.RunAsync(setup, NotConfigurableOnly, reportSuppressed: true);

            // With suppressed diagnostics not reported, none of the three queries returns the error at all.
            Assert.Empty(hidden.AnalyzerDiagnostics);
            Assert.Empty(hidden.AllDiagnostics);
            Assert.Empty(hidden.ResultDiagnostics);

            // With them reported, each returns it still an Error by severity, but marked suppressed.
            foreach (var diagnostics in new[] { reported.AnalyzerDiagnostics, reported.AllDiagnostics, reported.ResultDiagnostics })
            {
                var diagnostic = Assert.Single(diagnostics);
                Assert.True(diagnostic.IsSuppressed);
                Assert.Equal(DiagnosticSeverity.Error, diagnostic.Severity);
            }
        }

        [Fact]
        public async Task TheSetOfRoutesTheTagChangesIsExactlyTheSuppressMessageRoutes()
        {
            var changed = new List<string>();
            foreach (var data in Routes.Names())
            {
                var route = data.Data;
                var planA = await RouteRunner.RunAsync(Routes.Get(route), LockedNeverFires, reportSuppressed: true);
                var planB = await RouteRunner.RunAsync(Routes.Get(route), NotConfigurableOnly, reportSuppressed: true);
                if (!string.Equals(planA.Summary, planB.Summary, StringComparison.Ordinal))
                {
                    changed.Add(route);
                }
            }

            Assert.NotEmpty(changed);
            Assert.All(changed, route => Assert.Contains("SuppressMessage", route, StringComparison.Ordinal));
            Assert.Equal(Routes.Names().Count(r => IsSuppressMessageRoute(r.Data)), changed.Count);
        }
    }
}
