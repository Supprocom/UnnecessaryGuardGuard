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
    }
}
