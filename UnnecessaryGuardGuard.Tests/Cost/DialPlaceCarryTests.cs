using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// A kept answer carries the places where it hit a dial: whoever takes it lists the same places as one who works it out anew, whichever
    /// route the answer comes by and whether or not the thread that worked it out had a list of its own.
    /// </summary>
    public sealed class DialPlaceCarryTests
    {
        private const string Source = """
            public static class C
            {
                public static int Use() => A();
                private static int A() => B();
                private static int B() => D();
                private static int D() => E();
                private static int E() => 5;
                private static int F() => G();
                private static int G() => H();
                private static int H() => I();
                private static int I() => 7;
            }
            """;

        private static readonly AnalysisLimits Limits = AnalysisLimits.Defaults with { CrossMethodDepth = 2 };

        private static (CompilationFacts Facts, IMethodSymbol Start) Fresh()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Source);
            var start = (IMethodSymbol)compilation.GetTypeByMetadataName("C")!.GetMembers("A").Single();
            return (new CompilationFacts(compilation, isPackable: false, Limits), start);
        }

        // A kept solution whose one question is whether the method is pure, with the answer it expects.
        private static bool Check(CompilationFacts facts, IMethodSymbol method, bool pure, DialCuts cuts)
        {
            var receipt = new SolveReceipt(
                SolveReceipt.Empty.Facts,
                ImmutableArray.Create((method, pure, cuts)),
                SolveReceipt.Empty.SharedFields,
                SolveReceipt.Empty.MemberFacts,
                SolveReceipt.Empty.Calls,
                SolveReceipt.Empty.OutCalls,
                SolveReceipt.Empty.ThrowHelpers,
                SolveReceipt.Empty.ValidatorsWithoutFacts);
            return CompilationFacts.TryMatchAndReplaySolveReceipt(facts, receipt, exactNeeded: true, out _);
        }

        // One body has a kept solution that asks about A and no longer fits; another body asks about F. In one order the solution is
        // kept by the time the first body is asked and gets checked, in the other there is nothing to check.
        [Fact]
        public void ACheckThatFailsListsNoPlace()
        {
            var (facts, start) = Fresh();
            var (other, same) = Fresh();
            var second = (IMethodSymbol)start.ContainingType.GetMembers("F").Single();
            var secondOfOther = (IMethodSymbol)same.ContainingType.GetMembers("F").Single();

            var unfit = !other.IsPure(same);
            var withoutCheck = PlacesOf(() => _ = other.IsPure(secondOfOther));
            var withCheck = PlacesOf(() =>
            {
                Assert.False(Check(facts, start, unfit, DialCuts.None));
                _ = facts.IsPure(second);
            });

            Assert.NotEmpty(withoutCheck);
            Assert.Equal(withoutCheck, withCheck);
        }

        [Fact]
        public void WhoAsksAfterAFailedCheckListsThePlace()
        {
            var (facts, start) = Fresh();
            var (other, same) = Fresh();
            var anew = PlacesOf(() => _ = other.IsPure(same));
            var unfit = !other.IsPure(same);
            _ = PlacesOf(() => Assert.False(Check(facts, start, unfit, DialCuts.None)));

            var later = PlacesOf(() => _ = facts.IsPure(start));

            Assert.NotEmpty(anew);
            Assert.Equal(anew, later);
        }

        [Fact]
        public void ACheckThatFitsListsThePlace()
        {
            var (facts, start) = Fresh();
            var (other, same) = Fresh();
            var anew = PlacesOf(() => _ = other.IsPure(same));
            var pure = other.IsPure(same);
            var cuts = other.CutsOfPure(same);

            var checkedPlaces = PlacesOf(() => Assert.True(Check(facts, start, pure, cuts)));

            Assert.NotEmpty(anew);
            Assert.Equal(anew, checkedPlaces);
        }

        private static string[] PlacesOf(Action ask)
        {
            var dials = new DialHits();
            using (dials.Enter())
            {
                ask();
            }

            return dials.Sites.Select(site => site.Kind + " " + site.Span).OrderBy(place => place, StringComparer.Ordinal).ToArray();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void TheSecondToAskListsTheSamePlacesAsTheFirst(bool pure)
        {
            var (facts, start) = Fresh();
            Action ask = pure ? () => _ = facts.IsPure(start) : () => _ = facts.FactOf(start);

            var anew = PlacesOf(ask);
            var kept = PlacesOf(ask);

            Assert.NotEmpty(anew);
            Assert.Equal(anew, kept);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AnAnswerWorkedOutWithoutAListStillBringsItsPlaces(bool pure)
        {
            var (facts, start) = Fresh();
            var (other, same) = Fresh();
            var anew = PlacesOf(pure ? () => _ = other.IsPure(same) : () => _ = other.FactOf(same));

            // No list on this thread while the answer is worked out and kept.
            if (pure)
            {
                _ = facts.IsPure(start);
            }
            else
            {
                _ = facts.FactOf(start);
            }

            var kept = PlacesOf(pure ? () => _ = facts.IsPure(start) : () => _ = facts.FactOf(start));

            Assert.NotEmpty(anew);
            Assert.Equal(anew, kept);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void AnAnswerTakenFromAnotherViewBringsItsPlaces(bool pure)
        {
            var (facts, start) = Fresh();
            var view = facts.ForMode(RouteMode.AssumeUnresolvedMiss);

            var anew = PlacesOf(pure ? () => _ = facts.IsPure(start) : () => _ = facts.FactOf(start));
            var across = PlacesOf(pure ? () => _ = view.IsPure(start) : () => _ = view.FactOf(start));

            Assert.NotEmpty(anew);
            Assert.Equal(anew, across);
        }
    }
}
