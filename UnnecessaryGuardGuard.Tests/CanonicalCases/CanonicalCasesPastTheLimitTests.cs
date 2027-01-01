using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A limit is on record only where the side past it throws, logs or prints, not where what is left inside it is printed.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesPastTheLimitTests
    {
        // CC-2758: a list capped at 100 is printed: the print shows what was kept and nothing of what was left out.
        private const string Source2758 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2758
            {
                internal static class Report
                {
                    // BEGIN_CITED
                    public static void Show(IEnumerable<string> lines)
                    {
                        var kept = new List<string>();
                        foreach (var line in lines)
                        {
                            if (kept.Count < 100) kept.Add(line);   // <- MUST-FIRE here
                        }

                        foreach (var line in kept)
                        {
                            Console.WriteLine(line);
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2758")]
        public Task CC2758Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2758", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2758);

        // CC-2759: past index 99 the answer is null without a word: what is printed is an element found below the limit.
        private const string Source2759 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2759
            {
                internal static class Lookup
                {
                    // BEGIN_CITED
                    private static string? Find(IReadOnlyList<string> names, int index)
                    {
                        if (index < 100) return names[index];   // <- MUST-FIRE here
                        return null;
                    }

                    public static void Show(IReadOnlyList<string> names, int index)
                    {
                        var name = Find(names, index);
                        if (name != null) Console.WriteLine(name);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2759")]
        public Task CC2759Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2759", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2759);

        // CC-2760: a full queue drops the message without a word: the print is on the side that still has room.
        private const string Source2760 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2760
            {
                internal sealed class Mailbox
                {
                    private readonly Queue<string> _queued = new();

                    // BEGIN_CITED
                    private bool IsFull() => _queued.Count >= 100;   // <- MUST-FIRE here

                    public void Post(string message)
                    {
                        if (!IsFull())
                        {
                            _queued.Enqueue(message);
                            Console.WriteLine("queued " + message);
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2760")]
        public Task CC2760Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2760", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2760);

        // CC-2761: above 100 the value is cut to 100 without a word: the print is in the arm for the values that are not cut.
        private const string Source2761 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2761
            {
                internal static class Sizes
                {
                    private static int Report(int value)
                    {
                        Console.WriteLine(value);
                        return value;
                    }

                    // BEGIN_CITED
                    public static int Cap(int requested) => requested switch
                    {
                        > 100 => 100,   // <- MUST-FIRE here
                        _ => Report(requested),
                    };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2761")]
        public Task CC2761Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2761", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2761);

        // CC-2762: the same as CC-2760 with the answer kept in a local: the print is on the side that still has room.
        private const string Source2762 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2762
            {
                internal sealed class Mailbox
                {
                    private readonly Queue<string> _queued = new();

                    // BEGIN_CITED
                    public void Post(string message)
                    {
                        var room = _queued.Count < 100;   // <- MUST-FIRE here
                        if (room)
                        {
                            _queued.Enqueue(message);
                            Console.WriteLine("queued " + message);
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2762")]
        public Task CC2762Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2762", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2762);

        // CC-2903: CC-2758 where the side past the limit prints the line that is left out.
        private const string Source2903 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2903
            {
                internal static class Report
                {
                    // BEGIN_CITED
                    public static void Show(IEnumerable<string> lines)
                    {
                        var kept = new List<string>();
                        foreach (var line in lines)
                        {
                            if (kept.Count < 100) kept.Add(line);   // <- MUST-NOT-FIRE here
                            else Console.WriteLine("left out: " + line);
                        }

                        foreach (var line in kept)
                        {
                            Console.WriteLine(line);
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2903")]
        public Task CC2903Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2903", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2903);

        // CC-2904: CC-2759 where the side past the limit prints the index before it answers null.
        private const string Source2904 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2904
            {
                internal static class Lookup
                {
                    // BEGIN_CITED
                    private static string? Find(IReadOnlyList<string> names, int index)
                    {
                        if (index < 100) return names[index];   // <- MUST-NOT-FIRE here
                        else
                        {
                            Console.WriteLine("index past the limit: " + index);
                            return null;
                        }
                    }

                    public static void Show(IReadOnlyList<string> names, int index)
                    {
                        var name = Find(names, index);
                        if (name != null) Console.WriteLine(name);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2904")]
        public Task CC2904Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2904", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2904);

        // CC-2905: CC-2760 where the full queue prints the message it drops.
        private const string Source2905 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2905
            {
                internal sealed class Mailbox
                {
                    private readonly Queue<string> _queued = new();

                    // BEGIN_CITED
                    private bool IsFull() => _queued.Count >= 100;   // <- MUST-NOT-FIRE here

                    public void Post(string message)
                    {
                        if (!IsFull())
                        {
                            _queued.Enqueue(message);
                            Console.WriteLine("queued " + message);
                        }
                        else
                        {
                            Console.WriteLine("full, dropped " + message);
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2905")]
        public Task CC2905Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2905", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2905);

        // CC-2906: CC-2761 where the arm past the limit throws.
        private const string Source2906 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2906
            {
                internal static class Sizes
                {
                    private static int Report(int value)
                    {
                        Console.WriteLine(value);
                        return value;
                    }

                    // BEGIN_CITED
                    public static int Cap(int requested) => requested switch
                    {
                        > 100 => throw new ArgumentOutOfRangeException(nameof(requested)),   // <- MUST-NOT-FIRE here
                        _ => Report(requested),
                    };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2906")]
        public Task CC2906Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2906", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2906);

        // CC-2907: CC-2762 where the full queue prints the message it drops.
        private const string Source2907 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2907
            {
                internal sealed class Mailbox
                {
                    private readonly Queue<string> _queued = new();

                    // BEGIN_CITED
                    public void Post(string message)
                    {
                        var room = _queued.Count < 100;   // <- MUST-NOT-FIRE here
                        if (room)
                        {
                            _queued.Enqueue(message);
                            Console.WriteLine("queued " + message);
                        }
                        else
                        {
                            Console.WriteLine("full, dropped " + message);
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2907")]
        public Task CC2907Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2907", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2907);
    }
}
