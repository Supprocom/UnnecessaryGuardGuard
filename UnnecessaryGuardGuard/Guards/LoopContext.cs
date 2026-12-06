using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>A <c>foreach</c> or <c>for</c> loop around the code being visited, with the variables it declares.</summary>
    internal sealed class LoopContext
    {
        public LoopContext(ImmutableArray<ILocalSymbol> locals, bool isForEach)
        {
            Locals = locals;
            IsForEach = isForEach;
        }

        /// <summary>The <c>foreach</c> iteration variables, or the variables the <c>for</c> loop declares.</summary>
        public ImmutableArray<ILocalSymbol> Locals { get; }

        public bool IsForEach { get; }

        /// <summary>True when the local is one of the loop's variables.</summary>
        public bool Declares(ILocalSymbol local)
        {
            foreach (var candidate in Locals)
            {
                if (SymbolEqualityComparer.Default.Equals(candidate, local))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
