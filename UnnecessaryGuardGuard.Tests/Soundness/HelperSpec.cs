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

        /// <summary>When set, the method is a member of a type opened by this text (such as a class declaration and its brace).</summary>
        public string Open { get; init; } = string.Empty;

        /// <summary>The text that closes the type <see cref="Open"/> opened.</summary>
        public string Close { get; init; } = string.Empty;

        public IReadOnlyList<ProgramItem> Items { get; }
    }
}
