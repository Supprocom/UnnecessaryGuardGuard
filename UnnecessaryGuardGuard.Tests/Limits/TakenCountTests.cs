using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    // A Take whose items are only asked what the whole would answer alike limits nothing; what a count is compared with is judged on
    // its own. Each row names the numbers reported, in the order written, and marks those inside a Take's argument.
    public sealed class TakenCountTests
    {
        [Theory]
        [InlineData("items.Take(2).Count() > 1", "1")]
        [InlineData("items.Take(2).Count() >= 2", "2")]
        [InlineData("items.Take(2).Count() == 1", "1")]
        [InlineData("items.Take(2).Count() != 1", "1")]
        [InlineData("items.Take(2).Count() < 2", "2")]
        [InlineData("items.Take(2).Count() <= 1", "1")]
        [InlineData("1 < items.Take(2).Count()", "1")]
        [InlineData("2 <= items.Take(2).Count()", "2")]
        [InlineData("2 > items.Take(2).Count()", "2")]
        [InlineData("1 >= items.Take(2).Count()", "1")]
        [InlineData("items.Take(2).LongCount() > 1", "1")]
        [InlineData("items.TakeLast(2).Count() > 1", "1")]
        [InlineData("items.Take(2).Count() is > 1", "1")]
        [InlineData("items.Take(atMost + 1).Count() > atMost", "")]
        [InlineData("items.Take(atMost + 1).Count() == atMost", "")]
        [InlineData("items.Count() > 1", "1")]
        [InlineData("items.Take(101).Count() > 100", "100")]
        [InlineData("items.Count() > 100", "100")]
        [InlineData("items.Take(3).Count() == 2", "2")]
        [InlineData("items.Count() == 2", "2")]
        [InlineData("items.Take(2).Count() > 2", "take 2,2")]
        [InlineData("items.Take(2).Count() == 2", "take 2,2")]
        [InlineData("items.Take(2).Count() > 5", "take 2,5")]
        [InlineData("items.Take(2).Count(item => item.Length > 0) > 1", "take 2,1")]
        [InlineData("items.Take(2).Count().ToString()", "take 2")]
        [InlineData("items.Take(2).ToList()", "take 2")]
        [InlineData("items.Take(2).ToList().Count > 1", "1")]
        [InlineData("items.Take(1).Any()", "")]
        [InlineData("items.TakeLast(1).Any()", "")]
        [InlineData("items.Take(1).First()", "")]
        [InlineData("items.Take(1).FirstOrDefault()", "")]
        [InlineData("items.Take(2).Single()", "")]
        [InlineData("items.Take(2).SingleOrDefault()", "")]
        [InlineData("items.Take(1).Any(item => item.Length > 0)", "take 1")]
        [InlineData("items.Take(5).First(item => item.Length > 0)", "take 5")]
        [InlineData("items.Take(1).SingleOrDefault()", "take 1")]
        [InlineData("items.TakeLast(3).First()", "take 3")]
        public async Task ATakesNumberIsALimitOnlyWhenItCanChangeTheAnswerAsync(string expression, string reported)
        {
            var found = await LimitsOfAsync("public static object Ask(IEnumerable<string> items, int atMost) => " + expression + ";").ConfigureAwait(true);

            Assert.Equal(reported, found);
        }

        [Theory]
        [InlineData("if (items.Take(101).Count() > 100) { throw new ArgumentException(nameof(items)); }", "")]
        [InlineData("if (items.Count() > 100) { throw new ArgumentException(nameof(items)); }", "")]
        [InlineData("if (items.Take(2).Count() > 1) { throw new ArgumentException(nameof(items)); }", "")]
        [InlineData("if (items.Count() > 1) { throw new ArgumentException(nameof(items)); }", "")]
        [InlineData("const int max = 100; if (items.Take(max + 1).Count() > max) { throw new ArgumentException(nameof(items)); }", "")]
        [InlineData("var count = items.Take(2).Count(); Console.WriteLine(count > 1);", "1")]
        [InlineData("var few = items.Take(2).ToList(); Console.WriteLine(few.Count > 1);", "1")]
        [InlineData("var few = items.Take(2).ToList(); if (few.Count > 1) { Console.WriteLine(few[0]); }", "take 2")]
        public async Task ARefusalAndAStoredCountAreJudgedAlikeAsync(string body, string reported)
        {
            var found = await LimitsOfAsync("public static void Ask(IEnumerable<string> items) { " + body + " }").ConfigureAwait(true);

            Assert.Equal(reported, found);
        }

        private static async Task<string> LimitsOfAsync(string member)
        {
            var source = "using System;\nusing System.Collections.Generic;\nusing System.Linq;\npublic static class Items\n{\n" + member + "\n}\n";
            var found = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return string.Join(
                ",",
                found.Where(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning)
                    .OrderBy(d => d.Location.SourceSpan.Start)
                    .Select(d => d.Location.IsInSource ? Named(source, d.Location.SourceSpan.Start, d.Location.SourceSpan.Length) : d.Id + " in no source"));
        }

        // The reported text, marked when it stands inside the argument of the source's Take.
        private static string Named(string source, int start, int length)
        {
            var take = source.IndexOf(".Take", StringComparison.Ordinal);
            var open = take >= 0 ? source.IndexOf('(', take) : take;
            var taken = open >= 0 && start > open && start < source.IndexOf(')', open);
            return string.Concat(taken ? "take " : string.Empty, source.AsSpan(start, length));
        }
    }
}
