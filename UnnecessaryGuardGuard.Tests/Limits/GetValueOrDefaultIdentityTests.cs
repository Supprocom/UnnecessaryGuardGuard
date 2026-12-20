using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>x.GetValueOrDefault() is x ?? 0 only for the method of System.Nullable&lt;T&gt;, identified by its symbol: a method of that name on another type is not.</summary>
    public sealed class GetValueOrDefaultIdentityTests
    {
        private static async Task<int> FindingsAsync(string body)
        {
            var source = "using System;\npublic readonly struct Own\n{\n    public int GetValueOrDefault() { return 7; }\n}\npublic static class C\n{\n" + body + "\n}\n";
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, new UggAnalyzer(), source).ConfigureAwait(true);
            return all.Count(d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task TheMethodOfNullableIsAFallbackAsync() =>
            Assert.Equal(1, await FindingsAsync("    public static int M(int? value1) { return value1.GetValueOrDefault(); }").ConfigureAwait(true));

        [Fact]
        public async Task AMethodOfThatNameOnAnotherTypeIsNotAsync() =>
            Assert.Equal(0, await FindingsAsync("    public static int M(Own value1) { return value1.GetValueOrDefault(); }").ConfigureAwait(true));

        [Fact]
        public async Task TheOverloadWithAnArgumentIsNotTheParameterlessOneAsync() =>
            Assert.Equal(0, await FindingsAsync("    public static int M(int? value1) { return value1.GetValueOrDefault(5); }").ConfigureAwait(true));
    }
}
