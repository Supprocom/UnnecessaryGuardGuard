using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// A per-tree limit (an .editorconfig of one file) must not make the output depend on which file's callbacks run first: the
    /// facts of a method reached from its own tree and through the cross-method route from another tree are the same either way.
    /// </summary>
    public sealed class PerTreeLimitOrderTests
    {
        private const string FileA = """
            using System;
            public static class A
            {
                public static int Count()
                {
                    int i;
                    for (i = 0; i < 10; i++) { }
                    int j;
                    for (j = 0; j < 10; j++) { }
                    if (j > 10) { throw new InvalidOperationException("j"); }
                    return i;
                }
            }
            """;

        private const string FileB = """
            using System;
            public static class B
            {
                public static void Use()
                {
                    if (A.Count() != 10) { throw new InvalidOperationException("count"); }
                }
            }
            """;

        private const string WidenKey = "ugg_limit_widen_after_visits";

        [Fact]
        public async Task TheOutputDoesNotDependOnWhichTreeIsAnalyzedFirstWhenOneTreeRaisesALimit()
        {
            var control = await AnalyzeAsync(treeLimit: null, aFirst: true);
            var ab1 = await AnalyzeAsync(treeLimit: "50", aFirst: true);
            var ba1 = await AnalyzeAsync(treeLimit: "50", aFirst: false);
            var ab2 = await AnalyzeAsync(treeLimit: "50", aFirst: true);
            var ba2 = await AnalyzeAsync(treeLimit: "50", aFirst: false);

            Assert.False(string.Equals(control, ab1, StringComparison.Ordinal), "the raised limit changes the output, so the test can tell the orders apart");
            Assert.Equal(ab1, ba1, StringComparer.Ordinal);
            Assert.Equal(ab1, ab2, StringComparer.Ordinal);
            Assert.Equal(ab1, ba2, StringComparer.Ordinal);
        }

        private static async Task<string> AnalyzeAsync(string? treeLimit, bool aFirst)
        {
            var options = HarnessOptions.Default;
            var compilation = AnalyzerHarness.Compile(options, FileA, FileB);
            Assert.True(AnalyzerHarness.CompilerErrors(compilation).IsEmpty);
            var baseOptions = AnalyzerHarness.AnalyzerOptionsFor(compilation, options);
            var provider = treeLimit is null
                ? baseOptions.AnalyzerConfigOptionsProvider
                : new PerTreeProvider(baseOptions.AnalyzerConfigOptionsProvider, compilation.SyntaxTrees.First().FilePath, WidenKey, treeLimit);
            var withAnalyzers = compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer()), new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, provider));
            var cancellationToken = TestContext.Current.CancellationToken;
            var trees = aFirst ? compilation.SyntaxTrees.ToList() : compilation.SyntaxTrees.Reverse().ToList();
            foreach (var tree in trees)
            {
                await withAnalyzers.GetAnalyzerSemanticDiagnosticsAsync(compilation.GetSemanticModel(tree), null, cancellationToken).ConfigureAwait(true);
            }

            var all = await withAnalyzers.GetAnalyzerDiagnosticsAsync(cancellationToken).ConfigureAwait(true);
            AnalyzerHarness.FailOnAnalyzerCrash(all);
            return string.Join(
                "\n",
                all.Where(d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal))
                    .Select(d => d.Id + " " + d.Location.SourceTree?.FilePath + ":" + d.Location.SourceSpan.Start.ToString(CultureInfo.InvariantCulture) + " " + d.GetMessage(CultureInfo.InvariantCulture))
                    .OrderBy(line => line, StringComparer.Ordinal));
        }

        private sealed class PerTreeProvider : AnalyzerConfigOptionsProvider
        {
            private readonly AnalyzerConfigOptionsProvider _inner;
            private readonly string _path;
            private readonly string _key;
            private readonly string _value;

            public PerTreeProvider(AnalyzerConfigOptionsProvider inner, string path, string key, string value)
            {
                _inner = inner;
                _path = path;
                _key = key;
                _value = value;
            }

            public override AnalyzerConfigOptions GlobalOptions => _inner.GlobalOptions;

            public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) =>
                string.Equals(tree.FilePath, _path, StringComparison.Ordinal) ? new Overlay(_inner.GetOptions(tree), _key, _value) : _inner.GetOptions(tree);

            public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _inner.GetOptions(textFile);
        }

        private sealed class Overlay : AnalyzerConfigOptions
        {
            private readonly AnalyzerConfigOptions _inner;
            private readonly string _key;
            private readonly string _value;

            public Overlay(AnalyzerConfigOptions inner, string key, string value)
            {
                _inner = inner;
                _key = key;
                _value = value;
            }

            public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value)
            {
                if (string.Equals(key, _key, StringComparison.OrdinalIgnoreCase))
                {
                    value = _value;
                    return true;
                }

                return _inner.TryGetValue(key, out value);
            }
        }
    }
}
