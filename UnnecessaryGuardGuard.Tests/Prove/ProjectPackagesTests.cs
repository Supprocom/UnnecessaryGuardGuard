using System;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class ProjectPackagesTests
    {
        [Fact]
        public void ATestFrameworkPackageMakesATestProject()
        {
            var packages = ProjectPackages.Parse("""
                <Project Sdk="Microsoft.NET.Sdk">
                  <ItemGroup>
                    <PackageReference Include="xunit.v3" Version="1.0" />
                    <PackageReference Include="Other" Version="1.0" />
                  </ItemGroup>
                </Project>
                """);

            Assert.True(packages.IsTestProject);
            TestAssert.SameStrings(packages.PackageIds, "xunit.v3", "Other");
        }

        [Fact]
        public void TheIsTestProjectPropertyMakesATestProject()
        {
            var packages = ProjectPackages.Parse("<Project><PropertyGroup><IsTestProject>true</IsTestProject></PropertyGroup></Project>");

            Assert.True(packages.IsTestProject);
        }

        [Fact]
        public void AProductionProjectIsNotATestProject()
        {
            var packages = ProjectPackages.Parse("<Project><ItemGroup><PackageReference Include=\"Newtonsoft.Json\" Version=\"13.0.1\" /></ItemGroup></Project>");

            Assert.False(packages.IsTestProject);
        }

        [Theory]
        [InlineData("UnnecessaryGuardGuard", "UnnecessaryGuardGuard", true)]
        [InlineData("Core.Math", "Core.*", true)]
        [InlineData("Core.Math", "*.Math", true)]
        [InlineData("core.math", "Core.*", true)]
        [InlineData("CoreXMath", "Core.Math", false)]
        [InlineData("App", "Core.*", false)]
        public void ProjectGlobsOnlyKnowTheStar(string name, string glob, bool expected)
        {
            Assert.Equal(expected, ProveCommand.MatchesGlob(name, glob));
        }

        [Fact]
        public void AGlobWithManyStarsAgainstALongNameIsAnsweredWithoutATimeLimit()
        {
            var name = new string('a', 60000);

            Assert.False(ProveCommand.MatchesGlob(name, "*a*a*a*a*a*a*a*a*b"));
            Assert.True(ProveCommand.MatchesGlob(name, "*a*a*a*a*a*a*a*a*a"));
        }
    }
}
