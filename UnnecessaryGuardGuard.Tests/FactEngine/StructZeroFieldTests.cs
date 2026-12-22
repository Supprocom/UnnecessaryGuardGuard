using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A readonly struct whose size is 0 only when its count is: a size check before a loop over the count is unneeded, and the twins one detail away.</summary>
    public sealed class StructZeroFieldTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string Template = """
            using System;
            internal static class P {
                private readonly struct Page {
                    internal Page(nuint bytes, int first, int count) { Bytes = bytes; First = first; Count = count; }
                    internal readonly nuint Bytes;
                    internal readonly int First;
                    internal readonly int Count;
                }
                private static readonly Page[] Pages = new Page[16];
                internal static int Sink;
                internal static void Fill(int index, int slots, int size) {
                    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
                    nuint stride = checked((nuint)size);
                    Store(index, slots, stride);
                }
                private static void Store(int index, int slots, nuint stride) {
                    CREATE
                }
                internal static void Sweep() {
                    foreach (ref readonly Page page in Pages.AsSpan()) {
                        if (page.Bytes == 0) { continue; }
                        BODY
                        int end = page.First + page.Count;
                        for (int i = page.First; i < end; i++) { Sink = i; }
                    }
                }
                private static void Touch(Page[] pages) { }
            }
            """;

        private const string Created = "int count = slots; nuint bytes = checked(stride * (nuint)count); Pages[index] = new Page(bytes, index, count);";

        [Theory]
        [InlineData(Created, "", true)]
        [InlineData("Pages[index] = default;", "", true)]
        [InlineData("Pages[index] = new Page(0, index, slots);", "", false)]
        [InlineData("Pages[index] = new Page((nuint)slots, index, 1);", "", false)]
        [InlineData("int count = slots; nuint bytes = unchecked(stride * (nuint)count); Pages[index] = new Page(bytes, index, count);", "", false)]
        [InlineData("int count = slots; nuint bytes = checked((stride - 1) * (nuint)count); Pages[index] = new Page(bytes, index, count);", "", false)]
        [InlineData("int count = slots; nuint bytes = checked(stride * (nuint)count); count++; Pages[index] = new Page(bytes, index, count);", "", false)]
        [InlineData("int count = slots; nuint bytes = checked(stride * (nuint)count); Bump(); Pages[index] = new Page(bytes, index, count); void Bump() => count++;", "", false)]
        [InlineData("int count = slots; nuint bytes = checked(stride * (nuint)count); count++; Put(); void Put() => Pages[index] = new Page(bytes, index, count);", "", false)]
        [InlineData(Created, "(Pages[0], Sink) = (default, 0);", false)]
        [InlineData(Created, "Pages[0] = default;", false)]
        [InlineData(Created, "Touch(Pages);", false)]
        public async Task ASizeOfZeroHasTheCountZero(string create, string body, bool unneeded)
        {
            string source = Template.Replace("CREATE", create, StringComparison.Ordinal).Replace("BODY", body, StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        [Fact]
        public async Task ComparisonsWithOtherConstantsDoNotThrow()
        {
            const string Source = """
                internal static class P {
                    internal static int Read(string s, char c, double d) {
                        if (s == "abc") { return 1; }
                        if (c != 'x') { return 2; }
                        if (d == double.NaN) { return 3; }
                        return 0;
                    }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(Source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => string.Equals(d.Id, "AD0001", StringComparison.Ordinal));
        }
    }
}
