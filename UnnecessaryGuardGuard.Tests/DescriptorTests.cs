using System;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace UnnecessaryGuardGuard.Tests
{
    public sealed class DescriptorTests
    {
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
        public void TheDefaultsAreInfoForTheSummaryTheRejectAndUgg1004AndAWarningForEveryOtherFinding()
        {
            foreach (var id in UggDescriptors.All.Select(d => d.Id).Distinct(StringComparer.Ordinal))
            {
                var expected = string.Equals(id, DiagnosticIds.Summary, StringComparison.Ordinal)
                    || string.Equals(id, DiagnosticIds.PotentiallyNecessary, StringComparison.Ordinal)
                    || string.Equals(id, DiagnosticIds.RejectWithoutOverride, StringComparison.Ordinal)
                    || string.Equals(id, DiagnosticIds.MissingLimitHalf, StringComparison.Ordinal)
                    ? DiagnosticSeverity.Info
                    : DiagnosticSeverity.Warning;
                Assert.Equal(expected, UggDescriptors.Find(id)!.DefaultSeverity);
            }
        }

        // No UGG rule is an Error by default. The descriptors are found by reflection, so a rule added later is covered. A finding's
        // other severities are for a project that asks for them; its default is the descriptor `Find` gives, or else every
        // descriptor of the ID that a project can configure.
        [Fact]
        public void NoRuleIsAnErrorByDefault()
        {
            var assemblies = new[] { typeof(UggAnalyzer).Assembly, typeof(UnnecessaryGuardGuard.Cli.ReportCommand).Assembly };
            var types = assemblies.SelectMany(assembly => assembly.GetTypes()).ToList();
            const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            var declared = types
                .Where(type => !type.ContainsGenericParameters)
                .SelectMany(type => type.GetFields(Static).Where(field => field.FieldType == typeof(DiagnosticDescriptor)).Select(field => field.GetValue(null))
                    .Concat(type.GetProperties(Static).Where(property => property.PropertyType == typeof(DiagnosticDescriptor) && property.GetIndexParameters().Length == 0)
                        .Select(property => property.GetValue(null))))
                .OfType<DiagnosticDescriptor>()
                .ToList();
            var supported = types
                .Where(type => !type.IsAbstract && typeof(DiagnosticAnalyzer).IsAssignableFrom(type))
                .SelectMany(type => ((DiagnosticAnalyzer)Activator.CreateInstance(type, nonPublic: true)!).SupportedDiagnostics)
                .ToList();

            Assert.NotEmpty(declared);
            Assert.NotEmpty(supported);
            Assert.All(declared, descriptor => Assert.True(descriptor.DefaultSeverity != DiagnosticSeverity.Error, descriptor.Id));
            Assert.All(supported.GroupBy(descriptor => descriptor.Id, StringComparer.Ordinal), rule =>
            {
                var defaults = UggDescriptors.Find(rule.Key) is { } found
                    ? new[] { found }
                    : rule.Where(descriptor => !descriptor.CustomTags.Contains(WellKnownDiagnosticTags.NotConfigurable, StringComparer.Ordinal)).ToArray();
                Assert.NotEmpty(defaults);
                Assert.All(defaults, descriptor => Assert.True(descriptor.DefaultSeverity != DiagnosticSeverity.Error, rule.Key));
            });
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
