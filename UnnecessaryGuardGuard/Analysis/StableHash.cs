using System.Globalization;
using System.Text;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>A hash that is the same on every machine and run (the baseline file depends on it).</summary>
    internal static class StableHash
    {
        /// <summary>FNV-1a 64 over the UTF-16 code units of the text with all whitespace removed, as 16 hex digits.</summary>
        public static string OfCondition(string conditionText)
        {
            const ulong offset = 14695981039346656037UL;
            const ulong prime = 1099511628211UL;
            var hash = offset;
            foreach (var c in conditionText)
            {
                if (char.IsWhiteSpace(c))
                {
                    continue;
                }

                hash ^= c;
                hash *= prime;
            }

            return hash.ToString("x16", CultureInfo.InvariantCulture);
        }

        /// <summary>Normalizes line endings so text from any platform hashes alike.</summary>
        public static string NormalizeLineEndings(string text) => new StringBuilder(text).Replace("\r\n", "\n").ToString();
    }
}
