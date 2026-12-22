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
    }
}
