using System;

namespace UnnecessaryGuardGuard
{
    /// <summary>Marks a method or constructor that turns untyped input into typed values; UGG matches it by full name (spec 2.4).</summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor)]
    internal sealed class GuardBoundaryAttribute : Attribute
    {
    }
}
