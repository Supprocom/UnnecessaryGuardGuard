using System;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A method is read under its own file's limits, whichever file asks what it returns.</summary>
    public sealed class CalleeTreeLimitTests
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

        // Only with the raised limit is Count known to return 10, which makes the test of it in the other file unnecessary.
        [Theory]
        [InlineData(0, true)]
        [InlineData(1, false)]
        [InlineData(-1, false)]
        public async Task ALimitOfTheCalleesFileCountsForItsCallers(int raised, bool unnecessary)
        {
            var options = HarnessOptions.Default;
            var compilation = AnalyzerHarness.Compile(options, FileA, FileB);
            Assert.True(AnalyzerHarness.CompilerErrors(compilation).IsEmpty);
            var baseOptions = AnalyzerHarness.AnalyzerOptionsFor(compilation, options);
            var trees = compilation.SyntaxTrees.ToList();
            var provider = raised < 0
                ? baseOptions.AnalyzerConfigOptionsProvider
                : new PerTreeProvider(baseOptions.AnalyzerConfigOptionsProvider, trees[raised].FilePath, "ugg_limit_widen_after_visits", "50");
            var withAnalyzers = compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer()), new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, provider));

            var all = await withAnalyzers.GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            AnalyzerHarness.FailOnAnalyzerCrash(all);
            Assert.Equal(unnecessary, all.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal) && d.Location.SourceTree == trees[1]));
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
