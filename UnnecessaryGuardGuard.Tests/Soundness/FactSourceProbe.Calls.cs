using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    internal sealed partial class FactSourceProbe
    {
        private void ClassifyInvocation(IInvocationOperation invocation, ISymbol? current)
        {
            IMethodSymbol target = invocation.TargetMethod;
            INamedTypeSymbol owner = target.ContainingType;
            if (InSource(target))
            {
                ClassifyUserCall(invocation, target, current);
            }
            else if (InSystem(owner))
            {
                ClassifyLibraryCall(invocation, target, owner);
            }
        }

        private void ClassifyLibraryCall(IInvocationOperation invocation, IMethodSymbol target, INamedTypeSymbol owner)
        {
            string name = target.Name;
            if (owner.Name is "Math" or "MathF")
            {
                ValueKind family = KindOf(target.ReturnType);
                Add("math:" + (family is ValueKind.Float or ValueKind.Int ? KindName(family) : "other") + ":" + name);
            }
            else if (owner.SpecialType is SpecialType.System_Double or SpecialType.System_Single && name.StartsWith("Is", StringComparison.Ordinal))
            {
                Add("pred:" + name);
            }
            else if (owner.SpecialType == SpecialType.System_String && name is "IsNullOrEmpty" or "IsNullOrWhiteSpace")
            {
                Add("pred:" + name);
                NoteNullOperand(Strip(invocation.Arguments[0].Value));
            }
            else if (name.StartsWith("ThrowIf", StringComparison.Ordinal))
            {
                Add("throwif:" + owner.Name + "." + name);
            }
            else if (string.Equals(owner.Name, "Interlocked", StringComparison.Ordinal))
            {
                Add("kill:interlocked");
            }
            else if (string.Equals(owner.Name, "JsonSerializer", StringComparison.Ordinal) && string.Equals(name, "Deserialize", StringComparison.Ordinal))
            {
                _jsonCall = true;
            }
            else if (owner.Name is "MethodInfo" or "MethodBase" && string.Equals(name, "Invoke", StringComparison.Ordinal))
            {
                Add("call:reflection-invoke");
            }
            else if (target.MethodKind == MethodKind.Ordinary)
            {
                Add(KindOf(target.ReturnType) == ValueKind.Float ? "call:foreign-float" : "call:library");
            }
        }

        private void ClassifyUserCall(IInvocationOperation invocation, IMethodSymbol target, ISymbol? current)
        {
            _userCall = true;
            _callSites[target.OriginalDefinition] = _callSites.GetValueOrDefault(target.OriginalDefinition) + 1;
            ValueKind returns = KindOf(target.ReturnType);
            if (returns == ValueKind.Float)
            {
                Add("call:user-float");
            }
            else if (returns == ValueKind.Int)
            {
                Add("call:user-int");
            }
            else if (IsNonNullReference(target.ReturnType))
            {
                Add("call:user-ref");
            }

            if (current is IMethodSymbol caller && SymbolEqualityComparer.Default.Equals(caller.OriginalDefinition, target.OriginalDefinition))
            {
                Add("call:recursive");
            }

            if (invocation.Arguments.Any(argument => argument.Parameter is { RefKind: not RefKind.None }))
            {
                Add("param:ref-out");
            }

            foreach (IArgumentOperation argument in invocation.Arguments)
            {
                Add(IsConstant(argument.Value) ? "param:caller-constant" : "param:caller-tracked");
            }

            if (AncestorsOf(invocation).Any(ancestor => ancestor is IAnonymousFunctionOperation or ILocalFunctionOperation))
            {
                Add("param:lambda-caller");
            }

            if (KindOf(target.ReturnType) == ValueKind.Bool && !target.Parameters.IsEmpty && target.MethodKind == MethodKind.Ordinary)
            {
                ClassifyPredicateCall(invocation, target);
            }
        }

        private void ClassifyPredicateCall(IInvocationOperation invocation, IMethodSymbol target)
        {
            Add("pure:predicate-call");
            if (invocation.Arguments.Any(argument => IsConstant(argument.Value)))
            {
                Add("pure:predicate-constant");
            }

            if (!target.IsStatic)
            {
                Add("pure:instance-predicate");
            }
        }

        private void ClassifyProperty(IPropertyReferenceOperation reference)
        {
            IPropertySymbol property = reference.Property;
            ITypeSymbol? instanceType = reference.Instance?.Type;
            bool nullable = instanceType is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };
            if (property.Name is "Length" or "Count" && instanceType is not null)
            {
                Add(instanceType is IArrayTypeSymbol ? "len:array" : instanceType.SpecialType == SpecialType.System_String ? "len:string" : "len:collection");
            }
            else if (nullable && string.Equals(property.Name, "HasValue", StringComparison.Ordinal))
            {
                Add("prop:HasValue");
            }
            else if (nullable && string.Equals(property.Name, "Value", StringComparison.Ordinal))
            {
                Add("prop:Value");
            }
            else if (string.Equals(property.Name, "IsEmpty", StringComparison.Ordinal))
            {
                Add("prop:IsEmpty");
            }

            if (property.Locations.Any(static location => location.IsInSource))
            {
                if (reference.Instance is not null and not IInstanceReferenceOperation && (property.SetMethod is null || property.SetMethod.IsInitOnly))
                {
                    Add("field:other-instance");
                }

                if (IsNonNullReference(property.Type) && property.ContainingType.TypeKind == TypeKind.Class)
                {
                    _jsonPropertyRead = true;
                }
            }
        }

        private void ClassifyField(IFieldReferenceOperation reference)
        {
            IFieldSymbol field = reference.Field;
            if (!field.IsConst && !field.IsReadOnly)
            {
                _fieldRead = true;
            }

            if (field.IsReadOnly && reference.Instance is not null and not IInstanceReferenceOperation)
            {
                Add("field:other-instance");
            }

            if (field.ContainingType is { IsValueType: true, TypeKind: TypeKind.Struct } owner && IsNonNullReference(field.Type))
            {
                _structsWithRefField.Add(owner);
            }
        }

        private void ClassifyElement(IArrayElementReferenceOperation element)
        {
            Add("elem:array");
            bool written = element.Parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Target, element);
            if (element.ArrayReference.Type is IArrayTypeSymbol array && IsNonNullReference(array.ElementType) && !written)
            {
                _elementReads.Add(array.ElementType);
            }
        }

        private void ClassifyWrite(IOperation op)
        {
            switch (op)
            {
                case IVariableDeclaratorOperation declarator:
                    if (declarator.Symbol.RefKind != RefKind.None)
                    {
                        Add("kill:ref-local");
                    }

                    if (declarator.Initializer is { Value: { } value })
                    {
                        ClassifyAssignmentValue(declarator.Symbol.Type, value);
                    }

                    break;
                case ISimpleAssignmentOperation assignment:
                    ClassifyWriteTarget(assignment, assignment.Target);
                    ClassifyAssignmentValue(assignment.Target.Type, assignment.Value);
                    if (Strip(assignment.Target) is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation)
                    {
                        Add("assign:overwrite");
                    }

                    break;
                case ICompoundAssignmentOperation compound:
                    Add("assign:compound");
                    ClassifyWriteTarget(compound, compound.Target);
                    break;
                case IIncrementOrDecrementOperation increment:
                    if (increment.Syntax.Parent is not ForStatementSyntax)
                    {
                        Add("assign:increment");
                    }

                    ClassifyWriteTarget(increment, increment.Target);
                    break;
                default:
                    break;
            }
        }

        private void ClassifyAssignmentValue(ITypeSymbol? targetType, IOperation value)
        {
            IOperation stripped = Strip(value);
            if (IsConstant(value))
            {
                Add(KindOf(targetType) == ValueKind.String ? "assign:string-literal" : "assign:constant");
            }
            else if (KindOf(targetType) == ValueKind.Float && stripped is ILocalReferenceOperation or IParameterReferenceOperation or IArrayElementReferenceOperation or IFieldReferenceOperation)
            {
                Add("assign:copy");
            }
            else if (IsNonNullReference(targetType) && stripped is IInvocationOperation)
            {
                Add("decl:write-from-call");
            }
        }

        private void ClassifyWriteTarget(IOperation write, IOperation target)
        {
            switch (Strip(target))
            {
                case IArrayElementReferenceOperation:
                    Add("kill:element-write");
                    break;
                case IPropertyReferenceOperation { Property.SetMethod.IsInitOnly: false }:
                    Add("kill:property-setter");
                    break;
                case ILocalReferenceOperation local:
                    ISymbol? function = AncestorsOf(write)
                        .Select(ancestor => ancestor switch
                        {
                            IAnonymousFunctionOperation lambda => (ISymbol)lambda.Symbol,
                            ILocalFunctionOperation localFunction => localFunction.Symbol,
                            _ => null,
                        })
                        .FirstOrDefault(symbol => symbol is not null);
                    if (function is not null && !SymbolEqualityComparer.Default.Equals(local.Local.ContainingSymbol, function))
                    {
                        Add("kill:lambda-write");
                    }

                    break;
                default:
                    break;
            }
        }
    }
}
