using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>
    /// The owner's case (13 Dec 12:37:59Z), on the packed package: the same project folder and the same files built twice, UGG on in one build and off in the
    /// other, the only difference being an environment variable. The switch's name is a DRAFT until the owner approves it.
    /// </summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class OffSwitchEndToEndTests
    {
        private const string Switch = "UnnecessaryGuardGuardDisabled";

        private const string Source = "using System;\npublic sealed class Order { }\npublic static class Orders\n{\n    public static void Run() => Submit(new Order());\n\n    private static void Submit(Order order)\n    {\n        ArgumentNullException.ThrowIfNull(order);\n    }\n\n    public static decimal Fee(decimal? rate) => rate ?? 0m;\n}\n";

        private static readonly IReadOnlyDictionary<string, string> On = new Dictionary<string, string> { [Switch] = "true" };

        private static async Task<(BuiltProject Built, string Hash)> BuildAsync(string folder, IReadOnlyDictionary<string, string>? environment, params string[] arguments)
        {
            var built = await PackedConsumer.BuildAsync(new Dictionary<string, string> { ["A.cs"] = Source }, environment: environment, arguments: arguments, sharedFolder: folder).ConfigureAwait(true);
            return (built, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(Path.Combine(folder, "A.cs")))));
        }

        [Fact]
        public async Task TheEnvironmentVariableAloneTurnsUggOffWithoutAnErrorAsync()
        {
            var folder = Directory.CreateTempSubdirectory("ugg-offswitch-").FullName;

            var (on, hashOn) = await BuildAsync(folder, null).ConfigureAwait(true);
            var (off, hashOff) = await BuildAsync(folder, On).ConfigureAwait(true);

            Assert.Equal(hashOn, hashOff);
            Assert.Contains(on.Findings, f => string.Equals(f.Id, "UGG1001", StringComparison.Ordinal) && string.Equals(f.Severity, "Error", StringComparison.Ordinal));
            Assert.NotEqual(0, on.ExitCode);
            Assert.True(off.ExitCode == 0, "with the variable set the build must succeed:\n" + off.Log);
            Assert.True(off.Findings.Count == 0, "with the variable set UGG is silent: " + string.Join(" | ", off.Findings.Select(f => f.PageLine)));
            Assert.DoesNotContain("UGG", off.Log, StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("-p:RunAnalyzers=false")]
        [InlineData("-p:RunAnalyzersDuringBuild=false")]
        public async Task TheVariableSilencesUgg9002WhenAnalyzersAreOffAsync(string argument)
        {
            var folder = Directory.CreateTempSubdirectory("ugg-offswitch-").FullName;

            var (plain, _) = await BuildAsync(folder, null, argument).ConfigureAwait(true);
            var (off, _) = await BuildAsync(folder, On, argument).ConfigureAwait(true);

            Assert.Contains("UGG9002", plain.Log, StringComparison.Ordinal);
            Assert.True(off.ExitCode == 0, off.Log);
            Assert.DoesNotContain("UGG", off.Log, StringComparison.Ordinal);
        }
    }
}
