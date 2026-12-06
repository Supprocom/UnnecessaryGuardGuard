using System;
using System.Collections.Immutable;
using System.Globalization;
using Microsoft.CodeAnalysis;
using System.Linq;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>
    /// Descriptors of the optional listing analyzer (spec section 8): one diagnostic per overridable ID, Hidden by
    /// default (it shows nowhere) and configurable to Warning (no NotConfigurable or Compiler tag, on purpose).
    /// </summary>
    internal static class ListingDescriptors
    {
        public const string CategoryPrefix = "UnnecessaryGuardGuard.Overrides.Class";

        private static readonly string[] Numbers =
        {
            "1001", "1002", "1003",
            "2001", "2002", "2003",
            "3002", "3101", "3102", "3103", "3104", "3105", "3106",
            "4001", "4002", "4003",
            "5001", "5002", "5003",
            "6001", "6002", "6003",
            "7001", "7002", "7003", "7004", "7005",
        };

        public static ImmutableArray<DiagnosticDescriptor> All { get; } = Build();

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
                    DiagnosticSeverity.Hidden,
                    isEnabledByDefault: true,
                    description: string.Format(CultureInfo.InvariantCulture, "Lists an override of UGG{0}.", number)));
            }

            return builder.ToImmutable();
        }
    }
}
