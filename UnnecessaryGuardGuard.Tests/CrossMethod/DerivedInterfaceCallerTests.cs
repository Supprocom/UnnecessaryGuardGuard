using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>
    /// A method of B is I's method for a class D : B, I, although B knows nothing of I: the calls through I are calls of B's method
    /// that no call naming it shows. Each twin takes the interface from D, and then the calls that name the method are all of them.
    /// </summary>
    public sealed class DerivedInterfaceCallerTests
    {
        private const string Name =
            "public string Name(string s)\n{\n    if (s == null) { return \"none\"; }\n    return s.ToUpperInvariant();\n}\n";

        private const string Interface = "internal interface I { string Name(string s); }\n";

        // Run names B.Name with a value; Other's call through I on a D is the one that makes the check matter.
        [Theory]
        [InlineData(
            Interface + "internal class B\n{\n" + Name + "}\ninternal sealed class D : B, I { }\n"
            + "public string Run() => new B().Name(\"a\");\npublic string Other() => ((I)new D()).Name(null!);",
            false)]
        [InlineData(
            "internal class B\n{\n" + Name + "}\ninternal sealed class D : B { }\n"
            + "public string Run() => new B().Name(\"a\");\npublic string Other() => new D().Name(\"b\");",
            true)]
        [InlineData(
            Interface + "internal class B<T>\n{\n" + Name + "}\ninternal sealed class D : B<int>, I { }\n"
            + "public string Run() => new B<int>().Name(\"a\");\npublic string Other() => ((I)new D()).Name(null!);",
            false)]
        [InlineData(
            "internal class B<T>\n{\n" + Name + "}\ninternal sealed class D : B<int> { }\n"
            + "public string Run() => new B<int>().Name(\"a\");\npublic string Other() => new D().Name(\"b\");",
            true)]
        public async Task TheNullCheckIsUnneededOnlyWhereNoDerivedClassGivesTheMethodToAnInterfaceAsync(string members, bool reported)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG1001"));
        }
    }
}
