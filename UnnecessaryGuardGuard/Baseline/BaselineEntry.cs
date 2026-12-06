using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace UnnecessaryGuardGuard.Baseline
{
    /// <summary>
    /// One line of the baseline file (spec section 9): relative path, containing member, kind, condition hash and
    /// ordinal, separated by tabs. The analyzer reads the format and the command-line tool writes it.
    /// </summary>
    internal sealed record BaselineEntry(string Path, string Member, string Kind, string ConditionHash, int Ordinal)
    {
        private const char Separator = '\t';

        private static readonly char[] SeparatorArray = { Separator };

        /// <summary>The line as written to the baseline file, without a line break.</summary>
        public string Format() =>
            string.Join(Separator.ToString(), Path, Member, Kind, ConditionHash, Ordinal.ToString(CultureInfo.InvariantCulture));

        /// <summary>Reads one baseline line. False when the line has not five tab-separated fields with a numeric ordinal.</summary>
        public static bool TryParse(string line, [NotNullWhen(true)] out BaselineEntry? entry)
        {
            entry = null;
            var parts = line.Split(SeparatorArray);
            if (parts.Length != 5 || !int.TryParse(parts[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out var ordinal))
            {
                return false;
            }

            entry = new BaselineEntry(parts[0], parts[1], parts[2], parts[3], ordinal);
            return true;
        }

        /// <summary>
        /// The path of a source file relative to the directory of the baseline file, with <c>/</c> separators. A file
        /// outside that directory keeps its whole path.
        /// </summary>
        public static string RelativePath(string baselineFilePath, string sourceFilePath)
        {
            var baseline = baselineFilePath.Replace('\\', '/');
            var source = sourceFilePath.Replace('\\', '/');
            var directory = baseline.Substring(0, baseline.LastIndexOf('/') + 1);
            return source.StartsWith(directory, StringComparison.Ordinal) ? source.Substring(directory.Length) : source;
        }
    }
}
