using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A size kept, returned, clamped with or counted against is the source of a bound only where bytes or bits are counted.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSizeBoundTests
    {
        // CC-2750: A loop counter handed to a delegate: nothing here shows it is a bit position, so the bits of an int are no source of the number of attempts.
        private const string Source2750 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2750
            {
                internal static class Sender
                {
                    // BEGIN_CITED
                    public static bool Send(Func<int, bool> attemptSend)
                    {
                        for (var attempt = 0; attempt < sizeof(int) * 8; attempt++)   // <- MUST-FIRE here
                        {
                            if (attemptSend(attempt)) return true;
                        }

                        return false;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2750")]
        public Task CC2750Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2750", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2750);

        // CC-2751: A loop counter handed to a delegate: nothing here shows it counts bytes, so sizeof(int) is the number of attempts in disguise.
        private const string Source2751 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2751
            {
                internal static class Sender
                {
                    // BEGIN_CITED
                    public static bool Send(Func<int, bool> attemptSend)
                    {
                        for (var attempt = 0; attempt < sizeof(int); attempt++)   // <- MUST-FIRE here
                        {
                            if (attemptSend(attempt)) return true;
                        }

                        return false;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2751")]
        public Task CC2751Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2751", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2751);

        // CC-2752: A size kept by a constructor in the field that bounds a queue: the length of a queue of strings is a number of elements.
        private const string Source2752 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_2752
            {
                internal sealed class Mailbox
                {
                    private readonly Queue<string> _queued = new();
                    private readonly int _maxQueued;

                    // BEGIN_CITED
                    public Mailbox()
                    {
                        _maxQueued = sizeof(long);   // <- MUST-FIRE here
                    }

                    public bool Post(string message)
                    {
                        if (_queued.Count >= _maxQueued) return false;
                        _queued.Enqueue(message);
                        return true;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2752")]
        public Task CC2752Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2752", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2752);

        // CC-2753: A size as the ceiling of what a caller asked for: the clamped count says how many elements are added, which are no bytes.
        private const string Source2753 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2753
            {
                internal static class Batcher
                {
                    // BEGIN_CITED
                    public static List<int> Take(int requested)
                    {
                        var count = Math.Min(requested, sizeof(long));   // <- MUST-FIRE here
                        var taken = new List<int>();
                        for (var i = 0; i < count; i++)
                        {
                            taken.Add(i);
                        }

                        return taken;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2753")]
        public Task CC2753Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2753", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2753);

        // CC-2756: A size returned by a method: where it is called it bounds the length of a queue of strings.
        private const string Source2756 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_2756
            {
                internal sealed class Mailbox
                {
                    private readonly Queue<string> _queued = new();

                    // BEGIN_CITED
                    private static int MaxQueued() => sizeof(long);   // <- MUST-FIRE here

                    public bool Post(string message)
                    {
                        if (_queued.Count >= MaxQueued()) return false;
                        _queued.Enqueue(message);
                        return true;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2756")]
        public Task CC2756Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2756", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2756);

        // CC-2895: the counter is a bit position: it shifts the value that is tested.
        private const string Source2895 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2895
            {
                internal static class Subject
                {
                    // BEGIN_CITED
                    public static bool Send(uint pending, Func<uint, bool> attemptSend)
                    {
                        for (var attempt = 0; attempt < sizeof(int) * 8; attempt++)   // <- MUST-NOT-FIRE here
                        {
                            if (attemptSend((pending >> attempt) & 1U)) return true;
                        }

                        return false;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2895")]
        public Task CC2895Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2895", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2895);

        // CC-2896: the method the counter is handed to uses it as a position among bytes.
        private const string Source2896 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2896
            {
                internal static class Subject
                {
                    // BEGIN_CITED
                    public static void Clear(byte[] target)
                    {
                        for (var at = 0; at < sizeof(int); at++)   // <- MUST-NOT-FIRE here
                        {
                            Put(target, at);
                        }
                    }

                    private static void Put(byte[] target, int at) => target[at] = 0;
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2896")]
        public Task CC2896Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2896", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2896);

        // CC-2897: the size kept by the constructor bounds the length of a span of bytes.
        private const string Source2897 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2897
            {
                internal sealed class Mailbox
                {
                    // BEGIN_CITED
                    private readonly int _header;

                    public Mailbox()
                    {
                        _header = sizeof(long);   // <- MUST-NOT-FIRE here
                    }

                    public bool Holds(ReadOnlySpan<byte> frame) => frame.Length >= _header;
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2897")]
        public Task CC2897Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2897", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2897);

        // CC-2898: the clamped count is the length of an array of bytes.
        private const string Source2898 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2898
            {
                internal static class Subject
                {
                    // BEGIN_CITED
                    public static byte[] Take(int requested)
                    {
                        var count = Math.Min(requested, sizeof(long));   // <- MUST-NOT-FIRE here
                        return new byte[count];
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2898")]
        public Task CC2898Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2898", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2898);

        // CC-2899: the size returned by the method bounds the length of a span of bytes.
        private const string Source2899 =
            """"
            #nullable enable
            using System;

            namespace CanonicalCase_2899
            {
                internal static class Subject
                {
                    // BEGIN_CITED
                    private static int HeaderBytes() => sizeof(long);   // <- MUST-NOT-FIRE here

                    public static bool Holds(ReadOnlySpan<byte> frame) => frame.Length >= HeaderBytes();
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2899")]
        public Task CC2899Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2899", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2899);

        // CC-2900: a size as the value of a property that bounds the length of a queue of strings.
        private const string Source2900 =
            """"
            #nullable enable
            using System.Collections.Generic;

            namespace CanonicalCase_2900
            {
                internal sealed class Mailbox
                {
                    // BEGIN_CITED
                    private readonly Queue<string> _queued = new();

                    private int MaxQueued { get; } = sizeof(long);   // <- MUST-FIRE here

                    public bool Post(string message)
                    {
                        if (_queued.Count >= MaxQueued) return false;
                        _queued.Enqueue(message);
                        return true;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2900")]
        public Task CC2900Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2900", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitOrChoice, Source2900);

        // CC-2901: either of two sizes as the length of an array of bytes.
        private const string Source2901 =
            """"
            #nullable enable

            namespace CanonicalCase_2901
            {
                internal static class Subject
                {
                    // BEGIN_CITED
                    public static byte[] Header(bool wide) => new byte[wide ? sizeof(long) : sizeof(int)];   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2901")]
        public Task CC2901Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2901", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2901);

        // CC-2902: the counter is the byte offset of a write to unmanaged memory.
        private const string Source2902 =
            """"
            #nullable enable
            using System;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2902
            {
                internal static class Subject
                {
                    // BEGIN_CITED
                    public static void Clear(IntPtr target)
                    {
                        for (var at = 0; at < sizeof(long); at++)   // <- MUST-NOT-FIRE here
                        {
                            Marshal.WriteByte(target, at, 0);
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2902")]
        public Task CC2902Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2902", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoLimit, Source2902);
    }
}
