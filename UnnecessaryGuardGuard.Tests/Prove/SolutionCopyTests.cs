using System;
using System.IO;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class SolutionCopyTests
    {
        [Theory]
        [InlineData("src/A.cs", false)]
        [InlineData("bin/Release/A.dll", true)]
        [InlineData("src/obj/project.assets.json", true)]
        [InlineData(".git/config", true)]
        [InlineData("src/binary/A.cs", false)]
        [InlineData("bin", false)]
        [InlineData("A.cs", false)]
        [InlineData("src/bin", false)]
        [InlineData("obj/A.cs", true)]
        [InlineData("src/.git/hooks/pre-commit", true)]
        public void SkipsBinObjAndGitFolders(string relative, bool skipped)
        {
            Assert.Equal(skipped, SolutionCopy.IsSkipped(relative.Replace('/', Path.DirectorySeparatorChar)));
        }

        [Fact]
        public void CopiesSourcesToAFreshFolderAndLeavesTheOriginalAlone()
        {
            var source = Path.Combine(Path.GetTempPath(), "ugg-copy-src-" + Guid.NewGuid().ToString("N"));
            var destination = SolutionCopy.NewTemporaryFolder();
            try
            {
                Directory.CreateDirectory(Path.Combine(source, "App", "obj"));
                Directory.CreateDirectory(Path.Combine(source, "App", "bin"));
                File.WriteAllText(Path.Combine(source, "App", "A.cs"), "class A {}");
                File.WriteAllText(Path.Combine(source, "App", "obj", "x.txt"), "x");
                File.WriteAllText(Path.Combine(source, "App", "bin", "y.dll"), "y");
                File.WriteAllText(Path.Combine(source, "S.slnx"), "<Solution />");

                SolutionCopy.Copy(source, destination);
                File.WriteAllText(Path.Combine(destination, "App", "A.cs"), "class Changed {}");

                Assert.Equal("class A {}", File.ReadAllText(Path.Combine(source, "App", "A.cs")));
                Assert.True(File.Exists(Path.Combine(destination, "S.slnx")));
                Assert.False(File.Exists(Path.Combine(destination, "App", "obj", "x.txt")));
                Assert.False(File.Exists(Path.Combine(destination, "App", "bin", "y.dll")));
                TestAssert.Different(source, destination);
            }
            finally
            {
                Directory.Delete(source, recursive: true);
                Directory.Delete(destination, recursive: true);
            }
        }
    }
}
