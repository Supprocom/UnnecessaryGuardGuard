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

        /// <summary>Options that reference the Roslyn assembly the .NET SDK ships (sdk/&lt;version&gt;/Roslyn/bincore), so Microsoft.CodeAnalysis types in a fixture are the SDK's own.</summary>
        public static HarnessOptions RoslynOptions => HarnessOptions.Default with { ExtraReferences = new[] { SdkRoslyn.Value } };

        private static readonly System.Lazy<Microsoft.CodeAnalysis.MetadataReference> SdkRoslyn = new(() =>
        {
            string root = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", "..", "sdk"));
            string path = System.IO.Directory.EnumerateFiles(root, "Microsoft.CodeAnalysis.dll", System.IO.SearchOption.AllDirectories).First(file => file.Contains("Roslyn", System.StringComparison.Ordinal));
            return Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(path);
        });

        /// <summary>A fixture written with the short names of the diagnostic types, made to name the SDK's Roslyn types.</summary>
        public static string Real(string source) =>
            source
                .Replace("AnalysisContext ctx", "Microsoft.CodeAnalysis.Diagnostics.SyntaxNodeAnalysisContext ctx", System.StringComparison.Ordinal)
                .Replace("Diagnostic.Create(", "Microsoft.CodeAnalysis.Diagnostic.Create(", System.StringComparison.Ordinal);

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

        /// <summary>
        /// Every narrowing site of the members as <c>ugg report --sites</c> sees it (reported, traced, traced by its own meaning,
        /// assertions, dispatching arms), in source order: kind, rule and status.
        /// </summary>
        public static async Task<IReadOnlyList<SiteView>> SitesAsync(string members, HarnessOptions? options = null)
        {
            var seen = new System.Collections.Concurrent.ConcurrentQueue<NarrowingSite>();
            var options2 = options ?? HarnessOptions.Default;
            await AnalyzerHarness.RunAsync(options2, new UggAnalyzer(seen.Enqueue), Wrap(members)).ConfigureAwait(false);
            return seen
                .OrderBy(site => site.Diagnostic.Location.SourceSpan.Start)
                .ThenBy(site => site.Diagnostic.Id, StringComparer.Ordinal)
                .Select(site => new SiteView(
                    site.Diagnostic.Id,
                    site.Diagnostic.Properties[DiagnosticProperties.SiteKind] ?? string.Empty,
                    site.Rule ?? site.Diagnostic.Properties[DiagnosticProperties.SiteRule] ?? string.Empty,
                    site.Status,
                    site.Diagnostic.Properties.TryGetValue(DiagnosticProperties.SiteChain, out var chain) ? chain ?? string.Empty : string.Empty))
                .ToList();
        }

        /// <summary>The rules of every site of the members (see <see cref="SitesAsync"/>), joined with commas.</summary>
        public static async Task<string> RulesAsync(string members, HarnessOptions? options = null) =>
            string.Join(",", (await SitesAsync(members, options).ConfigureAwait(false)).Select(site => site.Rule));

        /// <summary>One site as the listing shows it.</summary>
        internal sealed record SiteView(string Id, string Kind, string Rule, string Status, string Chain = "");

        /// <summary>The kinds of every guard and drop site of the members, reported or not (traced ones too), in source order.</summary>
        public static async Task<IReadOnlyList<string>> KindsAsync(string members, HarnessOptions? options = null) =>
            (await SitesAsync(members, options).ConfigureAwait(false))
                .Where(site => !site.Rule.StartsWith("dispatch", StringComparison.Ordinal) && !string.Equals(site.Rule, "assertion", StringComparison.Ordinal))
                .Select(site => site.Kind)
                .ToList();
    }
}
