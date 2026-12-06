namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>Which part of a clamp a report names.</summary>
    internal enum ClampSide
    {
        /// <summary>The only side of a Min or a Max.</summary>
        Whole,

        /// <summary>The lower side of a Clamp: <c>x &lt; lo</c>.</summary>
        Lower,

        /// <summary>The upper side of a Clamp: <c>x &gt; hi</c>.</summary>
        Upper,
    }
}
