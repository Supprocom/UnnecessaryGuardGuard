namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>One command with its path argument; <c>prove</c> may also carry a <c>--delete</c> project glob.</summary>
    internal sealed record ParsedCommand(CommandKind Kind, string Path, string? DeleteGlob = null);
}
