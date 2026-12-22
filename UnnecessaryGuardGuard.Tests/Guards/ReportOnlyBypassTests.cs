using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Owner rule (20 Dec, 18:59Z, and the 21 Dec ruling on the report helper): a skip whose bypassed code only reports a diagnostic built from the
    /// element, through a helper whose only other writes go to private fields used nowhere else, is the filter shape of an analyzer: no narrowing.
    /// </summary>
    [Trait("Area", "ReportOnlyBypass")]
    public sealed class ReportOnlyBypassTests
    {
        private const string Head = """
            using System;
            using System.Collections.Generic;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            public sealed class Walker
            {
                private static readonly DiagnosticDescriptor Rule = new("X1", "t", "m", "c", DiagnosticSeverity.Warning, true);
                private readonly HashSet<string> _reported = new();
                private SymbolAnalysisContext _context;
                private int _count;
                private bool _quiet;
            """;

        private const string Helper = """
                private void Report(ISymbol symbol)
                {
                    if (_quiet)
                    {
                        return;
                    }

                    if (!_reported.Add(symbol.ToDisplayString()))
                    {
                        return;
                    }

                    _context.ReportDiagnostic(Diagnostic.Create(Rule, symbol.Locations[0]));
                }
            """;

        private const string LoopOnlyReports = """
                public void Each(IEnumerable<ISymbol?> items)
                {
                    foreach (var item in items)
                    {
                        if (item is null)
                        {
                            continue;
                        }

                        Report(item);
                    }
                }
            """;

        // The same shape; the dedupe set is also read outside the helper, to decide something else.
        private const string SetReadElsewhere = """
                public bool WasReported(string text) => _reported.Contains(text);
            """;

        private const string LoopCounts = """
                public void Each(IEnumerable<ISymbol?> items)
                {
                    foreach (var item in items)
                    {
                        if (item is null)
                        {
                            continue;
                        }

                        _count++;
                        Report(item);
                    }
                }
            """;

        // The report goes out through an interface of the compilation, implemented by an adapter of the Roslyn context.
        private const string InterfaceHelper = """
                private interface IReporter
                {
                    void Send(Diagnostic diagnostic);
                }

                private sealed class Adapter : IReporter
                {
                    private readonly SymbolAnalysisContext _inner;

                    internal Adapter(SymbolAnalysisContext inner)
                    {
                        _inner = inner;
                    }

                    public void Send(Diagnostic diagnostic) => _inner.ReportDiagnostic(diagnostic);
                }

                private readonly IReporter _reporter = default!;

                private void Report(ISymbol symbol)
                {
                    if (!_reported.Add(symbol.ToDisplayString()))
                    {
                        return;
                    }

                    _reporter.Send(Diagnostic.Create(Rule, symbol.Locations[0]));
                }
            """;

        [Fact]
        public async Task AFilterThatReportsThroughAnInterfaceOfTheCompilationIsNoNarrowingAsync()
        {
            var diagnostics = await NarrowingsAsync(LoopOnlyReports + InterfaceHelper).ConfigureAwait(true);
            Assert.Empty(diagnostics);
        }

        // Twin: the same interface is public, so a type of another assembly may implement it and the fact declines.
        [Fact]
        public async Task TheSameShapeThroughAPublicInterfaceIsASkipAsync()
        {
            var diagnostics = await NarrowingsAsync(LoopOnlyReports + InterfaceHelper.Replace("private interface IReporter", "public interface IReporter", System.StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.NotEmpty(diagnostics);
        }

        [Fact]
        public async Task AFilterThatOnlyReportsThroughAHelperWithAPrivateDedupeSetIsNoNarrowingAsync()
        {
            var diagnostics = await NarrowingsAsync(LoopOnlyReports + Helper).ConfigureAwait(true);
            Assert.Empty(diagnostics);
        }

        [Fact]
        public async Task TheSameShapeWithTheDedupeSetReadOutsideTheHelperIsASkipAsync()
        {
            var diagnostics = await NarrowingsAsync(LoopOnlyReports + Helper + SetReadElsewhere).ConfigureAwait(true);
            Assert.NotEmpty(diagnostics);
        }

        [Fact]
        public async Task ACountBesideTheReportIsASkipAsync()
        {
            var diagnostics = await NarrowingsAsync(LoopCounts + Helper).ConfigureAwait(true);
            Assert.NotEmpty(diagnostics);
        }

        // ReportOnlyBypass. A skip: the bypassed code writes a field by deconstruction.
        [Fact]
        public async Task ADeconstructionIntoAFieldBesideTheReportIsASkipAsync()
        {
            var members = LoopCounts.Replace("_count++;", "(_count, _) = (1, 2);", System.StringComparison.Ordinal);
            Assert.NotEmpty(await NarrowingsAsync(members + Helper).ConfigureAwait(true));
        }

        // No narrowing: the same deconstruction writes a local, so the bypassed code still only reports.
        [Fact]
        public async Task ADeconstructionIntoALocalBesideTheReportIsNoNarrowingAsync()
        {
            var members = LoopCounts.Replace("_count++;", "int seen; (seen, _) = (1, 2);", System.StringComparison.Ordinal);
            Assert.Empty(await NarrowingsAsync(members + Helper).ConfigureAwait(true));
        }

        private static async Task<IReadOnlyList<Diagnostic>> NarrowingsAsync(string members)
        {
            var source = Head + "\n" + members + "\n}\n";
            var options = HarnessOptions.Default with
            {
                ExtraReferences = new List<MetadataReference>
                {
                    MetadataReference.CreateFromFile(typeof(Compilation).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(CSharpCompilation).Assembly.Location),
                },
            };
            var all = await AnalyzerHarness.RunAsync(options, null, source).ConfigureAwait(false);
            // Only the site of the element's own guard counts; the helper has guards of its own.
            return all
                .Where(d => DiagnosticIds.IsNarrowing(d.Id)
                    && d.Location.SourceTree is { } tree
                    && tree.GetText().Lines[d.Location.GetLineSpan().StartLinePosition.Line].ToString().Contains("item is null", System.StringComparison.Ordinal))
                .ToList();
        }
    }
}
