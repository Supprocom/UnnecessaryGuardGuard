using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>
    /// A body's solve is kept and shared by the views of the facts. A view with a check taken as removed, and the view without,
    /// must each get what the body says under its own answers, whichever of the two solved it first.
    /// </summary>
    public sealed class KeptSolveAcrossViewsTests
    {
        [Fact]
        public void ASolveThatRestsOnAThrowHelperIsNotTakenOnceTheHelpersCheckIsRemoved()
        {
            CrossProbe probe = CrossProbe.Create("""
                    public static void Require(bool ok) { if (!ok) throw new ArgumentException(); }

                    public static void M(string? a)
                    {
                        Require(a != null);
                        Probe(a);
                    }
                """);

            Assert.Equal(NullState.NotNull, Probed(probe, probe.Facts).Nullness);
            Assert.Equal(NullState.Either, Probed(probe, Without(probe, "!ok")).Nullness);
        }

        [Fact]
        public void ASolveThatWasToldNoValidatorFactsIsNotTakenWhereTheValidatorHasThem()
        {
            CrossProbe probe = CrossProbe.Create(
                """
                    public static void M(D d)
                    {
                        d.Check();
                        Probe(d.N);
                    }
                """,
                // N is get-only: what a validator leaves is read only of a property that the constructor alone writes.
                after: "public sealed class D { public D(int n) { N = n; } public static D Make(int n) => new D(n); "
                    + "public int N { get; } public void Check() { if (N < 0) throw new InvalidOperationException(); } }");

            Assert.True(Probed(probe, Without(probe, "N < 0")).Range.Contains(-1));
            Assert.False(Probed(probe, probe.Facts).Range.Contains(-1));
        }

        // What the engine knows of the argument of M's probe call, solved over one view. Every view solves the same body.
        private static ValueFact Probed(CrossProbe probe, CompilationFacts view)
        {
            IMethodSymbol method = probe.Method("M");
            IOperation root = view.BodyRootOf(method)!;
            MethodFacts facts = MethodFacts.Create(method, root, isPackable: false, view)!;
            IInvocationOperation call = root.DescendantsAndSelf()
                .OfType<IInvocationOperation>()
                .Single(invocation => string.Equals(invocation.TargetMethod.Name, "Probe", System.StringComparison.Ordinal));
            FactState state = facts.FactsBefore(call)!;
            return facts.Evaluate(state, call.Arguments[0].Value);
        }

        private static CompilationFacts Without(CrossProbe probe, string condition)
        {
            // The harness compiles C and the types written after it as one tree.
            SyntaxTree tree = probe.Type.DeclaringSyntaxReferences[0].SyntaxTree;
            TextSpan span = tree.GetRoot()
                .DescendantNodes()
                .OfType<IfStatementSyntax>()
                .Single(test => string.Equals(test.Condition.ToString(), condition, System.StringComparison.Ordinal))
                .Condition.Span;
            return probe.Facts.WithRemovedConditions(new Dictionary<SyntaxTree, ImmutableArray<TextSpan>> { [tree] = ImmutableArray.Create(span) });
        }
    }
}
