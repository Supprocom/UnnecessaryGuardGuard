using System.Collections.Immutable;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Guards;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    /// <summary>Builds small sources whose guards carry UGG3101-UGG3106 overrides with a <c>Proof:</c> line, and rewrites them.</summary>
    internal static class ProveTestSource
    {
        /// <summary>An override block for UGG3101-UGG3106 with the given text after <c>Proof:</c>.</summary>
        public static string Override(string proof, string indent = "") =>
            indent + "// UGG override: UGG3103\n"
            + indent + "// Guard: g\n"
            + indent + "// From: f\n"
            + indent + "// Not fixed there: n\n"
            + indent + "// Proof: " + proof + "\n"
            + indent + "// Trace: t\n";

        public static string Squash(string text) => Regex.Replace(text, @"\s+", string.Empty, RegexOptions.None, System.TimeSpan.FromSeconds(1));

        /// <summary>Rewrites every proof guard of the members in one pass and checks the result, with <c>UggSwitch</c>, still compiles.</summary>
        public static (RewriteResult Result, ImmutableArray<ProofGuard> Guards, ImmutableArray<Diagnostic> CompilerErrors) Rewrite(string members, SwitchMode mode)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, GuardTestSupport.Wrap(members));
            var guards = ProofDiscovery.Find(compilation);
            var specs = guards.Select((guard, index) => SwitchSpecs.For(guard, index + 1, mode)).ToList();
            var result = SwitchRewriter.Rewrite(compilation.SyntaxTrees.Single(), specs);
            var rewritten = AnalyzerHarness.Compile(HarnessOptions.Default, result.Text, UggSwitchSource.Text);
            return (result, guards, AnalyzerHarness.CompilerErrors(rewritten));
        }
    }
}
