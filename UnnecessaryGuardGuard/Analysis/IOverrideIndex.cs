using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Finds the override block that covers a diagnostic (spec section 5).</summary>
    internal interface IOverrideIndex
    {
        /// <summary>
        /// True when the override block directly above the statement, member declaration or directive that holds the
        /// diagnostic's location names its ID. The index records the use, so blocks that cover nothing can be reported
        /// as stale at the end of the compilation. Lines a diagnostic needs beyond <c>Why:</c> come in its
        /// <see cref="DiagnosticProperties.RequiredLines"/> property.
        /// </summary>
        bool TryCover(Diagnostic diagnostic);

        /// <summary>Every override block of the analyzed trees, in file path and source order.</summary>
        IReadOnlyList<OverrideBlock> AllBlocks();
    }
}
