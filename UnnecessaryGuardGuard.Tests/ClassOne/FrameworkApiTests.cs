using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>The full symbols the models identify framework APIs by are the symbols of the real APIs (no name decides anything).</summary>
    [Trait("Area", "FrameworkApi")]
    public sealed class FrameworkApiTests
    {
        private static readonly string[] Expected =
        {
            "System.Collections.Generic.HashSet<T>.UnionWith(System.Collections.Generic.IEnumerable<T>)",
            "System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)",
            "System.Collections.Generic.Dictionary<TKey, TValue>.Keys",
            "System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)",
            "System.Linq.Enumerable.Select<TSource, TResult>(System.Collections.Generic.IEnumerable<TSource>, System.Func<TSource, TResult>)",
            "System.Linq.Enumerable.OfType<TResult>(System.Collections.IEnumerable)",
            "System.Linq.Enumerable.ToArray<TSource>(System.Collections.Generic.IEnumerable<TSource>)",
            "System.Buffers.ReadOnlySequence<T>.Slice(long)",
            "System.Buffers.ReadOnlySequence<T>.Slice(int, int)",
            "System.Buffers.ReadOnlySequence<T>.Slice(long, long)",
            "System.Buffers.BuffersExtensions.CopyTo<T>(in System.Buffers.ReadOnlySequence<T>, System.Span<T>)",
        };

        [Fact]
        public void EveryModelledApiHasTheSymbolTheModelNames()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, """
                using System; using System.Buffers; using System.Collections.Generic; using System.Linq;
                public class C {
                  ReadOnlySequence<byte> _s;
                  public int[] M(IReadOnlyList<Dictionary<string, string>> l, Span<byte> d, int i, long n) {
                    var set = new HashSet<string>(); set.UnionWith(l[0].Keys);
                    l[0].TryGetValue("a", out var v); l[0].ContainsKey("a");
                    _s.Slice(n).Slice(i, i).Slice(n, n); BuffersExtensions.CopyTo(_s, d);
                    return l.Select(x => 1).OfType<int>().ToArray();
                  }
                }
                """);
            var tree = compilation.SyntaxTrees[0];
            var model = compilation.GetSemanticModel(tree);
            var found = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes()
                .Select(node => model.GetSymbolInfo(node, TestContext.Current.CancellationToken).Symbol)
                .Where(symbol => symbol is IMethodSymbol or IPropertySymbol)
                .Select(static symbol => FrameworkApi.FullSymbol(symbol!))
                .ToHashSet(System.StringComparer.Ordinal);
            var missing = Expected.Where(expected => !found.Contains(expected)).ToList();
            Assert.True(missing.Count == 0, "missing: " + string.Join(" ;; ", missing) + "\nfound: " + string.Join(" ;; ", found.OrderBy(static f => f, System.StringComparer.Ordinal)));
        }
    }
}
