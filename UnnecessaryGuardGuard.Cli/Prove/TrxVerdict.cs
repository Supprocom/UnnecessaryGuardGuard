using System;
using System.Collections.Generic;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    internal static class TrxVerdict
    {
        /// <summary>
        /// The verdict for <paramref name="className"/>.<paramref name="methodName"/>: every row of a parameterized test counts.
        /// Class names compare without an assembly suffix and with <c>+</c> read as <c>.</c>.
        /// </summary>
        public static TestVerdict Judge(IEnumerable<TrxRow> rows, string className, string methodName)
        {
            var wanted = Normalize(className);
            var mine = rows
                .Where(row => string.Equals(row.MethodName, methodName, StringComparison.Ordinal) && string.Equals(Normalize(row.ClassName), wanted, StringComparison.Ordinal))
                .ToList();
            if (mine.Any(row => string.Equals(row.Outcome, "Failed", StringComparison.OrdinalIgnoreCase)))
            {
                return TestVerdict.Fail;
            }

            return mine.Count > 0 && mine.All(row => string.Equals(row.Outcome, "Passed", StringComparison.OrdinalIgnoreCase))
                ? TestVerdict.Pass
                : TestVerdict.DidNotRun;
        }

        internal static string Normalize(string className)
        {
            var comma = className.IndexOf(',', StringComparison.Ordinal);
            return (comma >= 0 ? className.Substring(0, comma) : className).Trim().Replace('+', '.');
        }
    }
}
