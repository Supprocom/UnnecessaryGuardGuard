using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Skips Overwatch ruled right (25 Dec): PatternResearcher.GpuSearch/ResearchGpuLayoutBreakdown.cs, Regions, ledger rows O0543 and O0544.
    // A value of any other type is passed over without a word.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesRightSkipsTests
    {
        // CC-1990: the last else of the type chain says nothing.
        private const string Source1990 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Reflection;
            namespace CanonicalCase_1990
            {
                // BEGIN_CITED
                public sealed class Layout { public ulong ArenaOffset { get; init; } public int RecordOffset { get; init; } }
                public static class Breakdown
                {
                    public static SortedDictionary<ulong, string> Offsets(Layout cycle, ulong end)
                    {
                        ArgumentNullException.ThrowIfNull(cycle);
                        var offsets = new SortedDictionary<ulong, string>();
                        foreach (var property in typeof(Layout).GetProperties(BindingFlags.Instance | BindingFlags.Public))
                        {
                            var raw = property.GetValue(cycle);
                            ulong value;
                            if (raw is ulong unsigned)
                                value = unsigned;
                            else if (raw is int signed && signed >= 0)   // <- MUST-FIRE here
                                value = (ulong)signed;
                            else
                                continue;
                            if (value == 0 || value >= end)
                                continue;
                            offsets[value] = property.Name;
                        }
                        return offsets;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1990")]
        public Task CC1990Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1990", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1990);

        // CC-1991: the twin whose last else throws.
        private const string Source1991 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Reflection;
            namespace CanonicalCase_1991
            {
                // BEGIN_CITED
                public sealed class Layout { public ulong ArenaOffset { get; init; } public int RecordOffset { get; init; } }
                public static class Breakdown
                {
                    public static SortedDictionary<ulong, string> Offsets(Layout cycle, ulong end)
                    {
                        ArgumentNullException.ThrowIfNull(cycle);
                        var offsets = new SortedDictionary<ulong, string>();
                        foreach (var property in typeof(Layout).GetProperties(BindingFlags.Instance | BindingFlags.Public))
                        {
                            var raw = property.GetValue(cycle);
                            ulong value;
                            if (raw is ulong unsigned)
                                value = unsigned;
                            else if (raw is int signed && signed >= 0)   // <- MUST-NOT-FIRE here
                                value = (ulong)signed;
                            else
                                throw new InvalidOperationException(property.Name + " is no offset.");
                            if (value == 0 || value >= end)
                                continue;
                            offsets[value] = property.Name;
                        }
                        return offsets;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1991")]
        public Task CC1991Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1991", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1991);
    }
}
