namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>One command with its path argument.</summary>
    internal sealed record ParsedCommand(CommandKind Kind, string Path);
}
