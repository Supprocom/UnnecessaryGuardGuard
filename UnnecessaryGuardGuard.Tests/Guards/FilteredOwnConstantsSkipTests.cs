using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A loop over constants the method lists itself, which passes over the ones an outside filter does not name, skips work that
    /// nothing else does: a checked skip, at least a Warning. When other code also reads the list, the skip stays unchecked.
    /// </summary>
    public sealed class FilteredOwnConstantsSkipTests
    {
        private const string Source = """
            using System.Collections.Generic;

            public static class Runs
            {
                public static int RunAll(int? only, List<int> results)
                {
                    int[] sizes = [16, 64, 1024];
                    int count = 0;
                    foreach (int size in sizes)
                    {
                        if (only is not null && only.Value != size)
                            continue;
                        results.Add(size * 2);
                        count++;
                    }

                    return count;
                }

                public static int RunShared(int? only, List<int> results)
                {
                    int[] sizes = [16, 64, 1024];
                    int count = 0;
                    foreach (int size in sizes)
                    {
                        if (only is not null && only.Value != size)
                            continue;
                        results.Add(size * 2);
                        count++;
                    }

                    foreach (int size in sizes)
                        results.Add(size);
                    return count;
                }
            }
            """;

        [Fact]
        public async Task AFilteredSkipOverTheMethodsOwnConstantsIsAWarningWhileASharedListStaysUncheckedAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, Source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            var lines = diagnostics
                .Where(d => string.Equals(d.Id, "UGG3105", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .Select(d => d.Location.GetLineSpan().StartLinePosition.Line + 1)
                .ToArray();
            Assert.True(lines.Length == 1 && lines[0] == 11, "UGG3105 >= Warning at lines: " + string.Join(", ", lines));
        }
    }
}
