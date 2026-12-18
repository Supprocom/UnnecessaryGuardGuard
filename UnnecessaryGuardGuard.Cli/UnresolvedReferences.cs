using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// A project whose references do not resolve (a package never restored, a project reference not built) has a compilation in which
    /// types are errors, so every finding about it is about a different program. <c>ugg report --sites</c> says so and exits 1.
    /// </summary>
    internal static class UnresolvedReferences
    {
        /// <summary>The compiler's own errors for something a reference should have supplied: CS0006 (metadata file not found), CS0012 (type in an unreferenced assembly), CS0234 and CS0246 (namespace or type not found), CS0400 (not found in the global namespace), CS0518 (predefined type not defined).</summary>
        public static IReadOnlySet<string> ErrorIds { get; } = new HashSet<string>(StringComparer.Ordinal) { "CS0006", "CS0012", "CS0234", "CS0246", "CS0400", "CS0518" };

        /// <summary>The last line, when any project listed one.</summary>
        public const string Closing = "UGG analysed a project whose references don't resolve; the findings are wrong. Restore and build it first. [draft text]";

        /// <summary>One line for a project with unresolved-reference errors: its name, how many, and the first ones with their locations (as many as ugg_limit_values_shown, 3 by default); null when it has none.</summary>
        public static string? LineFor(string projectName, Compilation compilation)
        {
            var errors = compilation.GetDiagnostics()
                .Where(d => d.Severity == DiagnosticSeverity.Error && ErrorIds.Contains(d.Id))
                .OrderBy(d => d.Location.GetLineSpan().Path, StringComparer.Ordinal)
                .ThenBy(d => d.Location.SourceSpan.Start)
                .ThenBy(d => d.Id, StringComparer.Ordinal)
                .ToList();
            if (errors.Count == 0)
            {
                return null;
            }

            var first = errors.Take(UnnecessaryGuardGuard.Analysis.AnalysisLimits.Defaults.ValuesShown).Select(d =>
            {
                var span = d.Location.GetLineSpan();
                return string.Format(CultureInfo.InvariantCulture, "{0} {1}:{2}:{3}", d.Id, span.Path, span.StartLinePosition.Line + 1, span.StartLinePosition.Character + 1);
            });
            return string.Format(CultureInfo.InvariantCulture, "ugg report --sites: {0}: {1} unresolved reference error(s): {2}", projectName, errors.Count, string.Join(", ", first));
        }
    }
}
