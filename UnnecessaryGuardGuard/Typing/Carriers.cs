using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>The fixed list of untyped carriers of spec section 6, matched by full metadata name.</summary>
    internal sealed class Carriers
    {
        private static readonly string[] ObjectLikeNames =
        {
            "System.Object",
            "System.ValueType",
            "System.Enum",
            "System.Array",
            "System.Delegate",
            "System.Collections.ArrayList",
            "System.Collections.Hashtable",
            "System.Collections.IEnumerable",
            "System.Collections.ICollection",
            "System.Collections.IList",
            "System.Collections.IDictionary",
        };

        private static readonly string[] DocumentNames =
        {
            "System.Text.Json.JsonElement",
            "System.Text.Json.JsonDocument",
            "System.Text.Json.Utf8JsonReader",
        };

        /// <summary>Document carriers that count with all their subtypes.</summary>
        private static readonly string[] DocumentBaseNames =
        {
            "System.Text.Json.Nodes.JsonNode",
            "System.Xml.XmlNode",
            "System.Xml.Linq.XNode",
        };

        private const string YamlNode = "YamlDotNet.RepresentationModel.YamlNode";

        private readonly ConcurrentDictionary<ITypeSymbol, CarrierKind> _cache = new(SymbolEqualityComparer.Default);

        /// <summary>The carrier family of a type, or <see cref="CarrierKind.None"/>.</summary>
        public CarrierKind Classify(ITypeSymbol? type)
        {
            if (type is null)
            {
                return CarrierKind.None;
            }

            if (_cache.TryGetValue(type, out var known))
            {
                return known;
            }

            var kind = Compute(type);
            _cache[type] = kind;
            return kind;
        }

        private static CarrierKind Compute(ITypeSymbol type)
        {
            if (type.TypeKind == TypeKind.Dynamic || type.SpecialType == SpecialType.System_Object)
            {
                return CarrierKind.ObjectLike;
            }

            if (type is not INamedTypeSymbol named)
            {
                return CarrierKind.None;
            }

            // Each is the type its own assembly resolves the metadata name to: a type of the same full name declared in the analysed code is none of them.
            if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(named, ObjectLikeNames))
            {
                return CarrierKind.ObjectLike;
            }

            if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(named, DocumentNames))
            {
                return CarrierKind.Document;
            }

            for (var current = named; current is not null; current = current.BaseType)
            {
                if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(current, DocumentBaseNames)
                    || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsPackageType(current, YamlNode))
                {
                    return CarrierKind.Document;
                }
            }

            return CarrierKind.None;
        }
    }
}
