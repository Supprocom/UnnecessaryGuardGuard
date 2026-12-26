using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class BreakRoutes
    {
        internal sealed partial class Collector
        {
            private const int InstanceFlag = 4;
            private const int StaticFlag = 8;
            private const int DeclaredOnlyFlag = 2;

            private static readonly List<INamedTypeSymbol> NoTypes = new();

            private List<INamedTypeSymbol>? _sourceTypes;
            private Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>>? _derivedByAncestor;
            private List<INamedTypeSymbol>? _allExceptObject;

            /// <summary>The members a route reaches: the Type it works on, and the Type's kind of members.</summary>
            private enum MemberKinds
            {
                None,
                Method,
                Field,
                Property,
                FieldOrProperty,
                Constructor,
                All,
            }

            private List<INamedTypeSymbol> SourceTypes => _sourceTypes ??= CollectSourceTypes();

            private List<INamedTypeSymbol> CollectSourceTypes()
            {
                var found = new List<INamedTypeSymbol>();
                var pending = new Stack<INamespaceOrTypeSymbol>();
                pending.Push(_compilation.Assembly.GlobalNamespace);
                while (pending.Count > 0)
                {
                    INamespaceOrTypeSymbol current = pending.Pop();
                    if (current is INamedTypeSymbol type)
                    {
                        found.Add(type);
                    }

                    foreach (INamespaceOrTypeSymbol member in current.GetMembers().OfType<INamespaceOrTypeSymbol>())
                    {
                        pending.Push(member);
                    }
                }

                return found;
            }

            private bool IsInSource(ISymbol symbol) =>
                symbol.DeclaringSyntaxReferences.Any(reference => _compilation.ContainsSyntaxTree(reference.SyntaxTree));

            /// <summary>The Types a reflection call works on: a list, one scope that is not resolved, or no knowledge at all.</summary>
            private sealed class TypeReach
            {
                public static readonly TypeReach Unknown = new(new List<INamedTypeSymbol>(), scopedUnresolved: false, unknown: true);

                public TypeReach(List<INamedTypeSymbol> types, bool scopedUnresolved, bool unknown)
                {
                    Types = types;
                    ScopedUnresolved = scopedUnresolved;
                    IsUnknown = unknown;
                }

                public List<INamedTypeSymbol> Types { get; }

                /// <summary>The types are known as a scope, but a member of them can't be told (a name that is not constant, a type outsiders can derive from).</summary>
                public bool ScopedUnresolved { get; }

                public bool IsUnknown { get; }
            }

            /// <summary>What a value call (Invoke, SetValue, CreateInstance) passes: the values in order, or one value, or nothing known.</summary>
            private sealed class Values
            {
                public static readonly Values Unknown = new(null, null, null, null);

                public Values(IReadOnlyList<IOperation?>? positional, IOperation? single, IMethodSymbol? function, IOperation? root)
                {
                    Positional = positional;
                    Single = single;
                    Function = function;
                    Root = root;
                }

                public IReadOnlyList<IOperation?>? Positional { get; }

                public IOperation? Single { get; }

                public IMethodSymbol? Function { get; }

                public IOperation? Root { get; }
            }

            private TypeReach ResolveType(IOperation? expression)
            {
                if (expression is null)
                {
                    return TypeReach.Unknown;
                }

                IOperation value = Strip(expression);
                if (value is ITypeOfOperation typeOf)
                {
                    return typeOf.TypeOperand is ITypeParameterSymbol ? TypeReach.Unknown : ReachOf(typeOf.TypeOperand);
                }

                if (value is IInvocationOperation { TargetMethod: { Name: "GetType", Parameters.Length: 0, ContainingType.SpecialType: SpecialType.System_Object } } getType)
                {
                    return RuntimeTypeOf(getType.Instance);
                }

                return TypeReach.Unknown;
            }

            private TypeReach ReachOf(ITypeSymbol type)
            {
                var types = new List<INamedTypeSymbol>();
                if (type is INamedTypeSymbol named && IsInSource(named))
                {
                    types.Add(named.OriginalDefinition);
                }

                return new TypeReach(types, scopedUnresolved: false, unknown: false);
            }

            // Amendment d: the type of x.GetType() is the static type of x (sealed type or struct), or that type and every type derived from it.
            private TypeReach RuntimeTypeOf(IOperation? instance)
            {
                ITypeSymbol? type = instance?.Type;
                if (type is null or ITypeParameterSymbol)
                {
                    return TypeReach.Unknown;
                }

                if (type is not INamedTypeSymbol named)
                {
                    return new TypeReach(new List<INamedTypeSymbol>(), scopedUnresolved: false, unknown: false);
                }

                TypeReach own = ReachOf(named);
                if (named.IsSealed || named.IsValueType)
                {
                    return own;
                }

                var types = new List<INamedTypeSymbol>(own.Types);
                types.AddRange(DerivedFrom(named));
                bool exposed = _isPackable && own.Types.Count > 0 && IsExternallyVisible(named);
                return new TypeReach(types, exposed, unknown: false);
            }

            private List<INamedTypeSymbol> DerivedFrom(INamedTypeSymbol baseType)
            {
                INamedTypeSymbol original = baseType.OriginalDefinition;
                if (original.SpecialType == SpecialType.System_Object)
                {
                    return _allExceptObject ??= SourceTypes
                        .Where(type => !SymbolEqualityComparer.Default.Equals(type, original))
                        .ToList();
                }

                Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>> map = _derivedByAncestor ??= BuildDerivedByAncestor();
                return map.TryGetValue(original, out List<INamedTypeSymbol>? derived) ? derived : NoTypes;
            }

            private Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>> BuildDerivedByAncestor()
            {
                var map = new Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>>(SymbolEqualityComparer.Default);
                var seenParents = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
                foreach (INamedTypeSymbol type in SourceTypes)
                {
                    seenParents.Clear();
                    for (INamedTypeSymbol? current = type.BaseType; current is not null; current = current.BaseType)
                    {
                        INamedTypeSymbol ancestor = current.OriginalDefinition;
                        if (ancestor.SpecialType != SpecialType.System_Object
                            && !SymbolEqualityComparer.Default.Equals(ancestor, type)
                            && seenParents.Add(ancestor))
                        {
                            AddDerived(map, ancestor, type);
                        }
                    }

                    foreach (INamedTypeSymbol contract in type.AllInterfaces)
                    {
                        INamedTypeSymbol ancestor = contract.OriginalDefinition;
                        if (!SymbolEqualityComparer.Default.Equals(ancestor, type) && seenParents.Add(ancestor))
                        {
                            AddDerived(map, ancestor, type);
                        }
                    }
                }

                return map;
            }

            private static void AddDerived(Dictionary<INamedTypeSymbol, List<INamedTypeSymbol>> map, INamedTypeSymbol ancestor, INamedTypeSymbol type)
            {
                if (!map.TryGetValue(ancestor, out List<INamedTypeSymbol>? list))
                {
                    list = new List<INamedTypeSymbol>();
                    map.Add(ancestor, list);
                }

                list.Add(type);
            }

            internal static bool IsExternallyVisible(INamedTypeSymbol type)
            {
                for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
                {
                    if (current.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal))
                    {
                        return false;
                    }
                }

                return true;
            }

            private static (MemberKinds Kinds, bool Plural) ApiOf(string method) =>
                method switch
                {
                    "GetMethod" => (MemberKinds.Method, false),
                    "GetMethods" => (MemberKinds.Method, true),
                    "GetField" => (MemberKinds.Field, false),
                    "GetFields" => (MemberKinds.Field, true),
                    "GetProperty" => (MemberKinds.Property, false),
                    "GetProperties" => (MemberKinds.Property, true),
                    "GetConstructor" => (MemberKinds.Constructor, false),
                    "GetConstructors" => (MemberKinds.Constructor, true),
                    "GetMember" or "InvokeMember" => (MemberKinds.All, false),
                    "GetEvent" or "GetEvents" or "GetNestedType" or "GetNestedTypes" or "GetInterface" or "GetInterfaces" => (MemberKinds.None, false),
                    _ => (MemberKinds.All, true),
                };

            // A route that cannot tell which member it reaches reaches every parameter and every field and property of the types it may work on.
            private const ReachMask Everything = ReachMask.Parameters | ReachMask.Members;

            private HashSet<INamedTypeSymbol> ScopeOf(IEnumerable<INamedTypeSymbol> types)
            {
                var scope = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
                foreach (INamedTypeSymbol type in types)
                {
                    for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
                    {
                        if (IsInSource(current))
                        {
                            scope.Add(current.OriginalDefinition);
                        }
                    }
                }

                return scope;
            }

            // The binding flags: whether instance members, static members and inherited members count. No flags, or flags that are not constant, count all.
            private (bool Instance, bool Static, bool Inherited) FlagsOf(ImmutableArray<IArgumentOperation> arguments)
            {
                foreach (IArgumentOperation argument in arguments)
                {
                    if (argument.Parameter?.Type is INamedTypeSymbol named && IsNamed(named, "System.Reflection.BindingFlags"))
                    {
                        if (argument.Value.ConstantValue is { HasValue: true, Value: int bits })
                        {
                            bool instance = (bits & InstanceFlag) != 0;
                            bool isStatic = (bits & StaticFlag) != 0;
                            return (instance || !isStatic, isStatic || !instance, (bits & DeclaredOnlyFlag) == 0);
                        }

                        return (true, true, true);
                    }
                }

                return (true, true, true);
            }

            private static string? ConstantName(ImmutableArray<IArgumentOperation> arguments, string parameter, out bool present)
            {
                IArgumentOperation? argument = arguments.FirstOrDefault(candidate => string.Equals(candidate.Parameter?.Name, parameter, StringComparison.Ordinal));
                present = argument is not null;
                return argument?.Value.ConstantValue is { HasValue: true, Value: string name } ? name : null;
            }

            private IEnumerable<ISymbol> MembersOf(IEnumerable<INamedTypeSymbol> types, string? name, MemberKinds kinds, bool instance, bool isStatic, bool inherited)
            {
                foreach (INamedTypeSymbol type in types)
                {
                    for (INamedTypeSymbol? current = type; current is not null && IsInSource(current); current = inherited ? current.BaseType : null)
                    {
                        foreach (ISymbol member in current.GetMembers())
                        {
                            if ((member.IsStatic ? isStatic : instance) && Matches(member, name, kinds))
                            {
                                yield return member;
                            }
                        }
                    }
                }
            }

            private static bool Matches(ISymbol member, string? name, MemberKinds kinds)
            {
                bool kindMatches = member switch
                {
                    IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor } => kinds is MemberKinds.Constructor or MemberKinds.All,
                    IMethodSymbol => kinds is MemberKinds.Method or MemberKinds.All,
                    IFieldSymbol => kinds is MemberKinds.Field or MemberKinds.FieldOrProperty or MemberKinds.All,
                    IPropertySymbol => kinds is MemberKinds.Property or MemberKinds.FieldOrProperty or MemberKinds.All,
                    _ => false,
                };
                return kindMatches && (name is null || string.Equals(member.Name, name, StringComparison.Ordinal));
            }

            private void VisitReflection(
                IOperation call,
                IMethodSymbol target,
                ImmutableArray<IArgumentOperation> arguments,
                IOperation? instance,
                INamedTypeSymbol owner,
                string ns,
                IMethodSymbol? function,
                IOperation? root)
            {
                bool isType = IsNamed(owner, "System.Type");
                bool isActivator = IsNamed(owner, "System.Activator");
                bool isCreateDelegate = IsNamed(owner, "System.Delegate") && string.Equals(target.Name, "CreateDelegate", StringComparison.Ordinal);
                bool inReflection = UnderSdk(owner, "System.Reflection");
                if (!isType && !isActivator && !isCreateDelegate && !inReflection)
                {
                    return;
                }

                RouteSite site = SiteOf(RouteKind.Reflection, call);
                if (inReflection)
                {
                    // A member info or assembly: the Type call that made it has its route. A call on one that no Type call made here reaches anything.
                    IInvocationOperation? origin = OriginOf(instance);
                    if (origin is null)
                    {
                        _routes.AddUnresolved(site, null, ReachMask.Parameters | ReachMask.Members);
                    }
                    else if (IsValueCall(target))
                    {
                        AddTypeCall(site, origin.TargetMethod, origin.Arguments, origin.Instance, ValuesOf(target, arguments, function, root));
                    }

                    return;
                }

                if (!IsReceiverOfValueCall(call))
                {
                    AddTypeCall(site, target, arguments, instance, isActivator ? ValuesOf(target, arguments, function, root) : Values.Unknown);
                }
            }

            private bool IsValueCall(IMethodSymbol target) =>
                UnderSdk(target.ContainingType, "System.Reflection") && target.Name is "Invoke" or "SetValue";

            private IInvocationOperation? OriginOf(IOperation? instance)
            {
                if (instance is null)
                {
                    return null;
                }

                return Strip(instance) is IInvocationOperation { TargetMethod.ContainingType: { } owner } origin && IsNamed(owner, "System.Type") ? origin : null;
            }

            private bool IsReceiverOfValueCall(IOperation call)
            {
                IOperation child = call;
                IOperation? parent = call.Parent;
                while (parent is IParenthesizedOperation or IConversionOperation)
                {
                    child = parent;
                    parent = parent.Parent;
                }

                return parent is IInvocationOperation { Instance: { } receiver } invocation && ReferenceEquals(receiver, child) && IsValueCall(invocation.TargetMethod);
            }

            // The route of a call on a Type (or Activator, or Delegate.CreateDelegate): every member it can reach, with the values it gives them.
            private void AddTypeCall(RouteSite site, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, IOperation? instance, Values values)
            {
                bool isActivator = IsNamed(target.ContainingType, "System.Activator");
                bool isCreateDelegate = IsNamed(target.ContainingType, "System.Delegate");
                (MemberKinds kinds, bool plural) = isActivator ? (MemberKinds.Constructor, false) : isCreateDelegate ? (MemberKinds.Method, false) : ApiOf(target.Name);
                if (kinds == MemberKinds.None)
                {
                    return;
                }

                TypeReach reach = isActivator || isCreateDelegate ? ResolveTypeArgument(target, arguments) : ResolveType(instance);
                if (reach.IsUnknown)
                {
                    _routes.AddUnresolved(site, null, Everything);
                    return;
                }

                string? name = null;
                bool nameResolved = true;
                if (!isActivator && !plural)
                {
                    name = ConstantName(arguments, isCreateDelegate ? "method" : "name", out bool present);
                    nameResolved = !present || name is not null;
                }

                if (reach.ScopedUnresolved || plural || !nameResolved)
                {
                    _routes.AddUnresolved(site, ScopeOf(reach.Types), Everything);
                    return;
                }

                (bool instanceMembers, bool staticMembers, bool inherited) = FlagsOf(arguments);
                foreach (ISymbol member in MembersOf(reach.Types, name, kinds, instanceMembers, staticMembers, inherited))
                {
                    AddMemberEdges(site, member, values);
                }
            }

            private TypeReach ResolveTypeArgument(IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments)
            {
                // UGG override: UGG7001
                // Why: the source of the 1 is the .NET generic factory signature (`Activator.CreateInstance<T>()`, `Delegate.CreateDelegate<T>(...)`), which carries the single target type as its lone type argument.
                if (target.TypeArguments is [var onlyTypeArgument])
                {
                    return onlyTypeArgument is ITypeParameterSymbol ? TypeReach.Unknown : ReachOf(onlyTypeArgument);
                }

                IArgumentOperation? typeArgument = arguments.FirstOrDefault(argument =>
                    argument.Parameter?.Type is INamedTypeSymbol named && IsNamed(named, "System.Type")
                    && (string.Equals(argument.Parameter.Name, "target", StringComparison.Ordinal) || !string.Equals(target.Name, "CreateDelegate", StringComparison.Ordinal)));
                if (typeArgument is not null)
                {
                    return ResolveType(typeArgument.Value);
                }

                IArgumentOperation? first = arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, "firstArgument", StringComparison.Ordinal));
                return first is not null ? RuntimeTypeOf(first.Value) : TypeReach.Unknown;
            }

            private void AddMemberEdges(RouteSite site, ISymbol member, Values values)
            {
                switch (member)
                {
                    case IMethodSymbol method:
                        for (int index = 0; index < method.Parameters.Length; index++)
                        {
                            IParameterSymbol parameter = method.Parameters[index];
                            IOperation? value = values.Positional is { } positional && index < positional.Count ? positional[index] : null;
                            _routes.AddEdge(parameter, site, ValueFor(values, value, parameter.Type));
                        }

                        // A property's setter or init accessor writes the property with its one argument.
                        if (method is { MethodKind: MethodKind.PropertySet, AssociatedSymbol: IPropertySymbol written, Parameters.Length: > 0 })
                        {
                            IOperation? written0 = values.Positional is { Count: > 0 } first ? first[0] : null;
                            _routes.AddEdge(written, site, ValueFor(values, written0, written.Type));
                        }

                        break;
                    case IFieldSymbol or IPropertySymbol:
                        _routes.AddEdge(member, site, ValueFor(values, values.Single, member is IFieldSymbol field ? field.Type : ((IPropertySymbol)member).Type));
                        break;
                    default:
                        break;
                }
            }

            // A value counts only when it can be the member's value as it stands: its type converts to the member's by identity or reference.
            private RouteValue? ValueFor(Values values, IOperation? expression, ITypeSymbol memberType)
            {
                if (expression is null)
                {
                    return null;
                }

                if (expression.ConstantValue is { HasValue: true, Value: null })
                {
                    return memberType.IsReferenceType || FactTypes.IsNullableValue(memberType) ? new RouteValue(expression, values.Function, values.Root) : null;
                }

                if (expression.Type is null)
                {
                    return null;
                }

                CommonConversion conversion = _compilation.ClassifyCommonConversion(expression.Type, memberType);
                return conversion.IsIdentity || (conversion.IsImplicit && conversion.IsReference)
                    ? new RouteValue(expression, values.Function, values.Root)
                    : null;
            }

            private static Values ValuesOf(IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, IMethodSymbol? function, IOperation? root)
            {
                if (target.Name is "SetValue")
                {
                    IArgumentOperation? value = arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, "value", StringComparison.Ordinal));
                    return value is null ? Values.Unknown : new Values(null, Unbox(value.Value), function, root);
                }

                bool creating = string.Equals(target.Name, "CreateInstance", StringComparison.Ordinal);
                IArgumentOperation? array = arguments.LastOrDefault(argument =>
                    argument.Parameter?.Type is IArrayTypeSymbol && (!creating || string.Equals(argument.Parameter.Name, "args", StringComparison.Ordinal)));
                return array is not null && ElementsOf(array.Value) is { } elements ? new Values(elements, null, function, root) : Values.Unknown;
            }

            private static IOperation Unbox(IOperation value) => Strip(value);

            private static List<IOperation>? ElementsOf(IOperation array)
            {
                IOperation value = Strip(array);
                if (value.ConstantValue is { HasValue: true, Value: null })
                {
                    return new List<IOperation>();
                }

                if (value is IArrayCreationOperation creation)
                {
                    if (creation.Initializer is { } initializer)
                    {
                        return initializer.ElementValues.Select(Unbox).ToList();
                    }

                    if (creation.DimensionSizes is [{ ConstantValue: { HasValue: true, Value: 0 } }])
                    {
                        return new List<IOperation>();
                    }
                }

                return null;
            }

            // Deserialization: a call or creation in the deserializer namespaces fills a type with any value.
            private void VisitDeserialization(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, IOperation? instance, INamedTypeSymbol owner, string ns)
            {
                bool deserializing = (ShipsWithSdk(target) && UnderAny(ns, DeserializerNamespaces) && !IsListed(MembersThatAreNoRoute.FillsNothing, target))
                    || (Engine.WellKnown.IsType(owner, _compilation, "System.Runtime.CompilerServices.RuntimeHelpers")
                        && string.Equals(target.Name, "GetUninitializedObject", StringComparison.Ordinal));
                if (!deserializing)
                {
                    return;
                }

                RouteSite site = SiteOf(RouteKind.Deserialization, call);
                var types = new List<INamedTypeSymbol>();
                (bool unresolved, bool informed) = DeserializedTypes(target, owner, arguments, instance, types);
                if (unresolved || !informed)
                {
                    _routes.AddUnresolved(site, null, ReachMask.ConstructorParameters | ReachMask.InstanceMembers);
                    return;
                }

                foreach (INamedTypeSymbol type in types)
                {
                    AddUninvited(type, site);
                }
            }

            // The symbol is declared in an assembly that ships with the .NET SDK (the shared frameworks, Roslyn, MSBuild): only there is a namespace such as System.* an identity of the framework and not a name any package can use.
            private bool ShipsWithSdk(ISymbol symbol) => DotNetAssemblies.ShipsWithSdk(_compilation, symbol.ContainingAssembly);

            // A call into code this analysis cannot see (not this compilation, not the framework) may create or fill an instance by reflection: the types it is given count as deserialized.
            private void VisitUnknownLibrary(IOperation call, IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, string ns)
            {
                if (call is not IInvocationOperation
                    || target.Locations.Any(location => location.IsInSource)
                    || (ShipsWithSdk(target)
                        && (string.Equals(ns, "System", StringComparison.Ordinal)
                            || ns.StartsWith("System.", StringComparison.Ordinal)
                            || UnderAny(ns, DeserializerNamespaces))))
                {
                    return;
                }

                var types = new List<INamedTypeSymbol>();
                bool unresolved = false;
                foreach (ITypeSymbol argument in target.TypeArguments)
                {
                    unresolved |= argument is ITypeParameterSymbol;
                    DeepTypes(argument, types);
                }

                foreach (IArgumentOperation argument in arguments)
                {
                    IOperation value = Strip(argument.Value);
                    if (value is ITypeOfOperation typeOf)
                    {
                        unresolved |= typeOf.TypeOperand is ITypeParameterSymbol;
                        DeepTypes(typeOf.TypeOperand, types);
                    }
                    else if (argument.Parameter?.Type is { } parameterType
                        && (parameterType.SpecialType == SpecialType.System_Object || (parameterType is INamedTypeSymbol declared && !IsInSource(declared)))
                        && value.Type is INamedTypeSymbol named
                        && IsInSource(named))
                    {
                        types.Add(named.OriginalDefinition);
                    }
                }

                if (types.Count == 0 && !unresolved)
                {
                    return;
                }

                RouteSite site = SiteOf(RouteKind.Deserialization, call);
                if (unresolved)
                {
                    _routes.AddUnresolved(site, null, ReachMask.ConstructorParameters | ReachMask.InstanceMembers);
                    return;
                }

                foreach (INamedTypeSymbol type in types)
                {
                    AddUninvited(type, site);
                }
            }

            // The types a deserializing call names: its type arguments, its typeof arguments and the typeof arguments of the serializer it is called on.
            private (bool Unresolved, bool Informed) DeserializedTypes(IMethodSymbol target, INamedTypeSymbol owner, ImmutableArray<IArgumentOperation> arguments, IOperation? instance, List<INamedTypeSymbol> types)
            {
                bool unresolved = false;
                foreach (ITypeSymbol argument in target.TypeArguments.Concat(owner.TypeArguments))
                {
                    unresolved |= argument is ITypeParameterSymbol;
                    DeepTypes(argument, types);
                }

                bool informed = target.TypeArguments.Length > 0 || owner.TypeArguments.Length > 0;
                foreach (IArgumentOperation argument in arguments)
                {
                    IOperation value = Strip(argument.Value);
                    if (value is ITypeOfOperation typeOf)
                    {
                        informed = true;
                        unresolved |= typeOf.TypeOperand is ITypeParameterSymbol;
                        DeepTypes(typeOf.TypeOperand, types);
                    }
                    else if (argument.Parameter?.Type is INamedTypeSymbol named && IsNamed(named, "System.Type"))
                    {
                        unresolved = true;
                    }
                    else if (value.Type is INamedTypeSymbol { IsGenericType: true } generic)
                    {
                        foreach (ITypeSymbol typeArgument in generic.TypeArguments)
                        {
                            DeepTypes(typeArgument, types);
                        }
                    }
                }

                if (instance is not null && Strip(instance) is IObjectCreationOperation creation)
                {
                    foreach (IArgumentOperation argument in creation.Arguments.Where(candidate => Strip(candidate.Value) is ITypeOfOperation))
                    {
                        informed = true;
                        DeepTypes(((ITypeOfOperation)Strip(argument.Value)).TypeOperand, types);
                    }
                }

                return (unresolved, informed || types.Count > 0);
            }

            // A type of this compilation named by a type, its type arguments or its element type.
            private void DeepTypes(ITypeSymbol type, List<INamedTypeSymbol> into)
            {
                switch (type)
                {
                    case IArrayTypeSymbol array:
                        DeepTypes(array.ElementType, into);
                        break;
                    case INamedTypeSymbol named:
                        if (IsInSource(named))
                        {
                            into.Add(named.OriginalDefinition);
                        }

                        foreach (ITypeSymbol argument in named.TypeArguments)
                        {
                            DeepTypes(argument, into);
                        }

                        break;
                    default:
                        break;
                }
            }

            private void AddUninvited(INamedTypeSymbol type, RouteSite site)
            {
                if (!_routes.Uninvited.TryGetValue(type.OriginalDefinition, out List<RouteSite>? sites))
                {
                    sites = new List<RouteSite>();
                    _routes.Uninvited.Add(type.OriginalDefinition, sites);
                }

                sites.Add(site);
            }
        }
    }
}
