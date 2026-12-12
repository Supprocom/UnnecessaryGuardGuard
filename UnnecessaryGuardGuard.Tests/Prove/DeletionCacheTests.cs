using System;
using System.Collections.Immutable;
using System.Linq;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class DeletionCacheTests
    {
        private static readonly RedTest First = new("Tests", "Ns.Gate", "A", "h1");
        private static readonly RedTest Second = new("Tests", "Ns.Gate", "B", "h2");

        private static DeletionEntry Entry(string methodHash = "m1") => new("Lib/G.cs|G.M|skip|abc|0", methodHash, ImmutableArray.Create(First, Second));

        [Fact]
        public void AnEntryRoundTripsThroughTheFileText()
        {
            var cache = DeletionCache.Parse(string.Empty);
            cache.ReplaceAll(new[] { Entry() });

            var again = DeletionCache.Parse(cache.Serialize());

            var entry = Assert.IsType<DeletionEntry>(again.Find("Lib/G.cs|G.M|skip|abc|0"));
            Assert.Equal("m1", entry.MethodHash);
            Assert.Equal(new[] { First, Second }, entry.Red.ToArray());
        }

        [Fact]
        public void ReplacingTheContentDropsEntriesThatAreNotGivenAgain()
        {
            var cache = DeletionCache.Parse(Entry().Identity + "\tm1\tTests|Ns.Gate|A|h1\n");
            cache.ReplaceAll(Array.Empty<DeletionEntry>());

            Assert.Null(cache.Find(Entry().Identity));
            Assert.Equal(string.Empty, cache.Serialize());
        }

        [Fact]
        public void MalformedLinesAreIgnored() =>
            Assert.Null(DeletionCache.Parse("only one field\nid\tm\n").Find("id"));

        [Fact]
        public void AnUnchangedBranchReRunsOnlyTheTestsThatWentRedWhoseMethodsAreUnchanged()
        {
            var selected = DeletionCache.SelectTests(Entry(), "m1", test => string.Equals(test.MethodName, "A", StringComparison.Ordinal) ? "h1" : "edited");

            Assert.Equal(new[] { First }, selected.ToArray());
        }

        [Fact]
        public void ANewBranchRunsEverything() =>
            Assert.True(DeletionCache.SelectTests(null, "m1", _ => "h1").IsEmpty);

        [Fact]
        public void AChangedContainingMethodRunsEverything() =>
            Assert.True(DeletionCache.SelectTests(Entry("m1"), "m2", test => test.Hash).IsEmpty);

        [Fact]
        public void WhenEveryRedTestWasEditedOrRemovedTheBranchRunsEverything() =>
            Assert.True(DeletionCache.SelectTests(Entry(), "m1", test => string.Equals(test.MethodName, "A", StringComparison.Ordinal) ? null : "edited").IsEmpty);
    }
}
