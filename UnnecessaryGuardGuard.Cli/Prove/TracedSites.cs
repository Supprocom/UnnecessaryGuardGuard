using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// Which branches the deletion test (spec 10.3) switches off. <see cref="IsTraced"/> is the one place that decides, from a
    /// site's kind and its trace column; assertions and traceless sites are never tested.
    /// </summary>
    internal static class TracedSites
    {
        private static readonly string[] Traces = { "throws", "returns-failure", "logs", "counts", "reason" };

        /// <summary>True for a narrowing branch with a trace: replace, clamp, skip or swallow whose trace column names one.</summary>
        public static bool IsTraced(GuardSite site) =>
            site.Kind is GuardKind.Replace or GuardKind.Clamp or GuardKind.Skip or GuardKind.Swallow
            && Traces.Contains(site.Columns.Trace, StringComparer.Ordinal);

        /// <summary>The traced branches of one production project, in source order.</summary>
        public static ImmutableArray<TracedSite> Find(LoadedProject project, string solutionDirectory)
        {
            var found = new List<(SyntaxTree Tree, GuardSite Site, SyntaxNode Member, string Path, string MemberName)>();
            foreach (var tree in project.Compilation.SyntaxTrees)
            {
                if (!IsUnder(tree.FilePath, solutionDirectory) || SolutionCopy.IsSkipped(Path.GetRelativePath(solutionDirectory, tree.FilePath)))
                {
                    continue;
                }

                var root = tree.GetRoot();
                var model = project.Compilation.GetSemanticModel(tree);
                var seen = new HashSet<SyntaxNode>();
                foreach (var member in root.DescendantNodes().Where(node => node is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax))
                {
                    if (model.GetDeclaredSymbol(member) is not { } symbol || model.GetOperation(member) is not { } operation)
                    {
                        continue;
                    }

                    var (guards, _) = GuardFinder.Find(operation, model, symbol, isPackable: false);
                    foreach (var guard in guards.Where(IsTraced).Where(g => seen.Add(g.Node)))
                    {
                        var path = Path.GetRelativePath(solutionDirectory, tree.FilePath).Replace('\\', '/');
                        found.Add((tree, guard, member, path, ((symbol as IMethodSymbol)?.AssociatedSymbol ?? symbol).ToDisplayString()));
                    }
                }
            }

            var sites = ImmutableArray.CreateBuilder<TracedSite>(found.Count);
            foreach (var group in found.GroupBy(f => (f.Path, f.MemberName, f.Site.Kind, Hash: StableHash.OfCondition(f.Site.ConditionText))))
            {
                var ordinal = 0;
                foreach (var item in group.OrderBy(f => f.Site.Node.SpanStart))
                {
                    var line = item.Tree.GetLineSpan(item.Site.Location.SourceSpan).StartLinePosition.Line + 1;
                    var identity = string.Join("|", item.Path, item.MemberName, GuardKinds.Name(item.Site.Kind), group.Key.Hash, (ordinal++).ToString(CultureInfo.InvariantCulture));
                    sites.Add(new TracedSite(project, item.Tree, item.Site, item.Member, item.Path, line, identity));
                }
            }

            return sites.OrderBy(s => s.RelativePath, StringComparer.Ordinal).ThenBy(s => s.Site.Node.SpanStart).ToImmutableArray();
        }

        private static bool IsUnder(string path, string directory) =>
            path.Length > 0 && Path.GetFullPath(path).StartsWith(Path.GetFullPath(directory), StringComparison.Ordinal);
    }
}
