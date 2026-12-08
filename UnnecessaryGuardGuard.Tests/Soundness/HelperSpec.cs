using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A static helper method of a program whose body holds items (guards among them).</summary>
    internal sealed class HelperSpec
    {
        public HelperSpec(string header, IReadOnlyList<ProgramItem> items)
        {
            Header = header;
            Items = items;
        }

        public string Header { get; }

        public IReadOnlyList<ProgramItem> Items { get; }
    }
}
