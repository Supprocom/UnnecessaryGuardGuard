using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // A bool method that returns early is still reported where the code behind it writes, counts or calls something with an effect.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSettledAnswersTests
    {
        // CC-2575: twin of CC-0013: the bypassed code counts in a field.
        private const string Source2575 =
            """"
            namespace CanonicalCase_2575
            {
                internal enum Name5 { Name6, Other }
                internal enum Name8 { Name9, Name10, Other }
                internal sealed class Name2 { public int Name3; }
                internal sealed class Row { public Name5 Name4; public Name8 Name7; }
                internal sealed class Cfg { public bool Name11; public int Seen; }
                internal sealed class Holder
                {
                    private readonly Row[] value3 = System.Array.Empty<Row>();
                    private readonly Cfg value4 = new();
                    internal static void Set(Row row, Name5 kind) => row.Name4 = kind;
            // BEGIN_CITED
            private bool Name1(Name2 value1)
            {
                if (value1.Name3 < 0)
                    return true;
                var value2 = value3[value1.Name3];
                if (value2.Name4 != Name5.Name6)
                    return false;   // <- MUST-FIRE here
                value4.Seen++;
                return value2.Name7 switch
                {
                    Name8.Name9 => false,
                    Name8.Name10 => !value4.Name11,   // <- MUST-FIRE here
                    _ => true
                };
            }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2575")]
        public Task CC2575Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2575", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class3Narrowing, Source2575);

        // CC-2576: twin of CC-0275: the bypassed code writes a field.
        private const string Source2576 =
            """"
            namespace CanonicalCase_2576
            {
                internal enum Name7 { Name8, Other }
                internal sealed class Found5 { public Name7 Name6; public int Name9; }
                internal sealed class Sub10 { public int Name9; }
                internal sealed class Ctx6 { public Sub10 Name10 = new(); }
                internal sealed class Elem2 { public int Name3, Name12; }
                internal sealed class Mid1 { public Elem2[] Name2 = []; }
                internal sealed class Outer2 { public Mid1 Name1 = new(); }
                internal static class Name4
                {
                    public static bool Name5(int a, int b, out Found5 res) { res = new(); return true; }
                }
                internal static class Name11
                {
                    public static bool Name5(int a, int b, int c, out int res) { res = 0; return true; }
                }
                internal static class Holder
                {
                    public static bool Run(bool stop, Outer2 value2, int value3, int value4, Ctx6 value6, int value7, int value8)
                    {
                        if (stop)
            // BEGIN_CITED
                return false;
            var value1 = value2.Name1.Name2[value3].Name3;
            if (!Name4.Name5(value1, value4, out var value5) ||
                value5.Name6 != Name7.Name8 || value5.Name9 != value6.Name10.Name9 ||
                !Name11.Name5(
                    value2.Name1.Name2[value3].Name12, value7, value8, out var value9))
            {
                return false;   // <- MUST-FIRE here
            }
            // END_CITED
                        value6.Name10.Name9 = value3;
                        return true;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2576")]
        public Task CC2576Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2576", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2576);

        // CC-2577: twin of CC-0276: the bypassed code counts in a field.
        private const string Source2577 =
            """"
            using System.Collections.Generic;
            namespace CanonicalCase_2577
            {
                internal enum Name2 { Name3, Other }
                internal enum Name13 { Name14, Other }
                internal enum Name9 { Name10, Name14, Other }
                internal enum Name12 { Name13 }
                internal class Name5 { public List<Name9> Name8 = new(); }
                internal sealed class Name21 : Name5
                {
                    public Name2 Name1;
                    public Name13 Name12;
                    public List<int> Name16 = new();
                }
                internal sealed class Name22 { public bool Name15; public int Name17; }
                internal sealed class Name7
                {
                    public static Name7 Name11(double[] a, Name12 b) => new();
                }
                internal static class Holder
                {
            // BEGIN_CITED
            internal const int Name6 = 512;   // <- MUST-FIRE here
            // END_CITED
            // BEGIN_CITED
            private static bool Name20(Name21 value1, Name22 value9)
            {
                if (value1.Name1 == Name2.Name3 || !Name4(value1) ||   // <- MUST-FIRE here
                    value1.Name12 != Name13.Name14 || value9.Name15 ||
                    value1.Name16.Count != value9.Name17)
                {
                    return false;
                }
                value9.Name17++;
                return true;
            }
            // END_CITED
            // BEGIN_CITED
            private static bool Name4(Name5 value1)
            {
                var value2 = new double[Name6];
                for (var value3 = 0; value3 < value2.Length; value3++)
                    value2[value3] = 1.0 + ((value3 * 7) % 13) * 0.05;
                var value4 = new List<Name7>();
                var value5 = 0;
                foreach (var value6 in value1.Name8)
                {
                    switch (value6)
                    {
                        case Name9.Name10:
                            value4.Add(Name7.Name11(value2, Name12.Name13));
                            break;
                        case Name9.Name14:
                            return false;
                    }
                }
                return true;
            }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2577")]
        public Task CC2577Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2577", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.LimitAndSkip, Source2577);

        // CC-2578: twin of CC-0324: the called method counts in a field.
        private const string Source2578 =
            """"
            namespace CanonicalCase_2578
            {
                internal sealed class Node
                {
                    public int Terminal { get; init; }
                    public Node(int terminal) { Terminal = terminal; }
                }
                internal static class Holder
                {
                    private static int s_asked;
                    private static bool Typed(Node left, Node right)
                    {
                        s_asked++;
                        return left.Terminal != right.Terminal;
                    }
            // BEGIN_CITED
            private static bool Admit(Node left, Node right)
            {
                if (left.Terminal == right.Terminal) return false;   // <- MUST-FIRE here
                return Typed(left, right);
            }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2578")]
        public Task CC2578Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2578", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2578);

        // CC-2579: twin of CC-0324: the property the called method reads counts its reads.
        private const string Source2579 =
            """"
            namespace CanonicalCase_2579
            {
                internal sealed class Node
                {
                    private readonly int _terminal;
                    private int _reads;
                    public int Terminal { get { _reads++; return _terminal; } }
                    public Node(int terminal) { _terminal = terminal; }
                }
                internal static class Holder
                {
                    private static bool Typed(Node left, Node right) => left.Terminal != right.Terminal;
            // BEGIN_CITED
            private static bool Admit(Node left, Node right)
            {
                if (left.Terminal == right.Terminal) return false;   // <- MUST-FIRE here
                return Typed(left, right);
            }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2579")]
        public Task CC2579Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2579", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2579);
    }
}
