using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// The limits of <c>ugg prove</c>, each with its shipped default as the property's default initializer. A run may raise one with a
    /// command-line option or an <c>ugg_prove_*</c> key in the solution folder's .editorconfig (the option wins); a value below the
    /// default is an error naming the key, never a clamp: a lower value would give more timeouts and fewer settled verdicts.
    /// </summary>
    [UnnecessaryGuardGuard.Configuration]
    internal sealed record ProveLimits
    {
        /// <summary>More hitting tests than this run as the whole project: a long filter saves nothing.</summary>
        public int MaxSelectedTests { get; init; } = 100;

        /// <summary>A run may take this many times the no-switch run of the same project.</summary>
        public int TimeoutFactor { get; init; } = 5;

        /// <summary>The fewest seconds a run of a test project may take before it is stopped, however fast its no-switch run was.</summary>
        public int MinimumTestLimitSeconds { get; init; } = 30;

        /// <summary>The minutes the traced baseline may take: it has no earlier run to scale from, and tracing slows a test project down.</summary>
        public int UnknownBaselineLimitMinutes { get; init; } = 90;

        private static readonly char[] Assignment = { '=', ':' };

        /// <summary>The shipped defaults.</summary>
        public static ProveLimits Defaults { get; } = new();

        /// <summary>The fewest time a run of a test project may take.</summary>
        public TimeSpan MinimumTestLimit => TimeSpan.FromSeconds(MinimumTestLimitSeconds);

        /// <summary>The time the traced baseline may take.</summary>
        public TimeSpan UnknownBaselineLimit => TimeSpan.FromMinutes(UnknownBaselineLimitMinutes);

        /// <summary>The settings in the order the run prints them: the key, the command-line option, how to read and set one.</summary>
        public static ImmutableArray<ProveKey> Keys { get; } = ImmutableArray.Create(
            new ProveKey("ugg_prove_max_selected_tests", "--max-selected-tests", "max-selected-tests", limits => limits.MaxSelectedTests, (limits, value) => limits with { MaxSelectedTests = value }),
            new ProveKey("ugg_prove_timeout_factor", "--timeout-factor", "timeout-factor", limits => limits.TimeoutFactor, (limits, value) => limits with { TimeoutFactor = value }),
            new ProveKey("ugg_prove_minimum_test_limit", "--minimum-test-limit", "minimum-test-limit (seconds)", limits => limits.MinimumTestLimitSeconds, (limits, value) => limits with { MinimumTestLimitSeconds = value }),
            new ProveKey("ugg_prove_unknown_baseline_limit", "--unknown-baseline-limit", "unknown-baseline-limit (minutes)", limits => limits.UnknownBaselineLimitMinutes, (limits, value) => limits with { UnknownBaselineLimitMinutes = value }));

        /// <summary>
        /// Reads the limits: the solution folder's .editorconfig, then the command-line settings over it. A value that is not a
        /// non-negative integer, or is below the default, is added to <paramref name="problems"/> and the default is kept.
        /// </summary>
        public static (ProveLimits Limits, string Description) Resolve(string solutionDirectory, IReadOnlyDictionary<string, string>? commandLine, ICollection<string> problems)
        {
            var found = new Dictionary<string, (string Value, string Source)>(StringComparer.Ordinal);
            var editorConfig = Path.Combine(solutionDirectory, ".editorconfig");
            var lines = File.Exists(editorConfig) ? File.ReadAllLines(editorConfig) : Array.Empty<string>();
            foreach (var assignment in lines.Select(line => line.Trim()).Where(line => line.StartsWith("ugg_prove_", StringComparison.Ordinal)).Select(line => line.Split(Assignment, 2)).Where(parts => parts is [_, _]))
            {
                found[assignment[0].Trim()] = (assignment[1].Trim(), ".editorconfig");
            }

            foreach (var pair in commandLine ?? ImmutableDictionary<string, string>.Empty)
            {
                found[pair.Key] = (pair.Value, "command line");
            }

            var result = Defaults;
            var parts = new List<string>();
            foreach (var key in Keys)
            {
                var shipped = key.Get(Defaults);
                var source = "default";

                var present = found.TryGetValue(key.Key, out var setting);
                var value = 0;
                var parsed = present && int.TryParse(setting.Value, NumberStyles.None, CultureInfo.InvariantCulture, out value);

                // [draft text] The two messages below are drafts for the owner's wording batch.
                if (present && !parsed)
                {
                    problems.Add(string.Format(CultureInfo.InvariantCulture, "ugg prove: '{0}' = '{1}' is not a non-negative integer; the default {2} is used.", key.Key, setting.Value, shipped));
                }
                else if (parsed && value < shipped)
                {
                    problems.Add(string.Format(CultureInfo.InvariantCulture, "ugg prove: '{0}' = {1} is below ugg prove's default {2}; a lower value would hide findings. Remove the setting or raise it.", key.Key, value, shipped));
                }
                else if (parsed)
                {
                    result = key.With(result, value);
                    source = setting.Source;
                }

                parts.Add(key.Name + " " + key.Get(result).ToString(CultureInfo.InvariantCulture) + " (" + source + ")");
            }

            return (result, "ugg prove: limits: " + string.Join(", ", parts));
        }
    }
}
