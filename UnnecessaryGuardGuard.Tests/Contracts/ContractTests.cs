using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    public sealed class ContractTests
    {
        // B knows nothing of I, but D gives B.M to I: a caller of I.M reads the range as a fact, so B's return has to meet it.
        [Theory]
        [InlineData("public sealed class D : B, I { }", true)]
        [InlineData("public sealed class D : B { }", false)]
        public async Task AReturnMeetsTheContractOfAnInterfaceThatADerivedClassAddsAsync(string derived, bool reported)
        {
            var source = Wrap("public interface I { [return: InRange(0, 10)] int M(int v); }\npublic class B { public int M(int v) { return v; } }\n" + derived);
            var diagnostics = await UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG6002"));
        }

        // Parameters: UGG6001.

        [Fact]
        public Task FiniteParameterTakesAProvenArgumentAndRefusesAnUnprovenOneAsync() => VerifyAsync("""
            static void Take([Finite] float v) { }

            public void A(float x)
            {
                Take(1.5f);
                float y = 2f * 3f;
                Take(y);
                Take({|UGG6001:x|});
            }
            """);

        [Fact]
        public Task FiniteParameterIsProvenByATestOfTheArgumentAsync() => VerifyAsync("""
            static void Take([Finite] float v) { }

            public void A(float x)
            {
                {|UGG3105:if (!float.IsFinite(x))|} return;
                Take(x);
            }
            """);

        [Fact]
        public Task InRangeIntegerParameterAsync() => VerifyAsync("""
            static void Take([InRange(0, 10)] int v) { }

            public void A(int k)
            {
                Take(5);
                int n = 3;
                Take(n);
                Take({|UGG6001:50|});
                Take({|UGG6001:k|});
            }
            """);

        [Fact]
        public Task InRangeFloatParameterAsync() => VerifyAsync("""
            static void Take([InRange(0, 1)] float v) { }

            public void A(float x)
            {
                Take(0.5f);
                Take(1);
                Take({|UGG6001:2f|});
                Take({|UGG6001:x|});
            }
            """);

        [Fact]
        public Task NotEmptyParameterAsync() => VerifyAsync("""
            static void Take([NotEmpty] string s) { }
            static void TakeArray([NotEmpty] int[] a) { }

            public void A(string t)
            {
                Take("abc");
                Take({|UGG6001:""|});
                Take({|UGG6001:t|});
                TakeArray(new int[{|UGG7001:3|}]);
                TakeArray({|UGG6001:new int[0]|});
            }
            """);

        [Fact]
        public Task FiniteElementsOfAnArrayCreatedInTheMethodAreProvenAsync() => VerifyAsync("""
            static void Take([Finite] float[] v) { }

            public void A()
            {
                var a = new float[{|UGG7001:3|}];
                a[0] = 1f;
                Take(a);
                Take(new float[] { 1f, 2f });
            }
            """);

        [Fact]
        public Task AnUnprovenWriteIntoTheArrayLeavesTheElementsUnprovenAsync() => VerifyAsync("""
            static void Take([Finite] float[] v) { }

            public void A(float x)
            {
                var a = new float[{|UGG7001:3|}];
                a[1] = x;
                Take({|UGG6001:a|});
                Take({|UGG6001:new float[] { 1f, x }|});
            }
            """);

        [Fact]
        public Task AnArrayThatEscapesBeforeTheCallLeavesTheElementsUnprovenAsync() => VerifyAsync("""
            static void Take([Finite] float[] v) { }
            static void Fill(float[] z) { }

            public void A()
            {
                var a = new float[{|UGG7001:3|}];
                Fill(a);
                Take({|UGG6001:a|});
            }
            """);

        [Fact]
        public Task ArrayFromAParameterWithTheSameContractIsProvenAsync() => VerifyAsync("""
            static void Take([Finite] float[] v) { }
            static void Relay([Finite] float[] v) { Take(v); }
            static void Start() { Relay(new float[{|UGG7001:2|}]); }
            """);

        [Fact]
        public Task SpanElementsAreProvenLikeArrayElementsAsync() => VerifyAsync("""
            static void Take([InRange(0, 9)] ReadOnlySpan<int> v) { }

            public void A(int k)
            {
                Span<int> s = stackalloc int[{|UGG7001:4|}];
                s[0] = 3;
                Take(s);
                Span<int> t = stackalloc int[{|UGG7001:4|}];
                t[0] = k;
                Take({|UGG6001:t|});
            }
            """);

        [Fact]
        public Task AReturnContractOfACalleeIsAFactForTheCallerAsync() => VerifyAsync("""
            [return: InRange(0, 5)] static int Small() { return 3; }
            static void Take([InRange(0, 10)] int v) { }

            public void A()
            {
                Take(Small());
            }
            """);

        [Fact]
        public Task AParameterContractIsAFactInsideTheMethodAsync() => VerifyAsync("""
            static void Take([InRange(0, 10)] int v) { }
            static void Inner([InRange(2, 4)] int v) { Take(v); }
            static void Start() { Inner(3); }
            """);

        // Returns and writes: UGG6002.

        [Fact]
        public Task ReturnMustMeetTheReturnContractAsync() => VerifyAsync("""
            [return: Finite] static float F(float x) { return 1f; }
            [return: Finite] static float G(float x) { {|UGG6002:return x;|} }
            [return: Finite] static float H(bool b) { if (b) { return 1f; } {|UGG6002:return 1f / 0f;|} }
            """);

        [Fact]
        public Task ExpressionBodiedReturnMustMeetTheReturnContractAsync() => VerifyAsync("""
            [return: InRange(0, 3)] static int F(int x) => 2;
            [return: InRange(0, 3)] static int G(int x) => {|UGG6002:x|};
            """);

        [Fact]
        public Task WritesIntoAFieldMustMeetItsContractAsync() => VerifyAsync("""
            [Finite] float _f;
            [InRange(0, 10)] int _n = 4;

            public void A(float x, int k)
            {
                _f = 1f;
                {|UGG6002:_f = x|};
                _n = 7;
                {|UGG6002:_n = k|};
            }
            """);

        [Fact]
        public Task WritesIntoAPropertyMustMeetItsContractAsync() => VerifyAsync("""
            [Finite] public float P { get; set; }
            [InRange(1, 9)] public int Q { get; init; } = 3;

            public void A(float x)
            {
                P = 2f;
                {|UGG6002:P = x|};
                var c = new C { P = 1f, Q = 5 };
                var d = new C { {|UGG6002:P = x|} };
            }
            """);

        [Fact]
        public Task CompoundWriteIntoAContractFieldIsUnprovenAsync() => VerifyAsync("""
            [InRange(0, 10)] int _n;

            public void A()
            {
                {|UGG6002:_n += 1|};
            }
            """);

        [Fact]
        public Task InitializerOfAContractFieldAsync() => VerifyAsync("""
            [InRange(0, 10)] int _a = 4;
            [InRange(0, 10)] int _b = {|UGG6002:40|};
            """);

        [Fact]
        public Task ReturnedArrayMustHaveProvenElementsAsync() => VerifyAsync("""
            static void Fill(float[] z) { }

            [return: Finite]
            static float[] Make()
            {
                var a = new float[{|UGG7001:2|}];
                a[0] = 1f;
                return a;
            }

            [return: Finite]
            static float[] Leaky()
            {
                var a = new float[{|UGG7001:2|}];
                Fill(a);
                {|UGG6002:return a;|}
            }
            """);

        [Fact]
        public Task AReturnOfAnOverrideMeetsTheContractOfWhatItOverridesAsync() => VerifyAsync("""
            public class Base { [return: InRange(0, 3)] public virtual int Get() => 1; }
            public class Derived : Base { public override int Get() => {|UGG6002:9|}; }
            """);

        // A contract from another assembly.

        [Fact]
        public Task ContractOfAnUnmarkedAssemblyGivesNoFactAndNoErrorAsync() => VerifyAsync(
            """
            static void Take([Finite] float v) { }

            public void A(float x)
            {
                Lib.Take(x);
                Take({|UGG6001:Lib.Get()|});
            }
            """,
            With(Library("public static void Take([Finite] float v) { } [return: Finite] public static float Get() => 1f;", marked: false)));

        [Fact]
        public Task ContractOfAMarkedAssemblyIsCheckedAndUsedAsync() => VerifyAsync(
            """
            static void Take([Finite] float v) { }

            public void A(float x)
            {
                Lib.Take({|UGG6001:x|});
                Take(Lib.Get());
            }
            """,
            With(Library("public static void Take([Finite] float v) { } [return: Finite] public static float Get() => 1f;", marked: true)));

        // PropagatesNonFinite: UGG6003.

        [Fact]
        public Task PropagatesNonFiniteOnAnExternMethodIsTakenAsGivenAsync() => VerifyAsync("""
            [System.Runtime.InteropServices.DllImport("native")]
            static extern float Ext([PropagatesNonFinite] float v);

            [System.Runtime.InteropServices.DllImport("native")]
            static extern float Plain(float v);

            static float Through([PropagatesNonFinite] float p) => Ext(p);
            static float {|UGG6003:Lost|}([PropagatesNonFinite] float p) => Plain(p);
            """);

        [Fact]
        public Task PropagatesNonFiniteOnAMethodWithABodyIsProvenOrNotAsync() => VerifyAsync("""
            static float Scale([PropagatesNonFinite] float p) => p * 2f;
            static float Absolute([PropagatesNonFinite] float p) => (float)Math.Abs(p);
            static float Two([PropagatesNonFinite] float a, float b) => a + b;
            static float {|UGG6003:Zero|}([PropagatesNonFinite] float p) => 0f;
            static float {|UGG6003:Atan|}([PropagatesNonFinite] float p) => (float)Math.Atan(p);
            static int {|UGG6003:Cast|}([PropagatesNonFinite] float p) => (int)p;
            """);

        [Fact]
        public Task ARealFloatRangeProvesTheHalfOfAUnitValueAsync() => VerifyAsync("""
            static void Take([InRange(0, 0.5)] float v) { }
            static void Unit([InRange(0, 1)] float v) { }

            internal void A([InRange(0, 1)] float x)
            {
                float y = x / 2f;
                Take(y);
                Take(x / 3f);
                Take({|UGG6001:x|});
                Unit(x * 0.5f);
                Unit({|UGG6001:x * 1.5f|});
                Unit({|UGG6001:x + 0.1f|});
            }
            """);

        [Fact]
        public Task AFloatRangeComesFromTestsOnTheValueAsync() => VerifyAsync("""
            static void Unit([InRange(0, 1)] float v) { }

            public void A(float x)
            {
                {|UGG3105:if (!(x >= 0f && x <= {|UGG7001:1f|}))|} return;
                Unit(x);
            }
            """);

        [Fact]
        public Task AGuardThatRetestsAContractFactIsNeverTrueAsync() => VerifyAsync("""
            static void Inner([InRange(0, 10)] int n, [Finite] float v)
            {
                if ({|UGG1001:n < 0|} || {|UGG1001:n > 10|}) throw new InvalidOperationException();
                GC.KeepAlive(n);
            }

            static void Floats([Finite] float v)
            {
                if ({|UGG1001:!float.IsFinite(v)|}) throw new InvalidOperationException();
                GC.KeepAlive(v);
            }

            static void Start() { Inner(3, 1f); Floats(1f); }
            """);

        [Fact]
        public Task AGuardOnAPublicParameterOfAPackableProjectStaysAsync() => VerifyAsync(
            """
            public static void Inner([InRange(0, 10)] int n)
            {
                if (n < 0 || n > 10) throw new InvalidOperationException();
            }
            """,
            new UnnecessaryGuardGuard.Tests.Harness.HarnessOptions { IsPackable = true });

        [Fact]
        public async Task CrossMethodBudgetCutKeepsAllThreeContractErrorsAndNamesTheDialAsync()
        {
            var source = Wrap("""
                [InRange(0, 10)] private int _stored = 5;
                static void Take([InRange(0, 10)] int v) { }
                static int Five() => 5;
                static float BadFloat() => float.NaN;

                public void UseArg() => Take(Five());

                [return: InRange(0, 10)]
                public int UseReturn() => Five();

                public void UseWrite() { _stored = Five(); }

                static float Propagate([PropagatesNonFinite] float p, bool pick) => pick ? p : BadFloat();
                """);
            var compilation = UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.Compile(UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default, source);

            var uncut = await UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.RunOnAsync(
                compilation,
                UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default,
                new UggAnalyzer()).ConfigureAwait(true);
            Assert.Empty(uncut.Where(d => !string.Equals(d.Id, "UGG0001", System.StringComparison.Ordinal)));

            var cut = await UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.RunOnAsync(
                compilation,
                UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default,
                new UggAnalyzer(crossMethodSteps: 0, refinementDepth: null)).ConfigureAwait(true);
            var ugg6001 = Assert.Single(cut, d => string.Equals(d.Id, "UGG6001", System.StringComparison.Ordinal));
            var ugg6002 = System.Linq.Enumerable.Where(cut, d => string.Equals(d.Id, "UGG6002", System.StringComparison.Ordinal)).ToList();
            var ugg6003 = Assert.Single(cut, d => string.Equals(d.Id, "UGG6003", System.StringComparison.Ordinal));
            Assert.Equal(2, ugg6002.Count);
            Assert.Contains("cut by cross-method budget", ugg6001.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal);
            Assert.All(ugg6002, d => Assert.Contains("cut by cross-method budget", d.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal));
            Assert.Contains("cut by cross-method budget", ugg6003.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal);
            var summary = Assert.Single(cut, d => string.Equals(d.Id, "UGG0001", System.StringComparison.Ordinal));
            Assert.Contains("cross-method ", summary.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task RefinementDepthCutKeepsAllThreeContractErrorsAndNamesTheDialAsync()
        {
            var source = Wrap("""
                [InRange(0, 10)] private int _stored = 5;
                static void Take([InRange(0, 10)] int v) { }

                public void UseArg(int x)
                {
                    int five = 5;
                    if ((five < 0) == true)
                    {
                        Take(x);
                    }
                }

                [return: InRange(0, 10)]
                public int UseReturn(int x)
                {
                    int five = 5;
                    return ((five < 0) == true) ? x : five;
                }

                public void UseWrite(int x)
                {
                    int five = 5;
                    _stored = ((five < 0) == true) ? x : five;
                }

                static float Propagate([PropagatesNonFinite] float p, float other)
                {
                    int five = 5;
                    return ((five < 0) == true) ? other : p;
                }
                """);
            var compilation = UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.Compile(UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default, source);

            var uncut = await UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.RunOnAsync(
                compilation,
                UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default,
                new UggAnalyzer()).ConfigureAwait(true);
            var others = uncut.Where(d => !string.Equals(d.Id, "UGG0001", System.StringComparison.Ordinal)).ToList();
            Assert.Equal("UGG3105", Assert.Single(others).Id);

            var cut = await UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.RunOnAsync(
                compilation,
                UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default,
                new UggAnalyzer(crossMethodSteps: null, refinementDepth: 1)).ConfigureAwait(true);
            var ugg6001 = Assert.Single(cut, d => string.Equals(d.Id, "UGG6001", System.StringComparison.Ordinal));
            var ugg6002 = System.Linq.Enumerable.Where(cut, d => string.Equals(d.Id, "UGG6002", System.StringComparison.Ordinal)).ToList();
            var ugg6003 = Assert.Single(cut, d => string.Equals(d.Id, "UGG6003", System.StringComparison.Ordinal));
            Assert.Equal(2, ugg6002.Count);
            Assert.Contains("cut by refinement depth", ugg6001.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal);
            Assert.All(ugg6002, d => Assert.Contains("cut by refinement depth", d.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal));
            Assert.Contains("cut by refinement depth", ugg6003.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal);
            var summary = Assert.Single(cut, d => string.Equals(d.Id, "UGG0001", System.StringComparison.Ordinal));
            Assert.Contains("refinement depth ", summary.GetMessage(System.Globalization.CultureInfo.InvariantCulture), System.StringComparison.Ordinal);
        }

        [Fact]
        public async Task BothDialsAndConcurrentTreeCachingNameTheDialsDeterministicallyAsync()
        {
            var tree0 = Wrap("""
                static int Five() => 5;
                static void Take([InRange(0, 10)] int v) { }

                public void ClassOneReader()
                {
                    if (Five() < 0) throw new InvalidOperationException();
                }

                public void BothDials(int x)
                {
                    int five = 5;
                    int fromCall = Five();
                    Take(((five < 0) == true) ? x : fromCall);
                }
                """);
            const string Tree1 = """
                public class OtherFile
                {
                    public void ContractReader()
                    {
                        C.BothDialsStatic();
                    }
                }
                """;
            var withStatic = tree0.Replace("public void BothDials(int x)", "public static void BothDialsStatic() => Take(Five());\n\n    public void BothDials(int x)", System.StringComparison.Ordinal);
            var compilation = UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.Compile(
                UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default,
                withStatic,
                Tree1);

            string? baseline = null;
            for (int run = 0; run < 5; run++)
            {
                var cut = await UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.RunOnAsync(
                    compilation,
                    UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default,
                    new UggAnalyzer(crossMethodSteps: 0, refinementDepth: 1)).ConfigureAwait(true);
                var rendered = string.Join(
                    "\n",
                    cut.Where(d => string.Equals(d.Id, "UGG6001", System.StringComparison.Ordinal))
                        .OrderBy(d => d.Location.SourceSpan.Start)
                        .Select(d => d.GetMessage(System.Globalization.CultureInfo.InvariantCulture)));
                Assert.Contains("cut by cross-method budget and refinement depth", rendered, System.StringComparison.Ordinal);
                Assert.Contains("cut by cross-method budget)", rendered, System.StringComparison.Ordinal);
                baseline ??= rendered;
                Assert.Equal(baseline, rendered);
            }
        }
    }
}
