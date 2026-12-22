using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Configuration types (spec 20.1): types the compilation loads through one of the five loader families, the types of their
    /// properties (and collection element types) declared in the source, the type arguments passed through generic loaders, and
    /// types marked with <c>UnnecessaryGuardGuard.ConfigurationAttribute</c>. The loaders are matched by full method name.
    /// </summary>
    internal static class ConfigurationTypes
    {
        /// <summary>The full name of the marker attribute; a project may declare it itself.</summary>
        public const string MarkerAttributeName = "UnnecessaryGuardGuard.ConfigurationAttribute";

        private static readonly string[] BinderLoaders = { "Get", "GetValue", "Bind" };

        // Every name LoadedType accepts a call under. A name only narrows down which calls are bound; LoadedType decides, by symbol.
        private static readonly string[] CalledLoaderNames = BinderLoaders.Concat(new[] { "Configure", "BindConfiguration", "Deserialize", "DeserializeObject" }).ToArray();

        // The calls whose callee is not written as a name; they are bound whatever is asked for.
        private const string Unnamed = "";

        /// <summary>The type a loader call loads: a concrete type, or a type parameter of the containing method. Null when the call is not a loader.</summary>
        public static ITypeSymbol? LoadedType(IInvocationOperation invocation) => LoadedType(invocation, out _);

        /// <summary>
        /// As <see cref="LoadedType(IInvocationOperation)"/>; <paramref name="deserializer"/> is true when the loader is a JSON, Newtonsoft or
        /// YAML deserialize call. Those prove nothing about the loaded type: it may be settings or a stored record.
        /// </summary>
        public static ITypeSymbol? LoadedType(IInvocationOperation invocation, out bool deserializer)
        {
            deserializer = false;
            var method = invocation.TargetMethod;
            var owner = method.ContainingType;
            var compilation = invocation.SemanticModel?.Compilation;
            var name = method.Name;
            if (WellKnown.IsType(owner, compilation, "Microsoft.Extensions.Configuration.ConfigurationBinder") && BinderLoaders.Contains(name, StringComparer.Ordinal))
            {
                return string.Equals(name, "Bind", StringComparison.Ordinal) ? BoundInstanceType(invocation) : GenericArgument(method);
            }

            if (WellKnown.IsType(owner, compilation, "Microsoft.Extensions.DependencyInjection.OptionsServiceCollectionExtensions", "Microsoft.Extensions.DependencyInjection.OptionsConfigurationServiceCollectionExtensions")
                && string.Equals(name, "Configure", StringComparison.Ordinal))
            {
                return GenericArgument(method);
            }

            if (name is "Bind" or "BindConfiguration" && OptionsBuilderType(invocation) is { } builderType)
            {
                return builderType;
            }

            var isYaml = WellKnown.IsType(owner, compilation, "YamlDotNet.Serialization.IDeserializer", "YamlDotNet.Serialization.Deserializer") && string.Equals(name, "Deserialize", StringComparison.Ordinal);
            var isJson = WellKnown.IsType(owner, compilation, "System.Text.Json.JsonSerializer") && string.Equals(name, "Deserialize", StringComparison.Ordinal);
            var isNewtonsoft = WellKnown.IsType(owner, compilation, "Newtonsoft.Json.JsonConvert") && string.Equals(name, "DeserializeObject", StringComparison.Ordinal);
            deserializer = isYaml || isJson || isNewtonsoft;
            return deserializer ? GenericArgument(method) ?? TypeOfArgument(invocation) : null;
        }

        /// <summary>
        /// Resolves the configuration types from what the members collected: loader calls, the generic calls that carry type
        /// parameters through generic loaders to any depth, the properties' types, and the marker attribute.
        /// </summary>
        public static ImmutableHashSet<INamedTypeSymbol> Resolve(Compilation compilation, IEnumerable<LoaderCall> loaders, IEnumerable<GenericCall> genericCalls, bool provenOnly = false)
        {
            var result = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
            var loaderParameters = new HashSet<(IMethodSymbol Method, int Index)>(new MethodParameterComparer());
            foreach (var loader in loaders.Where(loader => !provenOnly || !loader.Deserializer))
            {
                if (loader.TypeParameter is { ContainingSymbol: IMethodSymbol method } parameter)
                {
                    loaderParameters.Add((method.OriginalDefinition, parameter.Ordinal));
                }
                else if (loader.Type is not null)
                {
                    Visit(loader.Type, result);
                }
            }

            var calls = genericCalls.ToList();
            bool changed;
            do
            {
                changed = false;
                foreach (var call in calls)
                {
                    foreach (var i in Enumerable.Range(0, call.TypeArguments.Length).Where(i => loaderParameters.Contains((call.Definition, i))))
                    {
                        if (call.TypeArguments[i] is ITypeParameterSymbol { ContainingSymbol: IMethodSymbol outer } passed)
                        {
                            changed |= loaderParameters.Add((outer.OriginalDefinition, passed.Ordinal));
                        }
                        else
                        {
                            Visit(call.TypeArguments[i], result);
                        }
                    }
                }
            }
            while (changed);

            VisitMarked(compilation.GlobalNamespace, result, compilation);
            return result.ToImmutableHashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        }

        private static readonly ConditionalWeakTable<Compilation, Lazy<ImmutableHashSet<INamedTypeSymbol>>> OfCompilation = new();

        /// <summary>
        /// The configuration types of a compilation, resolved from every loader call and generic call in its source trees. For
        /// guard analysis, which runs before the compilation-end resolution of <see cref="Resolve"/>; the same resolution, the same types.
        /// </summary>
        public static ImmutableHashSet<INamedTypeSymbol> Of(Compilation compilation) =>
            OfCompilation.GetValue(compilation, key => new Lazy<ImmutableHashSet<INamedTypeSymbol>>(() => Scan(key))).Value;

        // Binding every call of the compilation to find the few loader calls cost more than the rest of the analysis of most methods. A
        // loader call is written with a loader's name, and a generic call matters only when its method passes a type argument on to a
        // loader, so only those calls are bound, by name, until no new such method turns up.
        private static ImmutableHashSet<INamedTypeSymbol> Scan(Compilation compilation)
        {
            var index = ProgramIndex.Of(compilation);
            var trees = ProgramIndex.InParallel(index.Trees, static nodes => (nodes.Tree, Calls: ByCalledName(nodes)));
            var loaders = new List<LoaderCall>();
            var genericCalls = new List<GenericCall>();
            var loaderParameters = new HashSet<(IMethodSymbol Method, int Index)>(new MethodParameterComparer());
            var asked = new HashSet<string>(StringComparer.Ordinal);
            var names = CalledLoaderNames.Concat(new[] { Unnamed }).ToList();
            while (names.Count > 0)
            {
                asked.UnionWith(names);
                var round = names;
                foreach (var found in ProgramIndex.InParallel(trees, tree => ScanCalls(compilation, tree.Tree, tree.Calls, round)))
                {
                    loaders.AddRange(found.Loaders);
                    genericCalls.AddRange(found.GenericCalls);
                }

                AddLoaderParameters(loaderParameters, loaders, genericCalls);
                names = loaderParameters.Select(static parameter => parameter.Method.Name).Where(name => !asked.Contains(name)).Distinct(StringComparer.Ordinal).ToList();
            }

            return Resolve(compilation, loaders, genericCalls);
        }

        private static void AddLoaderParameters(HashSet<(IMethodSymbol Method, int Index)> loaderParameters, List<LoaderCall> loaders, List<GenericCall> genericCalls)
        {
            foreach (var loader in loaders)
            {
                if (loader.TypeParameter is { ContainingSymbol: IMethodSymbol method } parameter)
                {
                    loaderParameters.Add((method.OriginalDefinition, parameter.Ordinal));
                }
            }

            bool changed;
            do
            {
                changed = false;
                foreach (var call in genericCalls)
                {
                    for (var i = 0; i < call.TypeArguments.Length; i++)
                    {
                        if (loaderParameters.Contains((call.Definition, i)) && call.TypeArguments[i] is ITypeParameterSymbol { ContainingSymbol: IMethodSymbol outer } passed)
                        {
                            changed |= loaderParameters.Add((outer.OriginalDefinition, passed.Ordinal));
                        }
                    }
                }
            }
            while (changed);
        }

        private static Dictionary<string, List<InvocationExpressionSyntax>> ByCalledName(ProgramIndex.TreeNodes nodes)
        {
            var calls = new Dictionary<string, List<InvocationExpressionSyntax>>(StringComparer.Ordinal);
            foreach (var invocation in nodes.Invocations)
            {
                var name = invocation.Expression switch
                {
                    MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
                    MemberBindingExpressionSyntax binding => binding.Name.Identifier.ValueText,
                    SimpleNameSyntax simple => simple.Identifier.ValueText,
                    _ => Unnamed,
                };
                if (!calls.TryGetValue(name, out var list))
                {
                    list = new List<InvocationExpressionSyntax>();
                    calls[name] = list;
                }

                list.Add(invocation);
            }

            return calls;
        }

        private static (List<LoaderCall> Loaders, List<GenericCall> GenericCalls) ScanCalls(
            Compilation compilation,
            SyntaxTree tree,
            Dictionary<string, List<InvocationExpressionSyntax>> calls,
            List<string> names)
        {
            var loaders = new List<LoaderCall>();
            var genericCalls = new List<GenericCall>();
            SemanticModel? model = null;
            foreach (var name in names)
            {
                if (!calls.TryGetValue(name, out var named))
                {
                    continue;
                }

                model ??= UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, tree);
                foreach (var syntax in named)
                {
                    if (model.GetOperation(syntax) is not IInvocationOperation invocation)
                    {
                        continue;
                    }

                    if (LoadedType(invocation, out var deserializer) is { } loaded)
                    {
                        loaders.Add(loaded is ITypeParameterSymbol { ContainingSymbol: IMethodSymbol } parameter
                            ? new LoaderCall(null, parameter, deserializer)
                            : new LoaderCall(loaded, null, deserializer));
                    }

                    if (invocation.TargetMethod.IsGenericMethod)
                    {
                        genericCalls.Add(new GenericCall(invocation.TargetMethod.OriginalDefinition, invocation.TargetMethod.TypeArguments));
                    }
                }
            }

            return (loaders, genericCalls);
        }

        /// <summary>True when the property or field is declared on a configuration type or on a type one derives from.</summary>
        public static bool IsMemberOf(ISymbol member, ImmutableHashSet<INamedTypeSymbol> configurationTypes)
        {
            var declaring = member.ContainingType?.OriginalDefinition;
            return declaring is not null && configurationTypes.Any(type => DerivesFromSymbol(type, declaring));
        }

        /// <summary>
        /// True when the member is on a configuration type that only a deserializer loads: UGG can't tell whether that type is settings or a
        /// stored record, so what rests on it is an Info, not a finding.
        /// </summary>
        public static bool IsUnprovenMember(ISymbol member, ImmutableHashSet<INamedTypeSymbol> configurationTypes, ImmutableHashSet<INamedTypeSymbol> provenTypes) =>
            IsMemberOf(member, configurationTypes) && !IsMemberOf(member, provenTypes);

        /// <summary>True when the property is declared on a configuration type or on a type one derives from.</summary>
        public static bool IsPropertyOf(IPropertySymbol property, ImmutableHashSet<INamedTypeSymbol> configurationTypes)
        {
            var declaring = property.ContainingType?.OriginalDefinition;
            return declaring is not null && configurationTypes.Any(type => DerivesFromSymbol(type, declaring));
        }

        private static bool DerivesFromSymbol(INamedTypeSymbol type, INamedTypeSymbol declaring)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, declaring))
                {
                    return true;
                }
            }

            return false;
        }

        private static ITypeSymbol? GenericArgument(IMethodSymbol method) =>
            method.IsGenericMethod && method.TypeArguments.Length > 0 ? method.TypeArguments[0] : null;

        private static ITypeSymbol? TypeOfArgument(IInvocationOperation invocation)
        {
            foreach (var argument in invocation.Arguments)
            {
                if (ValidityTests.StripConversions(argument.Value) is ITypeOfOperation typeOf)
                {
                    return typeOf.TypeOperand;
                }
            }

            return null;
        }

        private static ITypeSymbol? BoundInstanceType(IInvocationOperation invocation)
        {
            var instance = invocation.Arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, "instance", StringComparison.Ordinal))?.Value;
            return ValidityTests.StripConversions(instance)?.Type;
        }

        private static ITypeSymbol? OptionsBuilderType(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            var first = method.Parameters.FirstOrDefault()?.Type as INamedTypeSymbol;
            foreach (var candidate in new[] { first, method.ContainingType })
            {
                if (candidate is { TypeArguments.IsEmpty: false }
                    && WellKnown.IsType(candidate, invocation.SemanticModel?.Compilation, "Microsoft.Extensions.Options.OptionsBuilder`1"))
                {
                    return candidate.TypeArguments[0];
                }
            }

            return null;
        }

        private static void Visit(ITypeSymbol type, HashSet<INamedTypeSymbol> result)
        {
            switch (type)
            {
                case IArrayTypeSymbol array:
                    Visit(array.ElementType, result);
                    break;
                case INamedTypeSymbol named when IsDeclaredHere(named) && named.TypeKind is TypeKind.Class or TypeKind.Struct:
                    if (result.Add(named.OriginalDefinition))
                    {
                        VisitProperties(named, result);
                    }

                    break;
                case INamedTypeSymbol named:
                    foreach (var argument in named.TypeArguments)
                    {
                        Visit(argument, result);
                    }

                    break;
                default:
                    break;
            }
        }

        private static void VisitProperties(INamedTypeSymbol type, HashSet<INamedTypeSymbol> result)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                foreach (var property in current.GetMembers().OfType<IPropertySymbol>())
                {
                    Visit(property.Type, result);
                }
            }
        }

        private static bool IsDeclaredHere(INamedTypeSymbol type) => type.Locations.Any(location => location.IsInSource);

        private static void VisitMarked(INamespaceSymbol ns, HashSet<INamedTypeSymbol> result, Compilation compilation)
        {
            foreach (var member in ns.GetMembers())
            {
                if (member is INamespaceSymbol child)
                {
                    VisitMarked(child, result, compilation);
                }
                else if (member is INamedTypeSymbol type)
                {
                    VisitMarkedType(type, result, compilation);
                }
            }
        }

        private static void VisitMarkedType(INamedTypeSymbol type, HashSet<INamedTypeSymbol> result, Compilation compilation)
        {
            if (type.GetAttributes().Any(attribute => WellKnown.IsType(attribute.AttributeClass, compilation, MarkerAttributeName)))
            {
                Visit(type, result);
            }

            foreach (var nested in type.GetTypeMembers())
            {
                VisitMarkedType(nested, result, compilation);
            }
        }

        private sealed class MethodParameterComparer : IEqualityComparer<(IMethodSymbol Method, int Index)>
        {
            public bool Equals((IMethodSymbol Method, int Index) x, (IMethodSymbol Method, int Index) y) =>
                x.Index == y.Index && SymbolEqualityComparer.Default.Equals(x.Method, y.Method);

            public int GetHashCode((IMethodSymbol Method, int Index) obj) =>
                SymbolEqualityComparer.Default.GetHashCode(obj.Method) * 31 + obj.Index;
        }
    }
}
