using System;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    public sealed class AnalyzerCrashHelperTests
    {
        [Fact]
        public async Task AnAnalyzerThatThrowsFailsTheHelperAndQuotesTheExceptionAsync()
        {
            var failure = await Assert.ThrowsAnyAsync<Exception>(() => AnalyzerHarness.RunAsync(HarnessOptions.Default, new ThrowingAnalyzer(), "public class C { public void M() { } }")).ConfigureAwait(true);

            Assert.Contains("seam crash", failure.Message, StringComparison.Ordinal);
            Assert.Contains("findings are incomplete", failure.Message, StringComparison.Ordinal);
        }

        [DiagnosticAnalyzer(Microsoft.CodeAnalysis.LanguageNames.CSharp)]
        private sealed class ThrowingAnalyzer : DiagnosticAnalyzer
        {
            private static readonly DiagnosticDescriptor Rule = new("UGGT001", "t", "t", "t", DiagnosticSeverity.Warning, isEnabledByDefault: true);

            public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

            public override void Initialize(AnalysisContext context)
            {
                context.RegisterSyntaxNodeAction(_ => throw new InvalidOperationException("seam crash"), Microsoft.CodeAnalysis.CSharp.SyntaxKind.MethodDeclaration);
            }
        }
    }
}
