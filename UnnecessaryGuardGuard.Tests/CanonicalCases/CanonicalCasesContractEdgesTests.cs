using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Edge cases for range and propagation contracts, each paired with a twin that keeps its finding or stays silent.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesContractEdgesTests
    {
        // CC-2315: LibraryBase.M comes from a referenced assembly and returns 0, so I.M's return range is not a fact.
        private const string Library2315 =
            """"
            public class LibraryBase
            {
                public int M() => 0;
            }
            """";

        private const string Source2315 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_2315
            {
                // BEGIN_CITED
                internal interface I
                {
                    [return: InRange(1, 5)] int M();
                }

                internal sealed class D : LibraryBase, I { }

                public static class Entry
                {
                    private static int Read(I i)
                    {
                        var value = i.M();
                        if (value < 1)   // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException();
                        return value;
                    }

                    public static int Run() => Read(new D());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2315")]
        public Task CC2315Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2315",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2315,
                libraries: new[] { Library2315 });

        // CC-2316: Twin of CC-2315 — I.M is implemented directly in source returning 3, so its return range stays a fact.
        private const string Source2316 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_2316
            {
                // BEGIN_CITED
                internal interface I
                {
                    [return: InRange(1, 5)] int M();
                }

                internal sealed class D : I
                {
                    public int M() => 3;
                }

                public static class Entry
                {
                    private static int Read(I i)
                    {
                        var value = i.M();
                        if (value < 1)   // <- MUST-FIRE here
                            throw new InvalidOperationException();
                        return value;
                    }

                    public static int Run() => Read(new D());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2316")]
        public Task CC2316Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2316",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source2316);

        // CC-2317: I.M marks x with [PropagatesNonFinite], and Impl.M can return 0.0 for NaN, so Impl.M gets UGG6003.
        private const string Source2317 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter)]
                public sealed class PropagatesNonFiniteAttribute : Attribute { }
            }
            namespace CanonicalCase_2317
            {
                // BEGIN_CITED
                internal interface I
                {
                    double M([PropagatesNonFinite] double x);
                }

                internal sealed class Impl : I
                {
                    public double M(double x) => x > 0 ? x : 0.0;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2317")]
        public Task CC2317Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2317",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class6PropagatesNonFinite,
                Source2317);

        // CC-2318: Twin of CC-2317 — Impl.M propagates non-finite values, so no UGG6003 is reported.
        private const string Source2318 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter)]
                public sealed class PropagatesNonFiniteAttribute : Attribute { }
            }
            namespace CanonicalCase_2318
            {
                // BEGIN_CITED
                internal interface I
                {
                    double M([PropagatesNonFinite] double x);
                }

                internal sealed class Impl : I
                {
                    public double M(double x) => x + x;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2318")]
        public Task CC2318Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2318",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source2318);

        // CC-2319: Twice is only handed to a project delegate whose parameter carries [InRange(0, 10)], so the range stays a fact.
        private const string Source2319 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_2319
            {
                // BEGIN_CITED
                internal delegate int Ranged([InRange(0, 10)] int v);

                internal static class Use
                {
                    private static int Twice([InRange(0, 10)] int v)
                    {
                        if (v > 10)   // <- MUST-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(v));
                        return v + v;
                    }

                    public static int M()
                    {
                        Ranged f = Twice;
                        return f(3) + Twice(3);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2319")]
        public Task CC2319Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2319",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source2319);

        // CC-2320: Twin of CC-2319 — Twice is handed to plain Func<int, int>, so the parameter range is dropped.
        private const string Source2320 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_2320
            {
                // BEGIN_CITED
                internal static class Use
                {
                    private static int Twice([InRange(0, 10)] int v)
                    {
                        if (v > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(v));
                        return v + v;
                    }

                    public static int M()
                    {
                        Func<int, int> f = Twice;
                        return f(3) + Twice(3);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2320")]
        public Task CC2320Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2320",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2320);

        // CC-2321: Twice is used as Func<int, int> and invoked with 50, so v > 10 is needed and must not be called never true.
        private const string Source2321 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_2321
            {
                // BEGIN_CITED
                internal static class AsDelegate
                {
                    private static int Twice([InRange(0, 10)] int v)
                    {
                        if (v > 10)   // <- MUST-NOT-FIRE here
                            throw new Exception("t");
                        return v * 2;
                    }

                    public static int M()
                    {
                        Func<int, int> f = Twice;
                        return f(50) + Twice(3);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2321")]
        public Task CC2321Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2321",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source2321);

        // CC-2322: Twin of CC-2321 — Plain.Twice is only called directly with 3, so v > 10 keeps its UGG1001 finding.
        private const string Source2322 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_2322
            {
                // BEGIN_CITED
                internal static class Plain
                {
                    private static int Twice([InRange(0, 10)] int v)
                    {
                        if (v > 10)   // <- MUST-FIRE here
                            throw new Exception("t");
                        return v * 2;
                    }

                    public static int M() => Twice(3);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2322")]
        public Task CC2322Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2322",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source2322);
    }
}
