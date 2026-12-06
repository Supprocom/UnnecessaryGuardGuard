using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>
    /// Compiles a snippet, runs the fact engine on its method <c>M</c> and answers what is known at each call of the
    /// snippet's <c>Probe(value)</c> method, in source order.
    /// </summary>
    internal sealed class FactProbe
    {
        private const string Prelude = "using System;\nusing System.Threading;\npublic class C\n{\n    static void Probe<T>(T value) { }\n";

        private readonly List<IInvocationOperation> _probes;

        private FactProbe(MethodFacts facts, IOperation root)
        {
            Facts = facts;
            Root = root;
            _probes = root.DescendantsAndSelf()
                .OfType<IInvocationOperation>()
                .Where(invocation => string.Equals(invocation.TargetMethod.Name, "Probe", System.StringComparison.Ordinal))
                .OrderBy(invocation => invocation.Syntax.SpanStart)
                .ToList();
        }

        public MethodFacts Facts { get; }

        public IOperation Root { get; }

        public int ProbeCount => _probes.Count;

        /// <summary>Analyses method M of class C; <paramref name="members"/> are the members of C.</summary>
        public static FactProbe Create(string members) => Create(members, isPackable: false);

        public static FactProbe Create(string members, bool isPackable)
        {
            (SemanticModel model, SyntaxNode declaration) = Compile(members);
            IMethodSymbol method = Assert.IsAssignableFrom<IMethodSymbol>(model.GetDeclaredSymbol(declaration));
            IOperation? root = model.GetOperation(declaration);
            Assert.NotNull(root);
            MethodFacts? facts = MethodFacts.Create(method, root, isPackable);
            Assert.NotNull(facts);
            return new FactProbe(facts, root);
        }

        /// <summary>Analyses the first lambda or local function of method M as a method of its own.</summary>
        public static FactProbe CreateForNested(string members)
        {
            (SemanticModel model, SyntaxNode declaration) = Compile(members);
            IOperation? outer = model.GetOperation(declaration);
            Assert.NotNull(outer);
            IOperation nested = outer.DescendantsAndSelf().First(o => o is IAnonymousFunctionOperation or ILocalFunctionOperation);
            IMethodSymbol symbol = nested is IAnonymousFunctionOperation lambda ? lambda.Symbol : ((ILocalFunctionOperation)nested).Symbol;
            MethodFacts? facts = MethodFacts.Create(symbol, nested, isPackable: false);
            Assert.NotNull(facts);
            return new FactProbe(facts, nested);
        }

        public IOperation Argument(int probe) => _probes[probe].Arguments[0].Value;

        public IOperation Probe(int probe) => _probes[probe];

        /// <summary>The state before the probe call.</summary>
        public FactState State(int probe)
        {
            FactState? state = Facts.FactsBefore(_probes[probe]);
            Assert.NotNull(state);
            return state;
        }

        /// <summary>What is known about the probe's argument.</summary>
        public ValueFact At(int probe) => Facts.Evaluate(State(probe), Argument(probe));

        public bool IsUnreachable(int probe) => State(probe).IsBottom;

        private static (SemanticModel Model, SyntaxNode Declaration) Compile(string members)
        {
            string source = Prelude + members + "\n}\n";
            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            SyntaxTree tree = compilation.SyntaxTrees[0];
            SemanticModel model = compilation.GetSemanticModel(tree);
            MethodDeclarationSyntax declaration = tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().First(m => string.Equals(m.Identifier.Text, "M", System.StringComparison.Ordinal));
            return (model, declaration);
        }
    }
}
