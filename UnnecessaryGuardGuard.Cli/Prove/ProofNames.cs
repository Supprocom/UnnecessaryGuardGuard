using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Reads the test names of a <c>Proof:</c> line (spec section 5).</summary>
    internal static class ProofNames
    {
        public const string LineKey = "Proof:";

        private static readonly char[] Separator = { ',' };

        /// <summary>True when one of the override block's lines begins with <c>Proof:</c>.</summary>
        public static bool HasProofLine(IEnumerable<string> lines)
        {
            foreach (var line in lines)
            {
                // UGG override: UGG3002
                // Drop: the lines after the first Proof: line are left unread.
                // Trace: the question is only whether a Proof: line exists, so a later line cannot change a true answer; nothing needs to show it.
                if (line.StartsWith(LineKey, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The comma-separated names after <c>Proof:</c>, trimmed, without empty parts or repeats.</summary>
        public static ImmutableArray<string> Parse(IEnumerable<string> lines)
        {
            var names = ImmutableArray.CreateBuilder<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var line in lines)
            {
                // UGG override: UGG3002
                // Drop: every line that does not begin with Proof: is passed over.
                // Trace: spec 5 reads only the start of each line and ignores the rest, and the other keys (Guard:, From:, Trace:) hold prose, not test names; nothing needs to show it.
                if (!line.StartsWith(LineKey, StringComparison.Ordinal))
                {
                    continue;
                }

                foreach (var part in line.Substring(LineKey.Length).Split(Separator))
                {
                    var name = part.Trim();
                    if (name.Length > 0 && seen.Add(name))
                    {
                        names.Add(name);
                    }
                }
            }

            return names.ToImmutable();
        }
    }
}
