using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>What a method or property that only passes a read on reads: a .NET member of its parameter, or of <c>this</c>.</summary>
    internal sealed class PassedRead
    {
        public PassedRead(ISymbol member, int parameter, IBinaryOperation? comparison)
        {
            Member = member;
            Parameter = parameter;
            Comparison = comparison;
        }

        /// <summary>The .NET member that reads.</summary>
        public ISymbol Member { get; }

        /// <summary>The ordinal of the parameter it reads; -1 for <c>this</c>.</summary>
        public int Parameter { get; }

        /// <summary>For a kind test that is only returned: the comparison of the kind with a constant.</summary>
        public IBinaryOperation? Comparison { get; }
    }
}
