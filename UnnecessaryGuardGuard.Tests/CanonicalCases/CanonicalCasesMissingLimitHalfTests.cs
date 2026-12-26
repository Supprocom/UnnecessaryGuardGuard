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
        // CC-2401: Take with a configured limit and no log or throw when reached.
        private const string Source2401 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2401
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

        [Fact(DisplayName = "CC-2401")]
        public Task CC2401Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2401",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2401);

        // CC-2402: Loop bounded by a configured limit with no log or throw when reached.
        private const string Source2402 =
            """"
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2402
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

        [Fact(DisplayName = "CC-2402")]
        public Task CC2402Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2402",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2402);

        // CC-2403: Math.Min capping a count with a configured limit, used as the number of rows read, with no log or throw.
        private const string Source2403 =
            """"
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2403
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

        [Fact(DisplayName = "CC-2403")]
        public Task CC2403Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2403",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitTrace,
                Source2403);

        // CC-2404: Literal limit that logs when reached, asking for configuration.
        private const string Source2404 =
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

            namespace CanonicalCase_2404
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

        [Fact(DisplayName = "CC-2404")]
        public Task CC2404Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2404",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitConfiguration,
                Source2404);

        // CC-2405: Literal limit that throws when reached, asking for configuration.
        private const string Source2405 =
            """"
            using System;

            namespace CanonicalCase_2405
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

        [Fact(DisplayName = "CC-2405")]
        public Task CC2405Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2405",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.MissingLimitConfiguration,
                Source2405);

        // CC-2406: Configured limit logged before Take: both halves present.
        private const string Source2406 =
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

            namespace CanonicalCase_2406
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

        [Fact(DisplayName = "CC-2406")]
        public Task CC2406Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2406",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2406);

        // CC-2407: Configured limit that throws when reached: both halves present.
        private const string Source2407 =
            """"
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2407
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

        [Fact(DisplayName = "CC-2407")]
        public Task CC2407Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2407",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2407);

        // CC-2408: Plain loop bounded by rows.Count: no configured or literal limit.
        private const string Source2408 =
            """"
            using System.Collections.Generic;

            namespace CanonicalCase_2408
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

        [Fact(DisplayName = "CC-2408")]
        public Task CC2408Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2408",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2408);

        // CC-2409: Configured buffer size and thread count: reaching them leaves nothing out.
        private const string Source2409 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Threading.Tasks;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2409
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

        [Fact(DisplayName = "CC-2409")]
        public Task CC2409Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2409",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2409);

        // CC-2410: Silent literal Take(100): UGG7001 alone, no UGG7006.
        private const string Source2410 =
            """"
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2410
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

        [Fact(DisplayName = "CC-2410")]
        public Task CC2410Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2410",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LiteralLimitWithoutMissingHalf,
                Source2410);

        // CC-2411: Throw guard against int.MaxValue - 8: nothing from UGG7006.
        private const string Source2411 =
            """"
            using System;

            namespace CanonicalCase_2411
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

        [Fact(DisplayName = "CC-2411")]
        public Task CC2411Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2411",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoMissingLimitHalf,
                Source2411);

        // CC-2412: A literal batch size that logs: nothing from UGG7006 for the log; the literal is judged as today (UGG7001).
        private const string Source2412 =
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

            namespace CanonicalCase_2412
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

        [Fact(DisplayName = "CC-2412")]
        public Task CC2412Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2412",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LiteralLimitWithoutMissingHalf,
                Source2412);
    }
}
