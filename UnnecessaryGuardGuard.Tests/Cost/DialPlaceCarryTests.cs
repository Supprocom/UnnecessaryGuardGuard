using System;
using System.Collections.Immutable;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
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

        [Fact]
        public void ADiscardedRequestAttemptListsNoPlace()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Source);
            var start = (IMethodSymbol)compilation.GetTypeByMetadataName("C")!.GetMembers("A").Single();
            var place = start.DeclaringSyntaxReferences.Single().GetSyntax(TestContext.Current.CancellationToken);
            var limited = new CompilationFacts(compilation, isPackable: false, Limits with { CrossMethodSteps = 0 });
            var dials = new DialHits();
            Footprint outerReads;
            using (dials.Enter())
            using (Footprint.Record(out outerReads))
            {
                bool committed = InvokeRequestAttempt(limited, start, allowUpperBoundReuse: true, place, discardAttempt: true, out _);
                Assert.False(committed);
            }

            Assert.Empty(dials.Sites);
            Assert.Equal(0, dials.RefinementDepth);
            Assert.Empty(PlacesOf(() => Footprint.Use(outerReads)));
        }

        [Fact]
        public void ACommittedRequestAttemptListsItsPlacesAndEngineHitsOnce()
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Source);
            var start = (IMethodSymbol)compilation.GetTypeByMetadataName("C")!.GetMembers("A").Single();
            var place = start.DeclaringSyntaxReferences.Single().GetSyntax(TestContext.Current.CancellationToken);
            var facts = new CompilationFacts(compilation, isPackable: false, Limits);
            var dials = new DialHits();
            Footprint outerReads;
            using (dials.Enter())
            using (Footprint.Record(out outerReads))
            {
                bool committed = InvokeRequestAttempt(facts, start, allowUpperBoundReuse: false, place, discardAttempt: false, out int value);
                Assert.True(committed);
                Assert.Equal(1, value);
            }

            var expected = new[] { DialKind.CrossMethodDepth + " " + place.Span };
            var recorded = dials.Sites.Select(site => site.Kind + " " + site.Span).OrderBy(item => item, StringComparer.Ordinal).ToArray();
            Assert.Equal(expected, recorded);
            Assert.Equal(1, dials.RefinementDepth);
            Assert.Equal(expected, PlacesOf(() => Footprint.Use(outerReads)));
        }

        [Fact]
        public void PureCallReturnRespectsCachedHelperDepthMargin()
        {
            const string helperChain = """
                public static class HelperChain
                {
                    public static int Top(int x) => First(x) + 1;
                    private static int First(int x) => Second(x) + 1;
                    private static int Second(int x) => Third(x) + 1;
                    private static int Third(int x) => x + 1;
                }
                """;
            var depthThree = AnalysisLimits.Defaults with { CrossMethodDepth = 3 };
            var arg = ImmutableArray.Create(ValueFact.Top.WithRange(Interval.Point(5)));

            var coldCompilation = AnalyzerHarness.Compile(HarnessOptions.Default, helperChain);
            var coldTop = (IMethodSymbol)coldCompilation.GetTypeByMetadataName("HelperChain")!.GetMembers("Top").Single();
            var coldFacts = new CompilationFacts(coldCompilation, isPackable: false, depthThree);
            ValueFact? coldResult = null;
            var coldPlaces = PlacesOf(() => coldResult = coldFacts.ReturnFactOfCall(coldTop, arg));

            var warmCompilation = AnalyzerHarness.Compile(HarnessOptions.Default, helperChain);
            var warmType = warmCompilation.GetTypeByMetadataName("HelperChain")!;
            var warmTop = (IMethodSymbol)warmType.GetMembers("Top").Single();
            var warmFirst = (IMethodSymbol)warmType.GetMembers("First").Single();
            var warmSecond = (IMethodSymbol)warmType.GetMembers("Second").Single();
            var warmFacts = new CompilationFacts(warmCompilation, isPackable: false, depthThree);
            _ = warmFacts.ReturnFactOfCall(warmSecond, arg);
            _ = warmFacts.ReturnFactOfCall(warmFirst, arg);
            ValueFact? warmResult = null;
            var warmPlaces = PlacesOf(() => warmResult = warmFacts.ReturnFactOfCall(warmTop, arg));

            Assert.NotEmpty(coldPlaces);
            Assert.Equal(coldPlaces, warmPlaces);
            Assert.NotNull(coldResult);
            Assert.NotNull(warmResult);
            Assert.True(coldResult.SameAs(warmResult));
        }

        private static bool InvokeRequestAttempt(
            CompilationFacts facts,
            ISymbol key,
            bool allowUpperBoundReuse,
            SyntaxNode place,
            bool discardAttempt,
            out int result)
        {
            var tryAttempt = typeof(CompilationFacts).GetMethod("TryRunRequestAttempt", BindingFlags.Instance | BindingFlags.NonPublic)!
                .MakeGenericMethod(typeof(int));
            var requestType = typeof(CompilationFacts).GetNestedType("Request", BindingFlags.NonPublic)!;
            var markUpper = requestType.GetMethod("MarkUpperBoundReuse", BindingFlags.Instance | BindingFlags.Public)!;
            var checkBudget = requestType.GetMethod("CheckBudget", BindingFlags.Instance | BindingFlags.Public)!;
            var bodyMethod = typeof(DialPlaceCarryTests).GetMethod(nameof(RunRequestAttemptBody), BindingFlags.Static | BindingFlags.NonPublic)!;
            var requestParam = Expression.Parameter(requestType, "request");
            var callBody = Expression.Call(
                bodyMethod,
                Expression.Convert(requestParam, typeof(object)),
                Expression.Constant(markUpper, typeof(MethodInfo)),
                Expression.Constant(checkBudget, typeof(MethodInfo)),
                Expression.Constant(place, typeof(SyntaxNode)),
                Expression.Constant(discardAttempt, typeof(bool)));
            var delegateType = typeof(Func<,>).MakeGenericType(requestType, typeof(int));
            var body = Expression.Lambda(delegateType, callBody, requestParam).Compile();
            object?[] arguments = [key, body, allowUpperBoundReuse, 0];
            bool committed = (bool)tryAttempt.Invoke(facts, arguments)!;
            result = (int)arguments[3]!;
            return committed;
        }

        private static int RunRequestAttemptBody(
            object request,
            MethodInfo markUpper,
            MethodInfo checkBudget,
            SyntaxNode place,
            bool discardAttempt)
        {
            DialHits.Note(DialKind.CrossMethodDepth, place);
            DialHits.Current?.AddRefinementDepth();
            if (discardAttempt)
            {
                _ = markUpper.Invoke(request, parameters: null);
                Assert.True((bool)checkBudget.Invoke(request, parameters: null)!);
                return 0;
            }

            return 1;
        }
    }
}
