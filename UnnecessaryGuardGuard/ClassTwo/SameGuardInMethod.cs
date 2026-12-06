using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2002 inside one method: two or more guards with the same condition on the same values, where every path from
    /// their nearest common dominator reaches one of them.
    /// </summary>
    internal static class SameGuardInMethod
    {
        public static void Run(GuardBlock block, HashSet<GuardSite> reported, Action<GuardSite, string> report)
        {
            var names = new Dictionary<ISymbol, string>(SymbolEqualityComparer.Default);
            string Name(ISymbol symbol)
            {
                if (!names.TryGetValue(symbol, out var name))
                {
                    name = "v" + names.Count.ToString(CultureInfo.InvariantCulture);
                    names.Add(symbol, name);
                }

                return name;
            }

            var groups = block.Guards
                .Where(guard => !GuardBlock.IsNested(guard))
                .Select(guard => (Guard: guard, Shape: GuardShape.Of(guard, Name)))
                .Where(item => item.Shape is not null)
                .GroupBy(item => item.Shape, StringComparer.Ordinal)
                .Where(group => group.Count() >= 2)
                .ToList();
            if (groups.Count == 0)
            {
                return;
            }

            var flow = GuardFlow.Create(block.Block);
            if (flow is null)
            {
                return;
            }

            var written = WrittenSymbols.Of(block.Block);
            foreach (var group in groups)
            {
                Check(group.Select(item => item.Guard).ToList(), flow, written, reported, report);
            }
        }

        private static void Check(List<GuardSite> guards, GuardFlow flow, HashSet<ISymbol> written, HashSet<GuardSite> reported, Action<GuardSite, string> report)
        {
            if (!guards.All(guard => IsStable(guard, written)))
            {
                return;
            }

            var places = guards.Select(guard => flow.BlockOf(GuardBlock.ConditionSpan(guard))).ToList();
            var stops = new HashSet<int>();
            foreach (var place in places)
            {
                if (place is not { } block)
                {
                    return;
                }

                stops.Add(block);
            }

            // UGG override: UGG7001
            // Why: two guards are the least that can repeat: the meaning of "same guard again".
            if (stops.Count < 2 || flow.NearestCommonDominator(stops.ToList()) is not { } dominator || stops.Contains(dominator)
                || flow.CanFinishAvoiding(dominator, stops))
            {
                return;
            }

            var point = PlacementArea.Where(flow.StartOf(dominator));
            foreach (var guard in guards)
            {
                if (reported.Add(guard))
                {
                    var others = string.Join(", ", guards.Where(other => other != guard).Select(other => PlacementArea.Where(other.Location)));
                    report(guard, string.Format(
                        CultureInfo.InvariantCulture,
                        "The same test stands at {0}, and every path from {1} reaches one of them. One test at {1} does the work of all.",
                        others,
                        point));
                }
            }
        }

        // The condition has no side effect and reads only values nothing in the method writes.
        private static bool IsStable(GuardSite guard, HashSet<ISymbol> written)
        {
            var reads = ConditionReads.Of(guard);
            return reads.IsPure && !reads.ReadsFieldOrProperty && !reads.Symbols.Any(written.Contains) && reads.ArrayElementTypes.Count == 0;
        }
    }
}
