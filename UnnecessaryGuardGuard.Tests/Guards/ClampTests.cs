using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class ClampTests
    {
        [Fact]
        public Task ClampCallsAreGuardsAsync() => VerifyAsync("""
            public int A(int i) => {|UGG3001:Math.Clamp(i, 0, 5)|};
            public float B(float f) => {|UGG3001:MathF.Clamp(f, 0f, 1f)|};
            public double C2(double d) => {|UGG3001:double.Clamp(d, 0, 1)|};
            """);

        [Fact]
        public Task MinAndMaxWithAConstantAreClampsAsync() => VerifyAsync("""
            public int A(int i) => {|UGG3001:Math.Min(i, 10)|};
            public int B(int i) => {|UGG3001:Math.Max(0, i)|};
            public float C2(float f) => {|UGG3001:MathF.Max(f, 0f)|};
            public double D(double d) => {|UGG3001:double.Min(d, 1)|};
            """);

        [Fact]
        public Task MinAndMaxOfComputedValuesAreNotGuardsAsync() => VerifyAsync("""
            public int A(int i, int j) => Math.Min(i, j);
            public int B(int i, int j) => Math.Max(i + 1, j * 2);
            public double C2(double d, double e) => double.Max(d, e);
            """);

        [Fact]
        public Task ConditionalClampsAndTheirMirrorFormsAreGuardsAsync() => VerifyAsync("""
            public int A(int x) => {|UGG3001:x < 0 ? 0 : x|};
            public int B(int x) => {|UGG3001:x > 10 ? 10 : x|};
            public int C2(int x) => {|UGG3001:x <= 0 ? 0 : x|};
            public int D(int x) => {|UGG3001:x >= 10 ? 10 : x|};
            public int E(int x) => {|UGG3001:0 > x ? 0 : x|};
            public int F(int x) => {|UGG3001:x >= 5 ? x : 5|};
            public int G(int x) => {|UGG3001:x < 5 ? x : 5|};
            """);

        [Fact]
        public Task ConditionalWithADifferentConstantOrNoConstantIsNotAClampAsync() => VerifyAsync("""
            public int A(int x) => x < 0 ? 1 : x;
            public int B(int x, int y) => x < y ? x : y;
            public int C2(int x, int y) => x < 0 ? 0 : y;
            """);

        [Fact]
        public Task ClampOfComputedValueInsideAnIfConditionIsStillFoundAsync() => VerifyAsync("""
            public bool A(int i)
            {
                return {|UGG3001:Math.Clamp(i, 0, 5)|} == i;
            }
            """);
    }
}
