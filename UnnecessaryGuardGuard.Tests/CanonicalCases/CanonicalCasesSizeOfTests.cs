using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// Overwatch ruling of 22 Dec (decision 2): sizeof(T), Unsafe.SizeOf&lt;T&gt;() and Marshal.SizeOf clear a number only where the value really is a
    /// size in bytes or bits. A count of elements, an argument count, an index into a list of another type, a depth or a loop counter is not one.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSizeOfTests
    {
        // CC-1523: count == sizeof(short) on an argument count
        private const string Source1523 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1523
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Pair(object[] args)
                    {
                        return args.Length == sizeof(short);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1523")]
        public Task CC1523Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1523",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1523);

        // CC-1524: the same count read into a local first
        private const string Source1524 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1524
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Pair(object[] args)
                    {
                        var count = args.Length;
                        return count == sizeof(short);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1524")]
        public Task CC1524Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1524",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1524);

        // CC-1525: an index i + sizeof(byte) against a list of ints
        private const string Source1525 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1525
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool HasNext(List<int> items, int i)
                    {
                        return i + sizeof(byte) < items.Count;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1525")]
        public Task CC1525Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1525",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1525);

        // CC-1526: a depth cap written sizeof(int)
        private const string Source1526 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1526
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static int Walk(Node node, int depth)
                    {
                        if (node is null || depth >= sizeof(int))   // <- MUST-FIRE here
                        {
                            return 0;
                        }

                        return 1 + Walk(node.Next, depth + 1);
                    }

                    internal sealed class Node { internal Node Next = null!; }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1526")]
        public Task CC1526Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1526",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1526);

        // CC-1527: the same value through a const field
        private const string Source1527 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1527
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    private const int Two = sizeof(short);

                    internal static bool Pair(object[] args)
                    {
                        return args.Length == Two;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1527")]
        public Task CC1527Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1527",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1527);

        // CC-1528: the same value through a local
        private const string Source1528 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1528
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Pair(object[] args)
                    {
                        var two = sizeof(short);
                        return args.Length == two;   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1528")]
        public Task CC1528Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1528",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1528);

        // CC-1529: the Length of an int[] compared with sizeof(int): a count of ints
        private const string Source1529 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1529
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Single(int[] values)
                    {
                        return values.Length < sizeof(int);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1529")]
        public Task CC1529Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1529",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1529);

        // CC-1530: a loop counter over a list of ints bounded by sizeof(int)
        private const string Source1530 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1530
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static int Sum(List<int> items)
                    {
                        var total = 0;
                        for (var i = 0; i < sizeof(int); i++)   // <- MUST-FIRE here
                        {
                            total += items[i];
                        }

                        return total;
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1530")]
        public Task CC1530Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1530",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1530);

        // CC-1531: a count of strings compared with sizeof(char)
        private const string Source1531 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1531
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Pair(string[] names)
                    {
                        return names.Length > sizeof(char);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1531")]
        public Task CC1531Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1531",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1531);

        // CC-1532: Unsafe.SizeOf<short>() as the number of arguments. A Warning, like CC-1523: by the ruling of 22 Dec an Info is only for what UGG
        // can prove neither way, and args.Length of an object[] is proven to count elements. The earlier InfoOnlyClass7 was wrong by that ruling.
        private const string Source1532 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1532
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Pair(object[] args)
                    {
                        return args.Length == Unsafe.SizeOf<short>();   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1532")]
        public Task CC1532Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1532",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1532);

        // CC-1533: sizeof(short) against a plain int parameter: UGG can't derive what it counts
        private const string Source1533 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1533
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Pair(int n)
                    {
                        return n == sizeof(short);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1533")]
        public Task CC1533Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1533",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass7,
                Source1533);

        // CC-1534: buffer.Length < sizeof(int) on a byte buffer
        private const string Source1534 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1534
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool TooShort(byte[] buffer)
                    {
                        return buffer.Length < sizeof(int);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1534")]
        public Task CC1534Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1534",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1534);

        // CC-1535: a ReadOnlySpan<byte> Length against sizeof(long)
        private const string Source1535 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1535
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool TooShort(ReadOnlySpan<byte> span)
                    {
                        return span.Length < sizeof(long);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1535")]
        public Task CC1535Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1535",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1535);

        // CC-1536: the byte buffer check through a const field
        private const string Source1536 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1536
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    private const int IntSize = sizeof(int);

                    internal static bool TooShort(byte[] buffer)
                    {
                        return buffer.Length < IntSize;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1536")]
        public Task CC1536Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1536",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1536);

        // CC-1537: the byte buffer check through a local and Unsafe.SizeOf<T>()
        private const string Source1537 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1537
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool TooShort<T>(byte[] buffer)
                        where T : unmanaged
                    {
                        var size = Unsafe.SizeOf<T>();
                        return buffer.Length < size;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1537")]
        public Task CC1537Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1537",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1537);

        // CC-1538: sizeof(T) * 8 as a bit width
        private const string Source1538 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1538
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Fits<T>(int bits)
                        where T : unmanaged
                    {
                        return bits <= sizeof(long) * 8 && bits <= Unsafe.SizeOf<T>() * 8;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1538")]
        public Task CC1538Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1538",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1538);

        // CC-1539: a byte offset plus sizeof(int) against a Span<byte> Length
        private const string Source1539 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1539
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Fits(Span<byte> span, int offset)
                    {
                        return offset + sizeof(int) <= span.Length;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1539")]
        public Task CC1539Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1539",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1539);

        // CC-1540: a Slice of a byte span by sizeof(int)
        private const string Source1540 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Buffers.Binary;

            namespace CanonicalCase_1540
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static int Read(ReadOnlySpan<byte> span, int offset)
                    {
                        return BinaryPrimitives.ReadInt32LittleEndian(span.Slice(offset, sizeof(int)));   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1540")]
        public Task CC1540Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1540",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1540);

        // CC-1541: an index into a byte array offset by sizeof(int)
        private const string Source1541 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1541
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static byte Last(byte[] buffer, int offset)
                    {
                        return buffer[offset + sizeof(int) - 1];   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1541")]
        public Task CC1541Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1541",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1541);

        // CC-1542: an offset added to a byte pointer
        private const string Source1542 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1542
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static unsafe byte* Next(byte* p)
                    {
                        return p + sizeof(int);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1542")]
        public Task CC1542Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1542",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1542);

        // CC-1543: an offset added to a ref byte with Unsafe.Add
        private const string Source1543 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1543
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static byte Next(ref byte first)
                    {
                        return Unsafe.Add(ref first, sizeof(int));   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1543")]
        public Task CC1543Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1543",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1543);

        // CC-1544: a Stream read of sizeof(int) bytes
        private const string Source1544 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1544
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static int ReadInt(Stream stream, byte[] buffer)
                    {
                        return stream.Read(buffer, 0, sizeof(int));   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1544")]
        public Task CC1544Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1544",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1544);

        // CC-1545: a Stream position plus sizeof(int) against its Length
        private const string Source1545 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1545
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Fits(Stream stream)
                    {
                        return stream.Position + sizeof(int) <= stream.Length;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1545")]
        public Task CC1545Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1545",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1545);

        // CC-1546: span.Length / sizeof(int) for a byte span: the number of ints in it
        private const string Source1546 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1546
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static int IntsIn(ReadOnlySpan<byte> span)
                    {
                        return span.Length / sizeof(int);   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1546")]
        public Task CC1546Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1546",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1546);

        // CC-1547: Marshal.SizeOf<T>() given to an allocation
        private const string Source1547 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1547
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static IntPtr Make<T>()
                        where T : struct
                    {
                        return Marshal.AllocHGlobal(Marshal.SizeOf<T>());   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1547")]
        public Task CC1547Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1547",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1547);

        // CC-1548: a stackalloc of bytes sized sizeof(long)
        private const string Source1548 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1548
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static long Fill()
                    {
                        Span<byte> scratch = stackalloc byte[sizeof(long)];   // <- MUST-NOT-FIRE here
                        scratch[0] = 1;
                        return BitConverter.ToInt64(scratch);
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1548")]
        public Task CC1548Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1548",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1548);

        // CC-1549: a new byte array sized sizeof(int)
        private const string Source1549 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1549
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static byte[] Make()
                    {
                        return new byte[sizeof(int)];   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1549")]
        public Task CC1549Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1549",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1549);

        // CC-1550: a count of elements times sizeof(T): a size in bytes
        private const string Source1550 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1550
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Fits<T>(T[] items, byte[] buffer)
                        where T : unmanaged
                    {
                        return items.Length * Unsafe.SizeOf<T>() <= buffer.Length;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1550")]
        public Task CC1550Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1550",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1550);

        // CC-1551: sizeof(int) added to a size in bytes
        private const string Source1551 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            

            namespace CanonicalCase_1551
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Fits(byte[] buffer, int headerBytes)
                    {
                        return headerBytes + sizeof(int) <= buffer.Length;   // <- MUST-NOT-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1551")]
        public Task CC1551Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1551",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1551);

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

        // CC-1569: sizeof(long) * 8 converts bytes to bits, not a limit (owner 15/20 Dec, Ruling 3, matching CC-1506).
        private const string Source1569 =
            """"
            using System;
            using System.Runtime.CompilerServices;

            namespace CanonicalCase_1569
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    private static bool Fits(int bits)
                    {
                        return bits <= sizeof(long) * 8;   // <- MUST-NOT-FIRE here
                    }

                    internal static bool Both(int width) => Fits(width);
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1569")]
        public Task CC1569Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1569",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimitAtAnySeverity,
                Source1569);

        // CC-1560: a depth against eight sizes, beside an unrelated value compared with the size of a type parameter
        private const string Source1560 =
            """"
            using System;
            using System.Runtime.CompilerServices;

            namespace CanonicalCase_1560
            {
                internal static class Shapes
                {
            // BEGIN_CITED
                    internal static bool Walk<T>(int depth, int width)
                        where T : unmanaged
                    {
                        if (width > Unsafe.SizeOf<T>()) return false;
                        return depth <= sizeof(long) * 8 && Walk<T>(depth + 1, width);   // <- MUST-FIRE here
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1560")]
        public Task CC1560Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1560",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1560);
    }
}
