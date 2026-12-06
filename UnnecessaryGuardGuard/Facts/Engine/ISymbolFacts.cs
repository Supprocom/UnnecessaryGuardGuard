using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The seam for facts that come from outside the method: what every caller passes to a parameter, what every
    /// constructor leaves in a readonly field, what a method returns, what a contract attribute promises
    /// (spec section 3, items 5 to 9).
    /// </summary>
    internal interface ISymbolFacts
    {
        /// <summary>The fact known about a parameter, a readonly field or a method's return value.</summary>
        ValueFact FactOf(ISymbol symbol);
    }
}
