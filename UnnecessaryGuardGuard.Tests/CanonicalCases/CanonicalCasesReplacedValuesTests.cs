using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// Another value takes the place of a missing one (PatternResearcher, PR-M6 and PR-M7; owner, 15 Dec 11:52:51Z: a hardcoded default has to
    /// log or throw when it is used). The same question for <c>??</c> is CC-1380 to 1389, and a null test in a <c>?:</c> is CC-1839.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesReplacedValuesTests
    {
        // CC-1960: PR-M6: a missing file becomes empty data.
        private const string Source1960 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1960
            {
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { public void Offer(ulong seq, byte[] page) => Console.WriteLine(seq + ":" + page.Length); }

                public static class Reader
                {
                    // BEGIN_CITED
                    public static void Observe(string path, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(learner);
                        var stored = File.Exists(path) ? File.ReadAllBytes(path) : [];   // <- MUST-FIRE here
                        learner.Offer(1UL, stored);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1960")]
        public Task CC1960Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1960",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1960);

        // CC-1961: PR-M6 as it stands in PatternResearcher, ObserveFromSegmentManifestFallback.
        private const string Source1961 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1961
            {
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { public void Offer(ulong seq, byte[] page) => Console.WriteLine(seq + ":" + page.Length); }
                public sealed record Segment(string PayloadFileName, Kind PayloadStorageKind, int ResultCount);
                public sealed class Host
                {
                    private readonly Learner? formulaSearch; private readonly Learner? burnout; private readonly string rawDirectory;
                    public Host(Learner? formulaSearch, Learner? burnout, string rawDirectory) { this.formulaSearch = formulaSearch; this.burnout = burnout; this.rawDirectory = rawDirectory; }

                    // BEGIN_CITED
                    public void ObserveFromSegmentManifestFallback(ulong seq, Segment segment)
                    {
                        ArgumentNullException.ThrowIfNull(segment);
                        var payloadPath = Path.Combine(rawDirectory, segment.PayloadFileName);
                        var storedPayload = File.Exists(payloadPath) ? File.ReadAllBytes(payloadPath) : [];   // <- MUST-FIRE here
                        if (formulaSearch is { } search && segment.PayloadStorageKind != Kind.QualificationProjection && storedPayload.Length > 0)
                        {
                            search.Offer(seq, storedPayload);
                        }
                        burnout?.Offer(seq, storedPayload);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1961")]
        public Task CC1961Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1961",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1961);

        // CC-1962: PR-M7: a tool's failure returned as an ordinary result.
        private const string Source1962 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1962
            {
                public sealed record Validation(int PtxBytes, string CudaSha256, string PtxSha256);

                public static class Probe
                {
                    private const int UnsupportedCliExitCode = 2;

                    // BEGIN_CITED
                    public static Validation Validate(Func<(int ExitCode, string Output)> run, string librarySha, string toolSha)
                    {
                        ArgumentNullException.ThrowIfNull(run);
                        var (exitCode, output) = run();
                        if (exitCode == UnsupportedCliExitCode)
                        {
                            return new Validation(1, librarySha, toolSha);   // <- MUST-FIRE here
                        }
                        if (exitCode != 0) throw new InvalidOperationException("probe failed: " + output);
                        return new Validation(output.Length, output, output);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1962")]
        public Task CC1962Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1962",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1962);

        // CC-1963: the twin of PR-M6 whose missing file throws.
        private const string Source1963 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1963
            {
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { public void Offer(ulong seq, byte[] page) => Console.WriteLine(seq + ":" + page.Length); }

                public static class Reader
                {
                    // BEGIN_CITED
                    public static void Observe(string path, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(learner);
                        var stored = File.Exists(path) ? File.ReadAllBytes(path) : throw new FileNotFoundException(path);   // <- MUST-NOT-FIRE here
                        learner.Offer(1UL, stored);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1963")]
        public Task CC1963Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1963",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1963);

        // CC-1964: the twins of PR-M6 that print the missing file, or a count of them.
        private const string Source1964 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1964
            {
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { public void Offer(ulong seq, byte[] page) => Console.WriteLine(seq + ":" + page.Length); }

                public static class Reader
                {
                    // BEGIN_CITED
                    public static void Printed(string path, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(learner);
                        byte[] stored;
                        if (File.Exists(path))
                        {
                            stored = File.ReadAllBytes(path);
                        }
                        else
                        {
                            Console.WriteLine("missing " + path);
                            stored = [];   // <- MUST-NOT-FIRE here
                        }
                        learner.Offer(1UL, stored);
                    }

                    public static void Counted(IReadOnlyList<string> paths, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(paths);
                        ArgumentNullException.ThrowIfNull(learner);
                        var missing = 0;
                        foreach (var path in paths)
                        {
                            byte[] stored;
                            if (File.Exists(path))
                            {
                                stored = File.ReadAllBytes(path);
                            }
                            else
                            {
                                missing++;
                                stored = [];   // <- MUST-NOT-FIRE here
                            }
                            learner.Offer(1UL, stored);
                        }
                        Console.WriteLine("missing files: " + missing);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1964")]
        public Task CC1964Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1964",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1964);

        // CC-1965: the twins of PR-M7 that throw, print or count the failure.
        private const string Source1965 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1965
            {
                public sealed record Validation(int PtxBytes, string CudaSha256, string PtxSha256);

                public static class Probe
                {
                    private const int UnsupportedCliExitCode = 2;
                    private static int unsupported;

                    public static void Report() => Console.WriteLine("unsupported: " + unsupported);

                    // BEGIN_CITED
                    public static Validation Throws(Func<(int ExitCode, string Output)> run, string librarySha, string toolSha)
                    {
                        ArgumentNullException.ThrowIfNull(run);
                        var (exitCode, output) = run();
                        if (exitCode == UnsupportedCliExitCode)
                        {
                            throw new NotSupportedException(output);   // <- MUST-NOT-FIRE here
                        }
                        if (exitCode != 0) throw new InvalidOperationException("probe failed: " + output);
                        return new Validation(output.Length, output, output);
                    }

                    public static Validation Printed(Func<(int ExitCode, string Output)> run, string librarySha, string toolSha)
                    {
                        ArgumentNullException.ThrowIfNull(run);
                        var (exitCode, output) = run();
                        if (exitCode == UnsupportedCliExitCode)
                        {
                            Console.WriteLine("unsupported tool");
                            return new Validation(1, librarySha, toolSha);   // <- MUST-NOT-FIRE here
                        }
                        if (exitCode != 0) throw new InvalidOperationException("probe failed: " + output);
                        return new Validation(output.Length, output, output);
                    }

                    public static Validation Counted(Func<(int ExitCode, string Output)> run, string librarySha, string toolSha)
                    {
                        ArgumentNullException.ThrowIfNull(run);
                        var (exitCode, output) = run();
                        if (exitCode == UnsupportedCliExitCode)
                        {
                            unsupported++;
                            return new Validation(1, librarySha, toolSha);   // <- MUST-NOT-FIRE here
                        }
                        if (exitCode != 0) throw new InvalidOperationException("probe failed: " + output);
                        return new Validation(output.Length, output, output);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1965")]
        public Task CC1965Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1965",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1965);

        // CC-1966: the constant is the method's own answer.
        private const string Source1966 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1966
            {
                public sealed record Verdict(int Code, string Text);
                public sealed record Stats(int Length, int Words);

                public static class Answers
                {
                    // BEGIN_CITED
                    public static int Sign(int value) => value > 0 ? 1 : 0;   // <- MUST-NOT-FIRE here

                    public static bool Present(string path) => File.Exists(path) ? true : false;   // <- MUST-NOT-FIRE here

                    public static Verdict Classify(int exitCode)
                    {
                        if (exitCode == 2)
                        {
                            return new Verdict(1, "unsupported");   // <- MUST-NOT-FIRE here
                        }
                        return new Verdict(0, "ok");
                    }

                public static Stats Measure(string text)
                {
                    ArgumentNullException.ThrowIfNull(text);
                    if (text.Length == 0)
                    {
                        return new Stats(0, 0);   // <- MUST-NOT-FIRE here
                    }
                    return new Stats(text.Length, CountWords(text));
                }

                private static int CountWords(string text) => text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1966")]
        public Task CC1966Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1966",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source1966);

        // CC-1967: PR-M6 written as an if and an else that assign, and the same with a count nobody prints (a count nobody prints is no record).
        private const string Source1967 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1967
            {
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { public void Offer(ulong seq, byte[] page) => Console.WriteLine(seq + ":" + page.Length); }

                public static class Reader
                {
                    // BEGIN_CITED
                    public static void Observe(string path, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(learner);
                        byte[] stored;
                        if (File.Exists(path))
                        {
                            stored = File.ReadAllBytes(path);
                        }
                        else
                        {
                            stored = [];   // <- MUST-FIRE here
                        }
                        learner.Offer(1UL, stored);
                    }

                private static int missing;

                public static void Counted(string path, Learner learner)
                {
                    ArgumentNullException.ThrowIfNull(learner);
                    byte[] stored;
                    if (File.Exists(path))
                    {
                        stored = File.ReadAllBytes(path);
                    }
                    else
                    {
                        missing++;
                        stored = [];   // <- MUST-FIRE here
                    }
                    learner.Offer(1UL, stored);
                }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1967")]
        public Task CC1967Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1967",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1967);

        // CC-1968: PR-M6 written as an early return.
        private const string Source1968 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1968
            {
                public static class Reader
                {
                    // BEGIN_CITED
                    public static byte[] Load(string path)
                    {
                        if (!File.Exists(path))
                        {
                            return [];   // <- MUST-FIRE here
                        }
                        return File.ReadAllBytes(path);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1968")]
        public Task CC1968Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1968",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1968);

        // CC-1969: PR-M6 written as a switch arm.
        private const string Source1969 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_1969
            {
                public enum Kind { Raw = 1, QualificationProjection = 2 }
                public sealed class Learner { public void Offer(ulong seq, byte[] page) => Console.WriteLine(seq + ":" + page.Length); }

                public static class Reader
                {
                    // BEGIN_CITED
                    public static void Observe(string path, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(learner);
                        byte[] stored = File.Exists(path) switch
                        {
                            true => File.ReadAllBytes(path),
                            false => [],   // <- MUST-FIRE here
                        };
                        learner.Offer(1UL, stored);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1969")]
        public Task CC1969Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1969",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1969);
    }
}
