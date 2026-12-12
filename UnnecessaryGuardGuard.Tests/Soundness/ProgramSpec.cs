using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A generated method: a loop over the arrays, with operations and guards, and what it needs around it.</summary>
    internal sealed class ProgramSpec
    {
        public ProgramSpec(string name, string elementType, IReadOnlyList<ProgramItem> items)
        {
            Name = name;
            ElementType = elementType;
            Items = items;
        }

        public string Name { get; }

        /// <summary>"float" or "double".</summary>
        public string ElementType { get; }

        public IReadOnlyList<ProgramItem> Items { get; }

        /// <summary>The fact source or Class 2 case the program is about (for the coverage table).</summary>
        public string Shape { get; init; } = "operations";

        /// <summary>Members of the class the program needs: nested types, fields, static methods without guards.</summary>
        public string Members { get; init; } = string.Empty;

        /// <summary>Static methods with guards of their own, rendered before the program.</summary>
        public IReadOnlyList<HelperSpec> Helpers { get; init; } = new List<HelperSpec>();

        /// <summary>An attribute line for the program's method, such as the boundary mark.</summary>
        public string? Attribute { get; init; }

        /// <summary>True when the program is analysed as part of a packable library (public members have unknown callers).</summary>
        public bool Packable { get; init; }

        /// <summary>When set, replaces the default array loop body of the generated method.</summary>
        public string? CustomBody { get; init; }
    }
}
