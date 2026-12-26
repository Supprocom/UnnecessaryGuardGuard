using System.Collections.Concurrent;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<IMethodSymbol, Tracked<bool>> _noUnknownCallers = new(SymbolEqualityComparer.Default);

        // Fact 5. A parameter of a method with no unknown callers is the join of the argument at every call.
        private ValueFact ParameterFact(Request request, IParameterSymbol parameter)
        {
            if (parameter.RefKind != RefKind.None || parameter.ContainingSymbol is not IMethodSymbol method || !HasNoUnknownCallers(method))
            {
                return ValueFact.Top;
            }

            if (IsCollectionAddElementParameter(method, parameter) && Index.CollectionAddsOf(method).Count > 0)
            {
                return ValueFact.Top;
            }

            var sites = Index.SitesOf(method);
            if (sites.Count == 0)
            {
                return ValueFact.Top;
            }

            if (!_hasContractAttributes && HasImmediateOpenParameterForwarding(sites, parameter))
            {
                return OverBudget(request) ? ValueFact.Top : FactTypes.TopOf(parameter.Type);
            }

            System.Collections.Generic.Dictionary<IOperation, System.Collections.Generic.List<IOperation>> askedByRoot = GroupParameterArgumentsByRoot(sites, parameter);
            // The arguments of the calls in one body are asked one after another: the body is walked once for all of them.
            var walked = new MethodFacts.WalkMemo(() => (request.Steps, DialHits.Current?.RefinementDepth ?? 0, DialHits.Current?.NonConvergence ?? 0));
            ValueFact? joined = null;
            foreach (var site in sites)
            {
                if (OverBudget(request))
                {
                    return ValueFact.Top;
                }

                var argument = FindParameterArgument(site, parameter);
                if (argument is null)
                {
                    return ValueFact.Top;
                }

                System.Collections.Generic.List<IOperation>? asked = null;
                if (site.FunctionRoot is { } callerRoot)
                {
                    askedByRoot.TryGetValue(callerRoot, out asked);
                }

                var fact = ArgumentFact(request, site, argument, asked, walked);
                if (fact is not null)
                {
                    joined = joined is null ? fact : joined.Join(fact);
                    if (!_hasContractAttributes && IsSaturatedFactForType(joined, parameter.Type))
                    {
                        return joined;
                    }
                }
            }

            return joined ?? ValueFact.Top;
        }

        private static bool IsSaturatedFactForType(ValueFact fact, ITypeSymbol type) =>
            fact.SameAs(ValueFact.Top) || fact.SameAs(FactTypes.TopOf(type));

        private bool HasImmediateOpenParameterForwarding(System.Collections.Generic.IReadOnlyList<CallSite> sites, IParameterSymbol parameter)
        {
            for (int i = 0; i < sites.Count; i++)
            {
                CallSite site = sites[i];
                if (site.Function is { } callerFn
                    && IsOpenToOutside(callerFn)
                    && FindParameterArgument(site, parameter) is { Value: var argValue }
                    && FactContext.Unwrap(argValue) is IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } callerParam }
                    && SymbolEqualityComparer.Default.Equals(callerParam.ContainingSymbol?.OriginalDefinition, callerFn.OriginalDefinition)
                    && SymbolEqualityComparer.Default.Equals(callerParam.Type, parameter.Type)
                    && IsFirstExecutedCallInBody(site.FunctionRoot, site.Call))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsFirstExecutedCallInBody(IOperation? functionRoot, IOperation call)
        {
            IBlockOperation? block = functionRoot switch
            {
                IMethodBodyOperation methodBody => methodBody.BlockBody ?? methodBody.ExpressionBody,
                IBlockOperation directBlock => directBlock,
                _ => null,
            };
            if (block is not { Operations.Length: > 0 })
            {
                return false;
            }

            IOperation? firstExpr = block.Operations[0] switch
            {
                IReturnOperation { ReturnedValue: { } ret } => FactContext.Unwrap(ret),
                IExpressionStatementOperation { Operation: var expr } => FactContext.Unwrap(expr),
                _ => null,
            };
            return ReferenceEquals(firstExpr, call);
        }

        private static IArgumentOperation? FindParameterArgument(CallSite site, IParameterSymbol parameter)
        {
            for (int i = 0; i < site.Arguments.Length; i++)
            {
                IArgumentOperation argument = site.Arguments[i];
                if (argument.Parameter is { } param && SymbolEqualityComparer.Default.Equals(param.OriginalDefinition, parameter))
                {
                    return argument;
                }
            }

            return null;
        }

        private static System.Collections.Generic.Dictionary<IOperation, System.Collections.Generic.List<IOperation>> GroupParameterArgumentsByRoot(
            System.Collections.Generic.IReadOnlyList<CallSite> sites,
            IParameterSymbol parameter)
        {
            var map = new System.Collections.Generic.Dictionary<IOperation, System.Collections.Generic.List<IOperation>>();
            foreach (CallSite site in sites)
            {
                if (site.FunctionRoot is { } root && FindParameterArgument(site, parameter) is { } argument)
                {
                    if (!map.TryGetValue(root, out System.Collections.Generic.List<IOperation>? list))
                    {
                        list = new System.Collections.Generic.List<IOperation>();
                        map[root] = list;
                    }

                    list.Add(argument.Value);
                }
            }

            return map;
        }

        internal readonly record struct MemberFactAnswer(ValueFact Fact, int RefHits, int NonConvHits);

        private readonly ConcurrentDictionary<(ISymbol Parameter, ISymbol Member), System.Lazy<Tracked<MemberFactAnswer>>> _memberFacts = new(MemberFactKeyComparer.Instance);

        [System.ThreadStatic]
        private static System.Collections.Generic.HashSet<(ISymbol Parameter, ISymbol Member)>? _activeMemberQueries;

        [System.ThreadStatic]
        private static int _activeMemberCuts;

        /// <inheritdoc />
        public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member)
        {
            var key = (parameter.OriginalDefinition, member.OriginalDefinition);
            System.Collections.Generic.HashSet<(ISymbol Parameter, ISymbol Member)> active = _activeMemberQueries ??= new(MemberFactKeyComparer.Instance);
            if (active.Count > 0 && active.Contains(key))
            {
                _activeMemberCuts++;
                return ValueFact.Top;
            }

            if (active.Count >= _limits.CrossMethodDepth)
            {
                Analysis.DialHits.Note(Analysis.DialKind.CrossMethodDepth, parameter.ContainingSymbol.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax());
                _activeMemberCuts++;
                return ValueFact.Top;
            }

            if (_memberFacts.TryGetValue(key, out System.Lazy<Tracked<MemberFactAnswer>>? cached) && cached.IsValueCreated)
            {
                Tracked<MemberFactAnswer> ready = cached.Value;
                Footprint.Use(ready.Reads);
                Analysis.DialHits.Current?.AddEngineHits(ready.Value.RefHits, ready.Value.NonConvHits);
                return ready.Value.Fact;
            }

            active.Add(key);

            try
            {
                if (active.Count == 1)
                {
                    MemberFactAnswer answer = Remembered(
                        _memberFacts,
                        _across.MemberFacts,
                        key,
                        k => ComputeMemberFactWithDials((IParameterSymbol)k.Item1, (IPropertySymbol)k.Item2));
                    Analysis.DialHits.Current?.AddEngineHits(answer.RefHits, answer.NonConvHits);
                    return answer.Fact;
                }

                return ComputeNestedMemberFact(key);
            }
            finally
            {
                active.Remove(key);
            }
        }

        private MemberFactAnswer ComputeMemberFactWithDials(IParameterSymbol parameter, IPropertySymbol member)
        {
            Analysis.DialHits? outerDials = Analysis.DialHits.Current;
            var memberDials = new Analysis.DialHits(outerDials);
            using Analysis.DialHits.Scope dialScope = memberDials.Enter();
            ValueFact fact = ComputeMemberFact(parameter, member);
            return new MemberFactAnswer(fact, memberDials.RefinementDepth, memberDials.NonConvergence);
        }

        private ValueFact ComputeNestedMemberFact((ISymbol Parameter, ISymbol Member) key)
        {
            int cutsBefore = _activeMemberCuts;
            MemberFactAnswer answer;
            Footprint reads;
            using (Footprint.Record(out reads))
            {
                answer = ComputeMemberFactWithDials((IParameterSymbol)key.Parameter, (IPropertySymbol)key.Member);
            }

            Analysis.DialHits.Current?.AddEngineHits(answer.RefHits, answer.NonConvHits);
            if (_activeMemberCuts == cutsBefore)
            {
                var tracked = new Tracked<MemberFactAnswer>(answer, reads);
                _ = _memberFacts.TryAdd(key, new System.Lazy<Tracked<MemberFactAnswer>>(() => tracked));
                if (Analysis.DialHits.Current is not null)
                {
                    _across.MemberFacts.Add(key, _mode, tracked, reads);
                }
            }

            return answer.Fact;
        }

        private ValueFact ComputeMemberFact(IParameterSymbol parameter, IPropertySymbol member)
        {
            if (parameter.RefKind != RefKind.None || parameter.ContainingSymbol is not IMethodSymbol method || !HasNoUnknownCallers(method)
                || Routes.EdgesOf(parameter).Count > 0
                || HasUnresolvedRouteTo(parameter))
            {
                return ValueFact.Top;
            }

            return RunRequest(parameter, request =>
            {
                var sites = Index.SitesOf(method);
                if (sites.Count == 0)
                {
                    return ValueFact.Top;
                }

                System.Collections.Generic.Dictionary<IOperation, System.Collections.Generic.List<IOperation>> askedByRoot = GroupParameterArgumentsByRoot(sites, parameter);
                ValueFact? joined = null;
                foreach (var site in sites)
                {
                    if (OverBudget(request))
                    {
                        return ValueFact.Top;
                    }

                    var argument = FindParameterArgument(site, parameter);
                    if (argument is null || site.Function is null || site.FunctionRoot is null)
                    {
                        return ValueFact.Top;
                    }

                    askedByRoot.TryGetValue(site.FunctionRoot, out System.Collections.Generic.List<IOperation>? asked);
                    var facts = MethodFactsOf(request, site.Function, site.FunctionRoot, asked);
                    var state = facts?.FactsBefore(argument.Value);
                    if (facts is null || state is null)
                    {
                        return ValueFact.Top;
                    }

                    if (!state.IsBottom)
                    {
                        // Only what the caller's own checks narrowed counts: not what a constructor left (default(T), an array of T and an unassigned
                        // field of T skip the constructor), and not the declaration.
                        var instance = facts.Context.TryGetKey(FactContext.Unwrap(argument.Value));
                        if (instance is not { Kind: TrackedKind.Local or TrackedKind.Parameter }
                            || ResolveCallerMemberFact(state, instance, member) is not { } narrowed)
                        {
                            return ValueFact.Top;
                        }

                        joined = joined is null ? narrowed : joined.Join(narrowed);
                    }
                }

                return joined ?? ValueFact.Top;
            });
        }

        private ValueFact? ResolveCallerMemberFact(FactState state, TrackedValue instance, IPropertySymbol member)
        {
            TrackedValue memberKey = TrackedValue.ForMember(instance, member);
            if (state.NarrowedFact(memberKey) is { } narrowed)
            {
                return narrowed;
            }

            return instance is { Kind: TrackedKind.Parameter, Symbol: IParameterSymbol callerParam }
                && !MemberFactOf(callerParam, member).SameAs(ValueFact.Top)
                    ? state.Get(memberKey)
                    : null;
        }

        internal sealed class MemberFactKeyComparer : System.Collections.Generic.IEqualityComparer<(ISymbol Parameter, ISymbol Member)>
        {
            public static MemberFactKeyComparer Instance { get; } = new();

            public bool Equals((ISymbol Parameter, ISymbol Member) x, (ISymbol Parameter, ISymbol Member) y) =>
                SymbolEqualityComparer.Default.Equals(x.Parameter, y.Parameter) && SymbolEqualityComparer.Default.Equals(x.Member, y.Member);

            public int GetHashCode((ISymbol Parameter, ISymbol Member) obj) =>
                unchecked((SymbolEqualityComparer.Default.GetHashCode(obj.Parameter) * 397) ^ SymbolEqualityComparer.Default.GetHashCode(obj.Member));
        }

        // The fact of an argument at its call; null when the call cannot run.
        private ValueFact? ArgumentFact(
            Request request,
            CallSite site,
            IArgumentOperation argument,
            System.Collections.Generic.IReadOnlyList<IOperation>? asked = null,
            MethodFacts.WalkMemo? walked = null) =>
            ExpressionFact(request, site.Function, site.FunctionRoot, argument.Value, asked, walked);

        // The fact of an expression where it is evaluated, in the method that holds it; null when that code cannot run.
        private ValueFact? ExpressionFact(
            Request request,
            IMethodSymbol? function,
            IOperation? functionRoot,
            IOperation expression,
            System.Collections.Generic.IReadOnlyList<IOperation>? asked = null,
            MethodFacts.WalkMemo? walked = null)
        {
            if (functionRoot is null || function is null)
            {
                return expression.ConstantValue.HasValue
                    ? FactEvaluator.FromConstant(expression.Type, expression.ConstantValue.Value)
                    : ValueFact.Top;
            }

            var facts = MethodFactsOf(request, function, functionRoot, asked ?? new[] { expression });
            var state = facts?.FactsBefore(expression, walked);
            if (facts is null || state is null)
            {
                return ValueFact.Top;
            }

            return state.IsBottom ? null : facts.Evaluate(state, expression);
        }

        /// <summary>
        /// True when every call of the method is in this compilation (spec 3, item 5): the rules of the parameter facts.
        /// </summary>
        public bool HasNoUnknownCallers(IMethodSymbol method)
        {
            Tracked<bool> tracked = _noUnknownCallers.GetOrAdd(method.OriginalDefinition, TrackHasNoUnknownCallers);
            Footprint.Use(tracked.Reads);
            return tracked.Value;
        }

        private Tracked<bool> TrackHasNoUnknownCallers(IMethodSymbol method)
        {
            using Footprint.Recording recording = Footprint.Record(out Footprint reads);
            return new Tracked<bool>(ComputeHasNoUnknownCallers(method), reads);
        }

        /// <summary>The calls, method-group conversions and creations of the whole compilation; built on first use.</summary>
        public CallIndex GetCallIndex() => Index;

        private bool ComputeHasNoUnknownCallers(IMethodSymbol method)
        {
            return !method.IsOverride && HasNoUnshownRoute(method);
        }

        // Every route to this slot but a call that names it, which the index holds. An override is also reached through the slots it
        // overrides: whoever asks about one asks this of each of them.
        private bool HasNoUnshownRoute(IMethodSymbol method)
        {
            if (method.MethodKind is not (MethodKind.Ordinary or MethodKind.Constructor or MethodKind.LocalFunction)
                || method.IsExtern
                || !method.ExplicitInterfaceImplementations.IsEmpty
                || method.ContainingType is not { } owner
                || owner.TypeKind == TypeKind.Interface
                || IsOpenToOutside(method)
                || IsEntryPoint(method)
                || IsAttributeConstructor(method)
                || HasImplicitCalls(method)
                || IsInterfaceImplementation(method)
                || Index.IsEscaped(method))
            {
                return false;
            }

            return true;
        }

        // The runtime calls the entry point: the method the compilation itself names as its entry point.
        private bool IsEntryPoint(IMethodSymbol method) =>
            SymbolEqualityComparer.Default.Equals(_compilation.GetEntryPoint(default), method);

        // Attribute arguments are not operations of any body.
        private static bool IsAttributeConstructor(IMethodSymbol method)
        {
            if (method.MethodKind != MethodKind.Constructor)
            {
                return false;
            }

            for (var type = method.ContainingType; type is not null; type = type.BaseType)
            {
                if (WellKnown.IsLibraryType(type, "System.Attribute"))
                {
                    return true;
                }
            }

            return false;
        }

        // A constructor with an optional or params parameter may be run by an implicit base() call that no operation shows.
        private static bool HasImplicitCalls(IMethodSymbol method) =>
            method.MethodKind == MethodKind.Constructor && method.Parameters.Any(p => p.IsOptional || p.IsParams);

        private bool IsInterfaceImplementation(IMethodSymbol method) => InterfaceImplementations.Includes(_compilation, method);
    }
}
