using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>A method whose fact solver runs out of steps drops its facts; that is counted and shown with the other dial hits (spec 14).</summary>
    public sealed class NonConvergenceTests
    {
        private const string Source = """
            class C
            {
                static int M(int n)
                {
                    var sum = 0;
                    for (var i = 0; i < n; i++) { if (i % 2 == 0) { sum += i; } else { sum -= i; } }
                    return sum;
                }
            }
            """;

        private static (MethodFacts? Facts, DialHits Hits) Solve(int? stepLimit)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Source);
            var tree = compilation.SyntaxTrees.First();
            var model = compilation.GetSemanticModel(tree);
            var declaration = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<MethodDeclarationSyntax>().First();
            var method = Assert.IsAssignableFrom<IMethodSymbol>(model.GetDeclaredSymbol(declaration, TestContext.Current.CancellationToken));
            var root = model.GetOperation(declaration, TestContext.Current.CancellationToken);
            Assert.NotNull(root);
            var hits = new DialHits();
            using (hits.Enter())
            {
                var facts = MethodFacts.Create(method, root, isPackable: false, NoSymbolFacts.Instance, stepLimit: stepLimit);
                return (facts, hits);
            }
        }

        [Fact]
        public void AMethodThatRunsOutOfStepsIsCountedAndShown()
        {
            var (facts, hits) = Solve(stepLimit: 3);

            Assert.NotNull(facts);
            Assert.False(facts.Converged);
            Assert.Equal(1, hits.NonConvergence);
            Assert.Equal("dial hits: non-convergence 1", hits.Describe(crossMethod: 0));
        }

        [Fact]
        public void AMethodThatConvergesIsNotCounted()
        {
            var (facts, hits) = Solve(stepLimit: null);

            Assert.NotNull(facts);
            Assert.True(facts.Converged);
            Assert.Equal(0, hits.NonConvergence);
            Assert.Equal(string.Empty, hits.Describe(crossMethod: 0));
        }
    }
}
