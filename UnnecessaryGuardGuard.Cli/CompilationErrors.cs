using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// After the build step has run, the build compiled every project. Any compiler error in the compilation the workspace holds is
    /// therefore something the build does not have (a package not restored, a generator not built, a reference missing): UGG would
    /// analyse a different program. <c>ugg report --sites</c> says so and exits 1.
    /// </summary>
    internal static class CompilationErrors
    {
        /// <summary>The last line, when any project listed one.</summary>
        public const string Closing = "UGG analysed a project whose compilation has errors the build does not have; the findings are wrong. Restore and build it first. [draft text]";

        /// <summary>One line for a project whose compilation has errors: its name, how many, and the first ones with their locations (as many as ugg_limit_values_shown, 3 by default); null when it has none.</summary>
        public static string? LineFor(string projectName, Compilation compilation)
        {
            var errors = compilation.GetDiagnostics()
                .Where(d => d.Severity == DiagnosticSeverity.Error)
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
            return string.Format(CultureInfo.InvariantCulture, "ugg report --sites: {0}: {1} compiler error(s) the build does not have: {2}", projectName, errors.Count, string.Join(", ", first));
        }
    }
}
