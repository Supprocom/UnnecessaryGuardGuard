using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// UGG7006: a limit that comes from configuration without logging or throwing when reached, or that logs or throws with its
    /// number written in the code.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesMissingLimitHalfTests
    {
        // CC-2342: Take with a configured limit and no log or throw when reached.
        private const string Source2342 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2342
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public sealed class Service
                {
            // BEGIN_CITED
                    public static List<int> Read(List<int> rows, Options options)
                    {
                        return rows.Take(options.Max).ToList();    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2342")]
        public Task CC2342Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2342",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2342);

        // CC-2343: Loop bounded by a configured limit with no log or throw when reached.
        private const string Source2343 =
            """"
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2343
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public sealed class Service
                {
                    private static void Use(int row) { }

            // BEGIN_CITED
                    public static void Read(List<int> rows, Options options)
                    {
                        for (var i = 0; i < rows.Count && i < options.Max; i++) Use(rows[i]);    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2343")]
        public Task CC2343Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2343",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2343);

        // CC-2344: Math.Min capping a count with a configured limit, used as the number of rows read, with no log or throw.
        private const string Source2344 =
            """"
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2344
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public sealed class Service
                {
                    private static void Use(int row) { }

            // BEGIN_CITED
                    public static void Read(List<int> rows, Options options)
                    {
                        var n = Math.Min(rows.Count, options.Max);    // <- MUST-FIRE here
                        for (var i = 0; i < n; i++) Use(rows[i]);
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2344")]
        public Task CC2344Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2344",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2344);

        // CC-2345: Literal limit that logs when reached, asking for configuration.
        private const string Source2345 =
            """"
            using System.Collections.Generic;
            using System.Linq;
            using Microsoft.Extensions.Logging;

            namespace Microsoft.Extensions.Logging
            {
                public interface ILogger { }

                public static class LoggerExtensions
                {
                    public static void LogWarning(this ILogger logger, string message) { }
                }
            }

            namespace CanonicalCase_2345
            {
                public sealed class Service
                {
                    private readonly ILogger _log;

                    public Service(ILogger log) => _log = log;

            // BEGIN_CITED
                    public List<int> Read(List<int> rows)
                    {
                        if (rows.Count > 100) _log.LogWarning("cut");    // <- MUST-FIRE here
                        return rows.Take(100).ToList();
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2345")]
        public Task CC2345Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2345",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitConfiguration,
                Source2345);

        // CC-2346: Literal limit that throws when reached, asking for configuration.
        private const string Source2346 =
            """"
            using System;

            namespace CanonicalCase_2346
            {
                public sealed class Service
                {
            // BEGIN_CITED
                    public static void Validate(string text)
                    {
                        if (text.Length > 100) throw new ArgumentException("too long");    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2346")]
        public Task CC2346Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2346",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitConfiguration,
                Source2346);

        // CC-2347: Configured limit logged before Take: both halves present.
        private const string Source2347 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using Microsoft.Extensions.Logging;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace Microsoft.Extensions.Logging
            {
                public interface ILogger { }

                public static class LoggerExtensions
                {
                    public static void LogWarning(this ILogger logger, string message) { }
                }
            }

            namespace CanonicalCase_2347
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public sealed class Service
                {
                    private readonly ILogger _log;

                    public Service(ILogger log) => _log = log;

            // BEGIN_CITED
                    public List<int> Read(List<int> rows, Options options)
                    {
                        if (rows.Count > options.Max) _log.LogWarning("cut");    // <- MUST-NOT-FIRE here
                        return rows.Take(options.Max).ToList();    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2347")]
        public Task CC2347Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2347",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2347);

        // CC-2348: Configured limit that throws when reached: both halves present.
        private const string Source2348 =
            """"
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2348
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int Max { get; init; }
                }

                public sealed class Service
                {
            // BEGIN_CITED
                    public static void Validate(List<int> rows, Options options)
                    {
                        if (rows.Count > options.Max) throw new ArgumentException("too many");    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2348")]
        public Task CC2348Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2348",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2348);

        // CC-2349: Plain loop bounded by rows.Count: no configured or literal limit.
        private const string Source2349 =
            """"
            using System.Collections.Generic;

            namespace CanonicalCase_2349
            {
                public sealed class Service
                {
                    private static void Use(int row) { }

            // BEGIN_CITED
                    public static void Read(List<int> rows)
                    {
                        for (var i = 0; i < rows.Count; i++) Use(rows[i]);    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2349")]
        public Task CC2349Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2349",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2349);

        // CC-2350: Configured buffer size and thread count: reaching them leaves nothing out.
        private const string Source2350 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Threading.Tasks;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2350
            {
                [UnnecessaryGuardGuard.Configuration]
                public sealed class Options
                {
                    public int BufferSize { get; init; }
                    public int Threads { get; init; }
                }

                public sealed class Service
                {
                    private static void Use(byte[] buffer, int row) { }

            // BEGIN_CITED
                    public static void Run(List<int> rows, Options options)
                    {
                        var buffer = new byte[options.BufferSize];    // <- MUST-NOT-FIRE here
                        Parallel.ForEach(rows, new ParallelOptions { MaxDegreeOfParallelism = options.Threads }, row => Use(buffer, row));    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2350")]
        public Task CC2350Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2350",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2350);

        // CC-2351: Silent literal Take(100): UGG7001 alone, no UGG7006.
        private const string Source2351 =
            """"
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2351
            {
                public sealed class Service
                {
            // BEGIN_CITED
                    public static List<int> Read(List<int> rows)
                    {
                        return rows.Take(100).ToList();    // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2351")]
        public Task CC2351Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2351",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LiteralLimitWithoutMissingHalf,
                Source2351);

        // CC-2352: Throw guard against int.MaxValue - 8: nothing from UGG7006.
        private const string Source2352 =
            """"
            using System;

            namespace CanonicalCase_2352
            {
                public sealed class Service
                {
            // BEGIN_CITED
                    public static int Check(int x)
                    {
                        if (x > int.MaxValue - 8) throw new ArgumentOutOfRangeException(nameof(x));    // <- MUST-NOT-FIRE here
                        return x;
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2352")]
        public Task CC2352Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2352",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2352);

        // CC-2353: A literal batch size that logs: nothing from UGG7006 for the log; the literal is judged as today (UGG7001).
        private const string Source2353 =
            """"
            using System.Collections.Generic;
            using System.Linq;
            using Microsoft.Extensions.Logging;

            namespace Microsoft.Extensions.Logging
            {
                public interface ILogger { }

                public static class LoggerExtensions
                {
                    public static void LogInformation(this ILogger logger, string message, params object[] args) { }
                }
            }

            namespace CanonicalCase_2353
            {
                public sealed class Service
                {
                    private readonly ILogger _log;

                    public Service(ILogger log) => _log = log;

            // BEGIN_CITED
                    public List<int> Read(List<int> rows)
                    {
                        var batch = rows.Take(50).ToList();    // <- MUST-FIRE here
                        _log.LogInformation("Batch size {Size}", 50);
                        return batch;
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2353")]
        public Task CC2353Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2353",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LiteralLimitWithoutMissingHalf,
                Source2353);
    }
}
