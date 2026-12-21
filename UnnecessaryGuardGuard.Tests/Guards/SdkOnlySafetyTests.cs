using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Typing;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Row 34 of the merge report (Overwatch verdict 34): a claim of safety (an enumeration that never throws, a property read that runs no code) is made only
    /// for a type of an assembly that ships with the SDK. Every other library is opaque: UGG cannot read what its code does.
    /// </summary>
    public sealed class SdkOnlySafetyTests
    {
        private const string Library = """
            namespace ThirdParty
            {
                public sealed class Bag : System.Collections.Generic.IEnumerable<int>
                {
                    public int Size => 0;
                    public System.Collections.Generic.IEnumerator<int> GetEnumerator() => throw new System.InvalidOperationException();
                    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
                }
            }
            """;

        private static HarnessOptions WithLibrary => new() { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Bags", Library) } };

        private static async Task<string> IdsAsync(string members, HarnessOptions options) =>
            string.Join(",", (await AnalyzerHarness.RunAsync(options, null, Wrap(members)).ConfigureAwait(true)).Select(d => d.Id).OrderBy(id => id, StringComparer.Ordinal));

        private const string ForeachGuard = """
            public void M(int max, {0} items)
            {{
                if (max <= 0) return;
                foreach (var item in items)
                {{
                    if (max <= 0) throw new InvalidOperationException();
                }}
            }}
            """;

        [Fact]
        public async Task ASdkSequenceIsKnownNotToThrowAsync() =>
            Assert.Contains("UGG2001", await IdsAsync(string.Format(System.Globalization.CultureInfo.InvariantCulture, ForeachGuard, "List<int>"), HarnessOptions.Default).ConfigureAwait(true), StringComparison.Ordinal);

        [Fact]
        public async Task ASequenceOfAnotherLibraryIsNotKnownNotToThrowAsync() =>
            Assert.DoesNotContain("UGG2001", await IdsAsync(string.Format(System.Globalization.CultureInfo.InvariantCulture, ForeachGuard, "ThirdParty.Bag"), WithLibrary).ConfigureAwait(true), StringComparison.Ordinal);

        private const string PropertyGuard = """
            private int _limit = 1;
            public void M({0} source)
            {{
                if (_limit <= 0) throw new InvalidOperationException();
                var size = source.Size;
                if (_limit <= 0) throw new InvalidOperationException();
            }}
            """;

        [Fact]
        public async Task APropertyOfAnotherLibraryMayRunCodeAndKeepsTheFactsFromHoldingAsync()
        {
            string ids = await IdsAsync(string.Format(System.Globalization.CultureInfo.InvariantCulture, PropertyGuard, "ThirdParty.Bag"), WithLibrary).ConfigureAwait(true);
            Assert.Equal("", ids);
        }

        [Fact]
        public async Task APropertyOfASdkTypeRunsNoCodeAndTheFactsHoldAsync()
        {
            string ids = await IdsAsync(string.Format(System.Globalization.CultureInfo.InvariantCulture, PropertyGuard.Replace("source.Size", "source.Count", StringComparison.Ordinal), "List<int>"), HarnessOptions.Default).ConfigureAwait(true);
            Assert.Equal("", ids);
        }
    }
}
