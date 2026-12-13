using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Cli
{
    /// <summary>
    /// One command with its path argument; <c>prove</c> may also carry a <c>--delete</c> project glob, <c>report</c> an
    /// <c>--inject</c> flag, or <c>--sites</c> with an optional <c>--diff</c> file.
    /// </summary>
    internal sealed record ParsedCommand(CommandKind Kind, string Path, string? DeleteGlob = null, bool Inject = false, bool Sites = false, string? DiffPath = null, IReadOnlyDictionary<string, string>? ProveSettings = null);
}
