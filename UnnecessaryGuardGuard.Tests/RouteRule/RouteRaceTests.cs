using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RouteRule
{
    /// <summary>
    /// The concurrency rows, run: a writer loop against the check-then-use loop, up to 10^7 iterations, three tries. The count of times the
    /// guard fired is evidence, reported and never asserted: a race is not deterministic, so it never fails the build at random. The gate
    /// is the analysis assertion of each row, which runs in the fast suite.
    /// </summary>
    [Trait("Slow", "true")]
    [Trait("Lane", "Race")]
    public sealed class RouteRaceTests
    {
        private const long Iterations = 10_000_000;

        private const int Tries = 3;

        private readonly ITestOutputHelper _output;

        public RouteRaceTests(ITestOutputHelper output)
        {
            _output = output;
        }

        private static IReadOnlyDictionary<string, string> Races { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["thread/G2"] = Loop("var c = new C(); c.Start();", "Use", "c.Stop();"),
            ["task/G2"] = Loop("var c = new C(); c.Start();", "Use", "c.Stop();"),
            ["fire-and-forget/G2"] = Loop("var c = new C(); c.Start();", "Use", "c.Stop();"),
            ["timer-callback/G2"] = "    public static long Run(long n)\n    {\n        var c = new C(); c.Start(); long fired = 0; var watch = System.Diagnostics.Stopwatch.StartNew();\n"
                + "        while (fired < 1 && watch.ElapsedMilliseconds < 10000) { for (long i = 0; i < n / 10 && fired < 1; i++) { try { c.Get(); } catch (InvalidOperationException) { fired++; } } }\n        return fired;\n    }\n",
            ["library-entry/G2"] = Loop(
                "var c = new C(); int stop = 0; var writer = new System.Threading.Thread(() => { while (System.Threading.Volatile.Read(ref stop) == 0) { c.Set(-1); c.Set(3); } }); writer.Start();",
                "Get",
                "System.Threading.Volatile.Write(ref stop, 1); writer.Join();"),
            ["parallel-linq/race"] = "    public static long Run(long n)\n    {\n        var c = new C(); var items = Enumerable.Range(0, 3000000).ToArray(); var t = Task.Run(() => c.Start(items)); long fired = 0;\n"
                + "        for (long i = 0; i < n && !t.IsCompleted && fired < 100; i++) { try { c.Use(); } catch (InvalidOperationException) { fired++; } }\n        t.Wait();\n        return fired;\n    }\n",
            ["sequential-foreach/race"] = "    public static long Run(long n)\n    {\n        var c = new C(); var items = Enumerable.Range(0, 300000).ToArray(); c.Start(items); long fired = 0;\n"
                + "        for (long i = 0; i < n && fired < 100; i++) { try { c.Use(); } catch (InvalidOperationException) { fired++; } }\n        return fired;\n    }\n",
            ["unresolved-delegate/G3-proves"] = Loop(
                "var c = new C(); int stop = 0; c.Start(() => { while (System.Threading.Volatile.Read(ref stop) == 0) { c.Poke(); } });",
                "Use",
                "System.Threading.Volatile.Write(ref stop, 1);"),
        };

        // All rows run side by side, so that one that spins to its bound doesn't hold up the others: the first row asked for starts
        // them, each on a thread of its own, and each test reports its own.
        private static readonly Lazy<IReadOnlyDictionary<string, Task<string>>> Runs = new(() => Races.Keys.ToDictionary(
            name => name,
            name => Task.Factory.StartNew(() => Race(name), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default),
            StringComparer.Ordinal));

        public static TheoryData<string> Names()
        {
            var names = new TheoryData<string>();
            foreach (string name in Races.Keys)
            {
                names.Add(name);
            }

            return names;
        }

        private static string Loop(string setup, string call, string stop) =>
            "    public static long Run(long n)\n    {\n        " + setup + "\n        long fired = 0;\n        for (long i = 0; i < n && fired < 100; i++)\n        {\n"
            + "            try { c." + call + "(); } catch (InvalidOperationException) { fired++; }\n        }\n        " + stop + "\n        return fired;\n    }\n";

        [Theory]
        [MemberData(nameof(Names))]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "VSTHRD003:Avoid awaiting foreign Tasks", Justification = "The runs are started once for the class, on the thread pool; a test has no synchronization context to deadlock on.")]
        public async Task WriterAgainstCheckThenUse(string name)
        {
            string counts = await Runs.Value[name].ConfigureAwait(true);
            _output.WriteLine($"{name}: guard fired, per try (bound {Iterations} iterations): {counts}{(counts.Contains("returned 0;", StringComparison.Ordinal) && !counts.Contains("returned 1", StringComparison.Ordinal) && !counts.Contains("returned 100", StringComparison.Ordinal) ? " NOT SHOWN (0 fires; no evidence either way)" : string.Empty)}");
            Assert.NotEmpty(counts);
        }

        private static string Race(string name)
        {
            RouteRow row = RouteRuleRows.All.Single(candidate => string.Equals(candidate.Name, name, StringComparison.Ordinal));
            string source = row.Source + "public static class RaceEntry\n{\n" + Races[name] + "}\n";
            var raced = row with { ExecutionSource = source, EntryType = "RaceEntry", Args = _ => new object?[] { Iterations } };
            var counts = new StringBuilder();
            for (int attempt = 1; attempt <= Tries; attempt++)
            {
                string result = RouteRunner.Execute(raced, row.Options ?? HarnessOptions.Default);
                counts.Append(attempt).Append(": ").Append(result).Append("; ");
                if (!result.StartsWith("returned 0", StringComparison.Ordinal))
                {
                    break;
                }
            }

            return counts.ToString();
        }
    }
}
