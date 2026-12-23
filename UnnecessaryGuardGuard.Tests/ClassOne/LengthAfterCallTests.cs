using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>
    /// The length a caller, a constructor or an initializer gave a collection is true until something may have changed the
    /// collection: a check of it after that is not reported. An array and a string keep their length.
    /// </summary>
    [Trait("Area", "LengthAfterCall")]
    public sealed class LengthAfterCallTests
    {
        private const string Check = "return; }";

        private const string Grow = "private static void Grow(System.Collections.Generic.ICollection<int> items) { items.Add(1); }";

        private static string Caller(string argument, string parameterType, string body) =>
            "public static void Run() { M(" + argument + "); }\n"
            + "private static void M(" + parameterType + " items)\n{\n" + body + "\nUse();\n}\n" + Grow;

        private const string EmptyList = "new System.Collections.Generic.List<int>()";
        private const string OneList = "new System.Collections.Generic.List<int> { 1 }";
        private const string List = "System.Collections.Generic.List<int>";

        [Theory]
        [InlineData(OneList, List, "if (items.Count > 0) { items.RemoveAll(static item => item > 0);\nif (items.Count == 0) { return; } }")]
        [InlineData(EmptyList, List, "Grow(items);\nif (items.Count == 0) { return; }")]
        [InlineData(EmptyList, List, "items.Add(1);\nif (items.Count == 0) { return; }")]
        [InlineData(EmptyList, List, "items.AddRange(new[] { 1 });\nif (items.Count == 0) { return; }")]
        [InlineData(OneList, List, "items.Clear();\nif (items.Count > 0) { return; }")]
        [InlineData(EmptyList, List, "var other = items; other.Add(1);\nif (items.Count == 0) { return; }")]
        [InlineData(EmptyList, "System.Collections.Generic.IList<int>", "Grow(items);\nif (items.Count == 0) { return; }")]
        [InlineData(EmptyList, List, "System.Action add = () => items.Add(1); add();\nif (items.Count == 0) { return; }")]
        [InlineData(EmptyList, List, "System.Action check = () => { if (items.Count == 0) { return; } Use(); }; Grow(items); check();")]
        [InlineData(EmptyList, List, "try { Grow(items); Use(); }\ncatch (System.Exception) { if (items.Count == 0) { return; } }")]
        public async Task ACheckAfterSomethingMayHaveChangedTheCollectionIsNotCalledUnnecessaryAsync(string argument, string type, string body) =>
            Assert.False(await ReportsAsync(Caller(argument, type, body)).ConfigureAwait(true));

        [Fact]
        public async Task ACheckOfADictionaryAfterAKeyIsWrittenIsNotCalledUnnecessaryAsync() =>
            Assert.False(await ReportsAsync("""
                public static void M(System.Collections.Generic.Dictionary<int, int> items)
                {
                    if (items.Count != 0) { Use(); }
                    else
                    {
                        items[1] = 1;
                        if (items.Count == 0) { return; }
                    }
                }
                """).ConfigureAwait(true));

        // The twin of the dictionary above, with no key written.
        [Fact]
        public async Task ACheckOfADictionaryNothingWritesIsReportedAsync() =>
            Assert.True(await ReportsAsync("""
                public static void M(System.Collections.Generic.Dictionary<int, int> items)
                {
                    if (items.Count != 0) { Use(); }
                    else
                    {
                        if (items.Count == 0) { return; }
                    }
                }
                """).ConfigureAwait(true));

        // No twin: the length of a stored collection that can change is no fact of the member (CompilationFacts.OfStored), which these hold.
        [Theory]
        [InlineData("private readonly System.Collections.Generic.List<int> _items;\npublic C() { _items = new System.Collections.Generic.List<int>(); }\npublic void Add() { _items.Add(1); }\npublic void M()\n{\nif (_items.Count == 0) { return; }\nUse();\n}")]
        [InlineData("private System.Collections.Generic.List<int> Items { get; }\npublic C() { Items = new System.Collections.Generic.List<int>(); }\npublic void Add() { Items.Add(1); }\npublic void M()\n{\nif (Items.Count == 0) { return; }\nUse();\n}")]
        [InlineData("private readonly System.Collections.Generic.List<int> _items;\npublic C() { _items = new System.Collections.Generic.List<int>(); }\npublic void Add() { _items.Add(1); }\npublic void Run() { N(_items); }\nprivate static void N(System.Collections.Generic.List<int> items)\n{\nif (items.Count == 0) { return; }\nUse();\n}")]
        [InlineData("private readonly System.Collections.Generic.List<int> _items;\npublic C() { _items = new System.Collections.Generic.List<int>(); }\npublic void Add() { _items.Add(1); }\nprivate System.Collections.Generic.List<int> Get() { return _items; }\npublic void M()\n{\nvar items = Get();\nif (items.Count == 0) { return; }\nUse();\n}")]
        public async Task ACheckOfAStoredCollectionThatIsAddedToElsewhereIsNotCalledUnnecessaryAsync(string members) =>
            Assert.False(await ReportsAsync(members).ConfigureAwait(true));

        [Theory]
        // Nothing runs between the entry and the check.
        [InlineData(OneList, List, "if (items.Count == 0) { return; }")]
        // The twins of the rows above that start from an empty list, hold an interface, or clear the list.
        [InlineData(EmptyList, List, "if (items.Count == 0) { return; }")]
        [InlineData(EmptyList, "System.Collections.Generic.IList<int>", "if (items.Count == 0) { return; }")]
        [InlineData(OneList, List, "if (items.Count > 0) { return; }")]
        // An array and a string keep their length across any call.
        [InlineData("new[] { 1 }", "int[]", "Use();\nif (items.Length == 0) { return; }")]
        [InlineData("\"a\"", "string", "Use();\nif (items.Length == 0) { return; }")]
        public async Task ACheckTheCallersStillProveIsReportedAsync(string argument, string type, string body) =>
            Assert.True(await ReportsAsync(Caller(argument, type, body)).ConfigureAwait(true));

        [Fact]
        public async Task ACheckOfAStoredArrayTheConstructorSizedIsReportedAsync() =>
            Assert.True(await ReportsAsync(
                "private readonly int[] _items;\npublic C() { _items = new int[1]; }\npublic void M()\n{\nUse();\nif (_items.Length == 0) { return; }\nUse();\n}").ConfigureAwait(true));

        // A check, a call of a method of the program, and the same check again, on a collection seen through an interface.
        private static string Around(string helper) =>
            "public static void M(System.Collections.Generic.IReadOnlyCollection<int> items)\n{\n"
            + "if (items.Count == 0) { return; }\nHelper();\nif (items.Count == 0) { return; }\nUse();\n}\n" + helper;

        [Theory]
        // It adds through a second reference.
        [InlineData("private static readonly System.Collections.Generic.List<int> Shared = new();\nprivate static void Helper() { Shared.Add(1); }")]
        // Another thread can write while it waits for a lock, or where it lets that thread's writes be seen.
        [InlineData("private static readonly object Gate = new();\nprivate static void Helper() { lock (Gate) { } }")]
        [InlineData("private static readonly object Gate = new();\nprivate static void Helper() { System.Threading.Monitor.Enter(Gate); System.Threading.Monitor.Exit(Gate); }")]
        [InlineData("private static void Helper() { System.Threading.Interlocked.MemoryBarrier(); }")]
        [InlineData("private static int _seen;\nprivate static void Helper() { _ = System.Threading.Volatile.Read(ref _seen); }")]
        [InlineData("private static volatile int _seen;\nprivate static void Helper() { _ = _seen; }")]
        // It calls a delegate.
        [InlineData("private static System.Action Then = static () => { };\nprivate static void Helper() { Then(); }")]
        // It writes a key, which can add an entry.
        [InlineData("private static readonly System.Collections.Generic.Dictionary<int, int> Map = new();\nprivate static void Helper() { Map[1] = 2; }")]
        public async Task ACheckAfterACallThatCanChangeALengthIsNotCalledUnnecessaryAsync(string helper) =>
            Assert.False(await ReportsAsync(Around(helper)).ConfigureAwait(true));

        // It only fills an array of its own.
        [Fact]
        public async Task ACheckAfterACallThatCanChangeNoLengthIsReportedAsync() =>
            Assert.True(await ReportsAsync(Around(
                "private static void Helper() { var own = new int[2]; for (var i = 0; i < own.Length; i++) { own[i] = i; } }")).ConfigureAwait(true));

        // True when a finding that calls a check unnecessary is on the line of the last check that returns.
        private static async Task<bool> ReportsAsync(string members)
        {
            var source = Wrap(members);
            var line = Array.FindLastIndex(source.Split('\n'), text => text.Contains(Check, StringComparison.Ordinal));
            Assert.True(line >= 0, Check);
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            return diagnostics.Any(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005" && d.Location.GetLineSpan().StartLinePosition.Line == line);
        }
    }
}
