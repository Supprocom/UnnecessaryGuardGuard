using System;
using System.Collections.Generic;
using System.IO;
using UnnecessaryGuardGuard.Cli;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.SelfCheck
{
    /// <summary>The ratchet's mechanism: new entry fails, a removed entry fails until it is deleted from the file, the same passes, a moved line passes.</summary>
    public sealed class SelfCheckBaselineTests
    {
        private static readonly string[] Baseline = { "UGG3103\ta.cs\tvar x = 1;", "UGG3103\ta.cs\tvar x = 1;", "UGG4002\tb.cs\ty = o.P;" };

        [Fact]
        public void IdenticalPasses() => Assert.Empty(SelfCheckBaseline.Compare(Baseline, Baseline));

        [Fact]
        public void ANewEntryFails()
        {
            var current = new List<string>(Baseline) { "UGG4003\tc.cs\tz = q!;" };
            var problems = SelfCheckBaseline.Compare(Baseline, current);
            Assert.Equal("new finding on UGG's own source: UGG4003\tc.cs\tz = q!;", Assert.Single(problems), StringComparer.Ordinal);
        }

        [Fact]
        public void ADuplicateBeyondTheBaselineFails()
        {
            var current = new List<string>(Baseline) { "UGG3103\ta.cs\tvar x = 1;" };
            Assert.Single(SelfCheckBaseline.Compare(Baseline, current));
        }

        [Fact]
        public void AnEntryThatNoLongerOccursFailsUntilItIsDeleted()
        {
            var current = new List<string> { Baseline[0], Baseline[2] };
            var problems = SelfCheckBaseline.Compare(Baseline, current);
            Assert.Equal("fixed - remove from SelfCheckBaseline.txt: UGG3103\ta.cs\tvar x = 1;", Assert.Single(problems), StringComparer.Ordinal);
            Assert.Empty(SelfCheckBaseline.Compare(current, current));
        }

        [Fact]
        public void ALineNumberShiftWithTheSameTextPasses()
        {
            var directory = Directory.CreateTempSubdirectory("ugg-baseline-");
            try
            {
                var file = Path.Combine(directory.FullName, "a.cs");
                File.WriteAllText(file, "class A\n{\n    int x = 1;\n}\n");
                var before = SelfCheckBaseline.EntryOf(new ReportFinding("P", "UGG3103", "warning", file, 3, "m"), directory.FullName);
                File.WriteAllText(file, "// new comment\n\nclass A\n{\n    int x = 1;\n}\n");
                var after = SelfCheckBaseline.EntryOf(new ReportFinding("P", "UGG3103", "warning", file, 5, "m"), directory.FullName);
                Assert.Equal("UGG3103\ta.cs\tint x = 1;", before);
                Assert.Empty(SelfCheckBaseline.Compare(new[] { before }, new[] { after }));
            }
            finally
            {
                directory.Delete(recursive: true);
            }
        }

        [Fact]
        public void InfosAreNotEntries()
        {
            var findings = new[] { new ReportFinding("P", "UGG3102", "note", string.Empty, 0, "m"), new ReportFinding("P", "UGG3103", "error", string.Empty, 0, "m") };
            Assert.Equal("UGG3103\t-\t", Assert.Single(SelfCheckBaseline.EntriesOf(findings, "/")), StringComparer.Ordinal);
        }
    }
}
