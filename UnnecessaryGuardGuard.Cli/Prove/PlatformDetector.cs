using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using UnnecessaryGuardGuard;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Chooses the test platform as the SDK does: the global.json test runner, and the project's test framework package.</summary>
    internal static class PlatformDetector
    {
        /// <summary>True when global.json sets <c>test.runner</c> to <c>Microsoft.Testing.Platform</c>.</summary>
        [GuardBoundary]
        public static bool GlobalJsonUsesMicrosoftTestingPlatform(string globalJson)
        {
            using var document = JsonDocument.Parse(globalJson);
            return document.RootElement.TryGetProperty("test", out var test)
                && test.ValueKind == JsonValueKind.Object
                && test.TryGetProperty("runner", out var runner)
                && runner.ValueKind == JsonValueKind.String
                && string.Equals(runner.GetString(), "Microsoft.Testing.Platform", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>The platform for a test project with these package references.</summary>
        public static TestPlatform Detect(IReadOnlyCollection<string> packageIds, bool globalJsonUsesMicrosoftTestingPlatform)
        {
            if (!globalJsonUsesMicrosoftTestingPlatform)
            {
                return TestPlatform.VsTest;
            }

            return packageIds.Any(id => id.StartsWith("xunit.v3", StringComparison.OrdinalIgnoreCase))
                ? TestPlatform.MicrosoftTestingPlatformXunitV3
                : TestPlatform.MicrosoftTestingPlatform;
        }
    }
}
