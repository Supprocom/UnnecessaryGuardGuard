using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Compiles members and hands the facts the if preceded by <c>/*S*/</c>.</summary>
    internal static class OtherCodeFactSupport
    {
        public static (Compilation Compilation, IConditionalOperation Conditional, IOperation Exiting, IReadOnlyList<IOperation> Region) Site(string members)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, GuardTestSupport.Wrap(members));
            foreach (var tree in compilation.SyntaxTrees)
            {
                var model = compilation.GetSemanticModel(tree);
                var marked = tree.GetRoot().DescendantNodes().OfType<IfStatementSyntax>()
                    .FirstOrDefault(statement => (statement.GetLeadingTrivia().ToString() + statement.GetFirstToken().GetPreviousToken().TrailingTrivia.ToString()).Contains("/*S*/", System.StringComparison.Ordinal));
                if (marked is null)
                {
                    continue;
                }

                var conditional = (IConditionalOperation)model.GetOperation(marked)!;
                var exiting = GuardWalker.SkipExitOf(conditional.WhenTrue) is not null || ThrowExits.EndsInThrow(conditional.WhenTrue) || EndsInReturn(conditional.WhenTrue) ? conditional.WhenTrue : conditional.WhenFalse!;
                return (compilation, conditional, exiting, GuardWalker.RegionOf(conditional));
            }

            throw new System.InvalidOperationException("no if marked /*S*/");
        }

        private static bool EndsInReturn(IOperation branch) =>
            branch switch
            {
                IReturnOperation => true,
                IBlockOperation block => block.Operations.Length > 0 && EndsInReturn(block.Operations[^1]),
                _ => false,
            };

        public static HandledBy Handled(string members)
        {
            var site = Site(members);
            return OtherCodeHandles.Find(site.Compilation, site.Conditional, site.Exiting, site.Region);
        }

        public static TracedBy Traced(string members)
        {
            var site = Site(members);
            return TracedExit.Find(site.Compilation, site.Conditional, site.Exiting, site.Region);
        }

        public static ElementFate Fate(string members)
        {
            var site = Site(members);
            return SkippedElementFate.Of(site.Compilation, site.Conditional, site.Exiting, site.Region);
        }
    }
}
