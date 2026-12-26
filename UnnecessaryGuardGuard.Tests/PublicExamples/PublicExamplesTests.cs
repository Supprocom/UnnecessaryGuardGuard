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
    public sealed class PublicExamplesTests : IClassFixture<BuiltExamples>
    {
        private const string Usings = "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\n";

        private const string UncertaintySource = Usings + "public sealed class Order { }\npublic static class Orders\n{\n    public static void Submit(Order order)\n    {\n        ArgumentNullException.ThrowIfNull(order);\n    }\n\n    public static void Go() => Submit(new Order());\n}\n";

        /// <summary>What every test of this class builds, by the name its test asks for.</summary>
        internal static IReadOnlyList<(string Name, Func<Example> Make)> Examples =>
        [
            (nameof(CheckThatCantFire), CheckThatCantFire),
            (nameof(Limit), Limit),
            (nameof(LimitFix), LimitFix),
            (nameof(ConfigurationAttribute), ConfigurationAttribute),
            (nameof(SilentNarrowing), SilentNarrowing),
            (nameof(SilentNarrowingFix), SilentNarrowingFix),
            (nameof(NullableOff), NullableOff),
            (nameof(TreatWarningsAsErrors), TreatWarningsAsErrors),
            (nameof(OverrideNoLongerNeeded), OverrideNoLongerNeeded),
            (nameof(BoundaryDeclaration), BoundaryDeclaration),
            (nameof(NarrowingsInline), NarrowingsInline),
            (nameof(DocsLimit), DocsLimit),
            (nameof(SeveritySetting), SeveritySetting),
            (nameof(WithoutUncertaintySetting), WithoutUncertaintySetting),
            (nameof(WithUncertaintySetting), WithUncertaintySetting),
            (nameof(WithoutOverride), WithoutOverride),
            (nameof(WithOverride), WithOverride),
        ];

        private readonly BuiltExamples _examples;

        public PublicExamplesTests(BuiltExamples examples) => _examples = examples;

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

        private static Dictionary<string, string> One(string source) => new(StringComparer.Ordinal) { ["A.cs"] = source };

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
            var built = await _examples.OfAsync(nameof(CheckThatCantFire)).ConfigureAwait(true);

            AssertPageLine(PublicPages.Readme, "UGG1001", built);
        }

        [Fact]
        public async Task ReadmeLimitAsync()
        {
            var built = await _examples.OfAsync(nameof(Limit)).ConfigureAwait(true);

            AssertPageLine(PublicPages.Readme, "UGG7001", built);
        }

        /// <summary>
        /// The README's fix, an excerpt like the page's other blocks: its using line on top, its record as a type of its own, its statements in an async
        /// method, every line unchanged. <c>System.IO</c> comes with a new app's implicit usings. It compiles and UGG reports nothing.
        /// </summary>
        [Fact]
        public async Task ReadmeLimitFixBuildsAsShownAndReportsNothingAsync()
        {
            var built = await _examples.OfAsync(nameof(LimitFix)).ConfigureAwait(true);

            Assert.True(built.ExitCode == 0 && built.CompilerErrors.Count == 0, Describe(built) + "\n" + built.Log);
            Assert.True(built.Findings.All(f => string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)), "the README's fix reports a finding; " + Describe(built));
        }

        /// <summary>The README's options class, as written, rejects a file without the number instead of giving 0.</summary>
        [Fact]
        public void ReadmeOptionsClassThrowsWhenTheNumberIsMissing()
        {
            Assert.Contains("public required int MaxCancelsPerRun { get; init; }", PublicPages.Block(PublicPages.Readme, "MaxCancelsPerRun"), StringComparison.Ordinal);

            Assert.Throws<System.Text.Json.JsonException>(() => System.Text.Json.JsonSerializer.Deserialize<ReadmeCancelOptions>("{}"));
            var expected = new ReadmeCancelOptions { MaxCancelsPerRun = 7 };
            Assert.Equal(expected.MaxCancelsPerRun, System.Text.Json.JsonSerializer.Deserialize<ReadmeCancelOptions>("{\"MaxCancelsPerRun\":7}")!.MaxCancelsPerRun);
        }

        /// <summary>The attribute declaration of docs/narrowings-and-limits.md makes a type configuration, so UGG7001..7004 do not fire; UGG7006 (Information) notes the configured Take has no log or throw.</summary>
        [Fact]
        public async Task DocsConfigurationAttributeDeclarationMakesATypeConfigurationAsync()
        {
            var built = await _examples.OfAsync(nameof(ConfigurationAttribute)).ConfigureAwait(true);

            Assert.True(built.ExitCode == 0 && built.CompilerErrors.Count == 0, Describe(built) + "\n" + built.Log);
            Assert.True(
                built.Findings.All(f => string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)
                    || (string.Equals(f.Id, "UGG7006", StringComparison.Ordinal) && string.Equals(f.Severity, "Info", StringComparison.Ordinal))),
                "the declared attribute does not make the type configuration; " + Describe(built));
            Assert.Contains(
                built.Findings,
                f => string.Equals(f.Id, "UGG7006", StringComparison.Ordinal)
                    && string.Equals(f.Severity, "Info", StringComparison.Ordinal)
                    && f.Message.Contains("Consider logging or throwing there.", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ReadmeSilentNarrowingAsync()
        {
            var built = await _examples.OfAsync(nameof(SilentNarrowing)).ConfigureAwait(true);

            AssertPageLine(PublicPages.Readme, "UGG3103", built);
        }

        [Fact]
        public async Task ReadmeSilentNarrowingFixReportsNothingAsync()
        {
            var built = await _examples.OfAsync(nameof(SilentNarrowingFix)).ConfigureAwait(true);

            Assert.True(built.ExitCode == 0 && built.CompilerErrors.Count == 0, Describe(built) + "\n" + built.Log);
            Assert.True(built.Findings.All(f => string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)), "the page says UGG reports no finding; " + Describe(built));
        }

        [Fact]
        public async Task ReadmeNullableOffGivesUgg4003Async()
        {
            var built = await _examples.OfAsync(nameof(NullableOff)).ConfigureAwait(true);

            Assert.Contains(built.Findings, f => string.Equals(f.Id, "UGG4003", StringComparison.Ordinal) && string.Equals(f.Severity, "Warning", StringComparison.Ordinal));
        }

        private const string TakerFeeSource = Usings + "public static class Fees\n{\n    public static decimal Fee(decimal? rate) => TakerFee(rate);\n\n    private static decimal TakerFee(decimal? rate) => rate ?? 0m;\n}\n";

        [Fact]
        public async Task ReadmeNarrowingSeveritySettingRaisesToErrorAsync()
        {
            var folderBuilt = await _examples.OfAsync(nameof(SeveritySetting)).ConfigureAwait(true);

            Assert.Contains(folderBuilt.Findings, f => string.Equals(f.Id, "UGG3103", StringComparison.Ordinal) && string.Equals(f.Severity, "Error", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ReadmeUncertaintySettingRaisesToWarningAsync()
        {
            var without = await _examples.OfAsync(nameof(WithoutUncertaintySetting)).ConfigureAwait(true);
            var with = await _examples.OfAsync(nameof(WithUncertaintySetting)).ConfigureAwait(true);

            var before = string.Join(" | ", without.Findings.Where(f => !string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)).Select(f => f.PageLine));
            Assert.True(
                with.Findings.Any(f => string.Equals(f.Severity, "Warning", StringComparison.Ordinal) && !string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)),
                "the page's setting makes UGG's information-level suggestions warnings. Without it: " + before + ". With it: " + Describe(with));
        }

        [Fact]
        public async Task ReadmeTreatWarningsAsErrorsFailsTheBuildOnNarrowingAsync()
        {
            var built = await _examples.OfAsync(nameof(TreatWarningsAsErrors)).ConfigureAwait(true);

            Assert.True(built.ExitCode != 0, "the page says warnings fail the build with this setting. " + Describe(built));
        }

        [Fact]
        public async Task TreatWarningsAsErrorsMakesUgg1001StopTheBuildAsync()
        {
            var source = Usings + "public sealed class Order { }\npublic static class Orders\n{\n    public static void Run() => Submit(new Order());\n\n    private static void Submit(Order order)\n    {\n        ArgumentNullException.ThrowIfNull(order);\n    }\n}\n";

            var plain = await PackedConsumer.BuildAsync(One(source)).ConfigureAwait(true);
            var strict = await PackedConsumer.BuildAsync(One(source), extra: "<PropertyGroup><TreatWarningsAsErrors>true</TreatWarningsAsErrors></PropertyGroup>").ConfigureAwait(true);

            Assert.True(plain.ExitCode == 0, Describe(plain) + "\n" + plain.Log);
            Assert.Contains(plain.Findings, f => string.Equals(f.Id, "UGG1001", StringComparison.Ordinal) && string.Equals(f.Severity, "Warning", StringComparison.Ordinal));
            Assert.True(strict.ExitCode != 0, Describe(strict));
            Assert.Contains(strict.Findings, f => string.Equals(f.Id, "UGG1001", StringComparison.Ordinal) && string.Equals(f.Severity, "Error", StringComparison.Ordinal));
        }

        // The .targets read TreatWarningsAsErrors, WarningsAsErrors and WarningsNotAsErrors themselves: MSBuild does not apply the first to its own warnings.
        [Theory]
        [InlineData("UGG9002")]
        [InlineData("UGG9004")]
        [InlineData("UGG9005")]
        public async Task ABuildCheckStopsTheBuildWhereWarningsAreRaisedToErrorsAsync(string id)
        {
            var source = Usings + "public static class C { public static int One() => 1; }\n";
            var tested = System.IO.Directory.CreateTempSubdirectory("ugg-tested-").FullName;
            var reference = System.IO.Path.Combine(tested, "Tested.csproj");
            await System.IO.File.WriteAllTextAsync(
                reference,
                "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><IsTestProject>true</IsTestProject></PropertyGroup>"
                + "<Target Name=\"UnnecessaryGuardGuardGetTestProjectState\" Returns=\"@(UnnecessaryGuardGuardTestProjectState)\"><ItemGroup>"
                + "<UnnecessaryGuardGuardTestProjectState Include=\"$(MSBuildProjectFullPath)\" IsTestProject=\"$(IsTestProject)\" /></ItemGroup></Target></Project>",
                TestContext.Current.CancellationToken).ConfigureAwait(true);
            var cause = id switch
            {
                "UGG9002" => "<PropertyGroup><RunAnalyzers>false</RunAnalyzers></PropertyGroup>",
                "UGG9004" => "<ItemGroup><ProjectReference Include=\"" + reference + "\" /></ItemGroup>",
                _ => "<PropertyGroup><IsTestProject>true</IsTestProject><IsPackable>true</IsPackable></PropertyGroup>",
            };
            string With(string properties) => "<PropertyGroup>" + properties + "</PropertyGroup>" + cause;
            const string Treat = "<TreatWarningsAsErrors>true</TreatWarningsAsErrors>";

            var plain = await PackedConsumer.BuildAsync(One(source), extra: cause).ConfigureAwait(true);
            var treated = await PackedConsumer.BuildAsync(One(source), extra: With(Treat)).ConfigureAwait(true);
            var named = await PackedConsumer.BuildAsync(One(source), extra: With("<WarningsAsErrors>$(WarningsAsErrors);" + id + "</WarningsAsErrors>")).ConfigureAwait(true);
            var spared = await PackedConsumer.BuildAsync(One(source), extra: With(Treat + "<WarningsNotAsErrors>$(WarningsNotAsErrors);" + id + "</WarningsNotAsErrors>")).ConfigureAwait(true);

            foreach (var warned in new[] { plain, spared })
            {
                Assert.True(warned.ExitCode == 0, Describe(warned) + "\n" + warned.Log);
                Assert.Contains("warning " + id, warned.Log, StringComparison.Ordinal);
            }

            foreach (var stopped in new[] { treated, named })
            {
                Assert.True(stopped.ExitCode != 0, Describe(stopped) + "\n" + stopped.Log);
                Assert.Contains("error " + id, stopped.Log, StringComparison.Ordinal);
            }

            System.IO.Directory.Delete(tested, recursive: true);
        }

        private const string RowSource = "public sealed class Row { public bool IsPadding { get; init; } }\npublic static class Layout\n{\n    public static int Run(List<Row> rows)\n    {\n        var n = 0;\n        foreach (var row in rows)\n        {\n";

        private static string RowWith(string statements) => Usings + RowSource + statements + "            n++;\n        }\n        return n;\n    }\n}\n";

        [Fact]
        public async Task DocsOverrideExampleRemovesTheFindingAndListsTheOverrideAsync()
        {
            var without = await _examples.OfAsync(nameof(WithoutOverride)).ConfigureAwait(true);
            var with = await _examples.OfAsync(nameof(WithOverride)).ConfigureAwait(true);

            Assert.True(without.Findings.Any(f => string.Equals(f.Id, "UGG3002", StringComparison.Ordinal)), "the skip without the override is not reported: " + Describe(without));
            AssertNo(with, "UGG3002", "the page says the finding goes away");
            var listing = with.Findings.Where(f => f.Id.StartsWith("UGGO", StringComparison.Ordinal)).ToList();
            Assert.True(listing.Any(f => string.Equals(f.Id, "UGGO3002", StringComparison.Ordinal)), "docs/boundaries-and-overrides.md:43 says each override raises a UGGO suggestion at its header (\"UGGO1001 and so on\"). The build reports: " + string.Join(" | ", listing.Select(f => f.PageLine)));
        }

        [Fact]
        public async Task DocsBoundaryDeclarationCompilesAndMarksABoundaryAsync()
        {
            var source = BoundaryDeclaration().Files["A.cs"];
            var built = await _examples.OfAsync(nameof(BoundaryDeclaration)).ConfigureAwait(true);

            Assert.True(built.CompilerErrors.Count == 0, Describe(built));
            var untyped = built.Findings.Where(f => f.Id.StartsWith("UGG400", StringComparison.Ordinal)).ToList();
            Assert.True(untyped.Count > 0 && untyped.All(f => f.Line > Array.FindIndex(source.Split('\n'), l => l.Contains("Outside(object", StringComparison.Ordinal)) + 1), "the page: inside a boundary untyped reads are allowed, outside they are reported. " + Describe(built));
        }

        [Fact]
        public async Task DocsNarrowingsInlineExamplesAsync()
        {
            var source = NarrowingsInline().Files["A.cs"];
            var built = await _examples.OfAsync(nameof(NarrowingsInline)).ConfigureAwait(true);

            var clamp = built.Findings.Where(f => f.Line == LineOf(source, "Math.Min") && !string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)).ToList();
            var coalesce = built.Findings.Where(f => f.Line == LineOf(source, "count ?? 0") && !string.Equals(f.Id, "UGG0001", StringComparison.Ordinal)).ToList();
            Assert.True(clamp.Any(f => string.Equals(f.Severity, "Warning", StringComparison.Ordinal)), "docs/narrowings-and-limits.md:29-30: Math.Min((long)i, int.MaxValue) with an int i is an unnecessary guard, a warning by default. " + Describe(built));
            Assert.True(coalesce.Any(f => string.Equals(f.Id, "UGG3103", StringComparison.Ordinal)), "docs/narrowings-and-limits.md:32-33: count ?? 0 is a silent narrowing. " + Describe(built));
        }

        [Fact]
        public async Task DocsLimitFindingsAreWarningsByDefaultAsync()
        {
            var built = await _examples.OfAsync(nameof(DocsLimit)).ConfigureAwait(true);

            var limit = built.Findings.Single(f => string.Equals(f.Id, "UGG7001", StringComparison.Ordinal));
            var lines = PublicPages.Lines(PublicPages.Narrowings);
            var claim = lines.Select((t, i) => (t, i)).Single(x => x.t.Contains("Limit findings are", StringComparison.Ordinal));
            Assert.True(
                claim.t.ToUpperInvariant().Contains(limit.Severity.ToUpperInvariant() + "S BY DEFAULT", StringComparison.Ordinal),
                PublicPages.Narrowings + ":" + (claim.i + 1).ToString(CultureInfo.InvariantCulture) + " says: \"" + claim.t.Trim() + "\"; the build reports UGG7001 as " + limit.Severity + ".");
        }

        [Fact]
        public async Task DocsOverrideNoLongerNeededIsReportedAsync()
        {
            var built = await _examples.OfAsync(nameof(OverrideNoLongerNeeded)).ConfigureAwait(true);

            Assert.Contains(built.Findings, f => string.Equals(f.Id, "UGG3004", StringComparison.Ordinal) && string.Equals(f.Severity, "Warning", StringComparison.Ordinal));
        }

        private static Example CheckThatCantFire()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "ThrowIfNull(order)");
            var (_, _, shownLine) = PublicPages.Shown(PublicPages.Readme, "UGG1001");
            var source = Place(Usings + "public sealed class Order { }\npublic static class Orders\n{\n", snippet, "}\n", "ThrowIfNull", shownLine);
            return new(One(source));
        }

        private static Example Limit()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "Take(50)");
            var (_, _, shownLine) = PublicPages.Shown(PublicPages.Readme, "UGG7001");
            var header = Usings + "public sealed class Order { }\npublic sealed class Canceller\n{\n    private static Task CancelAsync(Order order) => Task.CompletedTask;\n    public async Task RunAsync(List<Order> openOrders)\n    {\n";
            var source = Place(header, snippet, "    }\n}\n", "Take(50)", shownLine);
            return new(One(source));
        }

        private static Example LimitFix()
        {
            var parts = PublicPages.Block(PublicPages.Readme, "MaxCancelsPerRun").Split("\n\n");
            var source = Usings + "using System.IO;\n" + parts[0] + "\npublic sealed class Order { }\n" + parts[1]
                + "\npublic sealed class Canceller\n{\n    private static Task CancelAsync(Order order) => Task.CompletedTask;\n    public async Task RunAsync(List<Order> openOrders)\n    {\n" + parts[2] + "\n\n" + parts[3] + "    }\n}\n";
            return new(One(source));
        }

        private static Example ConfigurationAttribute()
        {
            var declaration = PublicPages.Block(PublicPages.Narrowings, "ConfigurationAttribute");
            var source = Usings + declaration + "public sealed class Order { }\n[UnnecessaryGuardGuard.Configuration]\npublic sealed class CancelOptions\n{\n    public required int MaxCancelsPerRun { get; init; }\n}\npublic sealed class Canceller\n{\n    private readonly CancelOptions _options;\n    public Canceller(CancelOptions options) => _options = options;\n    private static Task CancelAsync(Order order) => Task.CompletedTask;\n    public async Task RunAsync(List<Order> openOrders)\n    {\n        foreach (var order in openOrders.Take(_options.MaxCancelsPerRun))\n            await CancelAsync(order);\n    }\n}\n";
            return new(One(source));
        }

        private static Example SilentNarrowing()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "rate ?? 0m");
            var (_, _, shownLine) = PublicPages.Shown(PublicPages.Readme, "UGG3103");
            var source = Place(Usings + "public static class Fees\n{\n", snippet, "}\n", "rate ?? 0m", shownLine);
            return new(One(source));
        }

        private static Example SilentNarrowingFix()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "No taker fee rate is known");
            var source = Usings + "public static class Fees\n{\n    public static decimal Fee(decimal? rate) => TakerFee(rate);\n\n" + snippet + "}\n";
            return new(One(source));
        }

        private static Example NullableOff()
        {
            return new(One(Usings + "public static class C { public static int One() => 1; }\n"), Nullable: "disable");
        }

        private static Example TreatWarningsAsErrors()
        {
            var xml = PublicPages.Block(PublicPages.Readme, "TreatWarningsAsErrors", "xml");
            return new(One(TakerFeeSource), Extra: xml);
        }

        private static Example OverrideNoLongerNeeded()
        {
            var statements = "            // UGG override: UGG3002\n            // Why: a reason.\n            if (row.IsPadding) { throw new InvalidOperationException(\"padding\"); }\n";
            return new(One(RowWith(statements)));
        }

        private static Example BoundaryDeclaration()
        {
            var declaration = PublicPages.Block(PublicPages.Boundaries, "GuardBoundaryAttribute");
            var source = "using System.Text.Json;\n" + Usings + declaration + "public static class Parser\n{\n    [UnnecessaryGuardGuard.GuardBoundary]\n    public static int Inside(JsonElement raw)\n    {\n        return raw.GetProperty(\"v\").GetInt32();\n    }\n\n    public static int Outside(JsonElement raw)\n    {\n        return raw.GetProperty(\"v\").GetInt32();\n    }\n}\n";
            return new(One(source));
        }

        private static Example NarrowingsInline()
        {
            var source = Usings + "public static class C\n{\n    public static long Clamp(int i) => Math.Min((long)i, int.MaxValue);\n\n    public static int Count(int? count) => count ?? 0;\n}\n";
            return new(One(source));
        }

        private static Example DocsLimit()
        {
            var snippet = PublicPages.Block(PublicPages.Readme, "Take(50)");
            var source = Usings + "public sealed class Order { }\npublic sealed class Canceller\n{\n    private static Task CancelAsync(Order order) => Task.CompletedTask;\n    public async Task RunAsync(List<Order> openOrders)\n    {\n" + snippet + "    }\n}\n";
            return new(One(source));
        }

        private static Example SeveritySetting()
        {
            var setting = PublicPages.Block(PublicPages.Readme, "Narrowing.Silent.severity", "ini");
            return new(One(TakerFeeSource), EditorConfig: setting);
        }

        private static Example WithoutUncertaintySetting()
        {
            return new(One(UncertaintySource));
        }

        private static Example WithUncertaintySetting()
        {
            var setting = PublicPages.Block(PublicPages.Readme, "Uncertainty.severity", "ini");
            return new(One(UncertaintySource), EditorConfig: setting);
        }

        private static Example WithoutOverride()
        {
            return new(One(RowWith("            if (row.IsPadding) continue;\n")));
        }

        private static Example WithOverride()
        {
            var block = PublicPages.Block(PublicPages.Boundaries, "row.IsPadding");
            var indented = string.Concat(block.Split('\n').Where(l => l.Length > 0).Select(l => "            " + l + "\n"));
            return new(One(RowWith(indented)));
        }
    }
}
