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
    // Probe: sequential, the files forward and then backward (renumbered paths, as ZzForced), with the chain of requests about ReadsOf.
    public sealed class ZzChain
    {
        private const string Base = "/home/claude/data/unnecessaryguardguard/b4-d22/probe/";

        private static readonly string Out = Base + (OrderProbe.NoUpperBound ? "noupper/" : "as-is/");

        private static CSharpCompilation Source(bool backward)
        {
            var root = Base + "src98/UnnecessaryGuardGuard";
            var paths = Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories).OrderBy(path => path, StringComparer.Ordinal).ToList();
            var trees = paths.Select((path, i) => CSharpSyntaxTree.ParseText(File.ReadAllText(path), new CSharpParseOptions(LanguageVersion.Latest),
                (backward ? paths.Count - i : i + 1).ToString("D5", CultureInfo.InvariantCulture) + "/" + path.Substring(root.Length + 1))).ToList();
            if (backward)
            {
                trees.Reverse();
            }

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
            string[] first = [];
            for (var i = 0; i < 2; i++)
            {
                GC.Collect();
                OrderProbe.Log = new ConcurrentQueue<string>();
                var seen = new ConcurrentQueue<NarrowingSite>();
                var compilation = Source(backward: i == 1);
                var with = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, options), null, false, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
                var found = await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer(seen.Enqueue)), with)
                    .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
                AnalyzerHarness.FailOnAnalyzerCrash(found);
                var places = seen.Where(s => s.Dial is not null).Select(s => s.Dial!.DialName + " " + s.Dial.Location.GetLineSpan()).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToList();
                var has = places.Any(x => x.Contains("FactContext.cs: (773,8)", StringComparison.Ordinal));
                var findings = found.Select(d => d.Id + " " + d.Severity + " " + d.Location.GetLineSpan() + " " + d.GetMessage(CultureInfo.InvariantCulture)).OrderBy(x => x, StringComparer.Ordinal).ToArray();
                File.WriteAllLines(Out + $"findings-{i}.txt", findings);
                var all = findings.Concat(places).ToArray();
                first = i == 0 ? all : first;
                var differs = all.Except(first).Count() + first.Except(all).Count();
                File.WriteAllLines(Out + $"places-{i}.txt", places);
                File.WriteAllText(Out + $"chain-{i}-{(has ? "with" : "without")}.txt", string.Join("\n", OrderProbe.Log));
                File.AppendAllText(Out + "runs.txt", string.Create(CultureInfo.InvariantCulture, $"run {i} {(i == 1 ? "backward" : "forward")} places {places.Count} ReadsOf {has} findings {findings.Length} lines unlike run 0: {differs} requests {OrderProbe.Log.Count} {DateTime.UtcNow:HH:mm:ss}\n"));
            }
        }
    }
}
