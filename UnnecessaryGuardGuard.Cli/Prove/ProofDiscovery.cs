using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Finds the guards whose narrowing override carries a <c>Proof:</c> line (spec 10.3).</summary>
    internal static class ProofDiscovery
    {
        public static ImmutableArray<ProofGuard> Find(Compilation compilation)
        {
            var found = ImmutableArray.CreateBuilder<ProofGuard>();
            foreach (var tree in compilation.SyntaxTrees)
            {
                var blocks = new Dictionary<TargetKey, OverrideBlock>();
                foreach (var block in OverrideParser.Parse(tree))
                {
                    if (block.Target is { } target && block.Ids.Any(DiagnosticIds.IsGuardNarrowing) && ProofNames.HasProofLine(block.Lines) && !blocks.ContainsKey(target))
                    {
                        blocks.Add(target, block);
                    }
                }

                if (blocks.Count == 0)
                {
                    continue;
                }

                var root = tree.GetRoot();
                var model = compilation.GetSemanticModel(tree);
                var seen = new HashSet<SyntaxNode>();
                foreach (var member in root.DescendantNodes().Where(IsBodyOwner))
                {
                    if (model.GetDeclaredSymbol(member) is not { } symbol || model.GetOperation(member) is not { } operation)
                    {
                        continue;
                    }

                    var (guards, _) = GuardFinder.Find(operation, model, symbol, isPackable: false);
                    foreach (var guard in guards)
                    {
                        if (!seen.Add(guard.Node)
                            || OverrideParser.InnermostTarget(root, guard.Location.SourceSpan.Start) is not { } key
                            || !blocks.TryGetValue(key, out var block))
                        {
                            continue;
                        }

                        found.Add(new ProofGuard(tree, guard, block, ProofNames.Parse(block.Lines), member));
                    }
                }
            }

            return found.OrderBy(g => g.Tree.FilePath, StringComparer.Ordinal).ThenBy(g => g.Site.Node.SpanStart).ToImmutableArray();
        }

        private static bool IsBodyOwner(SyntaxNode node) => node is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax;
    }
}
