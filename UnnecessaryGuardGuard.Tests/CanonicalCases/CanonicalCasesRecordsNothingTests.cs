using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>What says nothing and so records nothing: a value put back to nothing and a Hidden diagnostic, each case with its twin.</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesRecordsNothingTests
    {
        // CC-2980: A flag is set to a named member of an enum and printed. The member is an answer, though its value is 0.
        private const string Source2980 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2980
            {
                // BEGIN_CITED
                internal enum Outcome { Rejected, Accepted }

                internal sealed class Totals
                {
                    private Outcome _last = Outcome.Accepted;

                    private long _sum;

                    public void Report() => Console.WriteLine(_last + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-NOT-FIRE here
                            {
                                _last = Outcome.Rejected;
                                continue;
                            }

                            _last = Outcome.Accepted;
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2980")]
        public Task CC2980Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2980", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2980);

        // CC-2989: CC-2980 with one fact changed: the member is written as `default`, which says nothing.
        private const string Source2989 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2989
            {
                // BEGIN_CITED
                internal enum Outcome { Rejected, Accepted }

                internal sealed class Totals
                {
                    private Outcome _last = Outcome.Accepted;

                    private long _sum;

                    public void Report() => Console.WriteLine(_last + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-FIRE here
                            {
                                _last = default;
                                continue;
                            }

                            _last = Outcome.Accepted;
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2989")]
        public Task CC2989Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2989", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2989);

        // CC-2981: A catch only reports a Hidden diagnostic, which reaches nobody: nothing records the failure.
        private const string Source2981 =
            """"
            #nullable enable
            using System;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_2981
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static readonly DiagnosticDescriptor Quiet = new("X1", "t", "m", "c", DiagnosticSeverity.Hidden, isEnabledByDefault: true);

                    public static void Check(SymbolAnalysisContext context)
                    {
                        try
                        {
                            int.Parse(context.Symbol.Name, System.Globalization.CultureInfo.InvariantCulture);
                        }
                        catch (FormatException)   // <- MUST-FIRE here
                        {
                            context.ReportDiagnostic(Diagnostic.Create(Quiet, Location.None));
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2981")]
        public Task CC2981Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2981", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2981, roslynReferences: true);

        // CC-2990: CC-2981 with one fact changed: the descriptor is a Warning, so the report records the failure.
        private const string Source2990 =
            """"
            #nullable enable
            using System;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_2990
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static readonly DiagnosticDescriptor Quiet = new("X1", "t", "m", "c", DiagnosticSeverity.Warning, isEnabledByDefault: true);

                    public static void Check(SymbolAnalysisContext context)
                    {
                        try
                        {
                            int.Parse(context.Symbol.Name, System.Globalization.CultureInfo.InvariantCulture);
                        }
                        catch (FormatException)   // <- MUST-NOT-FIRE here
                        {
                            context.ReportDiagnostic(Diagnostic.Create(Quiet, Location.None));
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2990")]
        public Task CC2990Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2990", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2990, roslynReferences: true);

        // CC-2982: The diagnostic is made without a descriptor, and its severity argument is Hidden: nothing records the skip.
        private const string Source2982 =
            """"
            #nullable enable
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_2982
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static readonly DiagnosticDescriptor Shown = new("X2", "t", "m", "c", DiagnosticSeverity.Warning, isEnabledByDefault: true);

                    public static void Check(SymbolAnalysisContext context)
                    {
                        if (context.Symbol.IsImplicitlyDeclared)   // <- MUST-FIRE here
                        {
                            context.ReportDiagnostic(Diagnostic.Create("X1", "c", "skipped", DiagnosticSeverity.Hidden, DiagnosticSeverity.Hidden, true, 1));
                            return;
                        }

                        context.ReportDiagnostic(Diagnostic.Create(Shown, context.Symbol.Locations[0]));
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2982")]
        public Task CC2982Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2982", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2982, roslynReferences: true);

        // CC-2991: CC-2982 with one fact changed: the severity is Warning, so the report records the skip.
        private const string Source2991 =
            """"
            #nullable enable
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_2991
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static readonly DiagnosticDescriptor Shown = new("X2", "t", "m", "c", DiagnosticSeverity.Warning, isEnabledByDefault: true);

                    public static void Check(SymbolAnalysisContext context)
                    {
                        if (context.Symbol.IsImplicitlyDeclared)   // <- MUST-NOT-FIRE here
                        {
                            context.ReportDiagnostic(Diagnostic.Create("X1", "c", "skipped", DiagnosticSeverity.Warning, DiagnosticSeverity.Warning, true, 1));
                            return;
                        }

                        context.ReportDiagnostic(Diagnostic.Create(Shown, context.Symbol.Locations[0]));
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2991")]
        public Task CC2991Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2991", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2991, roslynReferences: true);

        // CC-2983: Two fields are put back to 0 in one statement: that is no record.
        private const string Source2983 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2983
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private int _streak;

                    private int _run;

                    private long _sum;

                    public void Report() => Console.WriteLine(_streak + " " + _run + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-FIRE here
                            {
                                _streak = _run = 0;
                                continue;
                            }

                            _streak++;
                            _run++;
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2983")]
        public Task CC2983Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2983", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2983);

        // CC-2992: CC-2983 with one fact changed: the fields are set to 1, which records the reading.
        private const string Source2992 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2992
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private int _streak;

                    private int _run;

                    private long _sum;

                    public void Report() => Console.WriteLine(_streak + " " + _run + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-NOT-FIRE here
                            {
                                _streak = _run = 1;
                                continue;
                            }

                            _streak++;
                            _run++;
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2992")]
        public Task CC2992Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2992", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2992);

        // CC-2984: A set is put back to an empty one made with its comparer: that is no record.
        private const string Source2984 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2984
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private HashSet<string> _seen = new(StringComparer.Ordinal);

                    private long _sum;

                    public void Report() => Console.WriteLine(string.Join(",", _seen) + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-FIRE here
                            {
                                _seen = new HashSet<string>(StringComparer.Ordinal);
                                continue;
                            }

                            _seen.Add("x");
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2984")]
        public Task CC2984Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2984", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2984);

        // CC-2993: CC-2984 with one fact changed: the new set is filled from another collection.
        private const string Source2993 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2993
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private HashSet<string> _seen = new(StringComparer.Ordinal);

                    private long _sum;

                    public void Report() => Console.WriteLine(string.Join(",", _seen) + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-NOT-FIRE here
                            {
                                _seen = new HashSet<string>(new[] { "passed over" }, StringComparer.Ordinal);
                                continue;
                            }

                            _seen.Add("x");
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2993")]
        public Task CC2993Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2993", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2993);

        // CC-2985: An array field is put back to an array of length 0: that is no record.
        private const string Source2985 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2985
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private int[] _recent = Array.Empty<int>();

                    private long _sum;

                    public void Report() => Console.WriteLine(_recent.Length + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-FIRE here
                            {
                                _recent = new int[0];
                                continue;
                            }

                            _recent = new[] { reading };
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2985")]
        public Task CC2985Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2985", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2985);

        // CC-2994: CC-2985 with one fact changed: the new array holds the reading.
        private const string Source2994 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2994
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private int[] _recent = Array.Empty<int>();

                    private long _sum;

                    public void Report() => Console.WriteLine(_recent.Length + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-NOT-FIRE here
                            {
                                _recent = new[] { reading };
                                continue;
                            }

                            _recent = new[] { reading };
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2994")]
        public Task CC2994Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2994", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2994);

        // CC-2986: A char field is put back to '\0': that is no record.
        private const string Source2986 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2986
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private char _last;

                    private long _sum;

                    public void Report() => Console.WriteLine(_last + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-FIRE here
                            {
                                _last = '\0';
                                continue;
                            }

                            _last = 'k';
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2986")]
        public Task CC2986Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2986", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2986);

        // CC-2995: CC-2986 with one fact changed: the char written is one that says something.
        private const string Source2995 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;

            namespace CanonicalCase_2995
            {
                // BEGIN_CITED
                internal sealed class Totals
                {
                    private char _last;

                    private long _sum;

                    public void Report() => Console.WriteLine(_last + " " + _sum);

                    public void Add(IEnumerable<int> readings)
                    {
                        foreach (var reading in readings)
                        {
                            if (reading < 0)   // <- MUST-NOT-FIRE here
                            {
                                _last = 'x';
                                continue;
                            }

                            _last = 'k';
                            _sum += reading;
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2995")]
        public Task CC2995Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2995", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2995);

        // CC-2987: An immutable array is put back to Empty: nothing is said of the reading that was missing.
        private const string Source2987 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Collections.Immutable;

            namespace CanonicalCase_2987
            {
                // BEGIN_CITED
                internal sealed class Rates
                {
                    private ImmutableArray<int> _recent = ImmutableArray<int>.Empty;

                    public void Report() => Console.WriteLine(_recent.Length);

                    public void Count(int value) => _recent = _recent.Add(value);

                    public void First(IReadOnlyList<int> readings)
                    {
                        int first;
                        if (readings.Count == 0)   // <- MUST-FIRE here
                        {
                            _recent = ImmutableArray<int>.Empty;
                            first = 0;
                        }
                        else
                        {
                            first = readings[0];
                        }

                        Use(first);
                    }

                    private static void Use(int value) => GC.KeepAlive(value);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2987")]
        public Task CC2987Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2987", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2987);

        // CC-2996: CC-2987 with one fact changed: the array gets an element that marks the missing reading.
        private const string Source2996 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Collections.Immutable;

            namespace CanonicalCase_2996
            {
                // BEGIN_CITED
                internal sealed class Rates
                {
                    private ImmutableArray<int> _recent = ImmutableArray<int>.Empty;

                    public void Report() => Console.WriteLine(_recent.Length);

                    public void Count(int value) => _recent = _recent.Add(value);

                    public void First(IReadOnlyList<int> readings)
                    {
                        int first;
                        if (readings.Count == 0)   // <- MUST-NOT-FIRE here
                        {
                            _recent = _recent.Add(-1);
                            first = 0;
                        }
                        else
                        {
                            first = readings[0];
                        }

                        Use(first);
                    }

                    private static void Use(int value) => GC.KeepAlive(value);
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2996")]
        public Task CC2996Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2996", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2996);

        // CC-2988: The fallback only reaches a Hidden diagnostic, so nobody ever sees it.
        private const string Source2988 =
            """"
            #nullable enable
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_2988
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static readonly DiagnosticDescriptor Quiet = new("X1", "t", "{0}", "c", DiagnosticSeverity.Hidden, isEnabledByDefault: true);

                    public static void Check(SymbolAnalysisContext context, string? owner)
                    {
                        var name = owner ?? "anonymous";   // <- MUST-FIRE here
                        context.ReportDiagnostic(Diagnostic.Create(Quiet, Location.None, name));
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2988")]
        public Task CC2988Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2988", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2988, roslynReferences: true);

        // CC-2997: CC-2988 with one fact changed: the descriptor is a Warning, so the fallback is shown.
        private const string Source2997 =
            """"
            #nullable enable
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_2997
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static readonly DiagnosticDescriptor Quiet = new("X1", "t", "{0}", "c", DiagnosticSeverity.Warning, isEnabledByDefault: true);

                    public static void Check(SymbolAnalysisContext context, string? owner)
                    {
                        var name = owner ?? "anonymous";   // <- MUST-NOT-FIRE here
                        context.ReportDiagnostic(Diagnostic.Create(Quiet, Location.None, name));
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2997")]
        public Task CC2997Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2997", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2997, roslynReferences: true);
    }
}
