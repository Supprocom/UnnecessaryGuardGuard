using System;
using System.Collections.Concurrent;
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
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Determinism
{
    // Scratch, not committed: 'concurrent' and 'sequential under load' in turn until the ReadsOf place differs.
    public sealed class ZzChain
    {
        private const string Base = "/home/claude/data/unnecessaryguardguard/b4-d22/probe/";

        private static readonly string Out = Base + (OrderProbe.NoUpperBound ? "noupper/" : "as-is/");

        private static CSharpCompilation Source()
        {
            var root = Base + "src/UnnecessaryGuardGuard";
            var trees = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories)
                .OrderBy(path => path, StringComparer.Ordinal)
                .Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), new CSharpParseOptions(LanguageVersion.Latest), path.Substring(root.Length + 1))).ToList();
            var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Where(path => !string.Equals(Path.GetFileNameWithoutExtension(path), "UnnecessaryGuardGuard", StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .Select(path => MetadataReference.CreateFromFile(path));
            return CSharpCompilation.Create("UnnecessaryGuardGuard", trees, references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true));
        }

        [Fact]
        public async Task UntilTheyDifferAsync()
        {
            var options = HarnessOptions.Default with { IsPackable = true, AssemblyName = "UnnecessaryGuardGuard" };
            Directory.CreateDirectory(Out);
            var had = new HashSet<string>();
            string[] first = [];
            for (var i = 0; i < 10 && had.Count < (OrderProbe.NoUpperBound ? int.MaxValue : 2); i++)
            {
                var loaded = i % 2 == 1;
                GC.Collect();
                OrderProbe.Log = new ConcurrentQueue<string>();
                using var stop = new CancellationTokenSource();
                var busy = Enumerable.Range(0, loaded ? Environment.ProcessorCount : 0).Select(_ => new Thread(() =>
                {
                    var x = 0L;
                    while (!stop.IsCancellationRequested)
                    {
                        x = unchecked((x * 6364136223846793005L) + 1442695040888963407L);
                    }
                })).ToList();
                busy.ForEach(t => t.Start());
                var seen = new ConcurrentQueue<NarrowingSite>();
                var compilation = Source();
                var with = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, options), null, !loaded, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
                var found = await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(seen.Enqueue)), with)
                    .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
                await stop.CancelAsync().ConfigureAwait(true);
                busy.ForEach(t => t.Join());
                AnalyzerHarness.FailOnAnalyzerCrash(found);
                var places = seen.Where(s => s.Dial is not null).Select(s => s.Dial!.DialName + " " + s.Dial.Location.GetLineSpan()).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToList();
                var has = places.Any(x => x.Contains("FactContext.cs: (773,8)", StringComparison.Ordinal));
                had.Add(has.ToString());
                var findings = found.Select(d => d.Id + " " + d.Severity + " " + d.Location.GetLineSpan() + " " + d.GetMessage(CultureInfo.InvariantCulture)).OrderBy(x => x, StringComparer.Ordinal).ToArray();
                File.WriteAllLines(Out + $"findings-{i}.txt", findings);
                var all = findings.Concat(places).ToArray();
                first = i == 0 ? all : first;
                var differs = all.Except(first).Count() + first.Except(all).Count();
                File.WriteAllLines(Out + $"places-{i}.txt", places);
                File.WriteAllText(Out + $"chain-{i}-{(has ? "with" : "without")}.txt", string.Join("\n", OrderProbe.Log));
                File.AppendAllText(Out + "runs.txt", string.Create(CultureInfo.InvariantCulture, $"run {i} {(loaded ? "sequential under load" : "concurrent")} places {places.Count} ReadsOf {has} findings {findings.Length} lines unlike run 0: {differs} requests {OrderProbe.Log.Count} {DateTime.UtcNow:HH:mm:ss}\n"));
            }
        }
    }
}
