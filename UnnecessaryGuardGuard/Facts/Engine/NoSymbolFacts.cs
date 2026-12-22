using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>No outside knowledge: every symbol is Top.</summary>
    internal sealed class NoSymbolFacts : ISymbolFacts
    {
        public System.Action<ClassOne.ProofReason>? ProofObserver => null;

        public CompilationFacts? UnderlyingCompilationFacts => null;

        public bool SeedsFields => false;

        private NoSymbolFacts()
        {
        }

        /// <summary>The one instance.</summary>
        public static NoSymbolFacts Instance { get; } = new NoSymbolFacts();

        /// <inheritdoc />
        public ValueFact FactOf(ISymbol symbol) => ValueFact.Top;

        /// <inheritdoc />
        public DialCuts CutsOfFact(ISymbol symbol) => DialCuts.None;

        /// <inheritdoc />
        public bool IsPure(IMethodSymbol method) => false;

        /// <inheritdoc />
        public DialCuts CutsOfPure(IMethodSymbol method) => DialCuts.None;

        /// <inheritdoc />
        public ValueFact ElementFactOf(ISymbol symbol) => ValueFact.Top;

        public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member) => ValueFact.Top;

        public ValueFact? ReturnFactOfCall(IMethodSymbol method, System.Collections.Immutable.ImmutableArray<ValueFact> arguments) => null;

        /// <inheritdoc />
        public bool IsShared(IFieldSymbol field) => false;

        /// <inheritdoc />
        public bool PropagatesNonFinite(IParameterSymbol parameter) => false;

        /// <inheritdoc />
        public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => null;

        /// <inheritdoc />
        public Microsoft.CodeAnalysis.IOperation? ForwardedReturnOf(IMethodSymbol method) => null;
    }
}
