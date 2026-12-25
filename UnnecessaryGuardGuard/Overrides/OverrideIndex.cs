using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Overrides
{
    /// <summary>
    /// Finds the override block that covers a diagnostic. Trees are parsed lazily and once; only the trees given at
    /// construction (the analyzed ones) are looked at.
    /// </summary>
    internal sealed class OverrideIndex : IOverrideIndex
    {
        private const string RequiredLine = "Why:";

        private readonly Dictionary<SyntaxTree, Lazy<TreeOverrides>> _byTree = new();
        private readonly ImmutableArray<SyntaxTree> _orderedTrees;

        public OverrideIndex(IEnumerable<SyntaxTree> analyzedTrees)
        {
            _orderedTrees = analyzedTrees.OrderBy(tree => tree.FilePath, StringComparer.Ordinal).ToImmutableArray();
            foreach (var tree in _orderedTrees)
            {
                var captured = tree;
                _byTree[tree] = new Lazy<TreeOverrides>(() => new TreeOverrides(OverrideParser.Parse(captured)));
            }
        }

        /// <inheritdoc />
        public IReadOnlyList<OverrideBlock> AllBlocks()
        {
            var all = new List<OverrideBlock>();
            foreach (var tree in _orderedTrees)
            {
                all.AddRange(_byTree[tree].Value.Blocks);
            }

            return all;
        }

        /// <inheritdoc />
        public bool WouldCover(Diagnostic diagnostic)
        {
            var tree = diagnostic.Location.SourceTree;
            if (tree is null || !_byTree.TryGetValue(tree, out var lazy))
            {
                return false;
            }

            var key = OverrideParser.InnermostTarget(tree.GetRoot(), diagnostic.Location.SourceSpan.Start);
            return key is { } target && lazy.Value.Naming(target, diagnostic.Id) is not null;
        }

        /// <inheritdoc />
        public bool TryCover(Diagnostic diagnostic)
        {
            var tree = diagnostic.Location.SourceTree;
            if (tree is null || !_byTree.TryGetValue(tree, out var lazy))
            {
                return false;
            }

            var key = OverrideParser.InnermostTarget(tree.GetRoot(), diagnostic.Location.SourceSpan.Start);
            if (key is not { } target || lazy.Value.Naming(target, diagnostic.Id) is not { } block)
            {
                return false;
            }

            block.MarkUsed(diagnostic.Id);
            if (!block.HasLine(RequiredLine))
            {
                block.RecordMissing(diagnostic.Id, ImmutableArray.Create(RequiredLine));
            }

            return true;
        }

        private sealed class TreeOverrides
        {
            public TreeOverrides(ImmutableArray<OverrideBlock> blocks)
            {
                Blocks = blocks;
                foreach (var block in blocks)
                {
                    if (block.Target is { } target)
                    {
                        // Blocks arrive in source order: the one nearest the statement is asked first.
                        _byTarget[target] = _byTarget.TryGetValue(target, out var above) ? above.Insert(0, block) : ImmutableList.Create(block);
                    }
                }
            }

            public ImmutableArray<OverrideBlock> Blocks { get; }

            private readonly Dictionary<TargetKey, ImmutableList<OverrideBlock>> _byTarget = new();

            /// <summary>The block that covers <paramref name="id"/> at the target: a second one that names it covers nothing.</summary>
            public OverrideBlock? Naming(TargetKey target, string id) =>
                _byTarget.TryGetValue(target, out var blocks) ? blocks.FirstOrDefault(block => block.Names(id)) : null;
        }
    }
}
