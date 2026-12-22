using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A property nothing assigns holds its default, so a check that only a value written there could decide is dead; and the twins.</summary>
    public sealed class UnassignedPropertyTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        [Theory]
        [InlineData("private", "", true)]
        [InlineData("private", "r.Position = 5;", false)]
        [InlineData("private", "r.Position++;", false)]
        [InlineData("private", "r.Position += 2;", false)]
        [InlineData("private", "(r.Position, _) = (5, 0);", false)]
        [InlineData("private", "r = new R { Position = 3 };", false)]
        [InlineData("internal", "", false)]
        public async Task ANeverAssignedPropertyIsZero(string accessibility, string write, bool unneeded)
        {
            string source = "internal static class P { " + accessibility + " sealed class R { internal int Position { get; set; } } "
                + "internal static int Read() { var r = new R(); " + write + " if (r.Position > 0) { return r.Position; } return -1; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
