using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesRecordedFlowTests
    {
        // CC-1338: a ?? whose left operand is also passed on: printed on every path. No Class 3 (the replaced operand is printed), but the 4096 is a hardcoded default the print never shows is used: Class 7 fires (Overwatch ruling, 20 Dec, after 20:55Z).
        private const string Source1338 =
            """"
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_1338
            {
                internal sealed class Limits { public int? Limit { get; set; } }
                internal interface IRecorder { void Record(int? value); }
                internal sealed class Name1
                {
                    private readonly List<int?> _kept = new List<int?>();
            // BEGIN_CITED
                    private int Name2(Limits? execution, IRecorder recorder)
                    {
                    Console.WriteLine(execution?.Limit);
                    return execution?.Limit ?? 4096;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1338")]
        public Task CC1338Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1338",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.OtherFindingClass7NotClass3,
                Source1338);

        // CC-1339: a ?? whose left operand is also passed on: stored and never read.
        private const string Source1339 =
            """"
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_1339
            {
                internal sealed class Limits { public int? Limit { get; set; } }
                internal interface IRecorder { void Record(int? value); }
                internal sealed class Name1
                {
                    private readonly List<int?> _kept = new List<int?>();
            // BEGIN_CITED
                    private int Name2(Limits? execution, IRecorder recorder)
                    {
                    _kept.Add(execution?.Limit);
                    return execution?.Limit ?? 4096;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1339")]
        public Task CC1339Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1339",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1339);

        // CC-1340: a ?? whose left operand is also passed on: passed to a recorder UGG can't follow.
        private const string Source1340 =
            """"
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_1340
            {
                internal sealed class Limits { public int? Limit { get; set; } }
                internal interface IRecorder { void Record(int? value); }
                internal sealed class Name1
                {
                    private readonly List<int?> _kept = new List<int?>();
            // BEGIN_CITED
                    private int Name2(Limits? execution, IRecorder recorder)
                    {
                    recorder.Record(execution?.Limit);
                    return execution?.Limit ?? 4096;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1340")]
        public Task CC1340Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1340",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source1340);

        // CC-1341: a ?? whose left operand is also passed on: printed before the ?? on every path where the operand may be null, then passed to a recorder UGG can't follow: the default is on record (the rule of CC-1380..1389).
        private const string Source1341 =
            """"
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_1341
            {
                internal sealed class Limits { public string? Limit { get; set; } }
                internal interface IRecorder { void Record(string? value); }
                internal sealed class Name1
                {
                    private readonly List<string?> _kept = new List<string?>();
            // BEGIN_CITED
                    private string Name2(Limits? execution, IRecorder recorder)
                    {
                    Console.WriteLine(execution?.Limit);
                    recorder.Record(execution?.Limit);
                    return execution?.Limit ?? "none";   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1341")]
        public Task CC1341Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1341",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1341);

        // CC-1335: a fallback that is only printed under a condition fixed false in code never reaches the print.
        private const string Source1335 =
            """"
            using System;

            namespace CanonicalCase_1335
            {
                internal sealed class Name1
                {
            // BEGIN_CITED
                    private void Name2(string? value1)
                    {
                        var value2 = value1 ?? "none";   // <- MUST-FIRE here
                        if (false)
                        {
                            Console.WriteLine(value2);
                        }
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1335")]
        public Task CC1335Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1335",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1335);

        // CC-1336: a fallback printed under the code base's own configuration switch is on record.
        private const string Source1336 =
            """"
            using System;

            namespace UnnecessaryGuardGuard { public sealed class ConfigurationAttribute : Attribute { } }

            namespace CanonicalCase_1336
            {
                [UnnecessaryGuardGuard.Configuration]
                internal sealed class Name3 { public bool LogDefaults { get; set; } }

                internal sealed class Name1
                {
                    private readonly Name3 _name4 = new Name3();

            // BEGIN_CITED
                    private void Name2(string? value1)
                    {
                        var value2 = value1 ?? "none";   // <- MUST-NOT-FIRE here
                        if (_name4.LogDefaults)
                        {
                            Console.WriteLine(value2);
                        }
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1336")]
        public Task CC1336Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1336",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1336);

        // CC-1337: a const true is fixed in code, not a switch: the fallback printed behind it keeps the Warning.
        private const string Source1337 =
            """"
            using System;

            namespace CanonicalCase_1337
            {
                internal sealed class Name1
                {
                    private const bool Name3 = true;

            // BEGIN_CITED
                    private void Name2(string? value1)
                    {
                        var value2 = value1 ?? "none";   // <- MUST-FIRE here
                        if (Name3)
                        {
                            Console.WriteLine(value2);
                        }
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1337")]
        public Task CC1337Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1337",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1337);

        // CC-1510: a coefficient table read by a computed index as an operand of a product is not a domain of choices (owner, 15 Dec 12:50:50Z, operand only).
        private const string Source1510 =
            """"
            using System;

            namespace CanonicalCase_1510
            {
                internal static class Shapes
                {
                    private static readonly double[] Coefficients = [0.25, 0.5, 0.75];

                    internal static double Run(int index, double x)
                    {
            // BEGIN_CITED
                        return Coefficients[index % Coefficients.Length] * x;   // <- MUST-NOT-FIRE here
            // END_CITED
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1510")]
        public Task CC1510Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1510",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1510);

        // CC-1516: a literal loop step is a literal limit (owner, 15 Dec 12:02:10Z: "a size that isn't a guard (a loop step, a launch size) ... a Warning until it comes from configuration or is written as its source"; Overwatch ruling-2026-12-21-class7step).
        private const string Source1516 =
            """"
            using System;

            namespace CanonicalCase_1516
            {
                internal static class Shapes
                {
                    internal static int Count(int n)
                    {
                        var total = 0;
            // BEGIN_CITED
                        for (var i = 0; i < n; i += 4)   // <- MUST-FIRE here
            // END_CITED
                        {
                            total++;
                        }

                        return total;
                    }

                    internal static int Grow(ulong limit)
                    {
                        var scale = 1UL;
                        while (scale <= limit)
                        {
            // BEGIN_CITED
                            scale *= 4;   // <- MUST-FIRE here
            // END_CITED
                        }

                        return (int)scale;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1516")]
        public Task CC1516Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1516",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1516);

        // CC-1517: a list pattern tests a count exactly as Length == 1 does, so [var only] reports UGG7001 as [_] does (Overwatch ruling-2026-12-21-listpattern)
        private const string Source1517 =
            """"
            using System;

            namespace CanonicalCase_1517
            {
                internal static class Shapes
                {
                    internal static bool Check(int[] values)
                    {
            // BEGIN_CITED
                        return values is [var only];   // <- MUST-FIRE here
            // END_CITED
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1517")]
        public Task CC1517Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1517",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1517);

        // CC-1518: the twin of the one-element list pattern with a named element: the discard form already reports UGG7001
        private const string Source1518 =
            """"
            using System;

            namespace CanonicalCase_1518
            {
                internal static class Shapes
                {
                    internal static bool Check(int[] values)
                    {
            // BEGIN_CITED
                        return values is [_];   // <- MUST-FIRE here
            // END_CITED
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1518")]
        public Task CC1518Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1518",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1518);

        // CC-1519: a list pattern tests a count exactly as Length == 2 does, so [var first, var second] reports UGG7001 as [_, _] does (Overwatch ruling-2026-12-21-listpattern)
        private const string Source1519 =
            """"
            using System;

            namespace CanonicalCase_1519
            {
                internal static class Shapes
                {
                    internal static bool Check(int[] values)
                    {
            // BEGIN_CITED
                        return values is [var first, var second];   // <- MUST-FIRE here
            // END_CITED
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1519")]
        public Task CC1519Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1519",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1519);

        // CC-1520: the twin of the two-element list pattern with named elements: the discard form already reports UGG7001
        private const string Source1520 =
            """"
            using System;

            namespace CanonicalCase_1520
            {
                internal static class Shapes
                {
                    internal static bool Check(int[] values)
                    {
            // BEGIN_CITED
                        return values is [_, _];   // <- MUST-FIRE here
            // END_CITED
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1520")]
        public Task CC1520Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1520",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1520);

        // CC-1521: a const combining named enum members holds no literal and is not a UGG7001 site (Overwatch 21 Dec, verdict row 15)
        private const string Source1521 =
            """"
            using System;

            namespace CanonicalCase_1521
            {
                [Flags]
                internal enum PartMask
                {
                    None = 0,
                    First = 1,
                    Second = 2,
                }

                internal sealed class Holder
                {
                    private PartMask _mask;
            // BEGIN_CITED
                    private const PartMask Combined = PartMask.First | PartMask.Second;   // <- MUST-NOT-FIRE here
            // END_CITED

                    internal void Apply() => _mask = Combined;

                    internal bool IncludesFirst() => (_mask & PartMask.First) != 0;
                }
            }
            """";

        [Fact(DisplayName = "CC-1521")]
        public Task CC1521Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1521",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1521);

        // CC-1522: named const identity tags stored into a get-only property and a readonly record struct and only switched on are not UGG7001 sites (Overwatch 21 Dec, verdict rows 16, 45, 46)
        private const string Source1522 =
            """"
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_1522
            {
                internal sealed class SlotRegistry
                {
                    private const int KindZero = 0;
            // BEGIN_CITED
                    private const int KindAlpha = 1;   // <- MUST-NOT-FIRE here
                    private const int KindBeta = 2;    // <- MUST-NOT-FIRE here
                    private const int KindGamma = 3;   // <- MUST-NOT-FIRE here
            // END_CITED

                    private readonly record struct EntryKey(int Kind, string Name)
                    {
                        public static EntryKey Create(int kind, string name) => new(kind, name);
                    }

                    private sealed class Slot
                    {
                        public Slot(int kind, Func<string, EntryKey> makeKey)
                        {
                            Kind = kind;
                            MakeKey = makeKey;
                        }

                        public int Kind { get; }

                        public Func<string, EntryKey> MakeKey { get; }
                    }

                    private readonly Slot _alpha = new(KindAlpha, static name => EntryKey.Create(KindAlpha, name));
                    private readonly Slot _beta = new(KindBeta, static name => EntryKey.Create(KindBeta, name));
                    private readonly Slot _gamma = new(KindGamma, static name => EntryKey.Create(KindGamma, name));

                    internal string Describe(string name, HashSet<string> alphas, HashSet<string> betas, HashSet<string> gammas)
                    {
                        EntryKey key = _alpha.MakeKey(name);
                        return HasLocal(key, alphas, betas, gammas) ? _beta.MakeKey(name).Name : _gamma.MakeKey(name).Name;
                    }

                    private static bool HasLocal(EntryKey entry, HashSet<string> alphas, HashSet<string> betas, HashSet<string> gammas) =>
                        entry.Kind switch
                        {
                            KindZero => false,
                            KindAlpha => alphas.Contains(entry.Name),
                            KindBeta => betas.Contains(entry.Name),
                            KindGamma => gammas.Contains(entry.Name),
                            _ => false,
                        };
                }
            }
            """";

        [Fact(DisplayName = "CC-1522")]
        public Task CC1522Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1522",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1522);
    }
}
