using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Wraps member code in a class with a few helper types, so tests only write the members they are about.</summary>
    internal static class GuardTestSupport
    {
        private const string Header =
            "using System;\n"
            + "using System.Collections.Generic;\n"
            + "using System.Diagnostics;\n"
            + "using System.Diagnostics.CodeAnalysis;\n"
            + "using static H;\n";

        private const string Footer =
            "\npublic class Row { public bool IsPadding { get; set; } }\n"
            + "public static class H\n"
            + "{\n"
            + "    public static void Use() { }\n"
            + "    [DoesNotReturn] public static void Fail() => throw new InvalidOperationException();\n"
            + "    public static void Require([DoesNotReturnIf(false)] bool condition) { }\n"
            + "    public static void Fill(out int value) { value = 0; }\n"
            + "    public static void ThrowIfBad(int value) { }\n"
            + "}\n"
            + "namespace UnnecessaryGuardGuard { [AttributeUsage(AttributeTargets.All)] public sealed class GuardBoundaryAttribute : Attribute { } [AttributeUsage(AttributeTargets.All)] public sealed class NotEmptyAttribute : Attribute { } [AttributeUsage(AttributeTargets.All)] public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double lo, double hi) { } } }\n";

        /// <summary>The full source for a set of members of class <c>C</c>.</summary>
        public static string Wrap(string members) => Header + "public class C\n{\n" + members + "\n}\n" + Footer;

        /// <summary>Checks the diagnostics of the members; marks are <c>{|UGG3101-UGG3106:text|}</c>.</summary>
        public static Task VerifyAsync(string members, HarnessOptions? options = null) =>
            AnalyzerHarness.VerifyAsync(Wrap(members), options);

        /// <summary>All narrowing diagnostics (UGG3101-UGG3106 and UGG3002) of the members, in source order.</summary>
        public static async Task<ImmutableArray<Diagnostic>> GuardDiagnosticsAsync(string members, HarnessOptions? options = null)
        {
            var all = await AnalyzerHarness.RunAsync(options ?? HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(false);
            return all
                .Where(d => DiagnosticIds.IsNarrowing(d.Id))
                .ToImmutableArray();
        }

        /// <summary>The site kinds of all guard and drop diagnostics, in source order.</summary>
        public static async Task<IReadOnlyList<string>> KindsAsync(string members, HarnessOptions? options = null)
        {
            var diagnostics = await GuardDiagnosticsAsync(members, options).ConfigureAwait(false);
            return diagnostics.Select(d => d.Properties[DiagnosticProperties.SiteKind] ?? string.Empty).ToList();
        }
    }
}
