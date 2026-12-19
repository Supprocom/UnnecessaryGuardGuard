namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// One command with its path argument; <c>report</c> may also carry an <c>--inject</c> flag, or <c>--sites</c> with an optional
    /// <c>--diff</c> file.
    /// </summary>
    internal sealed record ParsedCommand(CommandKind Kind, string Path, bool Inject = false, bool Sites = false, string? DiffPath = null);
}
