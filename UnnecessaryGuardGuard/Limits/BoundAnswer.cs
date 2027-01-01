namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>What the uses of a named value do, and the word for the use that says so.</summary>
    /// <param name="Kind">Whether some use bounds or decides something.</param>
    /// <param name="Position">The word a finding names that use with; null when there is none.</param>
    internal readonly record struct BoundAnswer(BoundKind Kind, string? Position)
    {
        /// <summary>Whether that use sizes an allocation.</summary>
        public bool Allocates { get; init; }
    }
}
