using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>The store of a local into the result array.</summary>
    internal sealed class StoreItem : ProgramItem
    {
        public StoreItem(string name) => Name = name;

        public string Name { get; }
    }
}
