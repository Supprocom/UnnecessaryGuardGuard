using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;

namespace UnnecessaryGuardGuard.Tests
{
    /// <summary>
    /// Enforces the unbreakable 30-minute wall-clock limit for the entire test suite regardless of how the test process is started.
    /// </summary>
    internal static class SuiteTimeoutWatchdog
    {
        private static readonly TimeSpan Limit = TimeSpan.FromMinutes(30);
        private static int _started;

        /// <summary>
        /// Starts the dedicated background watchdog thread when the test assembly loads.
        /// </summary>
        [ModuleInitializer]
        internal static void Start()
        {
            if (Interlocked.Exchange(ref _started, 1) != 0)
            {
                return;
            }

            var thread = new Thread(WaitAndAbort) { IsBackground = true, Name = "UnnecessaryGuardGuard.Tests 30m timeout watchdog" };
            thread.Start();
        }

        private static void WaitAndAbort()
        {
            var watch = Stopwatch.StartNew();
            var elapsed = watch.Elapsed;
            while (elapsed < Limit)
            {
                Thread.Sleep(Limit - elapsed);
                elapsed = watch.Elapsed;
            }

            var message = string.Format(
                CultureInfo.InvariantCulture,
                "CRITICAL ERROR: UnnecessaryGuardGuard.Tests exceeded the unbreakable 30-minute test-suite limit ({0:F1}s >= {1:F0}m). Aborting the entire test run.",
                elapsed.TotalSeconds,
                Limit.TotalMinutes);
            Environment.FailFast(message);
        }
    }
}
