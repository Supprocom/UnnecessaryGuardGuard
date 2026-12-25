using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A property is its backing field only where its accessors add nothing, and a static read early holds its default.</summary>
    public sealed class BackingFieldTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        [Theory]
        [InlineData("internal int Position { get; } internal R() { Position = 0; }", true)]
        [InlineData("internal int Position { get => field; } internal R() { Position = 0; }", true)]
        [InlineData("internal int Position { get { var spare = 0; return field; } } internal R() { Position = 0; }", true)]
        [InlineData("internal int Position { get { field++; return field; } } internal R() { Position = 0; }", false)]
        [InlineData("internal int Position { get => System.Environment.TickCount + field; } internal R() { Position = 0; }", false)]
        [InlineData("internal int Position { get; init => field = System.Environment.TickCount + value; } internal R() { Position = 0; }", false)]
        public async Task APropertyIsItsFieldOnlyWhereItsAccessorsAddNothing(string members, bool unneeded)
        {
            string source = "internal static class P { private sealed class R { " + members + " } "
                + "public static int Read() { var r = new R(); if (r.Position > 0) { return r.Position; } return -1; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        [Theory]
        [InlineData("", true)]
        [InlineData("private static readonly int First = Read(); ", false)]
        public async Task AStaticReadonlyReadByAnEarlierInitializerMayHoldItsDefault(string earlier, bool unneeded)
        {
            string source = "internal static class P { " + earlier + "private static readonly int Limit = 5; "
                + "private static int Read() { if (Limit == 0) { return 1; } return 2; } public static int Get() => Read(); }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
