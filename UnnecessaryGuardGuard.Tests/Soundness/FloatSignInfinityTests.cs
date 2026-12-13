using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Is "v1 is {positive}" a claim that v1 is finite? {positive} is the finite positive class: +inf is a separate class. These rows
    /// run the guard on an input that makes v1 +inf and ask the analyzer: it must not report the guard as never true.
    /// </summary>
    public sealed class FloatSignInfinityTests
    {
        private static readonly double[] FiniteInput = { 200.0 };
        private static readonly double[] InfiniteInput = { double.PositiveInfinity };

        private const string DoubleGuard = "if (!double.IsFinite(v1)) throw new InvalidOperationException();";
        private const string FloatGuard = "if (!float.IsFinite(v1)) throw new InvalidOperationException();";

        public static TheoryData<string, string, string, string> Rows() =>
            new()
            {
                { "(a) a[i] * 2, double", Body("double", "double v1 = a[i] * 2;", DoubleGuard), DoubleGuard, "max" },
                { "(b) a[i] + a[i], double", Body("double", "double v1 = a[i] + a[i];", DoubleGuard), DoubleGuard, "max" },
                { "(c) 1.0 / a[i], double", Body("double", "double v1 = 1.0 / a[i];", DoubleGuard), DoubleGuard, "epsilon" },
                { "(d) Math.Exp(a[i]), double", Body("double", "double v1 = Math.Exp(a[i]);", DoubleGuard), DoubleGuard, "thousand" },
                { "(e1) a[i] * 2, float", Body("float", "float v1 = a[i] * 2;", FloatGuard), FloatGuard, "max" },
                { "(e2) 1.0f / a[i], float", Body("float", "float v1 = 1.0f / a[i];", FloatGuard), FloatGuard, "epsilon" },
            };

        [Theory]
        [MemberData(nameof(Rows))]
        public async Task TheGuardFiresOnAnInputThatGivesInfinityAndIsNotReportedAsync(string name, string source, string guard, string input)
        {
            Assert.NotNull(name);
            string thrown = Run(source, "Run", ArgumentsFor(source, input));
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);

            Assert.Equal("System.InvalidOperationException", thrown);
            Assert.Empty(ReportsOn(diagnostics, source, guard));
        }

        [Fact]
        public async Task TheShapeOfTheDeadProgramMadeReachableFiresAndIsNotReportedAsync()
        {
            // P1783 without its always-throwing guard: a is finite and above 0, b may be +inf, so Math.Max(a, b) can be +inf.
            const string Guard = "if (b[i] <= (100d) || !double.IsFinite(v1)) valid = 0;";
            string source = "using System;\npublic static class T\n{\n    public static string Run(double[] a, double[] b)\n    {\n        int valid = 1;\n        double[] result = new double[a.Length];\n"
                + "        for (int i = 0; i < a.Length; i++)\n        {\n            double v1 = Math.Max(a[i], b[i]);\n"
                + "            if (!double.IsFinite(a[i]) || b[i] <= (0.5d) || a[i] <= (0d)) continue;\n            result[i] = v1;\n            " + Guard + "\n        }\n\n        return valid.ToString(System.Globalization.CultureInfo.InvariantCulture);\n    }\n}\n";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);

            Assert.Equal("0", Run(source, "Run", new object[] { FiniteInput, InfiniteInput }));
            Assert.Empty(ReportsOn(diagnostics, source, Guard));
        }

        /// <summary>The engine's exact fact for v1 in the program that was reported, to the file named by UGG_FLOAT_FACTS_FILE. Asserts nothing.</summary>
        [Fact]
        public async Task ProbeTheFactForTheVariableOfTheDeadProgramAsync()
        {
            var program = new ProgramSpec(
                "P1783",
                "double",
                new List<ProgramItem>
                {
                    new DeclareItem("v1", "Math.Max(a[i], b[i])"),
                    new GuardItem(new List<string> { "!double.IsFinite(a[i])", "b[i] <= (0.5d)", "a[i] <= (0d)" }, "continue;"),
                    new GuardItem(new List<string> { "b[i] >= (0.5d)", "!double.IsFinite(v1)", "a[i] < (10d)" }, "throw new InvalidOperationException();"),
                    new RawItem("result[i] = v1;"),
                    new GuardItem(new List<string> { "b[i] <= (100d)", "!double.IsFinite(v1)" }, "valid = 0;"),
                })
            {
                Shape = "operations",
            };
            string source = ProgramRenderer.RenderBatch(new[] { program }, new List<PartSpan>());
            CancellationToken token = TestContext.Current.CancellationToken;
            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            SyntaxTree tree = compilation.SyntaxTrees[0];
            SemanticModel model = compilation.GetSemanticModel(tree);
            MethodDeclarationSyntax declaration = (await tree.GetRootAsync(token).ConfigureAwait(true)).DescendantNodes().OfType<MethodDeclarationSyntax>().First(m => string.Equals(m.Identifier.Text, "P1783", StringComparison.Ordinal));
            var method = (IMethodSymbol)model.GetDeclaredSymbol(declaration, token)!;
            var outside = new CompilationFacts(compilation, isPackable: false, Budgets.CrossMethodSteps, Budgets.RefinementDepth);
            MethodFacts facts = MethodFacts.Create(method, model.GetOperation(declaration, token)!, isPackable: false, outside, Budgets.RefinementDepth)!;
            IOperation v1 = declaration.DescendantNodes().OfType<IdentifierNameSyntax>().Where(n => string.Equals(n.Identifier.Text, "v1", StringComparison.Ordinal)).Select(n => model.GetOperation(n, token)).First(o => o is ILocalReferenceOperation)!;

            var text = new StringBuilder();
            foreach (StatementSyntax statement in declaration.DescendantNodes().OfType<StatementSyntax>().Where(st => st.Parent is BlockSyntax && !(st is BlockSyntax)))
            {
                IOperation? op = model.GetOperation(statement, token);
                FactState? state = op is null ? null : facts.FactsBefore(op);
                if (state is null)
                {
                    continue;
                }

                ValueFact fact = facts.Evaluate(state, v1);
                string oneLine = statement.ToString().Replace("\r", " ", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);
                text.Append("before `").Append(oneLine.AsSpan(0, Math.Min(60, oneLine.Length)))
                    .Append("` IsBottom=").Append(state.IsBottom).Append(": v1 = ").Append(fact.ToString()).Append("  Floats.Bits=").Append(fact.Floats.Bits.ToString(CultureInfo.InvariantCulture))
                    .Append(" (NaN=1, -inf=2, negative=4, zero=8, positive=16, +inf=32)  FloatRange=").Append(fact.FloatRange.ToString()).Append('\n');
            }

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            foreach (Diagnostic d in diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003"))
            {
                text.Append(d.Id).Append(" at `").Append(source.AsSpan(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length)).Append("`: ").Append(d.GetMessage(CultureInfo.InvariantCulture)).Append('\n');
            }

            if (Environment.GetEnvironmentVariable("UGG_FLOAT_FACTS_FILE") is { Length: > 0 } file)
            {
                await File.WriteAllTextAsync(file, text.ToString() + "\n" + source, token).ConfigureAwait(true);
            }
        }

        private static string Body(string type, string declaration, string guard) =>
            "using System;\npublic static class T\n{\n    public static string Run(" + type + "[] a)\n    {\n        for (int i = 0; i < a.Length; i++)\n        {\n"
            + "            if (a[i] <= 0) continue;\n            " + declaration + "\n            " + guard + "\n        }\n\n        return \"ok\";\n    }\n}\n";

        private static object[] ArgumentsFor(string source, string input)
        {
            bool single = source.Contains("float[] a", StringComparison.Ordinal);
            return single
                ? new object[] { new[] { input switch { "max" => float.MaxValue, "epsilon" => float.Epsilon, _ => 1000f } } }
                : new object[] { new[] { input switch { "max" => double.MaxValue, "epsilon" => double.Epsilon, _ => 1000.0 } } };
        }

        private static List<Diagnostic> ReportsOn(IEnumerable<Diagnostic> diagnostics, string source, string guard)
        {
            int start = source.IndexOf(guard, StringComparison.Ordinal);
            return diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" && d.Location.SourceSpan.Start >= start && d.Location.SourceSpan.End <= start + guard.Length).ToList();
        }

        // Compiles and runs the method; returns the exception type it throws, or its result.
        private static string Run(string source, string methodName, object[] arguments)
        {
            using var stream = new MemoryStream();
            var result = AnalyzerHarness.Compile(HarnessOptions.Default, source).Emit(stream);
            Assert.True(result.Success, string.Join("\n", result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
            var context = new RunContext();
            try
            {
                Assembly assembly = context.LoadFromStream(new MemoryStream(stream.ToArray()));
                try
                {
                    return (string?)assembly.GetType("T")!.GetMethod(methodName)!.Invoke(null, arguments) ?? string.Empty;
                }
                catch (TargetInvocationException exception)
                {
                    return exception.InnerException?.GetType().FullName ?? "unknown";
                }
            }
            finally
            {
                context.Unload();
            }
        }

        private sealed class RunContext : AssemblyLoadContext
        {
            public RunContext()
                : base(isCollectible: true)
            {
            }
        }
    }
}
