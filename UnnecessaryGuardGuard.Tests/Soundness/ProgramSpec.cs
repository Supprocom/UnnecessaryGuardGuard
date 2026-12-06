using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A generated method: a loop over the arrays, with operations and guards.</summary>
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
    }
}
