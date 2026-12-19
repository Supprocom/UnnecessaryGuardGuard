using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>A call to a helper that may return: it throws on some paths only, or the helper-body depth stopped the read before UGG could tell.</summary>
    /// <param name="Helper">The helper the call reaches.</param>
    /// <param name="Site">The call at the site that reached the helper; a hit is counted once for each distinct one.</param>
    /// <param name="CapStopped">True when the depth limit stopped the read; false when the helper was read and throws on some paths only.</param>
    internal readonly record struct HelperRead(IMethodSymbol Helper, bool CapStopped, Microsoft.CodeAnalysis.SyntaxNode? Site = null)
    {
        /// <summary>Counts the dial hit of a read the depth limit stopped, once for each distinct site; returns this read.</summary>
        public HelperRead Counted()
        {
            if (CapStopped && Site is not null)
            {
                Analysis.Budgets.CountHelperBodyDepth(Site);
            }

            return this;
        }
    }
}
