using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class BreakRoutes
    {
        internal sealed partial class Collector
        {
            // System.Runtime.CompilerServices.UnsafeAccessorKind values (the enum is not in netstandard2.0): Constructor 0, Method 1, StaticMethod 2.
            private const int UnsafeAccessorMethod = 1;
            private const int UnsafeAccessorStaticMethod = 2;

            private Dictionary<IMethodSymbol, List<IMethodSymbol>>? _overriders;

            /// <summary>Joins what the walk saw with what the declarations say, and closes the starts and entries over the calls.</summary>
            public BreakRoutes Complete(CallIndex index)
            {
                ScanSourceTypeAttributes(index);
                CloseUninvited();
                AddUninvitedEdges();
                CloseHanded(index);
                AddPointerWrites();
                AddPointerCalls();
                AddWritesByType();
                AddStartsAndEntries();
                _routes.FreezeUnresolved();
                return _routes;
            }

            private static Location LocationOf(ISymbol symbol) =>
                symbol.Locations.FirstOrDefault(location => location.IsInSource) ?? Location.None;

            private static Location LocationOf(AttributeData attribute, ISymbol fallback) =>
                attribute.ApplicationSyntaxReference?.GetSyntax().GetLocation() ?? fallback.Locations.FirstOrDefault() ?? Location.None;

            // R2, callbacks and Amendment c in one pass over SourceTypes: deserializable declarations, [UnmanagedCallersOnly] callbacks, and [UnsafeAccessor] routes.
            private void ScanSourceTypeAttributes(CallIndex index)
            {
                foreach (INamedTypeSymbol type in SourceTypes)
                {
                    CheckDeserializerAttributes(type, type);
                    foreach (ISymbol member in type.GetMembers())
                    {
                        switch (member)
                        {
                            case IFieldSymbol or IPropertySymbol:
                                CheckDeserializerAttributes(type, member);
                                break;
                            case IMethodSymbol method:
                                CheckMethodAttributes(index, type, method);
                                break;
                            default:
                                break;
                        }
                    }
                }

                foreach (AttributeData attribute in _compilation.Assembly.GetAttributes())
                {
                    if (attribute.AttributeClass is { } cls && IsDeserializerAttribute(cls))
                    {
                        AddNamedByAttribute(attribute, new RouteSite(RouteKind.DeclaredDeserializable, LocationOf(attribute, _compilation.Assembly)));
                    }
                }
            }

            private void CheckDeserializerAttributes(INamedTypeSymbol type, ISymbol symbol)
            {
                foreach (AttributeData attribute in symbol.GetAttributes())
                {
                    if (attribute.AttributeClass is { } cls && IsDeserializerAttribute(cls))
                    {
                        RecordDeclaredDeserializable(type, attribute, symbol);
                    }
                }
            }

            private void CheckMethodAttributes(CallIndex index, INamedTypeSymbol type, IMethodSymbol method)
            {
                bool isConstructor = method.MethodKind == MethodKind.Constructor;
                bool isCallback = false;
                AttributeData? unsafeAccessor = null;
                foreach (AttributeData attribute in method.GetAttributes())
                {
                    if (attribute.AttributeClass is not { } cls)
                    {
                        continue;
                    }

                    if (isConstructor && IsDeserializerAttribute(cls))
                    {
                        RecordDeclaredDeserializable(type, attribute, method);
                    }

                    if (!isCallback && IsNamed(cls, "System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute"))
                    {
                        isCallback = true;
                    }

                    if (unsafeAccessor is null && IsNamed(cls, "System.Runtime.CompilerServices.UnsafeAccessorAttribute"))
                    {
                        unsafeAccessor = attribute;
                    }
                }

                if (isCallback)
                {
                    AddCallbackEdge(method);
                }

                if (unsafeAccessor is not null)
                {
                    AddUnsafeAccessor(index, method, unsafeAccessor);
                }
            }

            private void RecordDeclaredDeserializable(INamedTypeSymbol type, AttributeData attribute, ISymbol symbol)
            {
                var site = new RouteSite(RouteKind.DeclaredDeserializable, LocationOf(attribute, symbol));
                AddUninvited(type, site);
                AddNamedByAttribute(attribute, site);
            }

            private bool IsDeserializerAttribute(INamedTypeSymbol cls) =>
                UnderSdk(cls, DeserializerNamespaces) || IsNamed(cls, "System.SerializableAttribute");

            private void AddNamedByAttribute(AttributeData attribute, RouteSite site)
            {
                foreach (TypedConstant argument in attribute.ConstructorArguments)
                {
                    if (argument is { Kind: TypedConstantKind.Type, Value: INamedTypeSymbol named } && IsInSource(named))
                    {
                        AddUninvited(named, site);
                    }
                }
            }

            // The types of the fields and properties of an uninvited type are uninvited too: the deserializer fills them.
            private void CloseUninvited()
            {
                var seenByType = new Dictionary<INamedTypeSymbol, HashSet<RouteSite>>(_routes.Uninvited.Count, SymbolEqualityComparer.Default);
                foreach (KeyValuePair<INamedTypeSymbol, List<RouteSite>> pair in _routes.Uninvited)
                {
                    seenByType.Add(pair.Key, new HashSet<RouteSite>(pair.Value));
                }

                var pending = new Queue<INamedTypeSymbol>(_routes.Uninvited.Keys);
                while (pending.Count > 0)
                {
                    INamedTypeSymbol type = pending.Dequeue();
                    List<RouteSite> sites = _routes.Uninvited[type];
                    foreach (INamedTypeSymbol next in HeldTypes(type))
                    {
                        bool changed = false;
                        HashSet<RouteSite> seen;
                        if (!_routes.Uninvited.TryGetValue(next, out List<RouteSite>? nextSites))
                        {
                            nextSites = new List<RouteSite>();
                            _routes.Uninvited.Add(next, nextSites);
                            seen = new HashSet<RouteSite>();
                            seenByType.Add(next, seen);
                        }
                        else
                        {
                            seen = seenByType[next];
                        }

                        foreach (RouteSite site in sites)
                        {
                            if (seen.Add(site))
                            {
                                nextSites.Add(site);
                                changed = true;
                            }
                        }

                        if (changed)
                        {
                            pending.Enqueue(next);
                        }
                    }
                }
            }

            // The types of this compilation an instance of the type holds in its fields and properties: whoever fills it fills those too.
            private List<INamedTypeSymbol> HeldTypes(INamedTypeSymbol type)
            {
                var held = new List<INamedTypeSymbol>();
                foreach (ISymbol member in type.GetMembers())
                {
                    switch (member)
                    {
                        case IFieldSymbol { IsStatic: false, IsConst: false } field:
                            DeepTypes(field.Type, held);
                            break;
                        case IPropertySymbol { IsStatic: false } property:
                            DeepTypes(property.Type, held);
                            break;
                        default:
                            break;
                    }
                }

                return held;
            }

            // The types that load markup at run time, in WPF, WinUI, UWP, MAUI, Xamarin.Forms and Avalonia.
            private static readonly string[] MarkupLoaders =
            {
                "System.Windows.Markup.XamlReader",
                "Microsoft.UI.Xaml.Markup.XamlReader",
                "Windows.UI.Xaml.Markup.XamlReader",
                "Microsoft.Maui.Controls.Xaml.Extensions",
                "Xamarin.Forms.Xaml.Extensions",
                "Avalonia.Markup.Xaml.AvaloniaXamlLoader",
            };

            // What a framework can fill with no call written: a class on a library's base class (a page, a component, a window), and the
            // parameters of a method or constructor the program never calls (an action of a controller or a hub). Then all the way down:
            // what a handed type and its bases hold, and the types derived from it or implementing it.
            private void CloseHanded(CallIndex index)
            {
                // Markup names its classes where no C# shows it: with a loader at hand, any class it can construct may be filled.
                bool loadsMarkup = MarkupLoaders.Any(name => !_compilation.GetTypesByMetadataName(name).IsEmpty);
                foreach (INamedTypeSymbol type in SourceTypes)
                {
                    if (loadsMarkup && type.TypeKind == TypeKind.Class && type.InstanceConstructors.Any(static constructor => constructor.Parameters.IsEmpty))
                    {
                        _ = index.Hand(type);
                    }

                    for (INamedTypeSymbol? baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType)
                    {
                        if (index.Fills(baseType.ContainingAssembly))
                        {
                            _ = index.Hand(type);
                        }
                    }

                    HandWhatUncalledMethodsTake(type, index);
                }

                index.HandCastTypeArguments();
                ILookup<INamedTypeSymbol, INamedTypeSymbol> heirs = SourceTypes
                    .SelectMany(static heir => heir.Interfaces.Append(heir.BaseType).OfType<INamedTypeSymbol>()
                        .Select(parent => (Parent: parent.OriginalDefinition, Heir: heir)))
                    .ToLookup<(INamedTypeSymbol Parent, INamedTypeSymbol Heir), INamedTypeSymbol, INamedTypeSymbol>(
                        static pair => pair.Parent, static pair => pair.Heir, SymbolEqualityComparer.Default);
                var pending = new Queue<INamedTypeSymbol>(index.HandedToLibraries);
                while (pending.Count > 0)
                {
                    INamedTypeSymbol type = pending.Dequeue();
                    var reached = new List<INamedTypeSymbol>();
                    for (INamedTypeSymbol? current = type; current is not null && IsInSource(current); current = current.BaseType?.OriginalDefinition)
                    {
                        reached.AddRange(HeldTypes(current));
                    }

                    reached.AddRange(heirs[type]);
                    foreach (INamedTypeSymbol next in reached)
                    {
                        if (index.Hand(next))
                        {
                            pending.Enqueue(next);
                        }
                    }
                }
            }

            // The parameters of a method or constructor the program never calls are passed by whoever does call it.
            private void HandWhatUncalledMethodsTake(INamedTypeSymbol type, CallIndex index)
            {
                foreach (IMethodSymbol method in type.GetMembers().OfType<IMethodSymbol>())
                {
                    if (method is not { IsImplicitlyDeclared: false, MethodKind: MethodKind.Ordinary or MethodKind.Constructor or MethodKind.ExplicitInterfaceImplementation }
                        || index.SitesOf(method).Count != 0)
                    {
                        continue;
                    }

                    var passed = new List<INamedTypeSymbol>();
                    foreach (IParameterSymbol parameter in method.Parameters)
                    {
                        DeepTypes(parameter.Type, passed);
                    }

                    foreach (INamedTypeSymbol handed in passed)
                    {
                        _ = index.Hand(handed);
                    }
                }
            }

            // An uninvited type: its instance fields and properties may hold any value, and its constructors' parameters may get any argument.
            private void AddUninvitedEdges()
            {
                foreach (KeyValuePair<INamedTypeSymbol, List<RouteSite>> uninvited in _routes.Uninvited)
                {
                    List<RouteSite> sites = uninvited.Value;
                    if (sites.Count == 0)
                    {
                        continue;
                    }

                    foreach (ISymbol member in uninvited.Key.GetMembers())
                    {
                        switch (member)
                        {
                            case IFieldSymbol { IsStatic: false, IsConst: false } field:
                                AddEdges(field, sites);
                                break;
                            case IPropertySymbol { IsStatic: false } property:
                                AddEdges(property, sites);
                                break;
                            case IMethodSymbol { MethodKind: MethodKind.Constructor } constructor:
                                foreach (IParameterSymbol parameter in constructor.Parameters)
                                {
                                    AddEdges(parameter, sites);
                                }

                                break;
                            default:
                                break;
                        }
                    }
                }
            }

            private void AddEdges(ISymbol member, List<RouteSite> sites)
            {
                foreach (RouteSite site in sites)
                {
                    _routes.AddEdge(member, site, null);
                }
            }

            private void AddCallbackEdge(IMethodSymbol method)
            {
                var site = new RouteSite(RouteKind.Interop, LocationOf(method));
                foreach (IParameterSymbol parameter in method.Parameters)
                {
                    _routes.AddEdge(parameter, site, null);
                }

                _callbacks.Add((new RouteSite(RouteKind.Entry, LocationOf(method)), new List<IMethodSymbol> { method.OriginalDefinition }));
            }

            // Amendment c: a method with [UnsafeAccessor] is a route to the member it names, with the values at its call sites.
            private void AddUnsafeAccessor(CallIndex index, IMethodSymbol accessor, AttributeData attribute)
            {
                // UGG override: UGG7001
                // Why: the source of the 1 is the constructor of System.Runtime.CompilerServices.UnsafeAccessorAttribute(UnsafeAccessorKind kind): it has exactly one positional argument, the kind; the number is that arity, not a limit.
                if (attribute.ConstructorArguments.Length < 1 || ConstantReads.TypedStructOf<int>(attribute.ConstructorArguments[0]) is not { } kind)
                {
                    return;
                }

                var site = new RouteSite(RouteKind.Reflection, LocationOf(attribute, accessor));
                string name = ConstantReads.TypedClassOf<string>(attribute.NamedArguments.FirstOrDefault(pair => string.Equals(pair.Key, "Name", StringComparison.Ordinal)).Value) ?? accessor.Name;
                bool isConstructor = kind == 0;
                bool isMethod = kind is UnsafeAccessorMethod or UnsafeAccessorStaticMethod;
                ITypeSymbol? targetType = isConstructor ? accessor.ReturnType : accessor.Parameters.FirstOrDefault()?.Type;
                if (targetType is not INamedTypeSymbol owner || !IsInSource(owner))
                {
                    return;
                }

                IEnumerable<ISymbol> members = MembersOf(
                    new[] { owner.OriginalDefinition },
                    isConstructor ? null : name,
                    isConstructor ? MemberKinds.Constructor : isMethod ? MemberKinds.Method : MemberKinds.Field,
                    instance: true,
                    isStatic: true,
                    inherited: true).ToList();
                if (!members.Any())
                {
                    _routes.AddUnresolved(site, ScopeOf(new[] { owner }), isMethod || isConstructor ? ReachMask.Parameters : ReachMask.Members);
                    return;
                }

                foreach (ISymbol member in members)
                {
                    foreach (CallSite call in index.SitesOf(accessor))
                    {
                        AddAccessorEdges(site, member, call, isMethod || isConstructor, skipFirst: kind == UnsafeAccessorMethod);
                    }
                }
            }

            private void AddAccessorEdges(RouteSite site, ISymbol member, CallSite call, bool passesArguments, bool skipFirst)
            {
                if (!passesArguments)
                {
                    // A field accessor returns a ref: the value written is the right side of an assignment to the call.
                    IOperation? parent = call.Call.Parent;
                    IOperation? written = parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Target, call.Call) ? Strip(assignment.Value) : null;
                    AddMemberEdges(site, member, written is null ? Values.Unknown : new Values(null, written, call.Function, call.FunctionRoot));
                    return;
                }

                var passed = new List<IOperation?>();
                foreach (IArgumentOperation argument in call.Arguments.Skip(skipFirst ? 1 : 0))
                {
                    passed.Add(Strip(argument.Value));
                }

                AddMemberEdges(site, member, new Values(passed, null, call.Function, call.FunctionRoot));
            }

            // R3: a write through a pointer reaches the fields whose address the method took (&_n, fixed (int* p = &_n)); otherwise any field.
            private void AddPointerWrites()
            {
                foreach (PointerWrite write in _pointerWrites)
                {
                    IMethodSymbol? function = write.Function;
                    bool hasPointerParameter = function is not null && function.Parameters.Any(parameter => parameter.Type is IPointerTypeSymbol);
                    if (function is null || hasPointerParameter || !_addresses.TryGetValue(function, out List<IFieldSymbol>? fields) || fields.Count == 0)
                    {
                        _routes.AddUnresolved(write.Site, null, ReachMask.Members);
                        continue;
                    }

                    IEnumerable<IFieldSymbol> targets = fields.Distinct(SymbolEqualityComparer.Default).OfType<IFieldSymbol>().ToList();
                    // UGG override: UGG7001
                    // Why: the source of the 1 is the meaning of "single": the write has exactly one target field, which decides whether the route is certain; the count is of this write's target fields, and no symbol or API gives it.
                    bool single = targets.Count() == 1;
                    foreach (IFieldSymbol field in targets)
                    {
                        IOperation? value = single && write.Value is { } written ? Strip(written) : null;
                        _routes.AddEdge(field, write.Site, ValueFor(new Values(null, value, write.Function, write.Root), value, field.Type));
                    }
                }
            }

            // A pointer handed to a call points at the fields whose address the method took; when it took none, anywhere.
            private void AddPointerCalls()
            {
                foreach ((RouteSite site, IMethodSymbol? function) in _pendingPointerCalls)
                {
                    if (function is null || !_addresses.TryGetValue(function, out List<IFieldSymbol>? fields) || fields.Count == 0)
                    {
                        _routes.AddUnresolved(site, null, ReachMask.Members);
                        continue;
                    }

                    foreach (IFieldSymbol field in fields.Distinct(SymbolEqualityComparer.Default).OfType<IFieldSymbol>())
                    {
                        _routes.AddEdge(field, site, null);
                    }
                }
            }

            // A type argument or a struct passed by reference: the fields of that type, and the fields declared with that type.
            private void AddWritesByType()
            {
                if (_writtenByType.Count == 0)
                {
                    return;
                }

                var fieldsByType = new Dictionary<ITypeSymbol, List<IFieldSymbol>>(SymbolEqualityComparer.Default);
                foreach (INamedTypeSymbol owner in SourceTypes)
                {
                    foreach (ISymbol member in owner.GetMembers())
                    {
                        if (member is IFieldSymbol { IsConst: false } field)
                        {
                            if (!fieldsByType.TryGetValue(field.Type, out List<IFieldSymbol>? list))
                            {
                                list = new List<IFieldSymbol>();
                                fieldsByType.Add(field.Type, list);
                            }

                            list.Add(field);
                        }
                    }
                }

                foreach ((RouteSite site, INamedTypeSymbol type) in _writtenByType)
                {
                    if (IsInSource(type))
                    {
                        foreach (ISymbol member in type.GetMembers())
                        {
                            if (member is IFieldSymbol { IsStatic: false, IsConst: false } field)
                            {
                                _routes.AddEdge(field, site, null);
                            }
                        }
                    }

                    if (fieldsByType.TryGetValue(type, out List<IFieldSymbol>? matching))
                    {
                        foreach (IFieldSymbol field in matching)
                        {
                            _routes.AddEdge(field, site, null);
                        }
                    }
                }
            }

            private Dictionary<IMethodSymbol, List<IMethodSymbol>> Overriders()
            {
                if (_overriders is not null)
                {
                    return _overriders;
                }

                var map = new Dictionary<IMethodSymbol, List<IMethodSymbol>>(SymbolEqualityComparer.Default);
                void Add(IMethodSymbol declared, IMethodSymbol implementation)
                {
                    if (!map.TryGetValue(declared.OriginalDefinition, out List<IMethodSymbol>? list))
                    {
                        list = new List<IMethodSymbol>();
                        map.Add(declared.OriginalDefinition, list);
                    }

                    list.Add(implementation.OriginalDefinition);
                }

                foreach (INamedTypeSymbol type in SourceTypes)
                {
                    foreach (IMethodSymbol method in type.GetMembers().OfType<IMethodSymbol>())
                    {
                        for (IMethodSymbol? current = method.OverriddenMethod; current is not null; current = current.OverriddenMethod)
                        {
                            Add(current, method);
                        }
                    }

                    foreach (INamedTypeSymbol contract in type.AllInterfaces)
                    {
                        foreach (IMethodSymbol member in contract.GetMembers().OfType<IMethodSymbol>())
                        {
                            if (type.FindImplementationForInterfaceMember(member) is IMethodSymbol implementation && IsInSource(implementation))
                            {
                                Add(member, implementation);
                            }
                        }
                    }
                }

                _overriders = map;
                return map;
            }

            // Every method that running the roots can run: the lambdas and local functions in them, what they call (all overrides of a virtual call).
            private HashSet<IMethodSymbol> Reach(IEnumerable<IMethodSymbol> roots)
            {
                Dictionary<IMethodSymbol, List<IMethodSymbol>> overriders = Overriders();
                var reached = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
                var pending = new Stack<IMethodSymbol>(roots.Select(root => root.OriginalDefinition));
                while (pending.Count > 0)
                {
                    IMethodSymbol current = pending.Pop();
                    if (!reached.Add(current))
                    {
                        continue;
                    }

                    if (_nested.TryGetValue(current, out HashSet<IMethodSymbol>? inner))
                    {
                        foreach (IMethodSymbol function in inner)
                        {
                            pending.Push(function);
                        }
                    }

                    if (_calls.TryGetValue(current, out HashSet<IMethodSymbol>? callees))
                    {
                        foreach (IMethodSymbol callee in callees)
                        {
                            pending.Push(callee);
                            if (overriders.TryGetValue(callee, out List<IMethodSymbol>? overrides))
                            {
                                foreach (IMethodSymbol overridden in overrides)
                                {
                                    pending.Push(overridden);
                                }
                            }
                        }
                    }
                }

                return reached;
            }

            // Writes the walk did not see: an initializer writes its field once; in a packable project a consumer can assign a non-readonly field
            // that is externally visible, with no write in the compilation.
            private void AddInitializedFields()
            {
                foreach (IFieldSymbol field in SourceTypes.SelectMany(type => type.GetMembers().OfType<IFieldSymbol>()))
                {
                    if (field.DeclarationsIn(_compilation).Any(reference => reference.GetSyntax() is Microsoft.CodeAnalysis.CSharp.Syntax.VariableDeclaratorSyntax { Initializer: not null }))
                    {
                        _writtenAnywhere.Add(field.OriginalDefinition);
                    }

                    if (_isPackable && !field.IsReadOnly && !field.IsConst && IsExternallyVisibleField(field))
                    {
                        _writtenAnywhere.Add(field.OriginalDefinition);
                        _routes._writtenOutsideConstructors.Add(field.OriginalDefinition);
                    }
                }
            }

            private static bool IsExternallyVisibleField(IFieldSymbol field) =>
                field.DeclaredAccessibility is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal
                && GuardFinder.IsExternallyVisible(field.ContainingType);

            private void AddStartsAndEntries()
            {
                AddInitializedFields();
                foreach ((RouteSite site, List<IMethodSymbol> functions) in _starts)
                {
                    ShareFields(Reach(functions), site, requireWrittenOutsideConstructors: false, _routes._sharedByCode);
                }

                foreach ((RouteSite site, List<IMethodSymbol> functions) in _callbacks)
                {
                    ShareFields(Reach(functions), site, requireWrittenOutsideConstructors: true, _routes._sharedByCode);
                }

                foreach ((IMethodSymbol method, RouteSite site, bool library) in EntryMethods())
                {
                    ShareFields(Reach(new[] { method }), site, requireWrittenOutsideConstructors: true, library ? _routes._sharedByLibrary : _routes._sharedByCode);
                }
            }

            // A field is shared when a route reaches code that accesses it and some code writes it: a field no code writes cannot change between two reads.
            private void ShareFields(HashSet<IMethodSymbol> reached, RouteSite site, bool requireWrittenOutsideConstructors, Dictionary<IFieldSymbol, List<RouteSite>> into)
            {
                foreach (IMethodSymbol function in reached)
                {
                    if (!_accessed.TryGetValue(function, out HashSet<IFieldSymbol>? fields))
                    {
                        continue;
                    }

                    foreach (IFieldSymbol field in fields)
                    {
                        bool written = requireWrittenOutsideConstructors ? _routes._writtenOutsideConstructors.Contains(field) : _writtenAnywhere.Contains(field);
                        if (field.IsReadOnly || field.IsConst || !written)
                        {
                            continue;
                        }

                        if (!into.TryGetValue(field, out List<RouteSite>? sites))
                        {
                            sites = new List<RouteSite>();
                            into.Add(field, sites);
                        }

                        sites.Add(site);
                    }
                }
            }

            // R1: the methods that code outside the compilation may call, perhaps on several threads at once.
            private IEnumerable<(IMethodSymbol Method, RouteSite Site, bool Library)> EntryMethods()
            {
                foreach (INamedTypeSymbol type in SourceTypes)
                {
                    bool framework = IsFrameworkHost(type);
                    foreach (IMethodSymbol method in type.GetMembers().OfType<IMethodSymbol>())
                    {
                        var site = new RouteSite(RouteKind.Entry, LocationOf(method));
                        if (_isPackable && FactContext.IsExternallyVisible(method))
                        {
                            yield return (method, site, true);
                        }

                        if (OverridesOutside(method) || InterfaceImplementations.IncludesOutside(_compilation, method) || (framework && method.DeclaredAccessibility == Accessibility.Public) || IsHostAttributed(method))
                        {
                            yield return (method, site, false);
                        }
                    }
                }
            }

            private bool OverridesOutside(IMethodSymbol method)
            {
                for (IMethodSymbol? current = method.OverriddenMethod; current is not null; current = current.OverriddenMethod)
                {
                    if (IsOutside(current))
                    {
                        return true;
                    }
                }

                return method.ExplicitInterfaceImplementations.Any(IsOutside);
            }

            // A type that derives from a type outside the compilation, where that base type carries a web host attribute.
            private bool IsFrameworkHost(INamedTypeSymbol type)
            {
                for (INamedTypeSymbol? current = type.BaseType; current is not null; current = current.BaseType)
                {
                    if (IsOutside(current) && current.GetAttributes().Any(IsHostAttribute))
                    {
                        return true;
                    }
                }

                return false;
            }

            private bool IsHostAttributed(IMethodSymbol method) =>
                method.ContainingType.BaseType is { } baseType
                && !SymbolEqualityComparer.Default.Equals(baseType.ContainingAssembly, method.ContainingAssembly)
                && method.GetAttributes().Any(IsHostAttribute);

            private bool IsHostAttribute(AttributeData attribute) =>
                attribute.AttributeClass is { } cls && UnderSdk(cls, "Microsoft.AspNetCore", "System.Web");
        }
    }
}
