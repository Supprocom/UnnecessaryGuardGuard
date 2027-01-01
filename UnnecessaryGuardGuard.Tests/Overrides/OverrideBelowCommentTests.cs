using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.CanonicalCases;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.OverrideComments
{
    /// <summary>An override header under another comment line covers nothing and is reported (CC-2435 through CC-2439).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class OverrideBelowCommentTests
    {
        private const string Header = "// UGG override:";

        private const string Misplaced = "covers nothing, because it isn't the first line of its comment. Make it the first line, directly above the code, or delete it.";

        private const string NotNeeded = "but no UGG7001 is reported at this statement";

        // A: a comment line directly above the override, and a finding below it.
        private const string CappedTouching = """
            public static int CappedTouching(int value)
            {
                // Large values are cut.
                // UGG override: UGG7001
                // Why: the example needs a finding.
                if (value > 64)
                    return 64;
                return value;
            }
            """;

        // B: a comment line directly above the override, and no finding below it.
        private const string SameTouching = """
            public static int SameTouching(int value)
            {
                // The value as it is.
                // UGG override: UGG7001
                // Why: nothing here needs it.
                return value;
            }
            """;

        // C: A with a blank line in between.
        private const string CappedApart = """
            public static int CappedApart(int value)
            {
                // Large values are cut.

                // UGG override: UGG7001
                // Why: the example needs a finding.
                if (value > 64)
                    return 64;
                return value;
            }
            """;

        // D: B with a blank line in between.
        private const string SameApart = """
            public static int SameApart(int value)
            {
                // The value as it is.

                // UGG override: UGG7001
                // Why: nothing here needs it.
                return value;
            }
            """;

        private static string InClass(params string[] members) =>
            "namespace Example;\n\npublic static class Overrides\n{\n" + string.Join("\n\n", members) + "\n}\n";

        private static Task<ImmutableArray<Diagnostic>> RunAsync(string source) =>
            AnalyzerHarness.RunAsync(
                HarnessOptions.Default,
                ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(), new OverrideListingAnalyzer()),
                source);

        private static List<int> LinesOf(IEnumerable<Diagnostic> diagnostics, string id) =>
            diagnostics.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal))
                .Select(d => d.Location.GetLineSpan().StartLinePosition.Line)
                .OrderBy(line => line)
                .ToList();

        private static List<string> MessagesOf(IEnumerable<Diagnostic> diagnostics, string id) =>
            diagnostics.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal))
                .OrderBy(d => d.Location.SourceSpan.Start)
                .Select(d => d.GetMessage(CultureInfo.InvariantCulture))
                .ToList();

        private static List<int> HeaderLines(string source) =>
            source.Split('\n')
                .Select((text, line) => (text, line))
                .Where(pair => pair.text.Contains(Header, StringComparison.Ordinal))
                .Select(pair => pair.line)
                .ToList();

        [Fact]
        public async Task TheFourFormsTogetherAreEachJudgedAsync()
        {
            var source = InClass(CappedTouching, SameTouching, CappedApart, SameApart);
            var diagnostics = await RunAsync(source).ConfigureAwait(true);
            var headers = HeaderLines(source);

            Assert.Equal(new[] { headers[0], headers[1], headers[3] }, LinesOf(diagnostics, "UGG3004"));
            var messages = MessagesOf(diagnostics, "UGG3004");
            Assert.Contains(Misplaced, messages[0], StringComparison.Ordinal);
            Assert.Contains(Misplaced, messages[1], StringComparison.Ordinal);
            Assert.Contains(NotNeeded, messages[2], StringComparison.Ordinal);
            Assert.Single(LinesOf(diagnostics, "UGG7001"));
            Assert.Equal(new[] { headers[2], headers[3] }, LinesOf(diagnostics, "UGGO7001"));
        }

        [Theory]
        [InlineData(CappedTouching, Misplaced, 1, 0)]
        [InlineData(SameTouching, Misplaced, 0, 0)]
        [InlineData(CappedApart, null, 0, 1)]
        [InlineData(SameApart, NotNeeded, 0, 1)]
        public async Task EachFormAloneIsJudgedAsync(string member, string? problem, int findings, int listings)
        {
            var source = InClass(member);
            var diagnostics = await RunAsync(source).ConfigureAwait(true);

            if (problem is null)
            {
                Assert.Empty(MessagesOf(diagnostics, "UGG3004"));
            }
            else
            {
                Assert.Contains(problem, Assert.Single(MessagesOf(diagnostics, "UGG3004")), StringComparison.Ordinal);
                Assert.Equal(HeaderLines(source), LinesOf(diagnostics, "UGG3004"));
            }

            Assert.Equal(findings, LinesOf(diagnostics, "UGG7001").Count);
            Assert.Equal(listings, LinesOf(diagnostics, "UGGO7001").Count);
        }

        [Theory]
        [InlineData(DocumentationMode.Parse)]
        [InlineData(DocumentationMode.None)]
        public async Task AnOverrideUnderADocumentationCommentCoversItsMemberAsync(DocumentationMode mode)
        {
            var source = InClass("""
                /// <summary>The value, cut.</summary>
                // UGG override: UGG7001
                // Why: the example needs a finding.
                public static int Covered(int value) => System.Math.Min(value, 64);

                /// <summary>The value, cut.</summary>
                public static int Open(int value) => System.Math.Min(value, 64);
                """);
            var parse = new CSharpParseOptions(LanguageVersion.Latest, mode);
            var tree = CSharpSyntaxTree.ParseText(source, parse, path: "/src/File0.cs", encoding: Encoding.UTF8, cancellationToken: TestContext.Current.CancellationToken);
            var compilation = AnalyzerHarness.CompileTrees(HarnessOptions.Default, new[] { tree });
            var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, HarnessOptions.Default, new UggAnalyzer()).ConfigureAwait(true);

            Assert.Empty(MessagesOf(diagnostics, "UGG3004"));
            Assert.Single(LinesOf(diagnostics, "UGG7001"));
        }

        [Fact]
        public async Task ABlockCommentDirectlyAboveLeavesTheHeaderFirstAsync()
        {
            var diagnostics = await RunAsync(InClass("""
                public static int Capped(int value)
                {
                    /* Large values are cut. */
                    // UGG override: UGG7001
                    // Why: the example needs a finding.
                    if (value > 64)
                        return 64;
                    return value;
                }
                """)).ConfigureAwait(true);

            Assert.Empty(MessagesOf(diagnostics, "UGG3004"));
            Assert.Empty(LinesOf(diagnostics, "UGG7001"));
        }

        [Fact]
        public async Task BothIdsOfAMisplacedHeaderAreReportedAsync()
        {
            var source = InClass("""
                public static int Same(int value)
                {
                    // The value as it is.
                    // UGG override: UGG3103, UGG7001
                    // Why: nothing here needs it.
                    return value;
                }
                """);
            var diagnostics = await RunAsync(source).ConfigureAwait(true);
            var messages = MessagesOf(diagnostics, "UGG3004");

            Assert.Equal(2, messages.Count);
            Assert.Single(messages, message => message.Contains("for UGG3103 " + Misplaced, StringComparison.Ordinal));
            Assert.Single(messages, message => message.Contains("for UGG7001 " + Misplaced, StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("// A note on the file.\n// UGG override: UGG7001\n// Why: nothing here needs it.\nusing System;\n\npublic class C\n{\n}\n")]
        [InlineData("public class C\n{\n    public void M()\n    {\n        // A note.\n        // UGG override: UGG7001\n    }\n}\n")]
        [InlineData("public class C\n{\n}\n\n// A note.\n// UGG override: UGG7001\n")]
        public async Task AMisplacedHeaderWithNoStatementOfItsOwnIsReportedAsync(string source)
        {
            var diagnostics = await RunAsync(source).ConfigureAwait(true);

            Assert.Contains(Misplaced, Assert.Single(MessagesOf(diagnostics, "UGG3004")), StringComparison.Ordinal);
            Assert.Equal(HeaderLines(source), LinesOf(diagnostics, "UGG3004"));
        }

        [Fact]
        public async Task TwoConstantsInARowAreEachReportedAsync()
        {
            var source = InClass("""
                // The rows of one page.
                // UGG override: UGG7001
                // Why: the layout fixes it.
                public const int Rows = 64;
                // The columns of one page.
                // UGG override: UGG7001
                // Why: the layout fixes it.
                public const int Columns = 16;
                """);
            var diagnostics = await RunAsync(source).ConfigureAwait(true);

            Assert.Equal(HeaderLines(source), LinesOf(diagnostics, "UGG3004"));
            Assert.Empty(LinesOf(diagnostics, "UGGO7001"));
        }

        // CC-2435: a comment line directly above the override, and a finding below it.
        private const string Source2435 =
            """"
            #nullable enable

            namespace CanonicalCase_2435
            {
                public static class Values
                {
                    // BEGIN_CITED
                    public static int Capped(int value)
                    {
                        // Large values are cut.
                        // UGG override: UGG7001
                        // Why: the example needs a finding.
                        if (value > 64)
                            return 64;
                        return value;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2435")]
        public Task CC2435Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2435", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.StaleOverride, Source2435);

        // CC-2436: a comment line directly above the override, and no finding below it.
        private const string Source2436 =
            """"
            #nullable enable

            namespace CanonicalCase_2436
            {
                public static class Values
                {
                    // BEGIN_CITED
                    public static int Same(int value)
                    {
                        // The value as it is.
                        // UGG override: UGG7001
                        // Why: nothing here needs it.
                        return value;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2436")]
        public Task CC2436Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2436", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.StaleOverride, Source2436);

        // CC-2437: twin of CC-2435 with a blank line above the override, which then covers the finding.
        private const string Source2437 =
            """"
            #nullable enable

            namespace CanonicalCase_2437
            {
                public static class Values
                {
                    // BEGIN_CITED
                    public static int Capped(int value)
                    {
                        // Large values are cut.

                        // UGG override: UGG7001
                        // Why: the example needs a finding.
                        if (value > 64)
                            return 64;
                        return value;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2437")]
        public Task CC2437Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2437", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2437);

        // CC-2438: twin of CC-2436 with a blank line above the override, which is then reported as not needed.
        private const string Source2438 =
            """"
            #nullable enable

            namespace CanonicalCase_2438
            {
                public static class Values
                {
                    // BEGIN_CITED
                    public static int Same(int value)
                    {
                        // The value as it is.

                        // UGG override: UGG7001
                        // Why: nothing here needs it.
                        return value;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2438")]
        public Task CC2438Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2438", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.StaleOverride, Source2438);

        // CC-2439: two constants in a row, each with a comment line above its override; the second is cited.
        private const string Source2439 =
            """"
            #nullable enable

            namespace CanonicalCase_2439
            {
                public static class Page
                {
                    // The rows of one page.
                    // UGG override: UGG7001
                    // Why: the layout fixes it.
                    public const int Rows = 64;
                    // BEGIN_CITED
                    // The columns of one page.
                    // UGG override: UGG7001
                    // Why: the layout fixes it.
                    public const int Columns = 16;
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2439")]
        public Task CC2439Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2439", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.StaleOverride, Source2439);
    }
}
