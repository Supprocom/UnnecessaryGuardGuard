using System;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Baseline;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Baseline
{
    public sealed class BaselineEntryTests
    {
        [Fact]
        public void AnEntryRoundTripsThroughItsLine()
        {
            var entry = new BaselineEntry("src/A.cs", "A.Load", "refuse", "0123456789abcdef", 3);
            var line = entry.Format();
            Assert.Equal("src/A.cs\tA.Load\trefuse\t0123456789abcdef\t3", line);
            Assert.Equal(entry, BaselineEntry.Parse(line));
        }

        [Fact]
        public void ALineWithTheWrongShapeDoesNotParse()
        {
            Assert.Null(BaselineEntry.Parse("only\ttwo"));
            Assert.Null(BaselineEntry.Parse("a\tb\tc\td\tnot-a-number"));
        }

        [Fact]
        public void ThePathIsRelativeToTheBaselineDirectoryWithForwardSlashes()
        {
            Assert.Equal("src/A.cs", BaselineEntry.RelativePath("/repo/UnnecessaryGuardGuard.Baseline.txt", "/repo/src/A.cs"));
            Assert.Equal("src/A.cs", BaselineEntry.RelativePath("C:\\repo\\UnnecessaryGuardGuard.Baseline.txt", "C:\\repo\\src\\A.cs"));
        }

        [Fact]
        public void TheHashIgnoresWhitespace()
        {
            Assert.Equal(StableHash.OfCondition("x > 0 && y"), StableHash.OfCondition("x>0&&\n    y"), StringComparer.Ordinal);
            Assert.NotEqual(StableHash.OfCondition("x > 0"), StableHash.OfCondition("x > 1"), StringComparer.Ordinal);
            Assert.Equal(16, StableHash.OfCondition("x").Length);
        }
    }
}
