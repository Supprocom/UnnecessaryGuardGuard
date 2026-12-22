using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A field or auto-property nothing sets holds its default, so a check only another value could pass is dead; and the twins.</summary>
    public sealed class NeverSetMemberTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string Property = "internal int Position { get; set; }";

        private const string Field = "internal int Position;";

        [Theory]
        [InlineData("private", Property, "", true)]
        [InlineData("internal", Property, "", true)]
        [InlineData("private", Field, "", true)]
        [InlineData("public", Property, "", false)]
        [InlineData("public", Field, "", false)]
        [InlineData("private", Property, "r.Position = 5;", false)]
        [InlineData("private", Property, "r.Position++;", false)]
        [InlineData("private", Property, "r.Position += 2;", false)]
        [InlineData("private", Property, "(r.Position, _) = (5, 0);", false)]
        [InlineData("private", Property, "r = new R { Position = 3 };", false)]
        [InlineData("private", Field, "Set(out r.Position);", false)]
        [InlineData("private", Field, "Bump(ref r.Position);", false)]
        [InlineData("private", Field, "ref int alias = ref r.Position; alias = 5;", false)]
        public async Task ANeverSetMemberIsZero(string accessibility, string member, string write, bool unneeded)
        {
            string source = "public static class P { " + accessibility + " sealed class R { " + member + " } "
                + "private static void Set(out int v) => v = 5; private static void Bump(ref int v) => v++; "
                + "public static int Read() { var r = new R(); " + write + " if (r.Position > 0) { return r.Position; } return -1; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
