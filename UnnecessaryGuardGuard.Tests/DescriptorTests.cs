using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests
{
    public sealed class DescriptorTests
    {
        private static readonly string[] Narrowings = { "UGG3102", "UGG3103", "UGG3104", "UGG3105", "UGG3106", "UGG3002" };

        [Fact]
        public void DefaultDescriptorsAreEnabledAndConfigurableWhileLockedDescriptorsCarryLockTags()
        {
            Assert.All(UggDescriptors.Configurable, descriptor =>
            {
                Assert.True(descriptor.IsEnabledByDefault, descriptor.Id);
                Assert.DoesNotContain(WellKnownDiagnosticTags.NotConfigurable, descriptor.CustomTags, StringComparer.Ordinal);
                Assert.DoesNotContain(WellKnownDiagnosticTags.Compiler, descriptor.CustomTags, StringComparer.Ordinal);
            });

            Assert.All(UggDescriptors.Locked, descriptor =>
            {
                Assert.True(descriptor.IsEnabledByDefault, descriptor.Id);
                Assert.Contains(WellKnownDiagnosticTags.NotConfigurable, descriptor.CustomTags, StringComparer.Ordinal);
                Assert.Contains(WellKnownDiagnosticTags.Compiler, descriptor.CustomTags, StringComparer.Ordinal);
            });
        }

        [Fact]
        public void TheDefaultsAreInfoForTheRejectAWarningForEveryOtherNarrowingAndLimitAndAnErrorForMostFindings()
        {
            foreach (var id in UggDescriptors.All.Select(d => d.Id).Distinct(StringComparer.Ordinal))
            {
                var expected = string.Equals(id, DiagnosticIds.Summary, StringComparison.Ordinal) || string.Equals(id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal) || string.Equals(id, DiagnosticIds.RejectWithoutOverride, StringComparison.Ordinal) ? DiagnosticSeverity.Info
                    : Narrowings.Contains(id, StringComparer.Ordinal) || DiagnosticIds.IsLimits(id) || string.Equals(id, DiagnosticIds.ThrownAwayWork, StringComparison.Ordinal) ? DiagnosticSeverity.Warning : DiagnosticSeverity.Error;
                Assert.Equal(expected, UggDescriptors.Find(id)!.DefaultSeverity);
            }
        }

        [Fact]
        public void EveryFindingHasADescriptorForEachSeverityAProjectMayChoose()
        {
            foreach (var id in UggDescriptors.All.Select(d => d.Id).Distinct(StringComparer.Ordinal).Where(id => !string.Equals(id, DiagnosticIds.Summary, StringComparison.Ordinal)))
            {
                foreach (var severity in new[] { DiagnosticSeverity.Error, DiagnosticSeverity.Warning, DiagnosticSeverity.Info })
                {
                    var descriptor = UggDescriptors.For(id, severity);
                    Assert.Equal(severity, descriptor.DefaultSeverity);
                    Assert.Equal(UggDescriptors.Find(id)!.Category, descriptor.Category);
                }
            }
        }

        [Theory]
        [InlineData("UGG3102", UggDescriptors.LoudCategory)]
        [InlineData("UGG3103", UggDescriptors.SilentCategory)]
        [InlineData("UGG3104", UggDescriptors.SilentCategory)]
        [InlineData("UGG3105", UggDescriptors.SilentCategory)]
        [InlineData("UGG3106", UggDescriptors.SilentCategory)]
        [InlineData("UGG3002", UggDescriptors.SilentCategory)]
        public void EachNarrowingCarriesItsTierAsItsCategory(string id, string category) =>
            Assert.Equal(category, UggDescriptors.Find(id)!.Category);

        [Theory]
        [InlineData("UGG3001")]
        [InlineData("UGG9001")]
        public void TheRetiredIdsAreGone(string id) => Assert.Null(UggDescriptors.Find(id));
    }
}
