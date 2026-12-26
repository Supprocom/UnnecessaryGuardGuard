using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The syntax a whole-program question starts from, read once per compilation over the trees in parallel, and the
    /// helper that runs such a question's own work in parallel. Every list is in the compilation's tree order and in source
    /// order within a tree, so an answer is the same in every run. Each part is built when it is first asked for.
    /// </summary>
    internal sealed class ProgramIndex
    {
        private static readonly ConditionalWeakTable<Compilation, ProgramIndex> OfCompilation = new();

        private readonly Lazy<TreeNodes[]> _trees;
        private readonly Lazy<Dictionary<SyntaxTree, TreeNodes>> _byTree;
        private readonly Lazy<Dictionary<string, List<SimpleNameSyntax>>> _names;

        private ProgramIndex(Compilation compilation)
        {
            _trees = new Lazy<TreeNodes[]>(() => InParallel(compilation.SyntaxTrees.ToArray(), TreeNodes.Read), LazyThreadSafetyMode.ExecutionAndPublication);
            _byTree = new Lazy<Dictionary<SyntaxTree, TreeNodes>>(() => _trees.Value.ToDictionary(static t => t.Tree), LazyThreadSafetyMode.ExecutionAndPublication);
            _names = new Lazy<Dictionary<string, List<SimpleNameSyntax>>>(BuildNames, LazyThreadSafetyMode.ExecutionAndPublication);
        }

        public static ProgramIndex Of(Compilation compilation) => OfCompilation.GetValue(compilation, static key => new ProgramIndex(key));

        /// <summary>The nodes of every tree, one entry per tree in the compilation's order.</summary>
        public IReadOnlyList<TreeNodes> Trees => _trees.Value;

        /// <summary>Every simple name of the compilation by its text.</summary>
        public Dictionary<string, List<SimpleNameSyntax>> Names => _names.Value;

        /// <summary>Every simple name in <paramref name="tree"/> with the given identifier text, in source order.</summary>
        public IReadOnlyList<SimpleNameSyntax> NamesInTree(SyntaxTree tree, string name) =>
            _byTree.Value.TryGetValue(tree, out TreeNodes? nodes)
                ? nodes.NamesOf(name)
                : Array.Empty<SimpleNameSyntax>();

        /// <summary>
        /// <paramref name="map"/> of every item, run in parallel, the results by the item's index. Each call runs under the
        /// limits and dial counter of the calling thread.
        /// </summary>
        public static TResult[] InParallel<TItem, TResult>(IReadOnlyList<TItem> items, Func<TItem, TResult> map)
        {
            var results = new TResult[items.Count];
            var limits = AnalysisLimits.Current;
            var dials = DialHits.Current;
            var stack = DeepStack.Current;
            Parallel.For(0, items.Count, index => DeepStack.Run(stack, () =>
            {
                using var limitScope = AnalysisLimits.Enter(limits);
                using var dialScope = dials?.Enter();
                results[index] = map(items[index]);
            }));
            return results;
        }

        private Dictionary<string, List<SimpleNameSyntax>> BuildNames()
        {
            var names = new Dictionary<string, List<SimpleNameSyntax>>(StringComparer.Ordinal);
            foreach (var tree in _trees.Value)
            {
                foreach (var name in tree.Identifiers)
                {
                    if (!names.TryGetValue(name.Identifier.ValueText, out var list))
                    {
                        list = new List<SimpleNameSyntax>();
                        names[name.Identifier.ValueText] = list;
                    }

                    list.Add(name);
                }
            }

            return names;
        }

        /// <summary>The nodes of one tree that a whole-program question starts from.</summary>
        internal sealed class TreeNodes
        {
            private readonly Lazy<Dictionary<string, List<SimpleNameSyntax>>> _byName;

            private TreeNodes(SyntaxTree tree, ImmutableArray<SimpleNameSyntax> identifiers, ImmutableArray<InvocationExpressionSyntax> invocations, ImmutableArray<ForEachStatementSyntax> forEachLoops, ImmutableArray<AssignmentExpressionSyntax> spreadAssignments)
            {
                Tree = tree;
                Identifiers = identifiers;
                Invocations = invocations;
                ForEachLoops = forEachLoops;
                SpreadAssignments = spreadAssignments;
                _byName = new Lazy<Dictionary<string, List<SimpleNameSyntax>>>(BuildByName, LazyThreadSafetyMode.ExecutionAndPublication);
            }

            public SyntaxTree Tree { get; }

            public ImmutableArray<SimpleNameSyntax> Identifiers { get; }

            public ImmutableArray<InvocationExpressionSyntax> Invocations { get; }

            public ImmutableArray<ForEachStatementSyntax> ForEachLoops { get; }

            /// <summary>The assignments whose value is a collection expression with a spread.</summary>
            public ImmutableArray<AssignmentExpressionSyntax> SpreadAssignments { get; }

            public IReadOnlyList<SimpleNameSyntax> NamesOf(string name) =>
                _byName.Value.TryGetValue(name, out List<SimpleNameSyntax>? list)
                    ? list
                    : Array.Empty<SimpleNameSyntax>();

            private Dictionary<string, List<SimpleNameSyntax>> BuildByName()
            {
                var map = new Dictionary<string, List<SimpleNameSyntax>>(StringComparer.Ordinal);
                foreach (SimpleNameSyntax identifier in Identifiers)
                {
                    if (!map.TryGetValue(identifier.Identifier.ValueText, out List<SimpleNameSyntax>? list))
                    {
                        list = new List<SimpleNameSyntax>();
                        map[identifier.Identifier.ValueText] = list;
                    }

                    list.Add(identifier);
                }

                return map;
            }

            public static TreeNodes Read(SyntaxTree tree)
            {
                var identifiers = ImmutableArray.CreateBuilder<SimpleNameSyntax>();
                var invocations = ImmutableArray.CreateBuilder<InvocationExpressionSyntax>();
                var forEachLoops = ImmutableArray.CreateBuilder<ForEachStatementSyntax>();
                var spreads = ImmutableArray.CreateBuilder<AssignmentExpressionSyntax>();
                foreach (var node in tree.GetRoot().DescendantNodes())
                {
                    switch (node)
                    {
                        case SimpleNameSyntax name:
                            identifiers.Add(name);
                            break;
                        case InvocationExpressionSyntax call:
                            invocations.Add(call);
                            break;
                        case ForEachStatementSyntax loop:
                            forEachLoops.Add(loop);
                            break;
                        case AssignmentExpressionSyntax { Right: CollectionExpressionSyntax collection } assignment when collection.Elements.OfType<SpreadElementSyntax>().Any():
                            spreads.Add(assignment);
                            break;
                        default:
                            break;
                    }
                }

                return new TreeNodes(tree, identifiers.ToImmutable(), invocations.ToImmutable(), forEachLoops.ToImmutable(), spreads.ToImmutable());
            }
        }
    }
}
