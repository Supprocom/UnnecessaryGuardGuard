using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    // A Take whose items are only asked what the whole would answer alike limits nothing, and neither does a count compared to tell
    // none, one and several apart. Each row names the numbers that are reported, in the order they are written.
    public sealed class TakenCountTests
    {
        [Theory]
        [InlineData("items.Take(2).Count() > 1", "")]
        [InlineData("items.Take(2).Count() >= 2", "")]
        [InlineData("items.Take(2).Count() == 1", "")]
        [InlineData("items.Take(2).Count() != 1", "")]
        [InlineData("items.Take(2).Count() < 2", "")]
        [InlineData("items.Take(2).Count() <= 1", "")]
        [InlineData("1 < items.Take(2).Count()", "")]
        [InlineData("2 <= items.Take(2).Count()", "")]
        [InlineData("2 > items.Take(2).Count()", "")]
        [InlineData("1 >= items.Take(2).Count()", "")]
        [InlineData("items.Take(2).LongCount() > 1", "")]
        [InlineData("items.TakeLast(2).Count() > 1", "")]
        [InlineData("items.Take(2).Count() is > 1", "")]
        [InlineData("items.Count() > 1", "")]
        [InlineData("items.Take(101).Count() > 100", "100")]
        [InlineData("items.Count() > 100", "100")]
        [InlineData("items.Take(3).Count() > 2", "2")]
        [InlineData("items.Count() > 2", "2")]
        [InlineData("items.Count() == 2", "2")]
        [InlineData("items.Take(2).Count() > 2", "2,2")]
        [InlineData("items.Take(2).Count() == 2", "2,2")]
        [InlineData("items.Take(2).Count(item => item.Length > 0) > 1", "2")]
        [InlineData("items.Take(2).Count().ToString()", "2")]
        [InlineData("items.Take(2).ToList()", "2")]
        [InlineData("items.Take(2).ToList().Count > 1", "")]
        [InlineData("items.Take(1).Any()", "")]
        [InlineData("items.TakeLast(1).Any()", "")]
        [InlineData("items.Take(1).First()", "")]
        [InlineData("items.Take(1).FirstOrDefault()", "")]
        [InlineData("items.Take(2).Single()", "")]
        [InlineData("items.Take(2).SingleOrDefault()", "")]
        [InlineData("items.Take(1).Any(item => item.Length > 0)", "1")]
        [InlineData("items.Take(5).First(item => item.Length > 0)", "5")]
        [InlineData("items.Take(1).SingleOrDefault()", "1")]
        [InlineData("items.TakeLast(3).First()", "3")]
        public async Task OnlyANumberThatCanChangeTheAnswerIsALimitAsync(string expression, string reported)
        {
            var found = await LimitsOfAsync("public static object Ask(IEnumerable<string> items) => " + expression + ";").ConfigureAwait(true);

            Assert.Equal(reported, found);
        }

        [Theory]
        [InlineData("if (items.Take(101).Count() > 100) { throw new ArgumentException(nameof(items)); }", "100")]
        [InlineData("if (items.Count() > 100) { throw new ArgumentException(nameof(items)); }", "100")]
        [InlineData("if (items.Count() > 1) { throw new ArgumentException(nameof(items)); }", "1")]
        [InlineData("var count = items.Take(2).Count(); Console.WriteLine(count > 1);", "")]
        [InlineData("var few = items.Take(2).ToList(); Console.WriteLine(few.Count > 1);", "")]
        [InlineData("var few = items.Take(2).ToList(); if (few.Count > 1) { Console.WriteLine(few[0]); }", "2")]
        public async Task ARefusalKeepsItsNumberAndAStoredCountIsFollowedAsync(string body, string reported)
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
                    .Select(d => d.Location.SourceTree!.ToString().Substring(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length)));
        }
    }
}
