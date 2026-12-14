using System;
using System.Linq;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class ProofDiscoveryTests
    {
        private static System.Collections.Immutable.ImmutableArray<ProofGuard> Find(string members) =>
            ProofDiscovery.Find(AnalyzerHarness.Compile(HarnessOptions.Default, GuardTestSupport.Wrap(members)));

        [Fact]
        public void FindsAGuardWhoseOverrideHasAProofLineAndParsesItsNames()
        {
            var guards = Find(
                "public void M(string? s)\n{\n"
                + ProveTestSource.Override("Tests.A, Ns.Tests.B", "    ", "throw")
                + "    if (s == null) throw new InvalidOperationException();\n}\n");

            var guard = Assert.Single(guards);
            TestAssert.SameStrings(guard.TestNames.ToArray(), "Tests.A", "Ns.Tests.B");
            Assert.Equal(GuardKind.Refuse, guard.Site.Kind);
            Assert.Equal("M", ((Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax)guard.ContainingMember).Identifier.Text);
        }

        [Fact]
        public void IgnoresGuardsWithoutAProofLine()
        {
            var guards = Find(
                "public void M(string? s)\n{\n"
                + "    // UGG override: UGG3105\n    // Guard: g\n    // From: f\n    // Not fixed there: n\n    // Trace: t\n"
                + "    if (s == null) return;\n}\n");

            Assert.Empty(guards);
        }

        [Fact]
        public void IgnoresOverridesThatDoNotNameAGuardNarrowing()
        {
            var guards = Find(
                "public void M(string? s)\n{\n"
                + "    // UGG override: UGG3002\n    // Proof: Tests.A\n    // Trace: t\n"
                + "    if (s == null) throw new InvalidOperationException();\n}\n");

            Assert.Empty(guards);
        }

        [Fact]
        public void IgnoresGuardsWithNoOverride()
        {
            Assert.Empty(Find("public void M(string? s)\n{\n    if (s == null) throw new InvalidOperationException();\n}\n"));
        }

        [Fact]
        public void FindsEachKindOfGuardShape()
        {
            var guards = Find(
                "public void A(string? s)\n{\n" + ProveTestSource.Override("T.A", "    ", "throw") + "    ArgumentNullException.ThrowIfNull(s);\n}\n"
                + "public int B(int i)\n{\n" + ProveTestSource.Override("T.B", "    ", "Clamp") + "    return Math.Clamp(i, 0, 5);\n}\n"
                + "public void C()\n{\n" + ProveTestSource.Override("T.C", "    ", "try") + "    try { Use(); } catch (InvalidOperationException) { }\n}\n"
                + "public string D(string? s)\n{\n" + ProveTestSource.Override("T.D", "    ", "throw") + "    return s ?? throw new ArgumentNullException(nameof(s));\n}\n");

            Assert.Equal(new[] { GuardKind.Refuse, GuardKind.Clamp, GuardKind.Swallow, GuardKind.Refuse }, guards.Select(g => g.Site.Kind).ToArray());
            TestAssert.SameStrings(guards.SelectMany(g => g.TestNames), "T.A", "T.B", "T.C", "T.D");
        }
    }
}
