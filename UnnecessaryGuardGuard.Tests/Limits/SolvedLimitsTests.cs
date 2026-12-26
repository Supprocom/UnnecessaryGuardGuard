using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.FactEngine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A body is solved, and later asked, under the limits of its own file, whatever the file that asks has.</summary>
    public sealed class SolvedLimitsTests
    {
        // Seventy values, more than the default small set holds.
        private const string SeventyValues = "1 or 3 or 5 or 7 or 9 or 11 or 13 or 15 or 17 or 19 or 21 or 23 or 25 or 27 or 29 or 31 or 33 or 35 or 37 or 39 or 41 or 43 or 45 or 47 or 49 or 51 or 53 or 55 or 57 or 59 or 61 or 63 or 65 or 67 or 69 or 71 or 73 or 75 or 77 or 79 or 81 or 83 or 85 or 87 or 89 or 91 or 93 or 95 or 97 or 99 or 101 or 103 or 105 or 107 or 109 or 111 or 113 or 115 or 117 or 119 or 121 or 123 or 125 or 127 or 129 or 131 or 133 or 135 or 137 or 139";

        private static readonly AnalysisLimits Raised = AnalysisLimits.Defaults with { SmallSetSize = 100, WidenAfterVisits = 50 };

        private const string Callee = """
            public static class A
            {
                public static void Check()
                {
                    int i;
                    for (i = 0; i < 10; i++) { }
                    int j;
                    for (j = 0; j < 10; j++) { }
                    if (j > 10) { throw new System.InvalidOperationException("j"); }
                }
            }
            """;

        private const string Caller = """
            public static class B
            {
                public static void Use() { A.Check(); }
            }
            """;

        // What is assumed after the solve keeps its seventy values where the body's own file raised the limit, and only there.
        [Theory]
        [InlineData(true, false, true)]
        [InlineData(false, true, false)]
        public void ALaterQueryRunsUnderTheLimitsTheBodyWasSolvedWith(bool calleeRaised, bool askerRaised, bool kept)
        {
            FactProbe probe;
            using (AnalysisLimits.Enter(calleeRaised ? Raised : AnalysisLimits.Defaults))
            {
                probe = FactProbe.Create("static void M(int x) { Probe(x is " + SeventyValues + "); }");
            }

            using AnalysisLimits.Scope asker = AnalysisLimits.Enter(askerRaised ? Raised : AnalysisLimits.Defaults);
            var test = Assert.IsAssignableFrom<IIsPatternOperation>(probe.Argument(0));
            FactState narrowed = probe.Facts.Assume(probe.State(0), test, truth: true);
            TrackedValue? x = probe.Facts.Context.TryGetKey(test.Value);
            Assert.NotNull(x);
            Assert.Equal(kept, !narrowed.Get(x).Set.IsTop);
        }

        // Only with the raised limit is the throw of Check known to be dead, which makes a call of it silent.
        [Theory]
        [InlineData(true, false, true)]
        [InlineData(false, true, false)]
        public void ACalleeIsSolvedUnderItsOwnFilesLimits(bool calleeRaised, bool callerRaised, bool silent)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Callee, Caller);
            Assert.True(AnalyzerHarness.CompilerErrors(compilation).IsEmpty);
            var trees = compilation.SyntaxTrees.ToList();
            var facts = new CompilationFacts(compilation, isPackable: false)
            {
                TreeLimits = tree => (tree == trees[0] ? calleeRaised : callerRaised) ? Raised : AnalysisLimits.Defaults,
            };
            SemanticModel model = compilation.GetSemanticModel(trees[1]);
            var token = TestContext.Current.CancellationToken;
            var declaration = trees[1].GetRoot(token).DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
            var use = Assert.IsAssignableFrom<IMethodSymbol>(model.GetDeclaredSymbol(declaration, token));
            IOperation root = model.GetOperation(declaration, token)!;

            using AnalysisLimits.Scope asker = AnalysisLimits.Enter(callerRaised ? Raised : AnalysisLimits.Defaults);
            MethodFacts callerFacts = MethodFacts.Create(use, root, isPackable: false, facts)!;
            var call = root.DescendantsAndSelf().OfType<IInvocationOperation>().Single();
            Assert.Equal(silent, CalleeEffects.IsSilentInState(call, callerFacts, callerFacts.FactsBefore(call)!));
        }
    }
}
