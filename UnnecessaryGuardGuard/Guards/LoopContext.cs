using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using System.Linq;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>A <c>foreach</c> or <c>for</c> loop around the code being visited, with the variables it declares.</summary>
    internal sealed class LoopContext
    {
        public LoopContext(ImmutableArray<ILocalSymbol> locals, bool isForEach, IOperation? collection = null)
        {
            Locals = locals;
            IsForEach = isForEach;
            Collection = collection;
        }

        /// <summary>The <c>foreach</c> iteration variables, or the variables the <c>for</c> loop declares.</summary>
        public ImmutableArray<ILocalSymbol> Locals { get; }

        public bool IsForEach { get; }

        /// <summary>The <c>foreach</c> collection expression, or the <c>for</c> loop's condition when present.</summary>
        public IOperation? Collection { get; }

        /// <summary>True when the local is one of the loop's variables.</summary>
        public bool Declares(ILocalSymbol local)
        {
            return Locals.Any(candidate => SymbolEqualityComparer.Default.Equals(candidate, local));
        }
    }
}
