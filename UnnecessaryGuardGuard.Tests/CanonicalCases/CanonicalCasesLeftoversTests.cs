using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases and twins for ordered reads, deconstructed records, throw helpers, project kinds and deep inputs.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesLeftoversTests
    {
        // CC-2550: a property pattern orders the member against a number, so the member is no tag.
        private const string Source2550 =
            """"
            #nullable enable

            namespace CanonicalCase_2550
            {
                // BEGIN_CITED
                internal sealed class Box { public const int Large = 8; public int Size { get; set; } }   // <- MUST-FIRE here
                // END_CITED

                internal static class Use
                {
                    public static Box Make() => new Box { Size = Box.Large };

                    public static bool IsLarge(Box box) => box.Size == Box.Large;

                    public static bool Over(Box box) => box is { Size: > 5 };
                }
            }
            """";

        [Fact(DisplayName = "CC-2550")]
        public Task CC2550Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2550", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2550);

        // CC-2551: Twin of CC-2550 — the pattern asks for one value, so the member is a tag.
        private const string Source2551 =
            """"
            #nullable enable

            namespace CanonicalCase_2551
            {
                // BEGIN_CITED
                internal sealed class Box { public const int Large = 8; public int Size { get; set; } }   // <- MUST-NOT-FIRE here
                // END_CITED

                internal static class Use
                {
                    public static Box Make() => new Box { Size = Box.Large };

                    public static bool IsLarge(Box box) => box.Size == Box.Large;

                    public static bool Over(Box box) => box is { Size: 5 };
                }
            }
            """";

        [Fact(DisplayName = "CC-2551")]
        public Task CC2551Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2551", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2551);

        // CC-2552: a member taken out by deconstruction bounds a count.
        private const string Source2552 =
            """"
            #nullable enable

            namespace CanonicalCase_2552
            {
                internal sealed record Plan(int Width, int Height);

                internal static class Use
                {
                    // BEGIN_CITED
                    public const int Standard = 8;   // <- MUST-FIRE here
                    // END_CITED

                    public static Plan Make(int height) => new Plan(Standard, height);

                    public static bool IsStandard(Plan plan) => plan.Width == Standard;

                    public static bool Fits(Plan plan, int count)
                    {
                        var (width, _) = plan;
                        return count < width;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2552")]
        public Task CC2552Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2552", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2552);

        // CC-2553: Twin of CC-2552 — the deconstructed member is only compared for equality.
        private const string Source2553 =
            """"
            #nullable enable

            namespace CanonicalCase_2553
            {
                internal sealed record Plan(int Width, int Height);

                internal static class Use
                {
                    // BEGIN_CITED
                    public const int Standard = 8;   // <- MUST-NOT-FIRE here
                    // END_CITED

                    public static Plan Make(int height) => new Plan(Standard, height);

                    public static bool IsStandard(Plan plan) => plan.Width == Standard;

                    public static bool Fits(Plan plan, int count)
                    {
                        var (width, _) = plan;
                        return count == width;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2553")]
        public Task CC2553Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2553", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2553);

        // CC-2554: a helper that returns when its argument holds, and throws after.
        private const string Source2554 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2554
            {
                internal static class Intake
                {
                    public static void Add(List<int> items, int item)
                    {
                        // BEGIN_CITED
                        Check(items.Count < 100, "full");   // <- MUST-NOT-FIRE here
                        // END_CITED
                        items.Add(item);
                    }

                    private static void Check(bool ok, string message)
                    {
                        if (ok) return;
                        throw new InvalidOperationException(message);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2554")]
        public Task CC2554Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2554", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf, Source2554);

        // CC-2555: Twin of CC-2554 — the helper only keeps the message.
        private const string Source2555 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_2555
            {
                internal static class Intake
                {
                    private static string _last = "";

                    public static void Add(List<int> items, int item)
                    {
                        // BEGIN_CITED
                        Check(items.Count < 100, "full");   // <- MUST-FIRE here
                        // END_CITED
                        items.Add(item);
                    }

                    private static void Check(bool ok, string message)
                    {
                        if (ok) return;
                        _last = message;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2555")]
        public Task CC2555Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2555", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2555);

        // CC-2556: outside a packable project every write of the public record's member is known.
        private const string Source2556 =
            """"
            #nullable enable

            namespace CanonicalCase_2556
            {
                public sealed class ValidItem { }

                public sealed class Result { public Result(ValidItem item) { } public string[] Errors() => []; }

                public sealed record Measured(Result? Result);

                public static class Runner
                {
                    private static Result? Produce(object? item)
                    {
                        if (item is not ValidItem valid) return null;
                        return new Result(valid);
                    }

                    public static void Build(object? item) { _ = new Measured(Produce(item)); }

                    // BEGIN_CITED
                    internal static string[] ErrorsOf(Measured measured) => measured.Result?.Errors() ?? [];   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2556")]
        public Task CC2556Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2556", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoErrorOrWarning, Source2556);

        // CC-2557: Twin of CC-2556 — a packable project, where code outside builds the record too.
        private const string Source2557 =
            """"
            #nullable enable

            namespace CanonicalCase_2557
            {
                public sealed class ValidItem { }

                public sealed class Result { public Result(ValidItem item) { } public string[] Errors() => []; }

                public sealed record Measured(Result? Result);

                public static class Runner
                {
                    private static Result? Produce(object? item)
                    {
                        if (item is not ValidItem valid) return null;
                        return new Result(valid);
                    }

                    public static void Build(object? item) { _ = new Measured(Produce(item)); }

                    // BEGIN_CITED
                    internal static string[] ErrorsOf(Measured measured) => measured.Result?.Errors() ?? [];   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2557")]
        public Task CC2557Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2557", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2557, isPackable: true);

        // CC-2558: past the input depth, a field that a method writes is still an input.
        private const string Source2558 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2558
            {
                internal sealed class Reader
                {
                    private string? _pending;

                    public void Set(string? text) => _pending = text;

                    public void Show()
                    {
                        var a = _pending; var b = a; var c = b; var d = c; var e = d;
                        // BEGIN_CITED
                        if (e == null) return;   // <- MUST-FIRE here
                        // END_CITED
                        Console.WriteLine(e);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2558")]
        public Task CC2558Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2558", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2558);

        // CC-2559: Twin of CC-2558 — only the constructor writes the field.
        private const string Source2559 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2559
            {
                internal sealed class Reader
                {
                    private readonly string? _pending;

                    public Reader(string? text) => _pending = text;

                    public void Show()
                    {
                        var a = _pending; var b = a; var c = b; var d = c; var e = d;
                        // BEGIN_CITED
                        if (e == null) return;   // <- MUST-NOT-FIRE here
                        // END_CITED
                        Console.WriteLine(e);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2559")]
        public Task CC2559Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2559", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2559);
    }
}
