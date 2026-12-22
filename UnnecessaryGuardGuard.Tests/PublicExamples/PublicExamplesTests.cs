using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>
    /// Every example of the README and the three docs pages, built against the packed package (<c>dotnet pack</c>, then a PackageReference), with the
    /// finding ID, severity and message line the page shows compared with what the build reports. The page's code is read from the page; what a
    /// wrapper adds (usings, a class, the types the snippet names but does not declare) is the least that lets it compile. A test that fails is a
    /// mismatch between a page and the product: the message carries both lines. Nothing here changes a page or the product.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class PublicExamplesTests
    {
        private const string Usings = "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\n";

        private const string AttributeDeclaration = "namespace UnnecessaryGuardGuard\n{\n    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]\n    internal sealed class ConfigurationAttribute : System.Attribute { }\n}\n";

        /// <summary>
        /// Source of <paramref name="header"/>, <paramref name="snippet"/> and <paramref name="footer"/>, with blank lines in front of the snippet so that the line
        /// holding <paramref name="anchor"/> lands on <paramref name="pageLine"/> (the line number the page shows); no lines are removed.
        /// </summary>
        private static string Place(string header, string snippet, string footer, string anchor, int pageLine)
        {
            var headerLines = header.Count(c => c == '\n');
            var snippetLines = snippet.Split('\n');
            var offset = Array.FindIndex(snippetLines, l => l.Contains(anchor, StringComparison.Ordinal));
            Assert.True(offset >= 0, "anchor not in snippet: " + anchor);
            var pad = Math.Max(0, pageLine - (headerLines + offset + 1));
            return header + new string('\n', pad) + snippet + footer;
        }

        private static int LineOf(string source, string text) => Array.FindIndex(source.Split('\n'), l => l.Contains(text, StringComparison.Ordinal)) + 1;

        private static IReadOnlyDictionary<string, string> One(string source) => new Dictionary<string, string> { ["A.cs"] = source };

        private static string Describe(BuiltProject built) =>
            "findings: " + (built.Findings.Count == 0 ? "(none)" : string.Join(" | ", built.Findings.Select(f => f.PageLine))) + "; compiler errors: " + (built.CompilerErrors.Count == 0 ? "(none)" : string.Join(" | ", built.CompilerErrors)) + "; exit " + built.ExitCode.ToString(CultureInfo.InvariantCulture);

        /// <summary>The finding of this ID that the page shows must be among the findings of the build, with ID, severity, line and message equal.</summary>
        private static void AssertPageLine(string page, string id, BuiltProject built)
        {
            var (shown, number, _) = PublicPages.Shown(page, id);
            var found = built.Findings.Where(f => string.Equals(f.Id, id, StringComparison.Ordinal)).ToList();
            Assert.True(
                found.Any(f => string.Equals(f.PageLine, shown, StringComparison.Ordinal)),
                page + ":" + number.ToString(CultureInfo.InvariantCulture) + " shows\n  " + shown + "\nthe build of that example reports\n  " + (found.Count == 0 ? "no " + id : string.Join("\n  ", found.Select(f => f.PageLine))) + "\n(" + Describe(built) + ")");
        }

        private static void AssertNo(BuiltProject built, string id, string why) =>
            Assert.True(!built.Findings.Any(f => string.Equals(f.Id, id, StringComparison.Ordinal)), why + "; " + Describe(built));

        [Fact]
        public async Task ReadmeCheckThatCantFireAsync()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "ThrowIfNull(order)");
            var (_, _, shownLine) = PublicPages.Shown(PublicPages.Readme, "UGG1001");
            var source = Place(Usings + "public sealed class Order { }\npublic static class Orders\n{\n", snippet, "}\n", "ThrowIfNull", shownLine);

            var built = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);

            AssertPageLine(PublicPages.Readme, "UGG1001", built);
        }

        [Fact]
        public async Task ReadmeLimitAsync()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "Take(50)");
            var (_, _, shownLine) = PublicPages.Shown(PublicPages.Readme, "UGG7001");
            var header = Usings + "public sealed class Order { }\npublic sealed class Canceller\n{\n    private static Task CancelAsync(Order order) => Task.CompletedTask;\n    public async Task RunAsync(List<Order> openOrders)\n    {\n";
            var source = Place(header, snippet, "    }\n}\n", "Take(50)", shownLine);

            var built = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);

            AssertPageLine(PublicPages.Readme, "UGG7001", built);
        }

        private static (string Types, string Statements) SplitLimitFix()
        {
            var block = PublicPages.Block(PublicPages.Readme, "MaxCancelsPerRun");
            var cut = block.IndexOf("\n\n", StringComparison.Ordinal);
            return (block.Substring(0, cut + 1), block.Substring(cut + 2));
        }

        private static string LimitFixSource(bool declareAttribute)
        {
            var (types, statements) = SplitLimitFix();
            var sb = new StringBuilder(Usings);
            sb.Append("public sealed class Order { }\n").Append(types);
            sb.Append("public sealed class Canceller\n{\n    private readonly CancelOptions _options = new CancelOptions { MaxCancelsPerRun = 10 };\n    private static Task CancelAsync(Order order) => Task.CompletedTask;\n    public async Task RunAsync(List<Order> openOrders)\n    {\n");
            sb.Append(statements).Append("    }\n}\n");
            if (declareAttribute)
            {
                sb.Append(AttributeDeclaration);
            }

            return sb.ToString();
        }

        /// <summary>What a reader gets who copies the README's fix exactly: the page never says to declare the attribute.</summary>
        [Fact]
        public async Task ReadmeLimitFixCopiedAsWrittenAsync()
        {
            var built = await PackedConsumer.BuildAsync(One(LimitFixSource(declareAttribute: false))).ConfigureAwait(true);

            Assert.True(built.ExitCode == 0 && built.CompilerErrors.Count == 0, "the README's fix, copied as written, does not build. " + Describe(built) + "\n" + built.Log);
            AssertNo(built, "UGG7001", "the README's fix still reports UGG7001");
        }

        /// <summary>The same fix when the reader also declares the attribute (what the docs page says to do for the other attributes).</summary>
        [Fact]
        public async Task ReadmeLimitFixWithTheAttributeDeclaredAsync()
        {
            var built = await PackedConsumer.BuildAsync(One(LimitFixSource(declareAttribute: true))).ConfigureAwait(true);

            Assert.True(built.ExitCode == 0 && built.CompilerErrors.Count == 0, Describe(built) + "\n" + built.Log);
            AssertNo(built, "UGG7001", "the README's fix still reports UGG7001");
        }

        private const string ProposedLimitFixTypes = "public sealed record CancelOptions(int MaxCancelsPerRun);\n";

        private const string ProposedLimitFixStatements = "var options = JsonSerializer.Deserialize<CancelOptions>(File.ReadAllText(\"cancel.json\"))\n    ?? throw new InvalidOperationException(\"cancel.json is empty.\");\n\nforeach (var order in openOrders.Take(options.MaxCancelsPerRun))\n    await CancelAsync(order);\n";

        /// <summary>The proposed README fix: a type loaded with System.Text.Json, so no attribute has to be declared.</summary>
        [Fact]
        public async Task ReadmeLimitFixProposedNeedsNoDeclarationAsync()
        {
            var source = Usings + "using System.IO;\nusing System.Text.Json;\npublic sealed class Order { }\n" + ProposedLimitFixTypes
                + "public sealed class Canceller\n{\n    private static Task CancelAsync(Order order) => Task.CompletedTask;\n    public async Task RunAsync(List<Order> openOrders)\n    {\n" + ProposedLimitFixStatements + "    }\n}\n";

            var built = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);

            Assert.True(built.ExitCode == 0 && built.CompilerErrors.Count == 0, Describe(built) + "\n" + built.Log);
            Assert.True(built.Findings.All(f => string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)), "the proposed fix reports a finding; " + Describe(built));
        }

        [Fact]
        public async Task ReadmeSilentNarrowingAsync()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "rate ?? 0m");
            var (_, _, shownLine) = PublicPages.Shown(PublicPages.Readme, "UGG3103");
            var source = Place(Usings + "public static class Fees\n{\n", snippet, "}\n", "rate ?? 0m", shownLine);

            var built = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);

            AssertPageLine(PublicPages.Readme, "UGG3103", built);
        }

        [Fact]
        public async Task ReadmeSilentNarrowingFixReportsNothingAsync()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "No taker fee rate is known");
            var source = Usings + "public static class Fees\n{\n    public static decimal Fee(decimal? rate) => TakerFee(rate);\n\n" + snippet + "}\n";

            var built = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);

            Assert.True(built.ExitCode == 0 && built.CompilerErrors.Count == 0, Describe(built) + "\n" + built.Log);
            Assert.True(built.Findings.All(f => string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)), "the page says UGG reports no finding; " + Describe(built));
        }

        [Fact]
        public async Task ReadmeNullableOffGivesUgg4003Async()
        {
            var built = await PackedConsumer.BuildAsync(One(Usings + "public static class C { public static int One() => 1; }\n"), nullable: "disable").ConfigureAwait(true);

            Assert.Contains(built.Findings, f => string.Equals(f.Id, "UGG4003", StringComparison.Ordinal) && string.Equals(f.Severity, "Error", StringComparison.Ordinal));
        }

        private const string TakerFeeSource = Usings + "public static class Fees\n{\n    public static decimal Fee(decimal? rate) => TakerFee(rate);\n\n    private static decimal TakerFee(decimal? rate) => rate ?? 0m;\n}\n";

        [Fact]
        public async Task ReadmeNarrowingSeveritySettingRaisesToErrorAsync()
        {
            var setting = PublicPages.Block(PublicPages.Readme, "Narrowing.Silent.severity", "ini");
            var folderBuilt = await BuildWithEditorConfigAsync(TakerFeeSource, setting).ConfigureAwait(true);

            Assert.Contains(folderBuilt.Findings, f => string.Equals(f.Id, "UGG3103", StringComparison.Ordinal) && string.Equals(f.Severity, "Error", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ReadmeUncertaintySettingRaisesToWarningAsync()
        {
            var setting = PublicPages.Block(PublicPages.Readme, "Uncertainty.severity", "ini");
            var source = Usings + "public sealed class Order { }\npublic static class Orders\n{\n    public static void Submit(Order order)\n    {\n        ArgumentNullException.ThrowIfNull(order);\n    }\n\n    public static void Go() => Submit(new Order());\n}\n";

            var without = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);
            var with = await BuildWithEditorConfigAsync(source, setting).ConfigureAwait(true);

            var before = string.Join(" | ", without.Findings.Where(f => !string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)).Select(f => f.PageLine));
            Assert.True(
                with.Findings.Any(f => string.Equals(f.Severity, "Warning", StringComparison.Ordinal) && !string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)),
                "the page's setting makes UGG's information-level suggestions warnings. Without it: " + before + ". With it: " + Describe(with));
        }

        [Fact]
        public async Task ReadmeTreatWarningsAsErrorsFailsTheBuildOnNarrowingAsync()
        {
            var xml = PublicPages.Block(PublicPages.Readme, "TreatWarningsAsErrors", "xml");

            var built = await PackedConsumer.BuildAsync(One(TakerFeeSource), extra: xml).ConfigureAwait(true);

            Assert.True(built.ExitCode != 0, "the page says warnings fail the build with this setting. " + Describe(built));
        }

        private static async Task<BuiltProject> BuildWithEditorConfigAsync(string source, string editorConfig)
        {
            var folder = System.IO.Directory.CreateTempSubdirectory("ugg-editorconfig-").FullName;
            await System.IO.File.WriteAllTextAsync(System.IO.Path.Combine(folder, ".editorconfig"), "root = true\n\n" + editorConfig).ConfigureAwait(false);
            return await PackedConsumer.BuildAsync(One(source), sharedFolder: folder).ConfigureAwait(false);
        }

        private const string RowSource = "public sealed class Row { public bool IsPadding { get; init; } }\npublic static class Layout\n{\n    public static int Run(List<Row> rows)\n    {\n        var n = 0;\n        foreach (var row in rows)\n        {\n";

        private static string RowWith(string statements) => Usings + RowSource + statements + "            n++;\n        }\n        return n;\n    }\n}\n";

        [Fact]
        public async Task DocsOverrideExampleRemovesTheFindingAndListsTheOverrideAsync()
        {
            var block = PublicPages.Block(PublicPages.Boundaries, "row.IsPadding");
            var indented = string.Concat(block.Split('\n').Where(l => l.Length > 0).Select(l => "            " + l + "\n"));

            var without = await PackedConsumer.BuildAsync(One(RowWith("            if (row.IsPadding) continue;\n"))).ConfigureAwait(true);
            var with = await PackedConsumer.BuildAsync(One(RowWith(indented))).ConfigureAwait(true);

            Assert.True(without.Findings.Any(f => string.Equals(f.Id, "UGG3002", StringComparison.Ordinal)), "the skip without the override is not reported: " + Describe(without));
            AssertNo(with, "UGG3002", "the page says the finding goes away");
            var listing = with.Findings.Where(f => f.Id.StartsWith("UGGO", StringComparison.Ordinal)).ToList();
            Assert.True(listing.Any(f => string.Equals(f.Id, "UGGO1001", StringComparison.Ordinal)), "docs/boundaries-and-overrides.md:43 says each override raises a UGGO suggestion at its header (\"UGGO1001 and so on\"). The build reports: " + string.Join(" | ", listing.Select(f => f.PageLine)));
        }

        [Fact]
        public async Task DocsBoundaryDeclarationCompilesAndMarksABoundaryAsync()
        {
            var declaration = PublicPages.Block(PublicPages.Boundaries, "GuardBoundaryAttribute");
            var source = Usings + declaration + "public static class Parser\n{\n    [UnnecessaryGuardGuard.GuardBoundary]\n    public static int Inside(object raw)\n    {\n        dynamic d = raw;\n        return d.Value;\n    }\n\n    public static int Outside(object raw)\n    {\n        dynamic d = raw;\n        return d.Value;\n    }\n}\n";

            var built = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);

            Assert.True(built.CompilerErrors.Count == 0, Describe(built));
            var untyped = built.Findings.Where(f => f.Id.StartsWith("UGG400", StringComparison.Ordinal)).ToList();
            Assert.True(untyped.Count > 0 && untyped.All(f => f.Line > Array.FindIndex(source.Split('\n'), l => l.Contains("Outside(object", StringComparison.Ordinal)) + 1), "the page: inside a boundary untyped reads are allowed, outside they are reported. " + Describe(built));
        }

        [Fact]
        public async Task DocsNarrowingsInlineExamplesAsync()
        {
            var source = Usings + "public static class C\n{\n    public static long Clamp(int i) => Math.Min((long)i, int.MaxValue);\n\n    public static int Count(int? count) => count ?? 0;\n}\n";

            var built = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);

            var clamp = built.Findings.Where(f => f.Line == LineOf(source, "Math.Min") && !string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)).ToList();
            var coalesce = built.Findings.Where(f => f.Line == LineOf(source, "count ?? 0") && !string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)).ToList();
            Assert.True(clamp.Any(f => string.Equals(f.Severity, "Error", StringComparison.Ordinal)), "docs/narrowings-and-limits.md:29-30: Math.Min((long)i, int.MaxValue) with an int i is an unnecessary guard, an error by default. " + Describe(built));
            Assert.True(coalesce.Any(f => string.Equals(f.Id, "UGG3103", StringComparison.Ordinal)), "docs/narrowings-and-limits.md:32-33: count ?? 0 is a silent narrowing. " + Describe(built));
        }

        [Fact]
        public async Task DocsLimitFindingsAreWarningsByDefaultAsync()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "Take(50)");
            var source = Usings + "public sealed class Order { }\npublic sealed class Canceller\n{\n    private static Task CancelAsync(Order order) => Task.CompletedTask;\n    public async Task RunAsync(List<Order> openOrders)\n    {\n" + snippet + "    }\n}\n";

            var built = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);

            var limit = built.Findings.Single(f => string.Equals(f.Id, "UGG7001", StringComparison.Ordinal));
            var lines = PublicPages.Lines(PublicPages.Narrowings);
            var claim = lines.Select((t, i) => (t, i)).Single(x => x.t.Contains("Limit findings are", StringComparison.Ordinal));
            Assert.True(
                claim.t.Contains(limit.Severity.ToLowerInvariant() + "s by default", StringComparison.Ordinal),
                PublicPages.Narrowings + ":" + (claim.i + 1).ToString(CultureInfo.InvariantCulture) + " says: \"" + claim.t.Trim() + "\"; the build reports UGG7001 as " + limit.Severity + ".");
        }

        [Fact]
        public async Task DocsOverrideNoLongerNeededIsAnErrorAsync()
        {
            var statements = "            // UGG override: UGG3002\n            // Why: a reason.\n            if (row.IsPadding) { throw new InvalidOperationException(\"padding\"); }\n";

            var built = await PackedConsumer.BuildAsync(One(RowWith(statements))).ConfigureAwait(true);

            Assert.Contains(built.Findings, f => string.Equals(f.Id, "UGG3004", StringComparison.Ordinal) && string.Equals(f.Severity, "Error", StringComparison.Ordinal));
        }
    }
}
