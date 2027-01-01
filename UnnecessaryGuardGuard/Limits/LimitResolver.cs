using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// The cross-method part of the limits rules (spec 20.4), run at the end of the compilation. A value is from limit property P
    /// when it is read from P, or comes in through a parameter whose every analyzed caller passes a value from P, or is read from a
    /// property whose every write in the compilation is a value from P (an options object filled from the loaded settings). The
    /// callers come from the cross-method call index, with its rules for unknown callers; chains stop at the depth of the facts.
    /// </summary>
    internal sealed class LimitResolver
    {
        private readonly UggCompilationState _state;
        private readonly ImmutableHashSet<INamedTypeSymbol> _configurationTypes;
        private readonly ILookup<IPropertySymbol, PropertyWriteSite> _writes;
        private readonly Dictionary<IOperation, ValueFlow> _flows = new();
        private readonly ValueFlow _noFlow;
        private readonly HashSet<ISymbol> _active = new(SymbolEqualityComparer.Default);
        private bool _cut;

        public LimitResolver(UggCompilationState state, LimitsStore store, ImmutableHashSet<INamedTypeSymbol> configurationTypes)
        {
            _state = state;
            _configurationTypes = configurationTypes;
            _writes = store.PropertyWrites.ToLookup<PropertyWriteSite, IPropertySymbol>(write => write.Property, SymbolEqualityComparer.Default);
            _noFlow = new ValueFlow(System.Array.Empty<IOperation>(), state.Compilation);
        }

        /// <summary>True when <paramref name="type"/> is one of the resolved configuration types or derives from one.</summary>
        public bool IsConfigurationType(INamedTypeSymbol? type)
        {
            for (var current = type; current is not null; current = current.BaseType)
            {
                if (_configurationTypes.Contains(current.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The configuration properties a value is from, when every caller and every write it goes through is from one.</summary>
        public ImmutableArray<IPropertySymbol> PropertiesOf(Provenance value) => Resolve(value, 0, requireEvery: true);

        /// <summary>The configuration properties a value reaching a bound may be from, through any caller or any write.</summary>
        public ImmutableArray<IPropertySymbol> ReachedBy(Provenance value) => Resolve(value, 0, requireEvery: false);

        /// <summary>The literals that the analyzed callers of the parameters a bound is pass to it (reported at the callers), and whether the chain of callers was cut at the depth of the facts.</summary>
        public (IReadOnlyList<CallerLiteral> Found, bool Cut) LiteralsPassedTo(Provenance bound)
        {
            var found = new List<CallerLiteral>();
            _cut = false;
            foreach (var parameter in bound.Parameters)
            {
                CollectLiterals(parameter, 0, found);
            }

            return (found, _cut);
        }

        /// <summary>Literals explicitly passed at analyzed call sites to a closed constructor parameter.</summary>
        public IReadOnlyList<CallerLiteral> DirectConstructorLiteralsPassedTo(IParameterSymbol parameter)
        {
            var found = new List<CallerLiteral>();
            if (parameter.ContainingSymbol is not IMethodSymbol { MethodKind: MethodKind.Constructor } ctor
                || _state.Facts.IsOpenToOutside(ctor)
                || _state.Facts.GetCallIndex().IsEscaped(ctor))
            {
                return found;
            }

            _cut = false;
            _active.Clear();
            foreach (var site in _state.Facts.GetCallIndex().SitesOf(ctor))
            {
                if (ArgumentOf(site, parameter) is not { } argument
                    || argument.ArgumentKind == ArgumentKind.DefaultValue
                    || !_state.IsAnalyzed(argument.Syntax.SyntaxTree))
                {
                    continue;
                }

                var passed = FlowOf(site).Classify(argument.Value);
                if (passed.IsLiteral && passed.Origin is { } origin && Literals.IsQuantityType(argument.Value.Type))
                {
                    found.Add(new CallerLiteral(origin, passed.PendingFields));
                }
                else if (ValidityTests.StripConversions(argument.Value) is IInvocationOperation helperCall)
                {
                    CollectHelperReturnedLiterals(site, helperCall, found);
                }

                foreach (var next in passed.Parameters)
                {
                    CollectLiterals(next, 1, found);
                }
            }

            return found;
        }

        private static IArgumentOperation? ArgumentOf(CallSite site, IParameterSymbol parameter, bool byOrdinal = false) =>
            site.Arguments.FirstOrDefault(argument => argument.Parameter is { } p
                && (byOrdinal
                    ? p.Ordinal == parameter.Ordinal
                    : SymbolEqualityComparer.Default.Equals(p.OriginalDefinition, parameter.OriginalDefinition)));

        private static ImmutableArray<IPropertySymbol> Union(ImmutableArray<IPropertySymbol> first, ImmutableArray<IPropertySymbol> second) =>
            Provenance.Union(first, second);

        private ValueFlow FlowOf(CallSite site)
        {
            if (site.FunctionRoot is not { } root)
            {
                return _noFlow;
            }

            if (!_flows.TryGetValue(root, out var flow))
            {
                flow = new ValueFlow(new[] { root }, _state.Compilation);
                _flows.Add(root, flow);
            }

            return flow;
        }

        private ImmutableArray<IPropertySymbol> Resolve(Provenance value, int depth, bool requireEvery)
        {
            if (depth > _state.Facts.MaxDepth)
            {
                return ImmutableArray<IPropertySymbol>.Empty;
            }

            var result = ImmutableArray<IPropertySymbol>.Empty;
            foreach (var property in value.Properties)
            {
                result = Union(result, ConfigurationTypes.IsPropertyOf(property, _configurationTypes) ? ImmutableArray.Create(property) : Copies(property, depth, requireEvery));
            }

            foreach (var parameter in value.Parameters)
            {
                result = Union(result, FromCallers(parameter, depth, requireEvery));
            }

            return result;
        }

        // A property that is a copy: every write of it in the compilation (any write, for reach) is a value from a configuration property.
        private ImmutableArray<IPropertySymbol> Copies(IPropertySymbol property, int depth, bool requireEvery)
        {
            var none = ImmutableArray<IPropertySymbol>.Empty;
            if (IsWritableFromOutside(property) || !_active.Add(property))
            {
                return none;
            }

            try
            {
                var result = none;
                var any = false;
                foreach (var write in _writes[property])
                {
                    any = true;
                    var from = write.Value is null ? none : Resolve(write.Flow.Classify(write.Value), depth + 1, requireEvery);
                    if (from.IsEmpty && requireEvery)
                    {
                        return none;
                    }

                    result = Union(result, from);
                }

                return any ? result : none;
            }
            finally
            {
                _active.Remove(property);
            }
        }

        private bool IsWritableFromOutside(IPropertySymbol property) =>
            property.SetMethod is { } setter
            && UnnecessaryGuardGuard.Facts.Engine.FactContext.IsReachableFromOutside(setter, _state.Facts.HasInternalsVisibleTo);

        private ImmutableArray<IPropertySymbol> FromCallers(IParameterSymbol parameter, int depth, bool requireEvery)
        {
            var none = ImmutableArray<IPropertySymbol>.Empty;
            if (parameter.ContainingSymbol is not IMethodSymbol method
                || _state.Facts.AnalyzedCallersOf(method) is not { Count: > 0 } sites
                || !_active.Add(parameter))
            {
                return none;
            }

            try
            {
                var result = none;
                foreach (var site in sites)
                {
                    var argument = ArgumentOf(site, parameter);
                    var from = argument is null || argument.ArgumentKind == ArgumentKind.DefaultValue
                        ? none
                        : Resolve(FlowOf(site).Classify(argument.Value), depth + 1, requireEvery);
                    if (from.IsEmpty && requireEvery)
                    {
                        return none;
                    }

                    result = Union(result, from);
                }

                return result;
            }
            finally
            {
                _active.Remove(parameter);
            }
        }

        // A caller whose parameter is only handed on to this call is no level: those are walked here, in a loop.
        private void CollectLiterals(IParameterSymbol parameter, int depth, List<CallerLiteral> found)
        {
            _cut |= depth > _state.Facts.MaxDepth;
            if (depth > _state.Facts.MaxDepth || !_active.Add(parameter))
            {
                return;
            }

            var walked = new List<IParameterSymbol> { parameter };
            var pending = new Stack<(IParameterSymbol Parameter, int Counted)>();
            pending.Push((parameter, depth));
            try
            {
                while (pending.Count > 0)
                {
                    var (current, counted) = pending.Pop();
                    if (current.ContainingSymbol is not IMethodSymbol method || CallersOfForLiterals(method) is not { } callers)
                    {
                        // The chain ends at a method with unknown callers, which is not the plain form: every level counts.
                        _cut |= counted > _state.Facts.MaxDepth;
                        continue;
                    }

                    foreach (var next in callers.SelectMany(caller => PassedToCaller(caller.Site, current, caller.ByOrdinal, found)))
                    {
                        if (!IsOnlyHandedOn(next))
                        {
                            CollectLiterals(next, depth + 1, found);
                        }
                        else if (_active.Add(next))
                        {
                            walked.Add(next);
                            pending.Push((next, counted + 1));
                        }
                        else
                        {
                            _cut = true;
                        }
                    }
                }
            }
            finally
            {
                _active.ExceptWith(walked);
            }
        }

        // Notes the literals one call site passes to the parameter, and gives the caller's parameters the argument comes from.
        private IEnumerable<IParameterSymbol> PassedToCaller(CallSite site, IParameterSymbol parameter, bool byOrdinal, List<CallerLiteral> found)
        {
            if (ArgumentOf(site, parameter, byOrdinal) is not { } argument || argument.ArgumentKind == ArgumentKind.DefaultValue)
            {
                return Enumerable.Empty<IParameterSymbol>();
            }

            var passed = FlowOf(site).Classify(argument.Value);
            if (passed.IsLiteral && passed.Origin is { } origin && Literals.IsQuantityType(argument.Value.Type))
            {
                found.Add(new CallerLiteral(origin, passed.PendingFields));
            }
            else if (ValidityTests.StripConversions(argument.Value) is IInvocationOperation helperCall)
            {
                CollectHelperReturnedLiterals(site, helperCall, found);
            }

            return passed.Parameters;
        }

        // The parameter's only use in its method is being the argument, unchanged, of one call.
        private bool IsOnlyHandedOn(IParameterSymbol parameter)
        {
            if (parameter.RefKind != RefKind.None
                || parameter.ContainingSymbol is not IMethodSymbol method
                || _state.Facts.BodyRootOf(method) is not { } body)
            {
                return false;
            }

            var uses = body.DescendantsAndSelf()
                .OfType<IParameterReferenceOperation>()
                .Where(use => SymbolEqualityComparer.Default.Equals(use.Parameter.OriginalDefinition, parameter.OriginalDefinition))
                .ToList();
            return uses is [{ Parent: IArgumentOperation { Parent: IInvocationOperation } }];
        }

        // Includes calls made through internal, unescaped interfaces of this compilation whose members this method implements.
        private List<(CallSite Site, bool ByOrdinal)>? CallersOfForLiterals(IMethodSymbol method)
        {
            if (_state.Facts.AnalyzedCallersOf(method) is { } direct)
            {
                return direct.Select(site => (site, false)).ToList();
            }

            if (method.MethodKind != MethodKind.Ordinary
                || method.IsExtern
                || method.IsOverride
                || _state.Facts.IsOpenToOutside(method)
                || _state.Facts.GetCallIndex().IsEscaped(method))
            {
                return null;
            }

            var index = _state.Facts.GetCallIndex();
            var interfaces = InterfaceImplementations.MembersOf(_state.Compilation, method).ToList();
            if (interfaces.Count == 0
                || interfaces.Any(iface =>
                    !SymbolEqualityComparer.Default.Equals(iface.ContainingAssembly, _state.Compilation.Assembly)
                    || _state.Facts.IsOpenToOutside(iface)
                    || index.IsEscaped(iface)))
            {
                return null;
            }

            var callers = new List<(CallSite Site, bool ByOrdinal)>();
            foreach (var site in index.SitesOf(method))
            {
                callers.Add((site, false));
            }

            foreach (var iface in interfaces)
            {
                foreach (var site in index.SitesOf(iface))
                {
                    callers.Add((site, true));
                }
            }

            return callers;
        }

        private void CollectHelperReturnedLiterals(CallSite outerSite, IInvocationOperation helperCall, List<CallerLiteral> found)
        {
            var helper = helperCall.TargetMethod.OriginalDefinition;
            if (!SymbolEqualityComparer.Default.Equals(helper.ContainingAssembly, _state.Compilation.Assembly))
            {
                return;
            }

            foreach (var syntaxRef in helper.DeclarationsIn(_state.Compilation))
            {
                var syntax = syntaxRef.GetSyntax();
                if (!_state.IsAnalyzed(syntax.SyntaxTree))
                {
                    continue;
                }

                var model = _state.GetSemanticModel(syntax.SyntaxTree);
                IOperation? bodyOp = syntax switch
                {
                    Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax { Body: { } blockBody } => model.GetOperation(blockBody),
                    Microsoft.CodeAnalysis.CSharp.Syntax.MethodDeclarationSyntax { ExpressionBody: { } exprBody } => model.GetOperation(exprBody),
                    _ => null,
                };
                if (bodyOp is null)
                {
                    continue;
                }

                var helperFlow = new ValueFlow(new[] { bodyOp }, _state.Compilation);
                var returnedParams = new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default);
                foreach (var ret in bodyOp.DescendantsAndSelf().OfType<IReturnOperation>())
                {
                    CollectReturnedParameters(ret.ReturnedValue, helperFlow, returnedParams);
                }

                foreach (var retParam in returnedParams)
                {
                    var arg = helperCall.Arguments.FirstOrDefault(a => a.Parameter is { } p && SymbolEqualityComparer.Default.Equals(p.OriginalDefinition, retParam.OriginalDefinition));
                    if (arg is null || arg.ArgumentKind == ArgumentKind.DefaultValue)
                    {
                        continue;
                    }

                    var argFlow = FlowOf(outerSite).Classify(arg.Value);
                    if (argFlow.IsLiteral && argFlow.Origin is { } argOrigin && Literals.IsQuantityType(arg.Value.Type))
                    {
                        found.Add(new CallerLiteral(argOrigin, argFlow.PendingFields));
                    }
                }
            }
        }

        private static void CollectReturnedParameters(IOperation? value, ValueFlow flow, HashSet<IParameterSymbol> parameters)
        {
            switch (ValidityTests.StripConversions(value))
            {
                case IConditionalOperation { WhenTrue: var wt, WhenFalse: var wf }:
                    CollectReturnedParameters(wt, flow, parameters);
                    CollectReturnedParameters(wf, flow, parameters);
                    break;
                case IParameterReferenceOperation { Parameter: var p } when !flow.IsParameterWritten(p) && p.RefKind == RefKind.None:
                    parameters.Add(p.OriginalDefinition);
                    break;
                default:
                    break;
            }
        }
    }
}
