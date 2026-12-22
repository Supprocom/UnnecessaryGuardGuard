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

        // CC-1532: Unsafe.SizeOf<short>() as the number of arguments: not a literal, not a size in bytes here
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
                CanonicalCaseHarness.Expectation.InfoOnlyClass7,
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

    }
}
