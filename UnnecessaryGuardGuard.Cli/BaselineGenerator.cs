using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Baseline;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Runs the analyzer over a compilation and makes the baseline lines from its UGG3001 and UGG3002 findings (spec 9).</summary>
    internal static class BaselineGenerator
    {
        /// <summary>
        /// The baseline lines for the compilation, in the order the analyzer's baseline step counts them: by file path,
        /// then by position. Paths are relative to the folder of <paramref name="baselineFilePath"/>.
        /// </summary>
        public static async Task<ImmutableArray<string>> GenerateAsync(
            Compilation compilation,
            IEnumerable<string> compileItemPaths,
            bool isPackable,
            bool isTestProject,
            string baselineFilePath,
            CancellationToken cancellationToken)
        {
            var provider = new ProjectOptionsProvider(isPackable, isTestProject, compileItemPaths);
            var options = new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty, provider);
            var withAnalyzers = compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer()), options);
            var diagnostics = await withAnalyzers.GetAnalyzerDiagnosticsAsync(cancellationToken).ConfigureAwait(false);
            return Lines(diagnostics, baselineFilePath);
        }

        /// <summary>The baseline lines of the UGG3001 and UGG3002 diagnostics among <paramref name="diagnostics"/>.</summary>
        public static ImmutableArray<string> Lines(IEnumerable<Diagnostic> diagnostics, string baselineFilePath)
        {
            var sites = diagnostics
                .Where(d => string.Equals(d.Id, DiagnosticIds.GuardWithoutOverride, StringComparison.Ordinal)
                    || string.Equals(d.Id, DiagnosticIds.DropWithoutOverride, StringComparison.Ordinal))
                .OrderBy(d => d.Location.SourceTree?.FilePath ?? string.Empty, StringComparer.Ordinal)
                .ThenBy(d => d.Location.SourceSpan.Start);
            var counters = new Dictionary<BaselineEntry, int>();
            var lines = ImmutableArray.CreateBuilder<string>();
            foreach (var diagnostic in sites)
            {
                var key = KeyOf(diagnostic, baselineFilePath);
                counters.TryGetValue(key, out var ordinal);
                counters[key] = ordinal + 1;
                lines.Add((key with { Ordinal = ordinal }).Format());
            }

            return lines.ToImmutable();
        }

        private static BaselineEntry KeyOf(Diagnostic diagnostic, string baselineFilePath) => new(
            BaselineEntry.RelativePath(baselineFilePath, diagnostic.Location.SourceTree?.FilePath ?? string.Empty),
            PropertyOf(diagnostic, DiagnosticProperties.BaselineMember),
            PropertyOf(diagnostic, DiagnosticProperties.BaselineKind),
            PropertyOf(diagnostic, DiagnosticProperties.BaselineConditionHash),
            0);

        private static string PropertyOf(Diagnostic diagnostic, string key) =>
            diagnostic.Properties.TryGetValue(key, out var value) ? value ?? string.Empty : string.Empty;
    }
}
