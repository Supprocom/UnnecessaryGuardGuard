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
        public async Task ACheckIsUnneededOnlyWhenNothingWritesAsync(string write, bool unneeded)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Template.Replace("WRITE", write, StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal)));
        }
    }
}
