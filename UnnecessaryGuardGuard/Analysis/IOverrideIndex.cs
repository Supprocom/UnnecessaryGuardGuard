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
        /// as stale at the end of the compilation, and records a missing <c>Why:</c> line.
        /// </summary>
        bool TryCover(Diagnostic diagnostic);

        /// <summary>True when an override block above the target names the diagnostic's ID, without recording the block as used.</summary>
        bool WouldCover(Diagnostic diagnostic);

        /// <summary>Every override block of the analyzed trees, in file path and source order.</summary>
        IReadOnlyList<OverrideBlock> AllBlocks();

        /// <summary>Every header of the analyzed trees that covers nothing because of where it stands, in file path and source order.</summary>
        IReadOnlyList<MisplacedHeader> MisplacedHeaders();
    }
}
