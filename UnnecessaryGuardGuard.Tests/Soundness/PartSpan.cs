using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Where a part of a guard stands in the text of a batch.</summary>
    internal sealed class PartSpan
    {
        public PartSpan(ProgramSpec program, int guardIndex, int partIndex, int start, int length, bool isCall = false, int subPartIndex = -1, int conditionalQuestionOffset = -1)
        {
            IsCall = isCall;
            SubPartIndex = subPartIndex;
            ConditionalQuestionOffset = conditionalQuestionOffset;
            Program = program;
            GuardIndex = guardIndex;
            PartIndex = partIndex;
            Start = start;
            Length = length;
        }

        public ProgramSpec Program { get; }

        public int GuardIndex { get; }

        public int PartIndex { get; }

        public int Start { get; }

        public int Length { get; }

        /// <summary>True for the part of a call guard: the whole call, matched by containment.</summary>
        public bool IsCall { get; }

        /// <summary>Zero-based index of a conjunct inside a <c>&amp;&amp;</c> guard part, or -1 for the whole part.</summary>
        public int SubPartIndex { get; }

        /// <summary>Zero-based offset of <c>?</c> in a <c>?.</c> access inside the guard part text, or -1 when not targeting a conditional access.</summary>
        public int ConditionalQuestionOffset { get; }
    }
}
