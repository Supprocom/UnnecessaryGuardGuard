using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>What the full analysis knows about a program, for tests that compare it with a cut-off run.</summary>
    internal sealed class FullFacts
    {
        private readonly CSharpCompilation _compilation;
        private readonly SemanticModel _model;
        private readonly CompilationFacts _facts;
        private readonly Dictionary<MethodDeclarationSyntax, MethodFacts?> _methods = new();

        public FullFacts(CSharpCompilation compilation)
        {
            _compilation = compilation;
            _model = compilation.GetSemanticModel(compilation.SyntaxTrees[0]);
            _facts = new CompilationFacts(compilation, isPackable: false, AnalysisLimits.Defaults);
        }

        /// <summary>True when the full fact engine's state before the code at the span is unreachable; null when the engine was not asked (a lambda or local function, or no body).</summary>
        public bool? IsDead(int start, int length)
        {
            (MethodDeclarationSyntax? declaration, MethodFacts? facts, IOperation? operation) = Resolve(start, length);
            return declaration is null || facts is null || operation is null ? null : facts.FactsBefore(operation)?.IsBottom;
        }

        /// <summary>
        /// The engine's own account of why the code at the span is unreachable: its state is bottom, and the nearest earlier test
        /// whose condition is always true there, with the facts it reads.
        /// </summary>
        public string DeadProof(int start, int length)
        {
            (MethodDeclarationSyntax? declaration, MethodFacts? facts, IOperation? operation) = Resolve(start, length);
            if (declaration is null || facts is null || operation is null)
            {
                return "(not asked)";
            }

            var text = new System.Text.StringBuilder("FactsBefore(guard).IsBottom=" + (facts.FactsBefore(operation)?.IsBottom).ToString());
            foreach (IfStatementSyntax earlier in declaration.DescendantNodes().OfType<IfStatementSyntax>().Where(s => s.Span.End <= start).Reverse())
            {
                if (_model.GetOperation(earlier) is not IConditionalOperation conditional || facts.FactsBefore(conditional) is not { IsBottom: false } state
                    || !facts.Assume(state, conditional.Condition, truth: false).IsBottom)
                {
                    continue;
                }

                text.Append("; `").Append(earlier.Condition.ToString()).Append("` is always true there (Assume(condition, false).IsBottom=True)");
                return text.ToString();
            }

            return text.Append("; no earlier if-test is always true (another cause)").ToString();
        }

        private (MethodDeclarationSyntax? Declaration, MethodFacts? Facts, IOperation? Operation) Resolve(int start, int length)
        {
            SyntaxNode node = _compilation.SyntaxTrees[0].GetRoot().FindNode(new TextSpan(start, length));
            if (node.AncestorsAndSelf().Any(n => n is LambdaExpressionSyntax or LocalFunctionStatementSyntax or AnonymousMethodExpressionSyntax))
            {
                return (null, null, null);
            }

            MethodDeclarationSyntax? declaration = node.AncestorsAndSelf().OfType<MethodDeclarationSyntax>().FirstOrDefault();
            IOperation? operation = null;
            for (SyntaxNode? current = node; current is not null && operation is null; current = current.Parent)
            {
                operation = _model.GetOperation(current);
            }

            if (declaration is null || operation is null)
            {
                return (null, null, null);
            }

            if (!_methods.TryGetValue(declaration, out MethodFacts? facts))
            {
                var symbol = (IMethodSymbol?)_model.GetDeclaredSymbol(declaration);
                IOperation? body = _model.GetOperation(declaration);
                facts = symbol is null || body is null ? null : MethodFacts.Create(symbol, body, isPackable: false, _facts);
                _methods[declaration] = facts;
            }

            return (declaration, facts, operation);
        }

        /// <summary>The generated part a report stands at: exactly, or inside the call of a call guard.</summary>
        public static PartSpan? Find(IReadOnlyList<PartSpan> spans, Diagnostic report) =>
            spans.FirstOrDefault(s => s.Start == report.Location.SourceSpan.Start && s.Length == report.Location.SourceSpan.Length)
            ?? spans.FirstOrDefault(s => s.IsCall && s.Start <= report.Location.SourceSpan.Start && report.Location.SourceSpan.End <= s.Start + s.Length);
    }
}
