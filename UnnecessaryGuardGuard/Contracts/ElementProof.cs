using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Contracts
{
    /// <summary>
    /// Proves an element contract (spec 18): the array or span is created in the method, every write into it is proven, and
    /// it is not passed on or stored. A value that comes from a member with the same kind of contract is proven by it.
    /// </summary>
    internal sealed class ElementProof
    {
        private readonly UggCompilationState _state;
        private readonly Contract _contract;
        private readonly ITypeSymbol _element;
        private readonly MethodFacts? _facts;
        private readonly IOperation _root;

        public ElementProof(UggCompilationState state, Contract contract, ITypeSymbol element, MethodFacts? facts, IOperation root)
        {
            _state = state;
            _contract = contract;
            _element = element;
            _facts = facts;
            _root = root;
        }

        public bool Proven(IOperation value)
        {
            var stripped = Strip(value);
            switch (stripped)
            {
                case IArrayCreationOperation creation:
                    return CreationProven(creation);
                case { Kind: OperationKind.None, Syntax: StackAllocArrayCreationExpressionSyntax { Initializer: null } }:
                    return _contract.ElementProven(_element, Contract.ZeroOf(_element));
                case ILocalReferenceOperation local:
                    return LocalProven(local);
                case IDefaultValueOperation:
                    return true;
                case IParameterReferenceOperation parameter:
                    return FromMember(parameter.Parameter);
                case IFieldReferenceOperation field:
                    return FromMember(field.Field);
                case IPropertyReferenceOperation property:
                    return FromMember(property.Property);
                case IInvocationOperation invocation:
                    return FromMember(invocation.TargetMethod);
                default:
                    return false;
            }
        }

        private static IOperation Strip(IOperation operation)
        {
            var current = operation;
            while (current is IConversionOperation conversion)
            {
                current = conversion.Operand;
            }

            return current;
        }

        private static bool IsCreation(IOperation operation) =>
            operation is IArrayCreationOperation || operation.Syntax is StackAllocArrayCreationExpressionSyntax;

        private bool FromMember(ISymbol member)
        {
            var fact = _state.Facts.ElementFactOf(member);
            return _contract.ElementProven(_element, fact);
        }

        private bool CreationProven(IArrayCreationOperation creation) =>
            creation.Type is IArrayTypeSymbol { IsSZArray: true }
            && (creation.Initializer is null ? _contract.ElementProven(_element, Contract.ZeroOf(_element)) : InitializerProven(creation.Initializer.ElementValues));

        private bool InitializerProven(System.Collections.Immutable.ImmutableArray<IOperation>? values)
        {
            if (values is not { } elements)
            {
                return _contract.ElementProven(_element, Contract.ZeroOf(_element));
            }

            return elements.All(ValueProven);
        }

        private bool ValueProven(IOperation value)
        {
            var fact = ContractChecker.FactAt(value, _facts, out var unreachable);
            return unreachable || (fact is not null && _contract.ElementProven(_element, fact));
        }

        private bool LocalProven(ILocalReferenceOperation site)
        {
            var local = site.Local;
            var declarator = _root.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>().FirstOrDefault(d => SymbolEqualityComparer.Default.Equals(d.Symbol, local));
            if (declarator?.Initializer is not { } initializer || !IsCreation(Strip(initializer.Value)) || !Proven(initializer.Value))
            {
                return false;
            }

            return _root.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Where(r => SymbolEqualityComparer.Default.Equals(r.Local, local)).All(use => UseAllowed(use, site));
        }

        // A use of the local is an element access (a write must be proven), a length read, or a return of it.
        private bool UseAllowed(ILocalReferenceOperation use, ILocalReferenceOperation site)
        {
            if (ReferenceEquals(use, site))
            {
                return true;
            }

            var parent = use.Parent;
            while (parent is IConversionOperation)
            {
                parent = parent.Parent;
            }

            switch (parent)
            {
                case IReturnOperation:
                    return true;
                case IPropertyReferenceOperation { Property.IsIndexer: false } measure
                    when WellKnown.IsMeasure(measure.Property, measure.Instance?.Type, WellKnown.CompilationOf(measure)):
                    return true;
                case IArrayElementReferenceOperation access when ReferenceEquals(Strip(access.ArrayReference), use):
                    return ElementAccessAllowed(access);
                case IPropertyReferenceOperation { Property.IsIndexer: true } indexer when ReferenceEquals(indexer.Instance, use):
                    return ElementAccessAllowed(indexer);
                default:
                    return false;
            }
        }

        private bool ElementAccessAllowed(IOperation access)
        {
            // A deconstruction's element gets a value nothing here follows.
            if (access.Parent is ITupleOperation && WriteTargets.IsTarget(access))
            {
                return false;
            }

            switch (access.Parent)
            {
                case ICoalesceAssignmentOperation coalesce when ReferenceEquals(coalesce.Target, access):
                    return ValueProven(coalesce.Value);
                case ISimpleAssignmentOperation assignment when ReferenceEquals(assignment.Target, access):
                    return !assignment.IsRef && ValueProven(assignment.Value);
                case ICompoundAssignmentOperation compound when ReferenceEquals(compound.Target, access):
                case IIncrementOrDecrementOperation:
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out }:
                case IAddressOfOperation:
                    return false;
                default:
                    return true;
            }
        }
    }
}
