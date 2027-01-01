using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Canonical cases and twins for skips that are part of an answer or of a line format (CC-2420 through CC-2431).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesYesNoAnswerTests
    {
        // CC-2420: a yes-no method whose skip is followed only by working out the same answer.
        private const string Source2420 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2420
            {
                // BEGIN_CITED
                public enum Kind { Real, Flag, Text }

                public enum Trend { None, Up, Down }

                public sealed record Entry(Kind Result, Trend Trend);

                public sealed record Options(bool AllowFlags, bool BothWays);

                public sealed class Space(Entry[] entries, Options options)
                {
                    public List<int> Roots(int[] productions)
                    {
                        var kept = new List<int>();
                        foreach (var production in productions)
                        {
                            if (Allowed(production))
                                kept.Add(production);
                        }

                        return kept;
                    }

                    private bool Allowed(int production)
                    {
                        if (production < 0)
                            return true;
                        var entry = entries[production];
                        if (entry.Result != Kind.Real && !(options.AllowFlags && entry.Result == Kind.Flag))   // <- MUST-NOT-FIRE here
                            return false;
                        return entry.Trend switch
                        {
                            Trend.Up => false,
                            Trend.Down => !options.BothWays,
                            Trend.None => true,
                            _ => throw new InvalidOperationException("Not a trend."),
                        };
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2420")]
        public Task CC2420Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2420", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2420);

        // CC-2421: twin of CC-2420: the bypassed code writes a field.
        private const string Source2421 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2421
            {
                // BEGIN_CITED
                public enum Kind { Real, Flag, Text }

                public enum Trend { None, Up, Down }

                public sealed record Entry(Kind Result, Trend Trend);

                public sealed record Options(bool AllowFlags, bool BothWays);

                public sealed class Space(Entry[] entries, Options options)
                {
                    private Entry? _last;

                    public List<int> Roots(int[] productions)
                    {
                        var kept = new List<int>();
                        foreach (var production in productions)
                        {
                            if (Allowed(production))
                                kept.Add(production);
                        }

                        return kept;
                    }

                    private bool Allowed(int production)
                    {
                        if (production < 0)
                            return true;
                        var entry = entries[production];
                        if (entry.Result != Kind.Real && !(options.AllowFlags && entry.Result == Kind.Flag))   // <- MUST-FIRE here
                            return false;
                        _last = entry;
                        return entry.Trend switch
                        {
                            Trend.Up => false,
                            Trend.Down => !options.BothWays,
                            Trend.None => true,
                            _ => throw new InvalidOperationException("Not a trend."),
                        };
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2421")]
        public Task CC2421Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2421", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2421);

        // CC-2422: twin of CC-2420: the bypassed code counts into a field.
        private const string Source2422 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2422
            {
                // BEGIN_CITED
                public enum Kind { Real, Flag, Text }

                public enum Trend { None, Up, Down }

                public sealed record Entry(Kind Result, Trend Trend);

                public sealed record Options(bool AllowFlags, bool BothWays);

                public sealed class Space(Entry[] entries, Options options)
                {
                    private int _asked;

                    public List<int> Roots(int[] productions)
                    {
                        var kept = new List<int>();
                        foreach (var production in productions)
                        {
                            if (Allowed(production))
                                kept.Add(production);
                        }

                        return kept;
                    }

                    private bool Allowed(int production)
                    {
                        if (production < 0)
                            return true;
                        var entry = entries[production];
                        if (entry.Result != Kind.Real && !(options.AllowFlags && entry.Result == Kind.Flag))   // <- MUST-FIRE here
                            return false;
                        _asked++;
                        return entry.Trend switch
                        {
                            Trend.Up => false,
                            Trend.Down => !options.BothWays,
                            Trend.None => true,
                            _ => throw new InvalidOperationException("Not a trend."),
                        };
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2422")]
        public Task CC2422Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2422", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2422);

        // CC-2423: twin of CC-2420: the bypassed code adds to a list the object keeps.
        private const string Source2423 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2423
            {
                // BEGIN_CITED
                public enum Kind { Real, Flag, Text }

                public enum Trend { None, Up, Down }

                public sealed record Entry(Kind Result, Trend Trend);

                public sealed record Options(bool AllowFlags, bool BothWays);

                public sealed class Space(Entry[] entries, Options options)
                {
                    private readonly List<Entry> _log = new();

                    public List<int> Roots(int[] productions)
                    {
                        var kept = new List<int>();
                        foreach (var production in productions)
                        {
                            if (Allowed(production))
                                kept.Add(production);
                        }

                        return kept;
                    }

                    private bool Allowed(int production)
                    {
                        if (production < 0)
                            return true;
                        var entry = entries[production];
                        if (entry.Result != Kind.Real && !(options.AllowFlags && entry.Result == Kind.Flag))   // <- MUST-FIRE here
                            return false;
                        _log.Add(entry);
                        return entry.Trend switch
                        {
                            Trend.Up => false,
                            Trend.Down => !options.BothWays,
                            Trend.None => true,
                            _ => throw new InvalidOperationException("Not a trend."),
                        };
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2423")]
        public Task CC2423Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2423", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2423);

        // CC-2424: twin of CC-2420: the bypassed code calls a method of the project that writes.
        private const string Source2424 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2424
            {
                // BEGIN_CITED
                public enum Kind { Real, Flag, Text }

                public enum Trend { None, Up, Down }

                public sealed record Entry(Kind Result, Trend Trend);

                public sealed record Options(bool AllowFlags, bool BothWays);

                public sealed class Space(Entry[] entries, Options options)
                {
                    private Entry? _last;

                    private void Note(Entry seen) => _last = seen;

                    public List<int> Roots(int[] productions)
                    {
                        var kept = new List<int>();
                        foreach (var production in productions)
                        {
                            if (Allowed(production))
                                kept.Add(production);
                        }

                        return kept;
                    }

                    private bool Allowed(int production)
                    {
                        if (production < 0)
                            return true;
                        var entry = entries[production];
                        if (entry.Result != Kind.Real && !(options.AllowFlags && entry.Result == Kind.Flag))   // <- MUST-FIRE here
                            return false;
                        Note(entry);
                        return entry.Trend switch
                        {
                            Trend.Up => false,
                            Trend.Down => !options.BothWays,
                            Trend.None => true,
                            _ => throw new InvalidOperationException("Not a trend."),
                        };
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2424")]
        public Task CC2424Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2424", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2424);

        // CC-2425: twin of CC-2420: the method answers with a number, so each early return is an Information: it may be the method's own answer.
        private const string Source2425 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2425
            {
                // BEGIN_CITED
                public enum Kind { Real, Flag, Text }

                public enum Trend { None, Up, Down }

                public sealed record Entry(Kind Result, Trend Trend);

                public sealed record Options(bool AllowFlags, bool BothWays);

                public sealed class Space(Entry[] entries, Options options)
                {
                    public List<int> Roots(int[] productions)
                    {
                        var kept = new List<int>();
                        foreach (var production in productions)
                        {
                            if (Allowed(production) > 0)
                                kept.Add(production);
                        }

                        return kept;
                    }

                    private int Allowed(int production)
                    {
                        if (production < 0)
                            return 1;
                        var entry = entries[production];
                        if (entry.Result != Kind.Real && !(options.AllowFlags && entry.Result == Kind.Flag))   // <- MUST-FIRE here
                            return 0;
                        return entry.Trend switch
                        {
                            Trend.Up => 0,
                            Trend.Down => options.BothWays ? 0 : 1,
                            Trend.None => 1,
                            _ => throw new InvalidOperationException("Not a trend."),
                        };
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2425")]
        public Task CC2425Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2425", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2425);

        // CC-2426: a documented line format; the bypassed code reads the line, refuses a bad one and adds it to the result.
        private const string Source2426 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2426
            {
                // BEGIN_CITED
                public sealed class Reading
                {
                    /// <summary>Reads one score per line; blank lines and lines starting with # are skipped.</summary>
                    public static List<double> Scores(string text)
                    {
                        var scores = new List<double>();
                        foreach (var raw in text.Split('\n'))
                        {
                            var line = raw.Trim();
                            if (line.Length == 0 || line[0] == '#')   // <- MUST-NOT-FIRE here
                                continue;
                            if (!double.TryParse(line, out var score))
                                throw new InvalidDataException("Not a score: " + line);
                            scores.Add(score);
                        }

                        return scores;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2426")]
        public Task CC2426Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2426", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2426);

        // CC-2427: twin of CC-2426: the method has no documentation comment.
        private const string Source2427 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2427
            {
                // BEGIN_CITED
                public sealed class Reading
                {
                    public static List<double> Scores(string text)
                    {
                        var scores = new List<double>();
                        foreach (var raw in text.Split('\n'))
                        {
                            var line = raw.Trim();
                            if (line.Length == 0 || line[0] == '#')   // <- MUST-FIRE here
                                continue;
                            if (!double.TryParse(line, out var score))
                                throw new InvalidDataException("Not a score: " + line);
                            scores.Add(score);
                        }

                        return scores;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2427")]
        public Task CC2427Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2427", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2427);

        // CC-2428: twin of CC-2426: the bypassed code also counts into a field.
        private const string Source2428 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2428
            {
                // BEGIN_CITED
                public sealed class Reading
                {
                    private int _read;

                    /// <summary>Reads one score per line; blank lines and lines starting with # are skipped.</summary>
                    public List<double> Scores(string text)
                    {
                        var scores = new List<double>();
                        foreach (var raw in text.Split('\n'))
                        {
                            var line = raw.Trim();
                            if (line.Length == 0 || line[0] == '#')   // <- MUST-FIRE here
                                continue;
                            if (!double.TryParse(line, out var score))
                                throw new InvalidDataException("Not a score: " + line);
                            _read++;
                            scores.Add(score);
                        }

                        return scores;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2428")]
        public Task CC2428Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2428", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2428);

        // CC-2429: a documented format of a score, a tab and a name, returned through a helper.
        private const string Source2429 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;

            namespace CanonicalCase_2429
            {
                // BEGIN_CITED
                public sealed class Reading
                {
                    /// <summary>Reads a score, a tab and a name per line; blank lines and lines starting with # are skipped.</summary>
                    public static IReadOnlyList<(string Name, double Score)> Load(string text)
                    {
                        var scored = new List<(string Name, double Score)>();
                        foreach (var raw in text.Split('\n'))
                        {
                            var line = raw.Trim();
                            if (line.Length == 0 || line[0] == '#')   // <- MUST-NOT-FIRE here
                                continue;
                            var tab = line.IndexOf('\t');
                            if (tab <= 0 || !double.TryParse(line.AsSpan(0, tab), NumberStyles.Float, CultureInfo.InvariantCulture, out var score))
                                throw new InvalidDataException("Not a scored line: " + line);
                            scored.Add((line[(tab + 1)..], score));
                        }

                        return Create(scored);
                    }

                    private static IReadOnlyList<(string Name, double Score)> Create(List<(string Name, double Score)> scored) => scored;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2429")]
        public Task CC2429Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2429", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2429);

        // CC-2430: twin of CC-2429: the method has no documentation comment.
        private const string Source2430 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;

            namespace CanonicalCase_2430
            {
                // BEGIN_CITED
                public sealed class Reading
                {
                    public static IReadOnlyList<(string Name, double Score)> Load(string text)
                    {
                        var scored = new List<(string Name, double Score)>();
                        foreach (var raw in text.Split('\n'))
                        {
                            var line = raw.Trim();
                            if (line.Length == 0 || line[0] == '#')   // <- MUST-FIRE here
                                continue;
                            var tab = line.IndexOf('\t');
                            if (tab <= 0 || !double.TryParse(line.AsSpan(0, tab), NumberStyles.Float, CultureInfo.InvariantCulture, out var score))
                                throw new InvalidDataException("Not a scored line: " + line);
                            scored.Add((line[(tab + 1)..], score));
                        }

                        return Create(scored);
                    }

                    private static IReadOnlyList<(string Name, double Score)> Create(List<(string Name, double Score)> scored) => scored;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2430")]
        public Task CC2430Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2430", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2430);

        // CC-2431: twin of CC-2429: the bypassed code also counts into a field.
        private const string Source2431 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Globalization;
            using System.IO;

            namespace CanonicalCase_2431
            {
                // BEGIN_CITED
                public sealed class Reading
                {
                    private int _read;

                    /// <summary>Reads a score, a tab and a name per line; blank lines and lines starting with # are skipped.</summary>
                    public IReadOnlyList<(string Name, double Score)> Load(string text)
                    {
                        var scored = new List<(string Name, double Score)>();
                        foreach (var raw in text.Split('\n'))
                        {
                            var line = raw.Trim();
                            if (line.Length == 0 || line[0] == '#')   // <- MUST-FIRE here
                                continue;
                            var tab = line.IndexOf('\t');
                            if (tab <= 0 || !double.TryParse(line.AsSpan(0, tab), NumberStyles.Float, CultureInfo.InvariantCulture, out var score))
                                throw new InvalidDataException("Not a scored line: " + line);
                            _read++;
                            scored.Add((line[(tab + 1)..], score));
                        }

                        return Create(scored);
                    }

                    private static IReadOnlyList<(string Name, double Score)> Create(List<(string Name, double Score)> scored) => scored;
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2431")]
        public Task CC2431Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2431", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2431);
    }
}
