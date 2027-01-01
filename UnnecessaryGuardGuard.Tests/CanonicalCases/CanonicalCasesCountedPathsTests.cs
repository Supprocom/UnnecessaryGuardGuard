using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A count is a record only when every path from it prints, logs or throws it (CC-2730 to CC-2739, CC-2850 to CC-2859).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesCountedPathsTests
    {
        // CC-2730: a count set back to zero in a finally, before the print, is no record.
        private const string Source2730 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2730
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        try
                        {
                            foreach (var item in items)
                            {
                                if (item > 100) { skipped++; continue; }   // <- MUST-FIRE here
                                kept.Add(item);
                            }
                        }
                        finally
                        {
                            skipped = 0;
                        }

                        Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2730")]
        public Task CC2730Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2730", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2730);

        // CC-2731: the count is printed in a finally, which every path runs.
        private const string Source2731 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2731
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        try
                        {
                            foreach (var item in items)
                            {
                                if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                                kept.Add(item);
                            }
                        }
                        finally
                        {
                            Console.WriteLine($"{skipped} items were skipped.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2731")]
        public Task CC2731Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2731", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2731);

        // CC-2732: the count is printed by a local function that every path calls.
        private const string Source2732 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2732
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        Report();

                        void Report() => Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2732")]
        public Task CC2732Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2732", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2732);

        // CC-2733: a deconstruction sets the count anew before the print.
        private const string Source2733 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2733
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        var seen = 0;
                        foreach (var item in items)
                        {
                            seen++;
                            if (item > 100) { skipped++; continue; }   // <- MUST-FIRE here
                            kept.Add(item);
                        }

                        (skipped, seen) = (0, 0);
                        Console.WriteLine($"{skipped} items were skipped of {seen}.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2733")]
        public Task CC2733Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2733", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2733);

        // CC-2734: a ref argument sets the count anew before the print.
        private const string Source2734 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Threading;

            namespace CanonicalCase_2734
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-FIRE here
                            kept.Add(item);
                        }

                        Interlocked.Exchange(ref skipped, 0);
                        Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2734")]
        public Task CC2734Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2734", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2734);

        // CC-2737: the path through the catch returns without the count.
        private const string Source2737 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2737
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept, TextWriter target)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-FIRE here
                            kept.Add(item);
                        }

                        try
                        {
                            target.Flush();
                        }
                        catch (IOException)
                        {
                            return;
                        }

                        Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2737")]
        public Task CC2737Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2737", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2737);

        // CC-2834: twin of CC-2737: the catch logs that the work was broken off, as a throw out of the method would.
        private const string Source2834 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2834
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept, TextWriter target)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        try
                        {
                            target.Flush();
                        }
                        catch (IOException error)
                        {
                            Console.Error.WriteLine(error);
                            return;
                        }

                        Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2834")]
        public Task CC2834Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2834", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2834);

        // CC-2739: the branch that logs runs only when the count is zero.
        private const string Source2739 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2739
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-FIRE here
                            kept.Add(item);
                        }

                        if (skipped == 0)
                        {
                            Console.WriteLine("Every item was loaded.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2739")]
        public Task CC2739Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2739", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2739);

        // CC-2850: twin of CC-2730: the finally clears the list, not the count, so the print says it.
        private const string Source2850 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2850
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        try
                        {
                            foreach (var item in items)
                            {
                                if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                                kept.Add(item);
                            }
                        }
                        finally
                        {
                            kept.Clear();
                        }

                        Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2850")]
        public Task CC2850Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2850", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2850);

        // CC-2851: twin of CC-2731: the finally prints no count.
        private const string Source2851 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2851
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        try
                        {
                            foreach (var item in items)
                            {
                                if (item > 100) { skipped++; continue; }   // <- MUST-FIRE here
                                kept.Add(item);
                            }
                        }
                        finally
                        {
                            Console.WriteLine("Loading ended.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2851")]
        public Task CC2851Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2851", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2851);

        // CC-2852: twin of CC-2732: the local function is called only on some paths.
        private const string Source2852 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2852
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-FIRE here
                            kept.Add(item);
                        }

                        if (kept.Count > 0) { Report(); }

                        void Report() => Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2852")]
        public Task CC2852Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2852", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2852);

        // CC-2853: twin of CC-2733: the deconstruction sets another local, so the count is printed.
        private const string Source2853 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2853
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        var seen = 0;
                        foreach (var item in items)
                        {
                            seen++;
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        (seen, _) = (0, 0);
                        Console.WriteLine($"{skipped} items were skipped of {seen}.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2853")]
        public Task CC2853Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2853", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2853);

        // CC-2854: twin of CC-2734: the ref argument is another local, so the count is printed.
        private const string Source2854 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Threading;

            namespace CanonicalCase_2854
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        var other = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        Interlocked.Exchange(ref other, 1);
                        Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2854")]
        public Task CC2854Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2854", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2854);

        // CC-2855: twin of CC-2737: the catch throws the exception on, so no path returns without a word.
        private const string Source2855 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2855
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept, TextWriter target)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        try
                        {
                            target.Flush();
                        }
                        catch (IOException error)
                        {
                            Console.Error.WriteLine(error);
                            throw;
                        }

                        Console.WriteLine($"{skipped} items were skipped.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2855")]
        public Task CC2855Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2855", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2855);

        // CC-2856: twin of CC-2739: the branch that logs runs when the count is above zero.
        private const string Source2856 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2856
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        if (skipped > 0)
                        {
                            Console.WriteLine("Some items were not loaded.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2856")]
        public Task CC2856Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2856", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2856);

        // CC-2857: twin of CC-2739: the other arm, which runs when the count isn't zero, prints it.
        private const string Source2857 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2857
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        if (skipped == 0)
                        {
                            Console.WriteLine("Every item was loaded.");
                        }
                        else
                        {
                            Console.WriteLine($"{skipped} items were skipped.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2857")]
        public Task CC2857Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2857", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2857);

        // CC-2858: twin of CC-2739: a pattern that holds above zero guards the log.
        private const string Source2858 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2858
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        if (skipped is > 0)
                        {
                            Console.WriteLine("Some items were not loaded.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2858")]
        public Task CC2858Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2858", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2858);

        // CC-2859: twin of CC-2739: an inequality with zero guards the log.
        private const string Source2859 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2859
            {
                // BEGIN_CITED
                internal static class Loader
                {
                    public static void Load(IEnumerable<int> items, List<int> kept)
                    {
                        var skipped = 0;
                        foreach (var item in items)
                        {
                            if (item > 100) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            kept.Add(item);
                        }

                        if (skipped != 0)
                        {
                            Console.WriteLine("Some items were not loaded.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2859")]
        public Task CC2859Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2859", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2859);
    }
}
