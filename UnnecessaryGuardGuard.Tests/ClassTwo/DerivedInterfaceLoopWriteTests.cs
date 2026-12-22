using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassTwo
{
    /// <summary>
    /// D : B, I gives I's property to B's: a write through I on a D is a write of B.P, which may be the object the check reads,
    /// so the check inside the loop is not the same in every iteration.
    /// </summary>
    public sealed class DerivedInterfaceLoopWriteTests
    {
        private const string Members =
            "internal interface I { int P { get; set; } }\n"
            + "internal class B { public int P { get; set; } }\n"
            + "internal sealed class E : I { public int P { get; set; } }\n"
            + "DERIVED\n"
            + "internal static void Run(B b, D d, E e, int n)\n"
            + "{\n"
            + "    for (var i = 0; i < 2; i++)\n"
            + "    {\n"
            + "        if (b.P < 0) { throw new InvalidOperationException(); }\n"
            + "        WRITE\n"
            + "    }\n"
            + "}";

        // The loop runs at least once, so hoisting the check changes nothing on an empty trip. The write through I on d is what makes the check matter after the first round; the twin writes an E, which no B is.
        [Theory]
        [InlineData("internal sealed class D : B, I { }", "((I)d).P = -1;", false)]
        [InlineData("internal sealed class D : B { }", "((I)e).P = -1;", true)]
        public async Task ACheckIsInvariantOnlyWhereNoWriteReachesThePropertyAsync(string derived, string write, bool reported)
        {
            string source = Wrap(Members.Replace("DERIVED", derived, StringComparison.Ordinal).Replace("WRITE", write, StringComparison.Ordinal));
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG2001" or "UGG2002" or "UGG2003"));
        }
    }
}
