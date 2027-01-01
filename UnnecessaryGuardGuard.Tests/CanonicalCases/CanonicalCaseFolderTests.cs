using System;
using System.IO;
using System.Linq;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    public sealed class CanonicalCaseFolderTests : IDisposable
    {
        private static readonly string[] BothInTheFirstClass = { "0016", "notes.txt" };

        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("ugg-cases-");

        private void Write(string name, string text) => File.WriteAllText(Path.Combine(_directory.FullName, name), text);

        public void Dispose() => _directory.Delete(recursive: true);

        [Fact]
        public void AnEmptyFolderGivesARowThatCannotBeRead()
        {
            var folder = new CanonicalCaseFolder(_directory.FullName);

            var row = Assert.Single(folder.Rows(3));

            Assert.Contains("there is no case file", Assert.Throws<FormatException>(() => folder.Read(row.Data)).Message, StringComparison.Ordinal);
        }

        [Fact]
        public void RowsAreSpreadByNumberAndNamedByTheCase()
        {
            Write("CC-0017.cs", "//! MustFire LimitOrChoice Area=Race\n//!\nclass C { }\n");
            Write("CC-0002.cs", "//! MustFire LimitOrChoice\n//!\nclass C { }\n");
            var folder = new CanonicalCaseFolder(_directory.FullName);

            var row = Assert.Single(folder.Rows(1));

            Assert.Equal("CC-0017", row.TestDisplayName, StringComparer.Ordinal);
            Assert.Equal("0017", row.Data, StringComparer.Ordinal);
            Assert.Contains("Race", row.Traits!["Area"], StringComparer.Ordinal);
        }

        [Fact]
        public void TwoFilesForOneNumberAndAStrangeFileAreRowsThatCannotBeRead()
        {
            Write("CC-0016.cs", "//! MustFire LimitOrChoice\n//!\nclass C { }\n");
            Write("CC-0016.twin", "//! MustFire LimitOrChoice of CC-0016\n//!\n");
            Write("notes.txt", "x\n");
            var folder = new CanonicalCaseFolder(_directory.FullName);

            var numbers = folder.Rows(0).Select(row => row.Data).ToList();

            Assert.Equal(BothInTheFirstClass, numbers, StringComparer.Ordinal);
            Assert.Contains("two files for one number", Assert.Throws<FormatException>(() => folder.Read("0016")).Message, StringComparison.Ordinal);
            Assert.StartsWith("notes.txt:1: not a case file", Assert.Throws<FormatException>(() => folder.Read("notes.txt")).Message, StringComparison.Ordinal);
        }
    }
}
