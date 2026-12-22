using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Every known case where UGG advised deleting a check that is needed, one case for each fault.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNeededChecksTests
    {
        // CC-1581: A non-empty list runs Note, which fills refused; without the check the refusal is lost.
        private const string Source1581 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1581
            {
                // BEGIN_CITED
                public static class Links
                {
                    public static void Refuse(List<string> links)
                    {
                        string? refused = null;
                        void Note(string link) => refused ??= link;
                        links.ForEach(Note);
                        if (refused is not null)   // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException(refused);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1581")]
        public Task CC1581Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1581",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1581);

        // CC-1582: A list with a non-empty entry fills refused; without the check the refusal is lost.
        private const string Source1582 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1582
            {
                // BEGIN_CITED
                public static class Links
                {
                    public static void Refuse(List<string> links)
                    {
                        string? refused = null;
                        foreach (string link in links)
                        {
                            if (link.Length > 0)
                                refused ??= link;
                        }

                        if (refused is not null)   // <- MUST-NOT-FIRE here
                            throw new InvalidOperationException(refused);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1582")]
        public Task CC1582Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1582",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1582);

        // CC-1583: Run(2) writes -1 through IGauge on the object meter names, so the second round must throw.
        private const string Source1583 =
            """"
            using System;
            namespace CanonicalCase_1583
            {
                // BEGIN_CITED
                internal interface IGauge { int Level { get; set; } }
                internal class Meter { public int Level { get; set; } }
                internal sealed class Dial : Meter, IGauge { }
                public static class Runner
                {
                    public static void Run(int rounds)
                    {
                        var dial = new Dial();
                        Poll(dial, dial, rounds);
                    }

                    private static void Poll(Meter meter, IGauge gauge, int rounds)
                    {
                        for (var i = 0; i < rounds; i++)
                        {
                            if (meter.Level < 0)   // <- MUST-NOT-FIRE here
                                throw new InvalidOperationException();
                            gauge.Level = -1;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1583")]
        public Task CC1583Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1583",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1583);

        // CC-1584: Through calls Name with null by INamed on a Tag; without the check that call throws NullReferenceException.
        private const string Source1584 =
            """"
            using System;
            namespace CanonicalCase_1584
            {
                // BEGIN_CITED
                internal interface INamed { string Name(string value); }
                internal class Label
                {
                    public string Name(string value)
                    {
                        if (value == null)   // <- MUST-NOT-FIRE here
                            return "none";
                        return value.ToUpperInvariant();
                    }
                }

                internal sealed class Tag : Label, INamed { }
                public static class Entry
                {
                    public static string Direct() => new Label().Name("a");

                    public static string Through()
                    {
                        INamed named = new Tag();
                        return named.Name(null!);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1584")]
        public Task CC1584Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1584",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1584);

        // CC-1585: The comparer is handed out, and a second thread calling Compare can write _last between the write and the test.
        private const string Source1585 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1585
            {
                // BEGIN_CITED
                internal class Ordering
                {
                    private string? _last;

                    public int Compare(string? left, string? right)
                    {
                        if (left is null)
                            return 0;
                        _last = left;
                        if (_last is null)   // <- MUST-NOT-FIRE here
                            return 0;
                        return _last.Length - (right?.Length ?? 0);
                    }

                    public void Forget() => _last = null;
                }

                internal sealed class SharedOrdering : Ordering, IComparer<string> { }
                public static class Entry
                {
                    public static IComparer<string> Comparer() => new SharedOrdering();

                    public static int Once()
                    {
                        var ordering = new Ordering();
                        ordering.Forget();
                        return ordering.Compare("a", "b");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1585")]
        public Task CC1585Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1585",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1585);

        // CC-1586: Run passes default(Config), whose Mode is 0 and Size 0, so Big holds and only the check returns -1.
        private const string Source1586 =
            """"
            using System;
            namespace CanonicalCase_1586
            {
                // BEGIN_CITED
                internal readonly struct Config
                {
                    internal int Mode { get; }
                    internal int Size { get; }
                    internal bool Big => Mode < 5;
                    internal Config(int mode, int size) { Mode = mode; Size = size; }
                }

                internal sealed class Source { internal int Level { get; set; } }
                public static class Entry
                {
                    private static Config Make(Source source) => new Config(source.Level, source.Level < 5 ? 50 : 10);

                    private static int Use(Config config)
                    {
                        if (config.Big)
                        {
                            if (config.Size != 50)   // <- MUST-NOT-FIRE here
                                return -1;
                            return 1;
                        }

                        return 0;
                    }

                    public static int Run() => Use(Make(new Source { Level = 1 })) + Use(default(Config));
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1586")]
        public Task CC1586Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1586",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1586);

        // CC-1587: Run passes a list of one negative value, RemoveAll empties it, and without the check Max throws.
        private const string Source1587 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1587
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static int Run() => Largest(new List<int> { -1 });

                    private static int Largest(List<int> values)
                    {
                        if (values.Count == 0)
                            return 0;
                        values.RemoveAll(static value => value < 0);
                        if (values.Count == 0)   // <- MUST-NOT-FIRE here
                            return 0;
                        return values.Max();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1587")]
        public Task CC1587Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1587",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1587);

        // CC-1588: Drop empties the list between the two tests, and without the second Next reads element 0 of an empty list.
        private const string Source1588 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1588
            {
                // BEGIN_CITED
                public sealed class Backlog
                {
                    private readonly List<int> _pending = new List<int> { 1 };

                    private void Drop() => _pending.Clear();

                    public int Next()
                    {
                        if (_pending.Count == 0)
                            return 0;
                        Drop();
                        if (_pending.Count == 0)   // <- MUST-NOT-FIRE here
                            return 0;
                        return _pending[0];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1588")]
        public Task CC1588Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1588",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1588);

        // CC-1589: Run passes an empty dictionary, the indexer adds a key, and without the check 2 is returned where 1 is due.
        private const string Source1589 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1589
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static int Run() => Mark(new Dictionary<string, int>());

                    private static int Mark(Dictionary<string, int> seen)
                    {
                        if (seen.Count != 0)
                            return 0;
                        seen["first"] = 1;
                        if (seen.Count > 0)   // <- MUST-NOT-FIRE here
                            return 1;
                        return 2;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1589")]
        public Task CC1589Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1589",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1589);

        // CC-1590: Filled returns the cache itself, Clear empties it, and without the check element 0 of an empty list is read.
        private const string Source1590 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1590
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static readonly List<int> Cache = new List<int>();

                    private static List<int> Filled()
                    {
                        if (Cache.Count == 0)
                            Cache.Add(1);
                        return Cache;
                    }

                    public static int Run()
                    {
                        List<int> list = Filled();
                        Cache.Clear();
                        if (list.Count == 0)   // <- MUST-NOT-FIRE here
                            return 0;
                        return list[0];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1590")]
        public Task CC1590Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1590",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1590);

        // CC-1591: Run adds to the list after making the iterator and before asking it, so without the check an empty list is read.
        private const string Source1591 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1591
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static int Run()
                    {
                        var items = new List<int> { 1 };
                        IEnumerable<int> later = Values(items);
                        items.Clear();
                        return later.Count();
                    }

                    private static IEnumerable<int> Values(List<int> items)
                    {
                        if (items.Count == 0)   // <- MUST-NOT-FIRE here
                            yield break;
                        yield return items[0];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1591")]
        public Task CC1591Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1591",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1591);

        // CC-1592: The + operator adds to the empty list Run passes; a check taken for always true would be replaced by its return.
        private const string Source1592 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1592
            {
                // BEGIN_CITED
                internal struct Adder
                {
                    public static int operator +(Adder adder, List<int> items)
                    {
                        items.Add(1);
                        return 0;
                    }
                }

                public static class Entry
                {
                    public static int Run() => First(new List<int>());

                    private static int First(List<int> items)
                    {
                        var sum = default(Adder) + items;
                        if (items.Count == 0)   // <- MUST-NOT-FIRE here
                            return sum;
                        return items[0];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1592")]
        public Task CC1592Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1592",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1592);

        // CC-1593: An empty collection gets a key, and without the check 2 is returned where 1 is due.
        private const string Source1593 =
            """"
            using System;
            using System.Collections.Specialized;
            namespace CanonicalCase_1593
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static int Mark(NameValueCollection items)
                    {
                        if (items.Count != 0)
                            return 0;
                        items["a"] = "b";
                        if (items.Count > 0)   // <- MUST-NOT-FIRE here
                            return 1;
                        return 2;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1593")]
        public Task CC1593Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1593",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1593);

        // CC-1594: The box is empty where the lambda is written and has an element where it runs, so the check must not be called always true.
        private const string Source1594 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1594
            {
                // BEGIN_CITED
                internal sealed class Box { public List<int> Items { get; } = new List<int>(); }
                public static class Entry
                {
                    public static void Run()
                    {
                        var box = new Box();
                        if (box.Items.Count == 0)
                            Check(box);
                    }

                    private static void Check(Box box)
                    {
                        Action check = () =>
                        {
                            if (box.Items.Count == 0)   // <- MUST-NOT-FIRE here
                                return;
                            Console.WriteLine(box.Items[0]);
                        };
                        box.Items.Add(1);
                        check();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1594")]
        public Task CC1594Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1594",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1594);

        // CC-1608: With DEBUG not defined Require is never called, so Measure(null) needs the check.
        private const string Source1608 =
            """"
            using System;
            namespace CanonicalCase_1608
            {
                // BEGIN_CITED
                public static class Entry
                {
                    [System.Diagnostics.Conditional("DEBUG")]
                    private static void Require(string? text)
                    {
                        if (text is null)
                            throw new ArgumentNullException(nameof(text));
                    }

                    public static int Measure(string? text)
                    {
                        Require(text);
                        if (text is null)   // <- MUST-NOT-FIRE here
                            return 0;
                        return text.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1608")]
        public Task CC1608Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1608",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1608);

        // CC-1614: The write after the loop adds a key, so the counters no longer add up to Count and 1 is not the answer.
        private const string Source1614 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1614
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static readonly List<float> Shared = new List<float> { 0f };
                    public static float Run() => Share(new Dictionary<int, float> { [0] = 0f });

                    private static float Share(IDictionary<int, float> items)
                    {
                        if (items.Count == 0)
                            return 0f;
                        var zeros = 0;
                        var rest = new List<float>(items.Count);
                        for (var i = 0; i < items.Count; i++)
                        {
                            if (items[i] == 0f)
                            {
                                zeros++;
                                continue;
                            }

                            rest.Add(items[i]);
                        }

                        items[-1] = 1f;
                        if (rest.Count == 0)   // <- MUST-NOT-FIRE here
                            return 1f;
                        var most = 0;
                        for (var j = 0; j < rest.Count; j++)
                            most++;
                        return (float)(zeros + rest.Count - most) / items.Count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1614")]
        public Task CC1614Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1614",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1614);

        // CC-1615: Items names the field Held, which is emptied after the loop, so without the check 1 replaces 0f / 0.
        private const string Source1615 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1615
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static readonly List<float> Shared = new List<float> { 0f };
                    private static IReadOnlyList<float> Held = new float[1];

                    public static float Run() => Share(in Held);

                    private static float Share(in IReadOnlyList<float> items)
                    {
                        if (items.Count == 0)
                            return 0f;
                        var zeros = 0;
                        var rest = new List<float>(items.Count);
                        for (var i = 0; i < items.Count; i++)
                        {
                            if (items[i] == 0f)
                            {
                                zeros++;
                                continue;
                            }

                            rest.Add(items[i]);
                        }

                        Held = Array.Empty<float>();
                        if (rest.Count == 0)   // <- MUST-NOT-FIRE here
                            return 1f;
                        var most = 0;
                        for (var j = 0; j < rest.Count; j++)
                            most++;
                        return (float)(zeros + rest.Count - most) / items.Count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1615")]
        public Task CC1615Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1615",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1615);

        // CC-1616: The alias points items at an empty array after the loop, so without the check 1 replaces 0f / 0.
        private const string Source1616 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1616
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static readonly List<float> Shared = new List<float> { 0f };
                    public static float Run() => Share(Shared);

                    private static float Share(IReadOnlyList<float> items)
                    {
                        if (items.Count == 0)
                            return 0f;
                        var zeros = 0;
                        var rest = new List<float>(items.Count);
                        for (var i = 0; i < items.Count; i++)
                        {
                            if (items[i] == 0f)
                            {
                                zeros++;
                                continue;
                            }

                            rest.Add(items[i]);
                        }

                        ref IReadOnlyList<float> same = ref items;
                        same = Array.Empty<float>();
                        if (rest.Count == 0)   // <- MUST-NOT-FIRE here
                            return 1f;
                        var most = 0;
                        for (var j = 0; j < rest.Count; j++)
                            most++;
                        return (float)(zeros + rest.Count - most) / items.Count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1616")]
        public Task CC1616Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1616",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1616);

        // CC-1617: Reading Once adds to the list Run passes, so the counters no longer add up to Count.
        private const string Source1617 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1617
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static readonly List<float> Shared = new List<float> { 0f };
                    private static readonly Lazy<int> Once = new Lazy<int>(static () =>
                    {
                        Shared.Add(0f);
                        return 1;
                    });

                    public static float Run() => Share(Shared);

                    private static float Share(IReadOnlyList<float> items)
                    {
                        if (items.Count == 0)
                            return 0f;
                        var zeros = 0;
                        var rest = new List<float>(items.Count);
                        for (var i = 0; i < items.Count; i++)
                        {
                            if (items[i] == 0f)
                            {
                                zeros++;
                                continue;
                            }

                            rest.Add(items[i]);
                        }

                        Console.WriteLine(Once.Value);
                        if (rest.Count == 0)   // <- MUST-NOT-FIRE here
                            return 1f;
                        var most = 0;
                        for (var j = 0; j < rest.Count; j++)
                            most++;
                        return (float)(zeros + rest.Count - most) / items.Count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1617")]
        public Task CC1617Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1617",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1617);

        // CC-1618: Concatenating Loud runs ToString, which adds to the list Run passes.
        private const string Source1618 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1618
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static readonly List<float> Shared = new List<float> { 0f };
                    private sealed class Noisy
                    {
                        public override string ToString()
                        {
                            Shared.Add(0f);
                            return "noisy";
                        }
                    }

                    private static readonly Noisy Loud = new Noisy();

                    public static float Run() => Share(Shared);

                    private static float Share(IReadOnlyList<float> items)
                    {
                        if (items.Count == 0)
                            return 0f;
                        var zeros = 0;
                        var rest = new List<float>(items.Count);
                        for (var i = 0; i < items.Count; i++)
                        {
                            if (items[i] == 0f)
                            {
                                zeros++;
                                continue;
                            }

                            rest.Add(items[i]);
                        }

                        Console.WriteLine("after " + Loud);
                        if (rest.Count == 0)   // <- MUST-NOT-FIRE here
                            return 1f;
                        var most = 0;
                        for (var j = 0; j < rest.Count; j++)
                            most++;
                        return (float)(zeros + rest.Count - most) / items.Count;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1618")]
        public Task CC1618Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1618",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1618);
    }
}
