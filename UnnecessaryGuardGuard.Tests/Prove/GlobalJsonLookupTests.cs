using System;
using System.IO;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    /// <summary>The runner choice comes from the first global.json found walking up from the folder <c>dotnet test</c> runs in, as the SDK finds it.</summary>
    public sealed class GlobalJsonLookupTests : IDisposable
    {
        private const string Mtp = "{ \"test\": { \"runner\": \"Microsoft.Testing.Platform\" } }";
        private const string SdkOnly = "{ \"sdk\": { \"version\": \"10.0.100\" } }";
        private readonly string _root = Path.Combine(Path.GetTempPath(), "ugg-global-" + Guid.NewGuid().ToString("N"));

        public GlobalJsonLookupTests() => Directory.CreateDirectory(Path.Combine(_root, "solution", "Tests"));

        private string Solution => Path.Combine(_root, "solution");

        private string Tests => Path.Combine(_root, "solution", "Tests");

        [Fact]
        public void AGlobalJsonInTheTestProjectFolderIsFound()
        {
            File.WriteAllText(Path.Combine(Tests, "global.json"), Mtp);

            Assert.True(ProveCommand.GlobalJsonUsesMtp(Tests));
        }

        [Fact]
        public void AGlobalJsonInTheSolutionFolderIsFoundFromTheTestProjectFolder()
        {
            File.WriteAllText(Path.Combine(Solution, "global.json"), Mtp);

            Assert.True(ProveCommand.GlobalJsonUsesMtp(Tests));
        }

        [Fact]
        public void TheNearestGlobalJsonWinsEvenWhenItNamesNoRunner()
        {
            File.WriteAllText(Path.Combine(Solution, "global.json"), Mtp);
            File.WriteAllText(Path.Combine(Tests, "global.json"), SdkOnly);

            Assert.False(ProveCommand.GlobalJsonUsesMtp(Tests));
        }

        [Fact]
        public void AGlobalJsonAboveTheSolutionFolderIsFoundAsTheSdkFindsIt()
        {
            File.WriteAllText(Path.Combine(_root, "global.json"), Mtp);

            Assert.True(ProveCommand.GlobalJsonUsesMtp(Tests));
        }

        [Fact]
        public void TheCopyGetsTheGlobalJsonFromAboveTheSolutionFolderAndNothingWhenTheSolutionFolderHasItsOwn()
        {
            var copy = Path.Combine(_root, "copy");
            Directory.CreateDirectory(copy);
            File.WriteAllText(Path.Combine(_root, "global.json"), Mtp);

            SolutionCopy.CopyGoverningGlobalJson(Solution, copy);

            Assert.Equal(Mtp, File.ReadAllText(Path.Combine(copy, "global.json")));

            File.Delete(Path.Combine(copy, "global.json"));
            File.WriteAllText(Path.Combine(Solution, "global.json"), SdkOnly);

            SolutionCopy.CopyGoverningGlobalJson(Solution, copy);

            Assert.False(File.Exists(Path.Combine(copy, "global.json")));
        }

        [Fact]
        public void NoGlobalJsonMeansVsTest() => Assert.False(ProveCommand.GlobalJsonUsesMtp(Tests));

        public void Dispose() => Directory.Delete(_root, recursive: true);
    }
}
