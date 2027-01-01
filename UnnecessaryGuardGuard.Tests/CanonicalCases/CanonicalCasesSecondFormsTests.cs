using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases and twins for forms read like their neighbour (CC-2500 through CC-2505).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSecondFormsTests
    {
        // CC-2500: The pairs of a dictionary the program fills itself hold its own buffers, so nothing sets _size.
        private const string Source2500 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2500
            {
                // BEGIN_CITED
                internal sealed class Buffer
                {
                    private int _size;

                    public int Next()
                    {
                        int n = _size;
                        if (n > 1024)   // <- MUST-FIRE here
                            throw new InvalidOperationException("The buffer is full.");
                        return n;
                    }
                }

                public sealed class Pool
                {
                    private readonly Dictionary<string, Buffer> _buffers = new Dictionary<string, Buffer> { ["main"] = new Buffer() };

                    public int Total() => _buffers.OfType<KeyValuePair<string, Buffer>>().Sum(pair => pair.Value.Next());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2500")]
        public Task CC2500Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2500", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class1NeverTrue, Source2500);

        // CC-2501: Twin of CC-2500 — the pairs come from a caller's dictionary of objects, so _size is not known.
        private const string Source2501 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2501
            {
                // BEGIN_CITED
                internal sealed class Buffer
                {
                    private int _size;

                    public int Next()
                    {
                        int n = _size;
                        if (n > 1024)   // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException("The buffer is full.");
                        return n;
                    }
                }

                public sealed class Pool
                {
                    public int Total(Dictionary<string, object> items) => items.OfType<KeyValuePair<string, Buffer>>().Sum(pair => pair.Value.Next());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2501")]
        public Task CC2501Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2501", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass1Or2, Source2501);

        // CC-2502: Two constructors that each pair a large mode with the size 50, so the check of the size is never true.
        private const string Source2502 =
            """"
            #nullable enable

            namespace CanonicalCase_2502
            {
                // BEGIN_CITED
                public static class P
                {
                    internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }   // <- MUST-FIRE here
                    internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                    internal static Cfg Other(Src s) => new Cfg(s.Level);
                    public static int Run() => Use(Make(new Src { Level = 9 })) + Use(Make(new Src { Level = 1 })) + Use(Other(new Src { Level = 9 })) + Use(Other(new Src { Level = 1 }));
                }

                internal sealed class Cfg
                {
                    internal int Mode { get; }
                    internal int Size { get; }
                    internal bool Big => Mode > 5;
                    internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                    internal Cfg(int mode) { Mode = mode; Size = mode > 5 ? 50 : 10; }
                }

                internal sealed class Src { internal int Level { get; init; } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2502")]
        public Task CC2502Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2502", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class1NeverTrue, Source2502);

        // CC-2503: Twin of CC-2502 — the second constructor always sets the size 10, so the check is needed.
        private const string Source2503 =
            """"
            #nullable enable

            namespace CanonicalCase_2503
            {
                // BEGIN_CITED
                public static class P
                {
                    internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }   // <- MUST-NOT-FIRE here
                    internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                    internal static Cfg Other(Src s) => new Cfg(s.Level);
                    public static int Run() => Use(Make(new Src { Level = 9 })) + Use(Make(new Src { Level = 1 })) + Use(Other(new Src { Level = 9 })) + Use(Other(new Src { Level = 1 }));
                }

                internal sealed class Cfg
                {
                    internal int Mode { get; }
                    internal int Size { get; }
                    internal bool Big => Mode > 5;
                    internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                    internal Cfg(int mode) { Mode = mode; Size = 10; }
                }

                internal sealed class Src { internal int Level { get; init; } }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2503")]
        public Task CC2503Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2503", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass1Or2, Source2503);

        // CC-2504: The smallest of k, n - k and a limit is at most half of n, as the smallest of k and n - k is.
        private const string Source2504 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2504
            {
                // BEGIN_CITED
                public static class C
                {
                    internal static float Wide(long n, int k, int limit)
                    {
                        if (k < 0 || k > n) return 0f;
                        k = (int)Math.Min(Math.Min(k, n - k), limit);
                        if (k >= 600) return float.PositiveInfinity;
                        var r = 1f;
                        for (var i = 1; i <= k; i++)
                        {
                            r = r * (float)(n - k + i) / i;
                            if (float.IsInfinity(r)) break;   // <- MUST-FIRE here
                        }

                        if (float.IsPositiveInfinity(r)) return Slow(n, k);
                        return r;
                    }

                    private static float Slow(long n, int k)
                    {
                        var r = 1f;
                        for (var i = 1; i <= k; i++) r = r * ((float)(n - k + i) / i);
                        return r;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2504")]
        public Task CC2504Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2504", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class1Redundant, Source2504);

        // CC-2505: Twin of CC-2504 — n + k stands where n - k did, so nothing holds k to half of n.
        private const string Source2505 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2505
            {
                // BEGIN_CITED
                public static class C
                {
                    internal static float Wide(long n, int k, int limit)
                    {
                        if (k < 0 || k > n) return 0f;
                        k = (int)Math.Min(Math.Min(k, n + k), limit);
                        if (k >= 600) return float.PositiveInfinity;
                        var r = 1f;
                        for (var i = 1; i <= k; i++)
                        {
                            r = r * (float)(n - k + i) / i;
                            if (float.IsInfinity(r)) break;   // <- MUST-NOT-FIRE here
                        }

                        if (float.IsPositiveInfinity(r)) return Slow(n, k);
                        return r;
                    }

                    private static float Slow(long n, int k)
                    {
                        var r = 1f;
                        for (var i = 1; i <= k; i++) r = r * ((float)(n - k + i) / i);
                        return r;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2505")]
        public Task CC2505Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2505", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass1Or2, Source2505);
    }
}
