using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class ClampTests
    {
        [Fact]
        public Task ClampCallsAreGuardsAsync() => VerifyAsync("""
            private static int Hi = 5;
            private static float Hf = 1f;
            private static double Hd = 1;

            public int A(int i) => {|UGG3104:Math.Clamp(i, 0, Hi)|};
            public float B(float f) => {|UGG3104:float.Clamp(f, 0f, Hf)|};
            public double C2(double d) => {|UGG3104:double.Clamp(d, 0, Hd)|};
            """);

        [Fact]
        public Task MinAndMaxWithAConstantAreClampsAsync() => VerifyAsync("""
            public int A(int i) => {|UGG3104:Math.Min(i, 0)|};
            public int B(int i) => {|UGG3104:Math.Max(0, i)|};
            public float C2(float f) => {|UGG3104:MathF.Max(f, 0f)|};
            public double D(double d) => {|UGG3104:double.Min(d, 0)|};
            """);

        [Fact]
        public Task MinAndMaxOfComputedValuesAreNotGuardsAsync() => VerifyAsync("""
            public int A(int i, int j) => Math.Min(i, j);
            public int B(int i, int j) => Math.Max(i + {|UGG7001:1|}, j * 2);
            public double C2(double d, double e) => double.Max(d, e);
            """);

        [Fact]
        public Task ConditionalClampsAndTheirMirrorFormsAreGuardsAsync() => VerifyAsync("""
            public int A(int x) => {|UGG3104:x < 0 ? 0 : x|};
            public int B(int x) => {|UGG3104:x > 0 ? 0 : x|};
            public int C2(int x) => {|UGG3104:x <= 0 ? 0 : x|};
            public int D(int x) => {|UGG3104:x >= 0 ? 0 : x|};
            public int E(int x) => {|UGG3104:0 > x ? 0 : x|};
            public int F(int x) => {|UGG3104:x >= 0 ? x : 0|};
            public int G(int x) => {|UGG3104:x < 0 ? x : 0|};
            """);

        [Fact]
        public Task ConditionalWithADifferentConstantOrNoConstantIsNotAClampAsync() => VerifyAsync("""
            public int A(int x) => x < 0 ? 1 : x;
            public int B(int x, int y) => x < y ? x : y;
            public int C2(int x, int y) => x < 0 ? 0 : y;
            """);

        [Fact]
        public Task ClampOfComputedValueInsideAnIfConditionIsStillFoundAsync() => VerifyAsync("""
            private static int Hi = 5;

            public bool A(int i)
            {
                return {|UGG3104:Math.Clamp(i, 0, Hi)|} == i;
            }
            """);

        [Fact]
        public void IsSaturatingNarrowingReturnsFalseWithoutThrowingWhenNeitherComparisonSideIsConstant()
        {
            var compilation = UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.Compile(
                UnnecessaryGuardGuard.Tests.Harness.HarnessOptions.Default,
                "public static class Sample { public static int M(int a, int b) => a < b ? a : b; }");
            var tree = compilation.SyntaxTrees[0];
            var model = compilation.GetSemanticModel(tree);
            var conditionalSyntax = System.Linq.Enumerable.Single(
                tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.ConditionalExpressionSyntax>());
            var conditionalOp = Assert.IsAssignableFrom<Microsoft.CodeAnalysis.Operations.IConditionalOperation>(model.GetOperation(conditionalSyntax, TestContext.Current.CancellationToken));

            Assert.False(UnnecessaryGuardGuard.Guards.ProvenLoss.IsSaturatingNarrowing(conditionalOp));
        }
    }
}
