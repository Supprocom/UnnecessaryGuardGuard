using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard
{
    /// <summary>
    /// Descriptors of the main analyzer. By default every descriptor is configurable (no NotConfigurable or Compiler tag), so
    /// standard compiler and editorconfig severity and suppression settings apply. Locked descriptors carrying NotConfigurable
    /// and Compiler tags are used only when <c>UnnecessaryGuardGuardNarrowingLocked=true</c> (<see cref="Analysis.SeverityPolicy"/>).
    /// The static fields are the configurable descriptors at each ID's default severity.
    /// </summary>
    internal static class UggDescriptors
    {
        public const string Category = "UnnecessaryGuardGuard";

        /// <summary>Category of the loud narrowings (refuse, reject). Public: documentation quotes it.</summary>
        public const string LoudCategory = "UnnecessaryGuardGuard.Narrowing.Loud";

        /// <summary>Category of the silent narrowings (replace, clamp, skip, swallow, drop). Public: documentation quotes it.</summary>
        public const string SilentCategory = "UnnecessaryGuardGuard.Narrowing.Silent";

        /// <summary>
        /// Category of every Info about uncertainty (a route or a smell): one editorconfig line,
        /// <c>dotnet_analyzer_diagnostic.category-UnnecessaryGuardGuard.Uncertainty.severity = error</c>, raises them all.
        /// </summary>
        public const string UncertaintyCategory = "UnnecessaryGuardGuard.Uncertainty";

        private static readonly string[] LockedTags = { WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.Compiler };

        private static readonly string[] SummaryTags = { WellKnownDiagnosticTags.CompilationEnd };

        private static readonly string[] SummaryLockedTags = { WellKnownDiagnosticTags.NotConfigurable, WellKnownDiagnosticTags.Compiler, WellKnownDiagnosticTags.CompilationEnd };

        private static readonly DiagnosticSeverity[] Severities =
        {
            DiagnosticSeverity.Error,
            DiagnosticSeverity.Warning,
            DiagnosticSeverity.Info,
        };

        private static readonly Dictionary<string, DiagnosticDescriptor> ById = new(StringComparer.Ordinal);

        private static readonly Dictionary<(string Id, DiagnosticSeverity Severity), DiagnosticDescriptor> BySeverity = new();

        private static readonly Dictionary<(string Id, DiagnosticSeverity Severity), DiagnosticDescriptor> LockedBySeverity = new();

        public static readonly DiagnosticDescriptor Summary = Finding(
            DiagnosticIds.Summary,
            "UnnecessaryGuardGuard summary",
            "{0}",
            Category,
            DiagnosticSeverity.Info,
            compilationEnd: true);

        public static readonly DiagnosticDescriptor NeverFires = Reported(DiagnosticIds.NeverFires, "A part of this guard never fires", "{0}");
        public static readonly DiagnosticDescriptor CoveredByLaterCheck = Reported(DiagnosticIds.CoveredByLaterCheck, "A part of this guard is covered by a later check", "{0}");
        public static readonly DiagnosticDescriptor CoveredInSomeCases = Reported(DiagnosticIds.CoveredInSomeCases, "A part of this guard is covered in some cases only", "{0}");

        public static readonly DiagnosticDescriptor AlwaysTrue = Reported(DiagnosticIds.AlwaysTrue, "A part of this guard is always true", "{0}");

        /// <summary>
        /// Info by default, in category <see cref="UncertaintyCategory"/>. The message is the owner's approved wording, built by
        /// the Class 1 proof: "Guard X here is considered potentially necessary because Y and may be unnecessary; consider if Y is intended."
        /// </summary>
        public static readonly DiagnosticDescriptor PotentiallyNecessary = Finding(
            DiagnosticIds.PotentiallyNecessary,
            "A guard is potentially necessary because of a route whose target cannot be resolved",
            "{0}",
            UncertaintyCategory,
            DiagnosticSeverity.Info);

        public static readonly DiagnosticDescriptor LoopInvariant = Reported(DiagnosticIds.LoopInvariant, "This guard does not depend on the loop", "{0}");
        public static readonly DiagnosticDescriptor SameGuardOnEveryPath = Reported(DiagnosticIds.SameGuardOnEveryPath, "The same guard stands on every path from one point", "{0}");
        public static readonly DiagnosticDescriptor OutsideItsBoundary = Reported(DiagnosticIds.OutsideItsBoundary, "This value is checked outside the boundary that makes it", "{0}");

        /// <summary>The descriptor of a listed refuse site (ugg report --sites). It is not supported: nothing reports a refuse, so it cannot be configured.</summary>
        public static readonly DiagnosticDescriptor ListedRefuse = new(DiagnosticIds.RefuseWithoutOverride, "A refuse is listed, never reported", "{0}", LoudCategory, DiagnosticSeverity.Warning, isEnabledByDefault: true);

        /// <summary>Info by default: a reject may be its own member's answer. A catch that returns without the exception is reported as a Warning.</summary>
        public static readonly DiagnosticDescriptor RejectWithoutOverride = Finding(DiagnosticIds.RejectWithoutOverride, "A reject needs its explanation", "{0}", LoudCategory, DiagnosticSeverity.Info);
        public static readonly DiagnosticDescriptor ReplaceWithoutOverride = Narrowing(DiagnosticIds.ReplaceWithoutOverride, "A replace needs its explanation");
        public static readonly DiagnosticDescriptor ClampWithoutOverride = Narrowing(DiagnosticIds.ClampWithoutOverride, "A clamp needs its explanation");
        public static readonly DiagnosticDescriptor SkipWithoutOverride = Narrowing(DiagnosticIds.SkipWithoutOverride, "A skip needs its explanation");
        public static readonly DiagnosticDescriptor SwallowWithoutOverride = Narrowing(DiagnosticIds.SwallowWithoutOverride, "A swallow needs its explanation");
        public static readonly DiagnosticDescriptor DropWithoutOverride = Narrowing(DiagnosticIds.DropWithoutOverride, "A drop needs its explanation");
        public static readonly DiagnosticDescriptor ThrownAwayWork = Finding(DiagnosticIds.ThrownAwayWork, "A main path throws away all its work", "{0}", Category, DiagnosticSeverity.Warning);
        public static readonly DiagnosticDescriptor OverrideMissingLine = Reported(DiagnosticIds.OverrideMissingLine, "An override is missing a line its ID requires", "{0}");
        public static readonly DiagnosticDescriptor StaleOverride = Reported(DiagnosticIds.StaleOverride, "An override matches no finding at its statement", "{0}");

        public static readonly DiagnosticDescriptor DynamicDispatch = Reported(DiagnosticIds.DynamicDispatch, "Dynamic dispatch", "{0}");
        public static readonly DiagnosticDescriptor UntypedRead = Reported(DiagnosticIds.UntypedRead, "An untyped value is read outside a boundary", "{0}");
        public static readonly DiagnosticDescriptor TypeCheckingOff = Reported(DiagnosticIds.TypeCheckingOff, "Type checking is switched off", "{0}");

        public static readonly DiagnosticDescriptor MaybeNullDereference = Reported(DiagnosticIds.MaybeNullDereference, "A value that may be null is dereferenced", "{0}");
        public static readonly DiagnosticDescriptor MaybeNullWrite = Reported(DiagnosticIds.MaybeNullWrite, "A value that may be null is written into a non-null declaration", "{0}");
        public static readonly DiagnosticDescriptor NonNullMemberUnset = Reported(DiagnosticIds.NonNullMemberUnset, "A non-null member is unset when the constructor exits", "{0}");

        public static readonly DiagnosticDescriptor ArgumentContractUnproven = Reported(DiagnosticIds.ArgumentContractUnproven, "An argument is not proven to meet its parameter's contract", "{0}");
        public static readonly DiagnosticDescriptor MemberContractUnproven = Reported(DiagnosticIds.MemberContractUnproven, "A value is not proven to meet its member's contract", "{0}");
        public static readonly DiagnosticDescriptor PropagatesNonFiniteUnproven = Reported(DiagnosticIds.PropagatesNonFiniteUnproven, "A PropagatesNonFinite parameter is not proven", "{0}");

        public static readonly DiagnosticDescriptor LiteralBound = Limit(DiagnosticIds.LiteralBound, "A bound is a literal", "{0}");
        public static readonly DiagnosticDescriptor LiteralParameterDefaultBound = Limit(DiagnosticIds.LiteralParameterDefaultBound, "A literal parameter default is used as a bound", "{0}");
        public static readonly DiagnosticDescriptor LiteralWrittenIntoLimit = Limit(DiagnosticIds.LiteralWrittenIntoLimit, "A literal is written into a limit property", "{0}");
        public static readonly DiagnosticDescriptor ConfiguredValueNarrowed = Limit(DiagnosticIds.ConfiguredValueNarrowed, "A configured value is narrowed or replaced by a literal", "{0}");
        public static readonly DiagnosticDescriptor LimitRefusedAtSeveralSites = Limit(DiagnosticIds.LimitRefusedAtSeveralSites, "A limit is refused against literals at more than one site", "{0}");

        public static readonly DiagnosticDescriptor ToolInputsMissing = Reported(DiagnosticIds.ToolInputsMissing, "UnnecessaryGuardGuard's build inputs are missing", "{0}", compilationEnd: true);
        public static readonly DiagnosticDescriptor LimitSettingRejected = Reported(DiagnosticIds.LimitSettingRejected, "A limit setting is not accepted", "{0}", compilationEnd: true);

        public static ImmutableArray<DiagnosticDescriptor> Configurable { get; } = BuildConfigurable();

        public static ImmutableArray<DiagnosticDescriptor> Locked { get; } = BuildLocked();

        public static ImmutableArray<DiagnosticDescriptor> All { get; } = Configurable.AddRange(Locked);

        /// <summary>The configurable descriptor of a finding ID at the given severity (error, warning or info).</summary>
        public static DiagnosticDescriptor For(string id, DiagnosticSeverity severity) => BySeverity[(id, severity)];

        /// <summary>The locked descriptor of a finding ID at the given severity (error, warning or info).</summary>
        public static DiagnosticDescriptor ForLocked(string id, DiagnosticSeverity severity) => LockedBySeverity[(id, severity)];

        /// <summary>The default configurable descriptor for an ID, or null when the ID is not one of the main analyzer's.</summary>
        public static DiagnosticDescriptor? Find(string id) => ById.TryGetValue(id, out var descriptor) ? descriptor : null;

        private static DiagnosticDescriptor Narrowing(string id, string title) =>
            Finding(id, title, "{0}", SilentCategory, DiagnosticSeverity.Warning);

        private static DiagnosticDescriptor Limit(string id, string title, string message) =>
            Finding(id, title, message, Category, DiagnosticSeverity.Warning);

        private static DiagnosticDescriptor Reported(string id, string title, string message, bool compilationEnd = false) =>
            Finding(id, title, message, Category, DiagnosticSeverity.Warning, compilationEnd);

        private static DiagnosticDescriptor Finding(string id, string title, string message, string category, DiagnosticSeverity defaultSeverity, bool compilationEnd = false)
        {
            var unlockedTags = compilationEnd ? SummaryTags : Array.Empty<string>();
            var lockedTags = compilationEnd ? SummaryLockedTags : LockedTags;
            foreach (var severity in Severities)
            {
                BySeverity[(id, severity)] = new DiagnosticDescriptor(id, title, message, category, severity, isEnabledByDefault: true, customTags: unlockedTags);
                LockedBySeverity[(id, severity)] = new DiagnosticDescriptor(id, title, message, category, severity, isEnabledByDefault: true, customTags: lockedTags);
            }

            var descriptor = BySeverity[(id, defaultSeverity)];
            ById[id] = descriptor;
            return descriptor;
        }

        private static ImmutableArray<DiagnosticDescriptor> BuildConfigurable() => BySeverity.Values.ToImmutableArray();

        private static ImmutableArray<DiagnosticDescriptor> BuildLocked() => LockedBySeverity.Values.ToImmutableArray();
    }
}
