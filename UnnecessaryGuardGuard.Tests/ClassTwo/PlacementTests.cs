using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassTwo
{
    public sealed class PlacementTests
    {
        private const string Override = """
            // UGG override: UGG2002
            // Why: each branch keeps its own check.
            // Guard: the caller may pass a negative value.
            // From: callers outside the library.
            // Not fixed there: the callers are not ours.
            // Proof: Tests.M
            """;

        // UGG2002 inside one method.

        [Fact]
        public Task SameGuardOnBothBranchesIsFlaggedAtBothAsync() => VerifyAsync("""
            public void M(bool c, int x)
            {
                if (c)
                {
                    {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                    Use();
                }
                else
                {
                    {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                    Use();
                }
            }
            """);

        [Fact]
        public async Task TheMessageNamesTheDominatingPointAndTheSiblingAsync()
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public void M(bool c, int x)
                {
                    if (c)
                    {
                        if (x < 0) throw new InvalidOperationException();
                    }
                    else
                    {
                        if (x < 0) throw new InvalidOperationException();
                    }
                }
                """));
            var found = all.Where(d => string.Equals(d.Id, "UGG2002", StringComparison.Ordinal)).ToList();
            Assert.Equal(2, found.Count);
            var message = found[0].GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("File0.cs:", message, StringComparison.Ordinal);
            Assert.Contains("every path from File0.cs:", message, StringComparison.Ordinal);
        }

        [Fact]
        public Task SameGuardOnOneBranchOnlyIsNotFlaggedAsync() => VerifyAsync("""
            public void M(bool c, int x)
            {
                if (c)
                {
                    if (x < 0) throw new InvalidOperationException();
                    Use();
                }
                else
                {
                    Use();
                }
            }
            """);

        [Fact]
        public Task DifferentConstantsAreNotTheSameGuardAsync() => VerifyAsync("""
            public void M(bool c, int x)
            {
                if (c)
                {
                    if (x < 0) throw new InvalidOperationException();
                }
                else
                {
                    if (x < {|UGG7001:1|}) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task GuardsOnDifferentValuesAreNotTheSameGuardAsync() => VerifyAsync("""
            public void M(bool c, int x, int y)
            {
                if (c)
                {
                    if (x < 0) throw new InvalidOperationException();
                }
                else
                {
                    if (y < 0) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task APathThatSkipsBothGuardsIsNotFlaggedAsync() => VerifyAsync("""
            public void M(bool c, bool d, int x)
            {
                if (c)
                {
                    if (x < 0) throw new InvalidOperationException();
                }

                if (d)
                {
                    if (x < 0) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        // Skip site since the bypassed-code rule (12 Dec): the branch exits and passes over `x` (the `x < 0` check on the next line).
        public Task ThePathThatReturnsEarlyCountsAsMissingAsync() => VerifyAsync("""
            public void M(bool c, bool early, int x)
            {
                if (c)
                {
                    {|UGG3105:if (early)|} return;
                    if (x < 0) throw new InvalidOperationException();
                }
                else
                {
                    if (x < 0) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task AValueWrittenBetweenTheGuardsIsNotTheSameValueAsync() => VerifyAsync("""
            public void M(bool c, int x)
            {
                if (c)
                {
                    if (x < 0) throw new InvalidOperationException();
                }
                else
                {
                    x = Math.Abs(x) - 5;
                    if (x < 0) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task SwitchArmsWithTheSameGuardAreFlaggedAsync() => VerifyAsync("""
            public void M(int k, int x)
            {
                switch (k)
                {
                    case {|UGG7001:0|}:
                        {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                        break;
                    default:
                        {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                        break;
                }
            }
            """);

        [Fact]
        public Task AnOverrideCoversTheInMethodFindingAsync() => VerifyAsync($$"""
            public void M(bool c, int x)
            {
                if (c)
                {
                    {{Override}}
                    if (x < 0) throw new InvalidOperationException();
                }
                else
                {
                    {{Override}}
                    if (x < 0) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task AnOverrideAtATracedGuardIsStaleAndTheFindingStaysAsync() => VerifyAsync("""
            public void M(bool c, int x)
            {
                if (c)
                {
                    {|UGG3004:// UGG override: UGG3101|}
                    // Guard: the caller may pass a negative value.
                    // From: callers outside the library.
                    // Not fixed there: the callers are not ours.
                    // Proof: Tests.M
                    {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                }
                else
                {
                    {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                }
            }
            """);

        // UGG2002 across calls.

        private const string ThreeCallees = """
            static void F1(int x)
            {
                {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                Use();
            }

            static void F2(int x)
            {
                {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                Use();
            }

            static void F3(int x)
            {
                {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                Use();
            }
            """;

        [Fact]
        public Task CallerThatCallsTheCalleesOnEveryPathIsFlaggedAtEachCalleeAsync() => VerifyAsync(ThreeCallees + """

            public void Caller(int v, bool c)
            {
                if (c)
                {
                    F1(v);
                }
                else
                {
                    F2(v);
                    F3(v);
                }
            }
            """);

        [Fact]
        public Task CallerThatSkipsTheCalleesOnOnePathIsNotFlaggedAsync() => VerifyAsync("""
            static void F1(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            static void F2(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            static void F3(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            public void Caller(int v, bool c)
            {
                if (c)
                {
                    F1(v);
                    F2(v);
                    F3(v);
                }
            }
            """);

        [Fact]
        public Task DifferentArgumentsAreNotTheSameValueAsync() => VerifyAsync("""
            static void F1(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            static void F2(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            public void Caller(int v, int w)
            {
                F1(v);
                F2(w);
            }
            """);

        [Fact]
        public Task CalleesWithDifferentConditionsAreNotTheSameGuardAsync() => VerifyAsync("""
            static void F1(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            static void F2(int x)
            {
                if (x < {|UGG7001:5|}) throw new InvalidOperationException();
                Use();
            }

            public void Caller(int v)
            {
                F1(v);
                F2(v);
            }
            """);

        [Fact]
        public Task PublicCalleesOfAPackableProjectAreNotFlaggedAsync() => VerifyAsync(
            """
            public static void F1(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            public static void F2(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            public void Caller(int v)
            {
                F1(v);
                F2(v);
            }
            """,
            new HarnessOptions { IsPackable = true });

        [Fact]
        public Task PublicCalleesOfAnOrdinaryProjectAreOpenWhileInternalCalleesAreFlaggedAsync() => VerifyAsync("""
            public static void Public1(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            public static void Public2(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            internal static void F1(int x)
            {
                {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                Use();
            }

            internal static void F2(int x)
            {
                {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                Use();
            }

            public void Caller(int v)
            {
                Public1(v);
                Public2(v);
                F1(v);
                F2(v);
            }
            """);

        [Fact]
        public async Task TheCrossCallMessageNamesTheCallerAndTheCallLinesAsync()
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                static void F1(int x) { if (x < 0) throw new InvalidOperationException(); Use(); }
                static void F2(int x) { if (x < 0) throw new InvalidOperationException(); Use(); }
                public void Caller(int v)
                {
                    F1(v);
                    F2(v);
                }
                """));
            var message = all.First(d => string.Equals(d.Id, "UGG2002", StringComparison.Ordinal)).GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("C.Caller(int)", message, StringComparison.Ordinal);
            Assert.Contains("File0.cs:", message, StringComparison.Ordinal);
        }

        [Fact]
        public Task AnOverrideCoversTheCrossCallFindingAsync() => VerifyAsync($$"""
            static void F1(int x)
            {
                {{Override}}
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            static void F2(int x)
            {
                {{Override}}
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            public void Caller(int v)
            {
                F1(v);
                F2(v);
            }
            """);

        [Fact]
        public Task ACalleeWithAnotherNonQualifyingCallerIsNotFlaggedAsync() => VerifyAsync("""
            static void F1(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            static void F2(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            public void Caller(int v)
            {
                F1(v);
                F2(v);
            }

            public void Other(int w)
            {
                F1(w);
            }
            """);

        [Fact]
        public Task EveryCallerQualifyingFlagsTheCalleesAndNamesAllCallersAsync() => VerifyAsync("""
            static void F1(int x)
            {
                {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                Use();
            }

            static void F2(int x)
            {
                {|UGG2002:if (x < 0)|} throw new InvalidOperationException();
                Use();
            }

            public void CallerA(int v)
            {
                F1(v);
                F2(v);
            }

            public void CallerB(int w)
            {
                F2(w);
                F1(w);
            }
            """);

        // UGG2003.

        private const string Widget = """
            public sealed class Widget
            {
                public int Limit { get; }

                public Widget(int limit) { Limit = limit; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Widget Make(int limit) => new Widget(limit);
            }
            """;

        [Fact]
        public Task ClampAndRefuseOfABoundaryMadeMemberOutsideTheBoundaryAreFlaggedAsync() => VerifyAsync(Widget + """


            public int A(Widget w, int lo, int hi)
            {
                return {|UGG2003:{|UGG3104:Math.Clamp(w.Limit, lo, hi)|}|};
            }

            public void B(Widget w)
            {
                {|UGG2003:if (w.Limit > {|UGG7001:100|})|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public async Task TheMessageNamesTheBoundaryAndListsTheOtherSitesAsync()
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(Widget + """

                public int A(Widget w, int lo, int hi) => Math.Clamp(w.Limit, lo, hi);

                public void B(Widget w)
                {
                    if (w.Limit > 100) throw new InvalidOperationException();
                }
                """));
            var found = all.Where(d => string.Equals(d.Id, "UGG2003", StringComparison.Ordinal)).ToList();
            Assert.Equal(2, found.Count);
            var message = found[0].GetMessage(System.Globalization.CultureInfo.InvariantCulture);
            Assert.Contains("C.Widget.Make(int)", message, StringComparison.Ordinal);
            Assert.Contains("w.Limit > 100", message, StringComparison.Ordinal);
            Assert.Contains("Widget.Limit", message, StringComparison.Ordinal);
        }

        [Fact]
        public Task ATypeAlsoCreatedOutsideABoundaryIsNotFlaggedAsync() => VerifyAsync(Widget + """


            public Widget Other() => new Widget(5);

            public void B(Widget w)
            {
                if (w.Limit > {|UGG7001:100|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AGuardInsideTheBoundaryItselfIsNotFlaggedAsync() => VerifyAsync(Widget + """


            [UnnecessaryGuardGuard.GuardBoundary]
            public static Widget Copy(Widget w)
            {
                if (w.Limit > {|UGG7001:100|}) throw new InvalidOperationException();
                return new Widget(w.Limit);
            }
            """);

        [Fact]
        public Task AMutableMemberIsNotFlaggedAsync() => VerifyAsync("""
            public sealed class Box
            {
                public int Size { get; set; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Box Make() => new Box();
            }

            public void B(Box b)
            {
                if (b.Size > {|UGG7001:100|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AWithExpressionOutsideTheBoundaryMakesTheTypeNotBoundaryOnlyAsync() => VerifyAsync("""
            public sealed record Pair(int Limit)
            {
                [UnnecessaryGuardGuard.GuardBoundary]
                public static Pair Make() => new Pair(3);
            }

            public Pair Copy(Pair p) => p with { Limit = 4 };

            public void B(Pair p)
            {
                if (p.Limit > {|UGG7001:100|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AnObjectInitializerOutsideTheBoundaryMakesTheTypeNotBoundaryOnlyAsync() => VerifyAsync("""
            public sealed class Cfg
            {
                public int Limit { get; init; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Cfg Make() => new Cfg { Limit = 3 };
            }

            public Cfg Other() => new Cfg { Limit = 9 };

            public void B(Cfg c)
            {
                if (c.Limit > {|UGG7001:100|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AnObjectInitializerInsideTheBoundaryKeepsTheTypeBoundaryOnlyAsync() => VerifyAsync("""
            public sealed class Cfg
            {
                public int Limit { get; init; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Cfg Make() => new Cfg { Limit = 3 };
            }

            public void B(Cfg c)
            {
                {|UGG2003:if (c.Limit > {|UGG7001:100|})|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task AnOverrideCoversTheBoundaryFindingAsync() => VerifyAsync(Widget + """


            public void B(Widget w)
            {
                // UGG override: UGG2003
                // Why: the bound is checked here because Make is generated.
                // Guard: a widget may be too large.
                // From: Make.
                // Not fixed there: Make is generated.
                // Proof: Tests.B
                if (w.Limit > {|UGG7001:100|}) throw new InvalidOperationException();
            }
            """);

        private const string Settings = """
            public sealed class Settings
            {
                public int Limit { get; init; }
            }
            """;

        [Fact]
        public Task TypeLoadedOnlyByABoundaryLoaderIsFlaggedElsewhereAsync() => VerifyAsync(Settings + """


            [UnnecessaryGuardGuard.GuardBoundary]
            public static Settings? Load(string json) => System.Text.Json.JsonSerializer.Deserialize<Settings>(json);

            public void B(Settings s, int max)
            {
                {|UGG2003:if (s.Limit > max)|} throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task TypeLoadedByALoaderOutsideABoundaryIsNotFlaggedAsync() => VerifyAsync(Settings + """


            public static Settings? Load(string json) => System.Text.Json.JsonSerializer.Deserialize<Settings>(json);

            [UnnecessaryGuardGuard.GuardBoundary]
            public static Settings Make() => new Settings { Limit = 1 };

            public void B(Settings s, int max)
            {
                if (s.Limit > max) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task GenericNewOutsideABoundaryMakesTypesNotBoundaryOnlyAsync() => VerifyAsync("""
            public sealed class Gadget
            {
                public int Limit { get; }

                public Gadget() { Limit = 3; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Gadget Make() => new Gadget();
            }

            public static T Build<T>() where T : new() => new T();

            public void B(Gadget g, int max)
            {
                if (g.Limit > max) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ActivatorOutsideABoundaryMakesTypesNotBoundaryOnlyAsync() => VerifyAsync("""
            public sealed class Gadget
            {
                public int Limit { get; }

                public Gadget() { Limit = 3; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Gadget Make() => new Gadget();
            }

            public static object? Build(Type t) => {|UGG4001:Activator.CreateInstance(t)|};

            public void B(Gadget g, int max)
            {
                if (g.Limit > max) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task GuardsWithDifferentReplacementReturnsOrTryCatchAreNotTheSameGuardAsync() => VerifyAsync("""
            public int DifferentReturns(bool c, int x)
            {
                if (c)
                {
                    {|UGG3103:if (x < 0)|} return -1;
                    return x;
                }
                else
                {
                    {|UGG3103:if (x < 0)|} return -2;
                    return x + 1;
                }
            }

            public void CaughtOnOneBranch(bool c, int x)
            {
                if (c)
                {
                    try { if (x < 0) throw new InvalidOperationException(); }
                    {|UGG3106:catch (InvalidOperationException)|} { return; }
                }
                else
                {
                    if (x < 0) throw new InvalidOperationException();
                }
            }

            public void PrecededByAnotherThrow(bool c, bool other, int x)
            {
                if (c)
                {
                    if (other) throw new ArgumentException();
                    if (x < 0) throw new InvalidOperationException();
                }
                else
                {
                    if (x < 0) throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public async Task DominatorPointIsAfterLocalDeclarationsInTheDominatingBlockAsync()
        {
            var source = Wrap("""
                public void M(bool c, int raw)
                {
                    Use();
                    int x = raw + 1;
                    if (c)
                    {
                        if (x < 0) throw new InvalidOperationException();
                    }
                    else
                    {
                        if (x < 0) throw new InvalidOperationException();
                    }
                }
                """);
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var finding = all.First(d => string.Equals(d.Id, "UGG2002", StringComparison.Ordinal));
            int ifLine = source.Substring(0, source.IndexOf("if (c)", StringComparison.Ordinal)).Count(ch => ch == '\n') + 1;
            Assert.Contains("File0.cs:" + ifLine.ToString(System.Globalization.CultureInfo.InvariantCulture), finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        [Fact]
        public Task NonThrowingCrossCallGuardsAndCaughtCallsAreNotFlaggedAsync() => VerifyAsync("""
            static int F1(int x)
            {
                {|UGG3103:if (x < 0)|} return -1;
                return x + 1;
            }

            static int F2(int x)
            {
                {|UGG3103:if (x < 0)|} return -1;
                return x + 2;
            }

            public int Caller(int v) => F1(v) + F2(v);

            static void G1(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            static void G2(int x)
            {
                if (x < 0) throw new InvalidOperationException();
                Use();
            }

            public void CaughtCaller(int v)
            {
                try
                {
                    G1(v);
                    G2(v);
                }
                {|UGG3106:catch (InvalidOperationException)|}
                {
                }
            }
            """);

        [Fact]
        public Task DefaultStructArrayStructAndComputedMutablePropertyAreNotBoundaryOnlyAsync() => VerifyAsync("""
            public readonly struct Token
            {
                public readonly int Limit;
                public Token(int limit) { Limit = limit; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Token Make(int limit) => new Token(limit);
            }

            public readonly struct Slot
            {
                public readonly int Limit;
                public Slot(int limit) { Limit = limit; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Slot Make(int limit) => new Slot(limit);
            }

            public sealed class Meter
            {
                public int Limit { get; }
                public int Used { get; set; }
                public int Remaining => Limit - Used;
                public Meter(int limit) { Limit = limit; }

                [UnnecessaryGuardGuard.GuardBoundary]
                public static Meter Make(int limit) => new Meter(limit);
            }

            public Token DefaultToken() => default;

            public Slot[] SlotArray() => new Slot[{|UGG7001:2|}];

            public void Check(Token t, Slot s, Meter m)
            {
                if (t.Limit <= 0) throw new InvalidOperationException();
                if (s.Limit <= 0) throw new InvalidOperationException();
                if (m.Remaining <= 0) throw new InvalidOperationException();
            }
            """);
    }
}
