using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.FactEngine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// Lightweight regression checks for iterative operation walks, deduplicated definition read sets
    /// on long left-deep binary chains, and depth-cut precedence in <see cref="CompilationFacts.MemberFactOf"/>.
    /// </summary>
    public sealed class OperationChainCostTests
    {
        private const int SumTerms = 200;

        [Fact]
        public void OperationWalkMatchesDescendantsAndSelfInPreOrder()
        {
            string sum = string.Join(" + ", Enumerable.Repeat("a", SumTerms));
            string source = "public static class C { public static int M(int a) { int b = " + sum + "; return b; } }";
            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            SyntaxTree tree = compilation.SyntaxTrees[0];
            SemanticModel model = compilation.GetSemanticModel(tree);
            VariableDeclaratorSyntax declarator = tree.GetRoot(TestContext.Current.CancellationToken)
                .DescendantNodes()
                .OfType<VariableDeclaratorSyntax>()
                .Single();
            Assert.NotNull(declarator.Initializer);
            IOperation? initValue = model.GetOperation(declarator.Initializer.Value, TestContext.Current.CancellationToken);
            Assert.NotNull(initValue);

            var expected = initValue.DescendantsAndSelf().ToList();
            var actual = new List<IOperation>(expected.Count);
            OperationWalk.Visit(initValue, ref actual, CollectNode);

            Assert.Equal(expected.Count, actual.Count);
            for (int i = 0; i < expected.Count; i++)
            {
                Assert.Same(expected[i], actual[i]);
            }
        }

        [Fact]
        public void SumChainDefinitionDeduplicatesRepeatedReads()
        {
            string sum = string.Join(" + ", Enumerable.Repeat("a", SumTerms));
            FactProbe probe = FactProbe.Create("static void M(int a) { int b = " + sum + "; Probe(b); }");
            FactState state = probe.State(0);

            KeyValuePair<TrackedValue, FactDefinition> entry = Assert.Single(
                state.Definitions,
                static pair => string.Equals(pair.Key.Symbol?.Name, "b", StringComparison.Ordinal));
            TrackedValue onlyRead = Assert.Single(entry.Value.Reads);
            Assert.Equal("a", onlyRead.Symbol?.Name);
        }

        [Fact]
        public void MemberFactOfEnforcesCrossMethodDepthBeforeWarmCache()
        {
            const string Source = """
                public readonly struct Holder
                {
                    public int Count { get; }
                }

                public static class C
                {
                    public static void Entry(Holder h)
                    {
                        if (h.Count <= 0)
                        {
                            return;
                        }

                        Middle(h);
                    }

                    private static void Middle(Holder h) => Leaf(h);

                    private static void Leaf(Holder h)
                    {
                        _ = h.Count;
                    }
                }
                """;

            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            INamedTypeSymbol? holder = compilation.GetTypeByMetadataName("Holder");
            INamedTypeSymbol? type = compilation.GetTypeByMetadataName("C");
            Assert.NotNull(holder);
            Assert.NotNull(type);
            IPropertySymbol countProp = (IPropertySymbol)holder.GetMembers("Count").Single();
            IParameterSymbol middleParam = ((IMethodSymbol)type.GetMembers("Middle").Single()).Parameters[0];
            IParameterSymbol leafParam = ((IMethodSymbol)type.GetMembers("Leaf").Single()).Parameters[0];

            var facts = new CompilationFacts(compilation, isPackable: false, AnalysisLimits.Defaults with { CrossMethodDepth = 1 });
            ValueFact warmMiddle = facts.MemberFactOf(middleParam, countProp);
            Assert.Equal(1L, warmMiddle.Range.Lo);

            var dials = new DialHits();
            ValueFact leafFact;
            using (dials.Enter())
            {
                leafFact = facts.MemberFactOf(leafParam, countProp);
            }

            Assert.True(leafFact.SameAs(ValueFact.Top));
            Assert.Contains(dials.Sites, static site => site.Kind == DialKind.CrossMethodDepth);
        }

        private static bool CollectNode(IOperation node, ref List<IOperation> visited)
        {
            visited.Add(node);
            return true;
        }
    }
}
