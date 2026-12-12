using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A site that is listed in <c>ugg report --sites</c> but is no guard (an assertion, or a default or discard arm that reads
    /// the switched value and so dispatches). No area but the listing sees it.
    /// </summary>
    /// <param name="Node">The statement, expression or section.</param>
    /// <param name="Location">Where it is.</param>
    /// <param name="ConditionText">The text the site hash is made from.</param>
    /// <param name="Kind">The kind the site has by how its branch leaves.</param>
    /// <param name="ContainingSymbol">The member whose body holds the site.</param>
    /// <param name="Columns">The columns, with the rule that matched.</param>
    internal sealed record ListedSite(SyntaxNode Node, Location Location, string ConditionText, GuardKind Kind, ISymbol ContainingSymbol, SiteColumns Columns);
}
