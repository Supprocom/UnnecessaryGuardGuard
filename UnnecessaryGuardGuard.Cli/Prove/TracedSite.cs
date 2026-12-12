using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>A traced narrowing branch the deletion test (spec 10.3) switches off.</summary>
    /// <param name="Project">The production project that holds it.</param>
    /// <param name="Tree">The branch's syntax tree.</param>
    /// <param name="Site">The guard as the analyzer's finder sees it.</param>
    /// <param name="ContainingMember">The method, constructor or accessor declaration that holds the branch.</param>
    /// <param name="RelativePath">The file, relative to the solution's folder, with <c>/</c> separators.</param>
    /// <param name="Line">The 1-based line.</param>
    /// <param name="Identity">What identifies the branch from one run to the next: file, member, kind, condition hash and ordinal.</param>
    internal sealed record TracedSite(
        LoadedProject Project,
        SyntaxTree Tree,
        GuardSite Site,
        SyntaxNode ContainingMember,
        string RelativePath,
        int Line,
        string Identity)
    {
        /// <summary>The kind as <c>ugg report --sites</c> names it.</summary>
        public string KindName => GuardKinds.Name(Site.Kind);

        /// <summary>The trace column.</summary>
        public string Trace => Site.Columns.Trace;

        /// <summary>The line <c>ugg prove</c> prints for a branch no test turns red.</summary>
        public string Undefended() =>
            "No test fails without this branch: " + RelativePath + ":" + Line.ToString(System.Globalization.CultureInfo.InvariantCulture) + " " + KindName + " " + Trace;
    }
}
