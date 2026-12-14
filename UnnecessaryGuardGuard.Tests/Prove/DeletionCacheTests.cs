using System;
using System.Collections.Immutable;
using System.Linq;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class DeletionCacheTests
    {
        private static readonly int[] MalformedAt = { 1, 3, 5 };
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
        public void ASavedCacheReadsBackWithNoMalformedLine()
        {
            var cache = DeletionCache.Parse(string.Empty);
            cache.ReplaceAll(new[] { Entry(), Entry() with { Identity = "Lib/G.cs|G.N|skip|def|0" } });

            var again = DeletionCache.Parse(cache.Serialize());

            Assert.Empty(again.Malformed);
            Assert.NotNull(again.Find("Lib/G.cs|G.M|skip|abc|0"));
            Assert.NotNull(again.Find("Lib/G.cs|G.N|skip|def|0"));
        }

        [Fact]
        public void AMalformedLineIsACacheMissRecordedWithItsNumber()
        {
            var good = Entry().Identity + "\tm1\tTests|Ns.Gate|A|h1\n";
            var cache = DeletionCache.Parse("only one field\n" + good + "id\tm\n\n" + "id2\tm\tnot|four|parts\n", "/p/deletions.txt");

            Assert.Null(cache.Find("id"));
            Assert.Null(cache.Find("id2"));
            Assert.NotNull(cache.Find(Entry().Identity));
            Assert.Equal(MalformedAt, cache.Malformed.ToArray());
            Assert.Equal("/p/deletions.txt", cache.SourcePath);
        }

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
