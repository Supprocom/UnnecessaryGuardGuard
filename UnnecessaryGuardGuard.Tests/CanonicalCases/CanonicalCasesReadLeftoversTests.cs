using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases and twins for values replaced after their test, public wrappers and numbers added in a check.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesReadLeftoversTests
    {
        // CC-2754: 64 added to the measured count is a limit of its own, whatever the sum is compared with.
        private const string Source2754 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2754
            {
                internal sealed class Mailbox
                {
                    private static readonly int Capacity = int.Parse(Environment.GetEnvironmentVariable("CAPACITY")!);
                    private readonly Queue<string> _queued = new();

                    // BEGIN_CITED
                    public bool Post(string message)
                    {
                        if (_queued.Count + 64 > Capacity) return false;   // <- MUST-FIRE here
                        _queued.Enqueue(message);
                        return true;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2754")]
        public Task CC2754Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2754", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2754);

        // CC-2943: twin of CC-2754: the count is compared as it is, so the check writes no limit.
        private const string Source2943 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2943
            {
                internal sealed class Mailbox
                {
                    private static readonly int Capacity = int.Parse(Environment.GetEnvironmentVariable("CAPACITY")!);
                    private readonly Queue<string> _queued = new();

                    // BEGIN_CITED
                    public bool Post(string message)
                    {
                        if (_queued.Count >= Capacity) return false;   // <- MUST-NOT-FIRE here
                        _queued.Enqueue(message);
                        return true;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2943")]
        public Task CC2943Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2943", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2943);

        // CC-2944: as CC-2754, with a constant on the left side of the comparison.
        private const string Source2944 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2944
            {
                internal sealed class Mailbox
                {
                    private const int Capacity = int.MaxValue;
                    private readonly Queue<string> _queued = new();

                    // BEGIN_CITED
                    public bool Post(string message)
                    {
                        if (Capacity < _queued.Count + 64) return false;   // <- MUST-FIRE here
                        _queued.Enqueue(message);
                        return true;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2944")]
        public Task CC2944Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2944", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2944);

        // CC-2795: a deconstruction replaces the tested value, so the test says nothing of what is read.
        private const string Source2795 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2795
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value, JsonElement other)
                    {
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        int count;
                        (value, count) = (other, 0);
                        return value.GetString() + count;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2795")]
        public Task CC2795Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2795", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2795);

        // CC-2940: twin of CC-2795: the deconstruction replaces the other value, and the tested one is read.
        private const string Source2940 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2940
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value, JsonElement other)
                    {
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        int count;
                        (other, count) = (value, 0);
                        return value.GetString() + count;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2940")]
        public Task CC2940Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2940", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2940);

        // CC-2797: the local function replaces the tested value where it is called, between the test and the read.
        private const string Source2797 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2797
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value, JsonElement other)
                    {
                        void Replace() => value = other;
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        Replace();
                        return value.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2797")]
        public Task CC2797Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2797", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2797);

        // CC-2941: twin of CC-2797: the local function replaces the other value.
        private const string Source2941 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2941
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value, JsonElement other)
                    {
                        void Replace() => other = value;
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        Replace();
                        return value.GetString();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2941")]
        public Task CC2941Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2941", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2941);

        // CC-2798: code outside can call the public method with any kind, so the one call here does not settle its read.
        private const string Source2798 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2798
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Raw(JsonElement value) => value.GetString();   // <- MUST-FIRE here

                    public static string? Checked(JsonElement value) =>
                        value.ValueKind == JsonValueKind.String ? Raw(value) : throw new InvalidOperationException();
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2798")]
        public Task CC2798Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2798", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2798);

        // CC-2942: twin of CC-2798: the method is private, so the call here, which tests the kind, is every call.
        private const string Source2942 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2942
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static string? Raw(JsonElement value) => value.GetString();   // <- MUST-NOT-FIRE here

                    public static string? Checked(JsonElement value) =>
                        value.ValueKind == JsonValueKind.String ? Raw(value) : throw new InvalidOperationException();
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2942")]
        public Task CC2942Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2942", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2942);
    }
}
