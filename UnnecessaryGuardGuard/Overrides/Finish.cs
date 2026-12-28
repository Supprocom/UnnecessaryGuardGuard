using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>
    /// The last step. At the end of the compilation it reports the narrowings no override covered and no other error stands
    /// for, reports stale and incomplete overrides (spec 5), and prints the summary line (spec 13).
    /// </summary>
    internal static class Finish
    {
        private static readonly char[] IdSeparator = { ',' };

        /// <summary>Reports the narrowings and the override problems, and prints the summary line.</summary>
        public static void Run(CompilationAnalysisContext context, UggCompilationState state)
        {
            var counts = ReportNarrowings(context, state);
            ReportOverrideProblems(context, state);
            var (unfinished, dialHits) = ReportDialHits(state);
            ReportSummary(context, state, counts, unfinished, dialHits);
        }

        private static NarrowingCounts ReportNarrowings(CompilationAnalysisContext context, UggCompilationState state)
        {
            var counts = new NarrowingCounts();
            foreach (var pending in state.PendingClamps)
            {
                if (pending.ClampedProperties.Any(property => Limits.ConfigurationTypes.IsPropertyOf(property, state.ConfigurationTypes)))
                {
                    state.SiteObserver?.Invoke(new NarrowingSite(pending.Diagnostic, "not reported: traced by its own meaning", Guards.TraceRule.ConfigurationLimit));
                }
                else
                {
                    state.Sink.Report(pending.Diagnostic, context.ReportDiagnostic);
                }
            }

            foreach (var diagnostic in InSourceOrder(state.Sink.Deferred()))
            {
                if (IsSubsumed(diagnostic, state) || state.IsThrownAway(diagnostic))
                {
                    state.SiteObserver?.Invoke(new NarrowingSite(
                        diagnostic,
                        state.IsThrownAway(diagnostic) ? "not reported: UGG8001 reports this exit"
                        : state.IsClassOneGuard(diagnostic.Location) ? "not reported: Class 1 reports this guard"
                        : "not reported: a limits error stands for it"));
                    continue;
                }

                counts.Add(diagnostic);
                var reported = state.Sink.ReportDeferred(diagnostic, context.ReportDiagnostic);
                state.SiteObserver?.Invoke(new NarrowingSite(diagnostic, "reported as " + SeverityWord(reported.Severity) + (diagnostic.Properties.ContainsKey(DiagnosticProperties.SiteCapReached) ? "; cap reached" : string.Empty)));
            }

            if (state.SiteObserver is { } observer)
            {
                foreach (var diagnostic in InSourceOrder(state.Sink.Overridden()))
                {
                    observer(new NarrowingSite(diagnostic, "overridden"));
                }
            }

            return counts;
        }

        // A guard whose bound is a literal gets the limits error instead, and a guard Class 1 reported gets only that
        // (spec 20.5, one cause, one error).
        private static bool IsSubsumed(Diagnostic diagnostic, UggCompilationState state) =>
            (DiagnosticIds.IsGuardNarrowing(diagnostic.Id) && state.IsSubsumedGuard(diagnostic))
            || (DiagnosticIds.IsNarrowing(diagnostic.Id) && state.IsClassOneGuard(diagnostic.Location));

        private static string SeverityWord(DiagnosticSeverity severity) => severity switch
        {
            DiagnosticSeverity.Error => "error",
            DiagnosticSeverity.Warning => "warning",
            DiagnosticSeverity.Info or DiagnosticSeverity.Hidden => "suggestion",
            _ => throw new System.Diagnostics.UnreachableException(),
        };

        private static IEnumerable<Diagnostic> InSourceOrder(IEnumerable<Diagnostic> diagnostics) =>
            diagnostics
                .OrderBy(d => d.Location.SourceTree?.FilePath ?? string.Empty, StringComparer.Ordinal)
                .ThenBy(d => d.Location.SourceSpan.Start)
                .ThenBy(d => d.Id, StringComparer.Ordinal);

        private static void ReportOverrideProblems(CompilationAnalysisContext context, UggCompilationState state)
        {
            foreach (var header in state.Overrides.MisplacedHeaders())
            {
                if (state.IsTestProjectOnly && !NamesTestProjectFinding(header))
                {
                    continue;
                }

                var problem = header.AfterCode
                    ? "This override header covers nothing: it stands after code on its line. Put the comment on its own lines directly above the statement."
                    : header.Second
                    ? "This override header covers nothing: a comment block has one header. Put its ID on the first line, after the other one, with a comma between them."
                    : "This override header covers nothing, because it isn't the first line of its comment. Make it the first line, directly above the code, or delete it.";
                state.Sink.Report(Diagnostic.Create(UggDescriptors.StaleOverride, Location.Create(header.Tree, header.Span), problem), context.ReportDiagnostic);
            }

            ReportBlockProblems(context, state, state.Overrides.AllBlocks());
        }

        private static void ReportBlockProblems(CompilationAnalysisContext context, UggCompilationState state, IReadOnlyList<OverrideBlock> blocks)
        {
            foreach (var block in blocks)
            {
                var location = Location.Create(block.Tree, block.HeaderSpan);
                foreach (var id in block.Ids)
                {
                    if (state.IsTestProjectOnly && !DiagnosticIds.IsTestProjectFinding(id))
                    {
                        continue;
                    }

                    // At an exit UGG8001 reports, an override of the narrowing it stands for is not stale: only UGG8001 is reported there.
                    var answered = block.Target is { } target && state.IsThrownAway(id, block.Tree, target.Start);
                    var problem = answered ? null : ProblemOf(block, id);
                    if (problem is not null)
                    {
                        state.Sink.Report(Diagnostic.Create(UggDescriptors.StaleOverride, location, problem), context.ReportDiagnostic);
                    }
                }
            }

            foreach (var block in blocks)
            {
                var location = Location.Create(block.Tree, block.HeaderSpan);
                foreach (var missing in block.MissingLines())
                {
                    if (state.IsTestProjectOnly && !DiagnosticIds.IsTestProjectFinding(missing.Key))
                    {
                        continue;
                    }

                    var message = string.Format(
                        CultureInfo.InvariantCulture,
                        "The override for {0} lacks the line(s): {1}. Add them to the comment.",
                        missing.Key,
                        string.Join(", ", missing.Value));
                    state.Sink.Report(Diagnostic.Create(UggDescriptors.OverrideMissingLine, location, message), context.ReportDiagnostic);
                }
            }
        }

        private static bool NamesTestProjectFinding(MisplacedHeader header)
        {
            var text = header.Tree.GetText().ToString(header.Span);
            return text.StartsWith(OverrideParser.HeaderPrefix, StringComparison.Ordinal)
                && text.Substring(OverrideParser.HeaderPrefix.Length).Split(IdSeparator).Any(part => DiagnosticIds.IsTestProjectFinding(part.Trim()));
        }

        private static string? ProblemOf(OverrideBlock block, string id)
        {
            if (UggDescriptors.Find(id) is null)
            {
                return string.Format(CultureInfo.InvariantCulture, "The override names an unknown ID ('{0}'). Correct the ID in the comment, or delete the comment.", id);
            }

            if (!UggDiagnosticSink.IsOverridable(id))
            {
                return string.Format(CultureInfo.InvariantCulture, "The override names {0}, an ID that can't be overridden. Delete that ID from the comment.", id);
            }

            if (block.Misplaced)
            {
                return string.Format(CultureInfo.InvariantCulture, "This override for {0} covers nothing, because it isn't the first line of its comment. Make it the first line, directly above the code, or delete it.", id);
            }

            return block.IsUsed(id)
                ? null
                : string.Format(CultureInfo.InvariantCulture, "The override names {0}, but no {0} is reported at this statement. Delete the override. If the code now leaves a trace or the guard is gone, the override is no longer needed.", id);
        }

        /// <summary>The traceless narrowings reported in a project, by kind (spec 13).</summary>
        private sealed class NarrowingCounts
        {
            private readonly SortedDictionary<string, int> _byKind = new(StringComparer.Ordinal);

            public void Add(Diagnostic diagnostic)
            {
                var kind = diagnostic.Properties.TryGetValue(DiagnosticProperties.SiteKind, out var name) ? name ?? string.Empty : string.Empty;
                _byKind[kind] = _byKind.TryGetValue(kind, out var count) ? count + 1 : 1;
            }

            public int CountOf(string kind) => _byKind.TryGetValue(kind, out var count) ? count : 0;

            public string Describe() => ListOf(_byKind);
        }

        private static string ListOf(IEnumerable<KeyValuePair<string, int>> counts)
        {
            var parts = counts.Select(pair => pair.Key + " " + pair.Value.ToString(CultureInfo.InvariantCulture)).ToList();
            return parts.Count == 0 ? "none" : string.Join(", ", parts);
        }

        /// <summary>The line every report that reads a summary prints when a dial stopped the analysis of a method: the findings are incomplete.</summary>
        internal static string CouldNotFinish(int methods) =>
            string.Format(CultureInfo.InvariantCulture, "UGG couldn't finish {0} method(s); the findings are incomplete.", methods);

        // Lists every place a dial was hit to the site observer (ugg report --sites), in source order, and returns how many distinct members it
        // left unfinished.
        private static (int Unfinished, string Dials) ReportDialHits(UggCompilationState state)
        {
            // A depth cut leaves what lies below it unproven, not dropped; its row names the cap and its setting, so it is listed and counted but not "unfinished" (Overwatch ruling, 19 Dec).
            var members = new HashSet<string>(StringComparer.Ordinal);
            var rows = new List<(DialHit Hit, string Member)>();
            foreach (var hit in state.Dials.Sites)
            {
                var model = state.GetSemanticModel(hit.Tree);
                var symbol = model.GetDeclaredSymbol(hit.Tree.GetRoot().FindNode(hit.Span)) ?? model.GetEnclosingSymbol(hit.Span.Start);
                var member = symbol is null ? hit.Tree.FilePath : ((symbol as IMethodSymbol)?.AssociatedSymbol ?? symbol).ToDisplayString();
                if (hit.Kind is not DialKind.CrossMethodDepth)
                {
                    members.Add(member);
                }

                rows.Add((hit, member));
            }

            if (state.SiteObserver is { } observer)
            {
                foreach (var (hit, member) in rows
                    .OrderBy(row => row.Hit.Tree.FilePath, StringComparer.Ordinal)
                    .ThenBy(row => row.Hit.Span.Start)
                    .ThenBy(row => row.Hit.Kind))
                {
                    var properties = System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.SiteMember, member);
                    var diagnostic = Diagnostic.Create(UggDescriptors.Summary, hit.Location, additionalLocations: null, properties: properties, "dial hit");
                    observer(new NarrowingSite(
                        diagnostic,
                        string.Format(CultureInfo.InvariantCulture, "dial hit: {0}; the limit in force is {1} ({2})", hit.DialName, hit.Limit, hit.LimitKey),
                        "dial:" + hit.DialName,
                        hit));
                }
            }

            return (members.Count, DescribeDialHits(rows));
        }

        // One unit per dial: the hit sites the listing names, one row each. "couldn't finish n method(s)" counts the members those hits are in.
        private static string DescribeDialHits(List<(DialHit Hit, string Member)> rows)
        {
            var parts = new List<string>();
            foreach (var (kind, label) in DialLabels)
            {
                var count = rows.Count(row => row.Hit.Kind == kind);
                if (count > 0)
                {
                    parts.Add(label + " " + count.ToString(CultureInfo.InvariantCulture));
                }
            }

            return parts.Count == 0 ? string.Empty : "dial hits: " + string.Join(", ", parts);
        }

        private static readonly (DialKind Kind, string Label)[] DialLabels =
        {
            (DialKind.ClassOneSteps, "class-1 steps"),
            (DialKind.PathCap, "path cap"),
            (DialKind.CrossMethodBudget, "cross-method"),
            (DialKind.CrossMethodDepth, "cross-method depth"),
            (DialKind.RefinementDepth, "refinement depth"),
            (DialKind.NonConvergence, "non-convergence"),
        };

        private static void ReportSummary(CompilationAnalysisContext context, UggCompilationState state, NarrowingCounts counts, int unfinished, string dialHits)
        {
            if (state.IsTestProjectOnly)
            {
                ReportTestProjectSummary(context, state, counts, unfinished);
                return;
            }

            var overrides = state.Sink.OverrideCounts
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => pair.Key + " x" + pair.Value.ToString(CultureInfo.InvariantCulture))
                .ToList();
            var boundaries = state.Boundaries.Keys.OrderBy(name => name, StringComparer.Ordinal).ToList();
            var notAnalyzed = state.Compilation.SyntaxTrees.Count(tree => !state.IsAnalyzed(tree));
            var message = string.Format(
                CultureInfo.InvariantCulture,
                "UnnecessaryGuardGuard: silent narrowings reported: {0}; narrowings that leave a record: {1}; assertions: {2}; overrides: {3}; boundaries: {4}{5}; generated files not analyzed: {6}{7}.",
                counts.Describe(),
                ListOf(state.TracedCounts.OrderBy(pair => pair.Key, StringComparer.Ordinal)),
                state.AssertionCount,
                overrides.Count == 0 ? "none" : string.Join(", ", overrides),
                boundaries.Count,
                boundaries.Count == 0 ? string.Empty : " (" + string.Join(", ", boundaries) + ")",
                notAnalyzed,
                (dialHits.Length == 0 ? string.Empty : "; " + dialHits) + "; " + state.DescribeLimits());
            if (unfinished > 0)
            {
                message += " " + CouldNotFinish(unfinished);
            }

            var unreported = Guards.UnreportedGuardCounter.Count(state.Compilation, state.IsAnalyzed, ReportedBy(state.Sink.ReportedNeverFires()));
            var properties = UnreportedProperties(unreported);
            if (state.Policy.Apply(Diagnostic.Create(UggDescriptors.Summary, Location.None, additionalLocations: null, properties: properties, message)) is { } summary)
            {
                context.ReportDiagnostic(summary);
            }
        }

        private static void ReportTestProjectSummary(CompilationAnalysisContext context, UggCompilationState state, NarrowingCounts counts, int unfinished)
        {
            var overrides = state.Sink.OverrideCounts
                .Where(pair => DiagnosticIds.IsTestProjectFinding(pair.Key))
                .OrderBy(pair => pair.Key, StringComparer.Ordinal)
                .Select(pair => pair.Key + " x" + pair.Value.ToString(CultureInfo.InvariantCulture))
                .ToList();
            var message = string.Format(
                CultureInfo.InvariantCulture,
                "UnnecessaryGuardGuard: test project, checked only for silent skips and swallowed exceptions: skip {0}, swallow {1}; overrides: {2}.",
                counts.CountOf("skip"),
                counts.CountOf("swallow"),
                overrides.Count == 0 ? "none" : string.Join(", ", overrides));
            if (unfinished > 0)
            {
                message += " " + CouldNotFinish(unfinished);
            }

            if (state.Policy.Apply(Diagnostic.Create(UggDescriptors.Summary, Location.None, message)) is { } summary)
            {
                context.ReportDiagnostic(summary);
            }
        }

        private static ImmutableDictionary<string, string?> UnreportedProperties(Guards.UnreportedGuards unreported) =>
            ImmutableDictionary<string, string?>.Empty
                .Add(DiagnosticProperties.UnreportedCoalesceDefaults, unreported.CoalesceDefaults.ToString(CultureInfo.InvariantCulture))
                .Add(DiagnosticProperties.UnreportedConditionalAccesses, unreported.ConditionalAccesses.ToString(CultureInfo.InvariantCulture))
                .Add(DiagnosticProperties.UnreportedWhereCalls, unreported.WhereCalls.ToString(CultureInfo.InvariantCulture))
                .Add(DiagnosticProperties.UnreportedLazyInits, unreported.LazyInits.ToString(CultureInfo.InvariantCulture));

        private static Func<Guards.UnreportedSite, bool>? ReportedBy(IReadOnlyList<(string File, int Line, string Message)> findings)
        {
            if (findings.Count == 0)
            {
                return null;
            }

            var messages = findings.ToLookup(finding => (finding.File, finding.Line), finding => finding.Message);
            return site =>
            {
                var span = site.Node.GetLocation().GetMappedLineSpan();
                return !string.IsNullOrEmpty(span.Path)
                    && Guards.UnreportedGuardCounter.FindingStart(site) is { } start
                    && messages[(Path.GetFullPath(span.Path), span.StartLinePosition.Line + 1)].Any(message => message.StartsWith(start, StringComparison.Ordinal));
            };
        }
    }
}
