using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>An override index that covers nothing. Used until the comment parser exists, and in tests.</summary>
    internal sealed class NoOverrides : IOverrideIndex
    {
        public static readonly NoOverrides Instance = new();

        public bool TryCover(string id, Location location) => false;
    }
}
