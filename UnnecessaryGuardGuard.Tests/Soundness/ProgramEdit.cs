using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A change to one guard of a program: parts removed, perhaps only when a condition holds.</summary>
    internal sealed class ProgramEdit
    {
        public ProgramEdit(int guardIndex, IReadOnlySet<int> removedParts, string? onlyWhen)
        {
            GuardIndex = guardIndex;
            RemovedParts = removedParts;
            OnlyWhen = onlyWhen;
        }

        public int GuardIndex { get; }

        public IReadOnlySet<int> RemovedParts { get; }

        /// <summary>When set, the parts are removed only where this C# condition is true.</summary>
        public string? OnlyWhen { get; }
    }
}
