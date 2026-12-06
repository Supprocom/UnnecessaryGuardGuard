using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    public sealed class TypeCheckingTests
    {
        [Fact]
        public async Task ProjectWithoutNullableEnableIsReportedOnceWithoutLocation()
        {
            var options = new HarnessOptions { Nullable = NullableContextOptions.Disable };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, "class C { }").ConfigureAwait(true);
            var findings = diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.TypeCheckingOff, StringComparison.Ordinal)).ToList();
            var finding = Assert.Single(findings);
            Assert.Equal(LocationKind.None, finding.Location.Kind);
        }

        [Fact]
        public async Task ProjectWithNullableEnableHasNoProjectFinding()
        {
            var diagnostics = await AnalyzerHarness.RunAsync("class C { }").ConfigureAwait(true);
            Assert.Empty(diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.TypeCheckingOff, StringComparison.Ordinal)).ToList());
        }

        [Fact]
        public async Task DirectivesThatDisableAnnotationsOrWarningsAreFlagged()
        {
            await AnalyzerHarness.VerifyAsync("""
                {|UGG4003:#nullable disable|}
                class A { }
                #nullable enable
                {|UGG4003:#nullable disable annotations|}
                class B { }
                #nullable enable
                {|UGG4003:#nullable disable warnings|}
                class C { }
                #nullable enable
                class D { }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task EnableAndRestoreDirectivesAreFineWhenTheProjectIsEnabled()
        {
            await AnalyzerHarness.VerifyAsync("""
                #nullable enable
                class A { }
                #nullable restore
                class B { }
                #nullable enable annotations
                class C { }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task RestoreIsFlaggedWhenTheProjectIsNotEnabled()
        {
            var options = new HarnessOptions { Nullable = NullableContextOptions.Warnings };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, "#nullable restore\nclass C { }").ConfigureAwait(true);
            var findings = diagnostics.Where(d => string.Equals(d.Id, DiagnosticIds.TypeCheckingOff, StringComparison.Ordinal)).ToList();
            Assert.Equal(2, findings.Count);
            Assert.Single(findings.Where(d => d.Location.Kind == LocationKind.None).ToList());
            var directive = Assert.Single(findings.Where(d => d.Location.IsInSource).ToList());
            Assert.Equal(0, directive.Location.SourceSpan.Start);
            Assert.Equal("#nullable restore".Length, directive.Location.SourceSpan.Length);
        }

        [Fact]
        public async Task TheNullForgivingOperatorIsFlagged()
        {
            await AnalyzerHarness.VerifyAsync("""
                class Forgive
                {
                    static int Run(string? maybe)
                    {
                        string a = {|UGG4003:null!|};
                        string b = {|UGG4003:default!|};
                        return {|UGG4003:maybe!|}.Length + a.Length + b.Length;
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task OtherUsesOfTheBangCharacterAreNotFlagged()
        {
            await AnalyzerHarness.VerifyAsync("""
                class Operators
                {
                    static bool Flip(bool flag) => !flag;

                    static bool Different(string? left, string? right) => left != right;

                    static bool Present(string? value) => value is not null;
                }
                """).ConfigureAwait(true);
        }
    }
}
