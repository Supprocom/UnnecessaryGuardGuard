using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2002 across calls: callees that each start with the same test of one parameter, and a caller that passes the
    /// same value to them so that every path through the caller calls at least one. Callees with unknown callers don't count.
    /// </summary>
    internal static class SameGuardAcrossCalls
    {
        public static void Run(IReadOnlyList<GuardBlock> blocks, UggCompilationState state, HashSet<GuardSite> reported, Action<GuardSite, string> report)
        {
            var candidates = new List<(IMethodSymbol Callee, GuardSite Guard, IParameterSymbol Parameter, string Shape)>();
            foreach (var block in blocks)
            {
                if (block.Owner is IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.Constructor } callee)
                {
                    foreach (var guard in StartGuards(block))
                    {
                        if (OneParameterShape(guard) is var (parameter, shape) && parameter.ContainingSymbol is IMethodSymbol)
                        {
                            candidates.Add((callee, guard, parameter, shape));
                        }
                    }
                }
            }

            if (candidates.Count < 2)
            {
                return;
            }

            var index = state.Facts.GetCallIndex();
            var found = new Dictionary<(IMethodSymbol Caller, ISymbol Value, string Shape), List<(GuardSite Guard, IMethodSymbol Callee, IInvocationOperation Call)>>();
            foreach (var (callee, guard, parameter, shape) in candidates)
            {
                if (!state.Facts.HasNoUnknownCallers(callee))
                {
                    continue;
                }

                foreach (var site in index.SitesOf(callee))
                {
                    if (site is { Function: { MethodKind: MethodKind.Ordinary or MethodKind.Constructor } caller, Call: IInvocationOperation call }
                        && ArgumentSymbol(site, parameter) is { } value)
                    {
                        var key = (caller, value, shape);
                        if (!found.TryGetValue(key, out var list))
                        {
                            list = new List<(GuardSite, IMethodSymbol, IInvocationOperation)>();
                            found.Add(key, list);
                        }

                        list.Add((guard, callee, call));
                    }
                }
            }

            foreach (var pair in found.OrderBy(p => p.Key.Caller.ToDisplayString(), StringComparer.Ordinal))
            {
                Check(pair.Key.Caller, pair.Key.Value, pair.Value, index, reported, report);
            }
        }

        private static void Check(
            IMethodSymbol caller,
            ISymbol value,
            List<(GuardSite Guard, IMethodSymbol Callee, IInvocationOperation Call)> uses,
            CallIndex index,
            HashSet<GuardSite> reported,
            Action<GuardSite, string> report)
        {
            if (uses.Select(use => use.Callee).Distinct(SymbolEqualityComparer.Default).Count() < 2)
            {
                return;
            }

            var root = index.SitesOf(uses[0].Callee).First(site => ReferenceEquals(site.Call, uses[0].Call)).FunctionRoot;
            if (root is null || WrittenSymbols.Of(root).Contains(value) || GuardFlow.Create(root) is not { } flow)
            {
                return;
            }

            var places = uses.Select(use => flow.BlockOf(use.Call.Syntax.Span)).ToList();
            if (places.Any(place => place is null))
            {
                return;
            }

            var stops = new HashSet<int>(places.Select(place => place!.Value));
            if (!stops.Contains(0) && flow.CanFinishAvoiding(0, stops))
            {
                return;
            }

            var lines = string.Join(", ", uses.Select(use => PlacementArea.Where(use.Call.Syntax)).Distinct(StringComparer.Ordinal));
            foreach (var (guard, callee, _) in uses)
            {
                if (reported.Add(guard))
                {
                    report(guard, string.Format(
                        CultureInfo.InvariantCulture,
                        "{0} passes '{1}' to {2} callees that start with this same test (calls at {3}), and every path through {0} makes at least one of the calls. The one test belongs in {0}, before the calls.",
                        caller.ToDisplayString(),
                        value.Name,
                        uses.Select(use => use.Callee).Distinct(SymbolEqualityComparer.Default).Count(),
                        lines));
                }
            }
        }

        // The argument of the call for the parameter, when it is a local or parameter of the caller.
        private static ISymbol? ArgumentSymbol(CallSite site, IParameterSymbol parameter)
        {
            var argument = site.Arguments.FirstOrDefault(a => a.Parameter is { } p && SymbolEqualityComparer.Default.Equals(p.OriginalDefinition, parameter.OriginalDefinition));
            return FactContext.Unwrap(argument?.Value ?? site.Call) switch
            {
                ILocalReferenceOperation local when argument is not null => local.Local,
                IParameterReferenceOperation reference when argument is not null => reference.Parameter,
                _ => null,
            };
        }

        // A guard that reads one by-value parameter and constants, and nothing else.
        private static (IParameterSymbol Parameter, string Shape)? OneParameterShape(GuardSite guard)
        {
            var reads = ConditionReads.Of(guard);
            if (!reads.IsPure || reads.ReadsFieldOrProperty || reads.ArrayElementTypes.Count != 0 || reads.Symbols.Count == 0
                || reads.Symbols[0] is not IParameterSymbol { RefKind: RefKind.None } parameter
                || reads.Symbols.Any(symbol => !SymbolEqualityComparer.Default.Equals(symbol, parameter)))
            {
                return null;
            }

            var shape = GuardShape.Of(guard, symbol => SymbolEqualityComparer.Default.Equals(symbol, parameter) ? "$" : null);
            return shape is null ? null : (parameter, shape);
        }

        // The guards in the run of guard statements that opens the method body.
        private static IEnumerable<GuardSite> StartGuards(GuardBlock block)
        {
            var statements = block.Block switch
            {
                IBlockOperation body => body.Operations,
                IMethodBodyBaseOperation method => (method.BlockBody ?? method.ExpressionBody)?.Operations ?? default,
                _ => default,
            };
            if (statements.IsDefault)
            {
                yield break;
            }

            foreach (var statement in statements)
            {
                var inside = block.Guards.Where(guard => !GuardBlock.IsNested(guard) && statement.Syntax.Span.Contains(guard.Node.Span)).ToList();
                if (inside.Count == 0)
                {
                    yield break;
                }

                foreach (var guard in inside)
                {
                    yield return guard;
                }
            }
        }
    }
}
