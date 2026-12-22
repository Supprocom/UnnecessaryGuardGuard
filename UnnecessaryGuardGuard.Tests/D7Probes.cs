using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests
{
    /// <summary>Scratch probes of worker d7 (batch 3, audit of c126426, 0d67b3d, e3362a6). Not for any shared branch. Writes its findings to a file; asserts nothing.</summary>
    public sealed class D7Probes
    {
        private const string OutDir = "/home/claude/data/unnecessaryguardguard/b3-d7";

        private sealed record Probe(string Name, string Source, Func<Assembly, string>? Exec = null, bool Roslyn = false, string? LibSource = null, Func<Assembly, Assembly, string>? ExecLib = null);

        private static readonly Probe[] Probes =
        {
            // ---------- E1: ceiling-exceeds-length rule (FactAssumer.IsImpossibleCeilingExceedsLength), float versus double ----------
            new("E1a_float_ratio", """
                using System;
                public static class E1a {
                    public static int Pick(int len, float ratio) {
                        if (len < 0) throw new ArgumentOutOfRangeException(nameof(len));
                        if (!(ratio >= 0f && ratio <= 1f)) throw new ArgumentOutOfRangeException(nameof(ratio));
                        if ((int)Math.Ceiling(len * ratio) > len) throw new InvalidOperationException("overshoot");
                        return (int)Math.Ceiling(len * ratio);
                    }
                }
                """, a => Run(a, "E1a", "Pick", 16777219, 1f)),
            new("E1b_double_ratio", """
                using System;
                public static class E1b {
                    public static int Pick(int len, double ratio) {
                        if (len < 0) throw new ArgumentOutOfRangeException(nameof(len));
                        if (!(ratio >= 0.0 && ratio <= 1.0)) throw new ArgumentOutOfRangeException(nameof(ratio));
                        if ((int)Math.Ceiling(len * ratio) > len) throw new InvalidOperationException("overshoot");
                        return (int)Math.Ceiling(len * ratio);
                    }
                }
                """, a => Run(a, "E1b", "Pick", 16777219, 1.0)),
            new("E1c_float_ratio_other_order", """
                using System;
                public static class E1c {
                    public static int Pick(int len, float ratio) {
                        if (len < 0) throw new ArgumentOutOfRangeException(nameof(len));
                        if (!(ratio >= 0f && ratio <= 1f)) throw new ArgumentOutOfRangeException(nameof(ratio));
                        if (len < (int)Math.Ceiling(ratio * len)) throw new InvalidOperationException("overshoot");
                        return (int)Math.Ceiling(ratio * len);
                    }
                }
                """, a => Run(a, "E1c", "Pick", 16777219, 1f)),

            // ---------- E3: receiver-scoped private field fact (CompilationFacts.PrivateState), mutator in a lambda / local function / loop ----------
            new("E3a_mutator_in_lambda", """
                using System;
                internal sealed class Counter {
                    private int _n;
                    internal void Set(int v) { _n = v; }
                    internal int Read() { if (_n < 0) return 0; return _n; }
                }
                public static class E3a {
                    public static int Run() { var c = new Counter(); Action a = () => c.Set(-5); a(); return c.Read(); }
                }
                """, a => Run(a, "E3a", "Run")),
            new("E3b_mutator_direct", """
                internal sealed class Counter {
                    private int _n;
                    internal void Set(int v) { _n = v; }
                    internal int Read() { if (_n < 0) return 0; return _n; }
                }
                public static class E3b {
                    public static int Run() { var c = new Counter(); c.Set(-5); return c.Read(); }
                }
                """, a => Run(a, "E3b", "Run")),
            new("E3c_mutator_local_function", """
                internal sealed class Counter {
                    private int _n;
                    internal void Set(int v) { _n = v; }
                    internal int Read() { if (_n < 0) return 0; return _n; }
                }
                public static class E3c {
                    public static int Run() { var c = new Counter(); void Go() { c.Set(-5); } Go(); return c.Read(); }
                }
                """, a => Run(a, "E3c", "Run")),
            new("E3d_no_mutator_call_in_caller", """
                internal sealed class Counter {
                    private int _n;
                    internal void Set(int v) { _n = v; }
                    internal int Read() { if (_n < 0) return 0; return _n; }
                }
                public static class E3d {
                    public static int Run() { var c = new Counter(); return c.Read(); }
                }
                """, a => Run(a, "E3d", "Run")),
            new("E3e_two_callers_one_mutates", """
                internal sealed class Counter {
                    private int _n;
                    internal void Set(int v) { _n = v; }
                    internal int Read() { if (_n < 0) return 0; return _n; }
                }
                public static class E3e {
                    public static int RunA() { var c = new Counter(); return c.Read(); }
                    public static int RunB() { var c = new Counter(); c.Set(-7); return c.Read(); }
                }
                """, a => Run(a, "E3e", "RunB")),

            // ---------- E5: integer switch default as a Class 1 part (FireParts.AddIntegerSwitchDefaultPart), case with a when guard ----------
            new("E5a_case_with_when_guard", """
                using System;
                public static class E5a {
                    public static int Pick(int x, bool flag) {
                        if (x != 1 && x != 2) throw new ArgumentOutOfRangeException(nameof(x));
                        switch (x) {
                            case 1 when flag: return 10;
                            case 2: return 20;
                            default: throw new ArgumentOutOfRangeException(nameof(x));
                        }
                    }
                }
                """, a => Run(a, "E5a", "Pick", 1, false)),
            new("E5b_case_without_guard", """
                using System;
                public static class E5b {
                    public static int Pick(int x, bool flag) {
                        if (x != 1 && x != 2) throw new ArgumentOutOfRangeException(nameof(x));
                        switch (x) {
                            case 1: return flag ? 10 : 11;
                            case 2: return 20;
                            default: throw new ArgumentOutOfRangeException(nameof(x));
                        }
                    }
                }
                """, a => Run(a, "E5b", "Pick", 1, false)),

            // ---------- E6: private field fact kept across a call whose callee reaches a delegate (KillNonLocalsPreservingFields) ----------
            new("E6a_delegate_writes_field", """
                using System;
                internal sealed class P {
                    private int _n;
                    private void Invoke(Action a) { a(); }
                    internal int M() {
                        _n = 5;
                        Invoke(() => _n = -3);
                        if (_n < 0) return 2;
                        return 3;
                    }
                }
                public static class E6a { public static int Run() => new P().M(); }
                """, a => Run(a, "E6a", "Run")),
            new("E6b_method_writes_field", """
                internal sealed class P {
                    private int _n;
                    private void Neg() { _n = -3; }
                    internal int M() {
                        _n = 5;
                        Neg();
                        if (_n < 0) return 2;
                        return 3;
                    }
                }
                public static class E6b { public static int Run() => new P().M(); }
                """, a => Run(a, "E6b", "Run")),

            // ---------- E7: conditional property fact from a constructor (CompilationFacts.ConditionalPropertyFactOf), settable properties ----------
            new("E7a_sibling_settable", """
                internal sealed class Cfg {
                    internal int Mode { get; }
                    internal int Size { get; set; }
                    internal bool Big => Mode > 5;
                    internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                }
                internal sealed class Src { internal int Level { get; set; } }
                public static class E7a {
                    internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                    internal static void Reset(Cfg c) { c.Size = 0; }
                    internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                    public static int Run() { var c = Make(new Src { Level = 9 }); Reset(c); return Use(c); }
                }
                """, a => Run(a, "E7a", "Run")),
            new("E7b_sibling_getonly", """
                internal sealed class Cfg {
                    internal int Mode { get; }
                    internal int Size { get; }
                    internal bool Big => Mode > 5;
                    internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                }
                internal sealed class Src { internal int Level { get; set; } }
                public static class E7b {
                    internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                    internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                    public static int Run() { var c = Make(new Src { Level = 9 }); return Use(c); }
                }
                """, a => Run(a, "E7b", "Run")),
            new("E7c_mode_settable", """
                internal sealed class Cfg {
                    internal int Mode { get; set; }
                    internal int Size { get; }
                    internal bool Big => Mode > 5;
                    internal Cfg(int mode, int size) { Mode = mode; Size = size; }
                }
                internal sealed class Src { internal int Level { get; set; } }
                public static class E7c {
                    internal static Cfg Make(Src s) => new Cfg(s.Level, s.Level > 5 ? 50 : 10);
                    internal static int Use(Cfg c) { if (c.Big) { if (c.Size != 50) { return -1; } return 1; } return 0; }
                    public static int Run() { var c = Make(new Src { Level = 1 }); c.Mode = 9; return Use(c); }
                }
                """, a => Run(a, "E7c", "Run")),

            // ---------- E9: callee silent in state (CalleeEffects.IsSilentInState): a foreach over a lazy sequence is not silent ----------
            new("E9a_guard_before_foreach_callee", """
                using System;
                using System.Collections.Generic;
                public static class E9a {
                    private static void Walk(IEnumerable<int> items) { foreach (var x in items) { } }
                    public static void Run(IEnumerable<int> items, bool skip) { if (skip) { return; } Walk(items); }
                    private static IEnumerable<int> Boom() { throw new InvalidOperationException("enumerated"); yield break; }
                    public static string Go() { try { Run(Boom(), true); return "no exception"; } catch (InvalidOperationException e) { return "threw " + e.Message; } }
                }
                """, a => Run(a, "E9a", "Go")),
            new("E9b_same_without_guard", """
                using System;
                using System.Collections.Generic;
                public static class E9b {
                    private static void Walk(IEnumerable<int> items) { foreach (var x in items) { } }
                    public static void Run(IEnumerable<int> items, bool skip) { Walk(items); }
                    private static IEnumerable<int> Boom() { throw new InvalidOperationException("enumerated"); yield break; }
                    public static string Go() { try { Run(Boom(), true); return "no exception"; } catch (InvalidOperationException e) { return "threw " + e.Message; } }
                }
                """, a => Run(a, "E9b", "Go")),
            new("E9c_guard_before_quiet_callee", """
                using System;
                public static class E9c {
                    private static void Fill(int[] buf, int n) { for (int i = 0; i < n; i++) { buf[i] = i; } }
                    public static void Run(int[] buf, int n) { if (n == 0) { return; } Fill(buf, n); }
                }
                """),

            // ---------- E10: list length after Add on a fresh local list (FactTransfer.TryApplyLocalListAdd), with an alias ----------
            new("E10a_alias_of_fresh_list", """
                using System.Collections.Generic;
                public static class E10a {
                    public static int Run() {
                        var l = new List<int>();
                        var m = l;
                        l.Add(1);
                        if (m.Count == 0) { return -1; }
                        return m.Count;
                    }
                }
                """, a => Run(a, "E10a", "Run")),
            new("E10b_no_alias", """
                using System.Collections.Generic;
                public static class E10b {
                    public static int Run() {
                        var l = new List<int>();
                        l.Add(1);
                        if (l.Count == 0) { return -1; }
                        return l.Count;
                    }
                }
                """, a => Run(a, "E10b", "Run")),
            new("E10c_alias_passed_to_field", """
                using System.Collections.Generic;
                public static class E10c {
                    private static List<int>? _keep;
                    public static int Run() {
                        var l = new List<int>();
                        _keep = l;
                        l.Add(1);
                        if (_keep.Count == 0) { return -1; }
                        return _keep.Count;
                    }
                }
                """, a => Run(a, "E10c", "Run")),

            // ---------- E11: a non-nullable annotation of a referenced library taken as proof of non-null (FactEvaluator.IsNonNullableMetadataReadOnlyProperty) ----------
            new("E11_library_annotation_lie", """
                public static class E11 {
                    public static bool NameIsNull(LibThing t) { if (t.Name == null) { return true; } return false; }
                }
                """, null, false, """
                public class LibThing { public string Name { get; } = default!; }
                """, (lib, app) => ExecApp(app, "E11", "NameIsNull", lib, "LibThing")),

            new("E11b_ctor_sets_null_bang", """
                public static class E11b {
                    public static bool NameIsNull(LibHolder t) { if (t.Name == null) { return true; } return false; }
                }
                """, null, false, """
                public sealed class LibHolder { public string Name { get; } public LibHolder() { Name = null!; } }
                """, (lib, app) => ExecApp(app, "E11b", "NameIsNull", lib, "LibHolder")),
            new("E11c_default_struct", """
                public static class E11c {
                    public static bool NameIsNull(LibStruct t) { if (t.Name == null) { return true; } return false; }
                }
                """, null, false, """
                public struct LibStruct { public string Name { get; } public LibStruct(string n) { Name = n; } }
                """, (lib, app) => ExecApp(app, "E11c", "NameIsNull", lib, "LibStruct")),
            // ---------- E2: Roslyn registered-context assumption (FactAssumer.IsRegisteredRoslynContextOperation): lambda versus method group ----------
            new("E2a_roslyn_lambda", """
                using Microsoft.CodeAnalysis;
                using Microsoft.CodeAnalysis.Diagnostics;
                using Microsoft.CodeAnalysis.Operations;
                public sealed class E2a {
                    public void Init(AnalysisContext context) {
                        context.RegisterOperationAction(ctx => {
                            if (ctx.Operation is not IInvocationOperation call) { return; }
                            System.Console.WriteLine(call.TargetMethod.Name);
                        }, OperationKind.Invocation);
                    }
                }
                """, null, true),
            new("E2b_roslyn_method_group", """
                using Microsoft.CodeAnalysis;
                using Microsoft.CodeAnalysis.Diagnostics;
                using Microsoft.CodeAnalysis.Operations;
                public sealed class E2b {
                    public void Init(AnalysisContext context) {
                        context.RegisterOperationAction(Analyze, OperationKind.Invocation);
                    }
                    private static void Analyze(OperationAnalysisContext ctx) {
                        if (ctx.Operation is not IInvocationOperation call) { return; }
                        System.Console.WriteLine(call.TargetMethod.Name);
                    }
                }
                """, null, true),

            // ---------- S1: IsBooleanScanLoopFlagContinue and its same-meaning variants ----------
            new("S1a_scan_flag_continue", """
                using System.Collections.Generic;
                public static class S1a {
                    public static int Total(List<int> ks, List<int> ys) {
                        int total = 0;
                        foreach (var k in ks) {
                            bool found = false;
                            foreach (var y in ys) { if (y == k) found = true; }
                            if (!found) continue;
                            total += k;
                        }
                        return total;
                    }
                }
                """),
            new("S1b_harmless_statement_between", """
                using System.Collections.Generic;
                public static class S1b {
                    public static int Total(List<int> ks, List<int> ys) {
                        int total = 0;
                        foreach (var k in ks) {
                            bool found = false;
                            foreach (var y in ys) { if (y == k) found = true; }
                            int unused = 0;
                            if (!found) continue;
                            total += k + unused;
                        }
                        return total;
                    }
                }
                """),
            new("S1c_flag_positive_form", """
                using System.Collections.Generic;
                public static class S1c {
                    public static int Total(List<int> ks, List<int> ys) {
                        int total = 0;
                        foreach (var k in ks) {
                            bool missing = true;
                            foreach (var y in ys) { if (y == k) missing = false; }
                            if (missing) continue;
                            total += k;
                        }
                        return total;
                    }
                }
                """),

            // ---------- S2: IsBitwiseOrZeroFastPathContinue ----------
            new("S2a_or_zero", """
                public static class S2a {
                    public static uint Fold(uint[] words) {
                        uint acc = 0;
                        foreach (var w in words) { if ((w | acc) == 0) continue; acc |= w; }
                        return acc;
                    }
                }
                """),
            new("S2b_same_meaning_two_tests", """
                public static class S2b {
                    public static uint Fold(uint[] words) {
                        uint acc = 0;
                        foreach (var w in words) { if (w == 0 && acc == 0) continue; acc |= w; }
                        return acc;
                    }
                }
                """),
            new("S2c_same_meaning_plain_nonzero", """
                public static class S2c {
                    public static uint Fold(uint[] words) {
                        uint acc = 0;
                        foreach (var w in words) { if (w == 0) continue; acc |= w; }
                        return acc;
                    }
                }
                """),

            // ---------- S5: "Empty" in the text of a field initializer / a property named Empty ----------
            new("S5a_helper_named_Empty_returns_nonempty", """
                using System.Collections.Generic;
                public static class S5a {
                    private static readonly int[] Fallback = MakeEmptyFallback();
                    private static int[] MakeEmptyFallback() => new int[] { 1, 2, 3 };
                    public static int[] Get(Dictionary<string, int[]> d, string k) => d.TryGetValue(k, out var v) ? v : Fallback;
                }
                """),
            new("S5b_helper_named_Defaults", """
                using System.Collections.Generic;
                public static class S5b {
                    private static readonly int[] Fallback = MakeDefaults();
                    private static int[] MakeDefaults() => new int[] { 1, 2, 3 };
                    public static int[] Get(Dictionary<string, int[]> d, string k) => d.TryGetValue(k, out var v) ? v : Fallback;
                }
                """),
            new("S5c_user_property_Empty_nonempty", """
                using System.Collections.Generic;
                public sealed class Box { public int N; public static Box Empty => new Box { N = 99 }; }
                public static class S5c {
                    public static Box Get(Dictionary<string, Box> d, string k) => d.TryGetValue(k, out var v) ? v : Box.Empty;
                }
                """),
            new("S5d_user_property_Default_nonempty", """
                using System.Collections.Generic;
                public sealed class Box { public int N; public static Box Default => new Box { N = 99 }; }
                public static class S5d {
                    public static Box Get(Dictionary<string, Box> d, string k) => d.TryGetValue(k, out var v) ? v : Box.Default;
                }
                """),

            // ---------- S8: IsProvenIfReplace (enum constant write plus string write) ----------
            new("S8a_enum_and_string", """
                public enum Mode { Normal, Safe }
                public static class S8a {
                    public static void Run(int x, out Mode mode, out string reason) {
                        mode = Mode.Normal; reason = "";
                        if (x > 100) { mode = Mode.Safe; reason = "too big"; }
                    }
                }
                """),
            new("S8b_enum_and_int_same_meaning", """
                public enum Mode { Normal, Safe }
                public static class S8b {
                    public static void Run(int x, out Mode mode, out int reason) {
                        mode = Mode.Normal; reason = 0;
                        if (x > 100) { mode = Mode.Safe; reason = 7; }
                    }
                }
                """),
            new("S8c_enum_only", """
                public enum Mode { Normal, Safe }
                public static class S8c {
                    public static void Run(int x, out Mode mode) {
                        mode = Mode.Normal;
                        if (x > 100) { mode = Mode.Safe; }
                    }
                }
                """),

            // ---------- S12: IsUnconstrainedParameterClamp (ternary form only) ----------
            new("S12a_ternary_clamp", """
                public static class S12a { public static int F(int p, bool flag) => flag ? System.Math.Min(p, 10) : p; }
                """),
            new("S12b_if_return_clamp", """
                public static class S12b { public static int F(int p, bool flag) { if (flag) { return System.Math.Min(p, 10); } return p; } }
                """),
            new("S12c_local_clamp", """
                public static class S12c { public static int F(int p, bool flag) { int q = System.Math.Min(p, 10); return flag ? q : p; } }
                """),

            // ---------- S13: IsPositiveFloorOnQuotient (Divide or RightShift only) ----------
            new("S13a_floor_divide", """
                public static class S13a { public static int F(int a, int b) { return System.Math.Max(1, a / b); } public static int Use(int a) => new int[16].Length + F(a, 3); }
                """),
            new("S13b_floor_shift", """
                public static class S13b { public static int F(int a) { return System.Math.Max(1, a >> 2); } }
                """),
            new("S13c_floor_mask", """
                public static class S13c { public static int F(int a) { return System.Math.Max(1, a & 7); } }
                """),
            new("S13d_floor_float_scale", """
                public static class S13d { public static int F(int a) { return System.Math.Max(1, (int)(a * 0.25)); } }
                """),
            new("S13e_floor_remainder", """
                public static class S13e { public static int F(int a, int b) { return System.Math.Max(1, a % b); } }
                """),

            // ---------- S10: IsUntracedStoredReasonCatchSwallow: reason stored and later printed ----------
            new("S10a_reason_stored_not_printed", """
                public static class S10a {
                    public static int P(string s, out string err) {
                        err = ""; int v = 0;
                        try { v = int.Parse(s); } catch (System.FormatException) { err = "bad"; }
                        return v;
                    }
                }
                """),
            new("S10b_reason_stored_and_printed", """
                public static class S10b {
                    public static int P(string s) {
                        string err = ""; int v = 0;
                        try { v = int.Parse(s); } catch (System.FormatException) { err = "bad"; }
                        if (err.Length > 0) { System.Console.WriteLine(err); }
                        return v;
                    }
                }
                """),

            // ---------- S14: Name "DescendantsAndSelf" / user lookalike of EnclosingDescendantsLoopVisitsChildren ----------
            new("S14a_user_method_named_DescendantsAndSelf", """
                using System.Collections.Generic;
                public sealed class Node { public List<Node> Kids = new(); public int V; public IEnumerable<Node> DescendantsAndSelf() { yield return this; foreach (var k in Kids) foreach (var d in k.DescendantsAndSelf()) yield return d; } }
                public static class S14a {
                    public static int Sum(List<Node> roots) {
                        int s = 0;
                        foreach (var r in roots) { foreach (var n in r.DescendantsAndSelf()) { if (n.V < 0) continue; s += n.V; } }
                        return s;
                    }
                }
                """),
            new("S14b_user_method_named_Walk", """
                using System.Collections.Generic;
                public sealed class Node { public List<Node> Kids = new(); public int V; public IEnumerable<Node> Walk() { yield return this; foreach (var k in Kids) foreach (var d in k.Walk()) yield return d; } }
                public static class S14b {
                    public static int Sum(List<Node> roots) {
                        int s = 0;
                        foreach (var r in roots) { foreach (var n in r.Walk()) { if (n.V < 0) continue; s += n.V; } }
                        return s;
                    }
                }
                """),

            // ---------- S15: IsEnumSwitchWithoutDefault ----------
            new("S15a_enum_switch_no_default", """
                public enum Kind { A, B, C }
                public static class S15a {
                    public static int F(Kind k, int x) { int r = 0; switch (k) { case Kind.A: r = x; break; case Kind.B: r = x + 1; break; } return r; }
                }
                """),
            new("S15b_int_switch_no_default", """
                public static class S15b {
                    public static int F(int k, int x) { int r = 0; switch (k) { case 0: r = x; break; case 1: r = x + 1; break; } return r; }
                }
                """),

            // ---------- S16: IsStructuredOrCollectionCapSkip (return false shape) ----------
            new("S16a_return_false_member_compare", """
                using System.Collections.Generic;
                public sealed class Bag { public List<int> Items = new(); public int Cap = 8;
                    public bool TryAdd(int x) { if (Items.Count >= Cap) return false; Items.Add(x); return true; } }
                """),
            new("S16b_return_false_local_compare", """
                using System.Collections.Generic;
                public sealed class Bag2 { public List<int> Items = new();
                    public bool TryAdd(int x, int cap) { int n = Items.Count; if (n >= cap) return false; Items.Add(x); return true; } }
                """),
        };

        [Fact]
        public async Task RunProbes()
        {
            var sb = new StringBuilder();
            var filter = Environment.GetEnvironmentVariable("D7_ONLY");
            foreach (var probe in Probes)
            {
                if (!string.IsNullOrEmpty(filter) && !probe.Name.StartsWith(filter, StringComparison.Ordinal))
                {
                    continue;
                }

                sb.AppendLine("=== " + probe.Name);
                try
                {
                    var refs = new List<MetadataReference>();
                    if (probe.Roslyn)
                    {
                        refs.Add(MetadataReference.CreateFromFile(typeof(Compilation).Assembly.Location));
                        refs.Add(MetadataReference.CreateFromFile(typeof(CSharpCompilation).Assembly.Location));
                    }

                    byte[]? libBytes = null;
                    if (probe.LibSource is not null)
                    {
                        var libOptions = HarnessOptions.Default with { AssemblyName = "LibA" };
                        var libComp = AnalyzerHarness.Compile(libOptions, probe.LibSource);
                        using var ms = new MemoryStream();
                        var emit = libComp.Emit(ms);
                        if (!emit.Success)
                        {
                            sb.AppendLine("LIB COMPILE ERROR " + string.Join(" | ", emit.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
                            continue;
                        }

                        libBytes = ms.ToArray();
                        refs.Add(MetadataReference.CreateFromImage(libBytes));
                    }

                    var options = HarnessOptions.Default with { AssemblyName = "D7_" + probe.Name, ExtraReferences = refs };
                    var compilation = AnalyzerHarness.Compile(options, probe.Source);
                    var errors = AnalyzerHarness.CompilerErrors(compilation);
                    if (!errors.IsEmpty)
                    {
                        sb.AppendLine("COMPILE ERROR " + string.Join(" | ", errors.Select(e => e.ToString())));
                        continue;
                    }

                    var diagnostics = await AnalyzerHarness.RunOnAsync(compilation, options, new UggAnalyzer()).ConfigureAwait(false);
                    var shown = diagnostics.Where(d => !string.Equals(d.Id, "UGG0001", StringComparison.Ordinal)).ToList();
                    if (shown.Count == 0)
                    {
                        sb.AppendLine("  (no UGG diagnostic)");
                    }

                    foreach (var d in shown)
                    {
                        var line = d.Location.GetLineSpan().StartLinePosition.Line + 1;
                        var msg = d.GetMessage(CultureInfo.InvariantCulture).Replace('\n', ' ');
                        sb.AppendLine(string.Create(CultureInfo.InvariantCulture, $"  {d.Id} {d.Severity} L{line}: {(msg.Length > 170 ? msg[..170] : msg)}"));
                    }

                    if (probe.Exec is not null || probe.ExecLib is not null)
                    {
                        using var peStream = new MemoryStream();
                        var emitApp = compilation.Emit(peStream);
                        if (!emitApp.Success)
                        {
                            sb.AppendLine("  EXEC: emit failed");
                        }
                        else
                        {
                            Assembly? libAsm = libBytes is null ? null : Assembly.Load(libBytes);
                            var app = Assembly.Load(peStream.ToArray());
                            sb.AppendLine("  EXEC: " + (probe.ExecLib is not null && libAsm is not null ? probe.ExecLib(libAsm, app) : probe.Exec!(app)));
                        }
                    }
                }
                catch (Exception ex)
                {
                    sb.AppendLine("  EXCEPTION " + ex.GetType().Name + ": " + ex.Message);
                }
            }

            Directory.CreateDirectory(OutDir);
            var suffix = string.IsNullOrEmpty(filter) ? "all" : filter;
            File.WriteAllText(Path.Combine(OutDir, "probes-" + suffix + ".txt"), sb.ToString());
            Assert.True(true);
        }

        private static string Run(Assembly asm, string type, string method, params object[] args)
        {
            try
            {
                var t = asm.GetType(type)!;
                var m = t.GetMethod(method, BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)!;
                var r = m.Invoke(null, args);
                return "returned " + r;
            }
            catch (TargetInvocationException tie)
            {
                return "threw " + tie.InnerException!.GetType().Name + ": " + tie.InnerException.Message;
            }
        }

        private static string ExecApp(Assembly app, string type, string method, Assembly lib, string libType)
        {
            try
            {
                var thing = Activator.CreateInstance(lib.GetType(libType)!)!;
                var m = app.GetType(type)!.GetMethod(method)!;
                return "returned " + m.Invoke(null, new[] { thing });
            }
            catch (TargetInvocationException tie)
            {
                return "threw " + tie.InnerException!.GetType().Name + ": " + tie.InnerException.Message;
            }
        }
    }
}
