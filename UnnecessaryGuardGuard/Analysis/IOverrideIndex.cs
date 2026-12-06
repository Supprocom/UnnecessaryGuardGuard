using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Finds the override block that covers a diagnostic (spec section 5).</summary>
    internal interface IOverrideIndex
    {
        /// <summary>
        /// True when the override block directly above the statement, member declaration or directive that holds
        /// <paramref name="location"/> names <paramref name="id"/>. The index records the use, so blocks that cover
        /// nothing can be reported as stale at the end of the compilation.
        /// </summary>
        bool TryCover(string id, Location location);
    }
}
