using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class TracedSitesTests
    {
        private const string Root = "/sol";

        private static ImmutableArray<TracedSite> Find(string members)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, GuardTestSupport.Wrap(members));
            var tree = compilation.SyntaxTrees.Single();
            compilation = compilation.ReplaceSyntaxTree(tree, tree.WithFilePath(Root + "/Lib/C.cs"));
            var project = new LoadedProject("Lib", Root + "/Lib/Lib.csproj", compilation, new ProjectPackages(ImmutableArray<string>.Empty, false));
            return TracedSites.Find(project, Root);
        }

        [Fact]
        public void ABranchWithATraceIsListedWithItsFileLineAndTrace()
        {
            var sites = Find("public static int Seen;\npublic int M(object? o)\n{\n    if (o == null) { Seen++; return 0; }\n    return 1;\n}");

            var site = Assert.Single(sites);
            Assert.Equal("counts", site.Trace);
            Assert.StartsWith("No test fails without this branch: Lib/C.cs:", site.Undefended(), System.StringComparison.Ordinal);
            Assert.EndsWith(" " + site.KindName + " counts", site.Undefended(), System.StringComparison.Ordinal);
        }

        [Fact]
        public void ATracelessBranchIsNotListed() =>
            Assert.Empty(Find("public int M(object? o) { if (o == null) { return 0; } return 1; }"));

        [Fact]
        public void AnAssertionIsNotListed() =>
            Assert.Empty(Find("public int M(int x) { switch (x) { case 1: return 1; default: throw new System.Diagnostics.UnreachableException(); } }"));

        [Fact]
        public void TwoBranchesWithTheSameConditionGetDistinctIdentities()
        {
            var sites = Find("public static int Seen;\npublic int M(object? o, object? p)\n{\n    if (o == null) { Seen++; return 0; }\n    if (o == null) { Seen++; return 2; }\n    return 1;\n}");

            Assert.Equal(sites.Length, sites.Select(s => s.Identity).Distinct(System.StringComparer.Ordinal).Count());
        }
    }
}
