using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Cli.Prove;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Limits;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Measurement only (G6): prints results and asserts nothing.</summary>
    [Trait("Area", "CapAudit")]
    public sealed class CapAuditG6Tests
    {
        [Theory]
        [InlineData(8)]
        [InlineData(9)]
        [InlineData(10)]
        public async Task LiteralPassedThroughACallerChainToABoundAsync(int methods)
        {
            var members = new StringBuilder();
            members.Append("private const int Cap = 100;\n");
            members.Append("private static readonly List<int> Sink = new List<int>();\n");
            members.Append("public void Run() { M1(Cap); }\n");
            for (int i = 1; i < methods; i++)
            {
                members.Append(CultureInfo.InvariantCulture, $"private void M{i}(int x) {{ M{i + 1}(x); }}\n");
            }

            members.Append(CultureInfo.InvariantCulture, $"private void M{methods}(int x) {{ for (int i = 0; i < x; i++) {{ Sink.Add(i); }} }}\n");
            string source = LimitsTestSupport.Wrap(members.ToString());
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var text = new StringBuilder();
            text.Append(CultureInfo.InvariantCulture, $"=== G6a chain of {methods} methods (Run -> M1(Cap) ... M{methods} has the bound): {all.Count(d => d.Id.StartsWith("UGG7", StringComparison.Ordinal))} UGG7xxx diagnostic(s)\n");
            foreach (var d in all.Where(d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal)).OrderBy(d => d.Location.SourceSpan.Start))
            {
                var span = d.Location.SourceSpan;
                text.Append(CultureInfo.InvariantCulture, $"DIAG {d.Id} {d.Severity} line {d.Location.GetLineSpan().StartLinePosition.Line + 1} at '{source.AsSpan(span.Start, span.Length).ToString()}': {d.GetMessage(CultureInfo.InvariantCulture)}\n");
            }

            Print(text.ToString());
        }

        [Fact]
        public async Task DeletionRunnerWhenTheRunTimesOutTwiceAsync()
        {
            string directory = Path.Combine(Path.GetTempPath(), "ugg-g6-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                var tree = CSharpSyntaxTree.ParseText("class X { void M(string s) { if (s == null) return; } }", cancellationToken: TestContext.Current.CancellationToken);
                var compilation = CSharpCompilation.Create("g6");
                var project = new LoadedProject("Prod", Path.Combine(directory, "Prod.csproj"), compilation, new ProjectPackages(ImmutableArray<string>.Empty, false));
                var tests = new LoadedProject("Prod.Tests", Path.Combine(directory, "Prod.Tests.csproj"), compilation, new ProjectPackages(ImmutableArray<string>.Empty, true));
                var node = await tree.GetRootAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
                var site = new TracedSite(project, tree, node, node, "reject", "returns-failure", (_, _) => throw new InvalidOperationException(), "X.cs", 1, "X.cs|X.M|reject|0|0");
                var candidate = new DeletionCandidate(site, ImmutableArray.Create(tests), "hash", Delete: true, Number: 1);
                var runner = new TimingOutRunner();
                var platforms = new Dictionary<string, TestPlatform>(StringComparer.Ordinal) { ["Prod.Tests"] = TestPlatform.VsTest };
                var baselines = new Dictionary<string, DeletionBaseline>(StringComparer.Ordinal)
                {
                    ["Prod.Tests"] = new DeletionBaseline(4, ImmutableHashSet<(string, string)>.Empty, TimeSpan.FromSeconds(1)),
                };
                var index = new Dictionary<(string Project, string ClassName, string MethodName), string>();
                var deletion = new DeletionRunner(runner, directory, directory, "Release", platforms, baselines, index);
                var caches = new Dictionary<string, DeletionCache>(StringComparer.Ordinal);
                var outcome = await deletion.EvaluateAsync(candidate, caches, TestContext.Current.CancellationToken).ConfigureAwait(true);
                var text = new StringBuilder();
                text.Append(CultureInfo.InvariantCulture, $"=== G6b fake runner that times out: dotnet runs={runner.Runs}\n");
                text.Append(CultureInfo.InvariantCulture, $"OUTCOME Defended={outcome.Defended} CacheHit={outcome.CacheHit} Red.Length={outcome.Red.Length} TimedOut={outcome.TimedOut} TestsRun={outcome.TestsRun} How='{outcome.How}' Fallback={outcome.Fallback}\n");
                var verdict = DeletionVerdict.Judge(new ProjectRun(null, 0, true), baselines["Prod.Tests"]);
                text.Append(CultureInfo.InvariantCulture, $"JUDGE(timed out run) Red={verdict.Red} FailedTests.Length={verdict.FailedTests.Length}\n");
                var tests2 = outcome.TestsRun < 0 ? "whole project" : outcome.TestsRun.ToString(CultureInfo.InvariantCulture) + " test(s)";
                text.Append(CultureInfo.InvariantCulture, $"PROGRESS LINE (DeletionTest.RecordAsync format): [1/1] {(outcome.Defended ? "defended" : "undefended")}{(outcome.TimedOut ? " (timeout)" : string.Empty)} {candidate.Site.RelativePath}:{candidate.Site.Line} {candidate.Site.KindName} {candidate.Site.Trace}: {tests2}, {outcome.How}, 0.0s\n");
                text.Append(CultureInfo.InvariantCulture, $"CACHE WOULD STORE (Save: Defended && !Red.IsEmpty): {outcome.Defended && !outcome.Red.IsEmpty}\n");
                Print(text.ToString());
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        private static void Print(string text)
        {
            TestContext.Current.SendDiagnosticMessage("{0}", text);
            TestContext.Current.TestOutputHelper?.WriteLine(text);
        }

        private sealed class TimingOutRunner : IDotnetRunner
        {
            public int Runs { get; private set; }

            public Task<int> RunAsync(string workingDirectory, IReadOnlyList<string> arguments, CancellationToken cancellationToken)
            {
                Runs++;
                throw new OperationCanceledException("simulated timeout");
            }
        }
    }
}
