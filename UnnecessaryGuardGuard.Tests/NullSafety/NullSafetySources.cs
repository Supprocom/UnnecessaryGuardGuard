namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    /// <summary>Source text shared by the null-safety tests.</summary>
    internal static class NullSafetySources
    {
        public const string Preamble = """
            using System;
            using System.Collections.Generic;
            using System.Diagnostics.CodeAnalysis;
            using System.Threading.Tasks;

            """;
    }
}
