using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>The routes the code has that can break a caller or write fact: what each group of the route rule finds, by itself.</summary>
    [Trait("Area", "BreakRoutes")]
    public sealed class BreakRoutesTests
    {
        private const string Usings = "using System;\nusing System.Collections.Generic;\nusing System.Linq;\nusing System.Reflection;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.InteropServices;\nusing System.Runtime.Serialization;\nusing System.Text.Json;\nusing System.Threading;\nusing System.Threading.Tasks;\n";

        private sealed class Probe
        {
            public Probe(string source, bool packable)
            {
                Compilation = AnalyzerHarness.Compile(new HarnessOptions { IsPackable = packable }, Usings + source);
                Assert.Empty(AnalyzerHarness.CompilerErrors(Compilation));
                Routes = new CompilationFacts(Compilation, packable).GetCallIndex().Routes;
            }

            public CSharpCompilation Compilation { get; }

            public BreakRoutes Routes { get; }

            public INamedTypeSymbol Type(string name) => Compilation.GetTypeByMetadataName(name)!;

            public IParameterSymbol Parameter(string type, string method, int ordinal = 0) =>
                Type(type).GetMembers(method).OfType<IMethodSymbol>().First().Parameters[ordinal];

            public IFieldSymbol Field(string type, string name) => Type(type).GetMembers(name).OfType<IFieldSymbol>().First();
        }

        private static Probe Compile(string source, bool packable = false) => new(source, packable);

        // Code outside the compilation may call a comparer on several threads at once, and D makes B's Compare one.
        private const string Comparing =
            "internal class B { private int _n; public int Compare(string? x, string? y) { _n = x == null ? 0 : 1; return _n; } } "
            + "public static class C { public static int Run() => new B().Compare(\"a\", \"b\"); } ";

        [Fact]
        public void AMethodThatADerivedClassGivesToAnOutsideInterfaceIsAnEntry()
        {
            var probe = Compile(Comparing + "internal sealed class D : B, IComparer<string> { }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("B", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void WithoutThatInterfaceTheMethodIsNoEntry()
        {
            var probe = Compile(Comparing + "internal sealed class D : B { }");
            Assert.False(probe.Routes.IsSharedResolved(probe.Field("B", "_n"), RouteMode.Strict));
        }

        // Reflection.

        [Fact]
        public void ReflectionByConstantNameReachesThatMethodWithItsValue()
        {
            var probe = Compile("public class C { static void M(int x) { } static void Other(int y) { } public static void Run() { typeof(C).GetMethod(\"M\", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object?[] { -1 }); } }");
            var edge = Assert.Single(probe.Routes.EdgesOf(probe.Parameter("C", "M")));
            Assert.NotNull(edge.Value);
            Assert.Equal("-1", edge.Value!.Expression.Syntax.ToString());
            Assert.Empty(probe.Routes.EdgesOf(probe.Parameter("C", "Other")));
            Assert.Empty(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
        }

        [Fact]
        public void ReflectionByAnArrayThatIsNotBuiltInPlaceHasNoKnownValue()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run(object?[] args) { typeof(C).GetMethod(\"M\", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, args); } }");
            var edge = Assert.Single(probe.Routes.EdgesOf(probe.Parameter("C", "M")));
            Assert.Null(edge.Value);
        }

        [Fact]
        public void ReflectionByANameThatIsNotConstantIsUnresolvedForTheTypeOnly()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run(string[] args) { typeof(C).GetMethod(args[0], BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object?[] { 3 }); } } public class D { static void N(int y) { } }");
            Assert.Empty(probe.Routes.EdgesOf(probe.Parameter("C", "M")));
            var site = Assert.Single(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
            Assert.Equal(RouteKind.Reflection, site.Kind);
            Assert.Empty(probe.Routes.UnresolvedSitesOf(probe.Parameter("D", "N")));
        }

        [Fact]
        public void PluralReflectionIsUnresolvedForTheType()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run() { foreach (var m in typeof(C).GetMethods(BindingFlags.NonPublic | BindingFlags.Static)) { m.Invoke(null, new object?[] { 3 }); } } }");
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
        }

        [Fact]
        public void ReflectionOnFieldsGivesTheWrittenValue()
        {
            var probe = Compile("public class C { int _f = 3; public static void Run(C c) { typeof(C).GetField(\"_f\", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(c, -1); } }");
            var edge = Assert.Single(probe.Routes.EdgesOf(probe.Field("C", "_f")));
            Assert.Equal("-1", edge.Value!.Expression.Syntax.ToString());
        }

        [Fact]
        public void ReflectionOnATypeThatIsAVariableReachesEveryMember()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run(Type t) { t.GetMethod(\"M\"); } } public class D { int _f; static void N(int y) { } }");
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Parameter("D", "N")));
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Field("D", "_f")));
        }

        [Fact]
        public void GetTypeOfAnObjectReachesTheNamedMemberOfEveryType()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run(object o) { o.GetType().GetMethod(\"M\"); } } public class D { static void N(int y) { } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Parameter("C", "M")));
            Assert.Empty(probe.Routes.EdgesOf(probe.Parameter("D", "N")));
            Assert.Empty(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
        }

        [Fact]
        public void ActivatorGivesTheConstructorsTheirArguments()
        {
            var probe = Compile("public class C { public C(int x) { } public static void Run() { Activator.CreateInstance(typeof(C), -1); } }");
            var constructor = probe.Type("C").InstanceConstructors.Single(c => c.Parameters.Length == 1);
            var edge = Assert.Single(probe.Routes.EdgesOf(constructor.Parameters[0]));
            Assert.Equal("-1", edge.Value!.Expression.Syntax.ToString());
        }

        [Fact]
        public void DynamicReachesEverything()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run(dynamic d) { d.Foo(); } }");
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
        }

        [Fact]
        public void NoReflectionNoRoute()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run() { M(3); } }");
            Assert.Empty(probe.Routes.EdgesOf(probe.Parameter("C", "M")));
            Assert.Empty(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
        }

        // Deserialization and creation without a constructor.

        [Fact]
        public void JsonDeserializeOfATypeReachesItsFieldsAndConstructors()
        {
            var probe = Compile("public class C { public string Name = \"\"; public C(string name) { Name = name; } public static void Run() { JsonSerializer.Deserialize<C>(\"{}\"); } } public class D { public string Other = \"\"; }");
            Assert.Contains(probe.Type("C"), probe.Routes.Uninvited.Keys, SymbolEqualityComparer.Default);
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "Name")));
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Parameter("C", ".ctor")));
            Assert.Empty(probe.Routes.EdgesOf(probe.Field("D", "Other")));
        }

        [Fact]
        public void ADeserializerFillsTheTypesOfTheFieldsToo()
        {
            var probe = Compile("public class C { public E Inner = new E(); public static void Run() { JsonSerializer.Deserialize<C>(\"{}\"); } } public class E { public string Name = \"\"; }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("E", "Name")));
        }

        [Fact]
        public void ContractSerializerReadReachesTheTypeInItsConstructor()
        {
            var probe = Compile("public class C { public string Name = \"\"; public static void Run(System.Xml.XmlReader r) { new DataContractSerializer(typeof(C)).ReadObject(r); } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "Name")));
        }

        // Writing a DOM or building options makes no instance of C; what is not listed stays a route.
        [Theory]
        [InlineData("JsonDocument.Parse(\"{}\").Dispose();", false)]
        [InlineData("_ = new JsonSerializerOptions();", false)]
        [InlineData("_ = new JsonSerializerOptions().GetTypeInfo(typeof(C));", true)]
        [InlineData("_ = JsonDocument.Parse(\"{}\").RootElement.Deserialize<C>();", true)]
        public void AJsonMemberThatFillsNothingIsNoRoute(string statement, bool reached)
        {
            var probe = Compile("public class C { public string Name = \"\"; public static void Run() { " + statement + " } }");
            Assert.Equal(reached, probe.Routes.EdgesOf(probe.Field("C", "Name")).Count > 0 || probe.Routes.UnresolvedSitesOf(probe.Field("C", "Name")).Count > 0);
        }

        // Only a constructor writes _n, so a delegate that runs on the calling thread shares nothing; one that is started does.
        [Theory]
        [InlineData("SpinWait.SpinUntil(() => _n > 0);", false)]
        [InlineData("ExecutionContext.Run(ExecutionContext.Capture()!, _ => Console.WriteLine(_n), null);", false)]
        [InlineData("Task.Run(() => _n);", true)]
        [InlineData("ThreadPool.QueueUserWorkItem(_ => Console.WriteLine(_n));", true)]
        public void ADelegateThatRunsOnTheCallerIsNoStart(string statement, bool shared)
        {
            var probe = Compile("public class C { int _n; public C() { _n = 3; } public void Run() { " + statement + " } }");
            Assert.Equal(shared, probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void CreationWithoutAConstructorReachesTheType()
        {
            var probe = Compile("public class C { public string Name = \"\"; public static void Run() { RuntimeHelpers.GetUninitializedObject(typeof(C)); } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "Name")));
        }

        [Fact]
        public void ADeserializerOfAnUnknownTypeReachesEveryTypesInstanceMembers()
        {
            var probe = Compile("public class C { public string Name = \"\"; public static void Run(Type t) { JsonSerializer.Deserialize(\"{}\", t); } } public class D { public string Other = \"\"; public static string S = \"\"; }");
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Field("C", "Name")));
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Field("D", "Other")));
            Assert.Empty(probe.Routes.UnresolvedSitesOf(probe.Field("D", "S")));
        }

        [Fact]
        public void ATypeThatDeclaresItselfDeserializableIsReached()
        {
            var probe = Compile("[DataContract] public class C { [DataMember] public string Name = \"\"; } public class D { public string Other = \"\"; }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "Name")));
            Assert.Equal(RouteKind.DeclaredDeserializable, probe.Routes.EdgesOf(probe.Field("C", "Name"))[0].Site.Kind);
            Assert.Empty(probe.Routes.EdgesOf(probe.Field("D", "Other")));
        }

        [Fact]
        public void ATypeNamedInAnAttributeIsReached()
        {
            var probe = Compile("[System.Text.Json.Serialization.JsonSerializable(typeof(C))] public partial class Ctx { } public class C { public string Name = \"\"; }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "Name")));
        }

        // Threads, tasks, and callers from outside.

        [Fact]
        public void AThreadSharesTheFieldItWrites()
        {
            var probe = Compile("public class C { int _n = 3; int _other = 3; public int Run() { new Thread(() => _n = -1).Start(); return _n + _other; } }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
            Assert.False(probe.Routes.IsSharedResolved(probe.Field("C", "_other"), RouteMode.Strict));
        }

        [Fact]
        public void NoThreadNoSharedField()
        {
            var probe = Compile("public class C { int _n = 3; public int Run() { Action a = () => _n = -1; a(); return _n; } }");
            Assert.False(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void ATaskRunSharesTheFieldsOfItsDelegate()
        {
            var probe = Compile("public class C { string? _f = \"a\"; public void Run() { Task.Run(() => _f = null!); } public int Use() { return _f is null ? 0 : 1; } }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("C", "_f"), RouteMode.Strict));
        }

        [Fact]
        public void ADelegateIsFollowedThroughTheMethodsItCalls()
        {
            var probe = Compile("public class C { int _n = 3; void Write() { _n = -1; } public void Run() { new Thread(() => Write()).Start(); } public int Use() { return _n; } }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void AStartWhoseDelegateIsAParameterSharesEveryWrittenField()
        {
            var probe = Compile("public class C { int _n = 3; int _fixed = 3; public void Set() { _n = 4; } public void Run(Action work) { Task.Run(work); } public int Use() { return _n + _fixed; } }");
            Assert.NotEmpty(probe.Routes.SharedUnresolvedSitesOf(probe.Field("C", "_n")));
            Assert.Empty(probe.Routes.SharedUnresolvedSitesOf(probe.Field("C", "_fixed")));
        }

        [Fact]
        public void AnAsyncMethodCalledWithoutAwaitIsStarted()
        {
            var probe = Compile("public class C { int _n = 3; async Task WriteAsync() { await Task.Yield(); _n = -1; } public void Run() { _ = WriteAsync(); } public int Use() { return _n; } }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void TasksHeldInVariablesAndPassedToWhenAllAreStarted()
        {
            var probe = Compile("public class C { int _n = 3; async Task WriteAsync() { await Task.Yield(); _n = -1; } async Task CheckAsync() { await Task.Yield(); } public async Task Run() { var t1 = WriteAsync(); var t2 = CheckAsync(); await Task.WhenAll(t1, t2); } public int Use() { return _n; } }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void AwaitedTasksAreNotStarts()
        {
            var probe = Compile("public class C { int _n = 3; async Task WriteAsync() { await Task.Yield(); _n = -1; } async Task CheckAsync() { await Task.Yield(); } public async Task Run() { await WriteAsync(); await CheckAsync(); } public int Use() { return _n; } }");
            Assert.False(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void APublicMethodOfAPackableLibraryIsAnEntry()
        {
            const string Source = "public class C { int _n = 3; public void Set(int v) { _n = v; } public int Get() { return _n; } }";
            var packable = Compile(Source, packable: true);
            Assert.True(packable.Routes.IsSharedResolved(packable.Field("C", "_n"), RouteMode.Strict));
            Assert.False(packable.Routes.IsSharedResolved(packable.Field("C", "_n"), RouteMode.AssumeEntriesClosed));
            var application = Compile(Source);
            Assert.False(application.Routes.IsSharedResolved(application.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void ATimerCallbackIsAnEntry()
        {
            var probe = Compile("public class C { int _n = 3; public int Run() { var t = new System.Timers.Timer(1); t.Elapsed += (_, _) => _n = -1; return _n; } }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void AnOverrideOfAMemberOutsideTheCompilationIsAnEntry()
        {
            var probe = Compile("public class C : IDisposable { int _n = 3; public void Dispose() { _n = -1; } public int Use() { return _n; } }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void ALinqLambdaIsNotAnEntry()
        {
            var probe = Compile("public class C { int _n = 3; public int Run(int[] xs) { return xs.Select(x => _n = x).Count() + _n; } }");
            Assert.False(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        // Unsafe code and interop.

        [Fact]
        public void APointerWriteReachesTheFieldWhoseAddressWasTaken()
        {
            var probe = Compile("public unsafe class C { int _n = 3; int _other = 3; public void Run() { fixed (int* p = &_n) *p = -1; } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "_n")));
            Assert.Empty(probe.Routes.EdgesOf(probe.Field("C", "_other")));
        }

        [Fact]
        public void APointerWriteThroughAParameterReachesEveryField()
        {
            var probe = Compile("public unsafe class C { int _n = 3; public static void Run(int* p) { *p = -1; } }");
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Field("C", "_n")));
        }

        [Fact]
        public void TheUnsafeClassReachesTheFieldPassedToIt()
        {
            var probe = Compile("public class C { int _n = 3; int _other = 3; public void Run() { Unsafe.AsRef(in _n) = -1; } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "_n")));
            Assert.Empty(probe.Routes.EdgesOf(probe.Field("C", "_other")));
        }

        [Fact]
        public void MemoryMarshalReachesTheFieldPassedByRef()
        {
            var probe = Compile("public class C { int _n = 3; public void Run() { MemoryMarshal.CreateSpan(ref _n, 1)[0] = -1; } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "_n")));
        }

        [Fact]
        public void PInvokeReachesTheFieldPassedByRef()
        {
            var probe = Compile("public class C { int _n = 3; [DllImport(\"libc\")] static extern IntPtr memset(ref int dst, int c, nuint n); public void Run() { memset(ref _n, 0xFF, 4); } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("C", "_n")));
        }

        [Fact]
        public void ADelegateHandedToNativeCodeCanBeCalledWithAnyArgument()
        {
            var probe = Compile("public delegate void Callback(int x); public class C { static void M(int x) { } public void Run() { Marshal.GetFunctionPointerForDelegate<Callback>(M); } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Parameter("C", "M")));
        }

        // Amendments a to d, found by themselves.

        [Fact]
        public void ParallelLinqStartsItsDelegates()
        {
            var probe = Compile("public class C { int _n = 3; public int Run(int[] items) { items.AsParallel().ForAll(x => _n = -1); return _n; } }");
            Assert.True(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void SequentialListForEachIsNotAStart()
        {
            var probe = Compile("public class C { int _n = 3; public int Run(int[] items) { items.ToList().ForEach(x => _n = -1); return _n; } }");
            Assert.False(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void ExpressionTreesByNameAreReflection()
        {
            var probe = Compile("public class C { int _f = 3; public static void Run() { var p = System.Linq.Expressions.Expression.Parameter(typeof(C), \"p\"); var assign = System.Linq.Expressions.Expression.Assign(System.Linq.Expressions.Expression.Field(p, \"_f\"), System.Linq.Expressions.Expression.Constant(-1)); } }");
            var edge = Assert.Single(probe.Routes.EdgesOf(probe.Field("C", "_f")));
            Assert.Equal("-1", edge.Value!.Expression.Syntax.ToString());
        }

        [Fact]
        public void AnUnsafeAccessorIsARouteToTheNamedField()
        {
            var probe = Compile("public class C { int _n = 3; int _other = 3; [UnsafeAccessor(UnsafeAccessorKind.Field, Name = \"_n\")] static extern ref int N(C c); public static void Run(C c) { N(c) = -1; } }");
            var edge = Assert.Single(probe.Routes.EdgesOf(probe.Field("C", "_n")));
            Assert.Equal("-1", edge.Value!.Expression.Syntax.ToString());
            Assert.Empty(probe.Routes.EdgesOf(probe.Field("C", "_other")));
        }

        [Fact]
        public void ANameReachesEveryOverload()
        {
            var probe = Compile("public class C { static void M(int x) { } static void M(string s) { } public static void Run() { typeof(C).GetMethod(\"M\", BindingFlags.NonPublic | BindingFlags.Static); } }");
            var overloads = probe.Type("C").GetMembers("M").OfType<IMethodSymbol>().ToList();
            Assert.Equal(2, overloads.Count);
            Assert.All(overloads, overload => Assert.NotEmpty(probe.Routes.EdgesOf(overload.Parameters[0])));
        }

        [Fact]
        public void GetTypeOfABaseTypedVariableReachesTheDerivedType()
        {
            var probe = Compile("public class B { } public class Derived : B { void M(int x) { } } public class C { public static void Run(B b) { b.GetType().GetMethod(\"M\"); } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Parameter("Derived", "M")));
        }

        [Fact]
        public void GetTypeOfAnExposedTypeOfAPackableProjectIsUnresolved()
        {
            const string Source = "public class B { } public class Derived : B { void M(int x) { } } public class C { public static void Run(B b) { b.GetType().GetMethod(\"M\"); } }";
            var exposed = Compile(Source, packable: true);
            Assert.NotEmpty(exposed.Routes.UnresolvedSitesOf(exposed.Parameter("Derived", "M")));
            var closed = Compile(Source);
            Assert.Empty(closed.Routes.UnresolvedSitesOf(closed.Parameter("Derived", "M")));
        }

        [Fact]
        public void AnExpressionNodeOfAnExposedTypeOfAPackableProjectIsUnresolvedEvenWithAConstantName()
        {
            const string Source = "public class B { } public class Derived : B { void M(int x) { } } public class C { public static void Run(B b) { System.Linq.Expressions.Expression.Call(System.Linq.Expressions.Expression.Constant(b), \"M\", null, System.Linq.Expressions.Expression.Constant(-1)); } }";
            var exposed = Compile(Source, packable: true);
            Assert.NotEmpty(exposed.Routes.UnresolvedSitesOf(exposed.Parameter("Derived", "M")));
            var closed = Compile(Source);
            Assert.Empty(closed.Routes.UnresolvedSitesOf(closed.Parameter("Derived", "M")));
            Assert.NotEmpty(closed.Routes.EdgesOf(closed.Parameter("Derived", "M")));
        }

        // Pairs for the branches of the route finder that no row ran.

        [Fact]
        public void AwaitedThroughConfigureAwaitIsNotAStart()
        {
            var probe = Compile("public class C { int _n = 3; async Task WriteAsync() { await Task.Yield(); _n = -1; } async Task CheckAsync() { await Task.Yield(); } public async Task Run() { await WriteAsync().ConfigureAwait(false); await CheckAsync().ConfigureAwait(false); } public int Use() { return _n; } }");
            Assert.False(probe.Routes.IsSharedResolved(probe.Field("C", "_n"), RouteMode.Strict));
        }

        [Fact]
        public void AnyOtherMemberOfTypeReachesEveryMemberOfThatType()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run(object o) { typeof(C).IsInstanceOfType(o); } } public class D { static void N(int y) { } }");
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
            Assert.Empty(probe.Routes.UnresolvedSitesOf(probe.Parameter("D", "N")));
        }

        [Fact]
        public void AnEventLookupReachesNoParameterOrField()
        {
            var probe = Compile("public class C { static void M(int x) { } public event Action? E; public static void Run() { typeof(C).GetEvent(\"E\"); } }");
            Assert.Empty(probe.Routes.UnresolvedSitesOf(probe.Parameter("C", "M")));
            Assert.Empty(probe.Routes.EdgesOf(probe.Parameter("C", "M")));
        }

        [Fact]
        public void AnEmptyArgumentArrayGivesTheParameterNoKnownValue()
        {
            var probe = Compile("public class C { static void M(int x) { } public static void Run() { typeof(C).GetMethod(\"M\", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object?[0]); } }");
            Assert.Null(Assert.Single(probe.Routes.EdgesOf(probe.Parameter("C", "M"))).Value);
        }

        [Fact]
        public void AnUnsafeAccessorToAMethodGivesItsParametersTheCallSitesArguments()
        {
            var probe = Compile("public class C { void M(int x) { } void Other(int y) { } } public static class A { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = \"M\")] static extern void Call(C c, int x); public static void Run(C c) { Call(c, -1); } }");
            var edge = Assert.Single(probe.Routes.EdgesOf(probe.Parameter("C", "M")));
            Assert.Equal("-1", edge.Value!.Expression.Syntax.ToString());
            Assert.Empty(probe.Routes.EdgesOf(probe.Parameter("C", "Other")));
        }

        [Fact]
        public void AnExpressionNodeWithoutANameIsNoRouteByName()
        {
            var probe = Compile("public class C { int _f = 3; public static void Run() { System.Linq.Expressions.Expression.Field(System.Linq.Expressions.Expression.Constant(new C()), typeof(C).GetField(\"_f\", BindingFlags.NonPublic | BindingFlags.Instance)!); } }");
            Assert.Single(probe.Routes.EdgesOf(probe.Field("C", "_f")));
        }

        [Fact]
        public void AStructPassedByRefToNativeCodeReachesItsFields()
        {
            var probe = Compile("public struct S { public int A; } public class C { S _s; int _n = 3; [DllImport(\"libc\")] static extern IntPtr memset(ref S s, int c, nuint n); public void Run() { memset(ref _s, 0, 4); } }");
            Assert.NotEmpty(probe.Routes.EdgesOf(probe.Field("S", "A")));
            Assert.Empty(probe.Routes.EdgesOf(probe.Field("C", "_n")));
        }

        [Fact]
        public void APointerHandedToNativeCodeThatPointsNowhereKnownReachesEveryField()
        {
            var probe = Compile("public unsafe class C { int _n = 3; [DllImport(\"libc\")] static extern IntPtr memset(int* p, int c, nuint n); public void Run(int* p) { memset(p, 0, 4); } }");
            Assert.NotEmpty(probe.Routes.UnresolvedSitesOf(probe.Field("C", "_n")));
        }
    }
}
