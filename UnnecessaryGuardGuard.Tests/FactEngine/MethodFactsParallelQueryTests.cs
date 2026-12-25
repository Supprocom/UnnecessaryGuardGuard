using System;
using System.Globalization;
using System.Linq;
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

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>
    /// Regression test for CLAIM-UGG-CONC-01: concurrent queries against a shared <see cref="MethodFacts"/> instance
    /// record outside symbol queries (<see cref="QueriedSymbols"/>) and dial cuts (<see cref="MethodFacts.Cuts"/>)
    /// without <c>HashSet&lt;ISymbol&gt;</c> races or lost entries.
    /// </summary>
    public sealed class MethodFactsParallelQueryTests
    {
        [Fact]
        public async Task ConcurrentEvaluateOnSharedMethodFactsRecordsAllQueriedSymbolsAndCutsWithoutRaceAsync()
        {
            const int symbolCount = 128;
            CancellationToken ct = TestContext.Current.CancellationToken;
            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, BuildHolderSource(symbolCount));
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            SyntaxTree tree = compilation.SyntaxTrees[0];
            SemanticModel model = compilation.GetSemanticModel(tree);
            SyntaxNode root = await tree.GetRootAsync(ct);
            MethodDeclarationSyntax mDecl = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .First(m => string.Equals(m.Identifier.Text, "M", StringComparison.Ordinal));
            MethodDeclarationSyntax exprDecl = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .First(m => string.Equals(m.Identifier.Text, "Expressions", StringComparison.Ordinal));

            IMethodSymbol mSymbol = Assert.IsAssignableFrom<IMethodSymbol>(model.GetDeclaredSymbol(mDecl, ct));
            IOperation mRoot = Assert.IsAssignableFrom<IOperation>(model.GetOperation(mDecl, ct));
            IOperation exprRoot = Assert.IsAssignableFrom<IOperation>(model.GetOperation(exprDecl, ct));
            var fieldOps = exprRoot.DescendantsAndSelf().OfType<IFieldReferenceOperation>().ToArray();
            var elementKeys = BuildElementKeys(fieldOps, mSymbol.Parameters[0], compilation.GetSpecialType(SpecialType.System_Int32));
            Assert.Equal(symbolCount * 2, fieldOps.Length);
            Assert.Equal(symbolCount, elementKeys.Length);

            for (int round = 0; round < 40; round++)
            {
                MethodFacts facts = Assert.IsType<MethodFacts>(MethodFacts.Create(mSymbol, mRoot, isPackable: false, new ConcurrentStubSymbolFacts()));
                using var barrier = new Barrier(16);
                // A thread for each: they wait for each other, and the pool's threads are busy with the tests running beside this one.
                Task[] tasks = Enumerable.Range(0, 16).Select(worker => Task.Factory.StartNew(
                    () =>
                    {
                        barrier.SignalAndWait(ct);
                        for (int idx = worker; idx < symbolCount; idx += 16)
                        {
                            _ = facts.Evaluate(facts.EntryState, fieldOps[idx * 2]);
                            _ = facts.Evaluate(facts.EntryState, fieldOps[(idx * 2) + 1]);
                            _ = facts.Context.DefaultFor(elementKeys[idx]);
                        }
                    },
                    ct,
                    TaskCreationOptions.LongRunning,
                    TaskScheduler.Default)).ToArray();

                await Task.WhenAll(tasks);
                Assert.Equal(symbolCount * 2, facts.Queried.Facts.Count);
                Assert.Equal(symbolCount * 2, facts.Queried.Fields.Count);
                Assert.Equal(symbolCount, facts.Queried.Elements.Count);
                Assert.Equal(DialCuts.CrossMethodBudget, facts.Cuts & DialCuts.CrossMethodBudget);
            }
        }

        private static TrackedValue[] BuildElementKeys(IFieldReferenceOperation[] fieldOps, IParameterSymbol indexParam, ITypeSymbol elementType)
        {
            TrackedValue indexKey = TrackedValue.ForParameter(indexParam);
            var keys = new TrackedValue[fieldOps.Length / 2];
            for (int i = 0; i < keys.Length; i++)
            {
                keys[i] = TrackedValue.ForElement(TrackedValue.ForField(fieldOps[(i * 2) + 1].Field), indexKey, elementType);
            }

            return keys;
        }

        private static string BuildHolderSource(int symbolCount)
        {
            var sb = new StringBuilder();
            sb.AppendLine("using System;");
            sb.AppendLine("public static class Holder");
            sb.AppendLine("{");
            for (int i = 0; i < symbolCount; i++)
            {
                sb.AppendLine(CultureInfo.InvariantCulture, $"    public static readonly int F{i} = {i};");
                sb.AppendLine(CultureInfo.InvariantCulture, $"    public static readonly int[] A{i} = new int[1];");
            }

            sb.AppendLine("    public static void M(int index) { _ = index; }");
            sb.AppendLine("    public static int Expressions()");
            sb.AppendLine("    {");
            sb.AppendLine("        int sum = 0;");
            for (int i = 0; i < symbolCount; i++)
            {
                sb.AppendLine(CultureInfo.InvariantCulture, $"        sum += F{i} + A{i}[0];");
            }

            sb.AppendLine("        return sum;");
            sb.AppendLine("    }");
            sb.AppendLine("}");
            return sb.ToString();
        }

        private sealed class ConcurrentStubSymbolFacts : ISymbolFacts
        {
            public System.Action<UnnecessaryGuardGuard.ClassOne.ProofReason>? ProofObserver => null;

            public UnnecessaryGuardGuard.Facts.CrossMethod.CompilationFacts? UnderlyingCompilationFacts => null;

            public bool SeedsFields => false;

            public ValueFact FactOf(ISymbol symbol) => ValueFact.Top;

            public DialCuts CutsOfFact(ISymbol symbol) => DialCuts.CrossMethodBudget;

            public bool IsPure(IMethodSymbol method) => false;

            public DialCuts CutsOfPure(IMethodSymbol method) => DialCuts.None;

            public ValueFact ElementFactOf(ISymbol symbol) => ValueFact.Top;

            public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member) => ValueFact.Top;

            public ValueFact? ReturnFactOfCall(IMethodSymbol method, System.Collections.Immutable.ImmutableArray<ValueFact> arguments) => null;

            public bool IsShared(IFieldSymbol field) => false;

            public bool PropagatesNonFinite(IParameterSymbol parameter) => false;

            public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => null;

            public Microsoft.CodeAnalysis.IOperation? ForwardedReturnOf(IMethodSymbol method) => null;
        }
    }
}
