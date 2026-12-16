using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using System.Linq;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>A <c>foreach</c>, <c>for</c>, <c>while</c> or <c>do</c> loop around the code being visited, with the variables it advances.</summary>
    internal sealed class LoopContext
    {
        public LoopContext(ImmutableArray<ILocalSymbol> locals, bool isForEach, IOperation? collection = null, bool isWhileOrDo = false)
        {
            Locals = locals;
            IsForEach = isForEach;
            Collection = collection;
            IsWhileOrDo = isWhileOrDo;
        }

        /// <summary>The <c>foreach</c> iteration variables, or the variables the loop declares or advances.</summary>
        public ImmutableArray<ILocalSymbol> Locals { get; }

        public bool IsForEach { get; }

        public bool IsWhileOrDo { get; }

        /// <summary>The <c>foreach</c> collection expression, or the <c>for</c> loop's condition when present.</summary>
        public IOperation? Collection { get; }

        /// <summary>True when the local is one of the loop's variables.</summary>
        public bool Declares(ILocalSymbol local)
        {
            return Locals.Any(candidate => SymbolEqualityComparer.Default.Equals(candidate, local));
        }
    }
}
