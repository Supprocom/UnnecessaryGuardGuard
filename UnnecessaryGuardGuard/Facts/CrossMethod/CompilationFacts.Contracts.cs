using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Contracts;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        /// <summary>The key of the marker the targets file writes into an assembly UGG analyzed.</summary>
        public const string AnalyzedMarkerKey = "UnnecessaryGuardGuard.Analyzed";

        private readonly ConcurrentDictionary<IAssemblySymbol, bool> _marked = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<IPropertySymbol, bool> _overridesStartWithin = new(SymbolEqualityComparer.Default);

        [ThreadStatic]
        private static HashSet<ISymbol>? _checkingCollectionAdds;

        [ThreadStatic]
        private static HashSet<ISymbol>? _checkingReturns;

        [ThreadStatic]
        private static HashSet<ISymbol>? _checkingFields;

        internal bool HasContractAttributes => _hasContractAttributes;

        internal IEnumerable<(IOperation Element, IOperation? Value, IMethodSymbol Add)> CollectionAddCallsOf(ICollectionExpressionOperation collection) =>
            Index.CollectionAddCallsOf(_compilation, collection);

        /// <summary>
        /// True when the symbol's contract attributes count: it is declared in this compilation, or in an assembly that
        /// carries the analyzed marker (spec 18). Otherwise they are ignored: no fact and no error.
        /// </summary>
        public bool ContractVisible(ISymbol symbol)
        {
            if (!_hasContractAttributes)
            {
                return false;
            }

            var assembly = symbol.ContainingAssembly;
            if (assembly is null)
            {
                return false;
            }

            return SymbolEqualityComparer.Default.Equals(assembly, _compilation.Assembly) || _marked.GetOrAdd(assembly, HasMarker);
        }

        /// <inheritdoc />
        public ValueFact ElementFactOf(ISymbol symbol)
        {
            var key = symbol.OriginalDefinition;
            var type = TypeOf(key);
            return type is not null && !IsReached(key) && ContractOf(key) is { } contract && contract.ElementFact(type) is { } fact ? fact : ValueFact.Top;
        }

        /// <inheritdoc />
        public bool IsShared(IFieldSymbol field)
        {
            IFieldSymbol original = field.OriginalDefinition;
            RecordSharedField(original);
            bool unresolved = Routes.SharedUnresolvedSitesOf(original).Count > 0;
            bool strict = Routes.IsSharedResolved(original, RouteMode.Strict) || unresolved;
            bool missed = Routes.IsSharedResolved(original, RouteMode.AssumeUnresolvedMiss);
            bool closed = Routes.IsSharedResolved(original, RouteMode.AssumeEntriesClosed) || unresolved;
            Footprint.Current?.ReadMode(strict, missed, closed);
            bool shared = _mode switch
            {
                RouteMode.AssumeUnresolvedMiss => missed,
                RouteMode.AssumeEntriesClosed => closed,
                _ => strict,
            };
            SolveReceipt.Current?.RecordShared(original, shared);
            return shared;
        }

        // A route reaches a parameter, field or property: what a contract promises about it can be bypassed, so it is no fact.
        private bool IsReached(ISymbol key)
        {
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol))
            {
                return false;
            }

            BreakRoutes routes = Routes;
            ISymbol routeKey = BreakRoutes.KeyOf(key);
            bool resolved = routes.HasEdgesForKey(routeKey);
            bool strict = resolved || routes.HasUnresolvedForKey(routeKey);
            Footprint.Current?.ReadMode(strict, resolved, strict);
            return _mode == RouteMode.AssumeUnresolvedMiss ? resolved : strict;
        }

        // The symbols a request asked a fact about, and the fields it asked about as shared: the members of its closure that hold them.
        private static IEnumerable<ISymbol> FactSymbolsOf(IEnumerable<ClosureKey> closure)
        {
            foreach (ClosureKey entry in closure)
            {
                if (entry.Kind == KindFact && entry.Symbol is { } symbol)
                {
                    yield return symbol;
                }
            }
        }

        private static IEnumerable<IFieldSymbol> SharedFieldsOf(IEnumerable<ClosureKey> closure)
        {
            foreach (ClosureKey entry in closure)
            {
                if (entry.Kind == KindShared && entry.Field is { } field)
                {
                    yield return field;
                }
            }
        }

        /// <summary>
        /// The routes whose target cannot be resolved that a proof rested on: the unresolved routes that reach a symbol the engine asked about,
        /// directly or through the facts that answer needed. A proof that assumed such a route a miss is named by these.
        /// </summary>
        public IReadOnlyList<RouteSite> UnresolvedConsulted(QueriedSymbols queried)
        {
            var asked = new HashSet<ISymbol>(queried.Facts.Concat(queried.Elements), SymbolEqualityComparer.Default);
            var askedFields = new HashSet<IFieldSymbol>(queried.Fields.Select(static f => f.OriginalDefinition), SymbolEqualityComparer.Default);
            foreach (ISymbol symbol in queried.Facts)
            {
                if (_topFacts.TryGetValue(symbol.OriginalDefinition, out System.Lazy<TopFactEntry>? lazy))
                {
                    HashSet<ClosureKey> closure = lazy.Value.Closure;
                    asked.UnionWith(FactSymbolsOf(closure));
                    askedFields.UnionWith(SharedFieldsOf(closure));
                }
            }

            var sites = new List<RouteSite>();
            foreach (ISymbol symbol in asked)
            {
                sites.AddRange(Routes.UnresolvedSitesOf(symbol));
            }

            foreach (IFieldSymbol field in askedFields)
            {
                sites.AddRange(Routes.SharedUnresolvedSitesOf(field));
            }

            sites = sites.Distinct().ToList();
            sites.Sort(RouteSite.Compare);
            return sites;
        }

        /// <summary>
        /// True when re-running under <see cref="RouteMode.AssumeEntriesClosed"/> could gain a narrower fact for any symbol
        /// queried during <see cref="RouteMode.Strict"/> analysis.
        /// </summary>
        public bool HasClosedEntryCandidate(QueriedSymbols queried)
        {
            if (_isPackable && !_hasInternalsVisibleTo)
            {
                return false;
            }

            foreach (ISymbol symbol in queried.Facts.Concat(queried.Elements))
            {
                switch (symbol.OriginalDefinition)
                {
                    case IParameterSymbol { ContainingSymbol: IMethodSymbol method } parameter
                        when IsUncertainOpenEntry(method)
                            && (Contract.Of(parameter) is not null || HasAnyAnalyzedCaller(method)):
                        return true;
                    case IFieldSymbol field when IsSourceTypeWithConstructors(field.ContainingType):
                        return true;
                    case IPropertySymbol property when IsSourceTypeWithConstructors(property.ContainingType):
                        return true;
                    default:
                        break;
                }
            }

            return false;
        }

        private bool IsUncertainOpenEntry(ISymbol member) =>
            IsOpenToOutside(member) && (!_isPackable || !FactContext.IsExternallyVisible(member));

        private bool HasAnyAnalyzedCaller(IMethodSymbol method) =>
            Index.SitesOf(method.OriginalDefinition).Count > 0;

        private bool IsSourceTypeWithConstructors(INamedTypeSymbol? type) =>
            type is { TypeKind: TypeKind.Class, IsRecord: false }
            && type.DeclarationsIn(_compilation).Any(r => _compilation.ContainsSyntaxTree(r.SyntaxTree));

        /// <summary>
        /// Reasons naming every uncertain open-to-outside entry (method caller , property setter or field in a non-packable project,
        /// or internal entry in an assembly with <c>[InternalsVisibleTo]</c>) that a closed-entries proof consulted.
        /// </summary>
        public IReadOnlyList<string> OpenEntriesConsulted(QueriedSymbols queried, CompilationFacts closedFacts)
        {
            var asked = new HashSet<ISymbol>(queried.Facts.Concat(queried.Elements), SymbolEqualityComparer.Default);
            foreach (ISymbol symbol in queried.Facts)
            {
                if (closedFacts._topFacts.TryGetValue(symbol.OriginalDefinition, out System.Lazy<TopFactEntry>? lazy))
                {
                    asked.UnionWith(FactSymbolsOf(lazy.Value.Closure));
                }
            }

            var reasons = new List<string>();
            foreach (ISymbol symbol in asked)
            {
                switch (symbol.OriginalDefinition)
                {
                    case IParameterSymbol { ContainingSymbol: IMethodSymbol method } when IsUncertainOpenEntry(method):
                        reasons.Add(FactContext.IsExternallyVisible(method)
                            ? "'" + method.Name + "' is accessible outside this project"
                            : "'" + method.Name + "' is internal in an assembly with [InternalsVisibleTo]");
                        break;
                    case IFieldSymbol { AssociatedSymbol: IPropertySymbol { SetMethod: { } setter } property } when IsUncertainOpenEntry(setter):
                        reasons.Add(FactContext.IsExternallyVisible(setter)
                            ? "'" + property.Name + "' is writable outside this project"
                            : "'" + property.Name + "' is internal-writable in an assembly with [InternalsVisibleTo]");
                        break;
                    case IFieldSymbol { AssociatedSymbol: null, IsReadOnly: false, IsConst: false } field when IsUncertainOpenEntry(field):
                        reasons.Add(FactContext.IsExternallyVisible(field)
                            ? "'" + field.Name + "' is writable outside this project"
                            : "'" + field.Name + "' is internal-writable in an assembly with [InternalsVisibleTo]");
                        break;
                    case IPropertySymbol { SetMethod: { } propSetter } prop when IsUncertainOpenEntry(propSetter):
                        reasons.Add(FactContext.IsExternallyVisible(propSetter)
                            ? "'" + prop.Name + "' is writable outside this project"
                            : "'" + prop.Name + "' is internal-writable in an assembly with [InternalsVisibleTo]");
                        break;
                    default:
                        break;
                }
            }

            return reasons.Distinct(System.StringComparer.Ordinal).OrderBy(static r => r, System.StringComparer.Ordinal).ToList();
        }

        /// <inheritdoc />
        public bool PropagatesNonFinite(IParameterSymbol parameter)
        {
            var original = parameter.OriginalDefinition;
            if (original.ContainingSymbol is not IMethodSymbol method || Contract.Of(original) is not { PropagatesNonFinite: true })
            {
                return false;
            }

            // An extern method has no body to check: taken as given, marker or not.
            return method.IsExtern || ContractVisible(original);
        }

        /// <summary>What the member's contract says about its value (a reader's fact); Top when there is none.</summary>
        public ValueFact ContractFactOf(ISymbol symbol)
        {
            var key = symbol.OriginalDefinition;
            var type = TypeOf(key);
            return type is not null && !IsReached(key) && ContractOf(key) is { } contract ? contract.FactOfValue(type) : ValueFact.Top;
        }

        /// <summary>
        /// The contract of a parameter, a method's return value, a field or a property that counts as a fact. A parameter of a
        /// public or protected member of a packable project does not: its callers outside are not checked (spec 18).
        /// </summary>
        private Contract? ContractOf(ISymbol key)
        {
            if (!_hasContractAttributes || !ContractVisible(key))
            {
                return null;
            }

            switch (key)
            {
                case IParameterSymbol { RefKind: RefKind.None, ContainingSymbol: IMethodSymbol method } parameter:
                    return IsOpenToOutside(method) || Contract.Of(parameter) is not { } own || !IsHeldByEveryCaller(parameter, method, own) ? null : own;
                // Nothing checks a write through a returned reference, or through an indexer.
                case IPropertySymbol { RefKind: not RefKind.None }:
                case IPropertySymbol { IsIndexer: true, SetMethod: not null }:
                case IMethodSymbol { RefKind: not RefKind.None }:
                    return null;
                case IMethodSymbol method:
                    return Contract.Of(method) is { } returnContract && IsHeldByEveryReturnImplementation(method, returnContract) ? returnContract : null;
                case IFieldSymbol { AssociatedSymbol: IPropertySymbol property }:
                    return property.SetMethod is { } backed && IsOpenInALibrary(backed) ? null : ReadWithin(property, WrittenWithin(property));
                case IFieldSymbol { IsReadOnly: false, IsConst: false } open when IsOpenInALibrary(open):
                    return null;
                case IPropertySymbol { SetMethod: { } written } when IsOpenInALibrary(written):
                    return null;
                case IPropertySymbol property:
                    return IsHeldByEveryImplementation(property)
                        && ReadWithin(property, WrittenWithin(property)) is { } propertyContract
                        && GetterReturnsWithin(property, property.GetMethod, property.Type, propertyContract)
                            ? propertyContract
                            : null;
                case IParameterSymbol:
                    return null;
                // What is written through a reference to the field is checked against nothing.
                case IFieldSymbol field:
                    return Index.IsHandedOut(field) ? null : ReadWithin(field, Contract.Of(field));
                default:
                    return Contract.Of(key);
            }
        }

        // A write is checked against the member it names. The property's contract is a fact only where every member its setter can
        // be called through asks at least as much.
        private Contract? WrittenWithin(IPropertySymbol property) =>
            Contract.Of(property) is { } own
            && property.SetMethod is { } setter
            && InterfaceImplementations.CalledThrough(_compilation, setter).Any(route =>
                !SymbolEqualityComparer.Default.Equals(route, setter.OriginalDefinition)
                && (route.AssociatedSymbol is not IPropertySymbol slot
                    || IsOpenInALibrary(route)
                    || !ContractVisible(slot)
                    || Contract.Of(slot) is not { } asked
                    || !asked.IsAtLeastAsTightAs(own)))
                ? null
                : Contract.Of(property);

        private Contract? ReadWithin(ISymbol member, Contract? contract) =>
            contract is null || _startsWithin.GetOrAdd(member, held => StartsWithin(held, contract)) ? contract : null;

        private bool OverridesStartWithin(IPropertySymbol property) =>
            Contract.Of(property) is not { } inherited
            || SourceNamedTypes()
                .SelectMany(type => type.GetMembers(property.Name).OfType<IPropertySymbol>())
                .All(other => !Overrides(other, property) || StartsWithin(other, inherited));

        private static bool Overrides(IPropertySymbol property, IPropertySymbol ancestor)
        {
            for (IPropertySymbol? current = property.OverriddenProperty; current is not null; current = current.OverriddenProperty)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, ancestor.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Code outside a packable library writes what it likes into what it can reach (spec 18).</summary>
        internal bool IsOpenInALibrary(ISymbol member) => _isPackable && IsOpenToOutside(member);

        /// <summary>True when reflection or a deserializer can give the member a value no statement shows.</summary>
        internal bool IsWrittenBehindTheCode(ISymbol member) =>
            IsReached(member.OriginalDefinition) || Routes.Uninvited.ContainsKey(member.ContainingType.OriginalDefinition);

        // A caller is checked against the member it names. The body may take the parameter's contract as given only when every member
        // it can be called through (and every delegate type it is handed to) asks at least as much, and collection expressions that
        // call Add supply only proven values.
        private bool IsHeldByEveryCaller(IParameterSymbol parameter, IMethodSymbol method, Contract own)
        {
            // Only invocations and creations are checked: not an operator, a conversion or an indexer's arguments.
            if (method.MethodKind is MethodKind.AnonymousFunction or MethodKind.UserDefinedOperator or MethodKind.Conversion
                || method.AssociatedSymbol is IPropertySymbol { IsIndexer: true })
            {
                return false;
            }

            foreach (IMethodSymbol member in InterfaceImplementations.CalledThrough(_compilation, method))
            {
                if (Index.IsDirectlyEscaped(member)
                    || !DelegateTargetsHold(member, parameter.Ordinal, own)
                    || !CollectionAddsHeld(member, parameter, own))
                {
                    return false;
                }

                if (SymbolEqualityComparer.Default.Equals(member, method.OriginalDefinition))
                {
                    continue;
                }

                if (parameter.Ordinal >= member.Parameters.Length)
                {
                    return false;
                }
                IParameterSymbol there = member.Parameters[parameter.Ordinal].OriginalDefinition;
                if (IsOpenToOutside(member)
                    || IsReached(there)
                    || !ContractVisible(there)
                    || Contract.Of(there) is not { } asked
                    || !asked.IsAtLeastAsTightAs(own))
                {
                    return false;
                }
            }

            return true;
        }

        private bool DelegateTargetsHold(IMethodSymbol member, int ordinal, Contract own)
        {
            foreach (IMethodSymbol invoke in Index.DelegateTargetsOf(member))
            {
                if (Index.IsUntypedDelegate(invoke) || ordinal >= invoke.Parameters.Length)
                {
                    return false;
                }

                IParameterSymbol there = invoke.Parameters[ordinal].OriginalDefinition;
                if (there.RefKind != RefKind.None
                    || IsOpenToOutside(invoke)
                    || IsReached(there)
                    || !ContractVisible(there)
                    || Contract.Of(there) is not { } asked
                    || !asked.IsAtLeastAsTightAs(own))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsCollectionAddElementParameter(IMethodSymbol method, IParameterSymbol parameter)
        {
            if (method.Parameters.FirstOrDefault() is not { } first)
            {
                return false;
            }

            IParameterSymbol? expected = method.IsExtensionMethod
                ? method.Parameters.FirstOrDefault(candidate => !SymbolEqualityComparer.Default.Equals(candidate, first))
                : first;
            return expected is not null && SymbolEqualityComparer.Default.Equals(expected.OriginalDefinition, parameter.OriginalDefinition);
        }

        private bool CollectionAddsHeld(IMethodSymbol member, IParameterSymbol parameter, Contract own)
        {
            if (!IsCollectionAddElementParameter(member, parameter))
            {
                return true;
            }

            IReadOnlyList<CallIndex.CollectionAddSite> sites = Index.CollectionAddsOf(member);
            if (sites.Count == 0)
            {
                return true;
            }

            HashSet<ISymbol> guard = _checkingCollectionAdds ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            if (!guard.Add(member.OriginalDefinition))
            {
                return false;
            }

            try
            {
                foreach (CallIndex.CollectionAddSite site in sites)
                {
                    if (site.Value is null)
                    {
                        return false;
                    }

                    if (site.Value.ConstantValue.HasValue)
                    {
                        if (!own.ValueProven(parameter.Type, FactEvaluator.FromConstant(site.Value.Type, site.Value.ConstantValue.Value)))
                        {
                            return false;
                        }

                        continue;
                    }

                    if (site.Function is null || site.FunctionRoot is null)
                    {
                        return false;
                    }

                    MethodFacts? facts = ResolveContractCheckFacts(site.Function, site.FunctionRoot);
                    if (!ContractChecker.ValueProven(own, parameter.Type, site.Value, facts))
                    {
                        return false;
                    }
                }

                return true;
            }
            finally
            {
                guard.Remove(member.OriginalDefinition);
            }
        }
        // What an implementation returns and what is written into it are checked against the interface property's contract. That can't
        // be done for one this compilation does not have the source of, one that hands out a reference to write through, or one
        // that reflection or a deserializer writes.
        private bool IsHeldByEveryImplementation(IPropertySymbol property)
        {
            // An override of the property starts with its own default, and a read through this one sees it.
            if ((property.IsVirtual || property.IsAbstract || property.IsOverride) && !_overridesStartWithin.GetOrAdd(property, OverridesStartWithin))
            {
                return false;
            }

            if (property.ContainingType is not { TypeKind: TypeKind.Interface } || property.GetMethod is not { } getter)
            {
                return true;
            }

            foreach (IMethodSymbol implementation in InterfaceImplementations.ImplementationsOf(_compilation, getter))
            {
                if (implementation.AssociatedSymbol is not IPropertySymbol held
                    || implementation.IsExtern
                    || held.RefKind != RefKind.None
                    || !SymbolEqualityComparer.Default.Equals(held.ContainingAssembly, _compilation.Assembly)
                    || IsReached(held)
                    || Routes.Uninvited.ContainsKey(held.ContainingType.OriginalDefinition)
                    || (Contract.Of(property) is { } asked && (!StartsWithin(held, asked) || !GetterReturnsWithin(held, implementation, held.Type, asked))))
                {
                    return false;
                }
            }

            return true;
        }

        // A return contract on an interface method holds only when every implementation is checked against it; an implementation
        // from a referenced assembly is only trusted when it is visible and promises at least as much.
        private bool IsHeldByEveryReturnImplementation(IMethodSymbol method, Contract own)
        {
            if ((method.IsVirtual || method.IsAbstract) && IsOpenInALibrary(method))
            {
                return false;
            }

            if (method.ContainingType is not { TypeKind: TypeKind.Interface })
            {
                return true;
            }

            foreach (IMethodSymbol implementation in InterfaceImplementations.ImplementationsOf(_compilation, method))
            {
                if (implementation.IsExtern || implementation.RefKind != RefKind.None)
                {
                    return false;
                }

                if (!SymbolEqualityComparer.Default.Equals(implementation.ContainingAssembly, _compilation.Assembly))
                {
                    if (!ContractVisible(implementation)
                        || Contract.Of(implementation) is not { } asked
                        || !asked.IsAtLeastAsTightAs(own))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private bool GetterReturnsWithin(IPropertySymbol? property, IMethodSymbol? getter, ITypeSymbol type, Contract contract)
        {
            if (getter is null || (property is not null && (IsAutoProperty(property) || TrackedValue.HandsOutItsField(property, _compilation))))
            {
                return true;
            }

            if (getter.DeclarationsIn(_compilation).IsEmpty)
            {
                return true;
            }

            return MethodReturnsWithin(getter, type, contract);
        }

        private bool MethodReturnsWithin(IMethodSymbol method, ITypeSymbol returnType, Contract contract)
        {
            if (method.IsAsync || method.IsExtern || method.RefKind != RefKind.None || _bodies.BodyOf(method)?.Root is not { } root)
            {
                return false;
            }

            HashSet<ISymbol> guard = _checkingReturns ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            if (!guard.Add(method.OriginalDefinition))
            {
                return false;
            }

            try
            {
                BodyReturnInfo returnInfo = GetReturnInfo(root);
                if (!returnInfo.IsEligibleForPlainReturn)
                {
                    return false;
                }

                MethodFacts? facts = null;
                bool resolved = false;
                foreach (IReturnOperation returned in returnInfo.Returns)
                {
                    if (returned.ReturnedValue is not { } value)
                    {
                        return false;
                    }

                    if (value is IFieldReferenceOperation read
                        && SymbolEqualityComparer.Default.Equals(read.Field.Type, returnType)
                        && FieldHoldsForContract(read.Field, contract))
                    {
                        continue;
                    }

                    if (!resolved)
                    {
                        facts = ResolveContractCheckFacts(method, root);
                        resolved = true;
                    }

                    if (!ContractChecker.ValueProven(contract, returnType, value, facts))
                    {
                        return false;
                    }
                }

                return true;
            }
            finally
            {
                guard.Remove(method.OriginalDefinition);
            }
        }

        private bool FieldHoldsForContract(IFieldSymbol field, Contract contract)
        {
            HashSet<ISymbol> guard = _checkingFields ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            if (!guard.Add(field.OriginalDefinition))
            {
                return false;
            }

            try
            {
                return HeldMembers.FieldHolds(_compilation, this, ResolveContractCheckFacts, field, contract);
            }
            finally
            {
                guard.Remove(field.OriginalDefinition);
            }
        }

        private MethodFacts? ResolveContractCheckFacts(IMethodSymbol function, IOperation root)
        {
            using var scope = EnterLimitsOf(root);
            return MethodFacts.Create(function, root, _isPackable, this);
        }
        private static ITypeSymbol? TypeOf(ISymbol key) =>
            key switch
            {
                IParameterSymbol parameter => parameter.Type,
                IMethodSymbol method => method.ReturnType,
                IFieldSymbol field => field.Type,
                IPropertySymbol property => property.Type,
                _ => null,
            };

        private static bool HasMarker(IAssemblySymbol assembly) =>
            assembly.GetAttributes().Any(attribute =>
                Engine.WellKnown.IsLibraryType(attribute.AttributeClass, "System.Reflection.AssemblyMetadataAttribute")
                && attribute.ConstructorArguments.Length > 0
                && string.Equals(ConstantReads.StringOf(attribute.ConstructorArguments[0]), AnalyzedMarkerKey, System.StringComparison.Ordinal));
    }
}
