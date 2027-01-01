using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases for Informations that become definite where the fact can be proven (CC-2470 through CC-2489).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesDefiniteAnswersTests
    {
        // CC-2470: the refusal's value is the method's answer.
        private const string Source2470 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2470
            {
                // BEGIN_CITED
                public static class Numbers
                {
                    public static bool IsPositive(int x) { if (x <= 0) return false; return true; }   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2470")]
        public Task CC2470Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2470", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2470);

        // CC-2471: twin: the skipped code reads the tested input, and the caller can't tell the failure from an answer.
        private const string Source2471 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2471
            {
                // BEGIN_CITED
                public static class Numbers
                {
                    public static int Count(string? path) { if (path is null) return 0; return Read(path); }   // <- MUST-FIRE here
                    private static int Read(string path) => path.Length;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2471")]
        public Task CC2471Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2471", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2471);

        // CC-2472: a fallback handed to string.Equals is only compared.
        private const string Source2472 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2472
            {
                // BEGIN_CITED
                public static class Names
                {
                    public static bool IsA(string? name) => string.Equals(name ?? "none", "a", StringComparison.Ordinal);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2472")]
        public Task CC2472Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2472", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2472);

        // CC-2473: twin of CC-2472: the fallback is handed to an interface, whose body is not known.
        private const string Source2473 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2473
            {
                // BEGIN_CITED
                public interface IMatcher { bool Equals(string left, string right); }
                public static class Names
                {
                    public static bool IsA(IMatcher matcher, string? name) => matcher.Equals(name ?? "none", "a");   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2473")]
        public Task CC2473Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2473", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2473);

        // CC-2474: a fallback that goes into a tuple is followed there and printed.
        private const string Source2474 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2474
            {
                // BEGIN_CITED
                public static class Names
                {
                    public static void Show(string? name)
                    {
                        var pair = (name ?? "none", 1);   // <- MUST-NOT-FIRE here
                        Console.WriteLine(pair.Item1);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2474")]
        public Task CC2474Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2474", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2474);

        // CC-2475: twin of CC-2474: the reader of the tuple takes the fallback for a real value.
        private const string Source2475 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2475
            {
                // BEGIN_CITED
                public static class Names
                {
                    public static int Measure(string? name)
                    {
                        var (text, _) = (name ?? "none", 1);   // <- MUST-FIRE here
                        return text.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2475")]
        public Task CC2475Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2475", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2475);

        // CC-2476: every write of the property is known, and null comes only from a return behind a type test.
        private const string Source2476 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2476
            {
                // BEGIN_CITED
                internal sealed class ValidItem { }
                internal sealed class Result { public string[] Errors() => new[] { "x" }; }
                internal sealed record Measured(Result? Result);
                internal static class Runner
                {
                    private static Result? Produce(object? item) { if (item is not ValidItem) return null; return new Result(); }
                    internal static Measured Build(object? item) => new Measured(Produce(item));
                    internal static string[] ErrorsOf(Measured measured) => measured.Result?.Errors() ?? [];   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2476")]
        public Task CC2476Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2476", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2476);

        // CC-2477: twin of CC-2476: one write passes null itself, so it stays an Information.
        private const string Source2477 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2477
            {
                // BEGIN_CITED
                internal sealed class ValidItem { }
                internal sealed class Result { public string[] Errors() => new[] { "x" }; }
                internal sealed record Measured(Result? Result);
                internal static class Runner
                {
                    private static Result? Produce(object? item) { if (item is not ValidItem) return null; return new Result(); }
                    internal static Measured Build(object? item) => new Measured(Produce(item));
                    internal static Measured Empty() => new Measured(null);
                    internal static string[] ErrorsOf(Measured measured) => measured.Result?.Errors() ?? [];   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2477")]
        public Task CC2477Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2477", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2477);

        // CC-2478: the type is read and written with the same serializer, so it is a stored record.
        private const string Source2478 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2478
            {
                // BEGIN_CITED
                public sealed class Saved
                {
                    public int Step { get; }
                    public Saved(int step = 4) { Step = step; }   // <- MUST-NOT-FIRE here
                }
                public static class Store
                {
                    public static Saved? Read(string json) => System.Text.Json.JsonSerializer.Deserialize<Saved>(json);
                    public static string Write(Saved saved) => System.Text.Json.JsonSerializer.Serialize(saved);
                    public static void Wait(Saved saved) => System.Threading.Thread.Sleep(saved.Step);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2478")]
        public Task CC2478Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2478", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2478);

        // CC-2479: twin of CC-2478: the type is only read, so the default stays an Information.
        private const string Source2479 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2479
            {
                // BEGIN_CITED
                public sealed class Saved
                {
                    public int Step { get; }
                    public Saved(int step = 4) { Step = step; }   // <- MUST-FIRE here
                }
                public static class Store
                {
                    public static Saved? Read(string json) => System.Text.Json.JsonSerializer.Deserialize<Saved>(json);
                    public static void Wait(Saved saved) => System.Threading.Thread.Sleep(saved.Step);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2479")]
        public Task CC2479Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2479", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass7, Source2479);

        // CC-2480: a skip tested past the input depth whose code, read to its end, uses no input.
        private const string Source2480 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2480
            {
                // BEGIN_CITED
                public sealed class Worker
                {
                    private int _state;
                    public void Run(int[] items)
                    {
                        var a = Environment.TickCount;
                        var b = a;
                        var c = b;
                        var d = c;
                        var e = d;
                        var f = e;
                        if (f == 0) return;   // <- MUST-NOT-FIRE here
                        _state = 1;
                    }
                    public int State => _state;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2480")]
        public Task CC2480Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2480", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2480);

        // CC-2481: twin of CC-2480: read to its end, the tested value comes from a parameter.
        private const string Source2481 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2481
            {
                // BEGIN_CITED
                public sealed class Worker
                {
                    private int _state;
                    public void Run(int[] items)
                    {
                        var a = items[0];
                        var b = a;
                        var c = b;
                        var d = c;
                        var e = d;
                        var f = e;
                        if (f == 0) return;   // <- MUST-FIRE here
                        _state = 1;
                    }
                    public int State => _state;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2481")]
        public Task CC2481Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2481", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2481);

        // CC-2482: every place that creates the type is in a project that is not packed, and it checks. The constructor is private and its
        // one caller refuses more than 100, so the later test is never true; it is not a value that can be made from outside.
        private const string Source2482 =
            """"
            #nullable enable
            using System;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Method)]
                public sealed class GuardBoundaryAttribute : Attribute { }
            }
            namespace CanonicalCase_2482
            {
                // BEGIN_CITED
                public sealed class Widget
                {
                    public int Limit { get; }
                    private Widget(int limit) { Limit = limit; }
                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit) { if (limit > 100) throw new ArgumentOutOfRangeException(nameof(limit)); return new Widget(limit); }
                }
                public static class Use
                {
                    public static void Check(Widget widget)
                    {
                        if (widget.Limit > 100) throw new InvalidOperationException();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2482")]
        public Task CC2482Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2482", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class1NeverTrue, Source2482);

        // CC-2483: twin of CC-2482: the place that creates the type does not check.
        private const string Source2483 =
            """"
            #nullable enable
            using System;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Method)]
                public sealed class GuardBoundaryAttribute : Attribute { }
            }
            namespace CanonicalCase_2483
            {
                // BEGIN_CITED
                public sealed class Widget
                {
                    public int Limit { get; }
                    private Widget(int limit) { Limit = limit; }
                    [UnnecessaryGuardGuard.GuardBoundary]
                    public static Widget Make(int limit) { return new Widget(limit); }
                }
                public static class Use
                {
                    public static void Check(Widget widget)
                    {
                        if (widget.Limit > 100) throw new InvalidOperationException();   // <- MUST-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2483")]
        public Task CC2483Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2483", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class1Or2ImpliedError, Source2483);

        // CC-2484: a contract that holds through more helpers than the default depth.
        private const string Source2484 =
            """"
            #nullable enable
            using System;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter)]
                public sealed class PropagatesNonFiniteAttribute : Attribute { }
            }
            namespace CanonicalCase_2484
            {
                // BEGIN_CITED
                internal interface I { double M([UnnecessaryGuardGuard.PropagatesNonFinite] double x); }
                internal sealed class Impl : I
                {
                    public double M(double x) => H1(x);   // <- MUST-NOT-FIRE here
                    private static double H1(double x) => H2(x);
                    private static double H2(double x) => H3(x);
                    private static double H3(double x) => H4(x);
                    private static double H4(double x) => H5(x);
                    private static double H5(double x) => H6(x);
                    private static double H6(double x) => H7(x);
                    private static double H7(double x) => H8(x);
                    private static double H8(double x) => H9(x);
                    private static double H9(double x) => H10(x);
                    private static double H10(double x) => x;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2484")]
        public Task CC2484Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2484", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity, Source2484);

        // CC-2485: twin of CC-2484: the contract is broken past the default depth.
        private const string Source2485 =
            """"
            #nullable enable
            using System;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter)]
                public sealed class PropagatesNonFiniteAttribute : Attribute { }
            }
            namespace CanonicalCase_2485
            {
                // BEGIN_CITED
                internal interface I { double M([UnnecessaryGuardGuard.PropagatesNonFinite] double x); }
                internal sealed class Impl : I
                {
                    public double M(double x) => H1(x);   // <- MUST-FIRE here
                    private static double H1(double x) => H2(x);
                    private static double H2(double x) => H3(x);
                    private static double H3(double x) => H4(x);
                    private static double H4(double x) => H5(x);
                    private static double H5(double x) => H6(x);
                    private static double H6(double x) => H7(x);
                    private static double H7(double x) => H8(x);
                    private static double H8(double x) => H9(x);
                    private static double H9(double x) => H10(x);
                    private static double H10(double x) => x > 0 ? x : 0.0;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2485")]
        public Task CC2485Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2485", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class6PropagatesNonFinite, Source2485);

        // CC-2486: a count whose only reader is a branch that neither throws, logs nor prints is no trace.
        private const string Source2486 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2486
            {
                // BEGIN_CITED
                public sealed class Reader
                {
                    private int _skipped;
                    private int _state;
                    public void Run(int[] items)
                    {
                        foreach (var item in items)
                        {
                            if (item < 0) { _skipped++; continue; }   // <- MUST-FIRE here
                            Console.WriteLine(item);
                        }

                        if (_skipped > 0) _state = 1;
                    }
                    public int State => _state;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2486")]
        public Task CC2486Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2486", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2486);

        // CC-2487: past the limit of callers, every caller passes a value from configuration.
        private const string Source2487 =
            """"
            #nullable enable
            using System;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class)]
                public sealed class ConfigurationAttribute : Attribute { }
            }
            namespace CanonicalCase_2487
            {
                // BEGIN_CITED
                [UnnecessaryGuardGuard.Configuration]
                internal sealed class WaitSettings { public int WaitMs { get; set; } }
                internal static class Waiter
                {
                    public static void Run(WaitSettings settings) => W1(settings.WaitMs);
                    private static void W1(int ms) => W2(ms);
                    private static void W2(int ms) => W3(ms);
                    private static void W3(int ms) => W4(ms);
                    private static void W4(int ms) => W5(ms);
                    private static void W5(int ms) => W6(ms);
                    private static void W6(int ms) => W7(ms);
                    private static void W7(int ms) => W8(ms);
                    private static void W8(int ms) => W9(ms);
                    private static void W9(int ms) => W10(ms);
                    private static void W10(int ms) => System.Threading.Thread.Sleep(ms);   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2487")]
        public Task CC2487Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2487", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity, Source2487);

        // CC-2488: twin of CC-2487: past the limit of callers, one passes a literal that ends the wait.
        private const string Source2488 =
            """"
            #nullable enable
            using System;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class)]
                public sealed class ConfigurationAttribute : Attribute { }
            }
            namespace CanonicalCase_2488
            {
                // BEGIN_CITED
                [UnnecessaryGuardGuard.Configuration]
                internal sealed class WaitSettings { public int WaitMs { get; set; } }
                internal static class Waiter
                {
                    public static void Run(WaitSettings settings) => W1(5000);   // <- MUST-FIRE here
                    private static void W1(int ms) => W2(ms);
                    private static void W2(int ms) => W3(ms);
                    private static void W3(int ms) => W4(ms);
                    private static void W4(int ms) => W5(ms);
                    private static void W5(int ms) => W6(ms);
                    private static void W6(int ms) => W7(ms);
                    private static void W7(int ms) => W8(ms);
                    private static void W8(int ms) => W9(ms);
                    private static void W9(int ms) => W10(ms);
                    private static void W10(int ms) => System.Threading.Thread.Sleep(ms);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2488")]
        public Task CC2488Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2488", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.RightLimitError, Source2488);

        // CC-2489: the way in is resolved and does write the value, so the guard is needed and nothing is said.
        private const string Source2489 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2489
            {
                // BEGIN_CITED
                public sealed class Box { public string? Name { get; init; } }
                public static class Use
                {
                    public static int Read()
                    {
                        var box = new Box { Name = "a" };
                        typeof(Box).GetProperty(nameof(Box.Name))!.SetValue(box, null);
                        if (box.Name is null) throw new InvalidOperationException("no name");   // <- MUST-NOT-FIRE here
                        return box.Name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2489")]
        public Task CC2489Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2489", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity, Source2489);

        // CC-2573: twin of CC-2481: the skipped work reads the array too, so the zero may leave it nothing to do.
        private const string Source2573 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2573
            {
                // BEGIN_CITED
                public sealed class Worker
                {
                    private int _state;
                    public void Run(int[] items)
                    {
                        var a = items[0];
                        var b = a;
                        var c = b;
                        var d = c;
                        var e = d;
                        var f = e;
                        if (f == 0) return;   // <- MUST-FIRE here
                        _state = items.Length;
                    }
                    public int State => _state;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2573")]
        public Task CC2573Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2573", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2573);

        // CC-2574: twin of CC-2486: the field is the position another method reads on from, so moving it on is the branch's own work.
        private const string Source2574 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2574
            {
                // BEGIN_CITED
                public sealed class Reader
                {
                    private int _skipped;
                    private int _state;
                    public void Run(int[] items)
                    {
                        foreach (var item in items)
                        {
                            if (item < 0) { _skipped++; continue; }   // <- MUST-FIRE here
                            Console.WriteLine(item);
                        }

                        _state = items[_skipped];
                    }
                    public int State => _state;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2574")]
        public Task CC2574Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2574", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2574);
    }
}
