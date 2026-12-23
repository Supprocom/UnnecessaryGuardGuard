using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Needed checks after code that runs without a written call or before a value is set, and README's public example.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesHiddenCodeTests
    {
        // CC-1730: Another project of the solution can call Submit with null.
        private const string Source1730 =
            """"
            using System;
            namespace CanonicalCase_1730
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

        [Fact(DisplayName = "CC-1730")]
        public Task CC1730Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1730",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1730);

        // CC-1731: Dispose runs at the end of the using and clears _name, and without the check Length reads through null.
        private const string Source1731 =
            """"
            using System;
            namespace CanonicalCase_1731
            {
                // BEGIN_CITED
                public sealed class Session
                {
                    private string? _name = "open";
                    private Closer? _closer;

                    private sealed class Closer : IDisposable
                    {
                        private readonly Session _owner;

                        public Closer(Session owner) => _owner = owner;

                        public void Dispose() => _owner._name = null;
                    }

                    public void Prepare() => _closer = new Closer(this);

                    public void Close() => _name = null;

                    public int Measure()
                    {
                        if (_name is null)
                            return 0;
                        using (_closer)
                        {
                        }

                        if (_name is null)   // <- MUST-NOT-FIRE here
                            return -1;
                        return _name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1731")]
        public Task CC1731Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1731",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1731);

        // CC-1732: The foreach calls MoveNext, which clears _name, and without the check Length reads through null.
        private const string Source1732 =
            """"
            using System;
            namespace CanonicalCase_1732
            {
                // BEGIN_CITED
                public sealed class Session
                {
                    private string? _name = "open";
                    private Drain? _drain;

                    private sealed class Drain
                    {
                        private readonly Session _owner;

                        public Drain(Session owner) => _owner = owner;

                        public int Current => 0;

                        public Drain GetEnumerator() => this;

                        public bool MoveNext()
                        {
                            _owner._name = null;
                            return false;
                        }
                    }

                    public void Prepare() => _drain = new Drain(this);

                    public void Close() => _name = null;

                    public int Measure()
                    {
                        if (_name is null)
                            return 0;
                        foreach (var item in _drain!)
                        {
                        }

                        if (_name is null)   // <- MUST-NOT-FIRE here
                            return -1;
                        return _name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1732")]
        public Task CC1732Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1732",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1732);

        // CC-1733: The text calls ToString, which clears _name, and without the check Length reads through null.
        private const string Source1733 =
            """"
            using System;
            namespace CanonicalCase_1733
            {
                // BEGIN_CITED
                public sealed class Session
                {
                    private string? _name = "open";
                    public override string ToString()
                    {
                        _name = null;
                        return "session";
                    }

                    public void Close() => _name = null;

                    public int Measure()
                    {
                        if (_name is null)
                            return 0;
                        Console.WriteLine($"{this}");
                        if (_name is null)   // <- MUST-NOT-FIRE here
                            return -1;
                        return _name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1733")]
        public Task CC1733Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1733",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1733);

        // CC-1734: Setting Length to 0 empties the array, and without the check element 0 of an empty array is read.
        private const string Source1734 =
            """"
            using System;
            namespace CanonicalCase_1734
            {
                // BEGIN_CITED
                public static class Entry
                {
                    public static bool First(System.Collections.BitArray bits)
                    {
                        if (bits.Count == 0)
                            return false;
                        bits.Length = 0;
                        if (bits.Count == 0)   // <- MUST-NOT-FIRE here
                            return false;
                        return bits[0];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1734")]
        public Task CC1734Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1734",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1734);

        // CC-1735: The base constructor calls Describe while _title is still null, and without the check Length reads through null.
        private const string Source1735 =
            """"
            using System;
            namespace CanonicalCase_1735
            {
                // BEGIN_CITED
                internal abstract class View
                {
                    protected View() => Width = Describe();
                    internal int Width { get; }
                    protected abstract int Describe();
                }

                internal sealed class Page : View
                {
                    private readonly string _title;

                    internal Page() => _title = "page";

                    protected override int Describe()
                    {
                        if (_title == null)   // <- MUST-NOT-FIRE here
                            return 0;
                        return _title.Length;
                    }
                }

                public static class Entry
                {
                    public static int Run() => new Page().Width;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1735")]
        public Task CC1735Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1735",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1735);

        // CC-1736: The constructor hands this to Registry before it sets _title, and without the check Length reads through null.
        private const string Source1736 =
            """"
            using System;
            namespace CanonicalCase_1736
            {
                // BEGIN_CITED
                internal static class Registry
                {
                    internal static int Total;

                    internal static void Add(Page page) => Total += page.Describe();
                }

                internal sealed class Page
                {
                    private readonly string _title;

                    internal Page()
                    {
                        Registry.Add(this);
                        _title = "page";
                    }

                    internal int Describe()
                    {
                        if (_title == null)   // <- MUST-NOT-FIRE here
                            return 0;
                        return _title.Length;
                    }
                }

                public static class Entry
                {
                    public static int Run() => new Page().Describe();
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1736")]
        public Task CC1736Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1736",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1736);

        // CC-1737: The static constructor calls Scale while _step is still 0, and without the check the division throws.
        private const string Source1737 =
            """"
            using System;
            namespace CanonicalCase_1737
            {
                // BEGIN_CITED
                internal static class Table
                {
                    private static readonly int _step;
                    internal static readonly int First;

                    static Table()
                    {
                        First = Scale();
                        _step = 4;
                    }

                    internal static int Scale()
                    {
                        if (_step == 0)   // <- MUST-NOT-FIRE here
                            return 0;
                        return 100 / _step;
                    }
                }

                public static class Entry
                {
                    public static int Run() => Table.First + Table.Scale();
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1737")]
        public Task CC1737Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1737",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1737);

        // CC-1738: New Handle(null) throws before _name is set, and the finalizer still runs.
        private const string Source1738 =
            """"
            using System;
            namespace CanonicalCase_1738
            {
                // BEGIN_CITED
                internal sealed class Handle
                {
                    private readonly string _name;

                    internal Handle(string? name)
                    {
                        ArgumentNullException.ThrowIfNull(name);
                        _name = name;
                    }

                    ~Handle()
                    {
                        if (_name == null)   // <- MUST-NOT-FIRE here
                            return;
                        Console.WriteLine(_name.Length);
                    }
                }

                public static class Entry
                {
                    public static object Open(string? name) => new Handle(name);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1738")]
        public Task CC1738Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1738",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1738);

        // CC-1739: Close runs while Measure waits, and without the check Length reads through null.
        private const string Source1739 =
            """"
            using System;
            namespace CanonicalCase_1739
            {
                // BEGIN_CITED
                public sealed class Session
                {
                    private string? _name = "open";

                    public void Close() => _name = null;

                    public async System.Threading.Tasks.Task<int> Measure()
                    {
                        if (_name is null)
                            return 0;
                        await System.Threading.Tasks.Task.Yield();
                        if (_name is null)   // <- MUST-NOT-FIRE here
                            return -1;
                        return _name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1739")]
        public Task CC1739Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1739",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1739);

        // CC-1740: The caller can call Close between the two values, and without the check Length reads through null.
        private const string Source1740 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1740
            {
                // BEGIN_CITED
                public sealed class Session
                {
                    private string? _name = "open";

                    public void Close() => _name = null;

                    public IEnumerable<int> Lengths()
                    {
                        if (_name is null)
                            yield break;
                        yield return 1;
                        if (_name is null)   // <- MUST-NOT-FIRE here
                            yield break;
                        yield return _name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1740")]
        public Task CC1740Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1740",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1740);

        // CC-1741: The + operator clears _name, and without the check Length reads through null.
        private const string Source1741 =
            """"
            using System;
            namespace CanonicalCase_1741
            {
                // BEGIN_CITED
                public sealed class Session
                {
                    private string? _name = "open";
                    public static int operator +(Session session, int step)
                    {
                        session._name = null;
                        return step;
                    }

                    public void Close() => _name = null;

                    public int Measure()
                    {
                        if (_name is null)
                            return 0;
                        Console.WriteLine(this + 1);
                        if (_name is null)   // <- MUST-NOT-FIRE here
                            return -1;
                        return _name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1741")]
        public Task CC1741Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1741",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1741);

        // CC-1742: Deconstruct clears _name, and without the check Length reads through null.
        private const string Source1742 =
            """"
            using System;
            namespace CanonicalCase_1742
            {
                // BEGIN_CITED
                public sealed class Session
                {
                    private string? _name = "open";
                    public void Deconstruct(out int first, out int second)
                    {
                        _name = null;
                        first = 0;
                        second = 0;
                    }

                    public void Close() => _name = null;

                    public int Measure()
                    {
                        if (_name is null)
                            return 0;
                        var (first, second) = this;
                        Console.WriteLine(first + second);
                        if (_name is null)   // <- MUST-NOT-FIRE here
                            return -1;
                        return _name.Length;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1742")]
        public Task CC1742Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1742",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1742);

        // CC-1743: New Named(null) throws before _name is set, and the base finalizer still calls Report.
        private const string Source1743 =
            """"
            using System;
            namespace CanonicalCase_1743
            {
                // BEGIN_CITED
                internal abstract class Tracked
                {
                    ~Tracked() => Report();

                    internal abstract void Report();
                }

                internal sealed class Named : Tracked
                {
                    private readonly string _name;

                    internal Named(string? name)
                    {
                        ArgumentNullException.ThrowIfNull(name);
                        _name = name;
                    }

                    internal override void Report()
                    {
                        if (_name == null)   // <- MUST-NOT-FIRE here
                            return;
                        Console.WriteLine(_name.Length);
                    }
                }

                public static class Entry
                {
                    public static object Open(string? name) => new Named(name);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1743")]
        public Task CC1743Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1743",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1743);
    }
}
