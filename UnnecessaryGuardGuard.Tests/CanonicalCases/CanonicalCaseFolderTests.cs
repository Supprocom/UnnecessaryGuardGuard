using System;
using System.IO;
using System.Linq;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    public sealed class CanonicalCaseFolderTests : IDisposable
    {
        private static readonly string[] AllInTheFirstClass = { "0016", "0032", "notes.txt" };

        private static readonly string[] SharedNumbers = { "0017", "0018" };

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
        public void RowsAreSpreadByTheFilesNumberAndNamedByTheCase()
        {
            Write("CC-0017.cs", "//! CC-0017 MustFire LimitOrChoice Area=Race\n//! CC-0018 MustFire LimitOrChoice Area=Race\n//!\na // <- CC-0017 CC-0018 MUST-FIRE here\n");
            Write("CC-0002.cs", "//! CC-0002 MustFire LimitOrChoice\n//!\nclass C { }\n");
            Write("Usings.cs", "global using System;\n");
            var folder = new CanonicalCaseFolder(_directory.FullName);

            var rows = folder.Rows(1).ToList();

            Assert.Equal(SharedNumbers, rows.Select(static row => row.Data), StringComparer.Ordinal);
            Assert.Equal("CC-0018", rows[^1].TestDisplayName, StringComparer.Ordinal);
            Assert.Contains("Race", rows[^1].Traits!["Area"], StringComparer.Ordinal);
            Assert.Equal("using System;\na // <- MUST-FIRE here", Assert.Single(folder.SourcesOf("0018")), StringComparer.Ordinal);
        }

        [Fact]
        public void ANumberInTwoFilesAndAStrangeFileAreRowsThatCannotBeRead()
        {
            Write("CC-0016.cs", "//! CC-0016 MustFire LimitOrChoice\n//!\nclass C { }\n");
            Write("CC-0032.cs", "//! CC-0032 MustFire LimitOrChoice\n//! CC-0016 MustFire LimitOrChoice\n//!\na // <- CC-0016 CC-0032 MUST-FIRE here\n");
            Write("notes.txt", "x\n");
            var folder = new CanonicalCaseFolder(_directory.FullName);

            var numbers = folder.Rows(0).Select(static row => row.Data).ToList();

            Assert.Equal(AllInTheFirstClass, numbers, StringComparer.Ordinal);
            Assert.StartsWith("CC-0032.cs:2: CC-0016 stands in two files", Assert.Throws<FormatException>(() => folder.Read("0016")).Message, StringComparison.Ordinal);
            Assert.StartsWith("notes.txt:1: not a case file", Assert.Throws<FormatException>(() => folder.Read("notes.txt")).Message, StringComparison.Ordinal);
        }
    }
}
