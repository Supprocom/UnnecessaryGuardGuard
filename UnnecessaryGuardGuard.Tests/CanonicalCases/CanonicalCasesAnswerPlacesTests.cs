using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// Where an answer goes and what it passes over: a resolver's zero, an optional filter, a reported diagnostic, a null behind a
    /// type test and a return on an empty list (CC-2670 to CC-2673, CC-2699, CC-2711 to CC-2713, CC-2913 to CC-2920).
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesAnswerPlacesTests
    {
        // CC-2670: a resolver's zero means "not mine" only as its answer; this one is stored, so it is a default.
        private const string Source2670 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2670
            {
                public static class Libraries
                {
                    private static nint _handle;
                    public static int Retries { get; private set; }

                    // BEGIN_CITED
                    public static void Register(int? configured) =>
                        NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, (name, assembly, path) =>
                        {
                            Retries = configured ?? 0;   // <- MUST-FIRE here
                            return _handle;
                        });
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2670")]
        public Task CC2670Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2670", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2670);

        // CC-2913: Twin of CC-2670: the resolver returns the zero, and the runtime goes on searching.
        private const string Source2913 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2913
            {
                public static class Libraries
                {
                    private static nint _handle;
                    public static int Retries { get; private set; }

                    // BEGIN_CITED
                    public static void Register(int? configured) =>
                        NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, (name, assembly, path) =>
                        {
                            return configured ?? 0;   // <- MUST-NOT-FIRE here
                        });
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2913")]
        public Task CC2913Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2913", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2913);

        // CC-2671: the switch's zero is stored in a property, and the resolver answers with something else.
        private const string Source2671 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2671
            {
                public static class Libraries
                {
                    private static nint _handle;
                    public static int Flags { get; private set; }

                    public static void Register() => NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, Resolve);

                    // BEGIN_CITED
                    private static nint Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
                    {
                        Flags = libraryName switch
                        {
                            "compiler" => 1,
                            "driver" => 2,
                            _ => 0,   // <- MUST-FIRE here
                        };
                        return _handle;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2671")]
        public Task CC2671Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2671", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2671);

        // CC-2914: Twin of CC-2671: the switch is what the resolver returns.
        private const string Source2914 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2914
            {
                public static class Libraries
                {
                    private static nint _handle;
                    public static int Flags { get; private set; }

                    public static void Register() => NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, Resolve);

                    // BEGIN_CITED
                    private static nint Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
                    {
                        return libraryName switch
                        {
                            "compiler" => _handle,
                            "driver" => _handle + 1,
                            _ => 0,   // <- MUST-NOT-FIRE here
                        };
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2914")]
        public Task CC2914Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2914", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2914);

        // CC-2672: a text that doesn't parse is stored as zero, which the runtime never sees.
        private const string Source2672 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2672
            {
                public static class Libraries
                {
                    private static nint _handle;
                    public static int Threads { get; private set; }

                    // BEGIN_CITED
                    public static void Register(string text) =>
                        NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, (name, assembly, path) =>
                        {
                            Threads = int.TryParse(text, out var parsed) ? parsed : 0;   // <- MUST-FIRE here
                            return _handle;
                        });
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2672")]
        public Task CC2672Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2672", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2672);

        // CC-2915: Twin of CC-2672: the resolver returns the zero for a text that doesn't parse.
        private const string Source2915 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2915
            {
                public static class Libraries
                {
                    private static nint _handle;
                    public static int Threads { get; private set; }

                    // BEGIN_CITED
                    public static void Register(string text) =>
                        NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, (name, assembly, path) =>
                        {
                            return nint.TryParse(text, out var parsed) ? parsed : 0;   // <- MUST-NOT-FIRE here
                        });
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2915")]
        public Task CC2915Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2915", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2915);

        // CC-2673: the filter is assigned a parse's answer, so a bad filter text keeps every item.
        private const string Source2673 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2673
            {
                public sealed record Item(string Name);

                public static class Items
                {
                    // BEGIN_CITED
                    public static List<Item> Pick(List<Item> items, string filter, Func<Item, bool>? predicate = null)
                    {
                        predicate = Compile(filter);
                        return items.Where(item => predicate?.Invoke(item) ?? true).ToList();   // <- MUST-FIRE here
                    }
                    // END_CITED

                    private static Func<Item, bool>? Compile(string filter)
                    {
                        if (filter.StartsWith('='))
                        {
                            return item => string.Equals(item.Name, filter.Substring(1), StringComparison.Ordinal);
                        }

                        return null;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2673")]
        public Task CC2673Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2673", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentReplace, Source2673);

        // CC-2916: Twin of CC-2673: the parse's answer is not assigned to the filter, so it is null only when none was given.
        private const string Source2916 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2916
            {
                public sealed record Item(string Name);

                public static class Items
                {
                    // BEGIN_CITED
                    public static List<Item> Pick(List<Item> items, string filter, Func<Item, bool>? predicate = null)
                    {
                        _ = Compile(filter);
                        return items.Where(item => predicate?.Invoke(item) ?? true).ToList();   // <- MUST-NOT-FIRE here
                    }
                    // END_CITED

                    private static Func<Item, bool>? Compile(string filter)
                    {
                        if (filter.StartsWith('='))
                        {
                            return item => string.Equals(item.Name, filter.Substring(1), StringComparison.Ordinal);
                        }

                        return null;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-2916")]
        public Task CC2916Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2916", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2916);

        // CC-2699: the reported diagnostic is a local made from a Hidden descriptor, which nobody sees.
        private const string Source2699 =
            """"
            #nullable enable
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_2699
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static readonly DiagnosticDescriptor Quiet = new("X1", "t", "m", "c", DiagnosticSeverity.Hidden, isEnabledByDefault: true);
                    private static readonly DiagnosticDescriptor Shown = new("X2", "t", "m", "c", DiagnosticSeverity.Warning, isEnabledByDefault: true);

                    public static void Check(SymbolAnalysisContext context)
                    {
                        if (context.Symbol.IsImplicitlyDeclared)   // <- MUST-FIRE here
                        {
                            var skipped = Diagnostic.Create(Quiet, Location.None);
                            context.ReportDiagnostic(skipped);
                            return;
                        }

                        context.ReportDiagnostic(Diagnostic.Create(Shown, context.Symbol.Locations[0]));
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2699")]
        public Task CC2699Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2699", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2699, roslynReferences: true);

        // CC-2917: Twin of CC-2699: the local is made from a Warning descriptor, which records the skip.
        private const string Source2917 =
            """"
            #nullable enable
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            namespace CanonicalCase_2917
            {
                // BEGIN_CITED
                public static class Host
                {
                    private static readonly DiagnosticDescriptor Quiet = new("X1", "t", "m", "c", DiagnosticSeverity.Hidden, isEnabledByDefault: true);
                    private static readonly DiagnosticDescriptor Shown = new("X2", "t", "m", "c", DiagnosticSeverity.Warning, isEnabledByDefault: true);

                    public static void Check(SymbolAnalysisContext context)
                    {
                        if (context.Symbol.IsImplicitlyDeclared)   // <- MUST-NOT-FIRE here
                        {
                            var skipped = Diagnostic.Create(Shown, Location.None);
                            context.ReportDiagnostic(skipped);
                            return;
                        }

                        context.ReportDiagnostic(Diagnostic.Create(Shown, context.Symbol.Locations[0]));
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2917")]
        public Task CC2917Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2917", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2917, roslynReferences: true);

        // CC-2711: the null returned after a search is "nothing found", not the type test's answer.
        private const string Source2711 =
            """"
            using System.IO;

            namespace CanonicalCase_2711
            {
                internal static class Markers
                {
                    // BEGIN_CITED
                    private static int? Find(object source)
                    {
                        if (source is not FileInfo file)
                            return -1;
                        foreach (var line in File.ReadLines(file.FullName))
                            if (line.StartsWith('#'))
                                return line.Length;
                        return null;
                    }

                    internal static int Length(object source) => Find(source) ?? 0;   // <- MUST-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2711")]
        public Task CC2711Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2711", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2711);

        // CC-2918: Twin of CC-2711: the null is the type test's answer, and the search answers with a number.
        private const string Source2918 =
            """"
            using System.IO;

            namespace CanonicalCase_2918
            {
                internal static class Markers
                {
                    // BEGIN_CITED
                    private static int? Find(object source)
                    {
                        if (source is not FileInfo file)
                            return null;
                        foreach (var line in File.ReadLines(file.FullName))
                            if (line.StartsWith('#'))
                                return line.Length;
                        return -1;
                    }

                    internal static int Length(object source) => Find(source) ?? 0;   // <- MUST-NOT-FIRE here
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2918")]
        public Task CC2918Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2918", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2918);

        // CC-2712: a deconstruction writes a null into the property, so its null is not only the type test's.
        private const string Source2712 =
            """"
            namespace CanonicalCase_2712
            {
                // BEGIN_CITED
                internal sealed class Meter
                {
                    private int stamp;

                    internal int? Count { get; private set; } = Measure(string.Empty);

                    internal void Reset() => (Count, stamp) = (null, 0);

                    internal int Stamp => stamp;

                    private static int? Measure(object source)
                    {
                        if (source is not string text)
                            return null;
                        return text.Length;
                    }

                    internal int Read() => Count ?? 0;   // <- MUST-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2712")]
        public Task CC2712Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2712", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2712);

        // CC-2919: Twin of CC-2712: the deconstruction writes other fields, and every write of the property is still known.
        private const string Source2919 =
            """"
            namespace CanonicalCase_2919
            {
                // BEGIN_CITED
                internal sealed class Meter
                {
                    private int stamp;
                    private int other;

                    internal int? Count { get; private set; } = Measure(string.Empty);

                    internal void Reset() => (other, stamp) = (0, 0);

                    internal int Stamp => stamp + other;

                    private static int? Measure(object source)
                    {
                        if (source is not string text)
                            return null;
                        return text.Length;
                    }

                    internal int Read() => Count ?? 0;   // <- MUST-NOT-FIRE here
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2919")]
        public Task CC2919Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2919", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3, Source2919);

        // CC-2713: the return also passes over the observers another object holds, which nothing records.
        private const string Source2713 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2713
            {
                // BEGIN_CITED
                public sealed class Hub
                {
                    public List<TextWriter> Observers { get; } = new();
                }

                public sealed class Buffer(Stream target, Hub hub)
                {
                    private readonly List<byte> waiting = new();

                    public void Flush()
                    {
                        if (waiting.Count == 0)   // <- MUST-FIRE here
                            return;
                        target.Write(waiting.ToArray());
                        waiting.Clear();
                        foreach (var observer in hub.Observers)
                            observer.Flush();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2713")]
        public Task CC2713Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2713", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2713);

        // CC-2920: Twin of CC-2713: the rest only adds to the other object's list and goes through none of it.
        private const string Source2920 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2920
            {
                // BEGIN_CITED
                public sealed class Hub
                {
                    public List<TextWriter> Observers { get; } = new();
                }

                public sealed class Buffer(Stream target, Hub hub)
                {
                    private readonly List<byte> waiting = new();

                    public void Flush()
                    {
                        if (waiting.Count == 0)   // <- MUST-NOT-FIRE here
                            return;
                        target.Write(waiting.ToArray());
                        waiting.Clear();
                        hub.Observers.Add(TextWriter.Null);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2920")]
        public Task CC2920Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2920", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2920);
    }
}
