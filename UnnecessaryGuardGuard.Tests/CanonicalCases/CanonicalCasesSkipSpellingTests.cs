using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // PR-M1 to M5 and M8 (owner, 23 Dec): a skip is a narrowing when the code it bypasses does something other than add the element to
    // the method's result, however the skip is written. Real code of PatternResearcher, shortened.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSkipSpellingTests
    {
        // CC-1940: PR-M1: an input handed on inside an if without an else, once per call.
        private const string Source1940 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1940
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public sealed class Host
                {
                    private readonly Learner formulaSearch;
                    public Host(Learner formulaSearch) { this.formulaSearch = formulaSearch; }
                    public void Observe(ulong seq, Kind kind, byte[] page)
                    {
                        ArgumentNullException.ThrowIfNull(page);
                        if (kind != Kind.QualificationProjection)   // <- MUST-FIRE here
                        {
                            formulaSearch.Offer(seq, page);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1940")]
        public Task CC1940Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1940", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1940);

        // CC-1941: PR-M1 twin: the else prints.
        private const string Source1941 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1941
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public sealed class Host
                {
                    private readonly Learner formulaSearch;
                    public Host(Learner formulaSearch) { this.formulaSearch = formulaSearch; }
                    public void Observe(ulong seq, Kind kind, byte[] page)
                    {
                        ArgumentNullException.ThrowIfNull(page);
                        if (kind != Kind.QualificationProjection)   // <- MUST-NOT-FIRE here
                        {
                            formulaSearch.Offer(seq, page);
                        }
                        else
                        {
                            Console.WriteLine($"Page {seq} is a projection; not offered.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1941")]
        public Task CC1941Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1941", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1941);

        // CC-1942: PR-M1 twin: the else counts and the count is printed.
        private const string Source1942 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1942
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public sealed class Host
                {
                    private readonly Learner formulaSearch;
                    private int skipped;
                    public Host(Learner formulaSearch) { this.formulaSearch = formulaSearch; }
                    public void Observe(ulong seq, Kind kind, byte[] page)
                    {
                        ArgumentNullException.ThrowIfNull(page);
                        if (kind != Kind.QualificationProjection)   // <- MUST-NOT-FIRE here
                        {
                            formulaSearch.Offer(seq, page);
                        }
                        else
                        {
                            skipped++;
                        }
                        Console.WriteLine($"{skipped} pages were not offered.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1942")]
        public Task CC1942Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1942", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1942);

        // CC-1943: PR-M1 as it stands in PatternResearcher.
        private const string Source1943 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_1943
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Segment(string PayloadFileName, Kind PayloadStorageKind, int ResultCount);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public sealed class Host
                {
                    private readonly Learner? formulaSearch; private readonly Learner? burnout; private readonly string rawDirectory;
                    public Host(Learner? formulaSearch, Learner? burnout, string rawDirectory) { this.formulaSearch = formulaSearch; this.burnout = burnout; this.rawDirectory = rawDirectory; }
                    public void ObserveFromSegmentManifestFallback(ulong seq, Segment segment)
                    {
                        ArgumentNullException.ThrowIfNull(segment);
                        var payloadPath = Path.Combine(rawDirectory, segment.PayloadFileName);
                        var storedPayload = File.Exists(payloadPath) ? File.ReadAllBytes(payloadPath) : [];
                        if (formulaSearch is { } search && segment.PayloadStorageKind != Kind.QualificationProjection && storedPayload.Length > 0)   // <- MUST-FIRE here
                        {
                            search.Offer(seq, storedPayload);
                        }
                        burnout?.Offer(seq, storedPayload);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1943")]
        public Task CC1943Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1943", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1943);

        // CC-1944: PR-M1 long form twin: the else prints.
        private const string Source1944 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_1944
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Segment(string PayloadFileName, Kind PayloadStorageKind, int ResultCount);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public sealed class Host
                {
                    private readonly Learner? formulaSearch; private readonly Learner? burnout; private readonly string rawDirectory;
                    public Host(Learner? formulaSearch, Learner? burnout, string rawDirectory) { this.formulaSearch = formulaSearch; this.burnout = burnout; this.rawDirectory = rawDirectory; }
                    public void ObserveFromSegmentManifestFallback(ulong seq, Segment segment)
                    {
                        ArgumentNullException.ThrowIfNull(segment);
                        var payloadPath = Path.Combine(rawDirectory, segment.PayloadFileName);
                        var storedPayload = File.Exists(payloadPath) ? File.ReadAllBytes(payloadPath) : [];
                        if (formulaSearch is { } search && segment.PayloadStorageKind != Kind.QualificationProjection && storedPayload.Length > 0)   // <- MUST-NOT-FIRE here
                        {
                            search.Offer(seq, storedPayload);
                        }
                        else
                        {
                            Console.WriteLine($"Segment {seq} is not offered to formula search.");
                        }
                        burnout?.Offer(seq, storedPayload);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1944")]
        public Task CC1944Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1944", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1944);

        // CC-1945: PR-M1 long form twin: the count is printed.
        private const string Source1945 =
            """"
            #nullable enable
            using System;
            using System.IO;
            namespace CanonicalCase_1945
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Segment(string PayloadFileName, Kind PayloadStorageKind, int ResultCount);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public sealed class Host
                {
                    private readonly Learner? formulaSearch; private readonly Learner? burnout; private readonly string rawDirectory;
                    private int skipped;
                    public Host(Learner? formulaSearch, Learner? burnout, string rawDirectory) { this.formulaSearch = formulaSearch; this.burnout = burnout; this.rawDirectory = rawDirectory; }
                    public void ObserveFromSegmentManifestFallback(ulong seq, Segment segment)
                    {
                        ArgumentNullException.ThrowIfNull(segment);
                        var payloadPath = Path.Combine(rawDirectory, segment.PayloadFileName);
                        var storedPayload = File.Exists(payloadPath) ? File.ReadAllBytes(payloadPath) : [];
                        if (formulaSearch is { } search && segment.PayloadStorageKind != Kind.QualificationProjection && storedPayload.Length > 0)   // <- MUST-NOT-FIRE here
                        {
                            search.Offer(seq, storedPayload);
                        }
                        else
                        {
                            skipped++;
                        }
                        Console.WriteLine($"{skipped} pages were not offered.");
                        burnout?.Offer(seq, storedPayload);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1945")]
        public Task CC1945Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1945", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1945);

        // CC-1946: PR-M2: the same in a loop; and with a local count that is never printed.
        private const string Source1946 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1946
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class Loop
                {
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in pages)
                        {
                            if (page.Kind != Kind.QualificationProjection)   // <- MUST-FIRE here
                            {
                                learner.Offer(page.Seq, page.Payload);
                            }
                        }
                    }

                    public static void ObserveCountingUnsaid(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        var skipped = 0;
                        foreach (var page in pages)
                        {
                            if (page.Kind != Kind.QualificationProjection)   // <- MUST-FIRE here
                            {
                                learner.Offer(page.Seq, page.Payload);
                            }
                            else
                            {
                                skipped++;
                            }
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1946")]
        public Task CC1946Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1946", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1946);

        // CC-1947: PR-M2 twin: the else prints.
        private const string Source1947 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1947
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class Loop
                {
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in pages)
                        {
                            if (page.Kind != Kind.QualificationProjection)   // <- MUST-NOT-FIRE here
                            {
                                learner.Offer(page.Seq, page.Payload);
                            }
                            else
                            {
                                Console.WriteLine($"Page {page.Seq} is a projection; not offered.");
                            }
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1947")]
        public Task CC1947Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1947", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1947);

        // CC-1948: PR-M2 twin: the count is printed, in a field and in a local.
        private const string Source1948 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1948
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class Loop
                {
                    private static int skipped;
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in pages)
                        {
                            if (page.Kind != Kind.QualificationProjection)   // <- MUST-NOT-FIRE here
                            {
                                learner.Offer(page.Seq, page.Payload);
                            }
                            else
                            {
                                skipped++;
                            }
                        }

                        Console.WriteLine($"{skipped} pages were not offered.");
                    }

                    public static void ObserveCountingHere(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        var skipped = 0;
                        foreach (var page in pages)
                        {
                            if (page.Kind != Kind.QualificationProjection)   // <- MUST-NOT-FIRE here
                            {
                                learner.Offer(page.Seq, page.Payload);
                            }
                            else
                            {
                                skipped++;
                            }
                        }

                        Console.WriteLine($"{skipped} pages were not offered.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1948")]
        public Task CC1948Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1948", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1948);

        // CC-1949: PR-M3: the loop with continue; and with a local count printed only on some paths.
        private const string Source1949 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1949
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in pages)
                        {
                            if (page.Kind == Kind.QualificationProjection) continue;   // <- MUST-FIRE here
                            learner.Offer(page.Seq, page.Payload);
                        }
                    }

                    public static void ObserveCountingSaidSometimes(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        var skipped = 0;
                        foreach (var page in pages)
                        {
                            if (page.Kind == Kind.QualificationProjection) { skipped++; continue; }   // <- MUST-FIRE here
                            learner.Offer(page.Seq, page.Payload);
                        }

                        if (pages.Count > 1)
                        {
                            Console.WriteLine($"{skipped} pages were not offered.");
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1949")]
        public Task CC1949Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1949", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class3Narrowing, Source1949);

        // CC-1950: PR-M3 twin: a line before continue prints.
        private const string Source1950 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1950
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in pages)
                        {
                            if (page.Kind == Kind.QualificationProjection) { Console.WriteLine($"Page {page.Seq} skipped."); continue; }   // <- MUST-NOT-FIRE here
                            learner.Offer(page.Seq, page.Payload);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1950")]
        public Task CC1950Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1950", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1950);

        // CC-1951: PR-M3 twin: the count is printed, in a field and in a local.
        private const string Source1951 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1951
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    private static int skipped;
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in pages)
                        {
                            if (page.Kind == Kind.QualificationProjection) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            learner.Offer(page.Seq, page.Payload);
                        }

                        Console.WriteLine($"{skipped} pages were not offered.");
                    }

                    public static void ObserveCountingHere(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        var skipped = 0;
                        foreach (var page in pages)
                        {
                            if (page.Kind == Kind.QualificationProjection) { skipped++; continue; }   // <- MUST-NOT-FIRE here
                            learner.Offer(page.Seq, page.Payload);
                        }

                        Console.WriteLine($"{skipped} pages were not offered.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1951")]
        public Task CC1951Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1951", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1951);

        // CC-1952: PR-M4: an early return.
        private const string Source1952 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1952
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    public static void Observe(Page page, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(page);
                        ArgumentNullException.ThrowIfNull(learner);
                        if (page.Kind == Kind.QualificationProjection) return;   // <- MUST-FIRE here
                        learner.Offer(page.Seq, page.Payload);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1952")]
        public Task CC1952Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1952", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class3Narrowing, Source1952);

        // CC-1953: PR-M4 twin: a line before return prints.
        private const string Source1953 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1953
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    public static void Observe(Page page, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(page);
                        ArgumentNullException.ThrowIfNull(learner);
                        if (page.Kind == Kind.QualificationProjection) { Console.WriteLine($"Page {page.Seq} skipped."); return; }   // <- MUST-NOT-FIRE here
                        learner.Offer(page.Seq, page.Payload);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1953")]
        public Task CC1953Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1953", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1953);

        // CC-1954: PR-M4 twin: the count is printed.
        private const string Source1954 =
            """"
            #nullable enable
            using System;
            namespace CanonicalCase_1954
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    private static int skipped;
                    public static void Observe(Page page, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(page);
                        ArgumentNullException.ThrowIfNull(learner);
                        if (page.Kind == Kind.QualificationProjection) { skipped++; return; }   // <- MUST-NOT-FIRE here
                        learner.Offer(page.Seq, page.Payload);
                    }

                    public static void Report() => Console.WriteLine($"{skipped} pages were not offered.");
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1954")]
        public Task CC1954Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1954", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1954);

        // CC-1955: PR-M5: Where before the loop; and with a local count printed before the loop.
        private const string Source1955 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1955
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in System.Linq.Enumerable.Where(pages, p => p.Kind != Kind.QualificationProjection))   // <- MUST-FIRE here
                        {
                            learner.Offer(page.Seq, page.Payload);
                        }
                    }

                    public static void ObserveCountingSaidEarly(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        var skipped = 0;
                        Console.WriteLine($"{skipped} pages were not offered.");
                        foreach (var page in System.Linq.Enumerable.Where(pages, p => { if (p.Kind == Kind.QualificationProjection) { skipped++; return false; } return true; }))   // <- MUST-FIRE here
                        {
                            learner.Offer(page.Seq, page.Payload);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1955")]
        public Task CC1955Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1955", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.Class3Narrowing, Source1955);

        // CC-1956: PR-M5 twin: the predicate prints what it rejects.
        private const string Source1956 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1956
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in System.Linq.Enumerable.Where(pages, p => { if (p.Kind == Kind.QualificationProjection) { Console.WriteLine($"Page {p.Seq} skipped."); return false; } return true; }))   // <- MUST-NOT-FIRE here
                        {
                            learner.Offer(page.Seq, page.Payload);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1956")]
        public Task CC1956Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1956", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1956);

        // CC-1957: PR-M5 twin: the count is printed, in a field and in a local.
        private const string Source1957 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1957
            {
                // BEGIN_CITED
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed record Page(ulong Seq, Kind Kind, byte[] Payload);
                public sealed class Learner { private readonly System.Collections.Generic.List<ulong> kept = new(); public void Offer(ulong seq, byte[] page) => kept.Add(seq); }
                public static class X
                {
                    private static int skipped;
                    public static void Observe(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        foreach (var page in System.Linq.Enumerable.Where(pages, p => { if (p.Kind == Kind.QualificationProjection) { skipped++; return false; } return true; }))   // <- MUST-NOT-FIRE here
                        {
                            learner.Offer(page.Seq, page.Payload);
                        }

                        Console.WriteLine($"{skipped} pages were not offered.");
                    }

                    public static void ObserveCountingHere(IReadOnlyList<Page> pages, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(pages);
                        ArgumentNullException.ThrowIfNull(learner);
                        var skipped = 0;
                        foreach (var page in System.Linq.Enumerable.Where(pages, p => { if (p.Kind == Kind.QualificationProjection) { skipped++; return false; } return true; }))   // <- MUST-NOT-FIRE here
                        {
                            learner.Offer(page.Seq, page.Payload);
                        }

                        Console.WriteLine($"{skipped} pages were not offered.");
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1957")]
        public Task CC1957Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1957", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1957);

        // CC-1958: PR-M8: only the qualifying results are kept, in a method without documentation: Warning UGG3105.
        private const string Source1958 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1958
            {
                // BEGIN_CITED
                public static class Keep
                {
                    public static List<int> AllQualified(IReadOnlyList<double> scores, double minimum)
                    {
                        ArgumentNullException.ThrowIfNull(scores);
                        var selected = new List<int>();
                        for (var index = 0; index < scores.Count; index++)
                        {
                            if (scores[index] >= minimum)   // <- MUST-FIRE here
                                selected.Add(index);
                        }
                        return selected;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1958")]
        public Task CC1958Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1958", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1958);

        // CC-1959: PR-M8 twin: with a summary.
        private const string Source1959 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1959
            {
                // BEGIN_CITED
                public static class Keep
                {
                    /// <summary>The indexes of the scores that reach the minimum.</summary>
                    public static List<int> AllQualified(IReadOnlyList<double> scores, double minimum)
                    {
                        ArgumentNullException.ThrowIfNull(scores);
                        var selected = new List<int>();
                        for (var index = 0; index < scores.Count; index++)
                        {
                            if (scores[index] >= minimum)   // <- MUST-FIRE here
                                selected.Add(index);
                        }
                        return selected;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1959")]
        public Task CC1959Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1959", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity, Source1959);
    }
}
