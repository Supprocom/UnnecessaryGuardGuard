using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace UnnecessaryGuardGuard.Tests.RebuildLane
{
    /// <summary>
    /// A three-project solution in a fresh temporary folder (Lib, App referencing Lib, and Other referencing nothing),
    /// deleted on dispose. With UGG the projects use it as a consumer does: an Analyzer item pointing at the built
    /// analyzer and an Import of the repository's targets file, since the package is not packed yet.
    /// </summary>
    internal sealed class RebuildSolution : IDisposable
    {
        private const string LibSource = """
            namespace Lib;

            public static class Calc
            {
                public static int Twice(int x)
                {
                    return x * 2;
                }
            }
            """;

        private const string AppSource = """
            namespace App;

            public static class Runner
            {
                public static int Run() => Lib.Calc.Twice(21);
            }
            """;

        private const string OtherSource = """
            namespace Other;

            public static class Thing
            {
                public static string Name() => "other";
            }
            """;

        private const string Slnx = """
            <Solution>
              <Project Path="Lib/Lib.csproj" />
              <Project Path="App/App.csproj" />
              <Project Path="Other/Other.csproj" />
            </Solution>
            """;

        private static readonly string[] RestoreArguments = { "restore", "Rebuild.slnx", "-v:normal" };

        private readonly DotnetProcess _runner;
        private readonly StringWriter _log = new(CultureInfo.InvariantCulture);

        public RebuildSolution(bool withUgg, string libExtra = "")
        {
            Root = Directory.CreateTempSubdirectory("ugg-rebuild-").FullName;
            _runner = new DotnetProcess(_log);
            WithUgg = withUgg;
            Write("Rebuild.slnx", Slnx);
            Write("Lib/Lib.csproj", Project(null).Replace("</Project>", libExtra + "</Project>", StringComparison.Ordinal));
            Write("App/App.csproj", Project("../Lib/Lib.csproj"));
            Write("Other/Other.csproj", Project(null));
            Write("Lib/Calc.cs", LibSource);
            Write("App/Runner.cs", AppSource);
            Write("Other/Thing.cs", OtherSource);
        }

        /// <summary>A copy of <paramref name="source"/> in a fresh folder: every file, its outputs included, with its write time.</summary>
        private RebuildSolution(RebuildSolution source)
        {
            Root = Directory.CreateTempSubdirectory("ugg-rebuild-").FullName;
            _runner = new DotnetProcess(_log);
            WithUgg = source.WithUgg;
            foreach (var file in Directory.EnumerateFiles(source.Root, "*", SearchOption.AllDirectories))
            {
                var target = Path.Combine(Root, Path.GetRelativePath(source.Root, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target) ?? Root);
                File.Copy(file, target);
            }
        }

        public RebuildSolution Copy() => new(this);

        public string Root { get; }

        public bool WithUgg { get; }

        /// <summary>The names of the three projects, in dependency order.</summary>
        public static IReadOnlyList<string> ProjectNames { get; } = new[] { "Lib", "App", "Other" };

        /// <summary>Output of every dotnet run so far, for a failure message.</summary>
        public string Log => _log.ToString();

        public async Task RestoreAsync(CancellationToken cancellation) =>
            await RunAsync(RestoreArguments, cancellation).ConfigureAwait(false);

        /// <summary>
        /// Builds the solution in Release without restoring. A binary log is written when <paramref name="binaryLog"/> is set. With
        /// <paramref name="oneProcess"/> no build server takes part, so that the build's processor time is all its own; a build that is
        /// there for its outputs uses the compiler server of the test run.
        /// </summary>
        public async Task BuildAsync(string? binaryLog, CancellationToken cancellation, bool oneProcess = false)
        {
            var arguments = new List<string> { "build", "Rebuild.slnx", "-c", "Release", "--no-restore", "-m:1", "-nologo", "-v:q" };
            if (oneProcess)
            {
                arguments.Add("--disable-build-servers");
            }

            if (binaryLog is not null)
            {
                arguments.Add("-bl:" + binaryLog);
            }

            await RunAsync(arguments, cancellation).ConfigureAwait(false);
        }

        /// <summary>Replaces text in a project's file, which must contain it.</summary>
        public void Edit(string relativePath, string oldText, string newText)
        {
            var path = Path.Combine(Root, relativePath);
            var text = File.ReadAllText(path);
            if (!text.Contains(oldText, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(relativePath + " does not contain " + oldText);
            }

            File.WriteAllText(path, text.Replace(oldText, newText, StringComparison.Ordinal));
        }

        public void Dispose()
        {
            _log.Dispose();
            try
            {
                Directory.Delete(Root, recursive: true);
            }
            catch (IOException)
            {
                // A lingering build process may still hold a file; the temp folder is then left for the system to clear.
            }
        }

        private async Task RunAsync(IReadOnlyList<string> arguments, CancellationToken cancellation)
        {
            var exit = await _runner.RunAsync(Root, arguments, cancellation).ConfigureAwait(false);
            if (exit != 0)
            {
                throw new InvalidOperationException("dotnet " + string.Join(' ', arguments) + " exited with " + exit.ToString(CultureInfo.InvariantCulture) + ":\n" + Tail(Log)
                    + (string.Equals(arguments[0], "restore", StringComparison.Ordinal) ? await Harness.ChildDotnet.WhyRestoreFailedAsync(Root, "Rebuild.slnx", cancellation).ConfigureAwait(false) : string.Empty));
            }
        }

        private static string Tail(string text) => text.Length <= 6000 ? text : text.Substring(text.Length - 6000);

        private string Project(string? reference)
        {
            var references = reference is null ? string.Empty : $"""
                  <ItemGroup>
                    <ProjectReference Include="{reference}" />
                  </ItemGroup>

                """;
            var ugg = WithUgg ? $"""
                  <ItemGroup>
                    <Analyzer Include="{AnalyzerPath()}" />
                  </ItemGroup>
                  <Import Project="{TargetsPath()}" />

                """ : string.Empty;
            return $"""
                <Project Sdk="Microsoft.NET.Sdk">
                  <PropertyGroup>
                    <TargetFramework>net10.0</TargetFramework>
                    <Nullable>enable</Nullable>
                    <ImplicitUsings>disable</ImplicitUsings>
                    <EnableNETAnalyzers>false</EnableNETAnalyzers>
                  </PropertyGroup>
                {references}{ugg}</Project>
                """;
        }

        private static string AnalyzerPath() => typeof(UggAnalyzer).Assembly.Location;

        internal static string TargetsPath() => Path.Combine(RepositoryRoot(), "UnnecessaryGuardGuard", "build", "UnnecessaryGuardGuard.targets");

        private static string RepositoryRoot()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "UnnecessaryGuardGuard.slnx")))
            {
                directory = directory.Parent;
            }

            return directory?.FullName ?? throw new InvalidOperationException("The repository root was not found above " + AppContext.BaseDirectory);
        }

        private void Write(string relativePath, string content)
        {
            var path = Path.Combine(Root, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? Root);
            File.WriteAllText(path, content);
        }
    }
}
