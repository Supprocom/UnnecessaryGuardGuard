using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2003: a refuse, replace or clamp guard on an immutable member of a value whose type is only created inside
    /// boundaries, outside every boundary. The bound belongs in the boundary.
    /// </summary>
    internal static class OutsideBoundary
    {
        public static void Run(IReadOnlyList<GuardBlock> blocks, UggCompilationState state, Action<GuardSite, string> report)
        {
            var boundaries = BoundaryTypes(state);
            if (boundaries.Count == 0)
            {
                return;
            }

            var tests = new List<(GuardSite Guard, ISymbol Member, ITypeSymbol Type)>();
            foreach (var guard in blocks.SelectMany(block => block.Guards))
            {
                foreach (var (member, type) in ImmutableMembersRead(guard))
                {
                    tests.Add((guard, member, type));
                }
            }

            var done = new HashSet<GuardSite>();
            foreach (var (guard, member, type) in tests)
            {
                if (guard.Kind is not (GuardKind.Refuse or GuardKind.Replace or GuardKind.Clamp)
                    || Boundaries.IsInsideBoundary(guard.ContainingSymbol)
                    || !boundaries.TryGetValue(type, out var names)
                    || !done.Add(guard))
                {
                    continue;
                }

                var others = tests
                    .Where(other => other.Guard != guard && SymbolEqualityComparer.Default.Equals(other.Member, member))
                    .Select(other => PlacementArea.Where(other.Guard.Location) + " (" + other.Guard.ConditionText + ")")
                    .Distinct(StringComparer.Ordinal)
                    .ToList();
                report(guard, string.Format(
                    CultureInfo.InvariantCulture,
                    "'{0}.{1}' is tested here, but values of {0} are only made inside {2}. The bound belongs there. Other tests of it: {3}.",
                    type.Name,
                    member.Name,
                    string.Join(", ", names),
                    others.Count == 0 ? "none" : string.Join("; ", others)));
            }
        }

        // The types every creation of which is inside a boundary, with the names of those boundaries.
        private static Dictionary<ITypeSymbol, List<string>> BoundaryTypes(UggCompilationState state)
        {
            var inside = new Dictionary<ITypeSymbol, SortedSet<string>>(SymbolEqualityComparer.Default);
            var outside = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
            foreach (var creation in state.Facts.GetCallIndex().Creations)
            {
                var type = creation.Type.OriginalDefinition;
                if (Boundaries.EnclosingMember(creation.Function) is { } member && Boundaries.IsBoundary(member))
                {
                    if (!inside.TryGetValue(type, out var names))
                    {
                        names = new SortedSet<string>(StringComparer.Ordinal);
                        inside.Add(type, names);
                    }

                    names.Add(member.ToDisplayString());
                }
                else
                {
                    // A value of a derived type is also a value of its base types.
                    for (var current = type; current is not null; current = current.BaseType?.OriginalDefinition)
                    {
                        outside.Add(current);
                    }
                }
            }

            var only = new Dictionary<ITypeSymbol, List<string>>(SymbolEqualityComparer.Default);
            foreach (var pair in inside.Where(pair => !outside.Contains(pair.Key)))
            {
                only.Add(pair.Key, pair.Value.ToList());
            }

            return only;
        }

        // The readonly fields and get-only or init-only properties the guard's condition reads from a value, with its type.
        private static IEnumerable<(ISymbol Member, ITypeSymbol Type)> ImmutableMembersRead(GuardSite guard)
        {
            foreach (var part in guard.FireConditionParts)
            {
                foreach (var node in part.DescendantsAndSelf())
                {
                    switch (node)
                    {
                        case IFieldReferenceOperation { Field: { IsReadOnly: true, IsConst: false } field, Instance: { Type: { } owner } }:
                            yield return (field.OriginalDefinition, owner.OriginalDefinition);
                            break;
                        case IPropertyReferenceOperation { Property: { SetMethod: null or { IsInitOnly: true }, IsIndexer: false } property, Instance: { Type: { } owner } }:
                            yield return (property.OriginalDefinition, owner.OriginalDefinition);
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }
}
