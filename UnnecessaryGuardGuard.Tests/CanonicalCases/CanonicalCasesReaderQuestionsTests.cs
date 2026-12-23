using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Questions of readers of UGG's page (ordered by Claude Overwatch, 23 Dec 2026).
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesReaderQuestionsTests
    {
        // CC-1750: null can come in through Save, which hands it to Write.
        private const string Source1750 =
            """"
            using System;
            namespace CanonicalCase_1750
            {
                // BEGIN_CITED
                public static class Names
                {
                    public static void Save(string name) => Write(name);

                    private static void Write(string name)
                    {
                        ArgumentNullException.ThrowIfNull(name);   // <- MUST-NOT-FIRE here
                        Console.WriteLine(name);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1750")]
        public Task CC1750Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1750",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1750,
                isPackable: true);

        // CC-1751: a derived class of another assembly can call the protected Save with null.
        private const string Source1751 =
            """"
            using System;
            namespace CanonicalCase_1751
            {
                // BEGIN_CITED
                public class Order { }
                public abstract class Orders
                {
                    protected void Save(Order order)
                    {
                        ArgumentNullException.ThrowIfNull(order);   // <- MUST-NOT-FIRE here
                        Console.WriteLine(order);
                    }

                    public void Run() => Save(new Order());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1751")]
        public Task CC1751Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1751",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1751,
                isPackable: true);

        // CC-1752: the friend assembly Other can call the internal Save with null.
        private const string Source1752 =
            """"
            using System;
            [assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Other")]
            namespace CanonicalCase_1752
            {
                // BEGIN_CITED
                public class Order { }
                public static class Orders
                {
                    internal static void Save(Order order)
                    {
                        ArgumentNullException.ThrowIfNull(order);   // <- MUST-NOT-FIRE here
                        Console.WriteLine(order);
                    }

                    public static void Run() => Save(new Order());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1752")]
        public Task CC1752Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1752",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1752,
                isPackable: true);

        private const string PluginContract =
            """"
            namespace Contracts
            {
                public class Order { }
                public interface IPlugin
                {
                    void Execute(Order order);
                }
            }
            """";

        // CC-1753: the host creates the internal Plugin by reflection and calls it through IPlugin of another project, with what it likes.
        private const string Source1753 =
            """"
            using System;
            using Contracts;
            namespace CanonicalCase_1753
            {
                // BEGIN_CITED
                internal sealed class Plugin : IPlugin
                {
                    public void Execute(Order order)
                    {
                        ArgumentNullException.ThrowIfNull(order);   // <- MUST-NOT-FIRE here
                        Console.WriteLine(order);
                    }
                }

                public static class Runner
                {
                    public static void Run() => new Plugin().Execute(new Order());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1753")]
        public Task CC1753Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1753",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1753,
                isPackable: true,
                referencedProjectSource: PluginContract);

        // CC-1754: the public twin of CC-1753.
        private const string Source1754 =
            """"
            using System;
            using Contracts;
            namespace CanonicalCase_1754
            {
                // BEGIN_CITED
                public sealed class Plugin : IPlugin
                {
                    public void Execute(Order order)
                    {
                        ArgumentNullException.ThrowIfNull(order);   // <- MUST-NOT-FIRE here
                        Console.WriteLine(order);
                    }
                }

                public static class Runner
                {
                    public static void Run() => new Plugin().Execute(new Order());
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1754")]
        public Task CC1754Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1754",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1754,
                isPackable: true,
                referencedProjectSource: PluginContract);

        // CC-1755: a caller of the library can pass any percent to Set, so neither check is unnecessary. The rules also say
        // UGG7001, a Warning, on the 100 (a literal bound of a refusal is a limit, to be configured or written as its source); 0 is none.
        // So the expectation forbids Class 1 and 2 only.
        private const string Source1755 =
            """"
            using System;
            namespace CanonicalCase_1755
            {
                // BEGIN_CITED
                public sealed class Volume
                {
                    public void Set(int percent)
                    {
                        ArgumentOutOfRangeException.ThrowIfNegative(percent);   // <- MUST-NOT-FIRE here
                        ArgumentOutOfRangeException.ThrowIfGreaterThan(percent, 100);   // <- MUST-NOT-FIRE here
                        Console.WriteLine(percent);
                    }

                    public void Reset() => Set(5);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1755")]
        public Task CC1755Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1755",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoClass1Or2,
                Source1755,
                isPackable: true);

        // CC-1756: two items are enough to answer whether there is more than one, so Take(2) loses nothing.
        private const string Source1756 =
            """"
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1756
            {
                // BEGIN_CITED
                public static class Items
                {
                    public static bool MoreThanOne(IEnumerable<string> items) => items.Take(2).Count() > 1;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1756")]
        public Task CC1756Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1756",
                CanonicalCaseHarness.Verdict.MustNotFireNeededGuard,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1756,
                isPackable: true);

        // CC-1757: the twin of CC-1756: the count is returned, and it says 2 for three items.
        private const string Source1757 =
            """"
            using System.Collections.Generic;
            using System.Linq;
            namespace CanonicalCase_1757
            {
                // BEGIN_CITED
                public static class Items
                {
                    public static int HowMany(IEnumerable<string> items) => items.Take(2).Count();   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1757")]
        public Task CC1757Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1757",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source1757,
                isPackable: true);
    }
}
