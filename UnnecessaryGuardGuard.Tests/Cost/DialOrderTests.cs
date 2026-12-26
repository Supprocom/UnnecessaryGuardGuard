using System;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>
    /// Whether a walk is cut at the depth is a property of the code, not of who asked first: the same members, with the caller near the end of a
    /// chain written before or after the caller at its start and analyzed one after the other, give the same findings and the same dial rows.
    /// </summary>
    public sealed class DialOrderTests
    {
        private const string Shallow = "public void Shallow() { if (Level5() < 0) throw new System.InvalidOperationException(); }\n";

        private const string Deep = "public void Deep() { if (Level1() < 0) throw new System.InvalidOperationException(); }\n";

        private static string Chain()
        {
            var text = new StringBuilder();
            for (int level = 1; level < 8; level++)
            {
                text.Append(CultureInfo.InvariantCulture, $"private static int Level{level}() {{ return Level{level + 1}(); }}\n");
            }

            return text.Append("private static int Level8() { return 5; }\n").ToString();
        }

        private static async Task<string[]> RunAsync(string members)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Wrap(members));
            var seen = new ConcurrentQueue<NarrowingSite>();
            var analyzer = new UggAnalyzer(seen.Enqueue, AnalysisLimits.Defaults with { CrossMethodDepth = 4 });
            var options = new CompilationWithAnalyzersOptions(AnalyzerHarness.AnalyzerOptionsFor(compilation, HarnessOptions.Default), null, concurrentAnalysis: false, logAnalyzerExecutionTime: false, reportSuppressedDiagnostics: false);
            var found = await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(analyzer), options)
                .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
            AnalyzerHarness.FailOnAnalyzerCrash(found);
            return found.Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal))
                .Select(d => d.Id + " " + d.Severity + " " + MemberAt(d.Location) + " " + d.GetMessage(CultureInfo.InvariantCulture))
                .Concat(seen.Where(s => s.Dial is not null).Select(s => "dial " + s.Dial!.DialName + " " + MemberAt(s.Dial.Location)))
                .Distinct(StringComparer.Ordinal)
                .OrderBy(line => line, StringComparer.Ordinal)
                .ToArray();
        }

        private static string MemberAt(Location location) =>
            location.SourceTree?.GetRoot().FindNode(location.SourceSpan, getInnermostNodeForTie: true)
                .AncestorsAndSelf().OfType<MethodDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText ?? string.Empty;

        [Fact]
        public async Task TheOrderOfTheCallersChangesNeitherFindingsNorDialRowsAsync()
        {
            var shallowFirst = await RunAsync(Shallow + Deep + Chain()).ConfigureAwait(true);
            var deepFirst = await RunAsync(Deep + Shallow + Chain()).ConfigureAwait(true);
            var chainFirst = await RunAsync(Chain() + Shallow + Deep).ConfigureAwait(true);

            Assert.Contains(shallowFirst, line => line.StartsWith("dial cross-method depth", StringComparison.Ordinal));
            Assert.Equal(shallowFirst, deepFirst);
            Assert.Equal(shallowFirst, chainFirst);
        }
    }
}
