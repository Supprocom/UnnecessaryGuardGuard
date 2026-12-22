using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>An override index that covers nothing. Used in tests.</summary>
    internal sealed class NoOverrides : IOverrideIndex
    {
        public static readonly NoOverrides Instance = new();

        public bool TryCover(Diagnostic diagnostic) => false;

        public bool WouldCover(Diagnostic diagnostic) => false;

        public IReadOnlyList<OverrideBlock> AllBlocks() => new List<OverrideBlock>();

        public IReadOnlyList<MisplacedHeader> MisplacedHeaders() => new List<MisplacedHeader>();
    }
}
