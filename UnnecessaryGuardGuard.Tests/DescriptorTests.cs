using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests
{
    public sealed class DescriptorTests
    {
        [Fact]
        public void EveryErrorIsEnabledNotConfigurableAndCompilerTagged()
        {
            foreach (var descriptor in UggDescriptors.All.Where(d => !DiagnosticIds.IsNarrowing(d.Id) || d.DefaultSeverity != DiagnosticSeverity.Info))
            {
                Assert.True(descriptor.IsEnabledByDefault, descriptor.Id);
                Assert.Contains(WellKnownDiagnosticTags.NotConfigurable, descriptor.CustomTags, StringComparer.Ordinal);
                Assert.Contains(WellKnownDiagnosticTags.Compiler, descriptor.CustomTags, StringComparer.Ordinal);
                var expected = string.Equals(descriptor.Id, DiagnosticIds.Summary, StringComparison.Ordinal) ? DiagnosticSeverity.Info
                    : DiagnosticIds.IsNarrowing(descriptor.Id) ? DiagnosticSeverity.Warning : DiagnosticSeverity.Error;
                Assert.Equal(expected, descriptor.DefaultSeverity);
            }
        }
    }
}
