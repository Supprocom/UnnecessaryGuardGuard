namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>What a finding tells the user to take out.</summary>
    internal enum Removal
    {
        /// <summary>The message asks for nothing to be taken out.</summary>
        None,

        /// <summary>The check is deleted.</summary>
        Delete,

        /// <summary>The covering guard moves up to the check, which is deleted.</summary>
        MoveAndDelete,

        /// <summary>The branch is made unconditional, and the code after it is deleted.</summary>
        Unconditional,
    }
}
