using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Targets;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>Two projects of one name in two folders: <c>ugg report</c> lists both, each with its own findings.</summary>
    [Trait("Lane", "Rebuild")]
    [Trait("Slow", "true")]
    public sealed class ReportSameNameTests
    {
        private const string TwoGuards = "public static class One { public static int M(int x) { if (x < 0) throw new System.ArgumentException(); if (x < 0) throw new System.ArgumentException(); return x; } }";

        private const string Replaced = "public static class Two { public static int M(int x) { if (x < 0) { return 0; } return x; } }";

        private static readonly string[] RestoreArgs = { "restore", "Same.slnx" };

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task BothProjectsAreListedWithTheirFindingsAsync(bool inject)
        {
            MsBuildRegistration.EnsureRegistered();
            var cancellation = TestContext.Current.CancellationToken;
            var root = Directory.CreateTempSubdirectory("ugg-same-name-").FullName;
            try
            {
                Harness.ChildDotnet.WriteSdkGlobalJson(root);
                var targets = Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard", "build", "UnnecessaryGuardGuard.targets");
                var ugg = inject
                    ? string.Empty
                    : "<ItemGroup><Analyzer Include=\"" + typeof(UggAnalyzer).Assembly.Location + "\" /></ItemGroup><Import Project=\"" + targets + "\" />";
                var project = "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework><Nullable>enable</Nullable><IsPackable>false</IsPackable></PropertyGroup>" + ugg + "</Project>";
                foreach (var (folder, source) in new[] { ("A", TwoGuards), ("B", Replaced) })
                {
                    Directory.CreateDirectory(Path.Combine(root, folder));
                    await File.WriteAllTextAsync(Path.Combine(root, folder, "Same.csproj"), project, cancellation).ConfigureAwait(true);
                    await File.WriteAllTextAsync(Path.Combine(root, folder, "Code.cs"), source, cancellation).ConfigureAwait(true);
                }

                await File.WriteAllTextAsync(Path.Combine(root, "Same.slnx"), "<Solution><Project Path=\"A/Same.csproj\" /><Project Path=\"B/Same.csproj\" /></Solution>", cancellation).ConfigureAwait(true);
                if (!inject)
                {
                    using var log = new StringWriter(CultureInfo.InvariantCulture);
                    Assert.True(await new DotnetProcess(log).RunAsync(root, RestoreArgs, cancellation).ConfigureAwait(true) == 0, log.ToString());
                }

                using var output = new StringWriter(CultureInfo.InvariantCulture);
                using var error = new StringWriter(CultureInfo.InvariantCulture);
                await ReportCommand.RunAsync(Path.Combine(root, "Same.slnx"), inject, output, error, cancellation).ConfigureAwait(true);

                var report = output.ToString();
                var lines = report.Split('\n').Select(line => line.TrimEnd('\r')).ToList();
                var first = Assert.Single(lines, line => line.StartsWith("  A/Same.csproj", StringComparison.Ordinal) && line.Contains("UGG0001", StringComparison.Ordinal));
                var second = Assert.Single(lines, line => line.StartsWith("  B/Same.csproj", StringComparison.Ordinal) && line.Contains("UGG0001", StringComparison.Ordinal));
                Assert.Contains("UGG1001", first, StringComparison.Ordinal);
                Assert.DoesNotContain("UGG1001", second, StringComparison.Ordinal);
                Assert.Contains("UGG3103", second, StringComparison.Ordinal);
                Assert.DoesNotContain("UGG3103", first, StringComparison.Ordinal);
            }
            finally
            {
                Directory.Delete(root, recursive: true);
            }
        }
    }
}
