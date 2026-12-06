using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Baseline;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>
    /// The last step. At the end of the compilation it applies the baseline (spec 9), reports stale and incomplete
    /// overrides (spec 5), and prints the summary line (spec 13).
    /// </summary>
    internal static class Finish
    {
        /// <summary>Applies the baseline, reports override problems and prints the summary line.</summary>
        public static void Run(CompilationAnalysisContext context, UggCompilationState state)
        {
            var counts = ApplyBaseline(context, state);
            ReportOverrideProblems(context, state);
            ReportSummary(context, state, counts);
        }

        private static NarrowingCounts ApplyBaseline(CompilationAnalysisContext context, UggCompilationState state)
        {
            var file = state.Options.AdditionalFiles.FirstOrDefault(IsBaselineFile);
            var text = file?.GetText(context.CancellationToken);
            var entries = new Dictionary<BaselineEntry, int>();
            var lineCount = text?.Lines.Count ?? 0;
            for (var i = 0; i < lineCount; i++)
            {
                var entry = text is null ? null : BaselineEntry.Parse(text.Lines[i].ToString());
                if (entry is not null)
                {
                    if (!entries.ContainsKey(entry))
                    {
                        entries.Add(entry, i);
                    }
                }
            }

            var matched = new bool[lineCount];
            var counters = new Dictionary<BaselineEntry, int>();
            var counts = new NarrowingCounts();
            foreach (var diagnostic in InSourceOrder(state.Sink.Deferred().Where(d => !IsSubsumed(d, state))))
            {
                var key = KeyOf(diagnostic, file?.Path);
                counters.TryGetValue(key, out var ordinal);
                counters[key] = ordinal + 1;
                if (entries.TryGetValue(key with { Ordinal = ordinal }, out var line))
                {
                    matched[line] = true;
                    counts.AddBaselined(diagnostic.Id);
                }
                else
                {
                    counts.AddReported(diagnostic.Id);
                    context.ReportDiagnostic(diagnostic);
                }
            }

            if (file is not null && text is not null)
            {
                for (var i = 0; i < lineCount; i++)
                {
                    var line = text.Lines[i];
                    if (!matched[i] && !string.IsNullOrWhiteSpace(line.ToString()))
                    {
                        context.ReportDiagnostic(Diagnostic.Create(
                            UggDescriptors.StaleBaselineEntry,
                            Location.Create(file.Path, line.Span, text.Lines.GetLinePositionSpan(line.Span)),
                            "This baseline entry matches no guard or drop. Delete the line."));
                    }
                }
            }

            return counts;
        }

        // A guard whose bound is a literal gets the limits error instead (spec 20.5, one cause, one error).
        private static bool IsSubsumed(Diagnostic diagnostic, UggCompilationState state) =>
            DiagnosticIds.IsGuardNarrowing(diagnostic.Id) && state.IsSubsumedGuard(diagnostic);

        private static bool IsBaselineFile(AdditionalText file)
        {
            var path = file.Path.Replace('\\', '/');
            return string.Equals(path.Substring(path.LastIndexOf('/') + 1), BuildProperties.BaselineFileName, StringComparison.OrdinalIgnoreCase);
        }

        private static IEnumerable<Diagnostic> InSourceOrder(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics
                .OrderBy(d => d.Location.SourceTree?.FilePath ?? string.Empty, StringComparer.Ordinal)
                .ThenBy(d => d.Location.SourceSpan.Start);

        /// <summary>The baseline entry a deferred diagnostic would match, with ordinal 0.</summary>
        private static BaselineEntry KeyOf(Diagnostic diagnostic, string? baselinePath)
        {
            var treePath = diagnostic.Location.SourceTree?.FilePath ?? string.Empty;
            var path = baselinePath is null ? treePath.Replace('\\', '/') : BaselineEntry.RelativePath(baselinePath, treePath);
            return new BaselineEntry(
                path,
                PropertyOf(diagnostic, DiagnosticProperties.BaselineMember),
                PropertyOf(diagnostic, DiagnosticProperties.BaselineKind),
                PropertyOf(diagnostic, DiagnosticProperties.BaselineConditionHash),
                0);
        }

        private static string PropertyOf(Diagnostic diagnostic, string key) =>
            diagnostic.Properties.TryGetValue(key, out var value) ? value ?? string.Empty : string.Empty;

        private static void ReportOverrideProblems(CompilationAnalysisContext context, UggCompilationState state)
        {
            var blocks = state.Overrides.AllBlocks();
            foreach (var block in blocks)
            {
                var location = Location.Create(block.Tree, block.HeaderSpan);
                foreach (var id in block.Ids)
                {
                    var problem = ProblemOf(block, id);
                    if (problem is not null)
                    {
                        context.ReportDiagnostic(Diagnostic.Create(UggDescriptors.StaleOverride, location, problem));
                    }
                }
            }

            foreach (var block in blocks)
            {
                var location = Location.Create(block.Tree, block.HeaderSpan);
                foreach (var missing in block.MissingLines())
                {
                    var message = string.Format(
                        CultureInfo.InvariantCulture,
                        "The override names {0} but lacks the line(s): {1}.",
                        missing.Key,
                        string.Join(", ", missing.Value));
                    context.ReportDiagnostic(Diagnostic.Create(UggDescriptors.OverrideMissingLine, location, message));
                }
            }
        }

        private static string? ProblemOf(OverrideBlock block, string id)
        {
            if (UggDescriptors.Find(id) is null)
            {
                return string.Format(CultureInfo.InvariantCulture, "The override names an unknown ID ('{0}').", id);
            }

            if (!UggDiagnosticSink.IsOverridable(id))
            {
                return string.Format(CultureInfo.InvariantCulture, "The override names {0}, an ID that can't be overridden.", id);
            }

            return block.IsUsed(id)
                ? null
                : string.Format(CultureInfo.InvariantCulture, "The override names {0}, but no {0} is reported at this statement.", id);
        }

        /// <summary>The narrowings of a project by tier: reported, and matched by the baseline (spec 13).</summary>
        private sealed class NarrowingCounts
        {
            public int ReportedLoud { get; private set; }

            public int ReportedSilent { get; private set; }

            public int BaselinedLoud { get; private set; }

            public int BaselinedSilent { get; private set; }

            public void AddReported(string id)
            {
                if (DiagnosticIds.IsLoud(id))
                {
                    ReportedLoud++;
                }
                else
                {
                    ReportedSilent++;
                }
            }

            public void AddBaselined(string id)
            {
                if (DiagnosticIds.IsLoud(id))
                {
                    BaselinedLoud++;
                }
                else
                {
                    BaselinedSilent++;
                }
            }
        }

        private static void ReportSummary(CompilationAnalysisContext context, UggCompilationState state, NarrowingCounts counts)
        {
            var overrides = state.Sink.OverrideCounts
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => pair.Key + " x" + pair.Value.ToString(CultureInfo.InvariantCulture))
                .ToList();
            var boundaries = state.Boundaries.Keys.OrderBy(name => name, StringComparer.Ordinal).ToList();
            var notAnalyzed = state.Compilation.SyntaxTrees.Count(tree => !state.IsAnalyzed(tree));
            var dialHits = state.Dials.Describe(state.Facts.ExhaustedRequests);
            var message = string.Format(
                CultureInfo.InvariantCulture,
<<<<<<< HEAD
                "UnnecessaryGuardGuard: narrowings: loud {0}, silent {1}; baseline loud {2}, silent {3}; overrides {4}; boundaries {5}{6}; generator files not analyzed {7}.",
                counts.ReportedLoud,
                counts.ReportedSilent,
                counts.BaselinedLoud,
                counts.BaselinedSilent,
=======
                "UnnecessaryGuardGuard: baseline {0} {1}, {2} {3}; overrides {4}; boundaries {5}{6}; generator files not analyzed {7}{8}.",
                guards,
                guards == 1 ? "guard" : "guards",
                drops,
                drops == 1 ? "drop" : "drops",
>>>>>>> origin/dev
                overrides.Count == 0 ? "none" : string.Join(", ", overrides),
                boundaries.Count,
                boundaries.Count == 0 ? string.Empty : " (" + string.Join(", ", boundaries) + ")",
                notAnalyzed,
                dialHits.Length == 0 ? string.Empty : "; " + dialHits);
            context.ReportDiagnostic(Diagnostic.Create(UggDescriptors.Summary, Location.None, message));
        }
    }
}
