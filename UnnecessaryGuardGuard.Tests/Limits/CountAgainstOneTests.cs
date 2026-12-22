using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>"x &lt; 1" on a count or a length is a test against zero, and the finding says how to write it that way.</summary>
    public sealed class CountAgainstOneTests
    {
        private const string Note = "is never negative";

        [Theory]
        [InlineData("public static void M(int[] a) { if (a.Length < 1) throw new ArgumentException(\"e\"); }", "a.Length <= 0")]
        [InlineData("public static void M(string s) { if (1 > s.Length) throw new ArgumentException(\"e\"); }", "s.Length <= 0")]
        [InlineData("public static void M(System.Collections.Generic.List<int> a) { if (a.Count >= 1) Console.WriteLine(a); }", "a.Count > 0")]
        [InlineData("private static int Moves(int[] a) => a.Length;\npublic static void M(int[] a) { if (Moves(a) < 1) throw new ArgumentException(\"e\"); }", "Moves(a) <= 0")]
        [InlineData("public static void M(int[] a) { var n = a.Length; if (n < 1) throw new ArgumentException(\"e\"); }", "n <= 0")]
        [InlineData("public static void M(uint x) { if (x < 1) throw new ArgumentException(\"e\"); }", "x <= 0")]
        public async Task ATestOfACountAgainstOneNamesTheZeroFormAsync(string members, string zeroForm)
        {
            var message = await MessageAsync(members).ConfigureAwait(true);
            Assert.Contains("can also be written `" + zeroForm + "`, with zero.", message, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("public static void M(int x) { if (x < 1) throw new ArgumentException(\"e\"); }")]
        [InlineData("public static void M(int[] a) { if (a.Length < 2) throw new ArgumentException(\"e\"); }")]
        [InlineData("public static void M(int[] a) { if (a.Length <= 1) throw new ArgumentException(\"e\"); }")]
        [InlineData("public static void M(int[] a, int k) { var n = a.Length; n -= k; if (n < 1) throw new ArgumentException(\"e\"); }")]
        [InlineData("private static int Balance(int k) => k;\npublic static void M(int k) { if (Balance(k) < 1) throw new ArgumentException(\"e\"); }")]
        public async Task OtherTestsKeepTheirMessageAsync(string members)
        {
            var message = await MessageAsync(members).ConfigureAwait(true);
            Assert.DoesNotContain(Note, message, StringComparison.Ordinal);
        }

        private static async Task<string> MessageAsync(string members)
        {
            var all = await RunAsync(members).ConfigureAwait(true);
            return Assert.Single(all, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
        }
    }
}
