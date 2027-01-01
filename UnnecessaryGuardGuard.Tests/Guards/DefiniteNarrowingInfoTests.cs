using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Unit and end-to-end tests for turning unproven Class 3 Informations into definite answers (a Warning or nothing).
    /// </summary>
    public sealed class DefiniteNarrowingInfoTests
    {
        [Fact]
        public async Task RejectAnswerItselfRemainsSilentAsync()
        {
            var diagnostics = await GuardDiagnosticsAsync("public bool IsPositive(int x) { if (x <= 0) return false; return true; }").ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "UGG3102", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("public int Count(string? path) { if (path is null) return 0; return Read(path); } private static int Read(string p) => p.Length;", nameof(GuardKind.Replace), true)]
        [InlineData("public int Index(string? path) { if (path == null) return -1; return Find(path); } private static int Find(string p) => p.Length;", nameof(GuardKind.Replace), true)]
        [InlineData("public int Count(string? path) { if (string.IsNullOrEmpty(path)) return 0; return Read(path); } private static int Read(string p) => p.Length;", nameof(GuardKind.Replace), true)]
        [InlineData("public int Count(string? path) { if (string.IsNullOrWhiteSpace(path)) return -1; return Read(path); } private static int Read(string p) => p.Length;", nameof(GuardKind.Replace), true)]
        [InlineData("public int Count(int? value) { if (!value.HasValue) return 0; return Compute(value.Value); } private static int Compute(int x) => x;", nameof(GuardKind.Replace), true)]
        [InlineData("public string Load(string? path) { if (path is null) return \"\"; return Read(path); } private static string Read(string p) => p;", nameof(GuardKind.Replace), true)]
        [InlineData("public string[] Items(string? path) { if (path is null) return []; return Read(path); } private static string[] Read(string p) => new[] { p };", nameof(GuardKind.Replace), true)]
        [InlineData("public int Count(string? a, string? b) { if (a is null || b is null) return 0; return Read(a, b); } private static int Read(string x, string y) => x.Length + y.Length;", nameof(GuardKind.Replace), true)]
        [InlineData("public int Count(string? path) { var p = path; if (p is null) return 0; return Read(p); } private static int Read(string p) => p.Length;", nameof(GuardKind.Replace), true)]
        [InlineData("public int Count(string? path) { if (object.ReferenceEquals(path, null)) return 0; return Read(path); } private static int Read(string? p) => p is null ? 0 : p.Length;", nameof(GuardKind.Replace), true)]
        [InlineData("public int Count(string? path) { if (path is null) return 0; return 1; }", nameof(GuardKind.Replace), false)]
        [InlineData("public int Count(string? path) { if (path is null) return 0; return Other(); } private static int Other() => 2;", nameof(GuardKind.Replace), false)]
        [InlineData("public bool IsPositive(int x) { if (x <= 0) return false; return true; }", nameof(GuardKind.Reject), false)]
        [InlineData("public string? Find(object? o) { if (o == null) return null; return \"ok\"; }", nameof(GuardKind.Reject), false)]
        [InlineData("public double Scale(string? path) { if (path is null) return 1.0; return Read(path); } private static double Read(string p) => p.Length;", nameof(GuardKind.Replace), false)]
        [InlineData("public double Scale(string? path) { if (path is null) return 0d; return Read(path); } private static double Read(string p) => p.Length;", nameof(GuardKind.Replace), false)]
        [InlineData("public float Scale(float x) { if (x < 0f) return 0f; return Compute(x); } private static float Compute(float v) => v;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Count(string? path) { if (path is null) return int.MaxValue; return Read(path); } private static int Read(string p) => p.Length;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Count(string? path) { if (path is null) return int.MinValue; return Read(path); } private static int Read(string p) => p.Length;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Count(string? path) { if (path is null) return 1; return Read(path); } private static int Read(string p) => p.Length;", nameof(GuardKind.Replace), false)]
        [InlineData("public string Load(string? path) { if (path is null) return \"none\"; return Read(path); } private static string Read(string p) => p;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Count(string? path) { if (path is null) return 0; return path.Length; }", nameof(GuardKind.Replace), false)]
        [InlineData("public double Exp(double x) { if (x < -745.0) return 0d; return Math.Exp(x); }", nameof(GuardKind.Replace), false)]
        [InlineData("public double Cos(int bits) { if (bits < 0x3e400000) return 1.0; return Compute(bits); } private static double Compute(int b) => b;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Exponent(int bits) { if (bits == 0x7ff) return int.MaxValue; return Compute(bits); } private static int Compute(int b) => b;", nameof(GuardKind.Replace), false)]
        [InlineData("public int LeadingZeros(uint x) { if (x == 0u) return 32; return Compute(x); } private static int Compute(uint b) => (int)b;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Handle(IntPtr ptr) { if (ptr == IntPtr.Zero) return 0; return Compute(ptr); } private static int Compute(IntPtr p) => p.ToInt32();", nameof(GuardKind.Replace), false)]
        [InlineData("public int Read(string? a, int flag) { if (a is null || flag == 0) return 0; return Compute(a, flag); } private static int Compute(string s, int f) => s.Length + f;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Read(Span<byte> buf) { if (buf.Length == 0) return 0; var n = buf.Length; return n; }", nameof(GuardKind.Replace), false)]
        [InlineData("public int Read(string[] items) { if (items.Length == 0) return 0; return Compute(items); } private static int Compute(string[] xs) => xs.Length;", nameof(GuardKind.Replace), false)]
        [InlineData("public string[] Rent(int size) { if (size == 0) return []; return Allocate(size); } private static string[] Allocate(int n) => new string[n];", nameof(GuardKind.Replace), false)]
        [InlineData("private string? _cached; public int Read(int x) { var local = _cached; if (local is null) return 0; return Compute(local, x); } private static int Compute(string s, int x) => s.Length + x;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Count(string? path) { if (path is null) return 0; var len = Read(path); return len; } private static int Read(string p) => p.Length;", nameof(GuardKind.Replace), false)]
        [InlineData("public int Read(int x) { if (x == 0) return 0; return Compute(x); } private static int Compute(int v) => v;", nameof(GuardKind.Replace), false)]
        [InlineData("public unsafe int Read(int* ptr) { if (ptr == null) return 0; return Compute(ptr); } private static unsafe int Compute(int* p) => *p;", nameof(GuardKind.Replace), false)]
        public void IndistinguishableFailureReturnDistinguishesWarningFromAnswer(string member, string kindName, bool expected)
        {
            var kind = Enum.Parse<GuardKind>(kindName);
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Wrap(member));
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var tree = compilation.SyntaxTrees.Single();
            var model = compilation.GetSemanticModel(tree);
            var classC = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<ClassDeclarationSyntax>()
                .Single(static c => string.Equals(c.Identifier.ValueText, "C", StringComparison.Ordinal));
            var ifSyntax = classC.DescendantNodes().OfType<IfStatementSyntax>().Single();
            var conditional = Assert.IsAssignableFrom<IConditionalOperation>(model.GetOperation(ifSyntax, TestContext.Current.CancellationToken));
            var block = Assert.IsAssignableFrom<IBlockOperation>(conditional.Parent);
            var index = block.Operations.IndexOf(conditional);
            var bypassed = block.Operations.Skip(index + 1).ToList();
            var containing = model.GetEnclosingSymbol(ifSyntax.SpanStart, TestContext.Current.CancellationToken);

            var actual = DefiniteNarrowingRules.IsIndistinguishableFailureReturn(kind, conditional, firesWhenConditionFalse: false, bypassed, containing);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void IndistinguishableFailureReturnRejectsMultiStatementBypass()
        {
            const string Member =
                "public int Count(string? path) { if (path is null) return 0; if (path.Length == 0) return 0; return Read(path); } "
                + "private static int Read(string p) => p.Length;";
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Wrap(Member));
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var tree = compilation.SyntaxTrees.Single();
            var model = compilation.GetSemanticModel(tree);
            var classC = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<ClassDeclarationSyntax>()
                .Single(static c => string.Equals(c.Identifier.ValueText, "C", StringComparison.Ordinal));
            var ifSyntax = classC.DescendantNodes().OfType<IfStatementSyntax>().First();
            var conditional = Assert.IsAssignableFrom<IConditionalOperation>(model.GetOperation(ifSyntax, TestContext.Current.CancellationToken));
            var block = Assert.IsAssignableFrom<IBlockOperation>(conditional.Parent);
            var bypassed = block.Operations.Skip(block.Operations.IndexOf(conditional) + 1).ToList();
            var containing = model.GetEnclosingSymbol(ifSyntax.SpanStart, TestContext.Current.CancellationToken);

            var actual = DefiniteNarrowingRules.IsIndistinguishableFailureReturn(GuardKind.Replace, conditional, firesWhenConditionFalse: false, bypassed, containing);
            Assert.False(actual);
        }

        [Theory]
        [InlineData("public bool M(string? p) => string.Equals(p ?? \"none\", \"a\");")]
        [InlineData("public bool M(string? p) => string.Equals(p ?? \"none\", \"a\", StringComparison.Ordinal);")]
        [InlineData("public bool M(string? p) => (p ?? \"none\").Equals(\"a\", StringComparison.Ordinal);")]
        [InlineData("public int M(string? p) => StringComparer.Ordinal.GetHashCode(p ?? \"none\");")]
        [InlineData("public int M(string? p) => HashCode.Combine(p ?? \"none\");")]
        [InlineData("public bool M(string? p) => object.ReferenceEquals(p ?? \"none\", \"a\");")]
        [InlineData("public int M(string? p) => EqualityComparer<string>.Default.GetHashCode(p ?? \"none\");")]
        public async Task CoalesceHandedToExactCompareOrHashSymbolBecomesNothingAsync(string member)
        {
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
        }

        [Fact]
        public async Task CoalesceHandedToNonSdkEqualsByNameStaysInfoAsync()
        {
            var library = LibraryReference("namespace Fake { public static class Comparer { public static bool Equals(string a, string b) => true; } }");
            var options = new HarnessOptions { ExtraReferences = new List<MetadataReference> { library } };
            var diagnostics = await GuardDiagnosticsAsync("public bool M(string? p) => Fake.Comparer.Equals(p ?? \"none\", \"a\");", options).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, static d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, found.Severity);
        }

        [Fact]
        public async Task CoalesceHandedToCustomStringComparerSubclassStaysInfoAsync()
        {
            const string Member =
                "private sealed class MyComparer : StringComparer\n"
                + "{\n"
                + "    public override int Compare(string? x, string? y) => 0;\n"
                + "    public override bool Equals(string? x, string? y) => true;\n"
                + "    public override int GetHashCode(string obj) => 0;\n"
                + "}\n"
                + "public int M(string? p) { StringComparer c = new MyComparer(); return c.GetHashCode(p ?? \"none\"); }";
            var diagnostics = await GuardDiagnosticsAsync(Member).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, static d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Info, found.Severity);
        }

        [Theory]
        [InlineData("array store logged", "public void M(string? p) { var a = new string[1]; a[0] = p ?? \"none\"; Console.WriteLine(a[0]); }")]
        [InlineData("array initializer logged", "public void M(string? p) { var a = new[] { p ?? \"none\" }; Console.WriteLine(a[0]); }")]
        [InlineData("collection expression logged", "public void M(string? p) { string[] a = [p ?? \"none\"]; Console.WriteLine(a[0]); }")]
        [InlineData("collection spread logged", "public void M(string? p) { string[] a = [p ?? \"none\"]; string[] b = [.. a]; Console.WriteLine(b[0]); }")]
        [InlineData("tuple member logged", "public void M(string? p) { var t = (p ?? \"none\", 1); Console.WriteLine(t.Item1); }")]
        [InlineData("tuple deconstructed logged", "public void M(string? p) { var (a, _) = (p ?? \"none\", 1); Console.WriteLine(a); }")]
        [InlineData("private helper tuple logged", "private static (string Name, int Count) Pair(string? p) => (p ?? \"none\", 1); public void M(string? p) { Console.WriteLine(Pair(p).Name); }")]
        [InlineData("lambda return logged", "public void M(string? p) { Func<string> f = () => p ?? \"none\"; Console.WriteLine(f()); }")]
        public async Task CoalesceThroughAggregateOrLambdaReachingSinkBecomesNothingAsync(string name, string member)
        {
            Assert.NotEmpty(name);
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            Assert.DoesNotContain(diagnostics, static d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
        }

        [Theory]
        [InlineData("array store used as value", "public int M(string? p) { var a = new string[1]; a[0] = p ?? \"none\"; return a[0].Length; }")]
        [InlineData("array initializer used as value", "public int M(string? p) { var a = new[] { p ?? \"none\" }; return a[0].Length; }")]
        [InlineData("collection expression used as value", "public int M(string? p) { string[] a = [p ?? \"none\"]; return a[0].Length; }")]
        [InlineData("tuple deconstructed used as value", "public int M(string? p) { var (a, _) = (p ?? \"none\", 1); return a.Length; }")]
        [InlineData("tuple other element only logged", "public void M(string? p) { var t = (p ?? \"none\", 1); Console.WriteLine(t.Item2); }")]
        [InlineData("lambda return used as value", "public int M(string? p) { Func<string> f = () => p ?? \"none\"; return f().Length; }")]
        public async Task CoalesceThroughAggregateOrLambdaUsedAsRealValueIsWarningAsync(string name, string member)
        {
            Assert.NotEmpty(name);
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var found = Assert.Single(diagnostics, static d => string.Equals(d.Id, "UGG3103", StringComparison.Ordinal));
            Assert.Equal(DiagnosticSeverity.Warning, found.Severity);
        }

        [Theory]
        [InlineData("internal sealed record Measured(Result? Result);", "if (item is not ValidItem v) return null; return new Result(v);", "new Measured(Produce(item))", true, true)]
        [InlineData("internal sealed record Measured(Result? Result);", "if (item is null) return null; return new Result(new ValidItem());", "new Measured(Produce(item))", true, false)]
        [InlineData("internal sealed record Measured(Result? Result);", "if (item is not ValidItem v) return null; if (v.IsEmpty) return null; return new Result(v);", "new Measured(Produce(item))", true, false)]
        [InlineData("internal sealed record Measured(Result? Result);", "if (item is not ValidItem v) return null; return new Result(v);", "new Measured(Produce(item)); _ = new Measured(null)", true, false)]
        [InlineData("internal sealed record Measured(Result? Result);", "if (item is not ValidItem v) return null; return new Result(v);", "new Measured(Produce(item)); _ = new Measured(Produce(item)) with { Result = null }", true, false)]
        [InlineData("internal sealed record Measured(Result? Result);", "if (item is not ValidItem v) return null; return new Result(v);", "new Measured(Produce(item)); Measured m2 = new(null)", true, false)]
        [InlineData("public sealed record Measured(Result? Result);", "if (item is not ValidItem v) return null; return new Result(v);", "new Measured(Produce(item))", true, false)]
        [InlineData("public sealed record Measured(Result? Result);", "if (item is not ValidItem v) return null; return new Result(v);", "new Measured(Produce(item))", false, true)]
        public void NullOnlyFromTypeTestReturnChecksEveryWriteAndProducer(string recordDecl, string produceBody, string writes, bool isPackable, bool expected)
        {
            var source =
                "#nullable enable\n"
                + "public sealed class ValidItem { public bool IsEmpty => false; }\n"
                + "public sealed class Result { public Result(ValidItem v) { } public string[] Errors() => []; }\n"
                + recordDecl + "\n"
                + "public static class Runner\n"
                + "{\n"
                + "    private static Result? Produce(object? item) { " + produceBody + " }\n"
                + "    public static void Build(object? item) { _ = " + writes + "; }\n"
                + "    internal static string[] ErrorsOf(Measured measured) => measured.Result?.Errors() ?? [];\n"
                + "}\n";

            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default with { IsPackable = isPackable }, source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var tree = compilation.SyntaxTrees.Single();
            var model = compilation.GetSemanticModel(tree);
            var coalesce = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<BinaryExpressionSyntax>()
                .Select(node => model.GetOperation(node, TestContext.Current.CancellationToken))
                .OfType<ICoalesceOperation>()
                .Single();

            Assert.Equal(expected, DefiniteNarrowingRules.IsNullOnlyFromTypeTestReturn(compilation, coalesce.Value, isPackable));
        }

        [Theory]
        [InlineData("public void M() { var a = 1; var b = a; var c = b; var d = c; var e = d; var f = e; if (f == 0) return; Use(); }", false)]
        [InlineData("public void M(int[] items) { var a = items[0]; var b = a; var c = b; var d = c; var e = d; var f = e; if (f == 0) return; Use(); }", true)]
        [InlineData("public void M() { int a = 0; int b = a; a = b; if (a == 0) return; Use(); }", false)]
        public void ReadsInputPastCapResolvesLongAndCyclicChains(string member, bool expected)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Wrap(member));
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var tree = compilation.SyntaxTrees.Single();
            var model = compilation.GetSemanticModel(tree);
            var classC = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<ClassDeclarationSyntax>()
                .Single(static c => string.Equals(c.Identifier.ValueText, "C", StringComparison.Ordinal));
            var methodSyntax = classC.Members.OfType<MethodDeclarationSyntax>().Single();
            var body = Assert.IsAssignableFrom<IMethodBodyOperation>(model.GetOperation(methodSyntax, TestContext.Current.CancellationToken));
            var ifSyntax = methodSyntax.DescendantNodes().OfType<IfStatementSyntax>().Single();
            var conditional = Assert.IsAssignableFrom<IConditionalOperation>(model.GetOperation(ifSyntax, TestContext.Current.CancellationToken));
            var block = Assert.IsAssignableFrom<IBlockOperation>(conditional.Parent);
            var bypassed = block.Operations.Skip(block.Operations.IndexOf(conditional) + 1).ToList();

            var actual = DefiniteNarrowingRules.ReadsInputPastCap(body, conditional, bypassed, ImmutableArray<LoopContext>.Empty, compilation, null);
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("if (_skipped > 0) _state = 1;", nameof(LoudLevel.ProvenSilent))]
        [InlineData("if (_skipped > 0) _state = 1; if (_state == 1) Console.WriteLine(\"skip\");", nameof(LoudLevel.ProvenSilent))]
        [InlineData("if (_skipped > 0) Console.WriteLine(\"skip\");", nameof(LoudLevel.ProvenLoud))]
        [InlineData("if (_skipped > 0) throw new InvalidOperationException();", nameof(LoudLevel.ProvenLoud))]
        public void CountLoudSinkRequiresGatedBranchItselfToThrowLogOrPrint(string after, string expectedName)
        {
            var expected = Enum.Parse<LoudLevel>(expectedName);
            var member =
                "private int _skipped;\n"
                + "private int _state;\n"
                + "public void M(int[] xs)\n"
                + "{\n"
                + "    foreach (var x in xs) { if (x < 0) { _skipped++; continue; } Use(); }\n"
                + "    " + after + "\n"
                + "}";
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Wrap(member));
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var tree = compilation.SyntaxTrees.Single();
            var model = compilation.GetSemanticModel(tree);
            var classC = tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<ClassDeclarationSyntax>()
                .Single(static c => string.Equals(c.Identifier.ValueText, "C", StringComparison.Ordinal));
            var increment = classC.DescendantNodes().OfType<PostfixUnaryExpressionSyntax>().Single();
            var incrementOp = Assert.IsAssignableFrom<IIncrementOrDecrementOperation>(model.GetOperation(increment, TestContext.Current.CancellationToken));
            var fieldRef = Assert.IsAssignableFrom<IFieldReferenceOperation>(incrementOp.Target);
            SyntaxNode statement = increment.FirstAncestorOrSelf<StatementSyntax>() ?? (SyntaxNode)increment;

            var outcome = SymbolReads.EvaluateCountLoudSink(compilation, fieldRef.Field, statement);
            Assert.Equal(expected, outcome.Level);
        }

        private static PortableExecutableReference LibraryReference(string source)
        {
            var compilation = AnalyzerHarness.Compile(new HarnessOptions { AssemblyName = "FakeComparerLibrary" }, source);
            using var stream = new MemoryStream();
            var emitted = compilation.Emit(stream);
            Assert.True(emitted.Success, string.Join("; ", emitted.Diagnostics.Select(static d => d.ToString())));
            return MetadataReference.CreateFromImage(stream.ToArray());
        }
    }
}
