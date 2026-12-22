using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A change to a program: parts of one guard removed (perhaps only when a condition holds), or one clamp removed.</summary>
    internal sealed class ProgramEdit
    {
        public ProgramEdit(int guardIndex, IReadOnlySet<int> removedParts, string? onlyWhen)
        {
            GuardIndex = guardIndex;
            RemovedParts = removedParts;
            OnlyWhen = onlyWhen;
        }

        private ProgramEdit(int removedClamp, ClampSide side)
        {
            RemovedClampSide = side;
            GuardIndex = -1;
            RemovedParts = new HashSet<int>();
            RemovedClamp = removedClamp;
        }

        public int GuardIndex { get; }

        public IReadOnlySet<int> RemovedParts { get; }

        /// <summary>When set, the parts are removed only where this C# condition is true.</summary>
        public string? OnlyWhen { get; }

        /// <summary>The index, among the clamps of the program, of the clamp that is removed; null for a guard edit.</summary>
        public int? RemovedClamp { get; }

        public ClampSide RemovedClampSide { get; }

        /// <summary>True when the guard is made unconditional (its exit always taken) and the code after it in its block is deleted: the edit a UGG1005 report asks for.</summary>
        public bool Unconditional { get; private init; }

        public static ProgramEdit RemoveClamp(int index, ClampSide side) => new(index, side);

        /// <summary>The guard always takes its exit, and what follows it in its block is dead and taken out.</summary>
        public static ProgramEdit MakeUnconditional(int guardIndex) => new(guardIndex, new HashSet<int>(), onlyWhen: null) { Unconditional = true };
    }
}
