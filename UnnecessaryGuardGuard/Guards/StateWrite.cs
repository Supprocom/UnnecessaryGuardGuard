using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>One write a method makes to state that outlives a single statement: the symbol written, the node, and whether it was written through (an element, an Add) rather than replaced.</summary>
    internal readonly record struct StateWrite(ISymbol Symbol, IOperation Node, bool Content);
}
