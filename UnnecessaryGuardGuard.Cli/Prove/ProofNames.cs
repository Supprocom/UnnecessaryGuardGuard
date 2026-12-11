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
                // Drop: stops scanning the comment block as soon as a Proof: line is found.
                // Trace: HasProofLine is an existence predicate, so later lines cannot change the true result.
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
                // Drop: override explanation lines other than Proof: hold Guard/From/Trace prose rather than test names.
                // Trace: only lines beginning with Proof: list proof test methods under spec section 5.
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
