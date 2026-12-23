using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A size is the source of a bound only about the bytes or bits of its type (ruling of 23 Dec 2026).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSizeofTests
    {
        private const string Source1780 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1780
            {
                // A depth is not measured in the size of a type.
                internal sealed class Node { internal Node Next; }
                internal static class Walk
                {
                    // BEGIN_CITED
                    internal static bool Reaches(Node node, int depth)
                    {
                        if (depth >= sizeof(short) + sizeof(byte)) return false;   // <- MUST-FIRE here
                        return node == null || Reaches(node.Next, depth + 1);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1780")]
        public Task CC1780Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1780",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1780);

        private const string Source1781 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1781
            {
                // A count of elements is no count of bytes.
                internal static class Queue
                {
                    // BEGIN_CITED
                    internal static bool Add(List<string> pending, string item)
                    {
                        if (pending.Count > sizeof(byte)) return false;   // <- MUST-FIRE here
                        pending.Add(item);
                        return pending.Count == sizeof(short);   // <- MUST-FIRE here
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1781")]
        public Task CC1781Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1781",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1781);

        private const string Source1782 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1782
            {
                // A page of elements taken by the size of a type.
                internal static class Pages
                {
                    // BEGIN_CITED
                    internal static IEnumerable<string> First(IEnumerable<string> names) =>
                        names.Take(sizeof(long));   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1782")]
        public Task CC1782Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1782",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1782);

        private const string Source1783 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1783
            {
                // A constant holding a size, used as a number of attempts.
                internal static class Sender
                {
                    // BEGIN_CITED
                    private const int Attempts = sizeof(long);   // <- MUST-FIRE here

                    internal static bool Send(Func<bool> once)
                    {
                        for (int attempt = 0; attempt < Attempts; attempt++)
                        {
                            if (once()) return true;
                        }

                        return false;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1783")]
        public Task CC1783Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1783",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1783);

        private const string Source1784 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1784
            {
                // Marshal.SizeOf as a number of attempts.
                internal static class Sender
                {
                    // BEGIN_CITED
                    internal static bool Send(Func<bool> once)
                    {
                        for (int attempt = 0; attempt < Marshal.SizeOf<int>(); attempt++)   // <- MUST-FIRE here
                        {
                            if (once()) return true;
                        }

                        return false;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1784")]
        public Task CC1784Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1784",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1784);

        private const string Source1785 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1785
            {
                // A byte buffer against the size of what it holds.
                internal static class Header
                {
                    // BEGIN_CITED
                    internal static int Read(byte[] data)
                    {
                        if (data.Length < sizeof(int)) throw new ArgumentException("short", nameof(data));   // <- MUST-NOT-FIRE here
                        return BitConverter.ToInt32(data, 0);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1785")]
        public Task CC1785Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1785",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1785);

        private const string Source1786 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1786
            {
                // The bits of a word.
                internal static class Bits
                {
                    // BEGIN_CITED
                    internal static int Count(ulong word)
                    {
                        int ones = 0;
                        for (int bit = 0; bit < sizeof(ulong) * 8; bit++)   // <- MUST-NOT-FIRE here
                        {
                            ones += (int)((word >> bit) & 1);
                        }

                        return ones;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1786")]
        public Task CC1786Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1786",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1786);

        private const string Source1787 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1787
            {
                // Buffers allocated and cut by the size of a value.
                internal static class Frames
                {
                    // BEGIN_CITED
                    internal static byte[] New() => new byte[sizeof(long)];   // <- MUST-NOT-FIRE here

                    internal static ReadOnlySpan<byte> Head(ReadOnlySpan<byte> frame) =>
                        frame.Slice(0, sizeof(int));   // <- MUST-NOT-FIRE here

                    internal static bool Fits(int[] values, int bytes) =>
                        values.Length * sizeof(int) <= bytes;   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1787")]
        public Task CC1787Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1787",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1787);

        private const string Source1788 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1788
            {
                // A constant and Unsafe.SizeOf about a span of bytes.
                internal static class Records
                {
                    // BEGIN_CITED
                    private const int HeaderBytes = sizeof(int) + sizeof(long);   // <- MUST-NOT-FIRE here

                    internal static bool Whole(ReadOnlySpan<byte> record) =>
                        record.Length >= HeaderBytes;   // <- MUST-NOT-FIRE here

                    internal static bool Holds(Span<byte> target) =>
                        target.Length >= Unsafe.SizeOf<Guid>();   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1788")]
        public Task CC1788Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1788",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1788);

        private const string Source1789 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            namespace CanonicalCase_1789
            {
                // The bytes of a value written one by one.
                internal static class Writer
                {
                    // BEGIN_CITED
                    internal static void Write(int value, byte[] target)
                    {
                        for (int i = 0; i < sizeof(int); i++)   // <- MUST-NOT-FIRE here
                        {
                            target[i] = (byte)(value >> (i * 8));
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1789")]
        public Task CC1789Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1789",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source1789);

        private const string Source1564 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1564
            {
                // An enum value cast to int as a count, and an enum count sizing an array.
                internal enum Limit { None, One, Two, Three }
                internal enum Kind { Read, Write, Count }
                internal static class Queue
                {
                    // BEGIN_CITED
                    internal static bool Full(List<string> pending) =>
                        pending.Count >= (int)Limit.Three;   // <- MUST-FIRE here

                    internal static int[] PerKind() => new int[(int)Kind.Count];   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1564")]
        public Task CC1564Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1564",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1564);

        private const string Source1565 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1565
            {
                // The length of a name as a page size.
                internal static class Pages
                {
                    // BEGIN_CITED
                    internal static IEnumerable<string> First(IEnumerable<string> names) =>
                        names.Take(nameof(Pages).Length);   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1565")]
        public Task CC1565Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1565",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1565);

        private const string Source1566 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1566
            {
                // The length of a string as a depth, and as a prefix length.
                internal sealed class Node { internal Node Next; }
                internal static class Walk
                {
                    // BEGIN_CITED
                    internal static bool Reaches(Node node, int depth)
                    {
                        if (depth >= "abc".Length) return false;   // <- MUST-FIRE here
                        return node == null || Reaches(node.Next, depth + 1);
                    }

                    internal static string Path(string address) =>
                        address.StartsWith("http://", StringComparison.Ordinal) ? address.Substring("http://".Length) : address;   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1566")]
        public Task CC1566Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1566",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1566);

        private const string Source1567 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1567
            {
                // Constants added together.
                internal static class Pages
                {
                    // BEGIN_CITED
                    internal static IEnumerable<string> First(IEnumerable<string> names) =>
                        names.Take(1 + 1 + 1);   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1567")]
        public Task CC1567Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1567",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1567);

        private const string Source1568 =
            """"
            using System;
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1568
            {
                // A shift of constants.
                internal static class Pages
                {
                    // BEGIN_CITED
                    internal static IEnumerable<string> First(IEnumerable<string> names) =>
                        names.Take(1 << 4);   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1568")]
        public Task CC1568Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1568",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1568);
    }
}
