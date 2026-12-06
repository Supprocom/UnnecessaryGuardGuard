using Microsoft.CodeAnalysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests
{
    public sealed class DescriptorTests
    {
        [Fact]
        public void EveryErrorIsEnabledNotConfigurableAndCompilerTagged()
        {
            foreach (var descriptor in UggDescriptors.All)
            {
                Assert.True(descriptor.IsEnabledByDefault, descriptor.Id);
                Assert.Contains(WellKnownDiagnosticTags.NotConfigurable, descriptor.CustomTags);
                Assert.Contains(WellKnownDiagnosticTags.Compiler, descriptor.CustomTags);
                var expected = descriptor.Id == DiagnosticIds.Summary ? DiagnosticSeverity.Info : DiagnosticSeverity.Error;
                Assert.Equal(expected, descriptor.DefaultSeverity);
            }
        }
    }
}
