using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        // Fact 8. A method is pure when it writes nothing but its own locals and parameters, and calls only pure methods and
        // the operation table. It also reads nothing that can change while a caller's argument stays the same: a mutable
        // field, an array element, the state behind a reference.
        private bool ComputePurity(IMethodSymbol method)
        {
            if (method.MethodKind != MethodKind.Ordinary
                || method.ReturnsVoid
                || method.IsAbstract || method.IsVirtual || method.IsOverride || method.IsExtern || method.IsAsync
                || method.Parameters.Any(p => p.RefKind != RefKind.None)
                || method.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface)
            {
                return false;
            }

            var body = _bodies.BodyOf(method);
            return body is not null && OwnOperations(body.Root).All(IsPureOperation) && !HasNestedFunction(body.Root);
        }

        private static bool HasNestedFunction(IOperation root) =>
            root.DescendantsAndSelf().Any(o => o is IAnonymousFunctionOperation or ILocalFunctionOperation && !ReferenceEquals(o, root));

        private bool IsPureOperation(IOperation operation)
        {
            switch (operation)
            {
                case IAwaitOperation or ILockOperation or IObjectCreationOperation or IAnonymousObjectCreationOperation
                    or IForEachLoopOperation or IUsingOperation or IUsingDeclarationOperation or IArrayElementReferenceOperation
                    or IEventReferenceOperation or IMethodReferenceOperation or IDelegateCreationOperation or IAddressOfOperation:
                    return false;
                case ISimpleAssignmentOperation assignment:
                    return IsLocalTarget(assignment.Target) && !assignment.IsRef;
                case ICoalesceAssignmentOperation coalesce:
                    return IsLocalTarget(coalesce.Target);
                case ICompoundAssignmentOperation compound:
                    return IsLocalTarget(compound.Target) && IsPureOperator(compound.OperatorMethod);
                case IIncrementOrDecrementOperation increment:
                    return IsLocalTarget(increment.Target) && IsPureOperator(increment.OperatorMethod);
                case IDeconstructionAssignmentOperation deconstruction:
                    return IsLocalTarget(deconstruction.Target);
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out or RefKind.In } argument:
                    return IsLocalTarget(argument.Value);
                case IBinaryOperation binary:
                    return IsPureOperator(binary.OperatorMethod);
                case IUnaryOperation unary:
                    return IsPureOperator(unary.OperatorMethod);
                case IConversionOperation conversion:
                    return IsPureOperator(conversion.OperatorMethod);
                case IInvocationOperation invocation:
                    return IsPureCall(invocation);
                case IFieldReferenceOperation field:
                    return IsImmutableField(field.Field);
                case IPropertyReferenceOperation property:
                    return IsImmutableProperty(property);
                default:
                    return operation.Kind is not (OperationKind.DynamicInvocation or OperationKind.DynamicMemberReference
                        or OperationKind.DynamicObjectCreation or OperationKind.DynamicIndexerAccess);
            }
        }

        private static bool IsSimpleType(ITypeSymbol type) =>
            FactTypes.FamilyOf(type) != FactFamily.Other || type.SpecialType == SpecialType.System_String;

        private static bool IsImmutableField(IFieldSymbol field) => IsSimpleType(field.Type) && (field.IsConst || field.IsReadOnly);

        private bool IsImmutableProperty(IPropertyReferenceOperation reference)
        {
            var property = reference.Property;
            if (!property.Parameters.IsEmpty)
            {
                return false;
            }

            if (FactCalls.IsLibraryProperty(property, Engine.WellKnown.CompilationOf(reference)))
            {
                return string.Equals(property.Name, "Length", System.StringComparison.Ordinal)
                    && (property.ContainingType.SpecialType == SpecialType.System_String || reference.Instance?.Type is IArrayTypeSymbol);
            }

            return IsSimpleType(property.Type) && property.SetMethod is null && TrackedValue.BackingFieldOf(property, _compilation) is not null;
        }

        private static bool IsLocalTarget(IOperation target)
        {
            switch (FactContext.Unwrap(target))
            {
                case ILocalReferenceOperation:
                case IParameterReferenceOperation { Parameter.RefKind: RefKind.None }:
                case IDeclarationExpressionOperation:
                    return true;
                case ITupleOperation tuple:
                    return tuple.Elements.All(IsLocalTarget);
                default:
                    return false;
            }
        }

        // An operator of the operation table (a built-in one has no method), or a pure operator of the compilation.
        private bool IsPureOperator(IMethodSymbol? method) =>
            method is null || FactCalls.IsOperationTable(method) || (IsInCompilation(method) && IsPure(method));

        private bool IsInCompilation(IMethodSymbol method) => WellKnown.HasSourceLocation(method, _compilation);

        private bool IsPureCall(IInvocationOperation invocation)
        {
            var target = invocation.TargetMethod.OriginalDefinition;
            if (FactCalls.IsOperationTable(target) || (!IsInCompilation(target) && ValidityTests.IsPureValidityInvocation(invocation)))
            {
                return true;
            }

            bool plainReceiver = invocation.Instance is null
                || invocation.Instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance };
            return plainReceiver && IsInCompilation(target) && IsPure(target);
        }
    }
}
