using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>A truth value an object starts with is a state, not a choice, when the code later gives the member another one.</summary>
    [Trait("Area", "Limits")]
    public sealed class ObjectStateChoiceTests
    {
        private const string Source = """
            using System;

            public sealed class NewFile : IDisposable
            {
                public bool IsTemporary { get; set; }

                public static NewFile Create() => new NewFile { IsTemporary = true };

                // later

                public void Dispose()
                {
                    if (IsTemporary)
                        Console.WriteLine("removed");
                }
            }
            """;

        [Theory]
        [InlineData("public void Keep() => IsTemporary = false;")]
        [InlineData("public void Keep(bool kept) => IsTemporary = !kept;")]
        [InlineData("public void Keep(bool[] both) => (IsTemporary, both[0]) = (false, true);")]
        public async Task AStateIsNotReportedAsync(string later) => Assert.False(await ReportsAsync(later).ConfigureAwait(true));

        [Theory]
        [InlineData("")]
        [InlineData("public void Again() => IsTemporary = true;")]
        [InlineData("public NewFile() { IsTemporary = false; }")]
        public async Task ASettingIsReportedAsync(string later) => Assert.True(await ReportsAsync(later).ConfigureAwait(true));

        private static async Task<bool> ReportsAsync(string later)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(Source.Replace("// later", later, StringComparison.Ordinal)).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
        }
    }
}
