using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch31Tests
    {
        private const string Source1308 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1308
            {
                internal static class Shapes
                {
                    internal static IEnumerable<int> First(IEnumerable<int> items)
                    {
                        // BEGIN_CITED
                        return items.Take(0);   // <- MUST-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1309 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1309
            {
                internal static class Shapes
                {
                    internal static IEnumerable<int> Rest(IEnumerable<int> items)
                    {
                        // BEGIN_CITED
                        return items.Skip(0);   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1310 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1310
            {
                internal static class Shapes
                {
                    internal static bool Poll(System.Threading.ManualResetEvent handle)
                    {
                        // BEGIN_CITED
                        return handle.WaitOne(0);   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1311 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1311
            {
                internal static class Shapes
                {
                    internal static int Floor(int x)
                    {
                        // BEGIN_CITED
                        return x < 0 ? 0 : x;   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1312 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1312
            {
                internal static class Shapes
                {
                    private static int _state;

                    internal static int Run()
                    {
                        // BEGIN_CITED
                        if (_state == 0)   // <- MUST-FIRE here
                        {
                            return 1;
                        }
                        // END_CITED

                        return 2;
                    }

                    internal static void Start() { _state = 1; }
                }
            }
            """";

        private const string Source1313 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1313
            {
                internal static class Shapes
                {
                    internal static int Run(List<int> items)
                    {
                        // BEGIN_CITED
                        if (items.Count == 0)   // <- MUST-NOT-FIRE here
                        {
                            return 1;
                        }
                        // END_CITED

                        return 2;
                    }
                }
            }
            """";

        private const string Source1314 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1314
            {
                internal static class Shapes
                {
                    internal static int Run(int selector)
                    {
                        // BEGIN_CITED
                        if (selector == 0)   // <- MUST-FIRE here
                        {
                            return 1;
                        }
                        // END_CITED

                        return 2;
                    }
                }
            }
            """";

        private const string Source1315 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1315
            {
                internal static class Shapes
                {
                    internal static int Run(int[]? items)
                    {
                        // BEGIN_CITED
                        return items?.Length ?? 0;   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1316 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1316
            {
                internal static class Shapes
                {
                    internal static int Run(int? optionalTimeout)
                    {
                        // BEGIN_CITED
                        return optionalTimeout ?? 0;   // <- MUST-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1318 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1318
            {
                internal static class Shapes
                {
                    internal static int Run(List<int>? children)
                    {
                        // BEGIN_CITED
                        return children?.Count ?? 0;   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1319 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1319
            {
                internal static class Shapes
                {
                    internal static void Run(int? optionalTimeout)
                    {
                        // BEGIN_CITED
                        Console.WriteLine("timeout {0}", optionalTimeout ?? 0);   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        private const string Source1320 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1320
            {
                internal static class Shapes
                {
                    internal static int Run(int? optionalTimeout)
                    {
                        // BEGIN_CITED
                        if (optionalTimeout is null)
                        {
                            Console.WriteLine("no timeout; using 0");
                        }

                        return optionalTimeout ?? 0;   // <- MUST-NOT-FIRE here
                        // END_CITED
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1308")]
        public Task CC1308Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1308",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1308);

        [Fact(DisplayName = "CC-1309")]
        public Task CC1309Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1309",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1309);

        [Fact(DisplayName = "CC-1310")]
        public Task CC1310Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1310",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1310);

        [Fact(DisplayName = "CC-1311")]
        public Task CC1311Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1311",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1311);

        [Fact(DisplayName = "CC-1312")]
        public Task CC1312Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1312",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1312);

        [Fact(DisplayName = "CC-1313")]
        public Task CC1313Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1313",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1313);

        [Fact(DisplayName = "CC-1314")]
        public Task CC1314Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1314",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass7,
                Source1314);

        [Fact(DisplayName = "CC-1315")]
        public Task CC1315Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1315",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1315);



        [Fact(DisplayName = "CC-1316")]
        public Task CC1316Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1316",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1316);

        [Fact(DisplayName = "CC-1318")]
        public Task CC1318Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1318",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1318);

        [Fact(DisplayName = "CC-1319")]
        public Task CC1319Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1319",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1319);

        [Fact(DisplayName = "CC-1320")]
        public Task CC1320Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1320",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1320);
    }
}
