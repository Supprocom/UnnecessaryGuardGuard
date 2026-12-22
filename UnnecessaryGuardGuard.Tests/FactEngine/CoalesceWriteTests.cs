using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A local written with <c>??=</c> is written, wherever the write stands; and the one list of write kinds.</summary>
    public sealed class CoalesceWriteTests
    {
        private const string Template = """
            using System;
            using System.Collections.Generic;
            internal static class P {
                private static void Visit(Action<string> onLink) => onLink("a");
                internal static void Run(List<string> links) {
                    string? refused = null;
                    WRITE
                    if (refused is not null) { throw new InvalidOperationException(refused); }
                }
            }
            """;

        [Theory]
        [InlineData("Visit(link => refused ??= link);", false)]
        [InlineData("void Note(string link) => refused ??= link; Visit(Note);", false)]
        [InlineData("foreach (string link in links) { refused ??= link; }", false)]
        [InlineData("Visit(link => Console.WriteLine(link));", true)]
        // The check stays: `??=` outside any lambda may have filled the tested local.
        [InlineData("refused ??= links.Find(static x => x.Length == 0);", false)]
        // Reported: the same `??=` fills another local, so the tested one is still null.
        [InlineData("string? other = null; other ??= links.Find(static x => x.Length == 0); Console.WriteLine(other);", true)]
        // Reported: the callback's `??=` fills another local (the first row above is the same code writing the tested one).
        [InlineData("string? other = null; Visit(link => other ??= link); Console.WriteLine(other);", true)]
        public async Task ACheckIsUnneededOnlyWhenNothingWritesAsync(string write, bool unneeded)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Template.Replace("WRITE", write, StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)));
        }

        private const string Sizes = """
            internal sealed class P {
                private int _size = 1;
                private int _other = 1;
                internal void Reset() { WRITE }
                internal int Read() {
                    if (_size < 0) { return _other; }
                    return 0;
                }
            }
            """;

        // CompilationFacts.PrivateState: a deconstruction into the tested field keeps its check; the same write into another field leaves it never true.
        [Theory]
        [InlineData("(_size, _other) = (-1, 0);", false)]
        [InlineData("(_other, _) = (-1, 0);", true)]
        public async Task ADeconstructionIsAWriteOfAPrivateFieldAsync(string write, bool unneeded)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Sizes.Replace("WRITE", write, StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)));
        }

        private const string Twice = """
            using System;
            public static class P
            {
                public static void Run(int a, int b)
                {
                    if (a < 0) { throw new ArgumentOutOfRangeException(nameof(a)); }
                    WRITE
                    if (a < 0) { throw new ArgumentOutOfRangeException(nameof(a)); }
                    Console.WriteLine(a + b);
                }
            }
            """;

        // StatementSafety.Writes: a swap by deconstruction between two checks gives the second a new value; a deconstruction into the other variable does not.
        [Theory]
        [InlineData("(a, b) = (b, a);", false)]
        [InlineData("(b, _) = (a, 0);", true)]
        public async Task ADeconstructionBetweenTwoChecksIsAWriteAsync(string write, bool unneeded)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Twice.Replace("WRITE", write, StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => d.Id is "UGG1001" or "UGG1002"));
        }

        private const string Moved = """
            public static class P
            {
                public static int Run(string?[] names)
                {
                    ref readonly string? name = ref names[0];
                    if (name is null) { return 0; }
                    var first = name.Length;
                    name = ref names[1];
                    if (name is null) { return first; }
                    return first + name.Length;
                }
            }
            """;

        // No "unnecessary" finding: a `ref readonly` local moved to another element holds another value at the second check.
        [Fact]
        public async Task ARefReadOnlyLocalMovedToAnotherElementKeepsItsSecondCheckAsync()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Moved).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003");
        }
    }
}
