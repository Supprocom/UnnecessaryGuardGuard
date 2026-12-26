using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// The owner's limit rule of 23 Dec: a limit gets no UGG7001..7004 finding, at any severity, when the code throws, logs or prints as it is reached.
    /// CC-1800 to CC-1804 are the traced forms (CC-1800 to CC-1802 may report UGG7006 Information because the literal is written in code rather than
    /// coming from configuration); CC-1805 to CC-1815 are the forms where something is recorded nearby but not as the limit
    /// is reached, so the finding stays. Each is a console project.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesTracedLimitsTests
    {
        // CC-1800: a check on the same list logs before Take(50) cuts it
        private const string Source1800 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1800
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders)
                    {
                        if (orders.Count > 50)    // <- MUST-NOT-FIRE here
                            Console.Error.WriteLine($"{orders.Count} open orders, only 50 are handled.");

                        foreach (var o in orders.Take(50))    // <- MUST-NOT-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        Holder.Run(orders);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1800")]
        public Task CC1800Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1800",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1800,
                isExecutable: true);

        // CC-1801: the same with a named constant
        private const string Source1801 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1801
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    private const int MaxPerRun = 50;    // <- MUST-NOT-FIRE here

                    public static void Run(List<int> orders)
                    {
                        if (orders.Count > MaxPerRun)
                            Console.Error.WriteLine($"{orders.Count} open orders, only {MaxPerRun} are handled.");

                        foreach (var o in orders.Take(MaxPerRun))
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        Holder.Run(orders);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1801")]
        public Task CC1801Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1801",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1801,
                isExecutable: true);

        // CC-1802: a check that throws at its limit
        private const string Source1802 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1802
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(string text)
                    {
                        if (text.Length > 100)    // <- MUST-NOT-FIRE here
                            throw new ArgumentException("The text is too long.", nameof(text));

                        Console.WriteLine(text);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        Holder.Run(File.ReadAllText("note.txt"));
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1802")]
        public Task CC1802Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1802",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitExceptMissingHalf,
                Source1802,
                isExecutable: true);

        // CC-1803: the default is returned in the branch that logs
        private const string Source1803 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1803
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static decimal Run(decimal? rate)
                    {
                        if (rate is null)
                        {
                            Console.Error.WriteLine("No rate: 0 is used.");
                            return 0m;    // <- MUST-NOT-FIRE here
                        }

                        return rate.Value;
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        decimal? rate = File.Exists("rate.txt") ? decimal.Parse(File.ReadAllText("rate.txt")) : null;
                        Console.WriteLine(Holder.Run(rate));
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1803")]
        public Task CC1803Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1803",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source1803,
                isExecutable: true);

        // CC-1804: every null path has logged before the default is taken
        private const string Source1804 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1804
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static decimal Run(decimal? rate)
                    {
                        if (rate is null)
                            Console.Error.WriteLine("No rate: 0 is used.");

                        return rate ?? 0m;    // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        decimal? rate = File.Exists("rate.txt") ? decimal.Parse(File.ReadAllText("rate.txt")) : null;
                        Console.WriteLine(Holder.Run(rate));
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1804")]
        public Task CC1804Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1804",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source1804,
                isExecutable: true);

        // CC-1805: Take(50) with nothing recorded
        private const string Source1805 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1805
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders)
                    {
                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        Holder.Run(orders);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1805")]
        public Task CC1805Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1805",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1805,
                isExecutable: true);

        // CC-1806: the check and log are on another collection
        private const string Source1806 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1806
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders, List<int> refunds)
                    {
                        if (refunds.Count > 50)    // <- MUST-NOT-FIRE here
                            Console.Error.WriteLine($"{refunds.Count} refunds are open.");

                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        List<int> refunds = [.. File.ReadAllLines("refunds.txt").Select(int.Parse)];
                        Holder.Run(orders, refunds);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1806")]
        public Task CC1806Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1806",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1806,
                isExecutable: true);

        // CC-1807: the check has a higher bound than the cap: 51 to 100 orders are cut in silence
        private const string Source1807 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1807
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders)
                    {
                        if (orders.Count > 100)    // <- MUST-NOT-FIRE here
                            Console.Error.WriteLine($"{orders.Count} open orders.");

                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        Holder.Run(orders);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1807")]
        public Task CC1807Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1807",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1807,
                isExecutable: true);

        // CC-1808: only some paths of the branch log
        private const string Source1808 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1808
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders, bool verbose)
                    {
                        if (orders.Count > 50)    // <- MUST-FIRE here
                        {
                            if (verbose)
                                Console.Error.WriteLine($"{orders.Count} open orders, only 50 are handled.");
                        }

                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        Holder.Run(orders, File.Exists("verbose"));
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1808")]
        public Task CC1808Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1808",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1808,
                isExecutable: true);

        // CC-1809: the check that logs is on only some of the paths to the cap
        private const string Source1809 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1809
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders, bool verbose)
                    {
                        if (verbose)
                        {
                            if (orders.Count > 50)    // <- MUST-NOT-FIRE here
                                Console.Error.WriteLine($"{orders.Count} open orders, only 50 are handled.");
                        }

                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        Holder.Run(orders, File.Exists("verbose"));
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1809")]
        public Task CC1809Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1809",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1809,
                isExecutable: true);

        // CC-1810: the list is reassigned between check and cap
        private const string Source1810 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1810
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders, List<int> late)
                    {
                        if (orders.Count > 50)    // <- MUST-NOT-FIRE here
                            Console.Error.WriteLine($"{orders.Count} open orders, only 50 are handled.");

                        orders = late;
                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        List<int> late = [.. File.ReadAllLines("late.txt").Select(int.Parse)];
                        Holder.Run(orders, late);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1810")]
        public Task CC1810Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1810",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1810,
                isExecutable: true);

        // CC-1811: items are added between check and cap
        private const string Source1811 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1811
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders, List<int> late)
                    {
                        if (orders.Count > 50)    // <- MUST-NOT-FIRE here
                            Console.Error.WriteLine($"{orders.Count} open orders, only 50 are handled.");

                        orders.AddRange(late);
                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        List<int> late = [.. File.ReadAllLines("late.txt").Select(int.Parse)];
                        Holder.Run(orders, late);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1811")]
        public Task CC1811Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1811",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1811,
                isExecutable: true);

        // CC-1812: the log runs whether the limit is reached or not
        private const string Source1812 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1812
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders)
                    {
                        Console.Error.WriteLine("Handling open orders.");
                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        Holder.Run(orders);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1812")]
        public Task CC1812Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1812",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1812,
                isExecutable: true);

        // CC-1813: the log after the loop also runs when the bound was never reached
        private const string Source1813 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1813
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(Func<bool> send)
                    {
                        for (var tries = 0; tries < 3; tries++)    // <- MUST-FIRE here
                        {
                            if (send())
                                break;
                        }

                        Console.Error.WriteLine("Sending has ended.");
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        Holder.Run(() => File.Exists("sent"));
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1813")]
        public Task CC1813Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1813",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1813,
                isExecutable: true);

        // CC-1814: the log runs only when the limit is not reached
        private const string Source1814 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1814
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(List<int> orders)
                    {
                        if (orders.Count <= 50)    // <- MUST-NOT-FIRE here
                            Console.WriteLine("Every open order is handled.");

                        foreach (var o in orders.Take(50))    // <- MUST-FIRE here
                            Console.WriteLine(o);
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        List<int> orders = [.. File.ReadAllLines("orders.txt").Select(int.Parse)];
                        Holder.Run(orders);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1814")]
        public Task CC1814Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1814",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1814,
                isExecutable: true);

        // CC-1815: the branch that logs is the one taken while the limit is not reached
        private const string Source1815 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_1815
            {
                internal static class Holder
                {
            // BEGIN_CITED
                    public static void Run(int tries, Action send)
                    {
                        if (tries < 3)    // <- MUST-FIRE here
                        {
                            Console.WriteLine("Trying to send.");
                            send();
                        }
                    }
            // END_CITED
                }

                internal static class Program
                {
                    private static void Main()
                    {
                        Holder.Run(int.Parse(File.ReadAllText("tries.txt")), () => File.WriteAllText("sent", ""));
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-1815")]
        public Task CC1815Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1815",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1815,
                isExecutable: true);
    }
}
