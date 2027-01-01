using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A number written in code that is kept or returned is the same limit as one written at the comparison.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesKeptLiteralsTests
    {
        // CC-2946: the constructor writes the limit into a field that the queue is compared with.
        private const string Source2946 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2946
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max;
                    public Inbox()
                    {
                        _max = 100;   // <- MUST-FIRE here
                    }
                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2946")]
        public Task CC2946Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2946", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2946);

        // CC-2947: the limit is what a method returns, and the queue is compared with it.
        private const string Source2947 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2947
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private static int Max() => 100;   // <- MUST-FIRE here
                    public bool Post(string m)
                    {
                        if (_q.Count >= Max()) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2947")]
        public Task CC2947Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2947", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2947);

        // CC-2948: the limit is the initializer of a get-only property.
        private const string Source2948 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2948
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private int Max { get; } = 100;   // <- MUST-FIRE here
                    public bool Post(string m)
                    {
                        if (_q.Count >= Max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2948")]
        public Task CC2948Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2948", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2948);

        // CC-2949: the limit is the initializer of an instance readonly field.
        private const string Source2949 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2949
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max = 100;   // <- MUST-FIRE here
                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2949")]
        public Task CC2949Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2949", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2949);

        // CC-2950: the limit is handed on by a constructor initializer to the constructor that keeps it.
        private const string Source2950 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2950
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max;
                    public Inbox(int max) => _max = max;
                    public Inbox() : this(100)   // <- MUST-FIRE here
                    {
                    }
                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2950")]
        public Task CC2950Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2950", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2950);

        // CC-2951: twin of CC-2949: the field is only a multiplier, so the number bounds nothing.
        private const string Source2951 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2951
            {
                // BEGIN_CITED
                public sealed class Hasher
                {
                    private readonly int _factor = 397;   // <- MUST-NOT-FIRE here
                    public int Mix(int seed, int value) => unchecked((seed * _factor) ^ value);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2951")]
        public Task CC2951Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2951", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2951);

        // CC-2952: twin of CC-2949: the field is counted up, so it holds a count and the number is where it starts.
        private const string Source2952 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2952
            {
                // BEGIN_CITED
                public sealed class Tickets
                {
                    private int _next = 100;   // <- MUST-NOT-FIRE here
                    public bool TryTake(int end, out int ticket)
                    {
                        ticket = _next;
                        if (_next >= end) return false;
                        _next++;
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2952")]
        public Task CC2952Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2952", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2952);

        // CC-2953: twin of CC-2949: the type is configuration, whose initializer is the place for a default.
        private const string Source2953 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Class)]
                internal sealed class ConfigurationAttribute : Attribute { }
            }

            namespace CanonicalCase_2953
            {
                // BEGIN_CITED
                [UnnecessaryGuardGuard.Configuration]
                public sealed class InboxOptions
                {
                    public int Max { get; } = 100;   // <- MUST-NOT-FIRE here
                }

                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly InboxOptions _options;
                    public Inbox(InboxOptions options) => _options = options;
                    public bool Post(string m)
                    {
                        if (_q.Count >= _options.Max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2953")]
        public Task CC2953Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2953", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2953);

        // CC-2954: twin of CC-2946: the constructor reads the limit, so no number is written in the code.
        private const string Source2954 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2954
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max;
                    public Inbox(string configured)
                    {
                        _max = int.Parse(configured, System.Globalization.CultureInfo.InvariantCulture);   // <- MUST-NOT-FIRE here
                    }
                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2954")]
        public Task CC2954Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2954", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2954);

        // CC-2955: twin of CC-2946: the field starts at zero, which is nobody's chosen number.
        private const string Source2955 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2955
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max;
                    public Inbox()
                    {
                        _max = 0;   // <- MUST-NOT-FIRE here
                    }
                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2955")]
        public Task CC2955Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2955", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2955);

        // CC-2956: twin of CC-2947: the method returns one of several numbers, which tells the caller the order of the two.
        private const string Source2956 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2956
            {
                // BEGIN_CITED
                public static class Sorter
                {
                    private static int Compare(string a, string b)
                    {
                        if (a.Length == b.Length) return 0;
                        if (a.Length > b.Length) return 1;   // <- MUST-NOT-FIRE here
                        return -1;
                    }

                    public static void Sort(List<string> items)
                    {
                        for (var i = 1; i < items.Count; i++)
                        {
                            for (var j = i; j > 0 && Compare(items[j - 1], items[j]) > 0; j--)
                            {
                                (items[j - 1], items[j]) = (items[j], items[j - 1]);
                            }
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2956")]
        public Task CC2956Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2956", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2956);

        // CC-2957: twin of CC-2949: the field holds the last place taken, and the number is where it starts.
        private const string Source2957 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2957
            {
                // BEGIN_CITED
                public sealed class Ordered
                {
                    private int _last = -1;   // <- MUST-NOT-FIRE here

                    public bool Take(int place)
                    {
                        if (place <= _last) return false;
                        _last = place;
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2957")]
        public Task CC2957Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2957", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2957);

        // CC-2970: a number that is mixed into a hash is part of a calculation, also where the result is a place.
        private const string Source2970 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2970
            {
                // BEGIN_CITED
                public sealed class Histogram
                {
                    private readonly uint _offsetBasis = 2166136261;   // <- MUST-NOT-FIRE here
                    private readonly int[] _buckets;
                    public Histogram(int[] buckets) => _buckets = buckets;
                    public void Count(string text)
                    {
                        var hash = _offsetBasis;
                        foreach (var letter in text)
                        {
                            hash = unchecked((hash ^ letter) * 16777619u);
                        }

                        _buckets[(int)(hash % (uint)_buckets.Length)]++;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2970")]
        public Task CC2970Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2970", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2970);

        // CC-2971: a factor is part of a calculation, also where the result is a place.
        private const string Source2971 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2971
            {
                // BEGIN_CITED
                public sealed class Meter
                {
                    private readonly int _perHundred = 100;   // <- MUST-NOT-FIRE here
                    private readonly string[] _labels;
                    public Meter(string[] labels) => _labels = labels;
                    public string Label(int done, int total)
                    {
                        var percent = done * _perHundred / total;
                        return _labels[percent];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2971")]
        public Task CC2971Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2971", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2971);

        // CC-2972: two reads of the same member rank one against the other, so neither number limits.
        private const string Source2972 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2972
            {
                // BEGIN_CITED
                public class Problem
                {
                    public int Severity { get; }
                    protected Problem(int severity) => Severity = severity;
                    public static Problem Worst(Problem left, Problem right) => left.Severity >= right.Severity ? left : right;
                }

                public sealed class Notice : Problem
                {
                    public Notice() : base(1)   // <- MUST-NOT-FIRE here
                    {
                    }
                }

                public sealed class Failure : Problem
                {
                    public Failure() : base(2)   // <- MUST-NOT-FIRE here
                    {
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2972")]
        public Task CC2972Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2972", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2972);

        // CC-2973: a number that is tested against a constant before it is a place says that nothing was found.
        private const string Source2973 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2973
            {
                // BEGIN_CITED
                public class Table
                {
                    private readonly string[] _values;
                    public Table(string[] values) => _values = values;
                    protected virtual int FindSlot(string key) => -1;   // <- MUST-NOT-FIRE here
                    public string? Get(string key)
                    {
                        var slot = FindSlot(key);
                        if (slot >= 0) return _values[slot];
                        return null;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2973")]
        public Task CC2973Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2973", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2973);

        // CC-2974: what the constructor doubles is where a calculation starts.
        private const string Source2974 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2974
            {
                // BEGIN_CITED
                public sealed class Ring
                {
                    private readonly int _size;
                    private readonly int[] _slots;
                    public Ring(int wanted)
                    {
                        _size = 1;   // <- MUST-NOT-FIRE here
                        while (_size < wanted)
                        {
                            _size <<= 1;
                        }

                        _slots = new int[_size];
                    }

                    public void Put(int at, int value) => _slots[at & (_size - 1)] = value;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2974")]
        public Task CC2974Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2974", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2974);

        // CC-2975: a time that a method returns as its only answer is a limit.
        private const string Source2975 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2975
            {
                // BEGIN_CITED
                public sealed class Session
                {
                    private static TimeSpan MaxIdle() => TimeSpan.FromMinutes(5);   // <- MUST-FIRE here
                    public bool IsExpired(TimeSpan idle) => idle > MaxIdle();
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2975")]
        public Task CC2975Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2975", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2975);

        // CC-2976: a primary constructor's parameter that a field takes as it is keeps what is handed on to it.
        private const string Source2976 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2976
            {
                // BEGIN_CITED
                public sealed class Inbox(int max)
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max = max;
                    public Inbox() : this(100)   // <- MUST-FIRE here
                    {
                    }

                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2976")]
        public Task CC2976Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2976", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2976);

        // CC-2977: a deconstruction in the constructor keeps the number in the field at the same place.
        private const string Source2977 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2977
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max;
                    private readonly string _name;
                    public Inbox(string name)
                    {
                        (_max, _name) = (100, name);   // <- MUST-FIRE here
                    }

                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(_name + m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2977")]
        public Task CC2977Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2977", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2977);

        // CC-2978: a comparison that reads an abstract property reads the override that gives its only answer.
        private const string Source2978 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2978
            {
                // BEGIN_CITED
                public abstract class Inbox
                {
                    private readonly Queue<string> _q = new();
                    protected abstract int Max { get; }
                    public bool Post(string m)
                    {
                        if (_q.Count >= Max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }

                public sealed class SmallInbox : Inbox
                {
                    protected override int Max => 100;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2978")]
        public Task CC2978Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2978", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2978);

        // CC-2979: a number that is handed on twice is kept where the last constructor keeps it.
        private const string Source2979 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2979
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max;
                    private readonly string _name;
                    public Inbox() : this(100)   // <- MUST-FIRE here
                    {
                    }

                    public Inbox(int max) : this(max, "inbox")
                    {
                    }

                    private Inbox(int max, string name)
                    {
                        _max = max;
                        _name = name;
                    }

                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(_name + m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2979")]
        public Task CC2979Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2979", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2979);

        // CC-3000: twin of CC-2970: the number is only added to, so it is still the limit.
        private const string Source3000 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3000
            {
                // BEGIN_CITED
                public sealed class Budget
                {
                    private readonly int _base = 100;   // <- MUST-FIRE here
                    public bool Allows(int used, int grace)
                    {
                        var limit = _base;
                        limit += grace;
                        return used < limit;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3000")]
        public Task CC3000Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3000", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3000);

        // CC-3001: twin of CC-2971: the number is added, not multiplied, on its way to the place.
        private const string Source3001 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3001
            {
                // BEGIN_CITED
                public sealed class Meter
                {
                    private readonly int _margin = 100;   // <- MUST-FIRE here
                    private readonly string[] _labels;
                    public Meter(string[] labels) => _labels = labels;
                    public string Label(int done)
                    {
                        var place = done + _margin;
                        return _labels[place];
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3001")]
        public Task CC3001Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3001", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3001);

        // CC-3002: twin of CC-2972: the member is compared with a count, not with itself.
        private const string Source3002 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3002
            {
                // BEGIN_CITED
                public class Problem
                {
                    public int Severity { get; }
                    protected Problem(int severity) => Severity = severity;
                    public bool IsOver(int open) => open >= Severity;
                }

                public sealed class Notice : Problem
                {
                    public Notice() : base(100)   // <- MUST-FIRE here
                    {
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3002")]
        public Task CC3002Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3002", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3002);

        // CC-3003: twin of CC-2973: the number is what a place is compared with.
        private const string Source3003 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3003
            {
                // BEGIN_CITED
                public class Table
                {
                    private readonly string[] _values;
                    public Table(string[] values) => _values = values;
                    protected virtual int SlotCount() => 100;   // <- MUST-FIRE here
                    public string? Get(int at)
                    {
                        if (at < SlotCount()) return _values[at];
                        return null;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3003")]
        public Task CC3003Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3003", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3003);

        // CC-3004: twin of CC-2974: a second plain assignment chooses another limit.
        private const string Source3004 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3004
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private readonly int _max;
                    public Inbox(bool big)
                    {
                        _max = 100;   // <- MUST-FIRE here
                        if (big)
                        {
                            _max = 200;
                        }
                    }

                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3004")]
        public Task CC3004Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3004", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3004);

        // CC-3005: twin of CC-2976: the field is only a factor.
        private const string Source3005 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3005
            {
                // BEGIN_CITED
                public sealed class Hasher(int factor)
                {
                    private readonly int _factor = factor;
                    public Hasher() : this(397)   // <- MUST-NOT-FIRE here
                    {
                    }

                    public int Mix(int seed, int value) => unchecked((seed * _factor) ^ value);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3005")]
        public Task CC3005Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3005", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source3005);

        // CC-3006: twin of CC-2977: the field is only a factor.
        private const string Source3006 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3006
            {
                // BEGIN_CITED
                public sealed class Hasher
                {
                    private readonly int _factor;
                    private readonly string _name;
                    public Hasher(string name)
                    {
                        (_factor, _name) = (397, name);   // <- MUST-NOT-FIRE here
                    }

                    public int Mix(int value) => unchecked((value * _factor) ^ _name.Length);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3006")]
        public Task CC3006Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3006", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source3006);

        // CC-3007: twin of CC-2978: the overridden property is only a factor.
        private const string Source3007 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3007
            {
                // BEGIN_CITED
                public abstract class Hasher
                {
                    protected abstract int Factor { get; }
                    public int Mix(int seed, int value) => unchecked((seed * Factor) ^ value);
                }

                public sealed class SmallHasher : Hasher
                {
                    protected override int Factor => 397;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3007")]
        public Task CC3007Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3007", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source3007);

        // CC-3008: twin of CC-2979: the last constructor's field is only a factor.
        private const string Source3008 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3008
            {
                // BEGIN_CITED
                public sealed class Hasher
                {
                    private readonly int _factor;
                    public int Seed { get; }
                    public Hasher() : this(397)   // <- MUST-NOT-FIRE here
                    {
                    }

                    public Hasher(int factor) : this(factor, 0)
                    {
                    }

                    private Hasher(int factor, int seed)
                    {
                        _factor = factor;
                        Seed = seed;
                    }

                    public int Mix(int seed, int value) => unchecked((seed * _factor) ^ value);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3008")]
        public Task CC3008Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3008", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source3008);

        // CC-3009: a number handed on to a private field that nothing writes later is kept there.
        private const string Source3009 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3009
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private int _max;
                    public Inbox(int max) => _max = max;
                    public Inbox() : this(100)   // <- MUST-FIRE here
                    {
                    }

                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3009")]
        public Task CC3009Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3009", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3009);

        // CC-3010: twin of CC-3009: a method writes the field later.
        private const string Source3010 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3010
            {
                // BEGIN_CITED
                public sealed class Inbox
                {
                    private readonly Queue<string> _q = new();
                    private int _max;
                    public Inbox(int max) => _max = max;
                    public Inbox() : this(100)   // <- MUST-NOT-FIRE here
                    {
                    }

                    public void Resize(int max) => _max = max;

                    public bool Post(string m)
                    {
                        if (_q.Count >= _max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3010")]
        public Task CC3010Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3010", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source3010);

        // CC-3011: a write through a ref local is a later write, so the number is where the field starts.
        private const string Source3011 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3011
            {
                // BEGIN_CITED
                public sealed class Tickets
                {
                    private int _next = 100;   // <- MUST-NOT-FIRE here
                    public void Take()
                    {
                        ref var next = ref _next;
                        next++;
                    }

                    public bool IsPast(int end) => _next >= end;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3011")]
        public Task CC3011Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3011", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source3011);

        // CC-3012: twin of CC-3011: the ref local only reads.
        private const string Source3012 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3012
            {
                // BEGIN_CITED
                public sealed class Tickets
                {
                    private int _next = 100;   // <- MUST-FIRE here
                    public int Peek()
                    {
                        ref readonly var next = ref _next;
                        return next;
                    }

                    public bool IsPast(int end) => end >= _next;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3012")]
        public Task CC3012Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3012", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3012);

        // CC-3013: a primary constructor's parameter that the class uses itself keeps what is handed on to it.
        private const string Source3013 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3013
            {
                // BEGIN_CITED
                public sealed class Inbox(int max)
                {
                    private readonly Queue<string> _q = new();
                    public Inbox() : this(100)   // <- MUST-FIRE here
                    {
                    }

                    public bool Post(string m)
                    {
                        if (_q.Count >= max) return false;
                        _q.Enqueue(m);
                        return true;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3013")]
        public Task CC3013Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3013", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source3013);

        // CC-3014: twin of CC-3013: the parameter is only a factor.
        private const string Source3014 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_3014
            {
                // BEGIN_CITED
                public sealed class Hasher(int factor)
                {
                    public Hasher() : this(397)   // <- MUST-NOT-FIRE here
                    {
                    }

                    public int Mix(int seed, int value) => unchecked((seed * factor) ^ value);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-3014")]
        public Task CC3014Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-3014", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source3014);
    }
}
