using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>
    /// Descriptors of the optional listing analyzer (spec section 8): one diagnostic per overridable ID, Info (a suggestion)
    /// by default and configurable. Locked descriptors are used only when <c>UnnecessaryGuardGuardNarrowingLocked=true</c>.
    /// </summary>
    internal static class ListingDescriptors
    {
        public const string CategoryPrefix = "UnnecessaryGuardGuard.Overrides.Class";

        private static readonly string[] LockedTags = { WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.Compiler };

        private static readonly DiagnosticSeverity[] Severities =
        {
            DiagnosticSeverity.Error,
            DiagnosticSeverity.Warning,
            DiagnosticSeverity.Info,
        };

        private static readonly string[] Numbers =
        {
            "1001", "1002", "1003", "1004",
            "2001", "2002", "2003",
            "3002", "3101", "3102", "3103", "3104", "3105", "3106",
            "4001", "4002", "4003",
            "5001", "5002", "5003",
            "6001", "6002", "6003",
            "7001", "7002", "7003", "7004", "7005",
        };

        private static readonly Dictionary<(string Id, DiagnosticSeverity Severity), DiagnosticDescriptor> LockedBySeverity = new();

        public static ImmutableArray<DiagnosticDescriptor> All { get; } = Build();

        public static ImmutableArray<DiagnosticDescriptor> LockedAll { get; } = BuildLocked();

        public static ImmutableArray<DiagnosticDescriptor> Supported { get; } = All.AddRange(LockedAll);

        /// <summary>The listing descriptor of an overridable UGG ID, or null when the ID has none.</summary>
        public static DiagnosticDescriptor? ForOverriddenId(string id)
        {
            if (!id.StartsWith("UGG", StringComparison.Ordinal))
            {
                return null;
            }

            var listingId = DiagnosticIds.ListingPrefix + id.Substring(3);
            return All.FirstOrDefault(descriptor => string.Equals(descriptor.Id, listingId, StringComparison.Ordinal));
        }

        /// <summary>The locked listing descriptor of a UGGO ID at the given severity (error, warning or info).</summary>
        public static DiagnosticDescriptor ForLocked(string listingId, DiagnosticSeverity severity) => LockedBySeverity[(listingId, severity)];

        private static ImmutableArray<DiagnosticDescriptor> Build()
        {
            var builder = ImmutableArray.CreateBuilder<DiagnosticDescriptor>(Numbers.Length);
            foreach (var number in Numbers)
            {
                // UGG override: UGG7001
                // Why: the first digit of the four-digit ID is its category: a fixed ID format.
                builder.Add(new DiagnosticDescriptor(
                    DiagnosticIds.ListingPrefix + number,
                    "Override of UGG" + number,
                    "{0}",
                    CategoryPrefix + number.Substring(0, 1),
                    DiagnosticSeverity.Info,
                    isEnabledByDefault: true,
                    description: string.Format(CultureInfo.InvariantCulture, "Lists an override of UGG{0}.", number)));
            }

            return builder.ToImmutable();
        }

        private static ImmutableArray<DiagnosticDescriptor> BuildLocked()
        {
            var builder = ImmutableArray.CreateBuilder<DiagnosticDescriptor>(Numbers.Length * Severities.Length);
            foreach (var number in Numbers)
            {
                var id = DiagnosticIds.ListingPrefix + number;
                var title = "Override of UGG" + number;
                // UGG override: UGG7001
                // Why: the first digit of the four-digit ID is its category: a fixed ID format.
                var category = CategoryPrefix + number.Substring(0, 1);
                var description = string.Format(CultureInfo.InvariantCulture, "Lists an override of UGG{0}.", number);
                foreach (var severity in Severities)
                {
                    var locked = new DiagnosticDescriptor(id, title, "{0}", category, severity, isEnabledByDefault: true, description: description, customTags: LockedTags);
                    LockedBySeverity[(id, severity)] = locked;
                    builder.Add(locked);
                }
            }

            return builder.ToImmutable();
        }
    }
}
