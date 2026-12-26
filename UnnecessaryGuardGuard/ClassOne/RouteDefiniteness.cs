using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Classifies a guard that strict analysis did not prove unnecessary (UGG1004) into one of three definite outcomes:
    /// a resolved write keeps the guard needed, all consulted entries and routes are resolved without a write (emitting the
    /// shape's UGG1001-UGG1003 finding), or at least one unresolved route or open entry still leaves the guard potentially necessary.
    /// </summary>
    internal static class RouteDefiniteness
    {
        /// <summary>Outcome of checking whether open entries or unresolved routes actually stand behind a UGG1004 candidate.</summary>
        internal enum RouteVerdict
        {
            /// <summary>At least one consulted route is unresolved or at least one consulted entry is open; keep UGG1004.</summary>
            UnresolvedOrOpen = 0,

            /// <summary>A resolved target writes the value (or the proof still fails with routes/entries closed); keep the guard silent.</summary>
            ResolvedWrite = 1,

            /// <summary>Every consulted entry and route is resolved and none writes the value; emit the shape's UGG1001-UGG1003 finding.</summary>
            AllResolvedNoneWrites = 2,
        }

        /// <summary>Classified verdict together with any findings and any remaining unresolved routes or open entries.</summary>
        internal readonly record struct RouteOutcome(
            RouteVerdict Verdict,
            ImmutableArray<ClassOneFinding> Findings,
            IReadOnlyList<RouteSite> UnresolvedRoutes,
            IReadOnlyList<string> OpenEntries);

        /// <summary>Classifies a candidate evaluated under <see cref="RouteMode.AssumeUnresolvedMiss"/>.</summary>
        public static RouteOutcome ClassifyUnresolved(
            CompilationFacts strictFacts,
            CompilationFacts assumedFacts,
            QueriedSymbols strictQueried,
            QueriedSymbols assumedQueried,
            ImmutableArray<ClassOneFinding> strictFindings,
            ImmutableArray<ClassOneFinding> assumedFindings)
        {
            if (!strictFindings.IsEmpty)
            {
                return new RouteOutcome(RouteVerdict.AllResolvedNoneWrites, strictFindings, Array.Empty<RouteSite>(), Array.Empty<string>());
            }

            if (assumedFindings.IsEmpty)
            {
                return new RouteOutcome(RouteVerdict.ResolvedWrite, ImmutableArray<ClassOneFinding>.Empty, Array.Empty<RouteSite>(), Array.Empty<string>());
            }

            List<RouteSite> unresolved = MergeUnresolved(strictFacts, assumedFacts, strictQueried, assumedQueried);
            CompilationFacts closedFacts = strictFacts.ForMode(RouteMode.AssumeEntriesClosed);
            List<string> openEntries = MergeOpenEntries(strictFacts, closedFacts, strictQueried, assumedQueried);
            if (unresolved.Count == 0 && openEntries.Count == 0)
            {
                return HasResolvedWriteForAny(strictFacts, strictQueried) || HasResolvedWriteForAny(strictFacts, assumedQueried)
                    ? new RouteOutcome(RouteVerdict.ResolvedWrite, ImmutableArray<ClassOneFinding>.Empty, Array.Empty<RouteSite>(), Array.Empty<string>())
                    : new RouteOutcome(RouteVerdict.AllResolvedNoneWrites, assumedFindings, Array.Empty<RouteSite>(), Array.Empty<string>());
            }

            return new RouteOutcome(RouteVerdict.UnresolvedOrOpen, assumedFindings, unresolved, openEntries);
        }

        /// <summary>Classifies a candidate evaluated under <see cref="RouteMode.AssumeEntriesClosed"/>.</summary>
        public static RouteOutcome ClassifyEntries(
            CompilationFacts strictFacts,
            CompilationFacts closedFacts,
            QueriedSymbols strictQueried,
            QueriedSymbols closedQueried,
            ImmutableArray<ClassOneFinding> strictFindings,
            ImmutableArray<ClassOneFinding> closedFindings)
        {
            if (!strictFindings.IsEmpty)
            {
                return new RouteOutcome(RouteVerdict.AllResolvedNoneWrites, strictFindings, Array.Empty<RouteSite>(), Array.Empty<string>());
            }

            if (closedFindings.IsEmpty)
            {
                return new RouteOutcome(RouteVerdict.ResolvedWrite, ImmutableArray<ClassOneFinding>.Empty, Array.Empty<RouteSite>(), Array.Empty<string>());
            }

            List<string> openEntries = MergeOpenEntries(strictFacts, closedFacts, strictQueried, closedQueried);
            List<RouteSite> unresolved = MergeUnresolved(strictFacts, closedFacts, strictQueried, closedQueried);
            if (openEntries.Count == 0 && unresolved.Count == 0)
            {
                return HasResolvedWriteForAny(strictFacts, strictQueried) || HasResolvedWriteForAny(strictFacts, closedQueried)
                    ? new RouteOutcome(RouteVerdict.ResolvedWrite, ImmutableArray<ClassOneFinding>.Empty, Array.Empty<RouteSite>(), Array.Empty<string>())
                    : new RouteOutcome(RouteVerdict.AllResolvedNoneWrites, closedFindings, Array.Empty<RouteSite>(), Array.Empty<string>());
            }

            return new RouteOutcome(RouteVerdict.UnresolvedOrOpen, closedFindings, unresolved, openEntries);
        }

        /// <summary>True when a resolved route, an uninvited type route, or a resolved thread share reaches <paramref name="symbol"/>.</summary>
        public static bool HasResolvedWrite(CompilationFacts facts, ISymbol symbol)
        {
            BreakRoutes routes = facts.Routes;
            ISymbol key = BreakRoutes.KeyOf(symbol);
            if (routes.HasEdgesForKey(key))
            {
                return true;
            }

            if (!key.IsStatic && key.ContainingType is { } owner && routes.IsUninvitedOrHasUninvitedSubtype(owner))
            {
                return true;
            }

            return symbol is IFieldSymbol field && routes.IsSharedResolved(field, RouteMode.Strict);
        }

        /// <summary>True when any symbol recorded in <paramref name="queried"/> has a resolved write route.</summary>
        public static bool HasResolvedWriteForAny(CompilationFacts facts, QueriedSymbols queried)
        {
            foreach (ISymbol symbol in queried.Facts)
            {
                if (HasResolvedWrite(facts, symbol))
                {
                    return true;
                }
            }

            foreach (ISymbol symbol in queried.Elements)
            {
                if (HasResolvedWrite(facts, symbol))
                {
                    return true;
                }
            }

            foreach (IFieldSymbol field in queried.Fields)
            {
                if (HasResolvedWrite(facts, field))
                {
                    return true;
                }
            }

            return false;
        }

        private static List<RouteSite> MergeUnresolved(
            CompilationFacts firstFacts,
            CompilationFacts secondFacts,
            QueriedSymbols firstQueried,
            QueriedSymbols secondQueried)
        {
            var sites = new List<RouteSite>();
            sites.AddRange(firstFacts.UnresolvedConsulted(firstQueried));
            sites.AddRange(firstFacts.UnresolvedConsulted(secondQueried));
            sites.AddRange(secondFacts.UnresolvedConsulted(firstQueried));
            sites.AddRange(secondFacts.UnresolvedConsulted(secondQueried));
            List<RouteSite> distinct = sites.Distinct().ToList();
            distinct.Sort(RouteSite.Compare);
            return distinct;
        }

        private static List<string> MergeOpenEntries(
            CompilationFacts strictFacts,
            CompilationFacts closedFacts,
            QueriedSymbols firstQueried,
            QueriedSymbols secondQueried)
        {
            var reasons = new List<string>();
            reasons.AddRange(strictFacts.OpenEntriesConsulted(firstQueried, closedFacts));
            reasons.AddRange(strictFacts.OpenEntriesConsulted(secondQueried, closedFacts));
            return reasons.Distinct(StringComparer.Ordinal).OrderBy(static reason => reason, StringComparer.Ordinal).ToList();
        }
    }
}
