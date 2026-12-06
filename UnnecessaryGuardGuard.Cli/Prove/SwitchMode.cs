namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>How a guard is changed in the copy.</summary>
    internal enum SwitchMode
    {
        /// <summary>The guard sits behind <c>UggSwitch.Off(N)</c>, so one build serves every guard.</summary>
        Switch,

        /// <summary>The guard is removed (its fire condition becomes false) in a copy of its own.</summary>
        Delete,
    }
}
