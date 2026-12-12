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
        /// <summary>
        /// An override block with the given text after <c>Proof:</c>, naming the narrowing ID of the <paramref name="guarded"/>
        /// statement: UGG3103 for a replace, UGG3104 for a clamp, UGG3105 for a skip, UGG3106 for a swallow. A statement that
        /// throws is the refuse shape (UGG3101); the trace rule never reports it, so such a block only locates the guard for the
        /// rewriter and is not meant for a real build.
        /// </summary>
        public static string Override(string proof, string indent = "", string guarded = "") =>
            indent + "// UGG override: " + IdOf(guarded) + "\n"
            + indent + "// Guard: g\n"
            + indent + "// From: f\n"
            + indent + "// Not fixed there: n\n"
            + indent + "// Proof: " + proof + "\n"
            + indent + "// Trace: t\n";

        private static string IdOf(string guarded) =>
            guarded.Contains("throw", System.StringComparison.Ordinal) || guarded.Contains("ThrowIf", System.StringComparison.Ordinal) ? "UGG3101"
            : guarded.Contains("try", System.StringComparison.Ordinal) ? "UGG3106"
            : guarded.Contains("continue", System.StringComparison.Ordinal) ? "UGG3105"
            : guarded.Contains("Clamp", System.StringComparison.Ordinal) || guarded.Contains("Math.M", System.StringComparison.Ordinal) ? "UGG3104"
            : "UGG3103";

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
