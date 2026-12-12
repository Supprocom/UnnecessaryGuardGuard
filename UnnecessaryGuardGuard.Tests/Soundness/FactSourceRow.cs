using System;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>One fact source: what it is, where the spec and the analyzer name it, and how to tell a program uses it.</summary>
    internal sealed class FactSourceRow
    {
        public FactSourceRow(string id, string description, string spec, string analyzer, Func<FactSourceProbe, bool> uses)
        {
            Id = id;
            Description = description;
            Spec = spec;
            Analyzer = analyzer;
            Uses = uses;
        }

        public string Id { get; }

        public string Description { get; }

        /// <summary>The line or lines of the spec.</summary>
        public string Spec { get; }

        /// <summary>The analyzer file and line that supply it.</summary>
        public string Analyzer { get; }

        public Func<FactSourceProbe, bool> Uses { get; }
    }
}
