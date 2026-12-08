using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Determinism
{
    /// <summary>
    /// Spec 14 and the determinism gate: the same source gives the same findings on every build, whatever the thread count or
    /// the load. UGG's own analyzer source is analyzed in memory five times, with concurrent and sequential analysis, with
    /// more pool threads, and with busy threads competing for the cores; the findings, their messages and the UGG0001 summary
    /// (which carries the dial hits) must be identical. A forced cut-off (no cross-method steps) may only lose reports. Run
    /// alone with <c>--filter-trait "Lane=Determinism"</c>.
    /// </summary>
    [Trait("Lane", "Determinism")]
    [Trait("Slow", "true")]
    public sealed class DeterminismLaneTests
    {
        private static readonly HarnessOptions Options = HarnessOptions.Default with { IsPackable = true, AssemblyName = "UnnecessaryGuardGuard" };

        [Fact]
        public async Task FiveRunsOnUggsOwnSourceGiveTheSameFindingsAsync()
        {
            var compilation = OwnSource();
            var runs = new List<(string Name, IReadOnlyList<string> Findings)>
            {
                ("concurrent", await RunAsync(compilation, concurrent: true, busyThreads: 0, minimumThreads: null).ConfigureAwait(true)),
                ("sequential", await RunAsync(compilation, concurrent: false, busyThreads: 0, minimumThreads: null).ConfigureAwait(true)),
                ("concurrent, 32 pool threads", await RunAsync(compilation, concurrent: true, busyThreads: 0, minimumThreads: 32).ConfigureAwait(true)),
                ("concurrent under load", await RunAsync(compilation, concurrent: true, busyThreads: Environment.ProcessorCount, minimumThreads: null).ConfigureAwait(true)),
                ("sequential under load", await RunAsync(compilation, concurrent: false, busyThreads: Environment.ProcessorCount, minimumThreads: null).ConfigureAwait(true)),
            };

            var first = runs[0];
            Assert.Contains(first.Findings, line => line.StartsWith("UGG0001 ", StringComparison.Ordinal));
            foreach (var run in runs.Skip(1))
            {
                var missing = first.Findings.Except(run.Findings, StringComparer.Ordinal).Take(5).ToList();
                var extra = run.Findings.Except(first.Findings, StringComparer.Ordinal).Take(5).ToList();
                Assert.True(
                    first.Findings.SequenceEqual(run.Findings, StringComparer.Ordinal),
                    $"run '{run.Name}' differs from run '{first.Name}':\nonly in '{first.Name}': {string.Join("\n  ", missing)}\nonly in '{run.Name}': {string.Join("\n  ", extra)}");
            }

            TestContext.Current.SendDiagnosticMessage(string.Create(CultureInfo.InvariantCulture, $"Determinism lane: {runs.Count} runs, {first.Findings.Count} lines each, identical."));
        }

        [Fact]
        public async Task ACutOffOnUggsOwnSourceAddsNoReportAsync()
        {
            var compilation = OwnSource();
            var full = await RunAsync(compilation, concurrent: true, busyThreads: 0, minimumThreads: null).ConfigureAwait(true);
            var cut = await RunAsync(compilation, concurrent: true, busyThreads: 0, minimumThreads: null, new UggAnalyzer(crossMethodSteps: 0)).ConfigureAwait(true);
            var added = cut.Where(line => !line.StartsWith("UGG0001 ", StringComparison.Ordinal)).Except(full, StringComparer.Ordinal).ToList();
            Assert.True(added.Count == 0, "reports only the cut-off run makes:\n" + string.Join("\n", added.Take(20)));
        }

        private static async Task<IReadOnlyList<string>> RunAsync(Compilation compilation, bool concurrent, int busyThreads, int? minimumThreads, DiagnosticAnalyzer? analyzer = null)
        {
            ThreadPool.GetMinThreads(out var workers, out var ports);
            using var stop = new CancellationTokenSource();
            var busy = Enumerable.Range(0, busyThreads).Select(_ => Task.Factory.StartNew(() => Spin(stop.Token), stop.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default)).ToList();
            try
            {
                if (minimumThreads is { } minimum)
                {
                    ThreadPool.SetMinThreads(minimum, ports);
                }

                var options = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, Options), null, concurrent, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
                var diagnostics = await compilation.WithAnalyzers(ImmutableArray.Create(analyzer ?? new UggAnalyzer()), options)
                    .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(false);
                return diagnostics
                    .Select(d => string.Create(CultureInfo.InvariantCulture, $"{d.Id} {d.Severity} {d.Location.SourceTree?.FilePath}:{d.Location.SourceSpan.Start}-{d.Location.SourceSpan.End} {d.GetMessage(CultureInfo.InvariantCulture)}"))
                    .OrderBy(line => line, StringComparer.Ordinal)
                    .ToList();
            }
            finally
            {
                ThreadPool.SetMinThreads(workers, ports);
                await stop.CancelAsync().ConfigureAwait(false);
                await Task.WhenAll(busy).ConfigureAwait(false);
            }
        }

        private static void Spin(CancellationToken token)
        {
            var x = 0L;
            while (!token.IsCancellationRequested)
            {
                x = unchecked((x * 6364136223846793005L) + 1442695040888963407L);
            }

            GC.KeepAlive(x);
        }

        // The analyzer project's own source, compiled in memory against the assemblies this test process runs on.
        private static Compilation OwnSource()
        {
            var root = Path.Combine(SelfCheck.SelfCheckLaneTests.RepositoryRoot(), "UnnecessaryGuardGuard");
            var skipped = new[] { Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar };
            var sources = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .Where(path => !skipped.Any(part => path.Contains(part, StringComparison.Ordinal)))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();
            var parse = new CSharpParseOptions(LanguageVersion.Latest);
            var trees = sources.Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), parse, path.Substring(root.Length + 1).Replace('\\', '/'))).ToList();
            var references = ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Where(path => !string.Equals(Path.GetFileNameWithoutExtension(path), "UnnecessaryGuardGuard", StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .Select(path => MetadataReference.CreateFromFile(path));
            var options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true);
            return CSharpCompilation.Create("UnnecessaryGuardGuard", trees, references, options);
        }
    }
}
