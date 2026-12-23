using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Overrides
{
    /// <summary>
    /// A finding on the whole project has no file: the strictest of what .editorconfig says for the project's files counts.
    /// UGG4003 for a project without Nullable stands for them all.
    /// </summary>
    public sealed class ProjectWideSeverityTests
    {
        private const string Category = "dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.severity = ";

        private const string Id = "dotnet_diagnostic.UGG4003.severity = ";

        [Theory]
        [InlineData(Category + "error", Category + "error", DiagnosticSeverity.Error)]
        [InlineData(Category + "suggestion", Category + "suggestion", DiagnosticSeverity.Info)]
        [InlineData(Category + "none", Category + "none", null)]
        [InlineData(Id + "error", Id + "error", DiagnosticSeverity.Error)]
        [InlineData(Id + "none", Id + "none", null)]
        // Trees that disagree: the strictest, and a tree that says nothing counts at the default, a warning.
        [InlineData(Category + "none", Category + "error", DiagnosticSeverity.Error)]
        [InlineData(Category + "none", Category + "suggestion", DiagnosticSeverity.Info)]
        [InlineData(Category + "none", "", DiagnosticSeverity.Warning)]
        [InlineData(Category + "error", "", DiagnosticSeverity.Error)]
        [InlineData(Id + "suggestion", Category + "error", DiagnosticSeverity.Error)]
        public async Task TheStrictestSettingOfTheFilesCounts(string first, string second, DiagnosticSeverity? expected)
        {
            var parse = new CSharpParseOptions(LanguageVersion.Latest);
            var trees = new[]
            {
                CSharpSyntaxTree.ParseText("public static class A { }", parse, path: "/src/File0.cs"),
                CSharpSyntaxTree.ParseText("public static class B { }", parse, path: "/src/File1.cs"),
            };
            var set = AnalyzerConfigSet.Create(new[]
            {
                AnalyzerConfig.Parse("root = true\n[File0.cs]\n" + first + "\n[File1.cs]\n" + second + "\n", "/src/.editorconfig"),
            });
            var results = trees.ToDictionary(static tree => tree, tree => set.GetOptionsForSourcePath(tree.FilePath));
            var options = HarnessOptions.Default with { Nullable = NullableContextOptions.Disable };
            var compiled = AnalyzerHarness.Compile(options, "public static class A { }");
            var compilation = CSharpCompilation.Create(
                "TestAssembly",
                trees,
                compiled.References,
                ((CSharpCompilationOptions)compiled.Options).WithSyntaxTreeOptionsProvider(new PerTree(results)));
            var build = AnalyzerHarness.AnalyzerOptionsFor(compilation, options).AnalyzerConfigOptionsProvider;
            var analyzerOptions = new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, new PerFile(build, results));
            var diagnostics = await compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer()), analyzerOptions)
                .GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(true);

            AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
            var found = diagnostics.Where(static d => d.Id == "UGG4003" && d.Location == Location.None).Select(static d => (DiagnosticSeverity?)d.Severity).ToList();
            Assert.Equal(expected is null ? new List<DiagnosticSeverity?>() : new List<DiagnosticSeverity?> { expected }, found);
        }

        private sealed class PerTree : SyntaxTreeOptionsProvider
        {
            private readonly Dictionary<SyntaxTree, AnalyzerConfigOptionsResult> _files;

            public PerTree(Dictionary<SyntaxTree, AnalyzerConfigOptionsResult> files) => _files = files;

            public override GeneratedKind IsGenerated(SyntaxTree tree, CancellationToken cancellationToken) => GeneratedKind.Unknown;

            public override bool TryGetDiagnosticValue(SyntaxTree tree, string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity)
            {
                severity = ReportDiagnostic.Default;
                return _files.TryGetValue(tree, out var result) && result.TreeOptions.TryGetValue(diagnosticId, out severity);
            }

            public override bool TryGetGlobalDiagnosticValue(string diagnosticId, CancellationToken cancellationToken, out ReportDiagnostic severity)
            {
                severity = ReportDiagnostic.Default;
                return false;
            }
        }

        private sealed class PerFile : AnalyzerConfigOptionsProvider
        {
            private readonly AnalyzerConfigOptionsProvider _build;
            private readonly Dictionary<SyntaxTree, AnalyzerConfigOptionsResult> _files;

            public PerFile(AnalyzerConfigOptionsProvider build, Dictionary<SyntaxTree, AnalyzerConfigOptionsResult> files)
            {
                _build = build;
                _files = files;
            }

            public override AnalyzerConfigOptions GlobalOptions => _build.GlobalOptions;

            public override AnalyzerConfigOptions GetOptions(SyntaxTree tree) =>
                new Merged(_files[tree].AnalyzerOptions, _build.GetOptions(tree));

            public override AnalyzerConfigOptions GetOptions(AdditionalText textFile) => _build.GetOptions(textFile);
        }

        private sealed class Merged : AnalyzerConfigOptions
        {
            private readonly ImmutableDictionary<string, string> _file;
            private readonly AnalyzerConfigOptions _build;

            public Merged(ImmutableDictionary<string, string> file, AnalyzerConfigOptions build)
            {
                _file = file;
                _build = build;
            }

            public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) =>
                _file.TryGetValue(key, out value) || _build.TryGetValue(key, out value);
        }
    }
}
