using System;
using System.Linq;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    public sealed class CanonicalCaseFileTests
    {
        private const string Shared =
            "//! CC-0001 MustFire LimitOrChoice\n// what it shows\n//! CC-0002 MustNotFire NoLimit\n//!\n"
            + "// BEGIN_CITED CC-0001 CC-0002\na // <- CC-0001 MUST-FIRE here\nb // <- CC-0002 MUST-NOT-FIRE here\n// END_CITED CC-0001 CC-0002";

        private static readonly string[] BothNumbers = { "0001", "0002" };

        private static readonly string[] TwoLibraries = { "d", "e" };

        private static CanonicalCaseFile Parse(string text) => CanonicalCaseFile.Parse("CC-0001.cs", text);

        [Fact]
        public void OneCaseGivesItsHeaderOptionsAndSource()
        {
            var file = Parse(
                "//! CC-0001 MustNotFireNeededGuard NoClass1Or2 externAlias isPackable roslynReferences eitherMarkedLine isExecutable scaffold ownUsings Area=Race\n// first\n//!\n// a comment of the source\nclass C { }\n");

            var one = Assert.Single(file.Cases);
            Assert.Equal("CC-0001", one.Id, StringComparer.Ordinal);
            Assert.Equal(CanonicalCaseHarness.Verdict.MustNotFireNeededGuard, one.Verdict);
            Assert.Equal(CanonicalCaseHarness.Expectation.NoClass1Or2, one.Expectation);
            Assert.True(file is { ExternAlias: true, IsPackable: true, RoslynReferences: true, EitherMarkedLine: true, IsExecutable: true, Scaffold: true, OwnUsings: true });
            Assert.Equal("Race", file.Area, StringComparer.Ordinal);
            Assert.Equal("// a comment of the source\nclass C { }", file.Source, StringComparer.Ordinal);
        }

        [Fact]
        public void FurtherSourcesFollowInOrderAndKeepATrailingNewline()
        {
            var file = Parse(
                "//! CC-0001 MustFire LimitOrChoice\n//!\na\n\n//! referencingProject\nb\n//! referencedProject\nc\n//! library\nd\n//! library\ne\n");

            Assert.Equal("a\n", file.Source, StringComparer.Ordinal);
            Assert.Equal("b", file.ReferencingProject, StringComparer.Ordinal);
            Assert.Equal("c", file.ReferencedProject, StringComparer.Ordinal);
            Assert.Equal(TwoLibraries, file.Libraries, StringComparer.Ordinal);
        }

        [Fact]
        public void EachCaseOfASharedFileSeesItsOwnMarks()
        {
            var file = Parse(Shared);

            Assert.Equal(BothNumbers, file.Cases.Select(static one => one.Number), StringComparer.Ordinal);
            Assert.Equal("// BEGIN_CITED\na // <- MUST-FIRE here\nb // <- here\n// END_CITED", file.SourceFor("0001"), StringComparer.Ordinal);
            Assert.Equal("// BEGIN_CITED\na // <- here\nb // <- MUST-NOT-FIRE here\n// END_CITED", file.SourceFor("0002"), StringComparer.Ordinal);
            Assert.Equal("// BEGIN_CITED\na // <- MUST-FIRE here\nb // <- MUST-NOT-FIRE here\n// END_CITED", file.SourceFor(null), StringComparer.Ordinal);
        }

        [Theory]
        [InlineData("class C { }\n//!\n", "CC-0001.cs:1: a header line is")]
        [InlineData("//! CC-0001 MustFire\n//!\nx\n", "CC-0001.cs:1: a header line is")]
        [InlineData("//! CC-0003 MustFire LimitOrChoice\n//!\nx\n", "CC-0001.cs:1: the first line is the header of CC-0001")]
        [InlineData("//! CC-0001 Must LimitOrChoice\n//!\nx\n", "CC-0001.cs:1: unknown verdict 'Must'")]
        [InlineData("//! CC-0001 MustFire 3\n//!\nx\n", "CC-0001.cs:1: unknown expectation '3'")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice packable\n//!\nx\n", "CC-0001.cs:1: unknown option 'packable'")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\n//! CC-0001 MustFire LimitOrChoice\n//!\nx\n", "CC-0001.cs:2: CC-0001 stands twice")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\n//! CC-0002 MustFire LimitOrChoice scaffold\n//!\nx\n", "CC-0001.cs:2: the cases of one file")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\n// text\n", "CC-0001.cs:2: the header does not end")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\nclass C { }\n//!\n", "CC-0001.cs:2: a header line starts")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\n//!\nx\n//! other\ny\n", "CC-0001.cs:4: unknown or repeated section")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\n//!\nx // <- CC-0009 MUST-FIRE here\n", "CC-0001.cs:3: a mark names CC-0009")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\n//! CC-0002 MustFire LimitOrChoice\n//!\nx // <- MUST-FIRE here\n", "CC-0001.cs:4: a mark of a shared file")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\n//! CC-0002 MustFire LimitOrChoice\n//!\nx // <- CC-2x MUST-FIRE here\n", "CC-0001.cs:4: a mark of a shared file")]
        [InlineData("//! CC-0001 MustFire LimitOrChoice\n//! CC-0002 MustFire LimitOrChoice\n//!\nx // <- CC-0001 MUST-FIRE here\n", "CC-0001.cs:2: CC-0002 shares its source")]
        public void AFaultNamesFileAndLine(string text, string message)
        {
            var fault = Assert.Throws<FormatException>(() => Parse(text));

            Assert.StartsWith(message, fault.Message, StringComparison.Ordinal);
        }
    }
}
