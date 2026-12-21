using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A bool flag written by a validity test, which a later statement turns into a constant in place of the tested value
    /// ("if (a != b) consistent = false; ... if (!consistent) a = 0;"), is a replace at the test (CC-0486, CC-0488),
    /// unless the replacing branch traces the replacement.
    /// </summary>
    public sealed class FlagCarriedReplaceTests
    {
        private const string Source = """
            using System;
            using System.Collections.Generic;

            public static class Steps
            {
                public static int CommonStep(IReadOnlyList<int> steps)
                {
                    int step = 0;
                    bool consistent = true;
                    foreach (int candidate in steps)
                    {
                        if (step == 0)
                            step = candidate;
                        else if (step != candidate)
                            consistent = false;
                    }

                    if (!consistent)
                        step = 0;
                    return step;
                }

                public static int LoggedCommonStep(IReadOnlyList<int> steps)
                {
                    int step = 0;
                    bool consistent = true;
                    foreach (int candidate in steps)
                    {
                        if (step == 0)
                            step = candidate;
                        else if (step != candidate)
                            consistent = false;
                    }

                    if (!consistent)
                    {
                        Console.WriteLine("inconsistent");
                        step = 0;
                    }

                    return step;
                }

                public static bool AllSame(IReadOnlyList<int> steps, out int first)
                {
                    first = steps.Count > 0 ? steps[0] : 0;
                    bool same = true;
                    foreach (int candidate in steps)
                    {
                        if (first != candidate)
                            same = false;
                    }

                    return same;
                }
            }
            """;

        [Fact]
        public async Task AFlagThatLaterResetsTheTestedValueMakesTheTestAReplaceWhileLoggedOrReturnedDoesNotAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, Source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            var lines = diagnostics
                .Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                .Select(d => d.Location.GetLineSpan().StartLinePosition.Line + 1)
                .ToArray();
            Assert.True(lines is [14], "UGG3103 >= Warning at lines: " + string.Join(", ", lines));
        }
    }
}
