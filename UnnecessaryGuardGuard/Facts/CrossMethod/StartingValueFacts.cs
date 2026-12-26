using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The outside facts when a constructor is solved for one member: the field it holds, and nothing else. What the
    /// constructor passes to a parameter under contract is checked as an argument, so the parameter's contract holds in the
    /// constructor; everything else is unknown, because reading another member would ask the question back.
    /// </summary>
    internal sealed class StartingValueFacts : ISymbolFacts
    {
        private readonly CompilationFacts _facts;

        public StartingValueFacts(CompilationFacts facts, IFieldSymbol field)
        {
            _facts = facts;
            Field = field;
        }

        public IFieldSymbol Field { get; }

        public Action<ClassOne.ProofReason>? ProofObserver => null;

        public CompilationFacts? UnderlyingCompilationFacts => null;

        public bool SeedsFields => false;

        public ValueFact FactOf(ISymbol symbol) =>
            symbol.OriginalDefinition is IParameterSymbol parameter
                && _facts.ContractVisible(parameter)
                && Contract.Of(parameter) is { } contract
                ? contract.FactOfValue(parameter.Type)
                : ValueFact.Top;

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
