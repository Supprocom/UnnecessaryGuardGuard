using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Build.Locator;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.MSBuild;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Cli;
using UnnecessaryGuardGuard.Guards;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.GeneratorProbe
{
    /// <summary>
    /// A probe, no assertion: loads a corpus the way <c>ugg report --sites</c> does (UGG_PROBE_TARGET, a solution or project) and
    /// writes every exit-only branch of an if (a bare return, continue or break) with the region the product computes for it:
    /// file:line, whether the condition is on the validity path, the exit, the region size and the condition. UGG_PROBE_OUT is the
    /// file written; UGG_PROBE_DETAIL, when set, lists the region's operations for files whose path contains it.
    /// </summary>
    [Trait("Area", "GeneratorProbe")]
    public sealed class ExitRegionProbeTests
    {
        [Fact]
        public async Task PrintsEveryExitSiteWithItsRegionAsync()
        {
            var target = Environment.GetEnvironmentVariable("UGG_PROBE_TARGET");
            var outFile = Environment.GetEnvironmentVariable("UGG_PROBE_OUT");
            if (string.IsNullOrEmpty(target) || string.IsNullOrEmpty(outFile))
            {
                return;
            }

            var lines = new ConcurrentQueue<(string Sort, string Line)>();
            await ProbeAsync(target, Environment.GetEnvironmentVariable("UGG_PROBE_DETAIL"), lines).ConfigureAwait(true);

            var ordered = lines.OrderBy(entry => entry.Sort, StringComparer.Ordinal).Select(entry => entry.Line).ToList();
            var summary = new StringBuilder();
            var sites = ordered.Where(line => !line.StartsWith("  ", StringComparison.Ordinal)).ToList();
            summary.AppendLine(CultureInfo.InvariantCulture, $"exit sites: {sites.Count}");
            summary.AppendLine(CultureInfo.InvariantCulture, $"  validity path: {sites.Count(line => line.Contains("\tvalidity\t", StringComparison.Ordinal))}, other: {sites.Count(line => line.Contains("\tother\t", StringComparison.Ordinal))}");
            summary.AppendLine(CultureInfo.InvariantCulture, $"  empty region: validity {sites.Count(line => line.Contains("\tvalidity\t", StringComparison.Ordinal) && line.Contains("\tregion=0\t", StringComparison.Ordinal))}, other {sites.Count(line => line.Contains("\tother\t", StringComparison.Ordinal) && line.Contains("\tregion=0\t", StringComparison.Ordinal))}");
            await File.WriteAllTextAsync(outFile, summary + string.Join("\n", ordered) + "\n", TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static async Task ProbeAsync(string target, string? detail, ConcurrentQueue<(string Sort, string Line)> lines)
        {
            if (!MSBuildLocator.IsRegistered)
            {
                MSBuildLocator.RegisterDefaults();
            }

            var cancellation = TestContext.Current.CancellationToken;
            var root = Path.GetDirectoryName(Path.GetFullPath(target)) ?? string.Empty;
            var targetsFile = WorkspaceReport.WriteInjectTargetsFile(includeAnalyzer: false);
            try
            {
                var properties = WorkspaceReport.CreateWorkspaceProperties(treatWarningsAsErrorsFalse: false, targetsFile);
                using var workspace = MSBuildWorkspace.Create(properties);
                var isProject = target.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase);
                var solution = isProject
                    ? (await workspace.OpenProjectAsync(target, progress: null, cancellation).ConfigureAwait(true)).Solution
                    : await workspace.OpenSolutionAsync(target, progress: null, cancellation).ConfigureAwait(true);
                var compilations = new Dictionary<ProjectId, Compilation>();
                var visited = new HashSet<string>(StringComparer.Ordinal);
                foreach (var project in WorkspaceReport.OrderByDependencies(solution))
                {
                    if (project.FilePath is not { } file)
                    {
                        continue;
                    }

                    var prepared = await WorkspaceReport.PrepareProjectAsync(project, solution, compilations, properties, forceTargets: true, needTfm: false, cancellation).ConfigureAwait(true);
                    if (prepared is not { } ready)
                    {
                        continue;
                    }

                    compilations[project.Id] = ready.Compilation;
                    if ((isProject && !string.Equals(Path.GetFullPath(file), Path.GetFullPath(target), StringComparison.Ordinal))
                        || (ready.Build.IsTestProject && !ready.Build.IsPackable)
                        || !visited.Add(file))
                    {
                        continue;
                    }

                    var analyzer = new ProbeAnalyzer(root, detail, lines);
                    var diagnostics = await ready.Compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(analyzer), new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, ready.Options))
                        .GetAnalyzerDiagnosticsAsync(cancellation).ConfigureAwait(true);
                    UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
                    lines.Enqueue(("~" + file, "  project " + Path.GetFileName(file) + ": analyzer diagnostics " + diagnostics.Length.ToString(CultureInfo.InvariantCulture) + (diagnostics.Length > 0 ? " first: " + diagnostics[0].GetMessage(CultureInfo.InvariantCulture)[..Math.Min(200, diagnostics[0].GetMessage(CultureInfo.InvariantCulture).Length)] : string.Empty)));
                }
            }
            finally
            {
                WorkspaceReport.DeleteIfExists(targetsFile);
            }

        }

        // The reduced loop of ResearchGuidanceFormulaSearch.Variation.cs:240: what the product computes for its break.
        [Fact]
        public async Task PrintsTheRegionOfTheReducedVariationLoopAsync()
        {
            var outFile = Environment.GetEnvironmentVariable("UGG_PROBE_C_OUT");
            const string Source =
                "class V\n{\n"
                + "    private int _n;\n"
                + "    private static int DrawMove() => 1;\n"
                + "    private void WithBudgetField() { var opened = 0; for (var attempt = 0; opened < _n && attempt < _n * 8; attempt++) { var move = DrawMove(); if (move < 0) break; opened++; } }\n"
                + "    private void NoLoopVariable() { var opened = 0; for (; opened < _n;) { var move = DrawMove(); if (move < 0) break; opened++; } }\n"
                + "}\n";
            var report = new StringBuilder();
            report.AppendLine("DrawMove body: private static int DrawMove() => 1;  (no parameter, no field read: reads no input)");
            var compilation = Harness.AnalyzerHarness.Compile(Harness.HarnessOptions.Default, Source);
            var tree = compilation.SyntaxTrees[0];
            var model = compilation.GetSemanticModel(tree);
            foreach (var method in (await tree.GetRootAsync(TestContext.Current.CancellationToken).ConfigureAwait(true)).DescendantNodes().OfType<MethodDeclarationSyntax>().Where(candidate => candidate.Identifier.Text.StartsWith("With", StringComparison.Ordinal) || candidate.Identifier.Text.StartsWith("No", StringComparison.Ordinal)))
            {
                var body = model.GetOperation(method, TestContext.Current.CancellationToken)!;
                var conditional = body.DescendantsAndSelf().OfType<IConditionalOperation>().First(candidate => candidate.Syntax is IfStatementSyntax);
                report.AppendLine(method.Identifier.Text + ": the break at " + conditional.Syntax.GetLocation().GetLineSpan().StartLinePosition + ", region:");
                foreach (var item in GuardWalker.RegionOf(conditional))
                {
                    report.AppendLine("    " + item.Kind + " | " + item.Syntax.ToString().ReplaceLineEndings(" "));
                }
            }

            TestContext.Current.TestOutputHelper?.WriteLine(report.ToString());
            if (!string.IsNullOrEmpty(outFile))
            {
                await File.WriteAllTextAsync(outFile, report.ToString(), TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
        }

        private sealed class ProbeAnalyzer : DiagnosticAnalyzer
        {
            private readonly string _root;
            private readonly string? _detail;
            private readonly ConcurrentQueue<(string Sort, string Line)> _lines;

            public ProbeAnalyzer(string root, string? detail, ConcurrentQueue<(string Sort, string Line)> lines)
            {
                _root = root;
                _detail = detail;
                _lines = lines;
            }

            // A descriptor of UGG itself, never reported: a project's editorconfig that switches other IDs off would skip the analyzer otherwise.
            public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(UggDescriptors.SkipWithoutOverride);

            public override void Initialize(AnalysisContext context)
            {
                context.EnableConcurrentExecution();
                context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
                context.RegisterOperationBlockAction(Analyze);
            }

            private void Analyze(OperationBlockAnalysisContext context)
            {
                foreach (var block in context.OperationBlocks)
                {
                    foreach (var operation in block.DescendantsAndSelf().OfType<IConditionalOperation>().Where(candidate => candidate.Syntax is IfStatementSyntax))
                    {
                        var exit = GuardWalker.SkipExitOf(operation.WhenTrue) ?? GuardWalker.SkipExitOf(operation.WhenFalse);
                        if (exit is null)
                        {
                            continue;
                        }

                        var region = GuardWalker.RegionOf(operation);
                        var span = operation.Syntax.GetLocation().GetLineSpan();
                        var path = Path.GetRelativePath(_root, span.Path).Replace('\\', '/');
                        var where = path + ":" + (span.StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture) + ":" + (span.StartLinePosition.Character + 1).ToString(CultureInfo.InvariantCulture);
                        var validity = ValidityTests.HoldsValidityTest(operation.Condition);
                        var condition = ((IfStatementSyntax)operation.Syntax).Condition.ToString().ReplaceLineEndings(" ");
                        var calls = operation.Condition.Syntax.DescendantNodesAndSelf().Any(node => node is InvocationExpressionSyntax or ObjectCreationExpressionSyntax)
                            ? "call"
                            : operation.Condition.Syntax.DescendantNodesAndSelf().Any(node => node is MemberAccessExpressionSyntax or ElementAccessExpressionSyntax)
                                ? "member-access"
                                : "locals-params-literals-operators";
                        _lines.Enqueue((where, $"{where}\t{(validity ? "validity" : "other")}\t{exit}\tregion={region.Count}\t{calls}\t{condition}"));
                        if (_detail is not null && path.Contains(_detail, StringComparison.Ordinal))
                        {
                            foreach (var item in region)
                            {
                                var text = item.Syntax.ToString().ReplaceLineEndings(" ").Trim();
                                _lines.Enqueue((where + "~" + item.Syntax.SpanStart.ToString("D8", CultureInfo.InvariantCulture), "  region: " + item.Kind + " | " + (text.Length > 140 ? text[..140] : text)));
                            }
                        }
                    }
                }
            }
        }
    }
}
