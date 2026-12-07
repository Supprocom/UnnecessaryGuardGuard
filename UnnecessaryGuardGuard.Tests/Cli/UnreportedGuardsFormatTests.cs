using System;
using System.Collections.Generic;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Guards;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    public sealed class UnreportedGuardsFormatTests
    {
        [Fact]
        public void TheRepositoryLineSumsTheProjectsAndEachProjectIsListedByName()
        {
            var counts = new Dictionary<string, UnreportedGuards>(StringComparer.Ordinal)
            {
                ["Zeta"] = new(1, 2, 3, 4),
                ["Alpha"] = new(10, 20, 30, 40),
            };

            var lines = ReportFormatter.FormatUnreported(counts);

            Assert.Equal(4, lines.Count);
            Assert.Contains("0.1.0 does not report yet", lines[0], StringComparison.Ordinal);
            Assert.Equal("  repository: ?? and ??= default (replace) 11, lazy init (replace) 44, ?. (skip) 22, LINQ Where (skip) 33; replace 55, skip 55, total 110", lines[1]);
            Assert.StartsWith("  Alpha:", lines[2], StringComparison.Ordinal);
            Assert.Equal("  Zeta: ?? and ??= default (replace) 1, lazy init (replace) 4, ?. (skip) 2, LINQ Where (skip) 3; replace 5, skip 5, total 10", lines[3]);
        }

        [Fact]
        public void NoProjectsGiveAZeroRepositoryLine()
        {
            var lines = ReportFormatter.FormatUnreported(new Dictionary<string, UnreportedGuards>(StringComparer.Ordinal));

            Assert.Equal(2, lines.Count);
            Assert.Contains("total 0", lines[1], StringComparison.Ordinal);
        }
    }
}
