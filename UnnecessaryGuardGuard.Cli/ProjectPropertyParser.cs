using System;
using System.Text.Json;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>Reads the output of <c>dotnet msbuild -getProperty:IsPackable -getProperty:IsTestProject</c>. Pure function on a string.</summary>
    internal static class ProjectPropertyParser
    {
        /// <summary>The two properties the analyzer's targets pass on. A missing or empty property is false.</summary>
        public static (bool IsPackable, bool IsTestProject) Parse(string json)
        {
            using var document = JsonDocument.Parse(json);
            if (!document.RootElement.TryGetProperty("Properties", out var properties))
            {
                return (false, false);
            }

            return (IsTrue(properties, "IsPackable"), IsTrue(properties, "IsTestProject"));
        }

        private static bool IsTrue(JsonElement properties, string name) =>
            properties.TryGetProperty(name, out var value)
            && string.Equals(value.GetString()?.Trim(), "true", StringComparison.OrdinalIgnoreCase);
    }
}
