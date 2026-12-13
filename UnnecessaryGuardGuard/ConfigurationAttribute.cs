using System;

namespace UnnecessaryGuardGuard
{
    /// <summary>Marks a type that holds configuration; UGG's limits rules (Class 7) match it by full name (spec 20.1).</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    internal sealed class ConfigurationAttribute : Attribute
    {
    }
}
