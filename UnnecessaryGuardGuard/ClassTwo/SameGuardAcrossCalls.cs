using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2002 across calls: callees that each start with the same refusing test of one parameter, and a caller that
    /// passes the same value to them so that every path through the caller calls at least one. Callees with unknown callers don't count.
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

            var index = state.Facts.GetCallIndex();
            var guardToCallee = new Dictionary<GuardSite, IMethodSymbol>();
            var valid = new HashSet<GuardSite>();
            foreach (var candidate in candidates)
            {
                guardToCallee[candidate.Guard] = candidate.Callee;
                if (state.Facts.HasNoUnknownCallers(candidate.Callee))
                {
                    valid.Add(candidate.Guard);
                }
            }

            var orderedGroups = GroupByCaller(candidates, valid, index)
                .OrderBy(p => p.Key.Caller.ToDisplayString(), StringComparer.Ordinal)
                .ToList();
            var rootCache = new Dictionary<IOperation, (HashSet<ISymbol> Written, GuardFlow? Flow)>();

            // The guard moves to the callers only when every caller of the callee is a qualifying one. Dropping a callee
            // can disqualify a caller, so repeat until nothing changes.
            var qualifying = new List<(IMethodSymbol Caller, List<(GuardSite Guard, IMethodSymbol Callee, IInvocationOperation Call, IOperation? CallerRoot)> Uses)>();
            bool changed;
            do
            {
                qualifying.Clear();
                foreach (var pair in orderedGroups)
                {
                    var uses = pair.Value.Where(use => valid.Contains(use.Guard)).ToList();
                    if (Qualifies(pair.Key.Value, uses, rootCache))
                    {
                        qualifying.Add((pair.Key.Caller, uses));
                    }
                }

                var covered = new HashSet<IOperation>(qualifying.SelectMany(q => q.Uses.Select(use => (IOperation)use.Call)));
                var before = valid.Count;
                valid.RemoveWhere(guard => !AllCallersQualify(guardToCallee[guard], index, covered));
                changed = valid.Count != before;
            }
            while (changed);

            ReportMoved(candidates.Select(c => c.Guard).Where(valid.Contains).ToList(), qualifying, state, reported, report);
        }

        private static void ReportMoved(
            List<GuardSite> moved,
            List<(IMethodSymbol Caller, List<(GuardSite Guard, IMethodSymbol Callee, IInvocationOperation Call, IOperation? CallerRoot)> Uses)> qualifying,
            UggCompilationState state,
            HashSet<GuardSite> reported,
            Action<GuardSite, string> report)
        {
            foreach (var guard in moved)
            {
                var callers = qualifying.Where(q => q.Uses.Any(use => use.Guard == guard)).ToList();
                if (callers.Count > 0 && reported.Add(guard))
                {
                    var names = string.Join(", ", callers.Select(q => q.Caller.ToDisplayString()).Distinct(StringComparer.Ordinal));
                    var lines = string.Join(", ", callers.SelectMany(q => q.Uses).Select(use => PlacementArea.Where(use.Call.Syntax)).Distinct(StringComparer.Ordinal));
                    var found = string.Format(
                        CultureInfo.InvariantCulture,
                        "Every caller of this method ({0}) passes the same value to callees that start with this same test (calls at {1}) and makes at least one of those calls on every path. ",
                        names,
                        lines);
                    report(guard, found + NullableEnding.Moved("The one test belongs in the caller, before the calls", guard, state, argumentsChecked: true));
                }
            }
        }

        private static Dictionary<(IMethodSymbol Caller, ISymbol Value, string Shape), List<(GuardSite Guard, IMethodSymbol Callee, IInvocationOperation Call, IOperation? CallerRoot)>> GroupByCaller(
            List<(IMethodSymbol Callee, GuardSite Guard, IParameterSymbol Parameter, string Shape)> candidates,
            HashSet<GuardSite> valid,
            CallIndex index)
        {
            var groups = new Dictionary<(IMethodSymbol Caller, ISymbol Value, string Shape), List<(GuardSite Guard, IMethodSymbol Callee, IInvocationOperation Call, IOperation? CallerRoot)>>();
            foreach (var (callee, guard, parameter, shape) in candidates.Where(c => valid.Contains(c.Guard)))
            {
                foreach (var site in index.SitesOf(callee))
                {
                    if (site is { Function: { MethodKind: MethodKind.Ordinary or MethodKind.Constructor } caller, Call: IInvocationOperation call }
                        && ArgumentSymbol(site, parameter) is { } value)
                    {
                        var key = (caller, value, shape);
                        if (!groups.TryGetValue(key, out var list))
                        {
                            list = new List<(GuardSite, IMethodSymbol, IInvocationOperation, IOperation?)>();
                            groups.Add(key, list);
                        }

                        list.Add((guard, callee, call, site.FunctionRoot));
                    }
                }
            }

            return groups;
        }

        private static bool AllCallersQualify(IMethodSymbol callee, CallIndex index, HashSet<IOperation> covered)
        {
            var sites = index.SitesOf(callee);
            return sites.Count > 0 && sites.All(site => covered.Contains(site.Call));
        }

        // Two or more callees get the same unwritten value outside any try handler, and every path of the caller calls one of them.
        private static bool Qualifies(
            ISymbol value,
            List<(GuardSite Guard, IMethodSymbol Callee, IInvocationOperation Call, IOperation? CallerRoot)> uses,
            Dictionary<IOperation, (HashSet<ISymbol> Written, GuardFlow? Flow)> rootCache)
        {
            // UGG override: UGG7001
            // Why: the source of the 2 is the meaning of "same guard across calls": a guard repeats across at least two distinct callees; the count is of the distinct callees of this guard's uses.
            if (uses.Select(use => use.Callee).Distinct(SymbolEqualityComparer.Default).Count() < 2)
            {
                return false;
            }

            var root = uses[0].CallerRoot;
            if (root is null)
            {
                return false;
            }

            if (!rootCache.TryGetValue(root, out var cached))
            {
                cached = (WrittenSymbols.Of(root), GuardFlow.Create(root));
                rootCache[root] = cached;
            }

            if (cached.Written.Contains(value) || cached.Flow is not { } flow)
            {
                return false;
            }

            if (uses.Any(use => SameGuardInMethod.ProtectedRegionOf(use.Call.Syntax) is not null))
            {
                return false;
            }

            var places = uses.Select(use => flow.BlockOf(use.Call.Syntax.Span)).ToList();
            var stops = new HashSet<int>();
            foreach (var place in places)
            {
                if (place is not { } block)
                {
                    return false;
                }

                stops.Add(block);
            }

            if (!stops.Contains(0) && flow.CanFinishAvoiding(0, stops))
            {
                return false;
            }

            if (value is ILocalSymbol local)
            {
                if (IsDeclaredInsideLoop(local)
                    || flow.NearestCommonDominator(stops.ToList()) is not { } dominator
                    || !SameGuardInMethod.LocalIsInScopeAt(local, stops.Contains(dominator) ? flow.StartOf(dominator) : flow.BranchPointOf(dominator)))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsDeclaredInsideLoop(ILocalSymbol local)
        {
            if (local.DeclaringSyntaxReferences.Length == 0)
            {
                return true;
            }

            for (SyntaxNode? node = local.DeclaringSyntaxReferences[0].GetSyntax().Parent; node is not null; node = node.Parent)
            {
                if (node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)
                {
                    return false;
                }

                if (node is ForStatementSyntax or ForEachStatementSyntax or CommonForEachStatementSyntax or WhileStatementSyntax or DoStatementSyntax)
                {
                    return true;
                }
            }

            return false;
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

        // A refusing guard that reads one by-value parameter and constants, and nothing else.
        private static (IParameterSymbol Parameter, string Shape)? OneParameterShape(GuardSite guard)
        {
            if (guard.Kind != GuardKind.Refuse || !SameGuardInMethod.IsStatementGuard(guard))
            {
                return null;
            }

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

        // The top-level refusing guards that open the method body without another statement or different exception ahead of them.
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

            ITypeSymbol? firstException = null;
            var hasFirst = false;
            foreach (var statement in statements)
            {
                GuardSite? direct = block.Guards.FirstOrDefault(guard =>
                    !GuardBlock.IsNested(guard)
                    && (ReferenceEquals(guard.Node, statement.Syntax)
                        || (statement.Syntax is ExpressionStatementSyntax expression && ReferenceEquals(guard.Node, expression.Expression))));
                if (direct is null || direct.Kind != GuardKind.Refuse || !GuardActions.ContinuesImmediately(direct))
                {
                    yield break;
                }

                if (hasFirst && (firstException is null || direct.ExceptionType is null || !SymbolEqualityComparer.Default.Equals(firstException, direct.ExceptionType)))
                {
                    yield break;
                }

                if (!hasFirst)
                {
                    firstException = direct.ExceptionType;
                    hasFirst = true;
                }

                yield return direct;
            }
        }
    }
}
