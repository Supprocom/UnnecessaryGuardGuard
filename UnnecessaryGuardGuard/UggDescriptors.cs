using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard
{
    /// <summary>
    /// Descriptors of the main analyzer. Every error is enabled, NotConfigurable and Compiler-tagged: NotConfigurable
    /// blocks pragmas, NoWarn, rulesets, editorconfig severities and suppressors; the Compiler tag keeps
    /// SuppressMessage attributes from applying.
    /// </summary>
    internal static class UggDescriptors
    {
        public const string Category = "UnnecessaryGuardGuard";

        /// <summary>Category of the loud narrowings (refuse, reject). Public: documentation quotes it.</summary>
        public const string LoudCategory = "UnnecessaryGuardGuard.Narrowing.Loud";

        /// <summary>Category of the silent narrowings (replace, clamp, skip, swallow, drop). Public: documentation quotes it.</summary>
        public const string SilentCategory = "UnnecessaryGuardGuard.Narrowing.Silent";

        private static readonly string[] ErrorTags = { WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.Compiler };

        private static readonly Dictionary<string, DiagnosticDescriptor> ById = new(StringComparer.Ordinal);

        private static readonly Dictionary<string, DiagnosticDescriptor> LockedById = new(StringComparer.Ordinal);

        public static readonly DiagnosticDescriptor Summary = new(
            DiagnosticIds.Summary,
            "UnnecessaryGuardGuard summary",
            "{0}",
            Category,
            DiagnosticSeverity.Info,
            isEnabledByDefault: true,
            customTags: ErrorTags);

        public static readonly DiagnosticDescriptor NeverFires = Error(DiagnosticIds.NeverFires, "A part of this guard never fires", "{0}");
        public static readonly DiagnosticDescriptor CoveredByLaterCheck = Error(DiagnosticIds.CoveredByLaterCheck, "A part of this guard is covered by a later check", "{0}");
        public static readonly DiagnosticDescriptor CoveredInSomeCases = Error(DiagnosticIds.CoveredInSomeCases, "A part of this guard is covered in some cases only", "{0}");

        public static readonly DiagnosticDescriptor LoopInvariant = Error(DiagnosticIds.LoopInvariant, "This guard does not depend on the loop", "{0}");
        public static readonly DiagnosticDescriptor SameGuardOnEveryPath = Error(DiagnosticIds.SameGuardOnEveryPath, "The same guard stands on every path from one point", "{0}");
        public static readonly DiagnosticDescriptor OutsideItsBoundary = Error(DiagnosticIds.OutsideItsBoundary, "This value is checked outside the boundary that makes it", "{0}");

        public static readonly DiagnosticDescriptor RefuseWithoutOverride = Narrowing(DiagnosticIds.RefuseWithoutOverride, "A refuse needs its explanation", loud: true);
        public static readonly DiagnosticDescriptor RejectWithoutOverride = Narrowing(DiagnosticIds.RejectWithoutOverride, "A reject needs its explanation", loud: true);
        public static readonly DiagnosticDescriptor ReplaceWithoutOverride = Narrowing(DiagnosticIds.ReplaceWithoutOverride, "A replace needs its explanation", loud: false);
        public static readonly DiagnosticDescriptor ClampWithoutOverride = Narrowing(DiagnosticIds.ClampWithoutOverride, "A clamp needs its explanation", loud: false);
        public static readonly DiagnosticDescriptor SkipWithoutOverride = Narrowing(DiagnosticIds.SkipWithoutOverride, "A skip needs its explanation", loud: false);
        public static readonly DiagnosticDescriptor SwallowWithoutOverride = Narrowing(DiagnosticIds.SwallowWithoutOverride, "A swallow needs its explanation", loud: false);
        public static readonly DiagnosticDescriptor DropWithoutOverride = Narrowing(DiagnosticIds.DropWithoutOverride, "A drop needs its explanation", loud: false);
        public static readonly DiagnosticDescriptor OverrideMissingLine = Error(DiagnosticIds.OverrideMissingLine, "An override is missing a line its ID requires", "{0}");
        public static readonly DiagnosticDescriptor StaleOverride = Error(DiagnosticIds.StaleOverride, "An override matches no error at its statement", "{0}");

        public static readonly DiagnosticDescriptor DynamicDispatch = Error(DiagnosticIds.DynamicDispatch, "Dynamic dispatch", "{0}");
        public static readonly DiagnosticDescriptor UntypedRead = Error(DiagnosticIds.UntypedRead, "An untyped value is read outside a boundary", "{0}");
        public static readonly DiagnosticDescriptor TypeCheckingOff = Error(DiagnosticIds.TypeCheckingOff, "Type checking is switched off", "{0}");

        public static readonly DiagnosticDescriptor MaybeNullDereference = Error(DiagnosticIds.MaybeNullDereference, "A value that may be null is dereferenced", "{0}");
        public static readonly DiagnosticDescriptor MaybeNullWrite = Error(DiagnosticIds.MaybeNullWrite, "A value that may be null is written into a non-null declaration", "{0}");
        public static readonly DiagnosticDescriptor NonNullMemberUnset = Error(DiagnosticIds.NonNullMemberUnset, "A non-null member is unset when the constructor exits", "{0}");

        public static readonly DiagnosticDescriptor ArgumentContractUnproven = Error(DiagnosticIds.ArgumentContractUnproven, "An argument is not proven to meet its parameter's contract", "{0}");
        public static readonly DiagnosticDescriptor MemberContractUnproven = Error(DiagnosticIds.MemberContractUnproven, "A value is not proven to meet its member's contract", "{0}");
        public static readonly DiagnosticDescriptor PropagatesNonFiniteUnproven = Error(DiagnosticIds.PropagatesNonFiniteUnproven, "A PropagatesNonFinite parameter is not proven", "{0}");

        public static readonly DiagnosticDescriptor LiteralBound = Error(DiagnosticIds.LiteralBound, "A bound is a literal", "{0}");
        public static readonly DiagnosticDescriptor LiteralParameterDefaultBound = Error(DiagnosticIds.LiteralParameterDefaultBound, "A literal parameter default is used as a bound", "{0}");
        public static readonly DiagnosticDescriptor LiteralWrittenIntoLimit = Error(DiagnosticIds.LiteralWrittenIntoLimit, "A literal is written into a limit property", "{0}");
        public static readonly DiagnosticDescriptor ConfiguredValueNarrowed = Error(DiagnosticIds.ConfiguredValueNarrowed, "A configured value is narrowed or replaced by a literal", "{0}");
        public static readonly DiagnosticDescriptor LimitRefusedAtSeveralSites = Error(DiagnosticIds.LimitRefusedAtSeveralSites, "A limit is refused against literals at more than one site", "{0}");

        public static readonly DiagnosticDescriptor StaleBaselineEntry = Error(DiagnosticIds.StaleBaselineEntry, "A baseline entry matches nothing", "{0}");
        public static readonly DiagnosticDescriptor ToolInputsMissing = Error(DiagnosticIds.ToolInputsMissing, "UnnecessaryGuardGuard's build inputs are missing", "{0}");

        public static ImmutableArray<DiagnosticDescriptor> All { get; } = BuildAll();

        /// <summary>
        /// The descriptor of a narrowing ID: a configurable Info (suggestion). With <paramref name="locked"/> (spec 5, locked mode) a silent narrowing
        /// is a Warning that is NotConfigurable and Compiler-tagged; the loud ones keep their configurable Info descriptors.
        /// </summary>
        public static DiagnosticDescriptor ForNarrowing(string id, bool locked) => locked && LockedById.TryGetValue(id, out var descriptor) ? descriptor : ById[id];

        /// <summary>The descriptor for an ID, or null when the ID is not one of the main analyzer's.</summary>
        public static DiagnosticDescriptor? Find(string id) => ById.TryGetValue(id, out var descriptor) ? descriptor : null;

        private static DiagnosticDescriptor Narrowing(string id, string title, bool loud)
        {
            var category = loud ? LoudCategory : SilentCategory;
            if (!loud)
            {
                LockedById[id] = new DiagnosticDescriptor(id, title, "{0}", category, DiagnosticSeverity.Warning, isEnabledByDefault: true, customTags: ErrorTags);
            }

            var descriptor = new DiagnosticDescriptor(id, title, "{0}", category, DiagnosticSeverity.Info, isEnabledByDefault: true);
            ById[id] = descriptor;
            return descriptor;
        }

        private static DiagnosticDescriptor Error(string id, string title, string message)
        {
            var descriptor = new DiagnosticDescriptor(id, title, message, Category, DiagnosticSeverity.Error, isEnabledByDefault: true, customTags: ErrorTags);
            ById[id] = descriptor;
            return descriptor;
        }

        private static ImmutableArray<DiagnosticDescriptor> BuildAll()
        {
            ById[Summary.Id] = Summary;
            var builder = ImmutableArray.CreateBuilder<DiagnosticDescriptor>(ById.Count + LockedById.Count);
            foreach (var descriptor in ById.Values)
            {
                builder.Add(descriptor);
            }

            builder.AddRange(LockedById.Values);

            return builder.ToImmutable();
        }
    }
}
