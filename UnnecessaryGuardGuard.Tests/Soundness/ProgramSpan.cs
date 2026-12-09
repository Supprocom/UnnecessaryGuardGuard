namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Where one generated program (with its members and helpers) stands in a batch source file.</summary>
    internal sealed class ProgramSpan
    {
        public ProgramSpan(ProgramSpec program, int start, int length, int startLine)
        {
            Program = program;
            Start = start;
            Length = length;
            StartLine = startLine;
        }

        public ProgramSpec Program { get; }

        public int Start { get; }

        public int Length { get; }

        /// <summary>1-based line where this program's rendered section starts in the batch.</summary>
        public int StartLine { get; }

        public bool Contains(int position) => position >= Start && position < Start + Length;
    }
}
