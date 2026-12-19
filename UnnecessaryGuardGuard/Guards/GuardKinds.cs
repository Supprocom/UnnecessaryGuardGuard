namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Facts about each <see cref="GuardKind"/>.</summary>
    internal static class GuardKinds
    {
        private static readonly string[] Names = { "refuse", "reject", "replace", "clamp", "skip", "swallow" };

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
    }
}
