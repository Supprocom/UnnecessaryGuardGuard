namespace UnnecessaryGuardGuard.Tests.ProveEndToEnd
{
    /// <summary>The four framework and platform combinations of spec 10.4. Versions are the ones in the local NuGet cache, except MSTest.</summary>
    internal static class Frameworks
    {
        private const string XunitSource = """
            using System;
            using Xunit;

            namespace E2E;

            public class GateTests
            {
                [Fact]
                public void NeededReplacesNull() => Assert.Equal(0, Gate.Needed(null));

                [Fact]
                public void RedundantStillPasses() => Assert.Equal(1, Gate.Redundant("x"));
            }
            """;

        private const string NUnitSource = """
            using System;
            using NUnit.Framework;

            namespace E2E;

            [TestFixture]
            public class GateTests
            {
                [Test]
                public void NeededReplacesNull() => Assert.That(Gate.Needed(null), Is.EqualTo(0));

                [Test]
                public void RedundantStillPasses() => Assert.That(Gate.Redundant("x"), Is.EqualTo(1));
            }
            """;

        private const string MsTestSource = """
            using System;
            using Microsoft.VisualStudio.TestTools.UnitTesting;

            namespace E2E;

            [TestClass]
            public class GateTests
            {
                [TestMethod]
                public void NeededReplacesNull() => Assert.AreEqual(0, Gate.Needed(null));

                [TestMethod]
                public void RedundantStillPasses() => Assert.AreEqual(1, Gate.Redundant("x"));
            }
            """;

        public static FrameworkSpec XunitV3OnMicrosoftTestingPlatform { get; } = new(
            "xUnit v3 (Microsoft.Testing.Platform)",
            new[] { ("xunit.v3", "4.0.3"), ("Microsoft.NET.Test.Sdk", "18.7.0"), ("xunit.runner.visualstudio", "3.1.5") },
            XunitSource,
            MicrosoftTestingPlatform: true);

        /// <summary>What <c>dotnet new xunit3</c> writes: xunit.v3.mtp-v2 alone, the test runner in the test project's own global.json.</summary>
        public static FrameworkSpec XunitV3Template { get; } = new(
            "xUnit v3 (dotnet new xunit3)",
            new[] { ("xunit.v3.mtp-v2", "4.0.4") },
            XunitSource,
            MicrosoftTestingPlatform: true);

        public static FrameworkSpec XunitV2OnVsTest { get; } = new(
            "xUnit v2 (VSTest)",
            new[] { ("xunit", "2.9.3"), ("Microsoft.NET.Test.Sdk", "17.14.1"), ("xunit.runner.visualstudio", "3.1.5") },
            XunitSource,
            MicrosoftTestingPlatform: false);

        public static FrameworkSpec NUnitOnVsTest { get; } = new(
            "NUnit (VSTest)",
            new[] { ("NUnit", "4.3.2"), ("NUnit3TestAdapter", "4.6.0"), ("Microsoft.NET.Test.Sdk", "17.14.1") },
            NUnitSource,
            MicrosoftTestingPlatform: false);

        // Not in the local cache: restored from nuget.org.
        public static FrameworkSpec MsTestOnVsTest { get; } = new(
            "MSTest (VSTest)",
            new[] { ("MSTest.TestFramework", "3.9.3"), ("MSTest.TestAdapter", "3.9.3"), ("Microsoft.NET.Test.Sdk", "17.14.1") },
            MsTestSource,
            MicrosoftTestingPlatform: false);
    }
}
