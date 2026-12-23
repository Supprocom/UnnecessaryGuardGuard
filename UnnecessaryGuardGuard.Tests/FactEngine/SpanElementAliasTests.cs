using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    public sealed class SpanElementAliasTests
    {
        [Theory]
        [InlineData("ref readonly int e = ref s[1]; System.Console.WriteLine(e);", true)]
        [InlineData("ref readonly System.ReadOnlySpan<int> other = ref s; System.Console.WriteLine(other.Length);", false)]
        public async Task ARefToAnElementOfAReadOnlySpanKeepsItsLengthAsync(string use, bool reported)
        {
            const string Template = """
                internal static class P {
                    private static readonly int[] Held = [1, 2, 3];
                    internal static void M() {
                        System.ReadOnlySpan<int> s = Held;
                        USE
                        if (s.Length != 3) { throw new System.InvalidOperationException("length"); }
                    }
                }
                """;
            string source = Template.Replace("USE", use, StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => d.Id is "UGG1001"));
        }
    }
}
