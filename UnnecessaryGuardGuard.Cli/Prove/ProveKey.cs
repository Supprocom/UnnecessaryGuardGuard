using System;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>One <c>ugg prove</c> setting: its key, its command-line option, its name in the summary, and how it reads and sets the limit.</summary>
    internal sealed record ProveKey(string Key, string Option, string Name, Func<ProveLimits, int> Get, Func<ProveLimits, int, ProveLimits> With);
}
