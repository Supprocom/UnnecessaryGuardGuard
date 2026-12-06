using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>No outside knowledge: every symbol is Top.</summary>
    internal sealed class NoSymbolFacts : ISymbolFacts
    {
        private NoSymbolFacts()
        {
        }

        /// <summary>The one instance.</summary>
        public static NoSymbolFacts Instance { get; } = new NoSymbolFacts();

        /// <inheritdoc />
        public ValueFact FactOf(ISymbol symbol) => ValueFact.Top;
    }
}
