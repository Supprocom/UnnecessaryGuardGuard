using System.Linq;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class TestResolverTests
    {
        private const string Source = """
            using System;
            namespace Attributes { }
            public class FactAttribute : Attribute { }
            public sealed class TheoryAttribute : Attribute { }
            public sealed class TestCaseAttribute : Attribute { }
            public sealed class MarkerAttribute : Attribute { }
            public sealed class SkippableFactAttribute : FactAttribute { }

            namespace One.Tests
            {
                public class DeviceTests
                {
                    [Fact] public void Alpha() { }
                    [Theory] public void Beta(int x) { }
                    [Marker] public void NotATest() { }
                    public void AlsoNotATest() { }
                    [SkippableFact] public void Derived() { }

                    public class Inner
                    {
                        [Fact] public void Deep() { }
                    }
                }

                public class OtherTests
                {
                    [TestCase] public void Alpha() { }
                }
            }

            namespace Two.Tests
            {
                public class DeviceTests
                {
                    [Fact] public void Alpha() { }
                    [Fact] public void OnlyHere() { }
                }
            }
            """;

        private static System.Collections.Immutable.ImmutableArray<ResolvedTest> Tests() =>
            TestResolver.FindTests("Tests", AnalyzerHarness.Compile(HarnessOptions.Default, Source));

        [Fact]
        public void FindsOnlyMethodsWithATestAttribute()
        {
            var names = Tests().Select(t => t.ClassName + "." + t.MethodName).OrderBy(n => n, System.StringComparer.Ordinal).ToList();

            TestAssert.SameStrings(names, "One.Tests.DeviceTests+Inner.Deep", "One.Tests.DeviceTests.Alpha", "One.Tests.DeviceTests.Beta", "One.Tests.DeviceTests.Derived", "One.Tests.OtherTests.Alpha", "Two.Tests.DeviceTests.Alpha", "Two.Tests.DeviceTests.OnlyHere");
        }

        [Fact]
        public void AUniqueClassAndMethodResolvesToOneTest()
        {
            var resolution = TestResolver.Resolve("OtherTests.Alpha", Tests());

            Assert.True(resolution.Resolved);
            Assert.Equal("One.Tests.OtherTests", resolution.Test!.ClassName);
            Assert.Equal("Alpha", resolution.Test.MethodName);
        }

        [Fact]
        public void AFullyQualifiedNameResolvesAmongSeveralWithTheSameClassAndMethod()
        {
            var resolution = TestResolver.Resolve("Two.Tests.DeviceTests.Alpha", Tests());

            Assert.True(resolution.Resolved);
            Assert.Equal("Two.Tests.DeviceTests", resolution.Test!.ClassName);
        }

        [Fact]
        public void ANameThatMatchesSeveralMethodsIsReportedAsNamingNoTest()
        {
            var resolution = TestResolver.Resolve("DeviceTests.Alpha", Tests());

            Assert.False(resolution.Resolved);
            Assert.Equal("Proof names no test: DeviceTests.Alpha", resolution.Problem);
        }

        [Theory]
        [InlineData("DeviceTests.NotATest")]
        [InlineData("DeviceTests.AlsoNotATest")]
        [InlineData("Missing.Alpha")]
        [InlineData("Alpha")]
        [InlineData("vice Tests.Alpha")]
        public void ANameThatMatchesNoTestMethodIsReported(string name)
        {
            var resolution = TestResolver.Resolve(name, Tests());

            Assert.False(resolution.Resolved);
            Assert.Equal("Proof names no test: " + name, resolution.Problem);
        }

        [Fact]
        public void NestedClassesResolveWithPlusOrDot()
        {
            Assert.True(TestResolver.Resolve("DeviceTests.Inner.Deep", Tests()).Resolved);
            Assert.True(TestResolver.Resolve("DeviceTests+Inner.Deep", Tests()).Resolved);
        }

        [Fact]
        public void AnAttributeDerivedFromATestAttributeCounts()
        {
            Assert.True(TestResolver.Resolve("DeviceTests.Derived", Tests()).Resolved);
        }
    }
}
