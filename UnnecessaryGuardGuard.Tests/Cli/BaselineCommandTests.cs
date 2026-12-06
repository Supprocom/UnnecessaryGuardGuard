using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Baseline;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Cli
{
    public sealed class BaselineCommandTests
    {
        private const string ProjectFile = "/work/proj/App.csproj";
        private const string BaselineFile = "/work/proj/" + BuildProperties.BaselineFileName;

        private const string Source = """
            using System;
            public class C
            {
                public void M(string? s, string? t)
                {
                    if (s == null) throw new InvalidOperationException();
                    if (s == null) throw new InvalidOperationException();
                    if (t == null) throw new InvalidOperationException();
                }

                public int N(int i)
                {
                    if (i < 0) return 0;
                    // UGG override: UGG3103
                    // Guard: keeps the index non-negative.
                    // From: callers.
                    // Not fixed there: they are not ours.
                    // Proof: Tests.N
                    // Trace: none.
                    if (i > 99) return 99;
                    return i;
                }

                public void P(System.Collections.Generic.List<string> rows)
                {
                    foreach (var row in rows)
                    {
                        if (row.StartsWith("x", StringComparison.Ordinal)) continue;
                    }
                }
            }
            """;

        [Fact]
        public async Task LinesHaveTheBaselineFormatInSourceOrderWithOrdinalsForEqualEntriesAsync()
        {
            var compilation = CompileAt("/work/proj/Guards.cs", Source);
            var lines = await BaselineGenerator.GenerateAsync(compilation, PathsOf(compilation), isPackable: false, isTestProject: false, BaselineFile, CancellationToken.None)
                .ConfigureAwait(true);

            var entries = lines.Select(Entry).ToList();
            Assert.Equal("refuse,refuse,refuse,replace,drop", string.Join(",", entries.Select(entry => entry.Kind)));
            Assert.Equal("0,1,0", string.Join(",", entries.Take(3).Select(entry => entry.Ordinal.ToString(CultureInfo.InvariantCulture))));
            Assert.All(entries, entry => Assert.Equal("Guards.cs", entry.Path));
            Assert.StartsWith("C.M(", entries[0].Member, StringComparison.Ordinal);
            Assert.StartsWith("C.N(", entries[3].Member, StringComparison.Ordinal);
            Assert.StartsWith("C.P(", entries[4].Member, StringComparison.Ordinal);
            Assert.Equal(StableHash.OfCondition("s == null"), entries[0].ConditionHash);
            Assert.Equal(entries[0].ConditionHash, entries[1].ConditionHash);
            Assert.Equal(StableHash.OfCondition("t == null"), entries[2].ConditionHash);
            Assert.Equal(StableHash.OfCondition("i < 0"), entries[3].ConditionHash);
            Assert.Equal(StableHash.OfCondition("row.StartsWith(\"x\", StringComparison.Ordinal)"), entries[4].ConditionHash);
        }

        [Fact]
        public async Task TreesThatAreNotCompileItemsAreLeftOutAsync()
        {
            var compilation = CompileAt("/work/proj/Guards.cs", Source);
            var lines = await BaselineGenerator.GenerateAsync(compilation, new List<string>(), isPackable: false, isTestProject: false, BaselineFile, CancellationToken.None)
                .ConfigureAwait(true);
            Assert.Empty(lines);
        }

        [Fact]
        public async Task WrittenBaselineIsAcceptedByTheAnalyzerWithNothingStaleAsync()
        {
            var compilation = CompileAt("/src/File0.cs", Source);
            var lines = await BaselineGenerator.GenerateAsync(
                compilation,
                PathsOf(compilation),
                isPackable: false,
                isTestProject: false,
                "/src/" + BuildProperties.BaselineFileName,
                CancellationToken.None).ConfigureAwait(true);

            var diagnostics = await AnalyzerHarness.RunAsync(
                new HarnessOptions { Baseline = string.Join("\n", lines) },
                null,
                Source).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, d => (DiagnosticIds.IsNarrowing(d.Id) || d.Id is "UGG9001"));
        }

        [Fact]
        public async Task ExistingBaselineFileIsRefusedAndNothingIsLoadedOrWrittenAsync()
        {
            var files = new FakeFiles(ProjectFile, BaselineFile);
            var loader = new FakeLoader(null);
            using var output = new StringWriter();
            using var error = new StringWriter();

            var code = await BaselineCommand.RunAsync(ProjectFile, files, loader, output, error, CancellationToken.None).ConfigureAwait(true);

            Assert.Equal(1, code);
            Assert.Contains("already exists", error.ToString(), StringComparison.Ordinal);
            Assert.Equal(0, loader.Loads);
            Assert.Empty(files.Written);
        }

        [Fact]
        public async Task MissingProjectFileIsAUsageErrorAsync()
        {
            var files = new FakeFiles();
            var loader = new FakeLoader(null);
            using var output = new StringWriter();
            using var error = new StringWriter();

            var code = await BaselineCommand.RunAsync(ProjectFile, files, loader, output, error, CancellationToken.None).ConfigureAwait(true);

            Assert.Equal(2, code);
            Assert.Equal(0, loader.Loads);
        }

        [Fact]
        public async Task BaselineIsWrittenBesideTheProjectFileAsync()
        {
            var compilation = CompileAt("/work/proj/Guards.cs", Source);
            var files = new FakeFiles(ProjectFile);
            var loader = new FakeLoader(new LoadedProject(compilation, PathsOf(compilation), IsPackable: false, IsTestProject: false, new List<string>()));
            using var output = new StringWriter();
            using var error = new StringWriter();

            var code = await BaselineCommand.RunAsync(ProjectFile, files, loader, output, error, CancellationToken.None).ConfigureAwait(true);

            Assert.Equal(0, code);
            var written = Assert.Single(files.Written);
            Assert.Equal(BaselineFile, written.Key);
            Assert.Equal(5, written.Value.Count);
            Assert.All(written.Value, line => Assert.StartsWith("Guards.cs\t", line, StringComparison.Ordinal));
            Assert.Contains("wrote 5 entries", output.ToString(), StringComparison.Ordinal);
        }

        [Fact]
        public async Task LoadFailuresStopTheCommandWithoutWritingAsync()
        {
            var compilation = CompileAt("/work/proj/Guards.cs", Source);
            var files = new FakeFiles(ProjectFile);
            var loader = new FakeLoader(new LoadedProject(compilation, PathsOf(compilation), IsPackable: false, IsTestProject: false, new List<string> { "could not resolve a reference" }));
            using var output = new StringWriter();
            using var error = new StringWriter();

            var code = await BaselineCommand.RunAsync(ProjectFile, files, loader, output, error, CancellationToken.None).ConfigureAwait(true);

            Assert.Equal(1, code);
            Assert.Contains("could not resolve a reference", error.ToString(), StringComparison.Ordinal);
            Assert.Empty(files.Written);
        }

        private static CSharpCompilation CompileAt(string path, string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            var tree = compilation.SyntaxTrees.Single();
            return compilation.ReplaceSyntaxTree(tree, tree.WithFilePath(path));
        }

        private static BaselineEntry Entry(string line) =>
            BaselineEntry.Parse(line) ?? throw new InvalidOperationException("not a baseline line: " + line);

        private static List<string> PathsOf(Compilation compilation) => compilation.SyntaxTrees.Select(tree => tree.FilePath).ToList();

        private sealed class FakeFiles : IBaselineFiles
        {
            private readonly HashSet<string> _existing;

            public FakeFiles(params string[] existing) => _existing = new HashSet<string>(existing, StringComparer.Ordinal);

            public Dictionary<string, IReadOnlyList<string>> Written { get; } = new(StringComparer.Ordinal);

            public bool Exists(string path) => _existing.Contains(path);

            public Task WriteLinesAsync(string path, IReadOnlyList<string> lines, CancellationToken cancellationToken)
            {
                Written[path] = lines;
                return Task.CompletedTask;
            }
        }

        private sealed class FakeLoader : IProjectLoader
        {
            private readonly LoadedProject? _project;

            public FakeLoader(LoadedProject? project) => _project = project;

            public int Loads { get; private set; }

            public Task<LoadedProject> LoadAsync(string projectPath, CancellationToken cancellationToken)
            {
                Loads++;
                return Task.FromResult(_project ?? throw new InvalidOperationException("no project"));
            }
        }
    }
}
