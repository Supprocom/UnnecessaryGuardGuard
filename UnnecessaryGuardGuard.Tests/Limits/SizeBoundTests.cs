using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A size, or another spelling of a number, gives the finding the plain number gives unless the bound is about its unit.</summary>
    public sealed class SizeBoundTests
    {
        private const string Usings = "using System; using System.Collections.Generic; using System.IO; using System.Linq; ";

        // {0} stands for the number.
        [Theory]
        [InlineData("static bool M(List<int> items) => items.Count == {0};", "sizeof(short)", "2")]
        [InlineData("static IEnumerable<int> M(IEnumerable<int> items) => items.Take({0});", "sizeof(long)", "8")]
        [InlineData("static bool M(int depth) {{ if (depth >= {0}) return false; return M(depth + 1); }}", "sizeof(short) + sizeof(byte)", "3")]
        [InlineData("static bool M(int depth) {{ depth += sizeof(byte); return depth > {0} || M(depth); }}", "sizeof(int)", "4")]
        [InlineData("static bool M(int depth) {{ if (depth + {0} > 2) return false; return M(depth + 1); }}", "sizeof(byte)", "1")]
        [InlineData("static bool M(Queue<int> queue, int workers) => queue.Count > workers * {0};", "sizeof(long)", "8")]
        [InlineData("static bool M(List<int> items, int extra) => items.Count > extra + {0};", "sizeof(long)", "8")]
        public async Task ADisguiseReadsAsItsNumberAsync(string method, string disguised, string plain) =>
            Assert.Equal(
                await FindingsAsync(string.Format(CultureInfo.InvariantCulture, method, plain)).ConfigureAwait(true),
                await FindingsAsync(string.Format(CultureInfo.InvariantCulture, method, disguised)).ConfigureAwait(true));

        [Theory]
        [InlineData("static bool M(Stream stream) => stream.Length < sizeof(int);")]
        [InlineData("static bool M(FileInfo file) => file.Length < sizeof(long);")]
        [InlineData("static bool M(ReadOnlySpan<byte> data) => data.Length < sizeof(long);")]
        public async Task ABoundOnBytesIsSilentAsync(string method) =>
            Assert.Empty(await FindingsAsync(method).ConfigureAwait(true));

        // Where neither bytes nor anything else can be shown, the finding is an Info.
        [Theory]
        [InlineData("sealed class Node { public int Depth; } static bool M(Node node) => node.Depth > sizeof(int) * 8;")]
        [InlineData("sealed class Row { public int Length; public int Count; } static bool M(Row row) => row.Length > sizeof(int);")]
        public async Task AnUnshownUseIsAnInfoAsync(string members)
        {
            var found = await FindingsAsync(members).ConfigureAwait(true);
            Assert.NotEmpty(found);
            Assert.All(found, one => Assert.EndsWith(nameof(DiagnosticSeverity.Info), one, StringComparison.Ordinal));
        }

        [Theory]
        [InlineData(7)]
        [InlineData(50)]
        public void ALimitHandedRoundMethodsIsFollowedOnceThroughEach(int methods)
        {
            var source = new StringBuilder("public static class C { static void Start(int[] a) => M0(sizeof(int), a); ");
            for (int i = 0; i < methods; i++)
            {
                source.Append(CultureInfo.InvariantCulture,
                    $"static void M{i}(int limit, int[] a) {{ if (a.Length > limit) return; M{(i + 1) % methods}(limit, a); M{(i + 2) % methods}(limit, a); }} ");
            }

            var tree = CSharpSyntaxTree.ParseText(source.Append('}').ToString(), cancellationToken: TestContext.Current.CancellationToken);
            var compilation = CSharpCompilation.Create("sizes", new[] { tree }, new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) });
            var size = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<SizeOfExpressionSyntax>().Single();

            var (_, steps) = SizeofBound.Trace(compilation.GetSemanticModel(tree).GetOperation(size, TestContext.Current.CancellationToken)!, compilation);

            // Each method's parameter once, with its three uses, and the comparison's other side.
            Assert.InRange(steps, methods, methods * 8);
        }

        private static async Task<List<string>> FindingsAsync(string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Usings + "public static class C { " + members + " }").ConfigureAwait(true);
            return diagnostics.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal)).Select(d => d.Id + " " + d.Severity).OrderBy(one => one, StringComparer.Ordinal).ToList();
        }
    }
}
