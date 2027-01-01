using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A kind test answers a read only while control has passed it and the value read is still the value tested.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSameValueReadTests
    {
        // CC-2690: an iterator goes on after a yield return, so the read is reached without the test having passed.
        private const string Source2690 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2690
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static IEnumerable<int> Count(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.Array)
                        {
                            Console.WriteLine("not a list");
                            yield return -1;
                        }

                        yield return value.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2690")]
        public Task CC2690Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2690", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2690);

        // CC-2860: twin of CC-2690: a yield break leaves the iterator, so only a list reaches the read.
        private const string Source2860 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            namespace CanonicalCase_2860
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static IEnumerable<int> Count(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.Array)
                        {
                            Console.WriteLine("not a list");
                            yield break;
                        }

                        yield return value.GetArrayLength();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2860")]
        public Task CC2860Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2860", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2860);

        // CC-2691: a kind kept in a local that nothing writes is the value's kind for as long as the value stays.
        private const string Source2691 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2691
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        var kind = value.ValueKind;   // <- MUST-NOT-FIRE here
                        if (kind != JsonValueKind.Array) throw new InvalidOperationException();
                        return value.GetArrayLength();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2691")]
        public Task CC2691Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2691", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2691);

        // CC-2861: twin of CC-2691: the local is written after the value's kind is put in it, so testing it says nothing about the value.
        private const string Source2861 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2861
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        var kind = value.ValueKind;
                        kind = JsonValueKind.Array;
                        if (kind != JsonValueKind.Array) throw new InvalidOperationException();
                        return value.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2861")]
        public Task CC2861Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2861", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2861);

        // CC-2692: a call of a method that does not return leaves the method, as a throw does.
        private const string Source2692 =
            """"
            #nullable enable
            using System;
            using System.Diagnostics.CodeAnalysis;
            using System.Text.Json;
            namespace CanonicalCase_2692
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.Array)
                        {
                            Refuse();
                        }

                        return value.GetArrayLength();   // <- MUST-NOT-FIRE here
                    }

                    [DoesNotReturn]
                    private static void Refuse() => throw new InvalidOperationException();
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2692")]
        public Task CC2692Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2692", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2692);

        // CC-2862: twin of CC-2692: the method returns, so the read is reached by a value of any kind.
        private const string Source2862 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2862
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        if (value.ValueKind != JsonValueKind.Array)
                        {
                            Refuse();
                        }

                        return value.GetArrayLength();   // <- MUST-FIRE here
                    }

                    private static void Refuse() => Console.WriteLine("not a list");
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2862")]
        public Task CC2862Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2862", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2862);

        // CC-2693: the arm is taken only by a value that matches its property pattern, which names the kind.
        private const string Source2693 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2693
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value) => value switch
                    {
                        { ValueKind: JsonValueKind.Array } => value.GetArrayLength(),   // <- MUST-NOT-FIRE here
                        _ => throw new InvalidOperationException(),
                    };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2693")]
        public Task CC2693Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2693", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2693);

        // CC-2863: twin of CC-2693: the pattern names another kind than the read needs.
        private const string Source2863 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2863
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value) => value switch
                    {
                        { ValueKind: JsonValueKind.Object } => value.GetArrayLength(),   // <- MUST-FIRE here
                        _ => throw new InvalidOperationException(),
                    };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2863")]
        public Task CC2863Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2863", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2863);

        // CC-2694: a deconstruction writes every variable of its target.
        private const string Source2694 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2694
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value, JsonElement other)
                    {
                        if (value.ValueKind != JsonValueKind.Array) throw new InvalidOperationException();
                        (value, other) = (other, value);
                        return value.GetArrayLength() + other.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2694")]
        public Task CC2694Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2694", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2694);

        // CC-2864: twin of CC-2694: the deconstruction writes other variables than the one read.
        private const string Source2864 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2864
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value, JsonElement other)
                    {
                        if (value.ValueKind != JsonValueKind.Array) throw new InvalidOperationException();
                        int count;
                        (other, count) = (value, 0);
                        return value.GetArrayLength() + count;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2864")]
        public Task CC2864Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2864", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2864);

        // CC-2695: a variable that a local function writes can be changed by a call.
        private const string Source2695 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2695
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement first, JsonElement other)
                    {
                        var value = first;
                        if (value.ValueKind != JsonValueKind.Array) throw new InvalidOperationException();
                        Replace();
                        return value.GetArrayLength();   // <- MUST-FIRE here

                        void Replace() => value = other;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2695")]
        public Task CC2695Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2695", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2695);

        // CC-2865: twin of CC-2695: the local function does not write the variable.
        private const string Source2865 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2865
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement first)
                    {
                        var value = first;
                        if (value.ValueKind != JsonValueKind.Array) throw new InvalidOperationException();
                        Report();
                        return value.GetArrayLength();   // <- MUST-NOT-FIRE here

                        void Report() => Console.WriteLine("counting");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2865")]
        public Task CC2865Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2865", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2865);

        // CC-2698: Any() asks whether a reason was stored, as Count > 0 does.
        private const string Source2698 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Text.Json;
            namespace CanonicalCase_2698
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.Array) problems.Add("The list is not an array.");   // <- MUST-NOT-FIRE here
                        if (problems.Any()) throw new ArgumentException(string.Join(" ", problems), nameof(value));
                        return value.GetArrayLength();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2698")]
        public Task CC2698Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2698", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2698);

        // CC-2866: twin of CC-2698: the code stops where no reason was stored, so a value that has one goes on to the read.
        private const string Source2866 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_2866
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Count(JsonElement value)
                    {
                        var problems = new List<string>();
                        if (value.ValueKind != JsonValueKind.Array) problems.Add("The list is not an array.");
                        if (!problems.Any()) throw new ArgumentException("Nothing to report.", nameof(value));
                        return value.GetArrayLength();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2866")]
        public Task CC2866Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2866", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2866);

        // CC-2791: the test is of a field of one object and the read of that field of another.
        private const string Source2791 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2791
            {
                // BEGIN_CITED
                public sealed class Box
                {
                    public readonly JsonElement Value;

                    public Box(JsonElement value) => Value = value;

                    public static string? Text(Box first, Box second)
                    {
                        if (first.Value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        return second.Value.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2791")]
        public Task CC2791Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2791", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2791);

        // CC-2867: twin of CC-2791: the read is of the object that was tested.
        private const string Source2867 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2867
            {
                // BEGIN_CITED
                public sealed class Box
                {
                    public readonly JsonElement Value;

                    public Box(JsonElement value) => Value = value;

                    public static string? Text(Box first)
                    {
                        if (first.Value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        return first.Value.GetString();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2867")]
        public Task CC2867Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2867", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2867);

        // CC-2871: twin of CC-2867: the variable the field hangs on is written between the test and the read.
        private const string Source2871 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2871
            {
                // BEGIN_CITED
                public sealed class Box
                {
                    public readonly JsonElement Value;

                    public Box(JsonElement value) => Value = value;

                    public static string? Text(Box first, Box second)
                    {
                        if (first.Value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        first = second;
                        return first.Value.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2871")]
        public Task CC2871Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2871", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2871);

        // CC-2792: a goto case enters a section with a value of another kind than its labels name.
        private const string Source2792 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2792
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static string? Text(JsonElement value)
                    {
                        switch (value.ValueKind)
                        {
                            case JsonValueKind.Number:
                                goto case JsonValueKind.String;
                            case JsonValueKind.String:
                                return value.GetString();   // <- MUST-FIRE here
                            default:
                                throw new InvalidOperationException();
                        }
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2792")]
        public Task CC2792Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2792", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2792);

        // CC-2868: twin of CC-2792: the goto leads to the default section, not to the one that reads.
        private const string Source2868 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2868
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value)
                    {
                        switch (value.ValueKind)
                        {
                            case JsonValueKind.Number:
                                goto default;
                            case JsonValueKind.String:
                                return value.GetString();   // <- MUST-NOT-FIRE here
                            default:
                                throw new InvalidOperationException();
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2868")]
        public Task CC2868Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2868", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2868);

        // CC-2796: a break leaves its loop only, and control goes on from there to the read.
        private const string Source2796 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2796
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static string? Text(JsonElement value, JsonElement other, bool[] flags)
                    {
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        foreach (var flag in flags)
                        {
                            if (flag)
                            {
                                value = other;
                                break;
                            }
                        }

                        return value.GetString();   // <- MUST-FIRE here
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2796")]
        public Task CC2796Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2796", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2796);

        // CC-2869: twin of CC-2796: the path that writes the variable returns, so it never gets to the read.
        private const string Source2869 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2869
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value, JsonElement other, bool[] flags)
                    {
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        foreach (var flag in flags)
                        {
                            if (flag)
                            {
                                value = other;
                                return null;
                            }
                        }

                        return value.GetString();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2869")]
        public Task CC2869Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2869", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2869);

        // CC-2803: a throw that a catch here takes does not leave the method, so the write before it reaches the read.
        private const string Source2803 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2803
            {
                public static class Host
                {
                // BEGIN_CITED
                    public static string? Text(JsonElement value, JsonElement other, bool replace)
                    {
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        try
                        {
                            if (replace)
                            {
                                value = other;
                                throw new FormatException();
                            }
                        }
                        catch (FormatException e)
                        {
                            Console.WriteLine(e.Message);
                        }

                        return value.GetString();   // <- MUST-FIRE here
                    }
                // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2803")]
        public Task CC2803Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2803", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source2803);

        // CC-2870: twin of CC-2803: the catch throws on, so the path that writes the variable never gets to the read.
        private const string Source2870 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2870
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? Text(JsonElement value, JsonElement other, bool replace)
                    {
                        if (value.ValueKind != JsonValueKind.String) throw new InvalidOperationException();
                        try
                        {
                            if (replace)
                            {
                                value = other;
                                throw new FormatException();
                            }
                        }
                        catch (FormatException e)
                        {
                            Console.WriteLine(e.Message);
                            throw;
                        }

                        return value.GetString();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2870")]
        public Task CC2870Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2870", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source2870);
    }
}
