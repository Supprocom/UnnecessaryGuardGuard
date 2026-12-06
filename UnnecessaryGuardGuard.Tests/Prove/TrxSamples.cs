namespace UnnecessaryGuardGuard.Tests.Prove
{
    /// <summary>Hand-written TRX files in the schema the three frameworks produce (names and classes as each reports them).</summary>
    internal static class TrxSamples
    {
        /// <summary>xUnit: the display name has no arguments; each theory row is its own result with the same className and name.</summary>
        public const string Xunit = """
            <?xml version="1.0" encoding="utf-8"?>
            <TestRun id="r1" name="xunit" xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
              <Results>
                <UnitTestResult executionId="e1" testId="t1" testName="Ns.DeviceTests.Alpha" outcome="Passed" />
                <UnitTestResult executionId="e2" testId="t2" testName="Ns.DeviceTests.Rows(x: 1)" outcome="Passed" />
                <UnitTestResult executionId="e3" testId="t3" testName="Ns.DeviceTests.Rows(x: 2)" outcome="Failed" />
                <UnitTestResult executionId="e4" testId="t4" testName="Ns.DeviceTests.Skipped" outcome="NotExecuted" />
                <UnitTestResult executionId="e5" testId="t5" testName="Ns.DeviceTests+Inner.Deep" outcome="Passed" />
              </Results>
              <TestDefinitions>
                <UnitTest name="Ns.DeviceTests.Alpha" id="t1"><Execution id="e1" /><TestMethod className="Ns.DeviceTests" name="Alpha" /></UnitTest>
                <UnitTest name="Ns.DeviceTests.Rows(x: 1)" id="t2"><Execution id="e2" /><TestMethod className="Ns.DeviceTests" name="Rows" /></UnitTest>
                <UnitTest name="Ns.DeviceTests.Rows(x: 2)" id="t3"><Execution id="e3" /><TestMethod className="Ns.DeviceTests" name="Rows" /></UnitTest>
                <UnitTest name="Ns.DeviceTests.Skipped" id="t4"><Execution id="e4" /><TestMethod className="Ns.DeviceTests" name="Skipped" /></UnitTest>
                <UnitTest name="Ns.DeviceTests+Inner.Deep" id="t5"><Execution id="e5" /><TestMethod className="Ns.DeviceTests+Inner" name="Deep" /></UnitTest>
              </TestDefinitions>
            </TestRun>
            """;

        /// <summary>NUnit: the test name includes the arguments, the method name does not.</summary>
        public const string NUnit = """
            <?xml version="1.0" encoding="utf-8"?>
            <TestRun id="r2" name="nunit" xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
              <Results>
                <UnitTestResult executionId="e1" testId="t1" testName="Cases(1,2)" outcome="Passed" />
                <UnitTestResult executionId="e2" testId="t2" testName="Cases(3,4)" outcome="Passed" />
                <UnitTestResult executionId="e3" testId="t3" testName="Single" outcome="Failed" />
              </Results>
              <TestDefinitions>
                <UnitTest name="Cases(1,2)" id="t1"><Execution id="e1" /><TestMethod className="Ns.Sub.NunitTests" name="Cases" /></UnitTest>
                <UnitTest name="Cases(3,4)" id="t2"><Execution id="e2" /><TestMethod className="Ns.Sub.NunitTests" name="Cases" /></UnitTest>
                <UnitTest name="Single" id="t3"><Execution id="e3" /><TestMethod className="Ns.Sub.NunitTests" name="Single" /></UnitTest>
              </TestDefinitions>
            </TestRun>
            """;

        /// <summary>MSTest: the class name may carry the assembly after a comma.</summary>
        public const string MsTest = """
            <?xml version="1.0" encoding="utf-8"?>
            <TestRun id="r3" name="mstest" xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
              <Results>
                <UnitTestResult executionId="e1" testId="t1" testName="Passes" outcome="Passed" />
                <UnitTestResult executionId="e2" testId="t2" testName="Breaks" outcome="Failed" />
                <UnitTestResult executionId="e3" testId="t3" testName="Rows (0)" outcome="Passed" />
                <UnitTestResult executionId="e4" testId="t3" testName="Rows (1)" outcome="Passed" />
              </Results>
              <TestDefinitions>
                <UnitTest name="Passes" id="t1"><Execution id="e1" /><TestMethod className="Ns.MsTests, MyTests, Version=1.0.0.0, Culture=neutral" name="Passes" /></UnitTest>
                <UnitTest name="Breaks" id="t2"><Execution id="e2" /><TestMethod className="Ns.MsTests, MyTests, Version=1.0.0.0, Culture=neutral" name="Breaks" /></UnitTest>
                <UnitTest name="Rows" id="t3"><Execution id="e3" /><TestMethod className="Ns.MsTests, MyTests, Version=1.0.0.0, Culture=neutral" name="Rows" /></UnitTest>
              </TestDefinitions>
            </TestRun>
            """;
    }
}
