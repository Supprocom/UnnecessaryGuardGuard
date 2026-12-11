using System;
using System.Collections.Immutable;
using System.Text.Json;
using UnnecessaryGuardGuard;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Reads the JSON output of <c>dotnet msbuild -getProperty:...</c>. Pure functions on strings.</summary>
    internal static class ProjectPropertyParser
    {
        /// <summary>The two properties the analyzer's targets pass on. A missing or empty property is false.</summary>
        public static (bool IsPackable, bool IsTestProject) Parse(string json)
        {
            var all = ParseAll(json);
            return (IsTrue(all, "IsPackable"), IsTrue(all, "IsTestProject"));
        }

        /// <summary>Every string property in MSBuild's <c>Properties</c> object (or the root when a single property was requested).</summary>
        [GuardBoundary]
        public static ImmutableDictionary<string, string> ParseAll(string json)
        {
            var builder = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.OrdinalIgnoreCase);
            using var document = JsonDocument.Parse(json);
            if (!document.RootElement.TryGetProperty("Properties", out var properties) || properties.ValueKind != JsonValueKind.Object)
            {
                return builder.ToImmutable();
            }

            foreach (var prop in properties.EnumerateObject())
            {
                if (prop.Value.ValueKind == JsonValueKind.String && prop.Value.GetString() is { } text)
                {
                    builder[prop.Name] = text.Trim();
                }
            }

            return builder.ToImmutable();
        }

        private static bool IsTrue(ImmutableDictionary<string, string> properties, string name) =>
            properties.TryGetValue(name, out var value)
            && string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
    }
}
