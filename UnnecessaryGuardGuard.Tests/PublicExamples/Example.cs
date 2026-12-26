using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.PublicExamples
{
    /// <summary>What one example's project holds. <paramref name="Extra"/> is added inside the project element.</summary>
    internal sealed record Example(IReadOnlyDictionary<string, string> Files, string Extra = "", string Nullable = "enable", string? EditorConfig = null);
}
