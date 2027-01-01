using System;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>Tells a test which operations a walk reads, so that it can count them: a walk that reads the same ones again costs the square.</summary>
    internal static class WalkMeter
    {
        internal static Action<IOperation>? Reading;
    }
}
