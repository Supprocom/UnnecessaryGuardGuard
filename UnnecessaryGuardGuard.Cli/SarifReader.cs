using System;
using System.Collections.Generic;
using System.Text.Json;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Reads the SARIF 2.1 files the compiler writes for <c>-p:ErrorLog=...,version=2.1</c>. Pure functions on strings.</summary>
    internal static class SarifReader
    {
        /// <summary>The separator between the project name and the target framework in the report's file names.</summary>
        public const char FrameworkSeparator = '@';

        /// <summary>How many results each UGG rule has in one SARIF document. Other rules are left out.</summary>
        public static IReadOnlyDictionary<string, int> CountUggFindings(string sarifJson)
        {
            var counts = new Dictionary<string, int>(StringComparer.Ordinal);
            using var document = JsonDocument.Parse(sarifJson);
            if (!document.RootElement.TryGetProperty("runs", out var runs) || runs.ValueKind != JsonValueKind.Array)
            {
                return counts;
            }

            foreach (var run in runs.EnumerateArray())
            {
                if (!run.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (var result in results.EnumerateArray())
                {
                    if (result.TryGetProperty("ruleId", out var rule)
                        && rule.GetString() is { } id
                        && id.StartsWith("UGG", StringComparison.Ordinal))
                    {
                        counts[id] = counts.TryGetValue(id, out var count) ? count + 1 : 1;
                    }
                }
            }

            return counts;
        }

        /// <summary>The <c>dial hits: ...</c> part of the UGG0001 summary in one SARIF document, or null when no dial was hit.</summary>
        public static string? DialHits(string sarifJson)
        {
            using var document = JsonDocument.Parse(sarifJson);
            if (!document.RootElement.TryGetProperty("runs", out var runs) || runs.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            foreach (var run in runs.EnumerateArray())
            {
                if (!run.TryGetProperty("results", out var results) || results.ValueKind != JsonValueKind.Array)
                {
                    continue;
                }

                foreach (var result in results.EnumerateArray())
                {
                    if (result.TryGetProperty("message", out var message)
                        && message.TryGetProperty("text", out var text)
                        && text.GetString() is { } value
                        && value.IndexOf("dial hits: ", StringComparison.Ordinal) is var start and >= 0)
                    {
                        return value.Substring(start).TrimEnd('.');
                    }
                }
            }

            return null;
        }

        /// <summary>The project name of a report file: its name without the extension and without the <c>@framework</c> part.</summary>
        public static string ProjectOf(string sarifFileName)
        {
            var name = sarifFileName;
            var slash = Math.Max(name.LastIndexOf('/'), name.LastIndexOf('\\'));
            name = name.Substring(slash + 1);
            if (name.EndsWith(".sarif", StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(0, name.Length - ".sarif".Length);
            }

            var separator = name.LastIndexOf(FrameworkSeparator);
            return separator < 0 ? name : name.Substring(0, separator);
        }
    }
}
