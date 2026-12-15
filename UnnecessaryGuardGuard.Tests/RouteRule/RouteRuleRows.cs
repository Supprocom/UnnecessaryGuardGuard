using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.RouteRule
{
    /// <summary>
    /// The rows of the route rule (section 3, Revision 1 and the graded table): each guard stands once with no route in the code (it must
    /// be reported) and once with the route (it must not be, and the run shows the route making the guard fire). The route kinds with an
    /// unresolved target add the rows of grade 3: the guard is not reported and the Info names the route.
    /// </summary>
    internal static class RouteRuleRows
    {
        private const string Usings =
            "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Reflection;\nusing System.Runtime.CompilerServices;\n"
            + "using System.Runtime.InteropServices;\nusing System.Runtime.Serialization;\nusing System.Text.Json;\nusing System.Threading;\nusing System.Threading.Tasks;\n";

        private const string Throw = "throw new InvalidOperationException();";

        private const string IntGuard = "if (x < 0) " + Throw;

        private const string MethodM = "    static string M(int x) { " + IntGuard + " return \"ok\"; }\n";

        private const string NonPublicStatic = "BindingFlags.NonPublic | BindingFlags.Static";

        private const string Threw = "threw System.InvalidOperationException";

        private const string Returned = "returned ok";

        private static readonly HarnessOptions Packable = new() { IsPackable = true };

        // The dynamic binder the compiled program needs when it runs.
        private static readonly HarnessOptions Dynamic = new() { ExtraReferences = new MetadataReference[] { MetadataReference.CreateFromFile(typeof(Microsoft.CSharp.RuntimeBinder.Binder).Assembly.Location) } };

        /// <summary>A program: <paramref name="members"/> inside <c>public class Entry</c>, and <paramref name="outside"/> after it.</summary>
        private static string Program(string members, string outside = "") => Usings + outside + "public class Entry\n{\n" + members + "}\n";

        public static IReadOnlyList<RouteRow> All { get; } = Build();

        private static List<RouteRow> Build()
        {
            var rows = new List<RouteRow>();
            Reflection(rows);
            Amendments(rows);
            AmendmentsOfTypes(rows);
            ReflectionOfOtherFacts(rows);
            Deserialization(rows);
            DeserializationWithoutAConstructor(rows);
            Concurrency(rows);
            ConcurrencyOfTasks(rows);
            Library(rows);
            Contracts(rows);
            NotProving(rows);
            Followups(rows);
            OutsideWrite(rows);
            Unsafe(rows);
            return rows;
        }

        private static void Reflection(List<RouteRow> rows)
        {
            string invoke(string value) => "(string)typeof(Entry).GetMethod(\"M\", " + NonPublicStatic + ")!.Invoke(null, new object?[] { " + value + " })!";

            rows.Add(new RouteRow("reflection/none-proving", Program(MethodM + "    public static string Run() { return M(3); }\n"), IntGuard, Class1: true, Returned));
            rows.Add(new RouteRow("reflection/none-not-proving", Program(MethodM + "    public static string Run(int v) { return M(v); }\n", ""), IntGuard, Class1: false, null, e => new object?[] { 1 }));
            rows.Add(new RouteRow("reflection/G1-safe", Program(MethodM + "    public static string Run() { M(3); return " + invoke("3") + "; }\n"), IntGuard, Class1: true, Returned));
            rows.Add(new RouteRow("reflection/G1-breaking", Program(MethodM + "    public static string Run() { M(3); return " + invoke("-1") + "; }\n"), IntGuard, Class1: false, Threw));
            rows.Add(new RouteRow(
                "reflection/G2-unknown-value",
                Program(MethodM + "    public static string Run(object?[] args) { M(3); return (string)typeof(Entry).GetMethod(\"M\", " + NonPublicStatic + ")!.Invoke(null, args)!; }\n"),
                IntGuard,
                Class1: false,
                Threw,
                e => new object?[] { new object?[] { -1 } }));
            rows.Add(new RouteRow(
                "reflection/G3-name-from-a-parameter",
                Program(MethodM + "    public static string Run(string name) { M(3); return (string)typeof(Entry).GetMethod(name, " + NonPublicStatic + ")!.Invoke(null, new object?[] { -1 })!; }\n"),
                IntGuard,
                Class1: false,
                Threw,
                e => new object?[] { "M" },
                InfoRoute: "reflection"));
            rows.Add(new RouteRow(
                "reflection/G3-plural-api",
                Program(MethodM + "    public static string Run() { M(3); foreach (var m in typeof(Entry).GetMethods(" + NonPublicStatic + ")) { if (m.Name == \"M\") return (string)m.Invoke(null, new object?[] { -1 })!; } return \"none\"; }\n"),
                IntGuard,
                Class1: false,
                Threw,
                InfoRoute: "reflection"));
            rows.Add(new RouteRow(
                "reflection/G3-type-from-a-parameter",
                Program(MethodM + "    public static string Run(Type t) { M(3); return (string)t.GetMethod(\"M\", " + NonPublicStatic + ")!.Invoke(null, new object?[] { -1 })!; }\n"),
                IntGuard,
                Class1: false,
                Threw,
                a => new object?[] { a.GetType("Entry")! },
                InfoRoute: "reflection"));
            rows.Add(new RouteRow(
                "reflection/G3-dynamic",
                Usings + "public class Entry\n{\n    string M(int x) { " + IntGuard + " return \"ok\"; }\n    public static string Run(dynamic d) { return new Entry().M(3) + d.M(-1); }\n}\n",
                IntGuard,
                Class1: false,
                Threw,
                RouteRunner.Self,
                Dynamic,
                InfoRoute: "reflection"));
            rows.Add(new RouteRow(
                "reflection/G3-not-proving",
                Program(MethodM + "    public static string Run(string name, int v) { M(v); return (string)typeof(Entry).GetMethod(name, " + NonPublicStatic + ")!.Invoke(null, new object?[] { -1 })!; }\n"),
                IntGuard,
                Class1: false,
                Threw,
                e => new object?[] { "M", 1 }));

        }

        private static void ReflectionOfOtherFacts(List<RouteRow> rows)
        {
            const string NullGuard = "if (x is null) " + Throw;
            rows.Add(new RouteRow("reflection-null/none-proving", Program("    static string N(string x) { " + NullGuard + " return \"ok\"; }\n    public static string Run() { return N(\"a\"); }\n"), NullGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "reflection-null/G1-breaking",
                Program("    static string N(string x) { " + NullGuard + " return \"ok\"; }\n    public static string Run() { N(\"a\"); return (string)typeof(Entry).GetMethod(\"N\", " + NonPublicStatic + ")!.Invoke(null, new object?[] { null })!; }\n"),
                NullGuard,
                Class1: false,
                Threw));
            const string FloatGuard = "if (float.IsNaN(x)) " + Throw;
            rows.Add(new RouteRow("reflection-float/none-proving", Program("    static string F(float x) { " + FloatGuard + " return \"ok\"; }\n    public static string Run() { return F(1.5f); }\n"), FloatGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "reflection-float/G1-breaking",
                Program("    static string F(float x) { " + FloatGuard + " return \"ok\"; }\n    public static string Run() { F(1.5f); return (string)typeof(Entry).GetMethod(\"F\", " + NonPublicStatic + ")!.Invoke(null, new object?[] { float.NaN })!; }\n"),
                FloatGuard,
                Class1: false,
                Threw));
            const string LengthGuard = "if (x.Length == 0) " + Throw;
            rows.Add(new RouteRow("reflection-length/none-proving", Program("    static string L(string x) { " + LengthGuard + " return \"ok\"; }\n    public static string Run() { return L(\"abc\"); }\n"), LengthGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "reflection-length/G1-breaking",
                Program("    static string L(string x) { " + LengthGuard + " return \"ok\"; }\n    public static string Run() { L(\"abc\"); return (string)typeof(Entry).GetMethod(\"L\", " + NonPublicStatic + ")!.Invoke(null, new object?[] { \"\" })!; }\n"),
                LengthGuard,
                Class1: false,
                Threw));

            // A field of this type, set in the constructor, read by the guard.
            const string FieldGuard = "if (_f < 0) " + Throw;
            const string FieldType = "public class C\n{\n    readonly int _f;\n    public C() { _f = 3; }\n    public string Use() { " + FieldGuard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow("reflection-field/none-proving", Program("    public static string Run() { return new C().Use(); }\n", FieldType), FieldGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "reflection-field/G1-breaking",
                Program(
                    "    public static string Run() { var c = new C(); typeof(C).GetField(\"_f\", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(c, -1); return c.Use(); }\n",
                    FieldType),
                FieldGuard,
                Class1: false,
                Threw));
        }

        // Amendments a to d: parallel LINQ, expression trees by name, [UnsafeAccessor], every overload, GetType() on a base type.
        private static void Amendments(List<RouteRow> rows)
        {
            const string FieldGuard = "if (_f < 0) " + Throw;
            const string FieldType = "public class C\n{\n    readonly int _f;\n    public C() { _f = 3; }\n    public string Use() { " + FieldGuard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow("unsafe-accessor/none-proving", Program("    public static string Run() { return new C().Use(); }\n", FieldType), FieldGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "reflection-overloads/none-proving",
                Program(MethodM + "    static string M(string s) { return s; }\n    public static string Run() { M(3); return M(\"a\"); }\n"),
                IntGuard,
                Class1: true,
                "returned a"));
            // A member the Type works on through an expression tree, by name.
            rows.Add(new RouteRow("reflection-expression/none-proving", Program(MethodM + "    public static string Run() { return M(3); }\n"), IntGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "reflection-expression/G1-breaking",
                Program(
                    MethodM + "    public static string Run() { M(3); return System.Linq.Expressions.Expression.Lambda<Func<string>>("
                    + "System.Linq.Expressions.Expression.Call(typeof(Entry), \"M\", null, System.Linq.Expressions.Expression.Constant(-1))).Compile()(); }\n"),
                IntGuard,
                Class1: false,
                Threw));

            // The accessor that makes the private field writable.
            rows.Add(new RouteRow(
                "unsafe-accessor/G1-breaking",
                Program(
                    "    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = \"_f\")] static extern ref int F(C c);\n    public static string Run() { var c = new C(); F(c) = -1; return c.Use(); }\n",
                    FieldType),
                FieldGuard,
                Class1: false,
                Threw));

            // Every overload a name finds.
            rows.Add(new RouteRow(
                "reflection-overloads/G1-breaking",
                Program(
                    MethodM + "    static string M(string s) { return s; }\n    public static string Run() { M(3); return (string)typeof(Entry).GetMethod(\"M\", " + NonPublicStatic + ", new[] { typeof(int) })!.Invoke(null, new object?[] { -1 })!; }\n"),
                IntGuard,
                Class1: false,
                Threw));

        }

        // Amendments a and d: parallel LINQ is concurrent, GetType() on a base type reaches the derived types.
        private static void AmendmentsOfTypes(List<RouteRow> rows)
        {
            const string DerivedGuard = "if (_f < 0) " + Throw;
            const string Derived = "public class Base { }\npublic class Derived : Base\n{\n    readonly int _f;\n    public Derived() { _f = 3; }\n    public string Use() { " + DerivedGuard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow("reflection-derived/none-proving", Program("    public static string Run() { return new Derived().Use(); }\n", Derived), DerivedGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "reflection-derived/G1-breaking",
                Program(
                    "    public static string Run() { Base b = new Derived(); b.GetType().GetField(\"_f\", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(b, -1); return ((Derived)b).Use(); }\n",
                    Derived),
                DerivedGuard,
                Class1: false,
                Threw));

            // Parallel LINQ runs its delegate on several threads; the list's ForEach runs it in the calling thread.
            const string RaceGuard = "if (_n < 0) " + Throw;
            string once(string route) => "public class C\n{\n    int _n = 3;\n    public string Use() { if (_n < 0) return \"neg\"; " + RaceGuard + " return \"ok\"; }\n" + route + "}\n";
            rows.Add(new RouteRow(
                "parallel-linq/G1-breaking",
                Program("    public static string Run() { return new C().Use(); }\n", once("    public void Start(int[] items) { items.AsParallel().ForAll(x => _n = -1); }\n")),
                RaceGuard,
                Class1: false,
                null));
            rows.Add(new RouteRow(
                "sequential-foreach/none-proving",
                Program("    public static string Run() { return new C().Use(); }\n", once("    public void Start(int[] items) { items.ToList().ForEach(x => _n = -1); }\n")),
                RaceGuard,
                Class1: true,
                Returned));
        }

        private static void Deserialization(List<RouteRow> rows)
        {
            const string PropertyGuard = "if (N < 0) " + Throw;
            const string Dto = "internal class C\n{\n    public int N { get; init; }\n    public C() { N = 3; }\n    public string Use() { " + PropertyGuard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow("deserialization-int/none-proving", Program("    public static string Run() { return new C().Use(); }\n", Dto), PropertyGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "deserialization-int/G2",
                Program("    public static string Run() { new C(); var c = JsonSerializer.Deserialize<C>(\"{\\\"N\\\":-1}\")!; return c.Use(); }\n", Dto),
                PropertyGuard,
                Class1: false,
                Threw));
            rows.Add(new RouteRow(
                "deserialization-int/G3-type-from-a-parameter",
                Program("    public static string Run(Type t) { new C(); var c = (C)JsonSerializer.Deserialize(\"{\\\"N\\\":-1}\", t)!; return c.Use(); }\n", Dto),
                PropertyGuard,
                Class1: false,
                Threw,
                a => new object?[] { a.GetType("C")! },
                InfoRoute: "deserialization"));

            const string NullPropertyGuard = "if (Name is null) " + Throw;
            const string NamedDto = "internal class C\n{\n    public string Name { get; init; }\n    public C() { Name = \"a\"; }\n    public string Use() { " + NullPropertyGuard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow("deserialization-null/none-proving", Program("    public static string Run() { return new C().Use(); }\n", NamedDto), NullPropertyGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "deserialization-null/G2",
                Program("    public static string Run() { new C(); var c = JsonSerializer.Deserialize<C>(\"{\\\"Name\\\":null}\")!; return c.Use(); }\n", NamedDto),
                NullPropertyGuard,
                Class1: false,
                Threw));

        }

        private static void DeserializationWithoutAConstructor(List<RouteRow> rows)
        {
            const string FieldGuard = "if (_s is null) " + Throw;
            const string Contract = "[DataContract]\npublic class C\n{\n    [DataMember] readonly string _s;\n    public C() { _s = \"a\"; }\n    public string Use() { " + FieldGuard + " return \"ok\"; }\n}\n";
            const string Undeclared = "public class C\n{\n    readonly string _s;\n    public C() { _s = \"a\"; }\n    public string Use() { " + FieldGuard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow("deserialization-contract/none-proving", Program("    public static string Run() { return new C().Use(); }\n", Undeclared), FieldGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "deserialization-contract/G2",
                Program(
                    "    public static string Run() { new C(); var xml = \"<C xmlns='http://schemas.datacontract.org/2004/07/'><_s xmlns:i='http://www.w3.org/2001/XMLSchema-instance' i:nil='true'/></C>\"; "
                    + "var c = (C)new DataContractSerializer(typeof(C)).ReadObject(XmlReader.Create(new System.IO.StringReader(xml)))!; return c.Use(); }\n",
                    "using System.Xml;\n" + Contract),
                FieldGuard,
                Class1: false,
                Threw));
            const string NoCtorGuard = "if (_s is null) " + Throw;
            const string Plain = "public class C\n{\n    readonly string _s;\n    public C() { _s = \"a\"; }\n    public string Use() { " + NoCtorGuard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow("no-constructor/none-proving", Program("    public static string Run() { return new C().Use(); }\n", Plain), NoCtorGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "no-constructor/G2",
                Program("    public static string Run() { new C(); var c = (C)RuntimeHelpers.GetUninitializedObject(typeof(C)); return c.Use(); }\n", Plain),
                NoCtorGuard,
                Class1: false,
                Threw));

            // A type that declares itself deserializable: the code has the attributes only; the run does the deserializing.
            const string DeclaredGuard = "if (_n < 0) " + Throw;
            const string Declared = "[DataContract]\npublic class C\n{\n    [DataMember] readonly int _n;\n    public C() { _n = 3; }\n    public string Use() { " + DeclaredGuard + " return \"ok\"; }\n}\n";
            const string UndeclaredInt = "public class C\n{\n    readonly int _n;\n    public C() { _n = 3; }\n    public string Use() { " + DeclaredGuard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow("declared-deserializable/none-proving", Program("    public static string Run() { return new C().Use(); }\n", UndeclaredInt), DeclaredGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "declared-deserializable/G2",
                Program("    public static string Run() { return new C().Use(); }\n", Declared),
                DeclaredGuard,
                Class1: false,
                Threw,
                ExecutionSource: Program(
                    "    public static string Run() { var xml = \"<C xmlns='http://schemas.datacontract.org/2004/07/'><_n>-1</_n></C>\"; "
                    + "var c = (C)new DataContractSerializer(typeof(C)).ReadObject(System.Xml.XmlReader.Create(new System.IO.StringReader(xml)))!; return c.Use(); }\n",
                    Declared)));
        }

        private const string CheckTwice = "if (_n < 0) " + Throw;

        private const string RunNew = "    public static string Run() { return new C().Use(); }\n";

        private static string TypeWith(string route) =>
            "public class C\n{\n    int _n = 3;\n    volatile bool _stop;\n    public string Use() { if (_n < 0) return \"neg\"; " + CheckTwice + " return \"ok\"; }\n" + route + "}\n";

        private static void Concurrency(List<RouteRow> rows)
        {
            rows.Add(new RouteRow("thread/none-proving", Program(RunNew, TypeWith(string.Empty)), CheckTwice, Class1: true, Returned));
            rows.Add(new RouteRow(
                "thread/G2",
                Program(RunNew, TypeWith("    public void Start() { new Thread(() => { while (!_stop) { _n = -1; _n = 3; } }).Start(); }\n    public void Stop() { _stop = true; }\n")),
                CheckTwice,
                Class1: false,
                Returned));
            rows.Add(new RouteRow(
                "task/G2",
                Program(RunNew, TypeWith("    public void Start() { Task.Run(() => { while (!_stop) { _n = -1; _n = 3; } }); }\n    public void Stop() { _stop = true; }\n")),
                CheckTwice,
                Class1: false,
                Returned));
            rows.Add(new RouteRow(
                "fire-and-forget/G2",
                Program(RunNew, TypeWith("    async Task WriteAsync() { await Task.Yield(); while (!_stop) { _n = -1; _n = 3; await Task.Yield(); } }\n    public void Start() { _ = WriteAsync(); }\n    public void Stop() { _stop = true; }\n")),
                CheckTwice,
                Class1: false,
                Returned));
        }

        private static void ConcurrencyOfTasks(List<RouteRow> rows)
        {
            rows.Add(new RouteRow(
                "when-all/G2",
                Program(RunNew, TypeWith("    async Task WriteAsync() { await Task.Yield(); _n = -1; _n = 3; }\n    async Task CheckAsync() { await Task.Yield(); }\n    public async Task Start() { var t1 = WriteAsync(); var t2 = CheckAsync(); await Task.WhenAll(t1, t2); }\n")),
                CheckTwice,
                Class1: false,
                Returned));
            rows.Add(new RouteRow(
                "awaited-in-order/none-proving",
                Program(RunNew, TypeWith("    async Task WriteAsync() { await Task.Yield(); _n = -1; _n = 3; }\n    async Task CheckAsync() { await Task.Yield(); }\n    public async Task Start() { await WriteAsync(); await CheckAsync(); }\n")),
                CheckTwice,
                Class1: true,
                Returned));
            rows.Add(new RouteRow(
                "stored-task/G2",
                Program(RunNew, TypeWith("    Task? _pending;\n    async Task WriteAsync() { await Task.Yield(); _n = -1; _n = 3; }\n    public void Start() { _pending = WriteAsync(); }\n")),
                CheckTwice,
                Class1: false,
                Returned));
            rows.Add(new RouteRow(
                "task-null/G2",
                Program(
                    "    public static string Run() { return new C().Use(); }\n",
                    "public class C\n{\n    string? _f = \"a\";\n    public string Use() { if (_f is null) return \"neg\"; if (_f is null) " + Throw + " return \"ok\"; }\n    public void Start() { Task.Run(() => _f = null!); }\n}\n"),
                "if (_f is null) " + Throw,
                Class1: false,
                Returned));
            rows.Add(new RouteRow(
                "task-null/none-proving",
                Program(
                    "    public static string Run() { return new C().Use(); }\n",
                    "public class C\n{\n    string? _f = \"a\";\n    public string Use() { if (_f is null) return \"neg\"; if (_f is null) " + Throw + " return \"ok\"; }\n}\n"),
                "if (_f is null) " + Throw,
                Class1: true,
                Returned));
            rows.Add(new RouteRow(
                "unresolved-delegate/G3-proves",
                Program(RunNew, TypeWith("    public void Start(Action work) { Task.Run(work); }\n    public void Poke() { _n = -1; _n = 3; }\n")),
                CheckTwice,
                Class1: false,
                Returned,
                InfoRoute: "thread or task start"));
            rows.Add(new RouteRow(
                "unresolved-delegate/G3-not-proving",
                Program(
                    "    public static string Run() { return new C().Use(); }\n",
                    "public class C\n{\n    int _n = 3;\n    public string Use() { " + CheckTwice + " return \"ok\"; }\n    public void Start(Action work) { Task.Run(work); }\n    public void Poke() { _n = -1; _n = 3; }\n}\n"),
                CheckTwice,
                Class1: false,
                null));
        }

        private static void Library(List<RouteRow> rows)
        {
            const string Guard = "if (_n < 0) " + Throw;
            const string Library = "public class C\n{\n    int _n = 3;\n    public void Set(int v) { _n = v; }\n    public string Get() { if (_n < 0) return \"neg\"; " + Guard + " return \"ok\"; }\n}\n";
            const string Run = "    public static string Run() { return new C().Get(); }\n";
            rows.Add(new RouteRow("library-entry/none-proving", Program(Run, Library), Guard, Class1: true, Returned));
            rows.Add(new RouteRow("library-entry/G2", Program(Run, Library), Guard, Class1: false, Returned, Options: Packable));
            const string Timer = "public class C\n{\n    int _n = 3;\n    public string Get() { if (_n < 0) return \"neg\"; " + Guard + " return \"ok\"; }\n    public void Start() { var t = new System.Timers.Timer(1); t.Elapsed += (_, _) => { _n = _n == -1 ? 1 : -1; }; t.Start(); }\n}\n";
            const string NoTimer = "public class C\n{\n    int _n = 3;\n    public string Get() { if (_n < 0) return \"neg\"; " + Guard + " return \"ok\"; }\n    public void Start() { var t = new System.Timers.Timer(1); t.Start(); }\n}\n";
            rows.Add(new RouteRow("timer-callback/none-proving", Program(Run, NoTimer), Guard, Class1: true, Returned));
            rows.Add(new RouteRow("timer-callback/G2", Program(Run, Timer), Guard, Class1: false, Returned));
            const string Hosted = "public class C : IDisposable\n{\n    int _n = 3;\n    public string Get() { if (_n < 0) return \"neg\"; " + Guard + " return \"ok\"; }\n    public void Dispose() { _n = -1; _n = 3; }\n}\n";
            const string Plain = "public class C\n{\n    int _n = 3;\n    public string Get() { if (_n < 0) return \"neg\"; " + Guard + " return \"ok\"; }\n    public void Dispose() { _n = -1; _n = 3; }\n}\n";
            rows.Add(new RouteRow("framework-override/none-proving", Program(Run, Plain), Guard, Class1: true, Returned));
            rows.Add(new RouteRow("framework-override/G2", Program(Run, Hosted), Guard, Class1: false, Returned));
        }

        // Q1: a contract on a member a route reaches is no fact: reflection bypasses the check of the source callers.
        private static void Contracts(List<RouteRow> rows)
        {
            const string Declared = "using UnnecessaryGuardGuard;\n" + UnnecessaryGuardGuard.Tests.Contracts.ContractTestSupport.Attributes;
            const string Ranged = "    static string M([InRange(0, 10)] int x) { " + IntGuard + " return \"ok\"; }\n";
            rows.Add(new RouteRow("contract/none-proving", Program(Ranged + "    public static string Run() { return M(3); }\n", Declared), IntGuard, Class1: true, Returned));
            rows.Add(new RouteRow(
                "contract/G1-breaking",
                Program(Ranged + "    public static string Run() { M(3); return (string)typeof(Entry).GetMethod(\"M\", " + NonPublicStatic + ")!.Invoke(null, new object?[] { -1 })!; }\n", Declared),
                IntGuard,
                Class1: false,
                Threw));
            rows.Add(new RouteRow(
                "contract/G2",
                Program(Ranged + "    public static string Run(object?[] args) { M(3); return (string)typeof(Entry).GetMethod(\"M\", " + NonPublicStatic + ")!.Invoke(null, args)!; }\n", Declared),
                IntGuard,
                Class1: false,
                Threw,
                e => new object?[] { new object?[] { -1 } }));
        }

        // Grade 3 when the callers do not prove the guard: the route is unresolved, no Class 1 and no Info.
        private static void NotProving(List<RouteRow> rows)
        {
            const string Guard = "if (N < 0) " + Throw;
            const string Dto = "public class C\n{\n    public int N { get; init; }\n    public C(int n) { N = n; }\n    public string Use() { " + Guard + " return \"ok\"; }\n}\n";
            rows.Add(new RouteRow(
                "deserialization-int/G3-not-proving",
                Program("    public static string Run(Type t, int n) { new C(n); var c = (C)JsonSerializer.Deserialize(\"{\\\"N\\\":-1}\", t)!; return c.Use(); }\n", Dto),
                Guard,
                Class1: false,
                null));
            const string PointerGuard = "if (_n < 0) " + Throw;
            rows.Add(new RouteRow(
                "pointer-parameter/G3-not-proving",
                Program(
                    "    public static unsafe string Run(int n) { var c = new C(n); fixed (int* p = &c.Dummy) c.Write(p); return c.Use(); }\n",
                    "public unsafe class C\n{\n    public int Dummy;\n    readonly int _n;\n    public C(int n) { _n = n; }\n    public string Use() { " + PointerGuard + " return \"ok\"; }\n    public void Write(int* p) { *p = -1; }\n}\n"),
                PointerGuard,
                Class1: false,
                null));
        }

        // Rulings of 13 Dec: PLINQ raced against its sequential twin, a returned task started by its caller, Y through a nested method.
        private static void Followups(List<RouteRow> rows)
        {
            string with(string route) => "public class C\n{\n    int _n = 3;\n    public string Use() { if (_n < 0) return \"neg\"; " + CheckTwice + " return \"ok\"; }\n" + route + "}\n";
            rows.Add(new RouteRow(
                "parallel-linq/race",
                Program(RunNew, with("    public void Start(int[] items) { items.AsParallel().ForAll(x => { _n = -1; _n = 3; }); }\n")),
                CheckTwice,
                Class1: false,
                Returned));
            rows.Add(new RouteRow(
                "sequential-foreach/race",
                Program(RunNew, with("    public void Start(int[] items) { items.ToList().ForEach(x => { _n = -1; _n = 3; }); }\n")),
                CheckTwice,
                Class1: true,
                Returned));
            const string Write = "    async Task WriteAsync() { await Task.Yield(); _n = -1; _n = 3; }\n    Task Wrapper() => WriteAsync();\n";
            rows.Add(new RouteRow("returned-task/none-proving", Program(RunNew, with(Write + "    public async Task Start() { await Wrapper(); }\n")), CheckTwice, Class1: true, Returned));
            rows.Add(new RouteRow("returned-task/G2", Program(RunNew, with(Write + "    public void Start() { Wrapper(); }\n")), CheckTwice, Class1: false, Returned));

            // The unresolved start is met only through the facts of a callee: the callee's argument is proved from a field the caller reads twice.
            const string Callee = "if (x < 0) " + Throw;
            string nested(string start) =>
                "public class C\n{\n    int _n = 3;\n    string Callee(int x) { " + Callee + " return \"ok\"; }\n    public string Caller() { if (_n < 0) return \"neg\"; return Callee(_n); }\n"
                + start + "    public void Poke() { _n = -1; _n = 3; }\n}\n";
            const string RunCaller = "    public static string Run() { return new C().Caller(); }\n";
            rows.Add(new RouteRow("nested-shared/none-proving", Program(RunCaller, nested(string.Empty)), Callee, Class1: true, Returned));
            rows.Add(new RouteRow(
                "nested-shared/G3-proves",
                Program(RunCaller, nested("    public void Start(Action work) { Task.Run(work); }\n")),
                Callee,
                Class1: false,
                Returned,
                InfoRoute: "thread or task start"));
        }

        // A public non-readonly field of a packable library is written by its consumers: no source write is needed to make it shared.
        private static void OutsideWrite(List<RouteRow> rows)
        {
            const string Check = "if (N < 0) " + Throw;
            const string Type = "public class C\n{\n    public int N = 3;\n    public string Use(Action a) { a(); if (N < 0) return \"neg\"; " + Check + " return \"ok\"; }\n}\n";
            const string Run = "    public static string Run() { return new C().Use(() => { }); }\n";
            rows.Add(new RouteRow("outside-write/none-proving", Program(Run, Type), Check, Class1: true, Returned));
            rows.Add(new RouteRow("outside-write/G2", Program(Run, Type), Check, Class1: false, Returned, Options: Packable));
        }

        private static void Unsafe(List<RouteRow> rows)
        {
            const string Guard = "if (_n < 0) " + Throw;
            string type(string route) => "public unsafe class C\n{\n    readonly int _n;\n    public C() { _n = 3; }\n    public string Use() { " + Guard + " return \"ok\"; }\n" + route + "}\n";
            const string Run = "    public static string Run() { var c = new C(); c.Write(); return c.Use(); }\n";
            rows.Add(new RouteRow("unsafe-pointer/none-proving", Program("    public static string Run() { return new C().Use(); }\n", type(string.Empty)), Guard, Class1: true, Returned));
            rows.Add(new RouteRow("unsafe-pointer/G1-breaking", Program(Run, type("    public void Write() { fixed (int* p = &_n) *p = -1; }\n")), Guard, Class1: false, Threw));
            rows.Add(new RouteRow("unsafe-class/G1-breaking", Program(Run, type("    public void Write() { Unsafe.AsRef(in _n) = -1; }\n")), Guard, Class1: false, Threw));
            rows.Add(new RouteRow("memory-marshal/G1-breaking", Program(Run, type("    public void Write() { MemoryMarshal.CreateSpan(ref Unsafe.AsRef(in _n), 1)[0] = -1; }\n")), Guard, Class1: false, Threw));
            rows.Add(new RouteRow(
                "pinvoke/G2",
                Program(Run, type("    [DllImport(\"libc\")] static extern IntPtr memset(int* dst, int c, nuint n);\n    public void Write() { fixed (int* p = &_n) memset(p, 0xFF, 4); }\n")),
                Guard,
                Class1: false,
                OperatingSystem.IsLinux() ? Threw : null));
            rows.Add(new RouteRow(
                "pointer-parameter/G3-proves",
                Program(
                    "    public static unsafe string Run() { var c = new C(); fixed (int* p = &c.Dummy) c.Write(p); return c.Use(); }\n",
                    "public unsafe class C\n{\n    public int Dummy;\n    readonly int _n;\n    public C() { _n = 3; }\n    public string Use() { " + Guard + " return \"ok\"; }\n    public void Write(int* p) { *p = -1; }\n}\n"),
                Guard,
                Class1: false,
                null,
                InfoRoute: "unsafe write"));

            // A native callback: the method can be called with any argument; analysis only.
            const string NativeGuard = "if (x < 0) " + Throw;
            const string Callback = "public delegate void Callback(int x);\n";
            rows.Add(new RouteRow(
                "native-callback/none-proving",
                Program("    static void M(int x) { " + NativeGuard + " }\n    public static string Run() { M(3); return \"ok\"; }\n", Callback),
                NativeGuard,
                Class1: true,
                Returned));
            rows.Add(new RouteRow(
                "native-callback/G2",
                Program("    static void M(int x) { " + NativeGuard + " }\n    public static string Run() { M(3); return Marshal.GetFunctionPointerForDelegate<Callback>(M) == IntPtr.Zero ? \"zero\" : \"ok\"; }\n", Callback),
                NativeGuard,
                Class1: false,
                Returned));
        }
    }
}
