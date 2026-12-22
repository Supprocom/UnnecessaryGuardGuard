using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    public sealed class CrossProjectSyntaxTreeTests
    {
        [Fact]
        public async Task AnalyzerDoesNotCrashWhenSymbolDeclaringSyntaxTreeBelongsToReferencedCompilationAsync()
        {
            var libCompilation = AnalyzerHarness.Compile(
                HarnessOptions.Default with { AssemblyName = "Lib" },
                """
                namespace Lib
                {
                    public sealed class Helper
                    {
                        public static bool Flag { get; } = false;
                        public static int Compute(int x) => x > 0 ? x : 0;
                    }
                }
                """);

            Assert.Empty(AnalyzerHarness.CompilerErrors(libCompilation));

            var appOptions = HarnessOptions.Default with
            {
                AssemblyName = "App",
                ExtraReferences = ImmutableArray.Create<MetadataReference>(libCompilation.ToMetadataReference()),
            };

            var diagnostics = await AnalyzerHarness.RunAsync(
                appOptions,
                analyzer: null,
                """
                using System;
                using Lib;

                namespace App
                {
                    internal static class Consumer
                    {
                        public static int Run(int value)
                        {
                            if (Helper.Flag)
                            {
                                Console.WriteLine(value);
                            }

                            return Helper.Compute(value);
                        }
                    }
                }
                """).ConfigureAwait(true);

            // A crashed analyzer reports AD0001 or AD0002 instead of throwing: neither may appear for the symbol whose tree belongs to Lib.
            Assert.DoesNotContain(diagnostics, d => d.Id is "AD0001" or "AD0002");
        }
    }
}
