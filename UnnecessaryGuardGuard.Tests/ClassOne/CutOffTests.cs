using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Answer 1 forced cut-off checks: a cut-off on either dial (cross-method step budget or refinement depth) must never add
    /// a Class 1 (UGG1001-1003) or Class 2 (UGG2001-2003) report, and every UGG6001-6003 report it adds must name the dial
    /// that cut it.
    /// </summary>
    public sealed class CutOffTests
    {
        private static readonly string[] Members =
        {
            "private static void Use(int n) { if (n < 0) throw new ArgumentException(); } public void A() { Use(5); Use(7); }",
            "private readonly int _f; public C() { _f = 3; } public void M() { if (_f < 0) throw new InvalidOperationException(); }",
            "private static int Get() => 4; public void M() { if (Get() < 0) throw new InvalidOperationException(); }",
            "private static int Pick(bool b) => b ? 1 : 9; public void M(bool b) { int v = Pick(b); if (v > 10 || v < 0) throw new InvalidOperationException(); }",
            "public void Deep(int x) { int five = 5; if (((five >= 0) == false) || x > 100) throw new InvalidOperationException(); }",
            "private static int Five() => 5; private static void Need([UnnecessaryGuardGuard.InRange(0, 10)] int v) { } public void ContractByCall() => Need(Five());",
            "private static void Need([UnnecessaryGuardGuard.InRange(0, 10)] int v) { } public void ContractByDepth(int x) { int five = 5; if ((five < 0) == true) Need(x); }",
            "public sealed class Scope { public Scope(System.Collections.Immutable.ImmutableArray<object> list, object? s) { List = list; Index = s is null ? -1 : list.IndexOf(s); } public System.Collections.Immutable.ImmutableArray<object> List { get; } public int Index { get; } }\n"
                + "public object? M(Scope scope) { if (scope.List.IsDefault || scope.Index < 0) { return null; } return scope; }",
            "private sealed class S { } private sealed class K { } private static S? Find(int a, string b) => a < 0 || b.Length == 0 ? null : new S(); private static K? KeyOf(string b) => b.Length > 3 ? new K() : null;\n"
                + "public object? M(int a, string l) { S? source = Find(a, l); K? key = KeyOf(l); if (source is null || key is null) { return null; } return source; }",
        };

        [Fact]
        public Task ACutOffOfTheCrossMethodFactsNeverAddsAClassOneOrTwoReportAndNamesAddedContractCutsAsync() =>
            AssertDialCutBehaviourAsync(
                new UggAnalyzer(crossMethodSteps: 0, refinementDepth: null),
                "cut by cross-method budget");

        [Fact]
        public Task ACutOffOfTheRefinementDepthNeverAddsAClassOneOrTwoReportAndNamesAddedContractCutsAsync() =>
            AssertDialCutBehaviourAsync(
                new UggAnalyzer(crossMethodSteps: null, refinementDepth: 1),
                "cut by refinement depth");

        private static async Task AssertDialCutBehaviourAsync(UggAnalyzer cutAnalyzer, string expectedDialReason)
        {
            int fullProofs = 0;
            int cutProofs = 0;
            int addedContracts = 0;
            foreach (string source in Corpus())
            {
                CSharpCompilation compilation = AnalyzerHarness.Compile(GeneratedLibraries.Options, source);
                var fullDiagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer()).ConfigureAwait(true);
                var cutDiagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, cutAnalyzer).ConfigureAwait(true);

                HashSet<string> withBudget = ProofReports(fullDiagnostics);
                HashSet<string> withoutBudget = ProofReports(cutDiagnostics);
                Assert.True(
                    withoutBudget.IsSubsetOf(withBudget),
                    "Class 1/2 reports only the cut-off run makes: " + string.Join(", ", withoutBudget.Except(withBudget, StringComparer.Ordinal)) + "\n" + source);
                fullProofs += withBudget.Count;
                cutProofs += withoutBudget.Count;

                HashSet<string> uncutContracts = ContractKeys(fullDiagnostics);
                foreach (Diagnostic contract in cutDiagnostics.Where(IsContractReport))
                {
                    if (!uncutContracts.Contains(KeyOf(contract)))
                    {
                        addedContracts++;
                        Assert.Contains(expectedDialReason, contract.GetMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
                    }
                }
            }

            Assert.True(cutProofs < fullProofs, "The cut should lose some Class 1/2 reports: " + cutProofs + " against " + fullProofs);
            Assert.True(addedContracts > 0, "The cut should add at least one unproven contract report naming " + expectedDialReason);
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

        private static HashSet<string> ProofReports(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics
                .Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG2001" or "UGG2002" or "UGG2003")
                .Select(KeyOf)
                .ToHashSet(StringComparer.Ordinal);

        private static HashSet<string> ContractKeys(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics.Where(IsContractReport).Select(KeyOf).ToHashSet(StringComparer.Ordinal);

        private static bool IsContractReport(Diagnostic diagnostic) =>
            diagnostic.Id is "UGG6001" or "UGG6002" or "UGG6003";

        private static string KeyOf(Diagnostic diagnostic) =>
            diagnostic.Id + "@" + diagnostic.Location.SourceSpan.Start.ToString(CultureInfo.InvariantCulture);
    }
}
