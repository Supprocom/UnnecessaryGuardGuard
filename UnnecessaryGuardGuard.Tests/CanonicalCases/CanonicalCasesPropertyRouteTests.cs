using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesPropertyRouteTests
    {
        private const string Source2307 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2307
            {
                // BEGIN_CITED
                public sealed class Box { public string? Name { get; init; } }
                public static class P7a
                {
                    public static int Local()
                    {
                        var box = new Box { Name = "a" };
                        if (box.Name is null) throw new InvalidOperationException("first");
                        typeof(Box).GetProperty(nameof(Box.Name))!.SetValue(box, null);
                        if (box.Name is null) throw new InvalidOperationException("second");   // <- MUST-NOT-FIRE here
                        return box.Name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2307")]
        public Task CC2307Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2307",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2307);

        private const string Source2308 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            namespace CanonicalCase_2308
            {
                // BEGIN_CITED
                public sealed class Box { public Box(string? name) { Name = name; } public string? Name { get; } }
                public static class P7b
                {
                    public static int Param(Box box)
                    {
                        if (box.Name is null) throw new InvalidOperationException("first");
                        typeof(Box).GetField("<Name>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(box, null);
                        if (box.Name is null) throw new InvalidOperationException("second");   // <- MUST-NOT-FIRE here
                        return box.Name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2308")]
        public Task CC2308Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2308",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2308);

        private const string Source2309 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2309
            {
                // BEGIN_CITED
                public sealed class Box
                {
                    public string? Name { get; init; } = "a";
                    public int Own()
                    {
                        if (Name is null) throw new InvalidOperationException("first");
                        typeof(Box).GetProperty(nameof(Name))!.SetValue(this, null);
                        if (Name is null) throw new InvalidOperationException("second");   // <- MUST-NOT-FIRE here
                        return Name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2309")]
        public Task CC2309Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2309",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2309);

        private const string Source2310 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2310
            {
                // BEGIN_CITED
                public sealed class Box { public string? Name { get; init; } }
                public static class P7d
                {
                    private static void Clear(object target) => target.GetType().GetProperty("Name")!.SetValue(target, null);
                    public static int ThroughHelper(Box box)
                    {
                        if (box.Name is null) throw new InvalidOperationException("first");
                        Clear(box);
                        if (box.Name is null) throw new InvalidOperationException("second");   // <- MUST-NOT-FIRE here
                        return box.Name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2310")]
        public Task CC2310Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2310",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2310);

        private const string Source2311 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2311
            {
                // BEGIN_CITED
                public sealed class Box { public string? Name { get; init; } }
                public static class P7twin
                {
                    public static int NoWrite(Box box)
                    {
                        if (box.Name is null) throw new InvalidOperationException("first");
                        if (box.Name is null) throw new InvalidOperationException("second");   // <- MUST-FIRE here
                        return box.Name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2311")]
        public Task CC2311Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2311",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source2311);

        private const string Source2312 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2312
            {
                // BEGIN_CITED
                public sealed class Box { public string? Name { get; init; } }
                public sealed class Other { public string? Title { get; init; } }
                public static class P7e
                {
                    public static int Local(Other other)
                    {
                        var box = new Box { Name = "a" };
                        if (box.Name is null) throw new InvalidOperationException("first");
                        typeof(Other).GetProperty("Title")!.SetValue(other, null);
                        if (box.Name is null) throw new InvalidOperationException("second");   // <- MUST-FIRE here
                        return box.Name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2312")]
        public Task CC2312Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2312",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source2312);

        private const string Source2313 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_2313
            {
                // BEGIN_CITED
                public sealed class Box { public int Size { get; init; } }
                public static class P7int
                {
                    public static int Local()
                    {
                        var box = new Box { Size = 1 };
                        if (box.Size == 0) throw new InvalidOperationException("first");
                        typeof(Box).GetProperty(nameof(Box.Size))!.SetValue(box, 0);
                        if (box.Size == 0) throw new InvalidOperationException("second");   // <- MUST-NOT-FIRE here
                        return box.Size;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2313")]
        public Task CC2313Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2313",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2313);

        private const string Source2314 =
            """"
            #nullable enable
            using System;
            using System.Text.Json;
            namespace CanonicalCase_2314
            {
                // BEGIN_CITED
                public sealed class Box { public string? Name { get; init; } }
                public static class P7json
                {
                    public static int Local()
                    {
                        var box = new Box { Name = "a" };
                        if (box.Name is null) throw new InvalidOperationException("first");
                        JsonSerializerOptions.Default.GetTypeInfo(typeof(Box)).Properties[0].Set!(box, null);
                        if (box.Name is null) throw new InvalidOperationException("second");   // <- MUST-NOT-FIRE here
                        return box.Name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2314")]
        public Task CC2314Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2314",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2314);
    }
}
