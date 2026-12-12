using System;
using System.Linq;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>The package ids that make a project a test project by what it references (spec 2.6 and 13). Shared by the analyzer and the <c>ugg</c> tool.</summary>
    internal static class TestFrameworkPackages
    {
        private static readonly string[] Prefixes = { "xunit", "NUnit", "MSTest", "Microsoft.NET.Test.Sdk", "Microsoft.Testing.Platform" };

        /// <summary>True when the package id starts with one of the test framework prefixes.</summary>
        public static bool IsTestFramework(string packageId) =>
            Prefixes.Any(prefix => packageId.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
    }
}
