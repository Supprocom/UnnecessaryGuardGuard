using System;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>A traced narrowing branch the deletion test (spec 10.3) switches off.</summary>
    /// <param name="Project">The production project that holds it.</param>
    /// <param name="Tree">The branch's syntax tree.</param>
    /// <param name="Node">The guard's node in the original tree.</param>
    /// <param name="KindName">The kind as <c>ugg report --sites</c> names it (a drop is <c>drop</c>).</param>
    /// <param name="Trace">The trace column.</param>
    /// <param name="SpecFor">The rewrite instruction for a switch number and mode.</param>
    /// <param name="ContainingMember">The method, constructor or accessor declaration that holds the branch.</param>
    /// <param name="RelativePath">The file, relative to the solution's folder, with <c>/</c> separators.</param>
    /// <param name="Line">The 1-based line.</param>
    /// <param name="Identity">What identifies the branch from one run to the next: file, member, kind, condition hash and ordinal.</param>
    internal sealed record TracedSite(
        LoadedProject Project,
        SyntaxTree Tree,
        SyntaxNode Node,
        SyntaxNode ContainingMember,
        string KindName,
        string Trace,
        Func<int, SwitchMode, SwitchSpec> SpecFor,
        string RelativePath,
        int Line,
        string Identity)
    {
        /// <summary>The line <c>ugg prove</c> prints for a branch whose test runs timed out: no verdict, and no basis for removing it.</summary>
        public string Unknown() =>
            "Unknown (the test runs timed out, so the branch is neither defended nor undefended): " + RelativePath + ":" + Line.ToString(System.Globalization.CultureInfo.InvariantCulture) + " " + KindName + " " + Trace;

        /// <summary>The line <c>ugg prove</c> prints for a branch whose test runs wrote no result.</summary>
        public string NotRun() =>
            "Not run (no test result, so the branch is neither defended nor undefended) [draft text]: " + RelativePath + ":" + Line.ToString(System.Globalization.CultureInfo.InvariantCulture) + " " + KindName + " " + Trace;

        /// <summary>The line <c>ugg prove</c> prints for a branch no test turns red.</summary>
        public string Undefended() =>
            "No test fails without this branch: " + RelativePath + ":" + Line.ToString(System.Globalization.CultureInfo.InvariantCulture) + " " + KindName + " " + Trace;
    }
}
