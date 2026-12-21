using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// UGG3103 on a "??" with a hardcoded default is split on the SOURCE of the left operand, read through any "?." receivers: a
    /// parameter is a Warning; a property, a field, a call result or anything else is an Info.
    /// </summary>
    public sealed class CoalesceLeftSourceTests
    {
        private const string Source = """
            using System;
            using System.Collections.Generic;

            public sealed class Holder
            {
                public int[]? Items { get; set; }
                public Holder? Next;
                public Holder? Self;
                public int[]? Values() => null;
            }

            public sealed class Sources
            {
                private Holder? _field;

                public int ParameterRoot(int[]? xs) => (xs ?? []).Length;
                public int ParameterReceiver(Holder? h) => (h?.Values() ?? []).Length;
                public int PropertyRoot(Holder h) => (h.Items ?? []).Length;
                public int CallResultRoot(Holder h) => (h.Values() ?? []).Length;
                public int FieldReceiver() => (_field?.Values() ?? []).Length;
                public int LocalRoot(Holder h) { var l = h.Items; return (l ?? []).Length; }
                public int CopyOfParameter(int[]? p) { var x = p; return (x ?? []).Length; }
                public int CopyOrCall(int[]? p, bool c) { var x = p; if (c) x = Load(); return (x ?? []).Length; }
                public int CopyChain(int[]? p) { var y = p; var x = y; return (x ?? []).Length; }
                public int CopyPassedByRef(int[]? p) { var x = p; Fill(ref x); return (x ?? []).Length; }
                public int CopyWrittenInLambda(int[]? p) { var x = p; Action a = () => x = Load(); a(); return (x ?? []).Length; }
                private static int[]? Load() => null;
                private static void Fill(ref int[]? target) { }
            }
            """;

        private static async Task<Dictionary<int, DiagnosticSeverity>> RunAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, Source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            return diagnostics
                .Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal))
                .ToDictionary(d => d.Location.GetLineSpan().StartLinePosition.Line + 1, d => d.Severity);
        }

        // An empty [] carries no literal: the property-rooted fallback of line 18 is a Class 3 Info and has no Class 7 finding (Overwatch, 21 Dec).
        [Fact]
        public async Task AnEmptyCollectionFallbackHasNoClassSevenFindingAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, Source);
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Location.GetLineSpan().StartLinePosition.Line + 1 == 18);
        }

        [Theory]
        [InlineData(16, "Warning")]
        [InlineData(17, "Warning")]
        [InlineData(18, "Info")]
        [InlineData(19, "Info")]
        [InlineData(20, "Info")]
        [InlineData(21, "Info")]
        [InlineData(22, "Warning")]
        [InlineData(23, "Info")]
        [InlineData(24, "Warning")]
        [InlineData(25, "Info")]
        [InlineData(26, "Info")]
        public async Task TheSourceOfTheLeftOperandDecidesWarningOrInfoAsync(int line, string expected)
        {
            var found = await RunAsync().ConfigureAwait(true);
            Assert.True(found.ContainsKey(line), $"no UGG3103 on line {line}; found on {string.Join(",", found.Keys.OrderBy(k => k))}");
            Assert.Equal(expected, found[line] >= DiagnosticSeverity.Warning ? "Warning" : "Info");
        }
    }
}
