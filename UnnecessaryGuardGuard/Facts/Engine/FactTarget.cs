namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>What a test narrows: a tracked value, or the length of one.</summary>
    internal sealed class FactTarget
    {
        /// <summary>Builds a target.</summary>
        public FactTarget(TrackedValue key, bool isLength)
        {
            Key = key;
            IsLength = isLength;
        }

        /// <summary>The tracked value.</summary>
        public TrackedValue Key { get; }

        /// <summary>True when the test is about the length of the value, not the value.</summary>
        public bool IsLength { get; }
    }
}
