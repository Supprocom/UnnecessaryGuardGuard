using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2003: a refuse, replace or clamp guard on an immutable member of a value whose type is only created inside
    /// boundaries, outside every boundary. The bound belongs in the boundary.
    /// </summary>
    internal static class OutsideBoundary
    {
        public static void Run(IReadOnlyList<GuardBlock> blocks, UggCompilationState state, Action<GuardSite, string, bool> report)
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
                    || !boundaries.TryGetValue(type, out var entry)
                    || !done.Add(guard))
                {
                    continue;
                }

                var others = tests
                    .Where(other => other.Guard != guard && SymbolEqualityComparer.Default.Equals(other.Member, member))
                    .Select(other => PlacementArea.Where(other.Guard.Location) + " (" + other.Guard.ConditionText + ")")
                    .Distinct(StringComparer.Ordinal)
                    .ToList();
                var otherText = others.Count == 0 ? "none" : string.Join("; ", others);
                var boundaryText = string.Join(", ", entry.Names);
                var found = string.Format(
                    CultureInfo.InvariantCulture,
                    entry.IsOpenOutside
                        ? "'{0}.{1}' is tested here, and every creation of {0} in this project is inside {2}, though {0} can also be constructed from outside; "
                        : "'{0}.{1}' is tested here, but values of {0} are only made inside {2}. ",
                    type.Name,
                    member.Name,
                    boundaryText);
                var remedy = entry.IsOpenOutside ? "consider moving the bound into " + boundaryText : "The bound belongs there";
                var message = found + NullableEnding.Moved(remedy, guard, state, argumentsChecked: false) + " Other tests of it: " + otherText + ".";
                report(guard, message, entry.IsOpenOutside);
            }
        }

        // The types every creation of which is inside a boundary, with the names of those boundaries and whether outside construction is possible.
        private static Dictionary<ITypeSymbol, (List<string> Names, bool IsOpenOutside)> BoundaryTypes(UggCompilationState state)
        {
            var inside = new Dictionary<ITypeSymbol, SortedSet<string>>(SymbolEqualityComparer.Default);
            var outside = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
            var anyOutside = false;
            foreach (var creation in state.Facts.GetCallIndex().Creations)
            {
                var boundary = BoundaryOf(creation);
                if (creation.Type is null)
                {
                    // A creation of a type nobody can name, outside a boundary, may make any type that can be built without arguments.
                    anyOutside |= boundary is null;
                    continue;
                }

                foreach (var type in MadeTypes(creation, state.Compilation))
                {
                    if (boundary is not null)
                    {
                        if (!inside.TryGetValue(type, out var names))
                        {
                            names = new SortedSet<string>(StringComparer.Ordinal);
                            inside.Add(type, names);
                        }

                        names.Add(boundary.ToDisplayString());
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
            }

            var only = new Dictionary<ITypeSymbol, (List<string> Names, bool IsOpenOutside)>(SymbolEqualityComparer.Default);
            foreach (var pair in inside.Where(pair =>
                !outside.Contains(pair.Key)
                && !(anyOutside && CanBeBuiltWithoutArguments(pair.Key))))
            {
                var openOutside = IsConstructibleFromOutside(pair.Key, state.Facts.HasInternalsVisibleTo);
                if (openOutside && state.Build.IsPackable && UnnecessaryGuardGuard.Facts.Engine.FactContext.IsExternallyVisible(pair.Key))
                {
                    continue;
                }

                only.Add(pair.Key, (pair.Value.ToList(), openOutside));
            }

            return only;
        }

        private static bool IsConstructibleFromOutside(ITypeSymbol type, bool hasInternalsVisibleTo)
        {
            if (type is not INamedTypeSymbol named
                || !UnnecessaryGuardGuard.Facts.Engine.FactContext.IsReachableFromOutside(named, hasInternalsVisibleTo)
                || Boundaries.IsInsideBoundary(named))
            {
                return false;
            }

            if (named.TypeKind == TypeKind.Struct)
            {
                return true;
            }

            return named.InstanceConstructors.Any(ctor =>
                !Boundaries.IsBoundary(ctor)
                && UnnecessaryGuardGuard.Facts.Engine.FactContext.IsReachableFromOutside(ctor, hasInternalsVisibleTo));
        }

        private static IMethodSymbol? BoundaryOf(CreationSite creation)
        {
            var member = Boundaries.EnclosingMember(creation.Function);
            return member is not null && Boundaries.IsBoundary(member) ? member : null;
        }

        private static bool CanBeBuiltWithoutArguments(ITypeSymbol type) =>
            type is INamedTypeSymbol { TypeKind: TypeKind.Struct }
            || (type is INamedTypeSymbol named && named.InstanceConstructors.Any(c => c.Parameters.IsEmpty && c.DeclaredAccessibility != Accessibility.Private));

        // The types a creation makes: the type; for a loader also the types its properties and type arguments reach.
        private static HashSet<ITypeSymbol> MadeTypes(CreationSite creation, Compilation compilation)
        {
            var found = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
            if (creation.Type is { } type)
            {
                Collect(type.OriginalDefinition, creation.IsLoader, found, compilation);
            }

            return found;
        }

        private static void Collect(ITypeSymbol type, bool deep, HashSet<ITypeSymbol> found, Compilation compilation)
        {
            switch (type)
            {
                case IArrayTypeSymbol array when deep:
                    Collect(array.ElementType, deep, found, compilation);
                    break;
                case INamedTypeSymbol named:
                    if (!found.Add(named.OriginalDefinition) || !deep)
                    {
                        break;
                    }

                    foreach (var argument in named.TypeArguments)
                    {
                        Collect(argument.OriginalDefinition, deep, found, compilation);
                    }

                    for (var current = named; current is not null && !current.DeclarationsIn(compilation).IsEmpty; current = current.BaseType)
                    {
                        foreach (var property in current.GetMembers().OfType<IPropertySymbol>())
                        {
                            Collect(property.Type.OriginalDefinition, deep, found, compilation);
                        }
                    }

                    break;
                default:
                    break;
            }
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
                        case IPropertyReferenceOperation { Property: { SetMethod: null or { IsInitOnly: true }, IsIndexer: false } property, Instance: { Type: { } owner } }
                            when IsImmutableProperty(property):
                            yield return (property.OriginalDefinition, owner.OriginalDefinition);
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        private static bool IsImmutableProperty(IPropertySymbol property) =>
            property.OriginalDefinition is { ContainingType: { } owner } definition
            && owner.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, definition));
    }
}
