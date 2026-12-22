using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>What Roslyn documents of a registered action's operation and of its operation tree, and the twins one detail away.</summary>
    public sealed class RoslynContractTests
    {
        private static readonly string[] ErrorIds = { "UGG1001", "UGG1002", "UGG1003", "UGG1005", "UGG2001", "UGG2002", "UGG2003" };

        private const string Header = """
            using System;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Diagnostics;
            using Microsoft.CodeAnalysis.Operations;
            internal static class P {
                private static void Use(object value) => Console.WriteLine(value);

            """;

        private const string Guarded = "if (c.Operation is not IAnonymousFunctionOperation f) return; Use(f.Symbol);";

        [Theory]
        [InlineData("internal static void Go(CompilationStartAnalysisContext s) => s.RegisterOperationAction(c => { " + Guarded + " }, OperationKind.AnonymousFunction);", true)]
        [InlineData("internal static void Go(CompilationStartAnalysisContext s) => s.RegisterOperationAction(c => { " + Guarded + " }, OperationKind.AnonymousFunction, OperationKind.LocalFunction);", false)]
        [InlineData("internal static void Go(CompilationStartAnalysisContext s) => s.RegisterOperationAction(c => { " + Guarded + " }, OperationKind.LocalFunction, OperationKind.Invocation, OperationKind.AnonymousFunction);", false)]
        [InlineData("internal static void Go(CompilationStartAnalysisContext s, OperationAnalysisContext other) { Action<OperationAnalysisContext> a = c => { " + Guarded + " }; s.RegisterOperationAction(a, OperationKind.AnonymousFunction); a(other); }", false)]
        [InlineData("internal static void Go(CompilationStartAnalysisContext s, OperationAnalysisContext other) => s.RegisterOperationAction(c => { c = other; " + Guarded + " }, OperationKind.AnonymousFunction);", false)]
        [InlineData("private static Action<OperationAnalysisContext> Wrap(Action<OperationAnalysisContext> a) => _ => a(default); internal static void Go(CompilationStartAnalysisContext s) => s.RegisterOperationAction(Wrap(c => { " + Guarded + " }), OperationKind.AnonymousFunction);", false)]
        public Task ARegisteredActionsOperationHasTheRegisteredKind(string member, bool unneeded) => VerifyAsync(member, unneeded);

        [Theory]
        [InlineData("private static void M(IOperation o) { if (o is null) return; Use(o); } internal static void Go(IAnonymousFunctionOperation f) => M(f.Body);", true)]
        [InlineData("private static void M(IOperation o) { if (o is null) return; Use(o); } internal static void Go(IAnonymousFunctionOperation f) => M(f.Parent);", false)]
        [InlineData("private static void M(IOperation o) { if (o is null) return; Use(o); } internal static void Go(IAnonymousFunctionOperation f) => M(f?.Body);", false)]
        public Task ANonNullOperationPropertyIsNotNull(string member, bool unneeded) => VerifyAsync(member, unneeded);

        private static async Task VerifyAsync(string member, bool unneeded)
        {
            var options = HarnessOptions.Default with
            {
                ExtraReferences = new List<MetadataReference>
                {
                    MetadataReference.CreateFromFile(typeof(Compilation).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(CSharpCompilation).Assembly.Location),
                },
            };
            var diagnostics = await AnalyzerHarness.RunOnAsync(AnalyzerHarness.Compile(options, Header + member + "\n}"), options, new UggAnalyzer()).ConfigureAwait(true);
            Assert.Equal(unneeded, diagnostics.Any(d => ErrorIds.Contains(d.Id, StringComparer.Ordinal)));
        }
    }
}
