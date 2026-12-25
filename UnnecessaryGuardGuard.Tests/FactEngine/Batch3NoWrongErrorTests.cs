using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>
    /// Each source is code whose guard IS needed: the program shows it (the guard fires on the input, or the result without it differs).
    /// UGG must raise no Class 1 or Class 2 Error on it ("no Error that we know can be wrong").
    /// </summary>
    public sealed class Batch3NoWrongErrorTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string FloatCeiling = """
            using System;
            public static class P {
                public static int Pick(int len, float ratio) {
                    if (len < 0) throw new ArgumentOutOfRangeException(nameof(len));
                    if (!(ratio >= 0f && ratio <= 1f)) throw new ArgumentOutOfRangeException(nameof(ratio));
                    if ((int)Math.Ceiling(len * ratio) > len) throw new InvalidOperationException("overshoot");
                    return (int)Math.Ceiling(len * ratio);
                }
            }
            """;

        private const string WhenGuardSwitch = """
            using System;
            public static class P {
                public static int Pick(int x, bool flag) {
                    if (x != 1 && x != 2) throw new ArgumentOutOfRangeException(nameof(x));
                    switch (x) {
                        case 1 when flag: return 10;
                        case 2: return 20;
                        default: throw new ArgumentOutOfRangeException(nameof(x));
                    }
                }
            }
            """;

        private const string LambdaMutator = """
            using System;
            internal sealed class Counter {
                private int _n;
                internal void Set(int v) { _n = v; }
                internal int Read() { if (_n < 0) return 0; return _n; }
            }
            public static class P { public static int Run() { var c = new Counter(); Action a = () => c.Set(-5); a(); return c.Read(); } }
            """;

        private const string LocalFunctionMutator = """
            internal sealed class Counter {
                private int _n;
                internal void Set(int v) { _n = v; }
                internal int Read() { if (_n < 0) return 0; return _n; }
            }
            public static class P { public static int Run() { var c = new Counter(); void Go() { c.Set(-5); } Go(); return c.Read(); } }
            """;

        private const string SettableSibling = """
            internal sealed class Cfg {
                internal int Mode { get; }
                internal int Size { get; set; }
                internal bool Big => Mode > 5;
                internal Cfg(int mode, int size) { Mode = mode; Size = size; }
            }
            internal sealed class Src { internal int Level { get; init; } }
            public static class P {
                internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                internal static void Reset(Cfg c) { c.Size = 0; }
                internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                public static int Run() { var c = Make(new Src { Level = 9 }); Reset(c); return Use(c); }
            }
            """;

        // Two constructors: the second one pairs a large mode with another size, so the check is reached.
        private const string SecondConstructorBreaksThePair = """
            internal sealed class Cfg {
                internal int Mode { get; }
                internal int Size { get; }
                internal bool Big => Mode > 5;
                internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                internal Cfg(int mode, int size, int spare) { Mode = mode; Size = size - spare; }
            }
            internal sealed class Src { internal int Level { get; init; } }
            public static class P {
                internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                internal static Cfg Other(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10, 1);
                internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                public static int Run() { var c = Other(new Src { Level = 9 }); return Use(c) + Use(Make(new Src { Level = 1 })); }
            }
            """;

        [Fact]
        public async Task ASecondConstructorThatBreaksThePairKeepsTheCheck()
        {
            await AssertNoErrorAsync(SecondConstructorBreaksThePair).ConfigureAwait(true);
            Assert.Equal("-1", Run(SecondConstructorBreaksThePair, "Run"));
        }

        private const string SettableMode = """
            internal sealed class Cfg {
                internal int Mode { get; set; }
                internal int Size { get; }
                internal bool Big => Mode > 5;
                internal Cfg(int mode, int size) { Mode = mode; Size = size; }
            }
            internal sealed class Src { internal int Level { get; init; } }
            public static class P {
                internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                public static int Run() { var c = Make(new Src { Level = 1 }); c.Mode = 9; return Use(c); }
            }
            """;

        private const string LazyForeachCallee = """
            using System;
            using System.Collections.Generic;
            public static class P {
                private static void Walk(IEnumerable<int> items) { foreach (var x in items) { } }
                public static void Run(IEnumerable<int> items, bool skip) { if (skip) { return; } Walk(items); }
                private static IEnumerable<int> Boom() { throw new InvalidOperationException("enumerated"); yield break; }
                public static string Go() { try { Run(Boom(), true); return "no exception"; } catch (InvalidOperationException e) { return "threw " + e.Message; } }
            }
            """;

        private const string ListAlias = """
            using System.Collections.Generic;
            public static class P {
                public static int Run() {
                    var l = new List<int>();
                    var m = l;
                    l.Add(1);
                    if (m.Count == 0) { return -1; }
                    return m.Count;
                }
            }
            """;

        private const string ConditionalAccessNull = """
            public static class P {
                public static int Run(string? s) {
                    int n = s?.Length ?? -1;
                    var u = s?.ToUpperInvariant();
                    if (s == null) { return n; }
                    return u!.Length;
                }
                public static string Go() => Run(null).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            """;

        private const string RefReadonlyAlias = """
            public static class P {
                public static int Run() {
                    int x = 1;
                    ref readonly int r = ref x;
                    x = 5;
                    if (r == 1) { return -1; }
                    return r;
                }
            }
            """;

        [Fact]
        public async Task NullCheckAfterConditionalAccessIsNeeded()
        {
            await AssertNoErrorAsync(ConditionalAccessNull).ConfigureAwait(true);
            Assert.Equal("-1", Run(ConditionalAccessNull, "Go"));
        }

        [Fact]
        public async Task RefReadonlyAliasSeesTheWrite()
        {
            await AssertNoErrorAsync(RefReadonlyAlias).ConfigureAwait(true);
            Assert.Equal("5", Run(RefReadonlyAlias, "Run"));
        }

        [Fact]
        public async Task FloatCeilingGuardIsNeeded()
        {
            await AssertNoErrorAsync(FloatCeiling).ConfigureAwait(true);
            Assert.Contains("InvalidOperation", Run(FloatCeiling, "Pick", 16777219, 1f), StringComparison.Ordinal);
        }

        [Fact]
        public async Task SwitchDefaultBehindAWhenClauseIsNeeded()
        {
            await AssertNoErrorAsync(WhenGuardSwitch).ConfigureAwait(true);
            Assert.Contains("ArgumentOutOfRange", Run(WhenGuardSwitch, "Pick", 1, false), StringComparison.Ordinal);
        }

        [Fact]
        public async Task PrivateFieldWrittenInALambdaIsNeeded()
        {
            await AssertNoErrorAsync(LambdaMutator).ConfigureAwait(true);
            Assert.Equal("0", Run(LambdaMutator, "Run"));
        }

        [Fact]
        public async Task PrivateFieldWrittenInALocalFunctionIsNeeded()
        {
            await AssertNoErrorAsync(LocalFunctionMutator).ConfigureAwait(true);
            Assert.Equal("0", Run(LocalFunctionMutator, "Run"));
        }

        [Fact]
        public async Task SettableSiblingPropertyIsNeeded()
        {
            await AssertNoErrorAsync(SettableSibling).ConfigureAwait(true);
            Assert.Equal("-1", Run(SettableSibling, "Run"));
        }

        [Fact]
        public async Task TwoConstructorsThatEachPairThePropertiesProveTheCheck()
        {
            var source = SecondConstructorBreaksThePair.Replace("Size = size - spare;", "Size = size;", StringComparison.Ordinal);
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => string.Equals(d.Id, "UGG1001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task SettableComparedPropertyIsNeeded()
        {
            await AssertNoErrorAsync(SettableMode).ConfigureAwait(true);
            Assert.Equal("-1", Run(SettableMode, "Run"));
        }

        [Fact]
        public async Task GuardBeforeALazyForeachCalleeIsNeeded()
        {
            await AssertNoErrorAsync(LazyForeachCallee).ConfigureAwait(true);
            Assert.Equal("no exception", Run(LazyForeachCallee, "Go"));
        }

        [Fact]
        public async Task ListLengthThroughAnAliasIsNotStale()
        {
            await AssertNoErrorAsync(ListAlias).ConfigureAwait(true);
            Assert.Equal("1", Run(ListAlias, "Run"));
        }

        // The twins of the sources above, each without the one thing that keeps its guard: the same check is then reported, so the silence
        // above is not for want of a value.
        public static TheoryData<string> Twins => new()
        {
            SettableSibling.Replace("int Size { get; set; }", "int Size { get; }", StringComparison.Ordinal)
                .Replace("internal static void Reset(Cfg c) { c.Size = 0; }", string.Empty, StringComparison.Ordinal)
                .Replace("Reset(c); ", string.Empty, StringComparison.Ordinal),
            SettableMode.Replace("int Mode { get; set; }", "int Mode { get; }", StringComparison.Ordinal)
                .Replace("c.Mode = 9; ", string.Empty, StringComparison.Ordinal),
            LambdaMutator.Replace("Action a = () => c.Set(-5); a();", "c.Set(5);", StringComparison.Ordinal),
            LocalFunctionMutator.Replace("void Go() { c.Set(-5); } Go();", "c.Set(5);", StringComparison.Ordinal),
            ListAlias.Replace("l.Add(1);", string.Empty, StringComparison.Ordinal),
            ConditionalAccessNull.Replace("s?.Length ?? -1", "s.Length", StringComparison.Ordinal)
                .Replace("s?.ToUpperInvariant()", "s.ToUpperInvariant()", StringComparison.Ordinal),
            RefReadonlyAlias.Replace("ref readonly int r = ref x;", "int r = x;", StringComparison.Ordinal),
            LazyForeachCallee.Replace("{ foreach (var x in items) { } }", "{ }", StringComparison.Ordinal),
        };

        [Theory]
        [MemberData(nameof(Twins))]
        public async Task TheTwinWithoutWhatKeepsTheGuardIsReported(string source)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        // The same check of the same member declared in the analysed code, where its one value is seen.
        [Fact]
        public async Task AnOwnPropertyThatIsNeverNullIsReported()
        {
            var diagnostics = await AnalyzerHarness.RunAsync(
                "public sealed class Lib { public string Name { get; } = \"a\"; } public static class P { public static bool NameIsNull(Lib t) { if (t.Name == null) { return true; } return false; } }").ConfigureAwait(true);
            Assert.Contains(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        [Theory]
        [InlineData("public class Lib { public string Name { get; } = default!; }")]
        [InlineData("public sealed class Lib { public string Name { get; } public Lib() { Name = null!; } }")]
        [InlineData("public struct Lib { public string Name { get; } public Lib(string n) { Name = n; } }")]
        public async Task AnnotationOfAReferencedLibraryPropertyIsNotProof(string library)
        {
            var libOptions = HarnessOptions.Default with { AssemblyName = "LibA" };
            var libCompilation = AnalyzerHarness.Compile(libOptions, library);
            using var stream = new MemoryStream();
            Assert.True(libCompilation.Emit(stream, cancellationToken: TestContext.Current.CancellationToken).Success);
            var reference = MetadataReference.CreateFromImage(stream.ToArray());
            var appOptions = HarnessOptions.Default with { AssemblyName = "App", ExtraReferences = new List<MetadataReference> { reference } };
            var app = AnalyzerHarness.Compile(appOptions, "public static class P { public static bool NameIsNull(Lib t) { if (t.Name == null) { return true; } return false; } }");
            Assert.Empty(AnalyzerHarness.CompilerErrors(app));
            var diagnostics = await AnalyzerHarness.RunOnAsync(app, appOptions, new UggAnalyzer()).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        private static async Task AssertNoErrorAsync(string source)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            var wrong = diagnostics.Where(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)).Select(d => d.Id + " " + d.GetMessage(CultureInfo.InvariantCulture)).ToList();
            Assert.True(wrong.Count == 0, "UGG raised an Error on a guard that is needed: " + string.Join(" | ", wrong));
        }

        private static string Run(string source, string method, params object[] args)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default with { AssemblyName = "Exec" + Guid.NewGuid().ToString("N") }, source);
            using var stream = new MemoryStream();
            Assert.True(compilation.Emit(stream, cancellationToken: TestContext.Current.CancellationToken).Success);
            var type = Assembly.Load(stream.ToArray()).GetType("P")!;
            try
            {
                return Convert.ToString(type.GetMethod(method, BindingFlags.Public | BindingFlags.Static)!.Invoke(null, args), CultureInfo.InvariantCulture) ?? string.Empty;
            }
            catch (TargetInvocationException e)
            {
                return "threw " + e.InnerException!.GetType().Name;
            }
        }
    }
}
