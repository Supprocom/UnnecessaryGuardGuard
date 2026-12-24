using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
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
            }
            """;

        private static readonly AnalysisLimits Limits = AnalysisLimits.Defaults with { CrossMethodDepth = 2 };

        private static (CompilationFacts Facts, IMethodSymbol Start) Fresh()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Source);
            var start = (IMethodSymbol)compilation.GetTypeByMetadataName("C")!.GetMembers("A").Single();
            return (new CompilationFacts(compilation, isPackable: false, Limits), start);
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
