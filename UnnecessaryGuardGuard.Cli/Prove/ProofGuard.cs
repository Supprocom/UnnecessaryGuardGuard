using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>A guard whose narrowing override has a <c>Proof:</c> line.</summary>
    /// <param name="Tree">The guard's syntax tree.</param>
    /// <param name="Site">The guard as the analyzer's finder sees it.</param>
    /// <param name="Block">The override block above it.</param>
    /// <param name="TestNames">The names after <c>Proof:</c>, as written.</param>
    /// <param name="ContainingMember">The method, constructor or accessor declaration that holds the guard.</param>
    internal sealed record ProofGuard(
        SyntaxTree Tree,
        GuardSite Site,
        OverrideBlock Block,
        ImmutableArray<string> TestNames,
        SyntaxNode ContainingMember)
    {
        /// <summary>A stable text for messages: file and line of the guard.</summary>
        public string Describe()
        {
            var line = Tree.GetLineSpan(Site.Node.Span).StartLinePosition.Line + 1;
            return Tree.FilePath + ":" + line.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
