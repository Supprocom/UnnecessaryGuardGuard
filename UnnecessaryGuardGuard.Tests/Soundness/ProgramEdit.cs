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

        /// <summary>When set, edits only this zero-based conjunct of the part in <see cref="RemovedParts"/> instead of removing the whole part.</summary>
        public int? SubPartIndex { get; private init; }

        /// <summary>True when the edited conjunct is always true (dropped from the <c>&amp;&amp;</c> part); false when it is never true or covered.</summary>
        public bool SubPartValue { get; private init; }

        /// <summary>When set, removes the <c>?</c> at this zero-based offset inside the part in <see cref="RemovedParts"/> (turning <c>?.</c> into <c>.</c>) instead of removing the whole part.</summary>
        public int? ConditionalQuestionOffset { get; private init; }

        public static ProgramEdit RemoveClamp(int index, ClampSide side) => new(index, side);

        /// <summary>The guard always takes its exit, and what follows it in its block is dead and taken out.</summary>
        public static ProgramEdit MakeUnconditional(int guardIndex) => new(guardIndex, new HashSet<int>(), onlyWhen: null) { Unconditional = true };

        /// <summary>Replaces one conjunct of a <c>&amp;&amp;</c> guard part: drops it when <paramref name="alwaysTrue"/> is true, or replaces it with <c>false</c> (omitting the whole disjunct when it is the first conjunct) when false.</summary>
        public static ProgramEdit ReplaceSubPart(int guardIndex, int partIndex, int subPartIndex, bool alwaysTrue, string? onlyWhen = null) =>
            new(guardIndex, new HashSet<int> { partIndex }, onlyWhen) { SubPartIndex = subPartIndex, SubPartValue = alwaysTrue };

        /// <summary>Removes the <c>?</c> of a <c>?.</c> conditional access at <paramref name="questionOffset"/> inside a guard part, turning <c>?.</c> into <c>.</c>.</summary>
        public static ProgramEdit RemoveConditionalQuestion(int guardIndex, int partIndex, int questionOffset, string? onlyWhen = null) =>
            new(guardIndex, new HashSet<int> { partIndex }, onlyWhen) { ConditionalQuestionOffset = questionOffset };
    }
}
