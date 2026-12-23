using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Messages
{
    public sealed class ApprovedMessageTests
    {
        private static async Task<string> ReportedAsync(string id, string source)
        {
            var found = await AnalyzerHarness.RunAsync(source).ConfigureAwait(false);
            return string.Join("\n", found.Where(d => string.Equals(d.Id, id, StringComparison.Ordinal)).OrderBy(d => d.Location.SourceSpan.Start).Select(d => d.Severity + " " + d.GetMessage(CultureInfo.InvariantCulture)));
        }

        private static async Task PinAsync(string id, string source, string expected)
        {
            var actual = await ReportedAsync(id, source).ConfigureAwait(false);
            if (string.Equals(expected, "?", StringComparison.Ordinal)) { Assert.Fail("ACTUAL<<" + actual + ">>"); }
            Assert.Equal(expected, actual);
        }

        [Fact]
        public Task TypeLimitInt() => PinAsync("UGG1001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(int[] values)\n{\n    if (values.Length > int.MaxValue)\n    {\n        throw new ArgumentException(\"too long\");\n    }\n}\n}\n", "Warning 'values.Length > int.MaxValue' is never true here: values.Length is an int, and int.MaxValue is the largest int.");

        [Fact]
        public Task TypeLimitLong() => PinAsync("UGG1001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(long value)\n{\n    if (value < long.MinValue)\n    {\n        throw new ArgumentException(\"too small\");\n    }\n}\n}\n", "Warning 'value < long.MinValue' is never true here: value is a long, and long.MinValue is the smallest long.");

        [Fact]
        public Task NeverTrueFact() => PinAsync("UGG1001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(int[] values)\n{\n    if (values.Length < 0)\n    {\n        throw new ArgumentException(\"negative\");\n    }\n}\n}\n", "Warning 'values.Length < 0' is never true here: values.Length is at least 0. Delete this check.");

        [Fact]
        public Task NeverTrueArms() => PinAsync("UGG1001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static int M(int op)\n{\n    switch (op)\n    {\n        case 2:\n        case 3:\n            if (op > 10) throw new ArgumentException(\"big\");\n            return 1;\n        case 4:\n            if (op > 10) throw new ArgumentException(\"big\");\n            return 2;\n        default:\n            return 0;\n    }\n}\n}\n", "Warning 'op > 10' is never true here: op is between 2 and 3. Delete this check.\nWarning 'op > 10' is never true here: op is 4. Delete this check.");

        [Fact]
        public Task CoveredByGuard() => PinAsync("UGG1002", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(int x)\n{\n    if (x < 0)\n    {\n        throw new ArgumentOutOfRangeException(nameof(x));\n    }\n\n    int t = x + 1;\n    if (x < 0 || x > 10)\n    {\n        throw new ArgumentOutOfRangeException(nameof(x));\n    }\n}\n}\n", "Warning 'x < 0' is covered by the guard 'x < 0 || x > 10' at line 19, which reads only values that exist here. Move that guard up to this point and delete this check.");

        [Fact]
        public Task CoveredByParts() => PinAsync("UGG1002", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(int x)\n{\n    if (x < 0 || x < 5)\n    {\n        throw new ArgumentOutOfRangeException(nameof(x));\n    }\n}\n}\n", "Warning 'x < 0' is covered by 'x < 5': when it is true, that one is true too (the other conditions leave no value for which only this part is true). Delete this check.");

        [Fact]
        public Task LoopInvariant() => PinAsync("UGG2001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(int n)\n{\n    for (int i = 0; i < n; i++)\n    {\n        for (int j = 0; j < 4; j++)\n        {\n            if (i < 0) throw new InvalidOperationException();\n        }\n    }\n}\n}\n", "Warning 'i < 0' gives the same answer on every pass: it reads only i, and the loop never writes it. Move it before the loop at line 15.");

        [Fact]
        public Task ReplaceCoalesce() => PinAsync("UGG3103", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static decimal M(decimal? rate)\n{\n    return rate ?? 0m;\n}\n}\n", "Warning [silent narrowing] When this check fails, the constant 0m takes the tested value's place and nothing records it. Make the failure visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if this branch really can't do any of these, explain it with '// UGG override: UGG3103' and Why:.");

        [Fact]
        public Task ReplaceCoalesceStaticProperty() => PinAsync("UGG3103", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\nprivate static decimal DefaultFee { get; } = 0.0026m;\n\npublic static decimal M(decimal? rate)\n{\n    return rate ?? DefaultFee;\n}\n}\n", "Warning [silent narrowing] When this check fails, 'DefaultFee' takes the tested value's place and nothing records it. Make the failure visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if this branch really can't do any of these, explain it with '// UGG override: UGG3103' and Why:.");

        [Fact]
        public Task ReplaceCoalesceEmpty() => PinAsync("UGG3103", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static int[] M(int[]? values)\n{\n    return values ?? Array.Empty<int>();\n}\n}\n", "Warning [silent narrowing] When this check fails, an empty collection takes the tested value's place and nothing records it. Make the failure visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if this branch really can't do any of these, explain it with '// UGG override: UGG3103' and Why:.");

        [Fact]
        public Task ReplaceIfInfo() => PinAsync("UGG3103", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static int M(int i)\n{\n    if (i < 0) return 0;\n    return i;\n}\n}\n", "Info [silent narrowing] Nothing records this check, but UGG can't show that anything is lost: it may be M's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3103' with Why:.");

        [Fact]
        public Task ReplaceSwitchInfo() => PinAsync("UGG3103", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic enum Venue { Binance, Kraken, Coinbase }\n\npublic static class C\n{\npublic static decimal M(Venue venue) => venue switch\n{\n    Venue.Binance => 0.0010m,\n    Venue.Kraken => 0.0026m,\n    _ => 0m,\n};\n}\n", "Info [silent narrowing] Nothing records this branch, but UGG can't show that anything is lost: it may be M's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3103' with Why:.");

        [Fact]
        public Task ReplaceSwitchWarning() => PinAsync("UGG3103", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static decimal M(string venue) => venue switch\n{\n    \"binance\" => 0.0010m,\n    \"kraken\" => 0.0026m,\n    _ => 0m,\n};\n}\n", "Warning [silent narrowing] Every value this switch doesn't list gets the constant 0m and nothing records it. If the listed cases are all that can arrive, list the rest by name and make the default throw UnreachableException. Otherwise make it visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if it really can't, explain it with '// UGG override: UGG3103' and Why:.");

        [Fact]
        public Task SkipOwnConstants() => PinAsync("UGG3105", "using System.Collections.Generic;\n\npublic static class Runs\n{\n    public static int RunAll(int? only, List<int> results)\n    {\n        int[] sizes = [16, 64, 1024];\n        int count = 0;\n        foreach (int size in sizes)\n        {\n            if (only is not null && only.Value != size)\n                continue;\n            results.Add(size * 2);\n            count++;\n        }\n\n        return count;\n    }\n}\n", "Warning [silent narrowing] When this check fails, the input is passed over and nothing records it. Make it visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if this branch really can't do any of these, explain it with '// UGG override: UGG3105' and Why:.");

        // The owner's text for a one-sided clamp (Telegram 2026-12-21T08:41:45Z, option 1; Overwatch ruling-2026-12-21-clamp1.md): "A value above <limit> is clamped and nothing records it." for Math.Min.
        [Fact]
        public Task ClampMinOneSidedWarning() => PinAsync("UGG3104", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic sealed class Settings\n{\n    public int Capacity { get; init; }\n}\n\npublic static class C\n{\npublic static int M(Settings s) => Math.Min(s.Capacity, 6);\n}\n", "Warning [silent narrowing] A value above 6 is clamped and nothing records it. Read the limit from configuration, or make the clamp visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if it really can't, explain it with '// UGG override: UGG3104' and Why:.");

        // ... and "A value below <limit> is clamped and nothing records it." for Math.Max.
        [Fact]
        public Task ClampMaxOneSidedWarning() => PinAsync("UGG3104", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic sealed class Settings\n{\n    public int Capacity { get; init; }\n}\n\npublic static class C\n{\npublic static int M(Settings s) => Math.Max(1, s.Capacity);\n}\n", "Warning [silent narrowing] A value below 1 is clamped and nothing records it. Read the limit from configuration, or make the clamp visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if it really can't, explain it with '// UGG override: UGG3104' and Why:.");

        // A class the code declares itself as System.Math is not System.Math: its Min is no clamp of the library, so UGG says nothing about it, in particular no one-sided text (members are resolved by symbol, never by name).
        [Fact]
        public Task ClampOfAUserDeclaredMathLookalikeIsNoFinding() => PinAsync("UGG3104", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\nnamespace System\n{\n    public static class Math\n    {\n        public static int Min(int a, int b) => a < b ? a : b;\n    }\n}\n\npublic sealed class Settings\n{\n    public int Capacity { get; init; }\n}\n\npublic static class C\n{\npublic static int M(Settings s) => Math.Min(s.Capacity, 6);\n}\n", "");

        // The range of a two-sided Min/Max clamp is read for System.Math by symbol (FactCalls.IsMathMember).
        [Fact]
        public Task ClampRangeOfTwoSidedMinMax() => PinAsync("UGG3104", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic sealed class Settings\n{\n    public int Capacity { get; init; }\n}\n\npublic static class C\n{\npublic static int M(Settings s) => Math.Min(Math.Max(s.Capacity, 0), 100);\n}\n", "Warning [silent narrowing] A value outside 0 to 100 is clamped and nothing records it. Read the limit from configuration, or make the clamp visible: throw; or log it; or count it or store the reason, and print, log or throw on that. Only if it really can't, explain it with '// UGG override: UGG3104' and Why:.\nInfo [silent narrowing] Nothing records this check, but UGG can't show that anything is lost: it may be M's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3104' with Why:.");

        // A class the code declares itself as System.Math is not System.Math: its Min and Max give no clamp range (twin of ClampRangeOfTwoSidedMinMax).
        [Fact]
        public Task ClampRangeOfAUserDeclaredMathLookalikeIsNoRange() => PinAsync("UGG3104", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\nnamespace System\n{\n    public static class Math\n    {\n        public static int Min(int a, int b) => a < b ? a : b;\n        public static int Max(int a, int b) => a > b ? a : b;\n    }\n}\n\npublic sealed class Settings\n{\n    public int Capacity { get; init; }\n}\n\npublic static class C\n{\npublic static int M(Settings s) => Math.Min(Math.Max(s.Capacity, 0), 100);\n}\n", "");

        [Fact]
        public Task ClampInfo() => PinAsync("UGG3104", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static int M(int x) => Math.Clamp(x, 0, 100);\n}\n", "Info [silent narrowing] Nothing records this check, but UGG can't show that anything is lost: it may be M's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3104' with Why:.");

        // A catch that only leaves (here an empty one) completes with no record: the traceless-narrowing Warning (Overwatch swallow ruling, 21 Dec; CC-0940, recorded verdict RIGHT).
        [Fact]
        public Task SwallowBareCatchWarning() => PinAsync("UGG3106", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M()\n{\n    try\n    {\n        Environment.GetEnvironmentVariable(\"A\");\n    }\n    catch (Exception)\n    {\n    }\n}\n}\n", "Warning [silent narrowing] This catch ends normally and nothing records the exception. Rethrow it; or log it; or count it or store it, and print, log or throw on that. Only if this catch really can't do any of these, explain it with '// UGG override: UGG3106' and Why:.");

        // A catch that assigns a fallback is Info while nothing shows the overflow reachable (CC-0923/0930, recorded verdict INFO): the operand is a field whose writers the code does not show.
        [Fact]
        public Task SwallowInfo() => PinAsync("UGG3106", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\nprivate static int Cap;\n\npublic static int M(int b)\n{\n    int v;\n    try\n    {\n        v = checked(Cap * 2);\n    }\n    catch (OverflowException)\n    {\n        v = b;\n    }\n    return v;\n}\n}\n", "Info [silent narrowing] Nothing records this catch, but UGG can't show that anything is lost: it may be M's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3106' with Why:.");

        [Fact]
        public Task DropInfo() => PinAsync("UGG3002", "using System.Collections.Generic;\n\npublic sealed class Row { public bool IsPadding { get; init; } }\n\npublic static class C\n{\n    public static void A(List<Row> rows)\n    {\n        foreach (var row in rows)\n        {\n            if (row.IsPadding) continue;\n        }\n    }\n}\n", "Info [silent narrowing] Nothing records this loop exit, but UGG can't show that anything is lost: it may be A's own answer, as this shape often is. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3002' with Why:.");

        [Fact]
        public Task InfoCountToUnresolvedCall() => PinAsync("UGG3105", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic interface IReport { void Record(int n); }\n\npublic static class C\n{\n    private static int _skipped;\n\n    public static void M(List<string> rows, IReport report)\n    {\n        foreach (var row in rows)\n        {\n            if (row.Length == 0)\n            {\n                _skipped++;\n                continue;\n            }\n        }\n\n        report.Record(_skipped);\n    }\n}\n", "Info [silent narrowing] UGG can't tell whether this check leaves a record, because the count is passed to IReport.Record, which UGG can't see into. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3105' with Why:.");

        [Fact]
        public Task InfoCountPastHopCap() => PinAsync("UGG3105", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\n    private static int _skipped;\n\n    public static void M(List<string> rows)\n    {\n        foreach (var row in rows)\n        {\n            if (row.Length == 0)\n            {\n                _skipped++;\n                continue;\n            }\n        }\n\n        F0(_skipped);\n    }\n\n    public static void F0(int n) { F1(n); }\n    public static void F1(int n) { F2(n); }\n    public static void F2(int n) { F3(n); }\n    public static void F3(int n) { F4(n); }\n    public static void F4(int n) { F5(n); }\n    public static void F5(int n) { F6(n); }\n    public static void F6(int n) { F7(n); }\n    public static void F7(int n) { F8(n); }\n    public static void F8(int n) { F9(n); }\n    public static void F9(int n) { F10(n); }\n    public static void F10(int n) { F11(n); }\n    public static void F11(int n) { Console.WriteLine(n); }\n}\n", "Info [silent narrowing] UGG can't tell whether this check leaves a record, because the count passes through more than 8 calls. Consider whether it throws, logs, or counts or stores the reason and prints, logs or throws on that. If it really can't, consider '// UGG override: UGG3105' with Why:.");

        [Fact]
        public Task OverrideMissingLine() => PinAsync("UGG3003", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(List<string> rows)\n{\n    foreach (var row in rows)\n    {\n        // UGG override: UGG3105\n        // some other line\n                if (row.Length == 0) continue;\n    }\n}\n}\n", "Warning The override for UGG3105 lacks the line(s): Why:. Add them to the comment.");

        [Fact]
        public Task OverrideUnknownId() => PinAsync("UGG3004", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(List<string> rows)\n{\n    foreach (var row in rows)\n    {\n        // UGG override: UGG0777\n        // Why: x\n        if (row.Length == 0) continue;\n    }\n}\n}\n", "Warning The override names an unknown ID ('UGG0777'). Correct the ID in the comment, or delete the comment.");

        [Fact]
        public Task OverrideNotOverridable() => PinAsync("UGG3004", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(List<string> rows)\n{\n    // UGG override: UGG3003\n    // Why: x\n    var n = rows.Count;\n}\n}\n", "Warning The override names UGG3003, an ID that can't be overridden. Delete that ID from the comment.");

        [Fact]
        public Task OverrideNoFinding() => PinAsync("UGG3004", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(int[] rows)\n{\n    // UGG override: UGG3105\n    // Why: a\n    var n = rows.Length;\n}\n}\n", "Warning The override names UGG3105, but no UGG3105 is reported at this statement. Delete the override. If the code now leaves a trace or the guard is gone, the override is no longer needed.");

        [Fact]
        public Task DynamicDispatch() => PinAsync("UGG4001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static void M(dynamic handler, int item)\n{\n    handler.Process(item);\n}\n}\n", "Warning 'dynamic' is untyped: every use is looked up at run time. Use a typed call, a generic constraint or an interface, and drop the run-time lookup.\nWarning 'handler.Process(item)' is bound at run time. Use a typed call, a generic constraint or an interface, and drop the run-time lookup.");

        [Fact]
        public Task UntypedRead() => PinAsync("UGG4002", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static int M(System.Text.Json.Nodes.JsonNode json)\n{\n    var id = (int)json[\"id\"]!;\n    return id;\n}\n}\n", "Warning This reads an untyped value without checking it. Check it where it is read, with a pattern or a Try* method, and on a mismatch throw or log it. Or move the read into a boundary. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.");

        [Fact]
        public Task NullForgiving() => PinAsync("UGG4003", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static int M(string? s)\n{\n    return s!.Length;\n}\n}\n", "Warning `!` switches off the null check here, so a null would travel on before anything fails. Say why it can't be null and fail loudly if it ever is: `x ?? throw new UnreachableException(\"<why it can't be null>\")`, or throw an exception with the reason. Only if that is really impossible here, explain it with '// UGG override: UGG4003' and Why:.");

        [Fact]
        public Task NullableDirective() => PinAsync("UGG4003", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\n#nullable disable\npublic static int M(string s) => s.Length;\n#nullable restore\n}\n", "Warning '#nullable disable' switches nullable checking off. Remove the directive and fix the code so the compiler's checks hold.");

        [Fact]
        public Task Dereference() => PinAsync("UGG5001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static int M(string? s)\n{\n    return s.Length;\n}\n}\n", "Warning 's' may be null here, and this dereferences it. Make the value non-null where it comes from.");

        [Fact]
        public Task NullWrite() => PinAsync("UGG5002", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static string M(string? s)\n{\n    string t = s;\n    return t;\n}\n}\n", "Warning 's' may be null, and it is written into a non-null declaration. Make the value non-null where it comes from, or declare the target nullable.\nWarning 't' may be null, and it is written into a non-null declaration. Make the value non-null where it comes from, or declare the target nullable.");

        [Fact]
        public Task ConstructorUnset() => PinAsync("UGG5003", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic sealed class Holder\n{\n    private string _name;\n\n    public Holder() { }\n}\n", "Warning The constructor can exit with '_name' unset. Assign each on every path, give it an initializer, or mark it 'required'.");

        [Fact]
        public Task LiteralTake() => PinAsync("UGG7001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static IEnumerable<int> M(IEnumerable<int> seq) => seq.Take(50);\n}\n", "Warning This Take bound is the literal 50, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.");

        [Fact]
        public Task LiteralSwitchLabel() => PinAsync("UGG7001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static string M(int kind)\n{\n    switch (kind)\n    {\n        case 7:\n            return \"seven\";\n        default:\n            return \"other\";\n    }\n}\n}\n", "Warning This switch label is the literal 7. Name it (a const or an enum member) if it identifies a kind or a state; if it is a limit, take it from configuration, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.");

        [Fact]
        public Task LiteralEquality() => PinAsync("UGG7001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static bool M(int kind) => kind == 7;\n}\n", "Warning This comparison is with the literal 7. Name it (a const or an enum member) if it identifies a kind or a state; if it is a limit, take it from configuration, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.");

        [Fact]
        public Task LiteralOrdering() => PinAsync("UGG7001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static bool M(int kind) => kind > 7;\n}\n", "Warning This comparison bound is the literal 7, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.");

        [Fact]
        public Task ParameterDefault() => PinAsync("UGG7002", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static IEnumerable<int> M(IEnumerable<int> seq, int count = 25) => seq.Take(count);\n}\n", "Warning The default value of 'count' is used as a Take bound. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7002' and Why:.");

        [Fact]
        public Task LiteralToBoundParameter() => PinAsync("UGG7001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\nprivate static IEnumerable<int> Run(IEnumerable<int> seq, int count) => seq.Take(count);\n\npublic static IEnumerable<int> M(IEnumerable<int> seq) => Run(seq, 30);\n}\n", "Warning This literal 30 is passed to a parameter that is a Take bound, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.");

        [Fact]
        public Task Summary() => PinAsync("UGG0001", "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Threading.Tasks;\nusing System.Runtime.CompilerServices;\n\npublic sealed class Order { }\n\npublic static class C\n{\npublic static int M(int x) => x;\n}\n", "Info UnnecessaryGuardGuard: silent narrowings reported: none; narrowings that leave a record: none; assertions: 0; overrides: none; boundaries: 0; generated files not analyzed: 0; limits: class-one-steps 5000 (default), path-cap 64 (default), cross-method-steps 20000 (default), cross-method-depth 8 (default), steps-per-block 64 (default), minimum-steps 1000 (default), refinement-depth 64 (default), refine-steps 32 (default), difference-variables 32 (default), small-set-size 64 (default), widen-after-visits 3 (default), widen-everywhere-after-visits 40 (default), input-depth 4 (default), values-shown 3 (default), snippet-length 60 (default), hardcoded-value-depth 8 (default), throw-helper-depth 3 (default).");

    }
}
