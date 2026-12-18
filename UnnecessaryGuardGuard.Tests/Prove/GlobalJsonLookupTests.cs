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

            Assert.True(ProveCommand.GlobalJsonUsesMtp(Tests, Solution));
        }

        [Fact]
        public void AGlobalJsonInTheSolutionFolderIsFoundFromTheTestProjectFolder()
        {
            File.WriteAllText(Path.Combine(Solution, "global.json"), Mtp);

            Assert.True(ProveCommand.GlobalJsonUsesMtp(Tests, Solution));
        }

        [Fact]
        public void TheNearestGlobalJsonWinsEvenWhenItNamesNoRunner()
        {
            File.WriteAllText(Path.Combine(Solution, "global.json"), Mtp);
            File.WriteAllText(Path.Combine(Tests, "global.json"), SdkOnly);

            Assert.False(ProveCommand.GlobalJsonUsesMtp(Tests, Solution));
        }

        [Fact]
        public void AGlobalJsonAboveTheSolutionFolderIsNotSeenBecauseTheCopyDoesNotHaveIt()
        {
            File.WriteAllText(Path.Combine(_root, "global.json"), Mtp);

            Assert.False(ProveCommand.GlobalJsonUsesMtp(Tests, Solution));
        }

        [Fact]
        public void NoGlobalJsonMeansVsTest() => Assert.False(ProveCommand.GlobalJsonUsesMtp(Tests, Solution));

        public void Dispose() => Directory.Delete(_root, recursive: true);
    }
}
