using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport;

namespace UnnecessaryGuardGuard.Tests.Contracts
{
    public sealed class ContractTests
    {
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
                TakeArray(new int[3]);
                TakeArray({|UGG6001:new int[0]|});
            }
            """);

        [Fact]
        public Task FiniteElementsOfAnArrayCreatedInTheMethodAreProvenAsync() => VerifyAsync("""
            static void Take([Finite] float[] v) { }

            public void A()
            {
                var a = new float[3];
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
                var a = new float[3];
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
                var a = new float[3];
                Fill(a);
                Take({|UGG6001:a|});
            }
            """);

        [Fact]
        public Task ArrayFromAParameterWithTheSameContractIsProvenAsync() => VerifyAsync("""
            static void Take([Finite] float[] v) { }
            static void Relay([Finite] float[] v) { Take(v); }
            static void Start() { Relay(new float[2]); }
            """);

        [Fact]
        public Task SpanElementsAreProvenLikeArrayElementsAsync() => VerifyAsync("""
            static void Take([InRange(0, 9)] ReadOnlySpan<int> v) { }

            public void A(int k)
            {
                Span<int> s = stackalloc int[4];
                s[0] = 3;
                Take(s);
                Span<int> t = stackalloc int[4];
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
                var a = new float[2];
                a[0] = 1f;
                return a;
            }

            [return: Finite]
            static float[] Leaky()
            {
                var a = new float[2];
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

            public void A([InRange(0, 1)] float x)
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
                {|UGG3105:if (!(x >= 0f && x <= 1f))|} return;
                Unit(x);
            }
            """);

        [Fact]
        public Task AGuardThatRetestsAContractFactIsNeverTrueAsync() => VerifyAsync("""
            static void Inner([InRange(0, 10)] int n, [Finite] float v)
            {
                {|UGG3101:if ({|UGG1001:n < 0|} || {|UGG1001:n > 10|})|} throw new InvalidOperationException();
                GC.KeepAlive(n);
            }

            static void Floats([Finite] float v)
            {
                {|UGG3101:if ({|UGG1001:!float.IsFinite(v)|})|} throw new InvalidOperationException();
                GC.KeepAlive(v);
            }

            static void Start() { Inner(3, 1f); Floats(1f); }
            """);

        [Fact]
        public Task AGuardOnAPublicParameterOfAPackableProjectStaysAsync() => VerifyAsync(
            """
            public static void Inner([InRange(0, 10)] int n)
            {
                {|UGG3101:if (n < 0 || n > 10)|} throw new InvalidOperationException();
            }
            """,
            new UnnecessaryGuardGuard.Tests.Harness.HarnessOptions { IsPackable = true });
    }
}
