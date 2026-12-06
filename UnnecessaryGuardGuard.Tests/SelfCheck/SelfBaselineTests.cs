using System;
using System.IO;
using System.Linq;
using UnnecessaryGuardGuard.Analysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    /// <summary>
    /// The self-baseline is for development only. This test fails while any project of the repository still has a
    /// baseline file with entries; only the packing step runs it (--filter-trait "Lane=Packing").
    /// </summary>
    [Trait("Lane", "Packing")]
    [Trait("Slow", "true")]
    public sealed class SelfBaselineTests
    {
        [Fact]
        public void NoProjectOfTheRepositoryHasABaselineWithEntries()
        {
            var root = SelfCheckLaneTests.RepositoryRoot();
            var withEntries = Directory
                .GetFiles(root, BuildProperties.BaselineFileName, SearchOption.AllDirectories)
                .Select(path => Path.GetRelativePath(root, path))
                .Where(relative => !relative.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj" or ".git" or ".claude"))
                .Where(relative => File.ReadLines(Path.Combine(root, relative)).Any(line => line.Trim().Length > 0))
                .ToList();

            Assert.True(withEntries.Count == 0, "These baseline files still have entries: " + string.Join(", ", withEntries));
        }
    }
}
