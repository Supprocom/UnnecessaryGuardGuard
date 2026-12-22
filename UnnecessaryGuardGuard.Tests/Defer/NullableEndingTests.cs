using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Defer
{
    /// <summary>A null check UGG proves unnecessary names the way out of the CS86xx its removal would leave, and the way works.</summary>
    public sealed class NullableEndingTests
    {
        private const string Check = "        if (name == null) { return 0; }\n";

        private const string WayA = "Delete this check and declare 'name' without '?'.";

        private const string WayB = "Delete this check and write 'name!' where the compiler then warns, with '// UGG override: UGG4003' and a Why: that says why it can't be null.";

        private const string Private = "#nullable enable\ninternal static class C\n{\n    private static int M(string? name)\n    {\n"
            + Check + "        return name.Length;\n    }\n\n    internal static int Use() => M(\"a\");\n}\n";

        // The compiler sees the field as maybe null at the call; UGG sees that it never is.
        private const string FromMarkedField = "#nullable enable\ninternal static class C\n{\n    private static readonly string? Known = \"a\";\n\n"
            + "    private static int M(string? name)\n    {\n" + Check + "        return name.Length;\n    }\n\n    internal static int Use() => M(Known);\n}\n";

        private const string FromInterface = "#nullable enable\ninternal static class C\n{\n    private interface IRead\n    {\n        int M(string? name);\n    }\n\n"
            + "    private static readonly string? Known = \"a\";\n\n"
            + "    private sealed class Read : IRead\n    {\n    public int M(string? name)\n    {\n        name = Known;\n" + Check + "        return name.Length;\n    }\n    }\n\n"
            + "    internal static int Use() => new Read().M(\"a\");\n}\n";

        private const string Way = " where the compiler then warns, with '// UGG override: UGG4003' and a Why: that says why it can't be null.";

        private const string Head = "#nullable enable\ninternal static class C\n{\n";

        private const string Throw = "{ throw new System.InvalidOperationException(); }\n";

        private const string Forgiven = "// UGG override: UGG4003\n// Why: the test that stood here now stands where the value is made.\n";

        // A later guard covers the first and reads only what exists there.
        private const string Later = "if (name == null || loud) " + Throw;

        private const string Movable = Head + "private static int M(string? name, bool loud)\n{\nif (name == null) " + Throw + "var one = 1;\n" + Later
            + "return name.Length + one;\n}\ninternal static int Use(string? any, bool loud) => M(any, loud);\n}\n";

        private const string CoveredPart = Head + "private static int M(string? name)\n{\nif (name == null || string.IsNullOrEmpty(name)) " + Throw + "return name.Length;\n}\n"
            + "internal static int Use(string? any) => M(any);\n}\n";

        // The branch always leaves and is always taken, so the code after it is dead. It uses the name, so the compiler has a place to warn.
        private const string Unconditional = "throw new System.InvalidOperationException(name.Trim());\n";

        private const string Branch = "if (name != null) { " + Unconditional + "}\nreturn other;\n";

        private const string AlwaysTrue = "'name != null' is always true here: name is not null, has length 1. The code after it never runs. "
            + "Make the branch unconditional, delete the code after it and ";

        private const string AlwaysFromLiteral = Head + "private static int M(string? name, int other)\n{\n" + Branch + "}\ninternal static int Use(int other) => M(\"a\", other);\n}\n";

        private const string AlwaysFromMarkedField = Head + "private static readonly string? Known = \"a\";\n"
            + "private static int M(string? name, int other)\n{\n" + Branch + "}\ninternal static int Use(int other) => M(Known, other);\n}\n";

        // The default is a write of null, though no caller leaves the argument out.
        private const string WithNullDefault = Head + "private static int M(string? name = null)\n{\n" + Check + "return name.Length;\n}\ninternal static int Use() => M(\"a\");\n}\n";

        private const string Test = "if (name == null) " + Throw;

        private const string BothBranches = Head + "private static int M(string? name, bool c)\n{\nif (c)\n{\n" + Test + "return name.Length;\n}\nelse\n{\n" + Test
            + "return name.Length + name.Length;\n}\n}\ninternal static int Use(string? any, bool c) => M(any, c);\n}\n";

        // A do loop runs at least once, so a test moved before it runs no sooner than it does inside.
        private const string Loop = "var i = 0;\ndo\n{\n";

        private const string InLoop = Head + "private static int M(string? name, int count)\n{\nvar total = 0;\n" + Loop + Test + "total += name.Length;\ni++;\n} while (i < count);\nreturn total;\n}\n"
            + "internal static int Use(string? any, int count) => M(any, count);\n}\n";

        private const string Calls = "return First(name) + Second(name);\n";

        private const string Across = Head + "private static int First(string? s)\n{\nif (s == null) " + Throw + "return s.Length;\n}\n"
            + "private static int Second(string? s)\n{\nif (s == null) " + Throw + "return s.Length + s.Length;\n}\n"
            + "private static int Run(string? name)\n{\n" + Calls + "}\ninternal static int Use(string? any) => Run(any);\n}\n";

        private const string Made = "return new Widget(name);";

        private const string Bounded = "#nullable enable\nnamespace UnnecessaryGuardGuard { [System.AttributeUsage(System.AttributeTargets.All)] internal sealed class GuardBoundaryAttribute : System.Attribute { } }\n"
            + "internal static class C\n{\nprivate sealed class Widget\n{\nprivate Widget(string? name) { Name = name; }\npublic string? Name { get; }\n"
            + "[UnnecessaryGuardGuard.GuardBoundary]\npublic static Widget Make(string? name)\n{\n" + Made + "\n}\n}\n"
            + "private static int B(Widget w)\n{\nif (w.Name == null) " + Throw + "return w.Name.Length;\n}\ninternal static int Use(string? any) => B(Widget.Make(any));\n}\n";

        [Fact]
        public async Task AMovedGuardTakesItsWayOutAsync()
        {
            await AssertEndsAsync(Movable, "UGG1002", "Move that guard up to this point, delete this check and write 'name!'" + Way).ConfigureAwait(true);

            var followed = Replace(Replace(Movable, Later, string.Empty), "if (name == null) " + Throw, Later);
            await AssertCleanAsync(followed).ConfigureAwait(true);
        }

        [Fact]
        public async Task ACoveredPartTakesItsWayOutAsync()
        {
            await AssertEndsAsync(CoveredPart, "UGG1002", "Delete this check and write 'name!'" + Way).ConfigureAwait(true);
            await AssertCleanAsync(Replace(CoveredPart, "name == null || ", string.Empty)).ConfigureAwait(true);
        }

        [Fact]
        public async Task AnAlwaysTrueBranchDeclaresWithoutTheMarkAsync()
        {
            await AssertEndsAsync(AlwaysFromLiteral, "UGG1005", AlwaysTrue + "declare 'name' without '?'.").ConfigureAwait(true);

            var followed = Replace(Replace(AlwaysFromLiteral, Branch, Unconditional), "string? name", "string name");
            await AssertCleanAsync(followed).ConfigureAwait(true);
        }

        [Fact]
        public async Task AnAlwaysTrueBranchTakesTheOverriddenForgivenessAsync()
        {
            await AssertEndsAsync(AlwaysFromMarkedField, "UGG1005", AlwaysTrue + "write 'name!'" + Way).ConfigureAwait(true);

            var followed = Replace(AlwaysFromMarkedField, Branch, Forgiven + Replace(Unconditional, "name.Trim()", "name!.Trim()"));
            await AssertCleanAsync(followed).ConfigureAwait(true);
        }

        // Moved up, the later guard would throw before the count; where it stands, it throws after it.
        [Fact]
        public async Task AGuardIsNotMovedPastASideEffectAsync()
        {
            var source = Replace(Replace(Movable, "var one = 1;\n", "_calls++;\nvar one = 1;\n"), "private static int M(", "private static int _calls;\nprivate static int M(");
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.DoesNotContain(found, d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }

        [Fact]
        public async Task ANullDefaultIsAWriteAsync()
        {
            await AssertEndsAsync(WithNullDefault, "UGG1001", "Delete this check and write 'name!'" + Way).ConfigureAwait(true);
            await AssertCleanAsync(Replace(Replace(WithNullDefault, Check, string.Empty), "return name.Length;\n", Forgiven + "return name!.Length;\n")).ConfigureAwait(true);
        }

        [Fact]
        public async Task OneTestForBothBranchesLeavesNoWarningAsync()
        {
            await AssertEndsAsync(BothBranches, "UGG2002", "does the work of all.").ConfigureAwait(true);
            await AssertCleanAsync(Replace(Replace(BothBranches, Test, string.Empty), "if (c)\n", Test + "if (c)\n")).ConfigureAwait(true);
        }

        [Fact]
        public async Task ATestMovedBeforeItsLoopLeavesNoWarningAsync()
        {
            await AssertEndsAsync(InLoop, "UGG2001", "Move it before the loop at line 8.").ConfigureAwait(true);
            await AssertCleanAsync(Replace(Replace(InLoop, Test, string.Empty), Loop, Test + Loop)).ConfigureAwait(true);
        }

        [Fact]
        public async Task ATestMovedToTheCallerDeclaresWithoutTheMarkAsync()
        {
            await AssertEndsAsync(Across, "UGG2002", "The one test belongs in the caller, before the calls, and 's' is declared without '?'.").ConfigureAwait(true);

            var followed = Replace(Replace(Replace(Across, "if (s == null) " + Throw, string.Empty), "string? s", "string s"), Calls, Test + Calls);
            await AssertCleanAsync(followed).ConfigureAwait(true);
        }

        [Fact]
        public async Task ATestMovedToTheCallerTakesTheOverriddenForgivenessAsync()
        {
            var source = Replace(Across, "string? s", "string? s = null");
            await AssertEndsAsync(source, "UGG2002", "The one test belongs in the caller, before the calls, and 's!' is written" + Way).ConfigureAwait(true);

            var followed = Replace(Replace(source, "if (s == null) " + Throw, string.Empty), Calls, Test + Calls);
            followed = Replace(followed, "return s.Length;\n", Forgiven + "return s!.Length;\n");
            followed = Replace(followed, "return s.Length + s.Length;\n", Forgiven + "return s!.Length + s.Length;\n");
            await AssertCleanAsync(followed).ConfigureAwait(true);
        }

        [Fact]
        public async Task ABoundMovedIntoItsBoundaryTakesTheOverriddenForgivenessAsync()
        {
            var all = await AnalyzerHarness.RunAsync(Bounded).ConfigureAwait(true);
            var message = Assert.Single(all, d => string.Equals(d.Id, "UGG2003", StringComparison.Ordinal)).GetMessage(CultureInfo.InvariantCulture);
            Assert.Contains("The bound belongs there, and 'w.Name!' is written" + Way, message, StringComparison.Ordinal);

            var followed = Replace(Replace(Bounded, "if (w.Name == null) " + Throw, string.Empty), "return w.Name.Length;\n", Forgiven + "return w.Name!.Length;\n");
            await AssertCleanAsync(Replace(followed, Made, Test + Made)).ConfigureAwait(true);
        }

        [Fact]
        public async Task ZzProbeAsync()
        {
            var rows = new (string Name, string Source)[] {
("mv0", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, bool loud)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\nvar one = name.Length;\nif (name == null || loud) { throw new System.InvalidOperationException(); }\nreturn name.Length + one;\n}\ninternal static int Use(string? any, bool loud) => M(any, loud);\n}\n"),
("mv1", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, bool loud)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\nvar one = loud;\nif (name == null || loud) { throw new System.InvalidOperationException(); }\nreturn one ? name.Length : 0;\n}\ninternal static int Use(string? any, bool loud) => M(any, loud);\n}\n"),
("mv2", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, bool loud)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\nvar one = 1;\nif (name == null || loud) { throw new System.InvalidOperationException(); }\nreturn name.Length + one;\n}\ninternal static int Use(string? any, bool loud) => M(any, loud);\n}\n"),
("mv3", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, bool loud)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\nif (name == null || loud) { throw new System.InvalidOperationException(); }\nreturn name.Length;\n}\ninternal static int Use(string? any, bool loud) => M(any, loud);\n}\n"),
("mv4", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, bool loud)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\nvar one = name.Length;\nif (name == null || one > 3) { throw new System.InvalidOperationException(); }\nreturn name.Length;\n}\ninternal static int Use(string? any, bool loud) => M(any, loud);\n}\n"),
("mv5", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, int x)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\nvar t = x + 1;\nif (name == null || x > 10) { throw new System.InvalidOperationException(); }\nreturn name.Length + t;\n}\ninternal static int Use(string? any, int x) => M(any, x);\n}\n"),
("cp0", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name == null || name is not { Length: > 0 }) { return 0; }\nreturn name.Length;\n}\ninternal static int Use(string? any) => M(any);\n}\n"),
("cp1", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name == null || string.IsNullOrEmpty(name)) { return 0; }\nreturn name.Length;\n}\ninternal static int Use(string? any) => M(any);\n}\n"),
("cp2", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (string.IsNullOrEmpty(name) || name == null) { return 0; }\nreturn name.Length;\n}\ninternal static int Use(string? any) => M(any);\n}\n"),
("cp3", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name == null || !(name?.Length > 0)) { return 0; }\nreturn name.Length;\n}\ninternal static int Use(string? any) => M(any);\n}\n"),
("cp4", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name == null || name?.Length != 5) { return 0; }\nreturn name.Length;\n}\ninternal static int Use(string? any) => M(any);\n}\n"),
("cp5", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name is null || name is not \"abc\") { return 0; }\nreturn name.Length;\n}\ninternal static int Use(string? any) => M(any);\n}\n"),
("cp6", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name == null || name != \"abc\") { return 0; }\nreturn name.Length;\n}\ninternal static int Use(string? any) => M(any);\n}\n"),
("cp7", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name == null || !(name is { })) { return 0; }\nreturn name.Length;\n}\ninternal static int Use(string? any) => M(any);\n}\n"),
("ala", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name != null) { return name.Length; }\nreturn 0;\n}\ninternal static int Use() => M(\"a\");\n}\n"),
("alKa", "#nullable enable\ninternal static class C\n{\nprivate static readonly string? Known = \"a\";\nprivate static int M(string? name)\n{\nif (name != null) { return name.Length; }\nreturn 0;\n}\ninternal static int Use() => M(Known);\n}\n"),
("alb", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name != null) { return 1; }\nreturn 0;\n}\ninternal static int Use() => M(\"a\");\n}\n"),
("alKb", "#nullable enable\ninternal static class C\n{\nprivate static readonly string? Known = \"a\";\nprivate static int M(string? name)\n{\nif (name != null) { return 1; }\nreturn 0;\n}\ninternal static int Use() => M(Known);\n}\n"),
("alc", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name != null) { return name.Length; }\nthrow new System.InvalidOperationException();\n}\ninternal static int Use() => M(\"a\");\n}\n"),
("alKc", "#nullable enable\ninternal static class C\n{\nprivate static readonly string? Known = \"a\";\nprivate static int M(string? name)\n{\nif (name != null) { return name.Length; }\nthrow new System.InvalidOperationException();\n}\ninternal static int Use() => M(Known);\n}\n"),
("ald", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name is not null) { return 1; }\nreturn 0;\n}\ninternal static int Use() => M(\"a\");\n}\n"),
("alKd", "#nullable enable\ninternal static class C\n{\nprivate static readonly string? Known = \"a\";\nprivate static int M(string? name)\n{\nif (name is not null) { return 1; }\nreturn 0;\n}\ninternal static int Use() => M(Known);\n}\n"),
("ale", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nif (name != null) return 1;\nSystem.Console.WriteLine();\nreturn 0;\n}\ninternal static int Use() => M(\"a\");\n}\n"),
("alKe", "#nullable enable\ninternal static class C\n{\nprivate static readonly string? Known = \"a\";\nprivate static int M(string? name)\n{\nif (name != null) return 1;\nSystem.Console.WriteLine();\nreturn 0;\n}\ninternal static int Use() => M(Known);\n}\n"),
("alf", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name)\n{\nvar n = 0;\nif (name != null) { return n; }\nn++;\nreturn n;\n}\ninternal static int Use() => M(\"a\");\n}\n"),
("alKf", "#nullable enable\ninternal static class C\n{\nprivate static readonly string? Known = \"a\";\nprivate static int M(string? name)\n{\nvar n = 0;\nif (name != null) { return n; }\nn++;\nreturn n;\n}\ninternal static int Use() => M(Known);\n}\n"),
("lp0", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, int count)\n{\nvar total = 0;\nfor (var i = 0; i < count; i++)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\ntotal += name.Length;\n}\nreturn total;\n}\ninternal static int Use(string? any, int count) => M(any, count);\n}\n"),
("lp1", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, int count)\n{\nvar total = 0;\nfor (var i = 0; i < 4; i++)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\ntotal += name.Length;\n}\nreturn total;\n}\ninternal static int Use(string? any, int count) => M(any, count);\n}\n"),
("lp2", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, int count)\n{\nvar total = 0;\nfor (var i = 0; i < count; i++)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\ntotal += i;\n}\nreturn total;\n}\ninternal static int Use(string? any, int count) => M(any, count);\n}\n"),
("lp3", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, int count)\n{\nvar total = 0;\nfor (var i = 0; i < count; i++)\n{\nfor (var j = 0; j < 4; j++)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\ntotal += name.Length;\n}\n}\nreturn total;\n}\ninternal static int Use(string? any, int count) => M(any, count);\n}\n"),
("lp4", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, int count)\n{\nvar total = 0;\nvar i = 0;\ndo\n{\nif (name == null) { throw new System.InvalidOperationException(); }\ntotal += name.Length;\ni++;\n} while (i < count);\nreturn total;\n}\ninternal static int Use(string? any, int count) => M(any, count);\n}\n"),
("lp5", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, int count)\n{\nvar total = 0;\nfor (var i = 0; i < 4; i++)\n{\nif (name == null) { throw new System.InvalidOperationException(); }\ntotal += i;\n}\ntotal += name.Length;\nreturn total;\n}\ninternal static int Use(string? any, int count) => M(any, count);\n}\n"),
("lp6", "#nullable enable\ninternal static class C\n{\nprivate static int M(string? name, int count)\n{\nvar total = 0;\nforeach (var x in new[] { 1, 2 })\n{\nif (name == null) { throw new System.InvalidOperationException(); }\ntotal += x;\n}\nreturn total;\n}\ninternal static int Use(string? any, int count) => M(any, count);\n}\n"),
("if0", "#nullable enable\ninternal static class C\n{\nprivate interface IRead\n{\nint M(string? name);\n}\nprivate static readonly string? Known = \"a\";\nprivate sealed class Read : IRead\n{\npublic int M(string? name)\n{\nif (name == null) { return 0; }\nreturn name.Length;\n}\n}\ninternal static int Use() => new Read().M(\"a\");\n}\n"),
("if1", "#nullable enable\ninternal static class C\n{\nprivate interface IRead\n{\nint M(string? name);\n}\nprivate static readonly string? Known = \"a\";\nprivate sealed class Read : IRead\n{\npublic int M(string? name)\n{\nname = Known;\nif (name == null) { return 0; }\nreturn name.Length;\n}\n}\ninternal static int Use() => new Read().M(\"a\");\n}\n"),
("if2", "#nullable enable\ninternal static class C\n{\nprivate interface IRead\n{\nint M(string? name);\n}\nprivate static readonly string? Known = \"a\";\nprivate sealed class Read : IRead\n{\npublic int M(string? name)\n{\nname = \"a\";\nif (name == null) { return 0; }\nreturn name.Length;\n}\n}\ninternal static int Use() => new Read().M(\"a\");\n}\n"),
("if3", "#nullable enable\ninternal static class C\n{\nprivate interface IRead\n{\nint M(string? name);\n}\nprivate static readonly string? Known = \"a\";\nprivate sealed class Read : IRead\n{\npublic int M(string? name)\n{\nif (name == null) { name = Known; }\nif (name == null) { return 0; }\nreturn name.Length;\n}\n}\ninternal static int Use() => new Read().M(\"a\");\n}\n"),
("if4", "#nullable enable\ninternal static class C\n{\nprivate interface IRead\n{\nint M(string? name);\n}\nprivate static readonly string? Known = \"a\";\nprivate sealed class Read : IRead\n{\npublic int M(string? name)\n{\nif (name == null) { return 0; }\nreturn name.Length;\n}\n}\ninternal static int Use() => ((IRead)new Read()).M(\"a\");\n}\n"),
("if5", "#nullable enable\ninternal static class C\n{\nprivate abstract class Base\n{\npublic abstract int M(string? name);\n}\nprivate static readonly string? Known = \"a\";\nprivate sealed class Read : Base\n{\npublic override int M(string? name)\n{\nname = Known;\nif (name == null) { return 0; }\nreturn name.Length;\n}\n}\ninternal static int Use() => new Read().M(\"a\");\n}\n")
            };
            var text = new System.Text.StringBuilder();
            foreach (var (name, source) in rows)
            {
                var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
                var compiler = string.Join(",", compilation.GetDiagnostics(TestContext.Current.CancellationToken).Where(d => d.Id.StartsWith("CS86", StringComparison.Ordinal) || d.Severity == DiagnosticSeverity.Error).Select(d => d.Id));
                text.Append("== ").Append(name).Append(' ').Append(compiler).Append('\n');
                foreach (var d in (await AnalyzerHarness.RunAsync(source).ConfigureAwait(true)).Where(d => d.Id != "UGG0001"))
                {
                    text.Append(d.Id).Append(' ').Append(d.Severity.ToString()).Append(' ').Append(d.Location.GetLineSpan().StartLinePosition.Line + 1).Append(' ').Append(d.GetMessage(CultureInfo.InvariantCulture)).Append('\n');
                }
            }

            await System.IO.File.WriteAllTextAsync("/home/claude/data/unnecessaryguardguard/b4-d24/probe-null.txt", text.ToString(), TestContext.Current.CancellationToken).ConfigureAwait(true);
        }

        private static string Replace(string source, string old, string with)
        {
            Assert.Contains(old, source, StringComparison.Ordinal);
            return source.Replace(old, with, StringComparison.Ordinal);
        }

        private static async Task AssertEndsAsync(string source, string id, string ending)
        {
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            var messages = found.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal)).Select(d => d.GetMessage(CultureInfo.InvariantCulture)).ToList();
            Assert.NotEmpty(messages);
            Assert.All(messages, message => Assert.EndsWith(ending, message, StringComparison.Ordinal));
        }

        private static async Task<string> MessageAsync(string source)
        {
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            var finding = Assert.Single(found, d => d.Id.StartsWith("UGG1", StringComparison.Ordinal));
            return finding.GetMessage(CultureInfo.InvariantCulture);
        }

        private static async Task AssertCleanAsync(string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            Assert.DoesNotContain(compilation.GetDiagnostics(TestContext.Current.CancellationToken), d => d.Id.StartsWith("CS86", StringComparison.Ordinal) || d.Severity == DiagnosticSeverity.Error);
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            Assert.DoesNotContain(found, d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal));
        }

        [Fact]
        public async Task EveryWriteNonNullDeclareWithoutTheMarkAsync()
        {
            Assert.EndsWith(WayA, await MessageAsync(Private).ConfigureAwait(true), StringComparison.Ordinal);

            await AssertCleanAsync(Private.Replace(Check, string.Empty, StringComparison.Ordinal).Replace("string? name", "string name", StringComparison.Ordinal)).ConfigureAwait(true);
        }

        [Fact]
        public async Task AMaybeNullWriteTakesTheOverriddenForgivenessAsync()
        {
            Assert.EndsWith(WayB, await MessageAsync(FromMarkedField).ConfigureAwait(true), StringComparison.Ordinal);

            var followed = FromMarkedField.Replace(Check, string.Empty, StringComparison.Ordinal).Replace(
                "        return name.Length;\n",
                "        // UGG override: UGG4003\n        // Why: the one caller passes a field that holds \"a\".\n        return name!.Length;\n",
                StringComparison.Ordinal);
            await AssertCleanAsync(followed).ConfigureAwait(true);
        }

        [Fact]
        public async Task ASignatureAnInterfaceGivesTakesTheOverriddenForgivenessAsync()
        {
            Assert.EndsWith(WayB, await MessageAsync(FromInterface).ConfigureAwait(true), StringComparison.Ordinal);

            var followed = FromInterface.Replace(Check, string.Empty, StringComparison.Ordinal).Replace(
                "        return name.Length;\n",
                "        // UGG override: UGG4003\n        // Why: the one caller passes a literal.\n        return name!.Length;\n",
                StringComparison.Ordinal);
            await AssertCleanAsync(followed).ConfigureAwait(true);
        }
    }
}
