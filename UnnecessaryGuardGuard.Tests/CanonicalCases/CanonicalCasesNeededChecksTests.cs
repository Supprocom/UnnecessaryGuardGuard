using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Checks that are needed and that UGG must not call unnecessary, one case for each way its analysis can go wrong there.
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

        // CC-1585: The comparer is handed out, so anyone can pass null as left; and right after `_last = left` only another caller of
        // the shared object can have cleared it, so the second check may be needed.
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
                        if (left is null)   // <- MUST-NOT-FIRE here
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

        // CC-1591: Run clears the list after making the iterator and before asking it, so without the check element 0 of an empty list is read.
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

        // CC-1619: Same is items itself, and adding to it leaves the counters short of Count.
        private const string Source1619 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1619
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

                        var same = (List<float>)items;
                        same.Add(1f);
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

        [Fact(DisplayName = "CC-1619")]
        public Task CC1619Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1619",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1619);

        // CC-1620: Reading Touched adds to the list Run passes.
        private const string Source1620 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1620
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static readonly List<float> Shared = new List<float> { 0f };
                    private static int Touched
                    {
                        get
                        {
                            Shared.Add(0f);
                            return Shared.Count;
                        }
                    }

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

                        Console.WriteLine(Touched);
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

        [Fact(DisplayName = "CC-1620")]
        public Task CC1620Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1620",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1620);

        // CC-1621: WriteLine runs ToString, which runs the delegate, so a call with no pairs still has that effect.
        private const string Source1621 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1621
            {
                // BEGIN_CITED
                public sealed class Pairs
                {
                    private sealed class Holder
                    {
                        public Action? Run;

                        public override string ToString()
                        {
                            Run?.Invoke();
                            return "holder";
                        }
                    }

                    private readonly Holder _holder = new Holder();
                    private int _seen;

                    public Pairs() => _holder.Run = () => _seen++;

                    public int[] Make(IReadOnlyList<int> items)
                    {
                        if (items.Count <= 1)   // <- MUST-NOT-FIRE here
                            return Array.Empty<int>();
                        var pairs = 0;
                        for (var i = 0; i < items.Count; i++)
                            for (var j = i + 1; j < items.Count; j++)
                                pairs++;
                        var result = new int[pairs];
                        Order(result);
                        return result;
                    }

                    private void Order(int[] values)
                    {
                        Console.WriteLine(_holder);
                        for (var i = 1; i < values.Length; i++)
                            _seen += values[i];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1621")]
        public Task CC1621Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1621",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1621);

        // CC-1622: With count 0 and first 5 the sum is 5 while first is then 0, so the range is not empty.
        private const string Source1622 =
            """"
            using System;
            namespace CanonicalCase_1622
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static int Sink;

                    public static void Scan(int first, int count)
                    {
                        if (count != 0)
                            return;
                        int end = first + (first = count);
                        if (first < end)   // <- MUST-NOT-FIRE here
                            Sink = 1;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1622")]
        public Task CC1622Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1622",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1622);

        // CC-1623: Other passes one element and an empty b through ICore, and without the check b[0] is read.
        private const string Source1623 =
            """"
            using System;
            namespace CanonicalCase_1623
            {
                // BEGIN_CITED
                internal interface ICore { float Core(ReadOnlySpan<float> a, ReadOnlySpan<float> b); }
                internal sealed class Impl : ICore
                {
                    public float Core(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
                    {
                        var pairs = checked((int)((long)a.Length * (a.Length - 1L) / 2L));
                        if (pairs == 0)   // <- MUST-NOT-FIRE here
                            return float.NaN;
                        var found = 0;
                        for (var i = 0; i < a.Length; i++)
                        {
                            var first = b[i];
                            for (var j = i + 1; j < a.Length; j++)
                                if (a[j] != first)
                                    found++;
                        }

                        if (found == 0)
                            return float.NaN;
                        return found;
                    }
                }

                public static class Entry
                {
                    public static float Run(ReadOnlySpan<float> x, ReadOnlySpan<float> y, int width) => new Impl().Core(x.Slice(0, width), y.Slice(0, width));

                    public static float Other(ReadOnlySpan<float> x, ReadOnlySpan<float> y) => ((ICore)new Impl()).Core(x, y);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1623")]
        public Task CC1623Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1623",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1623);

        // CC-1624: Other passes one element and an empty b by the base class, and without the check b[0] is read.
        private const string Source1624 =
            """"
            using System;
            namespace CanonicalCase_1624
            {
                // BEGIN_CITED
                internal class Root
                {
                    internal virtual float Core(ReadOnlySpan<float> a, ReadOnlySpan<float> b) => 0;
                }

                internal class Middle : Root
                {
                    internal override float Core(ReadOnlySpan<float> a, ReadOnlySpan<float> b) => 1;
                }

                internal sealed class Leaf : Middle
                {
                    internal override float Core(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
                    {
                        var pairs = checked((int)((long)a.Length * (a.Length - 1L) / 2L));
                        if (pairs == 0)   // <- MUST-NOT-FIRE here
                            return float.NaN;
                        var found = 0;
                        for (var i = 0; i < a.Length; i++)
                        {
                            var first = b[i];
                            for (var j = i + 1; j < a.Length; j++)
                                if (a[j] != first)
                                    found++;
                        }

                        if (found == 0)
                            return float.NaN;
                        return found;
                    }
                }

                public static class Entry
                {
                    public static float Run(ReadOnlySpan<float> x, ReadOnlySpan<float> y, int width) => new Leaf().Core(x.Slice(0, width), y.Slice(0, width));

                    public static float Other(ReadOnlySpan<float> x, ReadOnlySpan<float> y)
                    {
                        Middle leaf = new Leaf();
                        return leaf.Core(x, y);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1624")]
        public Task CC1624Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1624",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1624);

        // CC-1625: Next sets width to 0 between the two cuts, so a has elements and b none.
        private const string Source1625 =
            """"
            using System;
            namespace CanonicalCase_1625
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static float Run(ReadOnlySpan<float> x, ReadOnlySpan<float> y, int width) => Core(x.Slice(0, width), y.Slice(Next(ref width), width));

                    private static int Next(ref int width)
                    {
                        width = 0;
                        return 0;
                    }

                    private static float Core(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
                    {
                        var pairs = checked((int)((long)a.Length * (a.Length - 1L) / 2L));
                        if (pairs == 0)   // <- MUST-NOT-FIRE here
                            return float.NaN;
                        var found = 0;
                        for (var i = 0; i < a.Length; i++)
                        {
                            var first = b[i];
                            for (var j = i + 1; j < a.Length; j++)
                                if (a[j] != first)
                                    found++;
                        }

                        if (found == 0)
                            return float.NaN;
                        return found;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1625")]
        public Task CC1625Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1625",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1625);

        // CC-1626: Length is another name for width and is set to 0 between the two cuts.
        private const string Source1626 =
            """"
            using System;
            namespace CanonicalCase_1626
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static float Run(ReadOnlySpan<float> x, ReadOnlySpan<float> y, int width)
                    {
                        ref int length = ref Same(ref width);
                        return Core(x.Slice(0, width), y.Slice(length = 0, width));
                    }

                    private static ref int Same(ref int value) => ref value;

                    private static float Core(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
                    {
                        var pairs = checked((int)((long)a.Length * (a.Length - 1L) / 2L));
                        if (pairs == 0)   // <- MUST-NOT-FIRE here
                            return float.NaN;
                        var found = 0;
                        for (var i = 0; i < a.Length; i++)
                        {
                            var first = b[i];
                            for (var j = i + 1; j < a.Length; j++)
                                if (a[j] != first)
                                    found++;
                        }

                        if (found == 0)
                            return float.NaN;
                        return found;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1626")]
        public Task CC1626Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1626",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1626);

        // CC-1627: Alias empties b, so with one element in a only the check keeps b[0] from being read.
        private const string Source1627 =
            """"
            using System;
            namespace CanonicalCase_1627
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static float Run(ReadOnlySpan<float> x, ReadOnlySpan<float> y, int width) => Core(x.Slice(0, width), y.Slice(0, width));

                    private static float Core(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
                    {
                        var pairs = checked((int)((long)a.Length * (a.Length - 1L) / 2L));
                        if (pairs == 0)   // <- MUST-NOT-FIRE here
                            return float.NaN;
                        ref ReadOnlySpan<float> alias = ref b;
                        alias = alias.Slice(alias.Length);
                        var found = 0;
                        for (var i = 0; i < a.Length; i++)
                        {
                            var first = b[i];
                            for (var j = i + 1; j < a.Length; j++)
                                if (a[j] != first)
                                    found++;
                        }

                        if (found == 0)
                            return float.NaN;
                        return found;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1627")]
        public Task CC1627Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1627",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1627);

        // CC-1628: With DEBUG not defined the assert is never run, so First(null) needs the check.
        private const string Source1628 =
            """"
            using System;
            namespace CanonicalCase_1628
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static int First(string? text)
                    {
                        System.Diagnostics.Debug.Assert(text!.Length > 0);
                        if (text is null)   // <- MUST-NOT-FIRE here
                            return 0;
                        return text[0];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1628")]
        public Task CC1628Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1628",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1628);

        // CC-1629: For a large kind the int cost at int.MaxValue wraps below the budget, and the search alone does not then end there.
        private const string Source1629 =
            """"
            using System;
            namespace CanonicalCase_1629
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static long Largest(int kind, long budget)
                    {
                        if (Cost(kind, int.MaxValue) <= budget)   // <- MUST-NOT-FIRE here
                            return int.MaxValue;
                        long low = 1;
                        long high = int.MaxValue;
                        while (low < high)
                        {
                            var middle = low + ((high - low + 1) / 2);
                            if (Cost(kind, middle) <= budget)
                                low = middle;
                            else
                                high = middle - 1;
                        }

                        return low;
                    }

                    private static int Cost(int kind, long size) => kind switch
                    {
                        > 3 => Cost(kind - 1, size) + 100000,
                        3 => (int)size,
                        _ => 0
                    };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1629")]
        public Task CC1629Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1629",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1629);

        // CC-1630: With no params array the walk still casts each returned value, and a return that is no literal throws.
        private const string Source1630 =
            """"
            using System;
            using System.Linq;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            namespace CanonicalCase_1630
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static int _seen;

                    public static void Scan(IOperation[] roots, IParameterSymbol[] all)
                    {
                        foreach (IOperation root in roots)
                        {
                            IParameterSymbol[] wanted = all.Where(p => p.IsParams).ToArray();
                            if (wanted.Length == 0)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            Finder finder = new Finder(wanted);
                            finder.Visit(root);
                        }
                    }

                    private static void Report() => _seen++;

                    private static bool Reads(IOperation value, IParameterSymbol[] wanted) =>
                        value is not null && value.DescendantsAndSelf().OfType<IParameterReferenceOperation>()
                            .FirstOrDefault(r => wanted.Any(p => SymbolEqualityComparer.Default.Equals(p, r.Parameter))) is not null;

                    private sealed class Finder : OperationWalker
                    {
                        private readonly IParameterSymbol[] _wanted;

                        internal Finder(IParameterSymbol[] wanted)
                        {
                            _wanted = wanted;
                        }

                        public override void VisitReturn(IReturnOperation operation)
                        {
                            if (Reads(operation.ReturnedValue!, _wanted))
                                Report();
                            var literal = (ILiteralOperation)operation.ReturnedValue!;
                            base.VisitReturn(operation);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1630")]
        public Task CC1630Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1630",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1630,
                roslynReferences: true);

        // CC-1631: With no slots the size is 0 and Bump makes the count 1, so only the check keeps the page out.
        private const string Source1631 =
            """"
            using System;
            namespace CanonicalCase_1631
            {
                // BEGIN_CITED
                internal static class Entry
                {
                    private readonly struct Page
                    {
                        internal Page(nuint bytes, int first, int count) { Bytes = bytes; First = first; Count = count; }
                        internal readonly nuint Bytes;
                        internal readonly int First;
                        internal readonly int Count;
                    }

                    private static readonly Page[] Pages = new Page[16];
                    internal static int Sink;

                    internal static void Fill(int index, int slots, int size)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
                        nuint stride = checked((nuint)size);
                        Store(index, slots, stride);
                    }

                    private static void Store(int index, int slots, nuint stride)
                    {
                        int count = slots;
                        nuint bytes = checked(stride * (nuint)count);
                        Bump();
                        Pages[index] = new Page(bytes, index, count);

                        void Bump() => count++;
                    }

                    internal static void Sweep()
                    {
                        foreach (ref readonly Page page in Pages.AsSpan())
                        {
                            if (page.Bytes == 0)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            int end = page.First + page.Count;
                            for (int i = page.First; i < end; i++)
                                Sink = i;
                        }
                    }
                }

                public static class Driver
                {
                    public static void Run(int slots, int size)
                    {
                        Entry.Fill(0, slots, size);
                        Entry.Sweep();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1631")]
        public Task CC1631Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1631",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1631);

        // CC-1632: The deconstruction stores a page of 0 bytes with a count, which only the check keeps out.
        private const string Source1632 =
            """"
            using System;
            namespace CanonicalCase_1632
            {
                // BEGIN_CITED
                internal static class Entry
                {
                    private readonly struct Page
                    {
                        internal Page(nuint bytes, int first, int count) { Bytes = bytes; First = first; Count = count; }
                        internal readonly nuint Bytes;
                        internal readonly int First;
                        internal readonly int Count;
                    }

                    private static readonly Page[] Pages = new Page[16];
                    internal static int Sink;

                    internal static void Fill(int index, int slots, int size)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
                        nuint stride = checked((nuint)size);
                        Store(index, slots, stride);
                    }

                    private static void Store(int index, int slots, nuint stride)
                    {
                        (Pages[index], Sink) = (new Page(0, index, slots), (int)stride);
                    }

                    internal static void Sweep()
                    {
                        foreach (ref readonly Page page in Pages.AsSpan())
                        {
                            if (page.Bytes == 0)   // <- MUST-NOT-FIRE here
                            {
                                continue;
                            }

                            int end = page.First + page.Count;
                            for (int i = page.First; i < end; i++)
                                Sink = i;
                        }
                    }
                }

                public static class Driver
                {
                    public static void Run(int slots, int size)
                    {
                        Entry.Fill(0, slots, size);
                        Entry.Sweep();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1632")]
        public Task CC1632Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1632",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1632);

        // CC-1633: Drop sets _slots to null and leaves the count, and the next Grow passes that pair to Copy.
        private const string Source1633 =
            """"
            using System;
            namespace CanonicalCase_1633
            {
                // BEGIN_CITED
                internal sealed class Ring
                {
                    private int[]? _slots;
                    private int _capacity;
                    internal int Sum;

                    private void Copy(int[]? source, int count)
                    {
                        if (source == null)   // <- MUST-NOT-FIRE here
                            return;
                        for (int i = 0; i < count; i++)
                            Sum += source[i];
                    }

                    internal void Grow(int next)
                    {
                        int[]? old = _slots;
                        int oldCapacity = _capacity;
                        Copy(old, oldCapacity);
                        _slots = new int[next];
                        _capacity = next;
                    }

                    internal void Drop()
                    {
                        Ring other = this;
                        other._slots = null;
                    }
                }

                public static class Entry
                {
                    public static int Run()
                    {
                        var ring = new Ring();
                        ring.Grow(4);
                        ring.Drop();
                        ring.Grow(8);
                        return ring.Sum;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1633")]
        public Task CC1633Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1633",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1633);

        // CC-1634: The text gives a count and no array, and without the check Copy reads through null.
        private const string Source1634 =
            """"
            using System;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            namespace CanonicalCase_1634
            {
                // BEGIN_CITED
                internal sealed class Ring
                {
                    [JsonInclude] private int[]? _slots;
                    [JsonInclude] private int _capacity;
                    internal int Sum;

                    private void Copy(int[]? source, int count)
                    {
                        if (source == null)   // <- MUST-NOT-FIRE here
                            return;
                        for (int i = 0; i < count; i++)
                            Sum += source[i];
                    }

                    internal void Grow(int next)
                    {
                        int[]? old = _slots;
                        int oldCapacity = _capacity;
                        Copy(old, oldCapacity);
                        _slots = new int[next];
                        _capacity = next;
                    }
                }

                public static class Entry
                {
                    public static int Run(string json)
                    {
                        Ring ring = JsonSerializer.Deserialize<Ring>(json)!;
                        ring.Grow(8);
                        return ring.Sum;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1634")]
        public Task CC1634Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1634",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1634);

        // CC-1635: After the swap a holds what b held, which the first check never saw.
        private const string Source1635 =
            """"
            using System;
            namespace CanonicalCase_1635
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static void Run(int a, int b)
                    {
                        if (a < 0)
                            throw new ArgumentOutOfRangeException(nameof(a));
                        (a, b) = (b, a);
                        if (a < 0)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(a));
                        Console.WriteLine(a + b);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1635")]
        public Task CC1635Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1635",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1635);

        // CC-1636: Reset puts -1 into _size, and only the check then returns the other value.
        private const string Source1636 =
            """"
            using System;
            namespace CanonicalCase_1636
            {
                // BEGIN_CITED
                public sealed class Sizes
                {
                    private int _size = 1;
                    private int _other = 1;

                    public void Reset() => (_size, _other) = (-1, 0);

                    public int Read()
                    {
                        if (_size < 0)   // <- MUST-NOT-FIRE here
                            return _other;
                        return 0;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1636")]
        public Task CC1636Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1636",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1636);

        // CC-1637: The getter returns the time since Start, which is above 0 although the field stays 0.
        private const string Source1637 =
            """"
            using System;
            namespace CanonicalCase_1637
            {
                // BEGIN_CITED
                internal sealed class Timer
                {
                    internal int Elapsed { get => Environment.TickCount - field; }

                    internal Timer() => Elapsed = 0;
                }

                public static class Entry
                {
                    public static int Read()
                    {
                        var timer = new Timer();
                        if (timer.Elapsed > 0)   // <- MUST-NOT-FIRE here
                            return timer.Elapsed;
                        return -1;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1637")]
        public Task CC1637Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1637",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1637);

        // CC-1638: First runs Read before Limit is set, so Limit is 0 there.
        private const string Source1638 =
            """"
            using System;
            namespace CanonicalCase_1638
            {
                // BEGIN_CITED
                public static class Entry
                {
                    private static readonly int First = Read();
                    private static readonly int Limit = 5;

                    private static int Read()
                    {
                        if (Limit == 0)   // <- MUST-NOT-FIRE here
                            return 1;
                        return 2;
                    }

                    public static int Get() => First;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1638")]
        public Task CC1638Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1638",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1638);

        // CC-1639: Code outside the library calls Submit with null.
        private const string Source1639 =
            """"
            using System;
            namespace CanonicalCase_1639
            {
                // BEGIN_CITED
                public sealed class Order { }
                public static class Orders
                {
                    public static void Run() => Submit(new Order());

                    public static void Submit(Order order)
                    {
                        ArgumentNullException.ThrowIfNull(order);   // <- MUST-NOT-FIRE here
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1639")]
        public Task CC1639Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1639",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1639,
                isPackable: true);
    }
}
