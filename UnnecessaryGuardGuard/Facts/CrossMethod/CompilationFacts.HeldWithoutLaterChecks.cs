using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    // The contract checker does not check a getter against its property, a write against a base's or an interface's contract, a
    // `??=` or a deconstruction, or what a collection expression adds. A range that would rest on one of those is no fact.
    internal sealed partial class CompilationFacts
    {
        private Contract? ContractOf(ISymbol key) =>
            RoutedContractOf(key) is { } contract && !RestsOnALaterCheck(key, contract) ? contract : null;

        private bool RestsOnALaterCheck(ISymbol key, Contract contract) =>
            key switch
            {
                IParameterSymbol { ContainingSymbol: IMethodSymbol method } => IsAddOfAnExpression(method),
                IFieldSymbol { AssociatedSymbol: IPropertySymbol property } => !IsHeldWithoutLaterChecks(property, contract),
                IFieldSymbol field => Index.IsWrittenByCoalesceOrDeconstruction(field),
                IPropertySymbol property => !IsHeldWithoutLaterChecks(property, contract),
                IMethodSymbol method => IsImplementedWhereTheInterfaceIsNotNamed(method),
                _ => false,
            };

        private bool IsAddOfAnExpression(IMethodSymbol method) =>
            method.Name == WellKnownMemberNames.CollectionInitializerAddMethodName
            && (method.IsExtensionMethod ? Index.HasFilledExpressions : Index.IsFilledByExpression(method.ContainingType));

        // A return is checked against the interfaces the method's own type names, not one a derived type adds.
        private bool IsImplementedWhereTheInterfaceIsNotNamed(IMethodSymbol method) =>
            method.ContainingType is { TypeKind: TypeKind.Interface } named
            && InterfaceImplementations.ImplementationsOf(_compilation, method).Any(implementation =>
                !implementation.ContainingType.AllInterfaces.Contains(named, SymbolEqualityComparer.Default));

        // The property, every one a write of it can go through, and every one that stands in for it holds its value in a field
        // its getter hands out, asks as much, and is written only in forms the checker sees.
        private bool IsHeldWithoutLaterChecks(IPropertySymbol property, Contract contract)
        {
            if (!HandsOutWhatWasWritten(property) || Index.IsWrittenByCoalesceOrDeconstruction(property))
            {
                return false;
            }

            if (property.SetMethod is { } setter
                && InterfaceImplementations.CalledThrough(_compilation, setter).Any(route =>
                    route.AssociatedSymbol is { } slot && Index.IsWrittenByCoalesceOrDeconstruction(slot)))
            {
                return false;
            }

            return StandIns(property).All(other =>
                HandsOutWhatWasWritten(other)
                && !Index.IsWrittenByCoalesceOrDeconstruction(other)
                && Contract.Of(other) is { } asked
                && asked.IsAtLeastAsTightAs(contract));
        }

        // An abstract or interface property has no getter of its own; one of another assembly is that build's business.
        private static bool HandsOutWhatWasWritten(IPropertySymbol property) =>
            property.DeclaringSyntaxReferences.IsEmpty || property.IsAbstract || TrackedValue.HandsOutItsField(property);

        private IEnumerable<IPropertySymbol> StandIns(IPropertySymbol property)
        {
            if (property.ContainingType.TypeKind == TypeKind.Interface)
            {
                IMethodSymbol? accessor = property.GetMethod ?? property.SetMethod;
                return accessor is null
                    ? Enumerable.Empty<IPropertySymbol>()
                    : InterfaceImplementations.ImplementationsOf(_compilation, accessor).Select(static held => held.AssociatedSymbol).OfType<IPropertySymbol>();
            }

            return property.IsVirtual || property.IsAbstract || property.IsOverride
                ? SourceNamedTypes().SelectMany(type => type.GetMembers(property.Name).OfType<IPropertySymbol>()).Where(other => Overrides(other, property))
                : Enumerable.Empty<IPropertySymbol>();
        }
    }
}
