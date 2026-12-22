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
                _byTree[tree] = new Lazy<TreeOverrides>(() =>
                {
                    var misplaced = ImmutableArray.CreateBuilder<MisplacedHeader>();
                    var blocks = OverrideParser.Parse(captured, misplaced);
                    return new TreeOverrides(blocks, misplaced.ToImmutable());
                });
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
        public IReadOnlyList<MisplacedHeader> MisplacedHeaders()
        {
            var all = new List<MisplacedHeader>();
            foreach (var tree in _orderedTrees)
            {
                all.AddRange(_byTree[tree].Value.Misplaced);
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
            return key is { } target && lazy.Value.ByTarget.TryGetValue(target, out var block) && block.Names(diagnostic.Id);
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
            if (key is not { } target || !lazy.Value.ByTarget.TryGetValue(target, out var block) || !block.Names(diagnostic.Id))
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
            public TreeOverrides(ImmutableArray<OverrideBlock> blocks, ImmutableArray<MisplacedHeader> misplaced)
            {
                Misplaced = misplaced;
                Blocks = blocks;
                foreach (var block in blocks)
                {
                    if (block.Target is { } target && !ByTarget.ContainsKey(target))
                    {
                        ByTarget.Add(target, block);
                    }
                }
            }

            public ImmutableArray<OverrideBlock> Blocks { get; }

            public ImmutableArray<MisplacedHeader> Misplaced { get; }

            public Dictionary<TargetKey, OverrideBlock> ByTarget { get; } = new();
        }
    }
}
