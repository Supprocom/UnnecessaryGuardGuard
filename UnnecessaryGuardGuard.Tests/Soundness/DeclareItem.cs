using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A local declared from one expression.</summary>
    internal sealed class DeclareItem : ProgramItem
    {
        public DeclareItem(string name, string expression)
        {
            Name = name;
            Expression = expression;
        }

        public string Name { get; }

        public string Expression { get; }
    }
}
