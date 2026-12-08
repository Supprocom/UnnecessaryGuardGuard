using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Soundness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// A cut-off (here the step budget of each cross-method question, set to nothing) may only lose precision: every Class 1
    /// report made with the cut must also be made without it, and the cut loses some.
    /// </summary>
    public sealed class CutOffTests
    {
        private static readonly string[] Members =
        {
            "private static void Use(int n) { if (n < 0) throw new ArgumentException(); } public void A() { Use(5); Use(7); }",
            "private readonly int _f; public C() { _f = 3; } public void M() { if (_f < 0) throw new InvalidOperationException(); }",
            "private static int Get() => 4; public void M() { if (Get() < 0) throw new InvalidOperationException(); }",
            "private static int Pick(bool b) => b ? 1 : 9; public void M(bool b) { int v = Pick(b); if (v > 10 || v < 0) throw new InvalidOperationException(); }",
            "public sealed class Scope { public Scope(System.Collections.Immutable.ImmutableArray<object> list, object? s) { List = list; Index = s is null ? -1 : list.IndexOf(s); } public System.Collections.Immutable.ImmutableArray<object> List { get; } public int Index { get; } }\n"
                + "public object? M(Scope scope) { if (scope.List.IsDefault || scope.Index < 0) { return null; } return scope; }",
            "private sealed class S { } private sealed class K { } private static S? Find(int a, string b) => a < 0 || b.Length == 0 ? null : new S(); private static K? KeyOf(string b) => b.Length > 3 ? new K() : null;\n"
                + "public object? M(int a, string l) { S? source = Find(a, l); K? key = KeyOf(l); if (source is null || key is null) { return null; } return source; }",
        };

        [Fact]
        public async Task ACutOffOfTheCrossMethodFactsNeverAddsAReportAsync()
        {
            int full = 0;
            int cut = 0;
            foreach (string source in Corpus())
            {
                var withBudget = await ReportsAsync(source, null).ConfigureAwait(true);
                var withoutBudget = await ReportsAsync(source, 0).ConfigureAwait(true);
                Assert.True(
                    withoutBudget.IsSubsetOf(withBudget),
                    "Reports only the cut-off run makes: " + string.Join(", ", withoutBudget.Except(withBudget, StringComparer.Ordinal)) + "\n" + source);
                full += withBudget.Count;
                cut += withoutBudget.Count;
            }

            Assert.True(cut < full, "The cut should lose some reports: " + cut + " against " + full);
        }

        private static IEnumerable<string> Corpus()
        {
            foreach (string members in Members)
            {
                yield return Wrap(members);
            }

            var generator = new ProgramGenerator(new SoundnessRandom(77));
            for (int batch = 0; batch < 3; batch++)
            {
                yield return ProgramRenderer.RenderBatch(Enumerable.Range(0, 15).Select(_ => generator.Next()).ToList(), new List<PartSpan>());
            }
        }

        private static async Task<HashSet<string>> ReportsAsync(string source, int? crossMethodSteps)
        {
            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, crossMethodSteps is { } steps ? new UggAnalyzer(steps) : new UggAnalyzer()).ConfigureAwait(true);
            return diagnostics
                .Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003")
                .Select(d => d.Id + "@" + d.Location.SourceSpan.Start)
                .ToHashSet(StringComparer.Ordinal);
        }
    }
}
