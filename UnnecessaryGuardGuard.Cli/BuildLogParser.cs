using System;
using System.Collections.Generic;
using System.Globalization;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// Reads the text a <c>dotnet build -v:d -p:ReportAnalyzer=true -clp:PerformanceSummary</c> prints. Pure functions on
    /// strings. The analyzer report is written by the compiler per compilation, after the line
    /// <c>Compilation request &lt;project&gt; (&lt;framework&gt;), ...</c>; its per-assembly lines read
    /// <c>&lt;seconds&gt; &lt;percent&gt; &lt;assembly&gt;, Version=...</c>, with the decimal separator of the machine's culture.
    /// </summary>
    internal static class BuildLogParser
    {
        private const string CompilationRequest = "Compilation request ";
        private const string TargetSummary = "Target Performance Summary:";
        private const string VersionMarker = ", Version=";

        private static readonly char[] Space = { ' ' };
        private static readonly string[] LineBreaks = { "\r\n", "\n" };

        /// <summary>The analyzer time the compiler reported for each compilation, for the named analyzer assembly.</summary>
        public static IReadOnlyList<AnalyzerTime> AnalyzerTimes(string log, string assemblyName)
        {
            var result = new List<AnalyzerTime>();
            var project = string.Empty;
            foreach (var rawLine in SplitLines(log))
            {
                var line = rawLine.Trim();
                if (line.StartsWith(CompilationRequest, StringComparison.Ordinal))
                {
                    project = ProjectOf(line);
                    continue;
                }

                var assembly = AssemblyLine(line);
                if (assembly is { } found && string.Equals(found.Name, assemblyName, StringComparison.Ordinal))
                {
                    result.Add(new AnalyzerTime(project, found.Name, found.Seconds));
                }
            }

            return result;
        }

        /// <summary>
        /// The summed duration, in milliseconds, of the <c>CoreCompile</c> target in the build's target performance summary.
        /// Null when the log has no such line.
        /// </summary>
        public static long? CoreCompileMilliseconds(string log)
        {
            var inSection = false;
            long? total = null;
            foreach (var rawLine in SplitLines(log))
            {
                var line = rawLine.Trim();
                if (string.Equals(line, TargetSummary, StringComparison.Ordinal))
                {
                    inSection = true;
                    continue;
                }

                if (!inSection)
                {
                    continue;
                }

                if (line.EndsWith("Performance Summary:", StringComparison.Ordinal))
                {
                    break;
                }

                var tokens = line.Split(Space, StringSplitOptions.RemoveEmptyEntries);
                if (tokens is [var millisecondsText, "ms", "CoreCompile", ..]
                    && long.TryParse(millisecondsText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var milliseconds))
                {
                    // UGG override: UGG7001
                    // Why: the 0 is the neutral element of the millisecond sum over the CoreCompile lines: no line read yet adds nothing, and a first line is 0 + itself (test NoTotalYetCountsAsZeroMillisecondsSoOneLineIsItsOwnValueAndSeveralAreTheirSum); the method still returns null when no line exists.
                    total = (total ?? 0) + milliseconds;
                }
            }

            return total;
        }

        private static string ProjectOf(string line)
        {
            var rest = line.Substring(CompilationRequest.Length);
            var end = rest.IndexOf(" (", StringComparison.Ordinal);
            return end < 0 ? rest.Trim() : rest.Substring(0, end);
        }

        private static (string Name, double Seconds)? AssemblyLine(string line)
        {
            var tokens = line.Split(Space, 3, StringSplitOptions.RemoveEmptyEntries);
            // UGG override: UGG7001
            // Why: the source of the 3 is the fixed column layout of Roslyn's /reportanalyzer line (<seconds> <percent> <assembly-and-version>), which Split(..., 3, ...) cuts into at most three parts.
            if (tokens is not [var secondsText, _, var description])
            {
                return null;
            }

            var marker = description.IndexOf(VersionMarker, StringComparison.Ordinal);
            var seconds = ParseSeconds(secondsText);
            if (marker < 0 || seconds is null)
            {
                return null;
            }

            return (description.Substring(0, marker), seconds.Value);
        }

        private static double? ParseSeconds(string token) =>
            double.TryParse(token.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;

        private static string[] SplitLines(string text) => text.Split(LineBreaks, StringSplitOptions.None);
    }
}
