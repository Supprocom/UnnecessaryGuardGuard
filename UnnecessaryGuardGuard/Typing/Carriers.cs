using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>The fixed list of untyped carriers of spec section 6, matched by full metadata name.</summary>
    internal sealed class Carriers
    {
        private static readonly HashSet<string> ObjectLikeNames = new(StringComparer.Ordinal)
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

        private static readonly HashSet<string> DocumentNames = new(StringComparer.Ordinal)
        {
            "System.Text.Json.JsonElement",
            "System.Text.Json.JsonDocument",
            "System.Text.Json.Utf8JsonReader",
        };

        /// <summary>Document carriers that count with all their subtypes.</summary>
        private static readonly HashSet<string> DocumentBaseNames = new(StringComparer.Ordinal)
        {
            "System.Text.Json.Nodes.JsonNode",
            "System.Xml.XmlNode",
            "System.Xml.Linq.XNode",
            "YamlDotNet.RepresentationModel.YamlNode",
        };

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

            var name = FullName(named);
            if (ObjectLikeNames.Contains(name))
            {
                return CarrierKind.ObjectLike;
            }

            if (DocumentNames.Contains(name))
            {
                return CarrierKind.Document;
            }

            for (var current = named; current is not null; current = current.BaseType)
            {
                if (DocumentBaseNames.Contains(FullName(current)))
                {
                    return CarrierKind.Document;
                }
            }

            return CarrierKind.None;
        }

        private static string FullName(INamedTypeSymbol type)
        {
            if (type.ContainingType is { } outer)
            {
                return FullName(outer) + "+" + type.MetadataName;
            }

            var ns = type.ContainingNamespace;
            return ns is null || ns.IsGlobalNamespace ? type.MetadataName : ns.ToDisplayString() + "." + type.MetadataName;
        }
    }
}
