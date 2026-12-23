using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>The README's table of findings lists what the product can report, with the severities the product gives.</summary>
    public sealed class ReadmeFindingTableTests
    {
        private static readonly Regex Ids = new(@"UGG(?<first>\d{4})(-UGG(?<last>\d{4}))?", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(5));

        private static readonly Regex TargetsCode = new(@"<(?<severity>Error|Warning) Code=""(?<id>UGG\d{4})""", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(5));

        // What UGG reports by itself: the main analyzer's supported descriptors (a listed refuse and the listing analyzer's UGGO IDs are
        // not among them) and the build errors of the targets file.
        private static Dictionary<string, string> Reported()
        {
            var reported = new UggAnalyzer().SupportedDiagnostics
                .Select(descriptor => descriptor.Id)
                .Distinct(StringComparer.Ordinal)
                .ToDictionary(id => id, id => Shown(UggDescriptors.Find(id)!.DefaultSeverity), StringComparer.Ordinal);
            var targets = File.ReadAllText(Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "build", "UnnecessaryGuardGuard.targets"));
            foreach (Match code in TargetsCode.Matches(targets))
            {
                reported[code.Groups["id"].Value] = code.Groups["severity"].Value;
            }

            return reported;
        }

        private static string Shown(DiagnosticSeverity severity) => severity == DiagnosticSeverity.Info ? "Information" : severity.ToString();

        private static List<(string Id, string Severity)> Listed() =>
            PublicPages.Lines(PublicPages.Readme)
                .SkipWhile(line => !string.Equals(line, "## What UGG reports", StringComparison.Ordinal))
                .Skip(1)
                .TakeWhile(line => !line.StartsWith("## ", StringComparison.Ordinal))
                .Where(line => line.StartsWith("| UGG", StringComparison.Ordinal))
                .SelectMany(line =>
                {
                    var cells = line.Split('|', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                    return Ids.Matches(cells[0]).SelectMany(Expand).Select(id => (id, cells[^1]));
                })
                .ToList();

        private static IEnumerable<string> Expand(Match match)
        {
            var first = int.Parse(match.Groups["first"].Value, System.Globalization.CultureInfo.InvariantCulture);
            var last = match.Groups["last"].Success ? int.Parse(match.Groups["last"].Value, System.Globalization.CultureInfo.InvariantCulture) : first;
            return Enumerable.Range(first, last - first + 1).Select(number => "UGG" + number.ToString("0000", System.Globalization.CultureInfo.InvariantCulture));
        }

        [Fact]
        public void TheTableAndTheProductListTheSameFindingsWithTheirSeverities()
        {
            var expected = Reported().Select(pair => pair.Key + " " + pair.Value).Order(StringComparer.Ordinal);
            var shown = Listed().Select(row => row.Id + " " + row.Severity).Order(StringComparer.Ordinal);
            Assert.Equal(string.Join("\n", expected), string.Join("\n", shown));
        }

        [Theory]
        [InlineData("public static bool M(object? o) { if (o == null) return false; return true; }")]
        [InlineData("public static string? M(object? o) { if (o == null) return null; return \"a\"; }")]
        [InlineData("public static string? M(int i) => i switch { int.MaxValue => \"a\", _ => null };")]
        public async Task ARejectIsReportedByDefaultAsInformationAsync(string member) =>
            Assert.Contains(await FoundInAsync(member).ConfigureAwait(true), d => string.Equals(d.Id, "UGG3102", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info);

        // A fixed value in the exception's place records nothing of it, whatever the value and whether or not the catch is filtered.
        [Theory]
        [InlineData("string? M(string s)", "int.Parse(s).ToString()", "", "null", "UGG3102")]
        [InlineData("bool M(string s)", "int.Parse(s) > 0", "", "true", "UGG3103")]
        [InlineData("int M(string s)", "int.Parse(s)", " when (s.Length > 0)", "0", "UGG3103")]
        [InlineData("int[] M(string s)", "new[] { int.Parse(s) }", "", "[]", "UGG3103")]
        public async Task ACatchThatReturnsAFixedValueIsReportedAsAWarningAsync(string signature, string tried, string filter, string value, string id) =>
            Assert.Contains(
                await FoundInAsync("public static " + signature + " { try { return " + tried + "; } catch (System.FormatException)" + filter + " { return " + value + "; } }").ConfigureAwait(true),
                d => string.Equals(d.Id, id, StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);

        // One detail away: the exception is kept or passed on, so the catch records it.
        [Theory]
        [InlineData("{ Last = e; return null; }")]
        [InlineData("{ return e.Message; }")]
        public async Task ACatchThatKeepsTheExceptionIsNoWarningAsync(string handler) =>
            Assert.DoesNotContain(
                await FoundInAsync("public static object? Last; public static string? M(string s) { try { return int.Parse(s).ToString(); } catch (System.FormatException e) " + handler + " }").ConfigureAwait(true),
                d => d.Id.StartsWith("UGG31", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);

        [Fact]
        public async Task ACatchThatReturnsFalseIsReportedByDefaultAsASwallowWarningAsync() =>
            Assert.Contains(
                await FoundInAsync("public static bool M(string s) { try { _ = int.Parse(s); return true; } catch (System.FormatException) { return false; } }").ConfigureAwait(true),
                d => string.Equals(d.Id, "UGG3106", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Warning);

        private static async Task<System.Collections.Immutable.ImmutableArray<Diagnostic>> FoundInAsync(string member)
        {
            var source = "public static class C\n{\n    " + member + "\n}\n";
            return await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
        }
    }
}
