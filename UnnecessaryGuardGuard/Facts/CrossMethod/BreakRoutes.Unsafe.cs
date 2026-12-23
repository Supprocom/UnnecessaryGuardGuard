using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class BreakRoutes
    {
        internal sealed partial class Collector
        {
            /// <summary>A write through a pointer: <c>*p = e</c>, <c>p[i] = e</c> or <c>p->f = e</c>.</summary>
            private sealed class PointerWrite
            {
                public PointerWrite(RouteSite site, IMethodSymbol? function, IOperation? value, IOperation? root)
                {
                    Site = site;
                    Function = function;
                    Value = value;
                    Root = root;
                }

                public RouteSite Site { get; }

                public IMethodSymbol? Function { get; }

                public IOperation? Value { get; }

                public IOperation? Root { get; }
            }

            private void VisitPropertyReference(IPropertyReferenceOperation property, IMethodSymbol function)
            {
                HashSet<IMethodSymbol> calls = GetSet(_calls, function);
                if (property.Property.GetMethod is { } getter)
                {
                    calls.Add(getter.OriginalDefinition);
                }

                if (property.Property.SetMethod is { } setter)
                {
                    calls.Add(setter.OriginalDefinition);
                }
            }

            private void VisitAddressOf(IAddressOfOperation address, IMethodSymbol? function)
            {
                _routes.HandToMemoryCode(Strip(address.Reference).Type);
                if (function is not null && Strip(address.Reference) is IFieldReferenceOperation { Field: { } field })
                {
                    if (!_addresses.TryGetValue(function, out List<IFieldSymbol>? fields))
                    {
                        fields = new List<IFieldSymbol>();
                        _addresses.Add(function, fields);
                    }

                    fields.Add(field.OriginalDefinition);
                }
            }

            private void VisitAssignment(IOperation assignment, IOperation target, ISimpleAssignmentOperation? simple, IMethodSymbol? function, IOperation? root)
            {
                if (IsPointerTarget(target))
                {
                    _pointerWrites.Add(new PointerWrite(SiteOf(RouteKind.UnsafeWrite, assignment), function, simple?.Value, root));
                }
            }

            private static bool IsPointerTarget(IOperation target)
            {
                SyntaxNode syntax = target.Syntax;
                return syntax.IsKind(SyntaxKind.PointerIndirectionExpression) || syntax.IsKind(SyntaxKind.PointerMemberAccessExpression)
                    || (syntax.IsKind(SyntaxKind.ElementAccessExpression) && target.ChildOperations.Any(child => child.Type is IPointerTypeSymbol))
                    || (syntax.IsKind(SyntaxKind.ParenthesizedExpression) && target.ChildOperations.Any(child => child.Syntax.IsKind(SyntaxKind.PointerIndirectionExpression)));
            }

            // Interop (R3): a call or creation in System.Runtime.InteropServices, or of an extern method, can write any field passed by ref, out, in
            // or pointer, and calls back any delegate handed to it.
            private void VisitInterop(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, string ns, IMethodSymbol? function)
            {
                bool isExtern = target.IsExtern && !IsUnsafeAccessor(target);
                if ((!UnderSdk(target.ContainingType, "System.Runtime.InteropServices") && !isExtern) || IsNativeAllocation(target))
                {
                    return;
                }

                foreach (IArgumentOperation argument in arguments.Where(TakesDelegate))
                {
                    if (FunctionsOf(argument.Value) is { } functions)
                    {
                        RouteSite callback = SiteOf(RouteKind.Interop, call);
                        foreach (IParameterSymbol parameter in functions.SelectMany(method => method.Parameters))
                        {
                            _routes.AddEdge(parameter, callback, null);
                        }

                        _callbacks.Add((SiteOf(RouteKind.Entry, call), functions));
                    }
                }

                AddWriteTargets(RouteKind.Interop, call, target, arguments, function);
            }

            // NativeMemory's allocators take sizes and hand back fresh native memory: they write nothing the code holds.
            private bool IsNativeAllocation(IMethodSymbol method) =>
                method.Name is "Alloc" or "AllocZeroed" or "AlignedAlloc" && IsNamed(method.ContainingType, "System.Runtime.InteropServices.NativeMemory");

            private void VisitUnsafeClass(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, INamedTypeSymbol owner, IMethodSymbol? function)
            {
                if (IsNamed(owner, "System.Runtime.CompilerServices.Unsafe"))
                {
                    AddWriteTargets(RouteKind.UnsafeWrite, call, target, arguments, function);
                }
            }

            private bool IsUnsafeAccessor(IMethodSymbol method) =>
                method.GetAttributes().Any(attribute => attribute.AttributeClass is { } cls && IsNamed(cls, "System.Runtime.CompilerServices.UnsafeAccessorAttribute"));

            // The fields the call can write: the field passed by ref, out, in or pointer; a struct passed that way (its fields); the type argument's fields.
            private void AddWriteTargets(RouteKind kind, IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, IMethodSymbol? function)
            {
                RouteSite site = SiteOf(kind, call);
                bool resolved = false;
                bool hasInput = target.TypeArguments.Length > 0;
                foreach (IArgumentOperation argument in arguments)
                {
                    hasInput |= !argument.Value.ConstantValue.HasValue;
                    _routes.HandToMemoryCode(Strip(argument.Value).Type);
                    resolved |= AddCarriedTarget(site, argument, function);
                }

                if (!resolved)
                {
                    foreach (ITypeSymbol typeArgument in target.TypeArguments)
                    {
                        if (typeArgument is INamedTypeSymbol named)
                        {
                            _writtenByType.Add((site, named.OriginalDefinition));
                            resolved = true;
                        }
                    }
                }

                if (!resolved && hasInput)
                {
                    _routes.AddUnresolved(site, null, ReachMask.Members);
                }
            }

            // What one argument that carries a reference (ref, out, in, a pointer) can write; false when the argument carries nothing or nothing known.
            private bool AddCarriedTarget(RouteSite site, IArgumentOperation argument, IMethodSymbol? function)
            {
                IOperation value = Strip(argument.Value);
                bool carried = argument.Parameter is { RefKind: not RefKind.None } or { Type: IPointerTypeSymbol };
                if (value is IAddressOfOperation address)
                {
                    value = Strip(address.Reference);
                    carried = true;
                }

                if (!carried)
                {
                    return false;
                }

                if (value is IFieldReferenceOperation reference)
                {
                    _routes.AddEdge(reference.Field, site, null);
                    if (reference.Field.Type is INamedTypeSymbol { IsValueType: true } structType && IsInSource(structType))
                    {
                        _writtenByType.Add((site, structType.OriginalDefinition));
                    }

                    return true;
                }

                if (value.Type is INamedTypeSymbol { IsValueType: true } valueType && IsInSource(valueType))
                {
                    _writtenByType.Add((site, valueType.OriginalDefinition));
                    return true;
                }

                if (value.Type is IPointerTypeSymbol)
                {
                    // A pointer in a local or parameter: it points where the method took addresses of fields.
                    _pendingPointerCalls.Add((site, function));
                    return true;
                }

                return value is ILocalReferenceOperation;
            }

            // Amendment b: Expression.Field, Property, PropertyOrField and Call with a name are reflection by name, compiled or not.
            private void VisitExpression(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, INamedTypeSymbol owner, IMethodSymbol? function, IOperation? root)
            {
                if (!IsNamed(owner, "System.Linq.Expressions.Expression") || target.Name is not ("Field" or "Property" or "PropertyOrField" or "Call"))
                {
                    return;
                }

                IArgumentOperation? nameArgument = arguments.FirstOrDefault(argument => argument.Parameter?.Type.SpecialType == SpecialType.System_String);
                if (nameArgument is null)
                {
                    return;
                }

                RouteSite site = SiteOf(RouteKind.Reflection, call);
                MemberKinds kinds = target.Name switch
                {
                    "Field" => MemberKinds.Field,
                    "Property" => MemberKinds.Property,
                    "PropertyOrField" => MemberKinds.FieldOrProperty,
                    "Call" => MemberKinds.Method,
                    _ => throw new System.Diagnostics.UnreachableException(),
                };
                IArgumentOperation? typeArgument = arguments.FirstOrDefault(argument => argument.Parameter?.Type is INamedTypeSymbol named && IsNamed(named, "System.Type"));
                IArgumentOperation? receiver = arguments.FirstOrDefault(argument => argument.Parameter?.Type is INamedTypeSymbol named && IsNamed(named, "System.Linq.Expressions.Expression"));
                TypeReach reach = typeArgument is not null ? ResolveType(typeArgument.Value) : ExpressionTypeOf(receiver?.Value, root);
                if (reach.IsUnknown)
                {
                    _routes.AddUnresolved(site, null, Everything);
                    return;
                }

                string? name = nameArgument.Value.ConstantValue is { HasValue: true, Value: string constant } ? constant : null;
                if (name is null || reach.ScopedUnresolved)
                {
                    _routes.AddUnresolved(site, ScopeOf(reach.Types), Everything);
                    return;
                }

                Values values = ExpressionValues(call, target, arguments, function, root);
                foreach (ISymbol member in MembersOf(reach.Types, name, kinds, instance: true, isStatic: true, inherited: true))
                {
                    AddMemberEdges(site, member, values);
                }
            }

            // The type an expression-tree node has: Expression.Parameter(typeof(T)), Expression.Constant(x) (the static type of x), through a local that is assigned once.
            private TypeReach ExpressionTypeOf(IOperation? expression, IOperation? root)
            {
                if (expression is null)
                {
                    return TypeReach.Unknown;
                }

                IOperation value = FollowLocal(Strip(expression), root);
                if (value is not IInvocationOperation { TargetMethod: { } method } invocation || !IsNamed(method.ContainingType, "System.Linq.Expressions.Expression"))
                {
                    return TypeReach.Unknown;
                }

                IArgumentOperation? first = invocation.Arguments.FirstOrDefault();
                switch (method.Name)
                {
                    case "Parameter" or "Variable":
                        return first is null ? TypeReach.Unknown : ResolveType(first.Value);
                    case "Constant":
                        return first is null ? TypeReach.Unknown : RuntimeTypeOf(Strip(first.Value));
                    default:
                        return TypeReach.Unknown;
                }
            }

            private static IOperation FollowLocal(IOperation value, IOperation? root)
            {
                if (value is not ILocalReferenceOperation { Local: { } local } reference
                    || local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not Microsoft.CodeAnalysis.CSharp.Syntax.VariableDeclaratorSyntax { Initializer.Value: { } initializer }
                    || reference.SemanticModel is not { } model
                    || root is null)
                {
                    return value;
                }

                bool reassigned = root.DescendantsAndSelf().Any(candidate =>
                    WriteTargets.AssignedBy(candidate).Any(target => target is ILocalReferenceOperation assigned && SymbolEqualityComparer.Default.Equals(assigned.Local, local)));
                return reassigned || model.GetOperation(initializer) is not { } initial ? value : Strip(initial);
            }

            // The values a by-name expression node gets: Expression.Assign(node, Expression.Constant(c)) writes c; Expression.Call(..., Expression.Constant(c)) passes c.
            private Values ExpressionValues(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, IMethodSymbol? function, IOperation? root)
            {
                if (string.Equals(target.Name, "Call", StringComparison.Ordinal))
                {
                    IArgumentOperation? parameters = arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, "arguments", StringComparison.Ordinal));
                    if (parameters is null || ElementsOf(parameters.Value) is not { } elements)
                    {
                        return Values.Unknown;
                    }

                    return new Values(elements.Select(ConstantOf).ToList(), null, function, root);
                }

                IOperation? parent = call.Parent;
                while (parent is IParenthesizedOperation or IConversionOperation)
                {
                    parent = parent.Parent;
                }

                if (parent is IArgumentOperation { Parent: IInvocationOperation { TargetMethod: { Name: "Assign" } assignMethod } assign } argument
                    && Engine.WellKnown.IsType(assignMethod.ContainingType, assign.SemanticModel?.Compilation, "System.Linq.Expressions.Expression") && assign.Arguments.Length == 2 && ReferenceEquals(assign.Arguments[0], argument))
                {
                    IOperation? written = ConstantOf(assign.Arguments[1].Value);
                    return written is null ? Values.Unknown : new Values(null, written, function, root);
                }

                return Values.Unknown;
            }

            // Expression.Constant(c) is the value c; anything else is no value known.
            private IOperation? ConstantOf(IOperation node)
            {
                IOperation value = Strip(node);
                return value is IInvocationOperation { TargetMethod: { Name: "Constant" } method } constant
                    && IsNamed(method.ContainingType, "System.Linq.Expressions.Expression")
                    && constant.Arguments is [var constantArgument, ..]
                    ? Strip(constantArgument.Value)
                    : null;
            }
        }
    }
}
