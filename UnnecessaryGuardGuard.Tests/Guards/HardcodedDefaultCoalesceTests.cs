using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// A "??" whose right side is a hardcoded default is a loss by rule, so it is a Warning when it has no trace. A right side read
    /// from a parameter or an instance field is not hardcoded: it is no site at all (a computed right side is not a replace).
    /// </summary>
    public sealed class HardcodedDefaultCoalesceTests
    {
        private const string Source = """
            using System;
            using System.Collections.Generic;
            using System.Linq;

            public sealed class Defaults
            {
                private static readonly int[] DefaultTags = [1, 2];
                private readonly int[] _field = [3];

                public int OrZero(int? x) => x ?? 0;
                public int[] OrEmpty(int[]? xs) => xs ?? [];
                public int[] OrRange(int[]? xs) => xs ?? Enumerable.Range(0, 13).ToArray();
                public int[] OrStatic(int[]? xs) => xs ?? DefaultTags;
                public int[] OrParameter(int[]? xs, int[] other) => xs ?? other;
                public int[] OrInstanceField(int[]? xs) => xs ?? _field;
                public int[] OrStaticGetOnly(int[]? xs) => xs ?? DefaultList;
                public int[] OrStaticSettable(int[]? xs) => xs ?? Settable;
                private static int[] DefaultList { get; } = [5];
                private static int[] Settable { get; set; } = [6];
            }
            """;

        private static readonly int[] HardcodedLines = { 10, 11, 12, 13, 16 };

        [Fact]
        public async Task AHardcodedDefaultCoalesceIsAWarningWhileAParameterOrInstanceFieldDefaultIsNotReportedAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true };
            var compilation = AnalyzerHarness.Compile(options, Source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(true);
            var replaces = diagnostics
                .Where(d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal))
                .ToDictionary(d => d.Location.GetLineSpan().StartLinePosition.Line + 1, d => d.Severity);
            Assert.Equal(HardcodedLines, replaces.Keys.OrderBy(k => k).ToArray());
            foreach (var line in HardcodedLines)
            {
                Assert.True(replaces[line] >= DiagnosticSeverity.Warning, $"line {line} is {replaces[line]}");
            }
        }
    }
}
