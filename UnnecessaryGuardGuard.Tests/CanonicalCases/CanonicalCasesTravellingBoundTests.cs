using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// The answer of a comparison with a limit travels before it is tested (PatternResearcher, PR-7 and PR-8b; owner, 23 December: a limit
    /// whose check throws is no finding, also when a helper throws).
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesTravellingBoundTests
    {
        // CC-2000: PR-7: the helper throws when the range does not hold.
        private const string Source2000 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2000
            {
                public sealed class Settings
                {
                    public int UploadCycles { get; init; } = 1;

                    // BEGIN_CITED
                    public void Validate() => Require(UploadCycles is >= 1 and <= 1_000, "UploadCycles", "1 through 1,000");   // <- MUST-NOT-FIRE here
                    // END_CITED

                    private static void Require(bool holds, string key, string range)
                    {
                        if (!holds)
                            throw new InvalidDataException($"{key} is out of range: {range}.");
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2000")]
        public Task CC2000Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2000",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2000);

        // CC-2001: the helper does nothing with a range that does not hold.
        private const string Source2001 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2001
            {
                public sealed class Settings
                {
                    public int UploadCycles { get; init; } = 1;

                    // BEGIN_CITED
                    public void Validate() => Require(UploadCycles is >= 1 and <= 1_000, "UploadCycles", "1 through 1,000");   // <- MUST-FIRE here
                    // END_CITED

                    private static void Require(bool holds, string key, string range)
                    {
                        if (!holds)
                        {
                        }
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2001")]
        public Task CC2001Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2001",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2001);

        // CC-2002: the helper throws when the range HOLDS, so passing the limit is silent.
        private const string Source2002 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2002
            {
                public sealed class Settings
                {
                    public int UploadCycles { get; init; } = 1;

                    // BEGIN_CITED
                    public void Validate() => Require(UploadCycles is >= 1 and <= 1_000, "UploadCycles", "1 through 1,000");   // <- MUST-FIRE here
                    // END_CITED

                    private static void Require(bool holds, string key, string range)
                    {
                        if (holds)
                            throw new InvalidDataException($"{key} is out of range: {range}.");
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2002")]
        public Task CC2002Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2002",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2002);

        // CC-2003: PR-7: the helper lists the violation and Validate throws if the list has any.
        private const string Source2003 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2003
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    // BEGIN_CITED
                    public void Validate()
                    {
                        var violations = new List<string>();
                        Add(violations, Operands is >= 1 and <= 1_000, "Operands");   // <- MUST-NOT-FIRE here
                        if (violations.Count > 0)
                            throw new InvalidDataException(string.Join(", ", violations));
                    }
                    // END_CITED

                    private static void Add(List<string> violations, bool holds, string key)
                    {
                        if (!holds)
                            violations.Add(key);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2003")]
        public Task CC2003Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2003",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2003);

        // CC-2004: the list of violations is read by nobody.
        private const string Source2004 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2004
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    // BEGIN_CITED
                    public void Validate()
                    {
                        var violations = new List<string>();
                        Add(violations, Operands is >= 1 and <= 1_000, "Operands");   // <- MUST-FIRE here

                    }
                    // END_CITED

                    private static void Add(List<string> violations, bool holds, string key)
                    {
                        if (!holds)
                            violations.Add(key);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2004")]
        public Task CC2004Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2004",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2004);

        // CC-2005: the list of violations is only returned from a public method.
        private const string Source2005 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2005
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    // BEGIN_CITED
                    public List<string> Validate()
                    {
                        var violations = new List<string>();
                        Add(violations, Operands is >= 1 and <= 1_000, "Operands");   // <- MUST-FIRE here
                        return violations;
                    }
                    // END_CITED

                    private static void Add(List<string> violations, bool holds, string key)
                    {
                        if (!holds)
                            violations.Add(key);
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2005")]
        public Task CC2005Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2005",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2005);

        // CC-2006: PR-7: the first violation is returned and Validate throws it.
        private const string Source2006 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2006
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    public void Validate()
                    {
                        if (FirstViolation() is { } violation)
                            throw new ArgumentOutOfRangeException(violation);
                    }

                    // BEGIN_CITED
                    private string? FirstViolation()
                    {
                        if (Operands is < 1)   // <- MUST-NOT-FIRE here
                            return "Operands";
                        return null;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2006")]
        public Task CC2006Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2006",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2006);

        // CC-2007: the first violation is ignored.
        private const string Source2007 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2007
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    public void Validate() => FirstViolation();

                    // BEGIN_CITED
                    private string? FirstViolation()
                    {
                        if (Operands is < 1)   // <- MUST-FIRE here
                            return "Operands";
                        return null;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2007")]
        public Task CC2007Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2007",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2007);

        // CC-2008: PR-7 as in ResearchGuidanceLimits: a local function lists the violations, their method returns an exception only when there are some, Validate throws it.
        private const string Source2008 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2008
            {
                public sealed class Limits
                {
                    public int Regions { get; init; } = 1;

                    public void Validate()
                    {
                        if (Refusal() is { } refusal)
                            throw refusal;
                    }

                    private Exception? Refusal() =>
                        Violations() is { Count: > 0 } violations ? new InvalidDataException(violations[0]) : null;

                    // BEGIN_CITED
                    private List<string> Violations()
                    {
                        var list = new List<string>();
                        void Add(string key) => list.Add(key);
                        if (Regions is < 1)   // <- MUST-NOT-FIRE here
                            Add("Regions");
                        return list;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2008")]
        public Task CC2008Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2008",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2008);

        // CC-2009: PR-8b: the answer of the range is returned, or kept in a local, and the caller throws on it.
        private const string Source2009 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2009
            {
                public static class Scores
                {
                    // BEGIN_CITED
                    private static bool PrecisionIsValid(double value) => double.IsFinite(value) && value is >= 0.0 and <= 100.0;   // <- MUST-NOT-FIRE here
                    // END_CITED

                    public static void Check(double value, int count)
                    {
                        var valid = count is >= 1 and <= 64;   // <- MUST-NOT-FIRE here
                        if (!valid || !PrecisionIsValid(value))
                            throw new InvalidDataException("out of range");
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2009")]
        public Task CC2009Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2009",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2009);

        // CC-2010: kept firing (PatternResearcher): a value silently too small above 2^30.
        private const string Source2010 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2010
            {
                public static class Sizes
                {
                    // BEGIN_CITED
                    public static int RoundUp(int value)
                    {
                        var r = 1;
                        while (r < value && r < 1 << 30) r <<= 1;   // <- MUST-FIRE here
                        return r;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2010")]
        public Task CC2010Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2010",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2010);

        // CC-2011: kept firing: a bound that cuts a value to fit, handed on through a helper, with no trace there.
        private const string Source2011 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2011
            {
                public static class Sizes
                {
                    // BEGIN_CITED
                    public static int Fit(int count) => Choose(count <= 4_096, count);   // <- MUST-FIRE here
                    // END_CITED

                    private static int Choose(bool fits, int count)
                    {
                        if (fits)
                            return count;
                        return 4_096;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2011")]
        public Task CC2011Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2011",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2011);

        // CC-2012: PR-8b: a switch guard holds the bound and the arm for all else throws (TypeFor, row O0461).
        private const string Source2012 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2012
            {
                public sealed class Kinds
                {
                    private readonly string[] _terminals;

                    public Kinds(string[] terminals) => _terminals = terminals;

                    // BEGIN_CITED
                    public string TypeFor(int kind, int index) => kind switch
                    {
                        0 when index >= 0 && index < 4_096 => _terminals[index],   // <- MUST-NOT-FIRE here
                        _ => throw new InvalidDataException("invalid reference"),
                    };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2012")]
        public Task CC2012Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2012",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2012);

        // CC-2013: PR-8b: a yes-or-no helper asked by a predicate, and the caller throws (PrecisionIsValid and IsSha, rows O0762 and O0794).
        private const string Source2013 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2013
            {
                public static class Receipts
                {
                    public static void Validate(double[] values, string fingerprint)
                    {
                        if (values.Any(value => !PrecisionIsValid(value)) || !IsSha(fingerprint))
                            throw new InvalidDataException("invalid receipt");
                    }

                    // BEGIN_CITED
                    private static bool PrecisionIsValid(double value) => double.IsFinite(value) && value is >= 0.0 and <= 100.0;   // <- MUST-NOT-FIRE here
                    private static bool IsSha(string value) => value is { Length: 64 } && value.All(Uri.IsHexDigit);   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2013")]
        public Task CC2013Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2013",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2013);

        // CC-2014: PR-8b: the throw after the last attempt, with a loop of its own inside (ReadManifestUncached, row O1144).
        private const string Source2014 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2014
            {
                public static class Manifests
                {
                    // BEGIN_CITED
                    public static string Read(Func<string[]> list, string wanted)
                    {
                        for (var attempt = 0; attempt < 3; attempt++)   // <- MUST-NOT-FIRE here
                        {
                            var paths = list();
                            var position = -1;
                            for (var index = 0; index < paths.Length; index++)
                            {
                                if (paths[index] == wanted)
                                {
                                    position = index;
                                    break;
                                }
                            }
                            if (position >= 0)
                            {
                                return paths[position];
                            }
                        }
                        throw new InvalidDataException("no manifest " + wanted);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2014")]
        public Task CC2014Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2014",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2014);

        // CC-2015: PR-8b: the check throws in the same condition, the bound left of && (rows O0066, O0198, O0808, O1160).
        private const string Source2015 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            using System.Numerics;

            namespace CanonicalCase_2015
            {
                public static class Projection
                {
                    // BEGIN_CITED
                    public static double Exact(long value, ulong selections, int region, int fallbacks)
                    {
                        var projected = (double)value;
                        if ((value < -4_096 || value > 4_096) && new BigInteger(projected) != new BigInteger(value))   // <- MUST-NOT-FIRE here
                            throw new InvalidDataException("not exact");
                        if (selections != 7UL && region >= fallbacks)   // <- MUST-NOT-FIRE here
                            throw new InvalidDataException("region");
                        return projected;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2015")]
        public Task CC2015Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2015",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2015);

        // CC-2016: PR-8b: the answer of a switch is kept in a local and thrown on (rows O0319, O0392).
        private const string Source2016 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            using System.Numerics;

            namespace CanonicalCase_2016
            {
                public static class Operands
                {
                    // BEGIN_CITED
                    public static void Check(int kind, int index, ulong band)
                    {
                        var valid = kind switch
                        {
                            0 => index >= 0 && index < 4_096,   // <- MUST-NOT-FIRE here
                            1 => band < 9_000UL,   // <- MUST-NOT-FIRE here
                            _ => throw new InvalidDataException("kind"),
                        };
                        if (!valid)
                            throw new InvalidDataException("operand");
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2016")]
        public Task CC2016Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2016",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2016);

        // CC-2017: PR-8b: a yes-or-no helper is the guard of a switch whose arm for all else throws (row O0554).
        private const string Source2017 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            using System.Numerics;

            namespace CanonicalCase_2017
            {
                public sealed class Bands
                {
                    private readonly List<ulong>? _constants;

                    public Bands(List<ulong>? constants) => _constants = constants;

                    public int Read(int kind, ulong band) => kind switch
                    {
                        0 when IsAvailable(band) => 1,
                        _ => throw new InvalidDataException("reference"),
                    };

                    // BEGIN_CITED
                    private bool IsAvailable(ulong band) => _constants is null
                        ? band < 9_000UL   // <- MUST-NOT-FIRE here
                        : band < (ulong)_constants.Count;
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2017")]
        public Task CC2017Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2017",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2017);

        // CC-2018: PR-8b: the other side of a ?: throws, or the predicate is asked by a check that throws (rows O1061, O1089).
        private const string Source2018 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            using System.Numerics;

            namespace CanonicalCase_2018
            {
                public static class Terms
                {
                    // BEGIN_CITED
                    public static (string, string)[] Read(string text, string name)
                    {
                        if (name.Any(character => character < ' '))   // <- MUST-NOT-FIRE here
                            throw new ArgumentException("name");
                        return text.Split(',').Select(pair => pair.Split('/'))
                            .Select(parts => parts.Length == 2 ? (parts[0], parts[1]) : throw new ArgumentException("pairs"))   // <- MUST-NOT-FIRE here
                            .ToArray();
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2018")]
        public Task CC2018Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2018",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2018);

        // CC-2019: a list that is a parameter: one caller throws it, another ignores it, so the limit is not on record.
        private const string Source2019 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2019
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    public void Validate()
                    {
                        var violations = new List<string>();
                        Collect(violations);
                        if (violations.Count > 0)
                            throw new InvalidDataException(violations[0]);
                    }

                    public void Lax()
                    {
                        var ignored = new List<string>();
                        Collect(ignored);
                    }

                    // BEGIN_CITED
                    private void Collect(List<string> violations)
                    {
                        if (Operands is < 1)   // <- MUST-FIRE here
                            violations.Add("Operands");
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2019")]
        public Task CC2019Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2019",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2019);

        // CC-2213: the list is thrown only together with another condition: without it the violation is lost.
        private const string Source2213 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2213
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    // BEGIN_CITED
                    public void Validate(bool strict)
                    {
                        var violations = new List<string>();
                        if (Operands is < 1)   // <- MUST-FIRE here
                            violations.Add("Operands");
                        if (strict && violations.Count > 0)
                            throw new InvalidDataException(violations[0]);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2213")]
        public Task CC2213Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2213",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2213);

        // CC-2214: the yes-or-no method is also handed on as a value, and nobody knows what is done with its answer.
        private const string Source2214 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2214
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    public Func<int, bool> Hand() => IsInRange;

                    public void Validate()
                    {
                        if (!IsInRange(Operands))
                            throw new InvalidDataException("Operands");
                    }

                    // BEGIN_CITED
                    private static bool IsInRange(int value) => value is >= 1 and <= 1_000;   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2214")]
        public Task CC2214Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2214",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2214);

        // CC-2215: the same method is asked twice in one check, and both answers are thrown.
        private const string Source2215 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2215
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    public void Validate(int first, int second)
                    {
                        ThrowIf(FirstViolation(first));
                        ThrowIf(FirstViolation(second));
                    }

                    private static void ThrowIf(string? violation)
                    {
                        if (violation is not null)
                            throw new InvalidDataException(violation);
                    }

                    // BEGIN_CITED
                    private static string? FirstViolation(int operands)
                    {
                        if (operands is < 1)   // <- MUST-NOT-FIRE here
                            return "Operands";
                        return null;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2215")]
        public Task CC2215Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2215",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2215);

        // CC-2216: the check throws when the list is EMPTY, so a violation passes silently.
        private const string Source2216 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2216
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    // BEGIN_CITED
                    public void Validate()
                    {
                        var violations = new List<string>();
                        if (Operands is < 1)   // <- MUST-FIRE here
                            violations.Add("Operands");
                        if (violations.Count <= 0)
                            throw new InvalidDataException("nothing to report");
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2216")]
        public Task CC2216Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2216",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2216);

        // CC-2170: the twin of CC-2008: Validate asks for the refusal and drops it.
        private const string Source2170 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2170
            {
                public sealed class Limits
                {
                    public int Regions { get; init; } = 1;

                    public void Validate()
                    {
                        _ = Refusal();
                    }

                    private Exception? Refusal() =>
                        Violations() is { Count: > 0 } violations ? new InvalidDataException(violations[0]) : null;

                    // BEGIN_CITED
                    private List<string> Violations()
                    {
                        var list = new List<string>();
                        void Add(string key) => list.Add(key);
                        if (Regions is < 1)   // <- MUST-FIRE here
                            Add("Regions");
                        return list;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2170")]
        public Task CC2170Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2170",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2170);

        // CC-2171: the twin of CC-2009: the caller only returns on the answer.
        private const string Source2171 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2171
            {
                public static class Scores
                {
                    // BEGIN_CITED
                    private static bool PrecisionIsValid(double value) => double.IsFinite(value) && value is >= 0.0 and <= 100.0;   // <- MUST-FIRE here
                    // END_CITED

                    public static void Check(double value, int count)
                    {
                        var valid = count is >= 1 and <= 64;   // <- MUST-FIRE here
                        if (!valid || !PrecisionIsValid(value))
                            return;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2171")]
        public Task CC2171Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2171",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2171);

        // CC-2172: the twin of CC-2012: the arm for all else hands out a value.
        private const string Source2172 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2172
            {
                public sealed class Kinds
                {
                    private readonly string[] _terminals;

                    public Kinds(string[] terminals) => _terminals = terminals;

                    // BEGIN_CITED
                    public string TypeFor(int kind, int index) => kind switch
                    {
                        0 when index >= 0 && index < 4_096 => _terminals[index],   // <- MUST-FIRE here
                        _ => "",
                    };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2172")]
        public Task CC2172Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2172",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2172);

        // CC-2173: the twin of CC-2013: the values the helper refuses are filtered out without a word.
        private const string Source2173 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2173
            {
                public static class Receipts
                {
                    public static void Validate(double[] values, string fingerprint)
                    {
                        var kept = values.Where(value => PrecisionIsValid(value)).ToArray();
                        if (!IsSha(fingerprint))
                            return;
                        Console.WriteLine(kept.Length);
                    }

                    // BEGIN_CITED
                    private static bool PrecisionIsValid(double value) => double.IsFinite(value) && value is >= 0.0 and <= 100.0;   // <- MUST-FIRE here
                    private static bool IsSha(string value) => value is { Length: 64 } && value.All(Uri.IsHexDigit);   
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2173")]
        public Task CC2173Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2173",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2173);

        // CC-2174: the twin of CC-2014: after the last attempt it returns without a word.
        private const string Source2174 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2174
            {
                public static class Manifests
                {
                    // BEGIN_CITED
                    public static string Read(Func<string[]> list, string wanted)
                    {
                        for (var attempt = 0; attempt < 3; attempt++)   // <- MUST-FIRE here
                        {
                            var paths = list();
                            var position = -1;
                            for (var index = 0; index < paths.Length; index++)
                            {
                                if (paths[index] == wanted)
                                {
                                    position = index;
                                    break;
                                }
                            }
                            if (position >= 0)
                            {
                                return paths[position];
                            }
                        }
                        return string.Empty;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2174")]
        public Task CC2174Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2174",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2174);

        // CC-2175: the twin of CC-2015: the conditions only return.
        private const string Source2175 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            using System.Numerics;

            namespace CanonicalCase_2175
            {
                public static class Projection
                {
                    // BEGIN_CITED
                    public static double Exact(long value, ulong selections, int region, int fallbacks)
                    {
                        var projected = (double)value;
                        if ((value < -4_096 || value > 4_096) && new BigInteger(projected) != new BigInteger(value))   // <- MUST-FIRE here
                            return 0;
                        if (selections != 7UL && region >= fallbacks)   // <- MUST-FIRE here
                            return 0;
                        return projected;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2175")]
        public Task CC2175Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2175",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2175);

        // CC-2176: the twin of CC-2016: the answer of the switch only returns.
        private const string Source2176 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            using System.Numerics;

            namespace CanonicalCase_2176
            {
                public static class Operands
                {
                    // BEGIN_CITED
                    public static void Check(int kind, int index, ulong band)
                    {
                        var valid = kind switch
                        {
                            0 => index >= 0 && index < 4_096,   // <- MUST-FIRE here
                            1 => band < 9_000UL,   // <- MUST-FIRE here
                            _ => throw new InvalidDataException("kind"),
                        };
                        if (!valid)
                            return;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2176")]
        public Task CC2176Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2176",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2176);

        // CC-2177: the twin of CC-2017: the arm for all else answers a number.
        private const string Source2177 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            using System.Numerics;

            namespace CanonicalCase_2177
            {
                public sealed class Bands
                {
                    private readonly List<ulong>? _constants;

                    public Bands(List<ulong>? constants) => _constants = constants;

                    public int Read(int kind, ulong band) => kind switch
                    {
                        0 when IsAvailable(band) => 1,
                        _ => 0,
                    };

                    // BEGIN_CITED
                    private bool IsAvailable(ulong band) => _constants is null
                        ? band < 9_000UL   // <- MUST-FIRE here
                        : band < (ulong)_constants.Count;
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2177")]
        public Task CC2177Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2177",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2177);

        // CC-2178: the twin of CC-2018: the other side hands out a default, and the predicate only returns.
        private const string Source2178 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;
            using System.Numerics;

            namespace CanonicalCase_2178
            {
                public static class Terms
                {
                    // BEGIN_CITED
                    public static (string, string)[] Read(string text, string name)
                    {
                        if (name.Any(character => character < ' '))   // <- MUST-FIRE here
                            return Array.Empty<(string, string)>();
                        return text.Split(',').Select(pair => pair.Split('/'))
                            .Select(parts => parts.Length == 2 ? (parts[0], parts[1]) : (string.Empty, string.Empty))   // <- MUST-FIRE here
                            .ToArray();
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2178")]
        public Task CC2178Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2178",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2178);

        // CC-2179: the twin of CC-2215: the second answer is dropped.
        private const string Source2179 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2179
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    public void Validate(int first, int second)
                    {
                        ThrowIf(FirstViolation(first));
                        _ = FirstViolation(second);
                    }

                    private static void ThrowIf(string? violation)
                    {
                        if (violation is not null)
                            throw new InvalidDataException(violation);
                    }

                    // BEGIN_CITED
                    private static string? FirstViolation(int operands)
                    {
                        if (operands is < 1)   // <- MUST-FIRE here
                            return "Operands";
                        return null;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2179")]
        public Task CC2179Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2179",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2179);

        // CC-2180: kept reported (row O0401, O0402): a doubling loop stops at half the maximum and nothing records it.
        private const string Source2180 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Numerics;

            namespace CanonicalCase_2180
            {
                public static class Cells
                {
                    // BEGIN_CITED
                    public static ulong Largest(ulong maximum)
                    {
                        var result = 1UL;
                        while (result <= maximum / 2) result *= 2;   // <- MUST-FIRE here
                        return result;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2180")]
        public Task CC2180Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2180",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2180);

        // CC-2181: the silent twin of CC-2180: the power of two is calculated, and a value that does not fit throws.
        private const string Source2181 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Numerics;

            namespace CanonicalCase_2181
            {
                public static class Cells
                {
                    // BEGIN_CITED
                    public static ulong Largest(ulong maximum) =>
                        maximum > 0 ? 1UL << System.Numerics.BitOperations.Log2(maximum) : throw new InvalidDataException("no cells");   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2181")]
        public Task CC2181Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2181",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2181);

        // CC-2182: kept reported (row O0278): a count that does not fit a list is cut to fit.
        private const string Source2182 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Numerics;

            namespace CanonicalCase_2182
            {
                public static class Entries
                {
                    // BEGIN_CITED
                    public static List<int> Ordered(long totalEntries) => new List<int>((int)Math.Min(totalEntries, int.MaxValue));   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2182")]
        public Task CC2182Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2182",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrClamp,
                Source2182);

        // CC-2183: the silent twin of CC-2182: a count that does not fit throws.
        private const string Source2183 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;
            using System.Numerics;

            namespace CanonicalCase_2183
            {
                public static class Entries
                {
                    // BEGIN_CITED
                    public static List<int> Ordered(long totalEntries) => new List<int>(checked((int)totalEntries));   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2183")]
        public Task CC2183Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2183",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3Or7,
                Source2183);

        // CC-2184: a loop exit in a method that returns and fills nothing: Info, with no word of an own answer (text: ApprovedMessageTests.DropInfo).
        private const string Source2184 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2184
            {
                public sealed class Row { public bool IsPadding { get; init; } }

                public static class C
                {
                    // BEGIN_CITED
                    public static void A(List<Row> rows)
                    {
                        foreach (var row in rows)
                        {
                            if (row.IsPadding) continue;   // <- MUST-FIRE here
                        }
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2184")]
        public Task CC2184Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2184",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source2184);

        // CC-2185: the same exit in a method that has an answer: Info that says it may be that answer (text: ApprovedMessageTests.DropInfoWhereTheMethodHasAnAnswer).
        private const string Source2185 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2185
            {
                public sealed class Row { public bool IsPadding { get; init; } }

                public static class C
                {
                    // BEGIN_CITED
                    public static int A(List<Row> rows)
                    {
                        foreach (var row in rows)
                        {
                            if (row.IsPadding) continue;   // <- MUST-FIRE here
                        }

                        return rows.Count;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2185")]
        public Task CC2185Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2185",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.InfoOnlyClass3,
                Source2185);

        // CC-2188: the list is thrown only from six entries on, so fewer violations pass without a word.
        private const string Source2188 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2188
            {
                public sealed class Limits
                {
                    public int Operands { get; init; } = 1;

                    // BEGIN_CITED
                    public void Validate()
                    {
                        var violations = new List<string>();
                        if (Operands is < 1)   // <- MUST-FIRE here
                            violations.Add("Operands");
                        if (violations.Count > 5)
                            throw new InvalidDataException(violations[0]);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2188")]
        public Task CC2188Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2188",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2188);

        // CC-2189: a recursion that hands the answer back as it got it adds no caller: the only way out throws.
        private const string Source2189 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2189
            {
                public static class Walk
                {
                    public static void Validate(int depth)
                    {
                        if (Refusal(depth) is { } refusal)
                            throw new InvalidDataException(refusal);
                    }

                    // BEGIN_CITED
                    private static string? Refusal(int depth)
                    {
                        if (depth is > 64)   // <- MUST-NOT-FIRE here
                            return "too deep";
                        if (depth is 0)
                            return null;
                        return Refusal(depth - 1);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2189")]
        public Task CC2189Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2189",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2189);

        // CC-2186: the twin of CC-2189: the only outside caller drops the answer.
        private const string Source2186 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2186
            {
                public static class Walk
                {
                    public static void Validate(int depth)
                    {
                        _ = Refusal(depth);
                    }

                    // BEGIN_CITED
                    private static string? Refusal(int depth)
                    {
                        if (depth is > 64)   // <- MUST-FIRE here
                            return "too deep";
                        if (depth is 0)
                            return null;
                        return Refusal(depth - 1);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2186")]
        public Task CC2186Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2186",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2186);

        // CC-2187: the method asks itself and swallows the answer.
        private const string Source2187 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2187
            {
                public static class Walk
                {
                    public static void Validate(int depth)
                    {
                        if (Refusal(depth) is { } refusal)
                            throw new InvalidDataException(refusal);
                    }

                    // BEGIN_CITED
                    private static string? Refusal(int depth)
                    {
                        if (depth is > 64)   // <- MUST-FIRE here
                            return "too deep";
                        if (depth is 0)
                            return null;
                        if (Refusal(depth - 1) is not null)
                            return null;
                        return null;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2187")]
        public Task CC2187Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2187",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2187);

        // CC-2205: two methods hand the same answer to each other, and the caller outside the ring throws it.
        private const string Source2205 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2205
            {
                public static class Walk
                {
                    public static void Validate(int depth)
                    {
                        if (Even(depth) is { } refusal)
                            throw new InvalidDataException(refusal);
                    }

                    // BEGIN_CITED
                    private static string? Even(int depth)
                    {
                        if (depth is > 64)   // <- MUST-NOT-FIRE here
                            return "too deep";
                        if (depth is 0)
                            return null;
                        return Odd(depth - 1);
                    }
                    // END_CITED

                    private static string? Odd(int depth) => Even(depth - 1);
                }
            }
            """";

        [Fact(DisplayName = "CC-2205")]
        public Task CC2205Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2205",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2205);

        // CC-2206: a generic yes-or-no helper, and every caller throws on the answer.
        private const string Source2206 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2206
            {
                public static class Sizes
                {
                    public static void Validate(string[] names, string[] paths)
                    {
                        if (!Fits(names))
                            throw new InvalidDataException("names");
                        if (!Fits<string>(paths))
                            throw new InvalidDataException("paths");
                    }

                    // BEGIN_CITED
                    private static bool Fits<T>(T[] items) => items.Length is <= 1_000;   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2206")]
        public Task CC2206Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2206",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2206);

        // CC-2207: the same helper, and the caller that writes the type argument drops the answer.
        private const string Source2207 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2207
            {
                public static class Sizes
                {
                    public static void Validate(string[] names, string[] paths)
                    {
                        if (!Fits(names))
                            throw new InvalidDataException("names");
                        _ = Fits<string>(paths);
                    }

                    // BEGIN_CITED
                    private static bool Fits<T>(T[] items) => items.Length is <= 1_000;   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2207")]
        public Task CC2207Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2207",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2207);

        // CC-2208: the answer goes into a local that only the next statement reads, to return it: the same as returning the call.
        private const string Source2208 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2208
            {
                public static class Walk
                {
                    public static void Validate(int depth, bool verbose)
                    {
                        if (Refusal(depth, verbose) is { } refusal)
                            throw new InvalidDataException(refusal);
                    }

                    // BEGIN_CITED
                    private static string? Refusal(int depth, bool verbose)
                    {
                        if (depth is > 64)   // <- MUST-NOT-FIRE here
                            return "too deep";
                        if (depth is 0)
                            return null;
                        var answer = Refusal(depth - 1, verbose);
                        return answer;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2208")]
        public Task CC2208Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2208",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoLimit,
                Source2208);

        // CC-2209: the local is returned only when asked for, so the answer can be lost.
        private const string Source2209 =
            """"
            using System;
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2209
            {
                public static class Walk
                {
                    public static void Validate(int depth, bool verbose)
                    {
                        if (Refusal(depth, verbose) is { } refusal)
                            throw new InvalidDataException(refusal);
                    }

                    // BEGIN_CITED
                    private static string? Refusal(int depth, bool verbose)
                    {
                        if (depth is > 64)   // <- MUST-FIRE here
                            return "too deep";
                        if (depth is 0)
                            return null;
                        var answer = Refusal(depth - 1, verbose);
                        if (verbose)
                            return answer;
                        return null;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2209")]
        public Task CC2209Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2209",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.LimitOrChoice,
                Source2209);
    }
}
