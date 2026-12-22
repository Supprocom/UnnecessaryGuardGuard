using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// Row 36 of the merge report (Overwatch verdict 36: restore every -1 return whose meaning .NET documents, each by symbol, each with its citation).
    /// One test per API family: a -1 compared with the documented "not found" return is the API's value, not a limit of the analysed code.
    /// </summary>
    public sealed class MinusOneReturnTests
    {
        public static TheoryData<string, string, string> Families => new()
        {
            { "Array.IndexOf", "int[] a, int x", "Array.IndexOf(a, x) == -1" },
            { "Array.LastIndexOf generic", "int[] a, int x", "Array.LastIndexOf(a, x) == -1" },
            { "Array.FindIndex", "int[] a", "Array.FindIndex(a, v => v > 0) == -1" },
            { "string.IndexOf char", "string s", "s.IndexOf(':') == -1" },
            { "string.LastIndexOf string", "string s", "s.LastIndexOf(\"ab\", StringComparison.Ordinal) == -1" },
            { "string.IndexOfAny", "string s", "s.IndexOfAny(new[] { 'a', 'b' }) == -1" },
            { "string.LastIndexOfAny", "string s", "s.LastIndexOfAny(new[] { 'a', 'b' }) == -1" },
            { "List<T>.IndexOf", "List<int> l, int x", "l.IndexOf(x) == -1" },
            { "List<T>.IndexOf from index", "List<int> l, int x, int start", "l.IndexOf(x, start) == -1" },
            { "List<T>.LastIndexOf", "List<int> l, int x", "l.LastIndexOf(x) == -1" },
            { "List<T>.FindIndex", "List<int> l", "l.FindIndex(v => v > 0) == -1" },
            { "List<T>.FindLastIndex", "List<int> l", "l.FindLastIndex(v => v > 0) == -1" },
            { "IList<T>.IndexOf", "IList<int> l, int x", "l.IndexOf(x) == -1" },
            { "IList.IndexOf", "System.Collections.IList l, object x", "l.IndexOf(x) == -1" },
            { "ArrayList.IndexOf", "System.Collections.ArrayList l, object x", "l.IndexOf(x) == -1" },
            { "ArrayList.LastIndexOf", "System.Collections.ArrayList l, object x", "l.LastIndexOf(x) == -1" },
            { "MemoryExtensions.IndexOf", "ReadOnlySpan<char> s", "s.IndexOf('a') == -1" },
            { "MemoryExtensions.LastIndexOf", "ReadOnlySpan<char> s", "s.LastIndexOf('a') == -1" },
            { "MemoryExtensions.IndexOfAny", "ReadOnlySpan<char> s", "s.IndexOfAny('a', 'b') == -1" },
        };

        [Theory]
        [MemberData(nameof(Families))]
        public async Task ADocumentedNotFoundReturnIsAnInformationAsync(string family, string parameters, string condition)
        {
            string source = $$"""
                using System;
                using System.Collections.Generic;

                public static class Finder
                {
                    public static bool Missing({{parameters}})
                    {
                        if ({{condition}})
                        {
                            throw new InvalidOperationException();
                        }

                        return true;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            var limits = diagnostics.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)).ToList();
            Assert.True(
                limits.Count > 0 && limits.All(d => d.Severity == DiagnosticSeverity.Info),
                family + ": " + string.Join("; ", limits.Select(d => d.Id + " " + d.Severity + " " + d.Location.GetLineSpan().StartLinePosition)));
        }

        [Fact]
        public async Task AnIndexOfOfTheAnalysedCodeKeepsItsMinusOneAsALimitAsync()
        {
            const string source = """
                using System;

                public sealed class Bag
                {
                    public int IndexOf(int x) => x;
                }

                public static class Finder
                {
                    public static bool Missing(Bag bag, int x)
                    {
                        if (bag.IndexOf(x) == -1)
                        {
                            throw new InvalidOperationException();
                        }

                        return true;
                    }
                }
                """;

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            Assert.Single(diagnostics, d => d.Id.StartsWith("UGG7", StringComparison.Ordinal));
        }
    }
}
