using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Xml.Linq;
using UnnecessaryGuardGuard;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>What a project file says about being a test project: its package references and <c>IsTestProject</c>.</summary>
    internal sealed record ProjectPackages(ImmutableArray<string> PackageIds, bool IsTestProject)
    {
        private static readonly string[] TestPackagePrefixes = { "xunit", "NUnit", "MSTest", "Microsoft.NET.Test.Sdk", "Microsoft.Testing.Platform" };

        [GuardBoundary]
        public static ProjectPackages Parse(string projectXml)
        {
            var document = XDocument.Parse(projectXml);
            var packages = document.Descendants()
                .Where(e => string.Equals(e.Name.LocalName, "PackageReference", StringComparison.Ordinal))
                .Select(e => (string?)e.Attribute("Include") ?? (string?)e.Attribute("Update"))
                .OfType<string>()
                .Where(id => id.Length > 0)
                .ToImmutableArray();
            var flagged = document.Descendants()
                .Where(e => string.Equals(e.Name.LocalName, "IsTestProject", StringComparison.Ordinal))
                .Any(e => string.Equals(e.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase));
            var byPackage = packages.Any(id => TestPackagePrefixes.Any(prefix => id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)));
            return new ProjectPackages(packages, flagged || byPackage);
        }
    }
}
