namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Facts about each <see cref="GuardKind"/>.</summary>
    internal static class GuardKinds
    {
        private static readonly string[] Names = { "refuse", "reject", "replace", "clamp", "skip", "swallow" };

        /// <summary>True for the kinds whose narrowing override needs a <c>Trace:</c> line (spec 5).</summary>
        public static bool NeedsTrace(GuardKind kind) =>
            kind is GuardKind.Replace or GuardKind.Clamp or GuardKind.Skip or GuardKind.Swallow;

        /// <summary>The narrowing diagnostic ID of a guard of this kind (spec 5).</summary>
        public static string DiagnosticId(GuardKind kind) => kind switch
        {
            GuardKind.Refuse => DiagnosticIds.RefuseWithoutOverride,
            GuardKind.Reject => DiagnosticIds.RejectWithoutOverride,
            GuardKind.Replace => DiagnosticIds.ReplaceWithoutOverride,
            GuardKind.Clamp => DiagnosticIds.ClampWithoutOverride,
            GuardKind.Skip => DiagnosticIds.SkipWithoutOverride,
            GuardKind.Swallow => DiagnosticIds.SwallowWithoutOverride,
            _ => throw new System.Diagnostics.UnreachableException(),
        };

        /// <summary>The lower-case name the message uses.</summary>
        public static string Name(GuardKind kind) => Names[(int)kind];

        /// <summary>The line keys an override of this kind of guard needs, semicolon-separated.</summary>
        public static string RequiredLines(GuardKind kind) =>
            NeedsTrace(kind) ? "Guard:;From:;Not fixed there:;Proof:;Trace:" : "Guard:;From:;Not fixed there:;Proof:";
    }
}
