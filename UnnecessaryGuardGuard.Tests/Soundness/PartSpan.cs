using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Where a part of a guard stands in the text of a batch.</summary>
    internal sealed class PartSpan
    {
        public PartSpan(ProgramSpec program, int guardIndex, int partIndex, int start, int length, bool isCall = false)
        {
            IsCall = isCall;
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
    }
}
