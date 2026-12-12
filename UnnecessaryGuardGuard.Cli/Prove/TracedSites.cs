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
    /// Which branches the deletion test (spec 10.3) switches off. <see cref="IsTraced(GuardSite)"/> is the one place that decides, from a
    /// analyzer's own trace rule (a site is tested when its rule is <c>trace:&lt;trace&gt;</c> or <c>own-meaning:&lt;reason&gt;</c>: the owner's
    /// bar is every undefended branch); assertions, dispatch arms and traceless sites (covered by their override's Proof) are never tested.
    /// </summary>
    internal static class TracedSites
    {
        /// <summary>True for a branch of any kind whose rule is <c>trace:&lt;trace&gt;</c> or <c>own-meaning:&lt;reason&gt;</c>.</summary>
        public static bool IsTraced(GuardSite site) =>
            IsTracedColumn(site.Columns);

        /// <summary>True for a drop whose trace column names a trace.</summary>
        public static bool IsTraced(DropSite drop) => IsTracedColumn(drop.Columns);

        private static bool IsTracedColumn(SiteColumns columns) => columns.Rule.StartsWith(TraceRule.TracedPrefix, StringComparison.Ordinal)
            || columns.Rule.StartsWith(TraceRule.OwnMeaningPrefix, StringComparison.Ordinal);

        /// <summary>The traced branches of one production project, in source order.</summary>
        public static ImmutableArray<TracedSite> Find(LoadedProject project, string solutionDirectory)
        {
            var found = new List<Found>();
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

                    var (guards, drops) = GuardFinder.Find(operation, model, symbol, isPackable: false);
                    var path = Path.GetRelativePath(solutionDirectory, tree.FilePath).Replace('\\', '/');
                    var memberName = ((symbol as IMethodSymbol)?.AssociatedSymbol ?? symbol).ToDisplayString();
                    foreach (var guard in guards.Where(IsTraced).Where(g => seen.Add(g.Node)))
                    {
                        found.Add(new Found(tree, guard.Node, member, path, memberName, GuardKinds.Name(guard.Kind), guard.Columns.Trace, guard.Location, guard.ConditionText, (number, mode) => SwitchSpecs.For(guard, number, mode)));
                    }

                    foreach (var drop in drops.Where(IsTraced).Where(d => seen.Add(d.Node)))
                    {
                        found.Add(new Found(tree, drop.Node, member, path, memberName, "drop", drop.Columns.Trace, drop.Location, drop.ConditionText, (number, mode) => SwitchSpecs.For(drop, number, mode)));
                    }
                }
            }

            var sites = ImmutableArray.CreateBuilder<TracedSite>(found.Count);
            foreach (var group in found.GroupBy(f => (f.Path, f.MemberName, f.KindName, Hash: StableHash.OfCondition(f.ConditionText))))
            {
                var ordinal = 0;
                foreach (var item in group.OrderBy(f => f.Node.SpanStart))
                {
                    var line = item.Tree.GetLineSpan(item.Location.SourceSpan).StartLinePosition.Line + 1;
                    var identity = string.Join("|", item.Path, item.MemberName, item.KindName, group.Key.Hash, (ordinal++).ToString(CultureInfo.InvariantCulture));
                    sites.Add(new TracedSite(project, item.Tree, item.Node, item.Member, item.KindName, item.Trace, item.SpecFor, item.Path, line, identity));
                }
            }

            return sites.OrderBy(s => s.RelativePath, StringComparer.Ordinal).ThenBy(s => s.Node.SpanStart).ToImmutableArray();
        }

        private sealed record Found(
            SyntaxTree Tree,
            SyntaxNode Node,
            SyntaxNode Member,
            string Path,
            string MemberName,
            string KindName,
            string Trace,
            Location Location,
            string ConditionText,
            Func<int, SwitchMode, SwitchSpec> SpecFor);

        private static bool IsUnder(string path, string directory) =>
            path.Length > 0 && Path.GetFullPath(path).StartsWith(Path.GetFullPath(directory), StringComparison.Ordinal);
    }
}
