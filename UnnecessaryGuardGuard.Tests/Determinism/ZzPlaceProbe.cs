using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Determinism
{
    // Scratch, not committed to any branch that is merged: each top-level request of a sequential run, asked again alone against facts that kept nothing.
    public sealed class ZzPlaceProbe
    {
        private const string Out = "/home/claude/data/unnecessaryguardguard/b4-d22/det/";

        [Fact]
        public async Task DumpAsync()
        {
            var compilation = (Compilation)typeof(DeterminismLaneTests).GetMethod("OwnSource", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, null)!;
            var options = HarnessOptions.Default with { IsPackable = true, AssemblyName = "UnnecessaryGuardGuard" };
            CompilationFacts.Tops = new ConcurrentQueue<CompilationFacts.ScratchTop>();
            var with = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, options), null, concurrentAnalysis: false, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
            var found = await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer()), with)
                .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            AnalyzerHarness.FailOnAnalyzerCrash(found);
            var all = CompilationFacts.Tops.ToArray();
            CompilationFacts.Tops = null;
            MethodFacts.ScratchNoBank = true;
            var log = Out + "alone.txt";
            File.WriteAllText(log, "requests " + all.Length + "\n");
            var clock = Stopwatch.StartNew();
            var hitShared = new HashSet<SyntaxNode>();
            var hitAlone = new HashSet<SyntaxNode>();
            var done = 0;
            int answers = 0, hits = 0;
            foreach (var top in all)
            {
                var one = Stopwatch.StartNew();
                var (result, hit) = CompilationFacts.ScratchAlone(top);
                if (top.Hit && top.At is not null)
                {
                    hitShared.Add(top.At);
                }

                if (hit && top.At is not null)
                {
                    hitAlone.Add(top.At);
                }

                bool same = result is ValueFact fact ? fact.SameAs((ValueFact)top.Result) : result.Equals(top.Result);
                if (!same || hit != top.Hit)
                {
                    answers += same ? 0 : 1;
                    hits += hit != top.Hit ? 1 : 0;
                    File.AppendAllText(log, (same ? "HIT " : "ANSWER ") + Describe(top) + " shared hit=" + top.Hit + " " + top.Result + " alone hit=" + hit + " " + result + "\n");
                }

                if (++done % 250 == 0 || one.ElapsedMilliseconds > 5000)
                {
                    File.AppendAllText(log, "done " + done + " answers " + answers + " hits " + hits + " seconds " + (int)clock.Elapsed.TotalSeconds + (one.ElapsedMilliseconds > 5000 ? " slow " + Describe(top) : string.Empty) + "\n");
                }
            }

            File.AppendAllText(log, "END done " + done + " answers " + answers + " hits " + hits + " places shared " + hitShared.Count + " alone " + hitAlone.Count + "\n");
            foreach (var at in hitShared.Except(hitAlone))
            {
                File.AppendAllText(log, "PLACE only shared " + Where(at) + "\n");
            }

            foreach (var at in hitAlone.Except(hitShared))
            {
                File.AppendAllText(log, "PLACE only alone " + Where(at) + "\n");
            }
        }

        private static string Where(SyntaxNode? at) =>
            at is null ? "?" : Path.GetFileName(at.SyntaxTree.FilePath) + ":" + (at.GetLocation().GetLineSpan().StartLinePosition.Line + 1);

        private static string Describe(CompilationFacts.ScratchTop top) =>
            top.Kind + " " + top.Key.ToDisplayString() + " " + top.Member?.Name + " at " + Where(top.At) + " mode " + top.Facts.Mode;
    }
}
