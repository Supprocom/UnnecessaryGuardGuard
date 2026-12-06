using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class TrxTests
    {
        [Fact]
        public void XunitRowsJoinToTheirClassAndMethod()
        {
            var rows = TrxParser.Parse(TrxSamples.Xunit);

            Assert.Equal(5, rows.Length);
            Assert.Contains(new TrxRow("Ns.DeviceTests", "Rows", "Failed"), rows);
            Assert.Contains(new TrxRow("Ns.DeviceTests+Inner", "Deep", "Passed"), rows);
        }

        [Fact]
        public void XunitVerdicts()
        {
            var rows = TrxParser.Parse(TrxSamples.Xunit);

            Assert.Equal(TestVerdict.Pass, TrxVerdict.Judge(rows, "Ns.DeviceTests", "Alpha"));
            Assert.Equal(TestVerdict.Fail, TrxVerdict.Judge(rows, "Ns.DeviceTests", "Rows"));
            Assert.Equal(TestVerdict.DidNotRun, TrxVerdict.Judge(rows, "Ns.DeviceTests", "Skipped"));
            Assert.Equal(TestVerdict.DidNotRun, TrxVerdict.Judge(rows, "Ns.DeviceTests", "Missing"));
            Assert.Equal(TestVerdict.Pass, TrxVerdict.Judge(rows, "Ns.DeviceTests+Inner", "Deep"));
        }

        [Fact]
        public void NestedClassMatchesWithPlusOrDot()
        {
            var rows = TrxParser.Parse(TrxSamples.Xunit);

            Assert.Equal(TestVerdict.Pass, TrxVerdict.Judge(rows, "Ns.DeviceTests.Inner", "Deep"));
        }

        [Fact]
        public void AnotherClassWithTheSameMethodNameIsNotCounted()
        {
            var rows = TrxParser.Parse(TrxSamples.Xunit);

            Assert.Equal(TestVerdict.DidNotRun, TrxVerdict.Judge(rows, "Ns.OtherTests", "Alpha"));
        }

        [Fact]
        public void NUnitCasesAreAllRowsOfTheMethodDespiteArgumentsInTheirNames()
        {
            var rows = TrxParser.Parse(TrxSamples.NUnit);

            Assert.Equal(3, rows.Length);
            Assert.Equal(TestVerdict.Pass, TrxVerdict.Judge(rows, "Ns.Sub.NunitTests", "Cases"));
            Assert.Equal(TestVerdict.Fail, TrxVerdict.Judge(rows, "Ns.Sub.NunitTests", "Single"));
        }

        [Fact]
        public void MsTestClassNameWithAssemblySuffixStillMatches()
        {
            var rows = TrxParser.Parse(TrxSamples.MsTest);

            Assert.Equal(TestVerdict.Pass, TrxVerdict.Judge(rows, "Ns.MsTests", "Passes"));
            Assert.Equal(TestVerdict.Fail, TrxVerdict.Judge(rows, "Ns.MsTests", "Breaks"));
            Assert.Equal(TestVerdict.Pass, TrxVerdict.Judge(rows, "Ns.MsTests", "Rows"));
        }

        [Fact]
        public void ATestWithAFailedRowAmongPassedRowsFails()
        {
            var rows = TrxParser.Parse(TrxSamples.Xunit);

            Assert.Equal(TestVerdict.Fail, TrxVerdict.Judge(rows, "Ns.DeviceTests", "Rows"));
        }

        [Fact]
        public void ResultsWithoutADefinitionAreIgnored()
        {
            var trx = """
                <TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
                  <Results><UnitTestResult testId="ghost" outcome="Passed" /></Results>
                  <TestDefinitions />
                </TestRun>
                """;

            Assert.Empty(TrxParser.Parse(trx));
        }
    }
}
