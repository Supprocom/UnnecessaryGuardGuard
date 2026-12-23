using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Typing;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>A field or auto-property nothing sets holds its default, so a check only another value could pass is dead; and the twins.</summary>
    public sealed class NeverSetMemberTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string Property = "internal int Position { get; set; }";

        private const string Field = "internal int Position;";

        [Theory]
        [InlineData("private", Property, "", true)]
        [InlineData("internal", Property, "", true)]
        [InlineData("private", Field, "", true)]
        // An internal member of a public class is no more open than one of a private class; a public member of a public one is.
        [InlineData("public", Property, "", true)]
        [InlineData("public", Field, "", true)]
        [InlineData("internal", "public int Position { get; set; }", "", true)]
        [InlineData("public", "public int Position { get; set; }", "", false)]
        [InlineData("public", "public int Position;", "", false)]
        [InlineData("private", Property, "r.Position = 5;", false)]
        [InlineData("private", Property, "r.Position++;", false)]
        [InlineData("private", Property, "r.Position += 2;", false)]
        [InlineData("private", Property, "(r.Position, _) = (5, 0);", false)]
        [InlineData("private", Property, "r = new R { Position = 3 };", false)]
        [InlineData("private", Field, "Set(out r.Position);", false)]
        [InlineData("private", Field, "Bump(ref r.Position);", false)]
        [InlineData("private", Field, "ref int alias = ref r.Position; alias = 5;", false)]
        public async Task ANeverSetMemberIsZero(string accessibility, string member, string write, bool unneeded)
        {
            string source = "public static class P { " + accessibility + " sealed class R { " + member + " } "
                + "private static void Set(out int v) => v = 5; private static void Bump(ref int v) => v++; "
                + "public static int Read() { var r = new R(); " + write + " if (r.Position > 0) { return r.Position; } return -1; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        // [InternalsVisibleTo] lets another assembly set the internal member.
        [Theory]
        [InlineData(Property)]
        [InlineData(Field)]
        public async Task AnInternalMemberAnotherAssemblyIsLetIntoIsUnknown(string member)
        {
            string source = "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"Other\")] public static class P { public sealed class R { "
                + member + " } public static int Read() { var r = new R(); if (r.Position > 0) { return r.Position; } return -1; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        // Something other than the code UGG reads sets the field here, so the check is covered only while it holds 0.
        [Theory]
        // JSON into a private [JsonInclude] field
        [InlineData(
            "",
            """
            internal sealed class T { [JsonInclude] private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(string j) => JsonSerializer.Deserialize<T>(j)!.Next(); }
            """,
            "_size")]
        // JSON into a public field with IncludeFields
        [InlineData(
            "",
            """
            internal sealed class T { public int Size; public int Next() { int n = Size == 0 ? 4 : checked(Size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(string j) => JsonSerializer.Deserialize<T>(j, new JsonSerializerOptions { IncludeFields = true })!.Next(); }
            """,
            "Size")]
        // MemoryMarshal.Read
        [InlineData(
            "",
            """
            internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(byte[] b) => MemoryMarshal.Read<T>(b).Next(); }
            """,
            "_size")]
        // MemoryMarshal.Cast
        [InlineData(
            "",
            """
            internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(ReadOnlySpan<byte> b) => MemoryMarshal.Cast<byte, T>(b)[0].Next(); }
            """,
            "_size")]
        // pointer cast
        [InlineData(
            "",
            """
            internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static unsafe class U { public static int Run(byte* b) => ((T*)b)->Next(); }
            """,
            "_size")]
        // Unsafe.As
        [InlineData(
            "",
            """
            internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(ref byte b) => Unsafe.As<byte, T>(ref b).Next(); }
            """,
            "_size")]
        // ref property
        [InlineData(
            "",
            """
            internal sealed class T { private int _size; public ref int Slot => ref _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(int v) { var t = new T(); t.Slot = v; return t.Next(); } }
            """,
            "_size")]
        // [UnsafeAccessor]
        [InlineData(
            "",
            """
            internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_size")] private static extern ref int Size(T t); public static int Run(int v) { var t = new T(); Size(t) = v; return t.Next(); } }
            """,
            "_size")]
        // public field of a public class
        [InlineData(
            "",
            """
            public sealed class T { public int Size; public int Next() { int n = Size == 0 ? 4 : checked(Size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            """,
            "Size")]
        // protected field
        [InlineData(
            "",
            """
            public class T { protected int Size; public int Next() { int n = Size == 0 ? 4 : checked(Size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            """,
            "Size")]
        // internal field with a friend assembly
        [InlineData(
            "[assembly: InternalsVisibleTo(\"Tests\")]",
            """
            internal sealed class T { internal int Size; public int Next() { int n = Size == 0 ? 4 : checked(Size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            """,
            "Size")]
        // Interlocked.Add
        [InlineData(
            "",
            """
            internal sealed class T { private int _size; public void Grow(int by) => Interlocked.Add(ref _size, by); public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(int v) { var t = new T(); t.Grow(v); return t.Next(); } }
            """,
            "_size")]
        // reflection
        [InlineData(
            "",
            """
            internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(int v) { var t = new T(); typeof(T).GetField("_size", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(t, v); return t.Next(); } }
            """,
            "_size")]
        // native ref struct
        [InlineData(
            "",
            """
            internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { [DllImport("native")] private static extern void Fill(ref T t); public static int Run() { T t = default; Fill(ref t); return t.Next(); } }
            """,
            "_size")]
        // native out struct
        [InlineData(
            "",
            """
            internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { [DllImport("native")] private static extern void Fill(out T t); public static int Run() { Fill(out T t); return t.Next(); } }
            """,
            "_size")]
        // native [Out] class
        [InlineData(
            "",
            """
            [StructLayout(LayoutKind.Sequential)] internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { [DllImport("native")] private static extern void Fill([Out] T t); public static int Run() { var t = new T(); Fill(t); return t.Next(); } }
            """,
            "_size")]
        // Marshal.PtrToStructure
        [InlineData(
            "",
            """
            [StructLayout(LayoutKind.Sequential)] internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(IntPtr p) { var t = new T(); Marshal.PtrToStructure(p, t); return t.Next(); } }
            """,
            "_size")]
        // explicit-layout union
        [InlineData(
            "",
            """
            [StructLayout(LayoutKind.Explicit)] internal struct T { [FieldOffset(0)] private int _size; [FieldOffset(0)] public float Value; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(float v) { T t = default; t.Value = v; return t.Next(); } }
            """,
            "_size")]
        // inline array
        [InlineData(
            "",
            """
            [InlineArray(8)] internal struct T { private int _size; public readonly int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
             if (n > 1024)
             throw new InvalidOperationException("x"); return n; } }
            public static class U { public static int Run(int v) { T t = default; t[0] = v; return t.Next(); } }
            """,
            "_size")]
        public async Task AMemberSetSomeOtherWayKeepsItsCheck(string assemblyAttribute, string types, string field)
        {
            string source = "#nullable enable\nusing System;\nusing System.Reflection;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.InteropServices;\nusing System.Text.Json;\nusing System.Text.Json.Serialization;\nusing System.Threading;\n" + assemblyAttribute + "\nnamespace Unset;\n" + types;
            Assert.Empty(AnalyzerHarness.CompilerErrors(AnalyzerHarness.Compile(HarnessOptions.Default, source)));
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            var lines = source.Split('\n');
            var onTheCheck = diagnostics.Where(d => d.Location.IsInSource && lines[d.Location.GetLineSpan().StartLinePosition.Line].Contains("if (n > 1024)", StringComparison.Ordinal))
                .Select(d => (d.Id, Message: d.GetMessage(System.Globalization.CultureInfo.InvariantCulture))).ToList();
            Assert.DoesNotContain(onTheCheck, d => d.Message.Contains("never true", StringComparison.Ordinal)
                || d.Message.Contains("always true", StringComparison.Ordinal) || d.Message.Contains("Delete this check", StringComparison.Ordinal));
            Assert.Equal(("UGG1003", "'n > 1024' is covered when " + field + " is 0, and needed when " + field + " is not 0."), Assert.Single(onTheCheck));
        }

        [Theory]
        // An accessor with a body returns what it computes.
        [InlineData("internal sealed class R { internal int Position { get => System.Environment.TickCount + field; set; } }", "")]
        [InlineData("internal sealed class R { internal int Position { get => System.Environment.TickCount; set => field = value; } }", "")]
        // A derived class gives an interface's setter to the property.
        [InlineData(
            "internal interface I { int Position { get; set; } } internal class R { public int Position { get; set; } } internal sealed class D : R, I { }",
            "I i = new D(); i.Position = 5; R read = (R)i;")]
        // A derived class is what gets deserialized, or activated by name.
        [InlineData(
            "internal class R { public int Position { get; set; } } internal sealed class D : R { }",
            "R read = System.Text.Json.JsonSerializer.Deserialize<D>(\"{}\")!;")]
        // A ref extension method writes its receiver with no ref at the call.
        [InlineData(
            "internal sealed class R { internal int Position; } internal static class X { internal static void Bump(this ref int v) => v++; }",
            "r.Position.Bump();")]
        [InlineData(
            "internal sealed class R { internal int Position; } internal static class X { extension(ref int v) { internal void Bump() => v++; } }",
            "r.Position.Bump();")]
        [InlineData("internal sealed class R { internal int Position; }", "System.TypedReference t = __makeref(r.Position); __refvalue(t, int) = 5;")]
        [InlineData("internal sealed class R { internal int Position; }", "dynamic d = r; d.Position = 5;")]
        public async Task AMemberWrittenUnseenIsUnknown(string types, string write)
        {
            string source = types + " internal static class P { public static int Read() { var r = new R(); " + write
                + " var seen = " + (write.Contains("read", StringComparison.Ordinal) ? "read" : "r") + "; if (seen.Position > 0) { return seen.Position; } return -1; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        [Fact]
        public async Task AStaticMemberReadByAnEarlierInitializerIsNotItsOwnInitialValue()
        {
            const string Source = "internal static class P { private static readonly int First = Read(); private static int _limit = 5; "
                + "private static int Read() { if (_limit == 0) { return 1; } return First; } public static int Get() => First; }";
            var diagnostics = await AnalyzerHarness.RunAsync(Source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        private const string Host = "namespace Lib { public class Component { } public class Cache<T> { public T Value => default!; } "
            + "public static class Host { public static void Configure<T>() { } public static T Get<T>() => default!; public static void Bind(object target) { } "
            + "public static object Make() => new(); public static void Map(string route, System.Delegate handler) { } } }";

        private const string Settings = "internal sealed class R { internal int Position { get; set; } } ";

        private const string Check = "if (r.Position > 0) { return r.Position; } return -1;";

        // A framework fills the class, with or without a call that names it.
        [Theory]
        [InlineData(Settings + "internal static class P { public static int Read() { Lib.Host.Configure<R>(); var r = new R(); " + Check + " } }")]
        [InlineData(Settings + "internal static class P { public static int Read() { var r = Lib.Host.Get<R>(); " + Check + " } }")]
        [InlineData(Settings + "internal static class P { public static int Read() { var r = new R(); Lib.Host.Bind(r); " + Check + " } }")]
        [InlineData(Settings + "internal static class P { public static int Read() { var r = new Lib.Cache<R>().Value; " + Check + " } }")]
        [InlineData(Settings + "internal sealed class Controller { public int Act(R r) { " + Check + " } }")]
        [InlineData(Settings + "internal static class P { public static void Map() => Lib.Host.Map(\"/\", (R r) => { " + Check + " }); }")]
        [InlineData(Settings + "internal sealed class Outer { internal R[] Inner { get; set; } = { new R() }; } internal static class P { "
            + "public static int Read() { Lib.Host.Configure<Outer>(); var r = new R(); " + Check + " } }")]
        [InlineData("internal sealed class R : Lib.Component { internal int Position { get; set; } } "
            + "internal static class P { public static int Read() { var r = new R(); " + Check + " } }")]
        // Cast from what the program didn't declare, and a lambda that lost its signature.
        [InlineData(Settings + "internal static class P { public static int Read() { var made = (R)Lib.Host.Make(); var r = new R(); " + Check + " } }")]
        [InlineData(Settings + "internal static class P { public static int Read() { var made = Lib.Host.Make() as R; var r = new R(); " + Check + " } }")]
        [InlineData(Settings + "internal static class P { public static int Read() { var made = Lib.Host.Make() is R other; var r = new R(); " + Check + " } }")]
        [InlineData(Settings + "internal static class P { private static T As<T>() => (T)Lib.Host.Make(); "
            + "public static int Read() { var made = As<R>(); var r = new R(); " + Check + " } }")]
        [InlineData(Settings + "internal static class P { public static void Map() { System.Delegate handler = (R r) => { " + Check + " }; Lib.Host.Map(\"/\", handler); } }")]
        [InlineData(Settings + "internal static class P { public static void Map() { object handler = (R r) => { " + Check + " }; Lib.Host.Map(\"/\", (System.Delegate)handler); } }")]
        // The address of one field, or a ref handed to Unsafe, reaches the fields beside it.
        [InlineData("internal sealed class R { internal int First; internal int Position; } internal static class P { public static unsafe int Read() { var r = new R(); "
            + "fixed (int* at = &r.First) { at[1] = 5; } " + Check + " } }")]
        [InlineData("internal sealed class R { internal int First; internal int Position; } internal static class P { public static int Read() { var r = new R(); "
            + "System.Runtime.CompilerServices.Unsafe.Add(ref r.First, 1) = 5; " + Check + " } }")]
        // The type arguments of the types around a nested generic one.
        [InlineData(Settings + "internal static class Outer<T> { internal static class Inner { internal static T As() => (T)Lib.Host.Make(); } } "
            + "internal static class P { public static int Read() { var made = Outer<R>.Inner.As(); var r = new R(); " + Check + " } }")]
        public async Task AMemberAFrameworkFillsIsUnknown(string source)
        {
            var options = new HarnessOptions { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Host", Host) } };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        [Fact]
        public async Task AClassOnlyTheProgramCreatesHoldsItsDefault()
        {
            const string Source = Settings + "internal static class P { private static int Act(R r) { " + Check + " } public static int Read() => Act(new R()); }";
            var diagnostics = await AnalyzerHarness.RunAsync(Source).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        // A library raises its events with objects it made. The program's own event is raised only with objects the program made.
        [Theory]
        [InlineData("Lib.Events", false)]
        [InlineData("Own", true)]
        public async Task AHandlerOfALibrarysEventIsHandedItsArguments(string events, bool reported)
        {
            const string Library = "namespace Lib { public static class Events<T> { public static event System.Action<T>? Raised; "
                + "public static void Raise(T item) => Raised?.Invoke(item); } }";
            var options = new HarnessOptions { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Events", Library) } };
            string source = "#nullable enable\n" + Settings + "internal static class Own<T> { public static event System.Action<T>? Raised; } "
                + "internal static class P { public static int Read() { " + events + "<R>.Raised += item => { }; var r = new R(); " + Check + " } }";
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, source).ConfigureAwait(true);
            Assert.Equal(reported, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task AClassMarkupCanConstructIsUnknownWhereALoaderResolves(bool loader)
        {
            const string Loader = "namespace System.Windows.Markup { public static class XamlReader { } }";
            var options = new HarnessOptions { ExtraReferences = loader ? new[] { InMemoryLibrary.Build("Markup.Loader", Loader) } : Array.Empty<Microsoft.CodeAnalysis.MetadataReference>() };
            const string Source = Settings + "internal static class P { public static int Read() { var r = new R(); " + Check + " } }";
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Source).ConfigureAwait(true);
            Assert.Equal(!loader, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }

        [Fact]
        public async Task ACastInAnEqualsOverrideHandsNothingOver()
        {
            const string Source = "internal sealed class R { internal int Position { get; set; } "
                + "public override bool Equals(object? o) => o is R other && other.Position == Position; public override int GetHashCode() => 1; } "
                + "internal static class P { public static int Read() { var r = new R(); " + Check + " } }";
            var diagnostics = await AnalyzerHarness.RunAsync(Source).ConfigureAwait(true);
            Assert.Contains(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        // The same against the reference pack of ASP.NET the SDK ships, which counts as .NET but fills the program's objects.
        [Theory]
        [InlineData("public static void Map(Microsoft.AspNetCore.Routing.IEndpointRouteBuilder app) => "
            + "Microsoft.AspNetCore.Builder.EndpointRouteBuilderExtensions.MapPost(app, \"/\", (R r) => { " + Check + " });")]
        [InlineData("public static int Read(Microsoft.Extensions.DependencyInjection.IServiceCollection services, Microsoft.Extensions.Configuration.IConfiguration section) "
            + "{ Microsoft.Extensions.DependencyInjection.OptionsConfigurationServiceCollectionExtensions.Configure<R>(services, section); var r = new R(); " + Check + " }")]
        public async Task AMemberAspNetFillsIsUnknown(string member)
        {
            var runtime = System.IO.Path.GetDirectoryName(typeof(object).Assembly.Location)!;
            var packs = System.IO.Path.Combine(runtime, "..", "..", "..", "packs", "Microsoft.AspNetCore.App.Ref");
            var references = System.IO.Directory.GetDirectories(packs)
                .OrderByDescending(static version => version, StringComparer.Ordinal)
                .Select(static version => System.IO.Path.Combine(version, "ref", "net10.0"))
                .Where(System.IO.Directory.Exists)
                .Take(1)
                .SelectMany(static folder => System.IO.Directory.GetFiles(folder, "Microsoft.*.dll"))
                .Select(static file => (Microsoft.CodeAnalysis.MetadataReference)Microsoft.CodeAnalysis.MetadataReference.CreateFromFile(file))
                .ToArray();
            Assert.NotEmpty(references);
            var options = new HarnessOptions { ExtraReferences = references };
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Settings + "internal static class P { " + member + " }").ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        [Fact]
        public async Task AFinalizerCanReadANeverSetMemberBeforeItsInitializerRan()
        {
            const string Source = "internal sealed class R { private readonly int _first = System.Environment.TickCount; private int _limit = 5; "
                + "~R() { if (_limit == 0) { System.Console.WriteLine(_first); } } } internal static class P { public static object Make() => new R(); }";
            var diagnostics = await AnalyzerHarness.RunAsync(Source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        [Fact]
        public async Task AnEventInitializerWrites()
        {
            const string Source = "internal sealed class R { internal static int Position; } internal static class P { "
                + "private static event System.Action Changed = () => R.Position = 5; "
                + "public static int Read() { Changed(); if (R.Position > 0) { return R.Position; } return -1; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(Source).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, d => ErrorIds.Contains(d.Id, StringComparer.Ordinal));
        }

        [Theory]
        [InlineData("Lib.Mapper.Fill(r);", false)]
        [InlineData("r = Lib.Mapper.Make<R>();", false)]
        [InlineData("Lib.Mapper.Fill(typeof(R));", false)]
        [InlineData("Lib.Mapper.Fill(1);", true)]
        [InlineData("object o = r; Lib.Mapper.Fill(o);", false)]
        [InlineData("Lib.Mapper.Target = r;", false)]
        [InlineData("System.Console.WriteLine((object)r);", true)]
        public async Task ATypeGivenToALibraryCanBeFilledByIt(string call, bool unneeded)
        {
            const string Library = "namespace Lib { public static class Mapper { public static void Fill(object target) { } public static T Make<T>() where T : new() => new T(); public static object? Target { get; set; } } }";
            var options = new HarnessOptions { ExtraReferences = new[] { InMemoryLibrary.Build("ThirdParty.Mapper", Library) } };
            string source = "internal sealed class R { internal int Position { get; set; } } internal static class P { public static int Read() { var r = new R(); "
                + call + " if (r.Position > 0) { return r.Position; } return -1; } }";
            var diagnostics = await AnalyzerHarness.RunAsync(options, null, source).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
