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

        [Theory]
        [InlineData("a = 1;", "a")]
        [InlineData("a += 1;", "a")]
        [InlineData("n ??= 1;", "n")]
        [InlineData("a++;", "a")]
        [InlineData("--a;", "a")]
        [InlineData("(a, b) = (1, 2);", "a,b")]
        [InlineData("((a, b), n) = ((1, 2), 3);", "a,b,n")]
        [InlineData("(var c, a) = (1, 2);", "c,a")]
        [InlineData("Ref(ref a);", "a")]
        [InlineData("Out(out a);", "a")]
        [InlineData("In(in a);", "")]
        [InlineData("_ = a + b;", "_")]
        public void EveryKindOfWriteIsInTheSharedList(string statement, string written)
        {
            string source = "class P { static void Ref(ref int x) { } static void Out(out int x) => x = 0; static void In(in int x) { } void M() { int a = 0, b = 0; int? n = null; " + statement + " } }";
            SyntaxTree tree = CSharpSyntaxTree.ParseText(source, cancellationToken: Xunit.TestContext.Current.CancellationToken);
            var compilation = CSharpCompilation.Create("t", new[] { tree }, new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) });
            MethodDeclarationSyntax method = tree.GetRoot(Xunit.TestContext.Current.CancellationToken).DescendantNodes().OfType<MethodDeclarationSyntax>().Last();
            var root = compilation.GetSemanticModel(tree).GetOperation(method.Body!, Xunit.TestContext.Current.CancellationToken)!;

            // The declarations above the statement have initializers, which are not assignments.
            string names = string.Join(",", root.Descendants().SelectMany(WriteTargets.TargetsOf).Select(static target => target.Syntax.ToString().Replace("var ", string.Empty, StringComparison.Ordinal)));
            Assert.Equal(written, names);
        }
    }
}
