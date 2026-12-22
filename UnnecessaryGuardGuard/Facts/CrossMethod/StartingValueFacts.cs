using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// What a constructor is solved with to see what it leaves in one field: the field holds its default at the start, a
    /// parameter holds what its contract says, and nothing else is known from outside. A call leaves the field as it was: a
    /// write of it elsewhere is checked against the contract, so it cannot take a value out of the range.
    /// </summary>
    internal sealed class StartingValueFacts : ISymbolFacts
    {
        private readonly CompilationFacts _facts;

        public StartingValueFacts(CompilationFacts facts, IFieldSymbol field)
        {
            _facts = facts;
            Field = field;
        }

        /// <summary>The field the constructor is solved for; the backing field for an auto-property.</summary>
        public IFieldSymbol Field { get; }

        public Action<ClassOne.ProofReason>? ProofObserver => null;

        public CompilationFacts? UnderlyingCompilationFacts => null;

        public bool SeedsFields => false;

        public ValueFact FactOf(ISymbol symbol)
        {
            if (symbol is IParameterSymbol parameter)
            {
                return _facts.ContractFactOf(parameter);
            }

            return SymbolEqualityComparer.Default.Equals(symbol, Field) && Field.Type.IsValueType && Field.Type.SpecialType != SpecialType.None
                ? Contract.ZeroOf(Field.Type)
                : ValueFact.Top;
        }

        public DialCuts CutsOfFact(ISymbol symbol) => DialCuts.None;

        public bool IsPure(IMethodSymbol method) => false;

        public DialCuts CutsOfPure(IMethodSymbol method) => DialCuts.None;

        public ValueFact ElementFactOf(ISymbol symbol) => ValueFact.Top;

        public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member) => ValueFact.Top;

        public ValueFact? ReturnFactOfCall(IMethodSymbol method, ImmutableArray<ValueFact> arguments) => null;

        public bool IsShared(IFieldSymbol field) => false;

        public bool PropagatesNonFinite(IParameterSymbol parameter) => false;

        public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => null;

        public IOperation? ForwardedReturnOf(IMethodSymbol method) => null;
    }
}
