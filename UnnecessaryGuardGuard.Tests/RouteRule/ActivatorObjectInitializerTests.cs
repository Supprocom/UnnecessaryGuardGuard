using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RouteRule
{
    /// <summary>Activator creates an object through its constructor and initializers, never through an object initializer: a fact taken from the object-initializer creation sites would not hold for it. UGG takes no such fact today (the first rows pin that), so the Activator rows hold because nothing is proven, not because a route was seen.</summary>
    [Trait("Area", "RouteRule")]
    public sealed class ActivatorObjectInitializerTests
    {
        private static async Task<bool> ReportsAsync(string declaration, string extra)
        {
            string source = "using System;\ninternal sealed class C\n{\n    " + declaration + "\n}\n\ninternal static class P\n{\n    private const int Expected = 5;\n    public static void Make()\n    {\n        var a = new C { Slots = Expected };\n        var b = new C { Slots = Expected };\n        Check(a);\n        Check(b);\n        " + extra + "\n    }\n\n    private static void Check(C c)\n    {\n        if (c.Slots != Expected) throw new InvalidOperationException();\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("public required int Slots { get; init; }", "")]
        [InlineData("public int Slots { get; init; }", "")]
        public async Task WithoutActivatorUggTakesNoFactFromCreationSiteObjectInitializersAsync(string declaration, string extra) =>
            Assert.False(await ReportsAsync(declaration, extra).ConfigureAwait(true));

        [Theory]
        [InlineData("public required int Slots { get; init; }", "Activator.CreateInstance<C>();")]
        [InlineData("public int Slots { get; init; }", "Activator.CreateInstance<C>();")]
        [InlineData("public required int Slots { get; init; }", "Activator.CreateInstance(typeof(C));")]
        [InlineData("public int Slots { get; init; }", "Activator.CreateInstance(typeof(C));")]
        public async Task ActivatorOverTheTypeLeavesNoFactFromObjectInitializersAsync(string declaration, string extra) =>
            Assert.False(await ReportsAsync(declaration, extra).ConfigureAwait(true));
    }
}
