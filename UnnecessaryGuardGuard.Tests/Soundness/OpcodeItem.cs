using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A local declared from a switch on the opcode: one expression per arm, anything else throws.</summary>
    internal sealed class OpcodeItem : ProgramItem
    {
        public OpcodeItem(string name, IReadOnlyList<int> opcodes, IReadOnlyList<string> expressions)
        {
            Name = name;
            Opcodes = opcodes;
            Expressions = expressions;
        }

        public string Name { get; }

        public IReadOnlyList<int> Opcodes { get; }

        public IReadOnlyList<string> Expressions { get; }
    }
}
