using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A guard: <c>if (part || part ...) action</c>.</summary>
    internal sealed class GuardItem : ProgramItem
    {
        public GuardItem(IReadOnlyList<string> parts, string action)
        {
            Parts = parts;
            Action = action;
        }

        public IReadOnlyList<string> Parts { get; }

        public string Action { get; }
    }
}
