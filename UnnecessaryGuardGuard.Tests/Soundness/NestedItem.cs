using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A block with a header (a loop, an <c>if</c>, a lambda) holding items, and the text after its closing brace.</summary>
    internal sealed class NestedItem : ProgramItem
    {
        public NestedItem(string header, IReadOnlyList<ProgramItem> items, string footer)
        {
            Header = header;
            Items = items;
            Footer = footer;
        }

        public string Header { get; }

        public IReadOnlyList<ProgramItem> Items { get; }

        public string Footer { get; }
    }
}
