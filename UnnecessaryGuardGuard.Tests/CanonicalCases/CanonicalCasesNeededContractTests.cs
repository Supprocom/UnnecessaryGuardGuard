using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Needed checks that a range contract made UGG call unnecessary, one case for each fault.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNeededContractTests
    {
        // CC-1595: Make puts 99 in through Add, and only the check refuses it.
        private const string Source1595 =
            """"
            using System;
            using System.Collections.Generic;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1595
            {
                // BEGIN_CITED
                internal sealed class Levels : System.Collections.IEnumerable
                {
                    private readonly List<int> _levels = new List<int>();

                    public void Add([InRange(0, 10)] int level)
                    {
                        if (level > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(level));
                        _levels.Add(level);
                    }

                    public System.Collections.IEnumerator GetEnumerator() => _levels.GetEnumerator();
                }

                public static class Entry
                {
                    public static object Make()
                    {
                        Levels levels = [99];
                        return levels;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1595")]
        public Task CC1595Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1595",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1595);

        // CC-1596: The initializer sets High first, so its setter reads Low as 0 and only the check stops it.
        private const string Source1596 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1596
            {
                // BEGIN_CITED
                internal sealed class Band
                {
                    [InRange(1, 5)] internal int Low { get; set; }

                    internal int High
                    {
                        get => 0;
                        set
                        {
                            if (Low < 1)   // <- MUST-NOT-FIRE here
                                throw new InvalidOperationException(value.ToString());
                        }
                    }
                }

                public static class Entry
                {
                    public static object Make() => new Band { High = 1, Low = 2 };
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1596")]
        public Task CC1596Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1596",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1596);

        // CC-1597: New Bare() leaves Size at 0 although the member is required, and without the check the division throws.
        private const string Source1597 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1597
            {
                // BEGIN_CITED
                internal class Pool
                {
                    [InRange(1, 5)] internal required int Size { get; set; }
                }

                internal sealed class Bare : Pool
                {
                    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
                    internal Bare() { }
                }

                public static class Entry
                {
                    private static int Share(Pool pool)
                    {
                        if (pool.Size < 1)   // <- MUST-NOT-FIRE here
                            return 0;
                        return 100 / pool.Size;
                    }

                    public static int Both() => Share(new Pool { Size = 2 }) + Share(new Bare());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1597")]
        public Task CC1597Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1597",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1597);

        // CC-1598: Early runs Peek before Limit is set, so Limit is 0 there and without the check the division throws.
        private const string Source1598 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1598
            {
                // BEGIN_CITED
                internal static class Settings
                {
                    internal static readonly int Early = Peek();

                    [InRange(1, 5)] internal static int Limit = 2;

                    private static int Peek()
                    {
                        if (Limit < 1)   // <- MUST-NOT-FIRE here
                            return 0;
                        return 100 / Limit;
                    }
                }

                public static class Entry
                {
                    public static int Run() => Settings.Early;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1598")]
        public Task CC1598Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1598",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1598);

        // CC-1599: New Ticket(99) is checked by nothing, and only the check refuses the seat.
        private const string Source1599 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1599
            {
                // BEGIN_CITED
                internal sealed record Ticket([property: InRange(0, 10)] int Seat);
                public static class Entry
                {
                    private static int Row(Ticket ticket)
                    {
                        if (ticket.Seat > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(ticket));
                        return ticket.Seat;
                    }

                    public static int Run() => Row(new Ticket(99));
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1599")]
        public Task CC1599Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1599",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1599);

        // CC-1600: Run adds 99 with the operator, and only the check refuses it.
        private const string Source1600 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1600
            {
                // BEGIN_CITED
                internal sealed class Meter
                {
                    public static int operator +(Meter meter, [InRange(0, 10)] int step)
                    {
                        if (step > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(step));
                        return step;
                    }
                }

                public static class Entry
                {
                    public static int Run() => new Meter() + 99;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1600")]
        public Task CC1600Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1600",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1600);

        // CC-1601: Run writes 99 through the reference, and only the check refuses it.
        private const string Source1601 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1601
            {
                // BEGIN_CITED
                internal sealed class Gauge
                {
                    private int _level;

                    [InRange(0, 10)] internal ref int Level => ref _level;
                }

                public static class Entry
                {
                    private static int Read(Gauge gauge)
                    {
                        if (gauge.Level > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(gauge));
                        return gauge.Level;
                    }

                    public static int Run()
                    {
                        var gauge = new Gauge();
                        ref int level = ref gauge.Level;
                        level = 99;
                        return Read(gauge);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1601")]
        public Task CC1601Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1601",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1601);

        // CC-1602: Run writes 99 through the indexer, and only the check refuses it.
        private const string Source1602 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1602
            {
                // BEGIN_CITED
                internal sealed class Gauge
                {
                    private int _level;

                    [InRange(0, 10)] internal int this[int slot]
                    {
                        get => _level + slot;
                        set => _level = value;
                    }
                }

                public static class Entry
                {
                    private static int Read(Gauge gauge)
                    {
                        if (gauge[0] > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(gauge));
                        return gauge[0];
                    }

                    public static int Run()
                    {
                        var gauge = new Gauge();
                        gauge[0] = 99;
                        return Read(gauge);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1602")]
        public Task CC1602Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1602",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1602);

        // CC-1603: Run writes 99 through IWritable, which asks nothing, and only the check refuses it.
        private const string Source1603 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1603
            {
                // BEGIN_CITED
                internal interface IWritable { int Level { get; set; } }
                internal sealed class Gauge : IWritable
                {
                    [InRange(0, 10)] public int Level { get; set; }
                }

                public static class Entry
                {
                    private static int Read(Gauge gauge)
                    {
                        if (gauge.Level > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(gauge));
                        return gauge.Level;
                    }

                    public static int Run()
                    {
                        var gauge = new Gauge();
                        ((IWritable)gauge).Level = 99;
                        return Read(gauge);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1603")]
        public Task CC1603Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1603",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1603);

        // CC-1604: Int.TryParse writes 99 into the field, and only the check refuses it.
        private const string Source1604 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1604
            {
                // BEGIN_CITED
                internal sealed class Gauge
                {
                    [InRange(0, 10)] internal int Level;
                }

                public static class Entry
                {
                    private static int Read(Gauge gauge)
                    {
                        if (gauge.Level > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(gauge));
                        return gauge.Level;
                    }

                    public static int Run()
                    {
                        var gauge = new Gauge();
                        int.TryParse("99", out gauge.Level);
                        return Read(gauge);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1604")]
        public Task CC1604Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1604",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1604);

        // CC-1605: Set puts 99 into the field the getter returns, and only the check refuses it.
        private const string Source1605 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1605
            {
                // BEGIN_CITED
                internal sealed class Gauge
                {
                    private int _level;

                    [InRange(0, 10)] internal int Level => _level;

                    internal void Set(int level) => _level = level;
                }

                public static class Entry
                {
                    private static int Read(Gauge gauge)
                    {
                        if (gauge.Level > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(gauge));
                        return gauge.Level;
                    }

                    public static int Run()
                    {
                        var gauge = new Gauge();
                        gauge.Set(99);
                        return Read(gauge);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1605")]
        public Task CC1605Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1605",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1605);

        // CC-1606: Nothing sets Size, so it is 0, and without the check the division throws.
        private const string Source1606 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1606
            {
                // BEGIN_CITED
                internal sealed class Pool
                {
                    [InRange(1, 5)] internal int Size { get; set; }
                }

                public static class Entry
                {
                    private static int Share(Pool pool)
                    {
                        if (pool.Size < 1)   // <- MUST-NOT-FIRE here
                            return 0;
                        return 100 / pool.Size;
                    }

                    public static int Run() => Share(new Pool());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1606")]
        public Task CC1606Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1606",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1606);

        // CC-1607: Code outside the library sets Level to 99, and only the check refuses it.
        private const string Source1607 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1607
            {
                // BEGIN_CITED
                public sealed class Setting
                {
                    [InRange(0, 10)] public int Level { get; set; }
                }

                public static class Reader
                {
                    public static int Read(Setting setting)
                    {
                        if (setting.Level > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(setting));
                        return setting.Level;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1607")]
        public Task CC1607Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1607",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1607,
                isPackable: true);

        // CC-1609: Make creates a Pool without setting Size, and without the check the division throws.
        private const string Source1609 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1609
            {
                // BEGIN_CITED
                internal sealed class Pool
                {
                    [InRange(1, 5)] internal int Size { get; set; }
                }

                public static class Entry
                {
                    private static T Make<T>() where T : new() => new T();

                    private static int Share(Pool pool)
                    {
                        if (pool.Size < 1)   // <- MUST-NOT-FIRE here
                            return 0;
                        return 100 / pool.Size;
                    }

                    public static int Run() => Share(new Pool { Size = 2 }) + Share(Make<Pool>());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1609")]
        public Task CC1609Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1609",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1609);

        // CC-1610: Run passes default(Slot), whose Size is 0, and without the check the division throws.
        private const string Source1610 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1610
            {
                // BEGIN_CITED
                internal struct Slot
                {
                    [InRange(1, 5)] internal int Size;

                    internal Slot(int size)
                    {
                        Size = 2;
                        Console.WriteLine(size);
                    }
                }

                public static class Entry
                {
                    private static int Share(Slot slot)
                    {
                        if (slot.Size < 1)   // <- MUST-NOT-FIRE here
                            return 0;
                        return 100 / slot.Size;
                    }

                    public static int Run() => Share(new Slot(1)) + Share(default(Slot));
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1610")]
        public Task CC1610Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1610",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1610);

        // CC-1611: Run writes 99 through the reference Gauge gives, and only the check on IGauge refuses it.
        private const string Source1611 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1611
            {
                // BEGIN_CITED
                internal interface IGauge { [InRange(0, 10)] ref int Level { get; } }
                internal class Gauge : IGauge
                {
                    private int _level;

                    public ref int Level => ref _level;
                }

                public static class Entry
                {
                    private static int Read(IGauge gauge)
                    {
                        if (gauge.Level > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(gauge));
                        return gauge.Level;
                    }

                    public static int Run()
                    {
                        var gauge = new Gauge();
                        ref int level = ref gauge.Level;
                        level = 99;
                        return Read(gauge);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1611")]
        public Task CC1611Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1611",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1611);

        // CC-1612: Run calls Take(99) through a Func, and only the check refuses it.
        private const string Source1612 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1612
            {
                // BEGIN_CITED
                internal class Taker
                {
                    public int Take([InRange(0, 10)] int value)
                    {
                        if (value > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(value));
                        return value;
                    }
                }

                public static class Entry
                {
                    public static int Run()
                    {
                        Func<int, int> take = new Taker().Take;
                        return take(99);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1612")]
        public Task CC1612Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1612",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1612);

        // CC-1613: Run calls Take(99) through ITake on the derived class, and only the check refuses it.
        private const string Source1613 =
            """"
            using System;
            using UnnecessaryGuardGuard;
            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.ReturnValue | AttributeTargets.Field | AttributeTargets.Property)]
                public sealed class InRangeAttribute : Attribute { public InRangeAttribute(double minimum, double maximum) { } }
            }
            namespace CanonicalCase_1613
            {
                // BEGIN_CITED
                internal interface ITake { int Take(int value); }
                internal class Taker
                {
                    public int Take([InRange(0, 10)] int value)
                    {
                        if (value > 10)   // <- MUST-NOT-FIRE here
                            throw new ArgumentOutOfRangeException(nameof(value));
                        return value;
                    }
                }

                internal sealed class Shared : Taker, ITake { }
                public static class Entry
                {
                    public static int Run()
                    {
                        ITake take = new Shared();
                        return take.Take(99);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1613")]
        public Task CC1613Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1613",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1613);
    }
}
