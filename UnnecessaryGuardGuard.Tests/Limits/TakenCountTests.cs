using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    // Take(n).Count() compared with a constant loses nothing when every count of n or more gives the answer n does.
    public sealed class TakenCountTests
    {
        [Theory]
        [InlineData("items.Take(2).Count() > 1", false)]
        [InlineData("items.Take(2).Count() >= 2", false)]
        [InlineData("items.Take(2).Count() == 1", false)]
        [InlineData("items.Take(2).Count() != 1", false)]
        [InlineData("items.Take(2).Count() < 2", false)]
        [InlineData("items.Take(2).Count() <= 1", false)]
        [InlineData("1 < items.Take(2).Count()", false)]
        [InlineData("2 <= items.Take(2).Count()", false)]
        [InlineData("2 > items.Take(2).Count()", false)]
        [InlineData("1 >= items.Take(2).Count()", false)]
        [InlineData("items.Take(2).LongCount() > 1", false)]
        [InlineData("items.TakeLast(2).Count() > 1", false)]
        [InlineData("items.Take(2).Count() is > 1", false)]
        [InlineData("items.Take(2).Count() > 2", true)]
        [InlineData("items.Take(2).Count() >= 3", true)]
        [InlineData("items.Take(2).Count() == 2", true)]
        [InlineData("items.Take(2).Count() != 2", true)]
        [InlineData("items.Take(2).Count() <= 2", true)]
        [InlineData("items.Take(2).Count() < 3", true)]
        [InlineData("2 < items.Take(2).Count()", true)]
        [InlineData("items.Take(2).Count(item => item.Length > 0) > 1", true)]
        [InlineData("items.Take(2).Count().ToString().Length > 0", true)]
        public async Task ATakeIsABoundOnlyWhenTheAnswerCanDifferFromTheWholeCountsAsync(string expression, bool reported)
        {
            var source = """
                using System.Collections.Generic;
                using System.Linq;

                public static class Items
                {
                    public static object Ask(IEnumerable<string> items) =>
                """ + " " + expression + ";\n}\n";

            var found = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);

            Assert.Equal(reported, found.Any(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal) && d.Severity >= DiagnosticSeverity.Warning));
        }
    }
}
