using System;
using System.IO;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class ProofCacheTests
    {
        [Fact]
        public void ACacheRemembersRecordedKeysAndSerializesOneSortedLineEach()
        {
            var cache = ProofCache.Parse(string.Empty);
            cache.RecordPass("b+1");
            cache.RecordPass("a+2");
            cache.RecordPass("b+1");

            Assert.True(cache.IsProven("a+2"));
            Assert.False(cache.IsProven("c+3"));
            Assert.Equal("a+2\nb+1\n", cache.Serialize());
        }

        [Fact]
        public void ParsingReadsOneKeyPerLineAndIgnoresBlankLines()
        {
            var cache = ProofCache.Parse("a+2\r\n\r\nb+1\n");

            Assert.True(cache.IsProven("a+2"));
            Assert.True(cache.IsProven("b+1"));
        }

        [Fact]
        public void TheFileLivesUnderObjOfTheProject()
        {
            Assert.Equal(
                Path.Combine("proj", "obj", "UnnecessaryGuardGuard", "proofs.txt"),
                ProofCache.PathFor("proj"));
        }

        [Fact]
        public void SavingAndLoadingRoundTripsThroughTheProjectFolder()
        {
            var folder = Path.Combine(Path.GetTempPath(), "ugg-cache-test-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(folder);
                var cache = ProofCache.Load(folder);
                Assert.False(cache.IsProven("k"));
                cache.RecordPass("k");
                cache.Save(folder);

                Assert.True(ProofCache.Load(folder).IsProven("k"));
            }
            finally
            {
                Directory.Delete(folder, recursive: true);
            }
        }
    }
}
