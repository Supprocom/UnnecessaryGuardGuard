using System;
using System.Collections.Immutable;
using System.Linq;
using System.Xml.Linq;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>The package ids a project file names.</summary>
    internal static class PackageReferenceIds
    {
        // The project file is read from disk by WorkspaceReport.PackageIdsOf; its XML is untyped, and this is where the PackageReference elements are read.
        [GuardBoundary]
        public static ImmutableArray<string> Parse(string projectXml) =>
            XDocument.Parse(projectXml).Descendants()
                .Where(e => string.Equals(e.Name.LocalName, "PackageReference", StringComparison.Ordinal))
                .Select(e => (string?)e.Attribute("Include") ?? (string?)e.Attribute("Update"))
                .OfType<string>()
                .Where(id => id.Length > 0)
                .ToImmutableArray();
    }
}
