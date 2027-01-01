using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// UGG7006 where a configured limit cuts data through a range of a list, a range expression, a part of an array or a copy:
    /// asked for a log or a throw when nothing says that the limit is reached, and silent when something does.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSeenLimitsTests
    {
        // CC-2580: List.GetRange with a configured limit, and no log or throw.
        private const string Source2580 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2580
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(List<int> rows, Options options)
                    {
                        _ = rows.GetRange(0, options.Max);    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2580")]
        public Task CC2580Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2580",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2580);

        // CC-2581: List.GetRange with a configured limit, thrown before it.
        private const string Source2581 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2581
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(List<int> rows, Options options)
                    {
                        if (rows.Count > options.Max)
                        {
                            throw new InvalidOperationException("too long");
                        }

                        _ = rows.GetRange(0, options.Max);    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2581")]
        public Task CC2581Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2581",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2581);

        // CC-2582: A range over an array with a configured limit, and no log or throw.
        private const string Source2582 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2582
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        _ = data[..options.Max];    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2582")]
        public Task CC2582Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2582",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2582);

        // CC-2583: A range over an array with a configured limit, thrown before it.
        private const string Source2583 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2583
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        if (data.Length > options.Max)
                        {
                            throw new InvalidOperationException("too long");
                        }

                        _ = data[..options.Max];    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2583")]
        public Task CC2583Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2583",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2583);

        // CC-2584: A Span over a part of an array with a configured limit, and no log or throw.
        private const string Source2584 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2584
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        _ = new Span<byte>(data, 0, options.Max);    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2584")]
        public Task CC2584Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2584",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2584);

        // CC-2585: A Span over a part of an array with a configured limit, logged before it.
        private const string Source2585 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2585
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        if (data.Length > options.Max)
                        {
                            Console.Error.WriteLine("cut");
                        }

                        _ = new Span<byte>(data, 0, options.Max);    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2585")]
        public Task CC2585Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2585",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2585);

        // CC-2586: A ReadOnlySpan over a part of an array with a configured limit, and no log or throw.
        private const string Source2586 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2586
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        _ = new ReadOnlySpan<byte>(data, 0, options.Max);    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2586")]
        public Task CC2586Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2586",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2586);

        // CC-2587: A ReadOnlySpan over a part of an array with a configured limit, thrown before it.
        private const string Source2587 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2587
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        if (data.Length > options.Max)
                        {
                            throw new InvalidOperationException("too long");
                        }

                        _ = new ReadOnlySpan<byte>(data, 0, options.Max);    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2587")]
        public Task CC2587Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2587",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2587);

        // CC-2588: A Memory over a part of an array with a configured limit, and no log or throw.
        private const string Source2588 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2588
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        _ = new Memory<byte>(data, 0, options.Max);    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2588")]
        public Task CC2588Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2588",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2588);

        // CC-2589: A Memory over a part of an array with a configured limit, logged before it.
        private const string Source2589 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2589
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        if (data.Length > options.Max)
                        {
                            Console.Error.WriteLine("cut");
                        }

                        _ = new Memory<byte>(data, 0, options.Max);    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2589")]
        public Task CC2589Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2589",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2589);

        // CC-2590: An ArraySegment with a configured limit, and no log or throw.
        private const string Source2590 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2590
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        _ = new ArraySegment<byte>(data, 0, options.Max);    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2590")]
        public Task CC2590Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2590",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2590);

        // CC-2591: An ArraySegment with a configured limit, thrown before it.
        private const string Source2591 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2591
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, Options options)
                    {
                        if (data.Length > options.Max)
                        {
                            throw new InvalidOperationException("too long");
                        }

                        _ = new ArraySegment<byte>(data, 0, options.Max);    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2591")]
        public Task CC2591Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2591",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2591);

        // CC-2592: Array.Copy with a configured limit, and no log or throw.
        private const string Source2592 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2592
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, byte[] target, Options options)
                    {
                        Array.Copy(data, target, options.Max);    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2592")]
        public Task CC2592Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2592",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2592);

        // CC-2593: Array.Copy with a configured limit, logged before it.
        private const string Source2593 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2593
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(byte[] data, byte[] target, Options options)
                    {
                        if (data.Length > options.Max)
                        {
                            Console.Error.WriteLine("cut");
                        }

                        Array.Copy(data, target, options.Max);    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2593")]
        public Task CC2593Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2593",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2593);

        // CC-2594: A range over a string with a configured limit, and no log or throw.
        private const string Source2594 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2594
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(string text, Options options)
                    {
                        _ = text[..options.Max];    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2594")]
        public Task CC2594Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2594",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2594);

        // CC-2595: A range over a string with a configured limit, thrown before it.
        private const string Source2595 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2595
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public static class Service
                {
            // BEGIN_CITED
                    public static void Read(string text, Options options)
                    {
                        if (text.Length > options.Max)
                        {
                            throw new InvalidOperationException("too long");
                        }

                        _ = text[..options.Max];    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2595")]
        public Task CC2595Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2595",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2595);
    }
}
