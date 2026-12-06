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
                public void NeededRefusesNull() => Assert.Throws<ArgumentNullException>(() => Gate.Needed(null));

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
                public void NeededRefusesNull() => Assert.Throws<ArgumentNullException>(() => Gate.Needed(null));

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
                public void NeededRefusesNull()
                {
                    try
                    {
                        Gate.Needed(null);
                    }
                    catch (ArgumentNullException)
                    {
                        return;
                    }

                    Assert.Fail("no ArgumentNullException");
                }

                [TestMethod]
                public void RedundantStillPasses() => Assert.AreEqual(1, Gate.Redundant("x"));
            }
            """;

        public static FrameworkSpec XunitV3OnMicrosoftTestingPlatform { get; } = new(
            "xUnit v3 (Microsoft.Testing.Platform)",
            new[] { ("xunit.v3", "4.0.3"), ("Microsoft.NET.Test.Sdk", "18.7.0"), ("xunit.runner.visualstudio", "3.1.5") },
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
