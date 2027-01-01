using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // UGG4002 on an object (rulings JCS-1 to JCS-5): a question that claims no type, and a last case that handles every other type. UGG7001
    // (JCS-7): a record's flag that is set back.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesObjectReadsTests
    {
        // CC-3015: null can be asked of every object.
        private const string Source3015 =
            """"
            #nullable enable

            namespace CanonicalCase_3015
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string IsNull(object? value)
                    {
                        if (value is null)   // <- MUST-NOT-FIRE here
                            return "none";
                        return value.ToString() ?? "";
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3015")]
        public Task CC3015Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3015", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3015);

        // CC-3016: the same test the other way round.
        private const string Source3016 =
            """"
            #nullable enable

            namespace CanonicalCase_3016
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string IsNotNull(object? value)
                    {
                        if (value is not null)   // <- MUST-NOT-FIRE here
                            return value.ToString() ?? "";
                        return "none";
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3016")]
        public Task CC3016Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3016", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3016);

        // CC-3017: every object has GetType().
        private const string Source3017 =
            """"
            #nullable enable

            namespace CanonicalCase_3017
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string TypeName(object value) => value.GetType().Name;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3017")]
        public Task CC3017Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3017", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3017);

        // CC-3018: twin: a null test doesn't check the type the cast claims.
        private const string Source3018 =
            """"
            #nullable enable

            namespace CanonicalCase_3018
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Text(object? value)
                    {
                        if (value is null)
                            return "none";
                        return (string)value;   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3018")]
        public Task CC3018Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3018", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3018);

        // CC-3019: twin: comparing the type is a type test, and another type gets a stand-in.
        private const string Source3019 =
            """"
            #nullable enable

            namespace CanonicalCase_3019
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Text(object value) =>
                        value.GetType() == typeof(string)   // <- MUST-FIRE here
                            ? (string)value
                            : "";
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3019")]
        public Task CC3019Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3019", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3019);

        // CC-3020: the cast behind that test is checked by it: one finding, at the test.
        private const string Source3020 =
            """"
            #nullable enable

            namespace CanonicalCase_3020
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Text(object value) =>
                        value.GetType() == typeof(string)
                            ? (string)value   // <- MUST-NOT-FIRE here
                            : "";
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3020")]
        public Task CC3020Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3020", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3020);

        // CC-3021: the default of the switch throws for every other type.
        private const string Source3021 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3021
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Statement(object? value)
                    {
                        switch (value)   // <- MUST-NOT-FIRE here
                        {
                            case string text:
                                return text;
                            case int number:
                                return $"{number}";
                            default:
                                throw new ArgumentException($"A {value?.GetType().Name ?? "null"} is not supported.", nameof(value));   // <- MUST-NOT-FIRE here
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3021")]
        public Task CC3021Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3021", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3021);

        // CC-3022: the same as an expression.
        private const string Source3022 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3022
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Expression(object? value) => value switch   // <- MUST-NOT-FIRE here
                    {
                        string text => text,
                        int number => $"{number}",
                        _ => throw new ArgumentException($"A {value?.GetType().Name ?? "null"} is not supported.", nameof(value)),   // <- MUST-NOT-FIRE here
                    };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3022")]
        public Task CC3022Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3022", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3022);

        // CC-3023: a chain of patterns whose rest is logged and answered apart.
        private const string Source3023 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3023
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Chain(object? value)
                    {
                        if (value is string text)   // <- MUST-NOT-FIRE here
                            return text;
                        if (value is int number)   // <- MUST-NOT-FIRE here
                            return $"{number}";

                        Console.Error.WriteLine($"A {value?.GetType().Name ?? "null"} is not supported.");   // <- MUST-NOT-FIRE here
                        return "unsupported";
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3023")]
        public Task CC3023Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3023", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3023);

        // CC-3024: the last case uses the value whatever its type is.
        private const string Source3024 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3024
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Format(object? value) => value switch   // <- MUST-NOT-FIRE here
                    {
                        string text => text,
                        byte[] bytes => Convert.ToHexString(bytes),
                        _ => $"{value}",
                    };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3024")]
        public Task CC3024Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3024", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3024);

        // CC-3025: twin: the last case returns what a handled case can return.
        private const string Source3025 =
            """"
            #nullable enable

            namespace CanonicalCase_3025
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int SameAsHandled(object? value) => value switch   // <- MUST-FIRE here
                    {
                        string text => text.Length,
                        int number => number,
                        _ => 0,
                    };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3025")]
        public Task CC3025Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3025", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3025);

        // CC-3026: twin: nothing is done for another type.
        private const string Source3026 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_3026
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static List<string> NoLastCase(object? value)
                    {
                        var found = new List<string>();
                        if (value is string text)   // <- MUST-FIRE here
                            found.Add(text);
                        else if (value is int number)   // <- MUST-FIRE here
                            found.Add($"{number}");
                        return found;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3026")]
        public Task CC3026Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3026", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3026);

        // CC-3027: twin: a cast that nothing checks.
        private const string Source3027 =
            """"
            #nullable enable

            namespace CanonicalCase_3027
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Cast(object? value) => (string)value!;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3027")]
        public Task CC3027Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3027", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3027);

        // CC-3028: twin: null is no throw and no trace, and nobody sees what the callers do with it.
        private const string Source3028 =
            """"
            #nullable enable

            namespace CanonicalCase_3028
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int? Distinct(object? value) => value switch   // <- MUST-FIRE here
                    {
                        string text => text.Length,
                        int number => number,
                        _ => null,
                    };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3028")]
        public Task CC3028Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3028", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3028);

        // CC-3029: every caller of the private method does something of its own for the answer that stands for every other type.
        private const string Source3029 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3029
            {
                // BEGIN_CITED
                public static class Host
                {
                    private enum Kind { Text, Number, Unknown }

                    private static Kind Classify(object? value)
                    {
                        switch (value)   // <- MUST-NOT-FIRE here
                        {
                            case string:
                                return Kind.Text;
                            case int:
                                return Kind.Number;
                            default:
                                return Kind.Unknown;
                        }
                    }

                    public static string NameOf(object? value) => Classify(value) switch
                    {
                        Kind.Text => "text",
                        Kind.Number => "number",
                        _ => throw new ArgumentException("This kind is not supported.", nameof(value)),
                    };

                    public static void Print(object? value)
                    {
                        if (Classify(value) == Kind.Unknown)
                        {
                            Console.Error.WriteLine("This kind is not supported.");
                            return;
                        }

                        Console.WriteLine($"{value}");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3029")]
        public Task CC3029Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3029", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3029);

        // CC-3030: twin: one caller passes over that answer in silence.
        private const string Source3030 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3030
            {
                // BEGIN_CITED
                public static class Host
                {
                    private enum Kind { Text, Number, Unknown }

                    private static Kind Classify(object? value)
                    {
                        switch (value)   // <- MUST-FIRE here
                        {
                            case string:
                                return Kind.Text;
                            case int:
                                return Kind.Number;
                            default:
                                return Kind.Unknown;
                        }
                    }

                    public static string NameOf(object? value) => Classify(value) switch
                    {
                        Kind.Text => "text",
                        Kind.Number => "number",
                        _ => throw new ArgumentException("This kind is not supported.", nameof(value)),
                    };

                    public static void Print(object? value)
                    {
                        if (Classify(value) == Kind.Unknown)
                            return;

                        Console.WriteLine($"{value}");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3030")]
        public Task CC3030Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3030", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3030);

        // CC-3031: the other side compares the values whatever their types are.
        private const string Source3031 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3031
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Same(object? left, object? right) =>
                        left is byte[] one && right is byte[] other ? one.AsSpan().SequenceEqual(other) : Equals(left, right);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3031")]
        public Task CC3031Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3031", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3031);

        // CC-3032: the other side formats the value whatever its type is.
        private const string Source3032 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3032
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Text(object value) => value is byte[] bytes ? Convert.ToHexString(bytes) : $"{value}";   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3032")]
        public Task CC3032Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3032", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3032);

        // CC-3033: twin: the other side is a stand-in.
        private const string Source3033 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3033
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Text(object value) => value is byte[] bytes ? Convert.ToHexString(bytes) : "";   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3033")]
        public Task CC3033Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3033", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3033);

        // CC-3034: a JsonObject is one already: taking a member out and counting claim no type.
        private const string Source3034 =
            """"
            #nullable enable
            using System.Text.Json.Nodes;

            namespace CanonicalCase_3034
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Take(JsonObject target, string name)
                    {
                        target.Remove(name);   // <- MUST-NOT-FIRE here
                        return target.Count;   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3034")]
        public Task CC3034Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3034", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3034);

        // CC-3035: every token has a position, a depth and a type.
        private const string Source3035 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;

            namespace CanonicalCase_3035
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string Where(byte[] json)
                    {
                        var reader = new Utf8JsonReader(json);
                        return reader.Read() ? $"{reader.TokenStartIndex} {reader.CurrentDepth} {reader.TokenType}" : throw new JsonException();   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3035")]
        public Task CC3035Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3035", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3035);

        // CC-3036: `is var` fits everything.
        private const string Source3036 =
            """"
            #nullable enable

            namespace CanonicalCase_3036
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool Any(object? value) => value is var same && same != null;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3036")]
        public Task CC3036Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3036", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass4, Source3036);

        // CC-3037: twin: the member may be missing or of another type.
        private const string Source3037 =
            """"
            #nullable enable
            using System.Text.Json.Nodes;

            namespace CanonicalCase_3037
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static int Number(JsonObject target) => target["a"]!.GetValue<int>();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3037")]
        public Task CC3037Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3037", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3037);

        // CC-3038: twin: nothing tests the token that is read.
        private const string Source3038 =
            """"
            #nullable enable
            using System.Text.Json;

            namespace CanonicalCase_3038
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static string? First(byte[] json)
                    {
                        var reader = new Utf8JsonReader(json);
                        reader.Read();
                        return reader.GetString();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3038")]
        public Task CC3038Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3038", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3038);

        // CC-3039: a wrong type gets the answer a right one can get too.
        private const string Source3039 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_3039
            {
                // BEGIN_CITED
                public static class Host
                {
                    public static bool HasMarker(object? value) => value switch   // <- MUST-FIRE here
                    {
                        string text => text.Contains('#', StringComparison.Ordinal),
                        char character => character == '#',
                        _ => false,
                    };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3039")]
        public Task CC3039Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3039", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightUntypedReadError, Source3039);

        // CC-3040: a flag that one method sets and another sets back is a state.
        private const string Source3040 =
            """"
            #nullable enable

            namespace CanonicalCase_3040
            {
                // BEGIN_CITED
                public static class Host
                {
                    public sealed record Entry(string Name, bool Pending);

                    public static Entry Begin(Entry entry) => entry with { Pending = true };   // <- MUST-NOT-FIRE here

                    public static Entry Finish(Entry entry) => entry with { Pending = false };

                    public static string Show(Entry entry) => entry.Pending ? $"{entry.Name} (pending)" : entry.Name;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3040")]
        public Task CC3040Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3040", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source3040);

        // CC-3041: twin: nothing ever sets it back.
        private const string Source3041 =
            """"
            #nullable enable

            namespace CanonicalCase_3041
            {
                // BEGIN_CITED
                public static class Host
                {
                    public sealed record Entry(string Name, bool Pending);

                    public static Entry Begin(Entry entry) => entry with { Pending = true };   // <- MUST-FIRE here

                    public static string Show(Entry entry) => entry.Pending ? $"{entry.Name} (pending)" : entry.Name;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3041")]
        public Task CC3041Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3041", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3041);
    }
}
