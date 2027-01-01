using System;
using System.Collections.Generic;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    public sealed class CanonicalCaseFileTests
    {
        private const string Base = "//! MustFire LimitOrChoice\n// what it shows\n//!\nnamespace CanonicalCase_0001\n{\n    int a;\n    int b;\n}\n";

        private static readonly string[] TwoLines = { "first", "second" };

        private static readonly string[] TwoLibraries = { "d", "e" };

        private static CanonicalCaseFile Parse(string fileName, string text, params (string Name, string Text)[] others)
        {
            var files = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var (name, content) in others)
            {
                files.Add(name, content);
            }

            return CanonicalCaseFile.Parse(fileName, text, name => files.GetValueOrDefault(name));
        }

        private static CanonicalCaseFile Twin(string changes) =>
            Parse("CC-0002.twin", "//! MustNotFire NoLimit of CC-0001\n//!\n" + changes, ("CC-0001.cs", Base));

        [Fact]
        public void AFullCaseGivesItsHeaderDescriptionAndSource()
        {
            var file = Parse(
                "CC-0001.cs",
                "//! MustNotFireNeededGuard NoClass1Or2 externAlias isPackable roslynReferences eitherMarkedLine isExecutable Area=Race\n// first\n// second\n//!\n// a comment of the source\nclass C { }\n");

            Assert.Equal("CC-0001", file.Id, StringComparer.Ordinal);
            Assert.Equal(CanonicalCaseHarness.Verdict.MustNotFireNeededGuard, file.Verdict);
            Assert.Equal(CanonicalCaseHarness.Expectation.NoClass1Or2, file.Expectation);
            Assert.True(file is { ExternAlias: true, IsPackable: true, RoslynReferences: true, EitherMarkedLine: true, IsExecutable: true });
            Assert.Equal("Race", file.Area, StringComparer.Ordinal);
            Assert.Equal(TwoLines, file.Description, StringComparer.Ordinal);
            Assert.Equal("// a comment of the source\nclass C { }", file.Source, StringComparer.Ordinal);
        }

        [Fact]
        public void FurtherSourcesFollowInOrderAndKeepATrailingNewline()
        {
            var file = Parse(
                "CC-0001.cs",
                "//! MustFire LimitOrChoice\n//!\na\n\n//! referencingProject\nb\n//! referencedProject\nc\n//! library\nd\n//! library\ne\n");

            Assert.Equal("a\n", file.Source, StringComparer.Ordinal);
            Assert.Equal("b", file.ReferencingProject, StringComparer.Ordinal);
            Assert.Equal("c", file.ReferencedProject, StringComparer.Ordinal);
            Assert.Equal(TwoLibraries, file.Libraries, StringComparer.Ordinal);
        }

        [Fact]
        public void ATwinReplacesInsertsAndRemovesLines()
        {
            var twin = Twin("@ 1\n+// before\n@ 3\n-    int a;\n+    long a;\n@ 4\n-    int b;\n@ 6\n+// after\n");

            Assert.Equal("// before\nnamespace CanonicalCase_0002\n{\n    long a;\n}\n// after", twin.Source, StringComparer.Ordinal);
            Assert.Equal(CanonicalCaseHarness.Verdict.MustNotFire, twin.Verdict);
            Assert.Equal("0001", twin.BaseNumber, StringComparer.Ordinal);
        }

        [Fact]
        public void ATwinWithoutChangesIsItsBaseInItsOwnNamespace() =>
            Assert.Equal("namespace CanonicalCase_0002\n{\n    int a;\n    int b;\n}", Twin(string.Empty).Source, StringComparer.Ordinal);

        [Theory]
        [InlineData("//! MustFire\n//!\nx\n", "CC-0001.cs:1: the first line")]
        [InlineData("class C { }\n", "CC-0001.cs:1: the first line")]
        [InlineData("//! Must LimitOrChoice\n//!\nx\n", "CC-0001.cs:1: unknown verdict 'Must'")]
        [InlineData("//! MustFire 3\n//!\nx\n", "CC-0001.cs:1: unknown expectation '3'")]
        [InlineData("//! MustFire LimitOrChoice packable\n//!\nx\n", "CC-0001.cs:1: unknown option 'packable'")]
        [InlineData("//! MustFire LimitOrChoice of CC-0003\n//!\n", "CC-0001.cs:1: only a .twin file")]
        [InlineData("//! MustFire LimitOrChoice\n// text\n", "CC-0001.cs:2: the header does not end")]
        [InlineData("//! MustFire LimitOrChoice\nclass C { }\n", "CC-0001.cs:2: the header does not end")]
        [InlineData("//! MustFire LimitOrChoice\nclass C { }\n//!\n", "CC-0001.cs:2: a header line")]
        [InlineData("//! MustFire LimitOrChoice\n//!\nx\n//! other\ny\n", "CC-0001.cs:4: unknown or repeated section")]
        public void AFaultInAFullCaseNamesFileAndLine(string text, string message)
        {
            var fault = Assert.Throws<FormatException>(() => Parse("CC-0001.cs", text));

            Assert.StartsWith(message, fault.Message, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("@ 3\n-    int c;\n", "CC-0002.twin:4: the '-' line differs from line 3")]
        [InlineData("@ 3\n+x\n@ 1\n+y\n", "CC-0002.twin:5: changes are in ascending order")]
        [InlineData("@ 7\n+x\n", "CC-0002.twin:3: changes are in ascending order")]
        [InlineData("@ 3\n", "CC-0002.twin:3: a change has no")]
        [InlineData("@ three\n+x\n", "CC-0002.twin:3: expected '@ <line>'")]
        [InlineData("int c;\n", "CC-0002.twin:3: expected '@ <line>'")]
        public void AFaultInATwinNamesFileAndLine(string changes, string message)
        {
            var fault = Assert.Throws<FormatException>(() => Twin(changes));

            Assert.StartsWith(message, fault.Message, StringComparison.Ordinal);
        }

        [Fact]
        public void ATwinNeedsAFullCaseAsItsBase()
        {
            const string NamesOne = "//! MustFire LimitOrChoice of CC-0001\n//!\n";
            var further = Base + "//! library\nclass L { }\n";

            Assert.Contains("is missing", Assert.Throws<FormatException>(() => Parse("CC-0002.twin", NamesOne)).Message, StringComparison.Ordinal);
            Assert.Contains("is a twin", Assert.Throws<FormatException>(() => Parse("CC-0002.twin", NamesOne, ("CC-0001.twin", NamesOne))).Message, StringComparison.Ordinal);
            Assert.Contains("has further sources", Assert.Throws<FormatException>(() => Parse("CC-0002.twin", NamesOne, ("CC-0001.cs", further))).Message, StringComparison.Ordinal);
            Assert.Contains("a twin names its case", Assert.Throws<FormatException>(() => Parse("CC-0002.twin", "//! MustFire LimitOrChoice\n//!\n")).Message, StringComparison.Ordinal);
        }
    }
}
