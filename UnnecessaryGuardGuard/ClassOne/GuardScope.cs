using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>One guard with its parts and the statement list it stands in, for the proof.</summary>
    internal sealed class GuardScope
    {
        private PartOperationsIndex? _partOperations;

        /// <summary>Builds the scope of a guard.</summary>
        /// <param name="site">The guard.</param>
        /// <param name="parts">The parts of its fire condition.</param>
        /// <param name="statementGuards">The guards of the member body that are whole statements, by statement.</param>
        public GuardScope(GuardSite site, ImmutableArray<FirePart> parts, IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            Site = site;
            Parts = parts;
            StatementGuards = statementGuards;
            Statement = StatementOf(site);
            List = Statement?.Parent as IBlockOperation;
            Index = List is null || Statement is null ? -1 : List.Operations.IndexOf(Statement);
        }

        /// <summary>The guard.</summary>
        public GuardSite Site { get; }

        /// <summary>The parts of the fire condition, in source order.</summary>
        public ImmutableArray<FirePart> Parts { get; }

        /// <summary>The guards of the member body that are whole statements, by statement.</summary>
        public IReadOnlyDictionary<IOperation, GuardSite> StatementGuards { get; }

        /// <summary>The statement that is the guard, or null for a guard inside a larger expression.</summary>
        public IOperation? Statement { get; }

        /// <summary>The statement list the guard stands in, or null.</summary>
        public IBlockOperation? List { get; }

        /// <summary>The position of the guard in <see cref="List"/>, or -1.</summary>
        public int Index { get; }

        /// <summary>All operations across <see cref="Parts"/> in source order, computed once per scope.</summary>
        internal IReadOnlyList<IOperation> AllPartOperations => GetPartOperations().AllOperations;

        /// <summary>Operations of every part up to and including <paramref name="part"/>, without copying.</summary>
        internal IReadOnlyList<IOperation> OperationsUpTo(FirePart part) => GetPartOperations().OperationsUpTo(part);

        /// <summary>Creates an appendable view starting with every part up to and including <paramref name="part"/>.</summary>
        internal RanOperationsList CreateRanUpTo(FirePart part) => GetPartOperations().CreateRanUpTo(part);

        /// <summary>The statement of a guard that is a whole statement: an <c>if</c>, or a helper call on its own.</summary>
        public static IOperation? StatementOf(GuardSite site)
        {
            switch (site.Operation)
            {
                case IConditionalOperation conditional when site.Node is IfStatementSyntax:
                    return conditional;
                case IInvocationOperation invocation:
                    return invocation.Parent as IExpressionStatementOperation;
                default:
                    return null;
            }
        }

        private PartOperationsIndex GetPartOperations()
        {
            PartOperationsIndex? existing = Volatile.Read(ref _partOperations);
            if (existing is not null)
            {
                return existing;
            }

            PartOperationsIndex created = PartOperationsIndex.Build(Parts);
            return Interlocked.CompareExchange(ref _partOperations, created, null) ?? created;
        }

        internal sealed class RanOperationsList : IReadOnlyList<IOperation>
        {
            private readonly PartOperationsIndex _index;
            private readonly IOperation[] _flat;
            private readonly int _prefixEnd;
            private List<(int Start, int End)>? _extras;
            private List<IOperation>? _fallback;

            internal RanOperationsList(PartOperationsIndex index, IOperation[] flat, int prefixEnd)
            {
                _index = index;
                _flat = flat;
                _prefixEnd = prefixEnd;
                Count = prefixEnd;
            }

            public int Count { get; private set; }

            public IOperation this[int index]
            {
                get
                {
                    if (index < 0)
                    {
                        throw new ArgumentOutOfRangeException(nameof(index));
                    }

                    if (index < _prefixEnd)
                    {
                        return _flat[index];
                    }

                    int offset = index - _prefixEnd;
                    if (_extras is not null)
                    {
                        for (int i = 0; i < _extras.Count; i++)
                        {
                            (int start, int end) = _extras[i];
                            int length = end - start;
                            if (offset < length)
                            {
                                return _flat[start + offset];
                            }

                            offset -= length;
                        }
                    }

                    if (_fallback is not null && offset < _fallback.Count)
                    {
                        return _fallback[offset];
                    }

                    throw new ArgumentOutOfRangeException(nameof(index));
                }
            }

            public void AddPart(FirePart part)
            {
                if (_index.TryGetRange(part, out int start, out int end))
                {
                    if (end > start)
                    {
                        (_extras ??= new List<(int Start, int End)>()).Add((start, end));
                        Count += end - start;
                    }

                    return;
                }

                List<IOperation> target = _fallback ??= new List<IOperation>();
                int before = target.Count;
                OperationWalk.Visit(part.Source, ref target, CollectOperation);
                Count += target.Count - before;
            }

            public IEnumerator<IOperation> GetEnumerator()
            {
                for (int i = 0; i < _prefixEnd; i++)
                {
                    yield return _flat[i];
                }

                if (_extras is not null)
                {
                    for (int i = 0; i < _extras.Count; i++)
                    {
                        (int start, int end) = _extras[i];
                        for (int j = start; j < end; j++)
                        {
                            yield return _flat[j];
                        }
                    }
                }

                if (_fallback is not null)
                {
                    for (int i = 0; i < _fallback.Count; i++)
                    {
                        yield return _fallback[i];
                    }
                }
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        internal sealed class PartOperationsIndex
        {
            private static readonly PartOperationsIndex Empty =
                new(Array.Empty<IOperation>(), Array.Empty<int>(), Array.Empty<int>(), new Dictionary<FirePart, int>());

            private readonly IOperation[] _flat;
            private readonly int[] _starts;
            private readonly int[] _ends;
            private readonly Dictionary<FirePart, int> _indexByPart;

            private PartOperationsIndex(IOperation[] flat, int[] starts, int[] ends, Dictionary<FirePart, int> indexByPart)
            {
                _flat = flat;
                _starts = starts;
                _ends = ends;
                _indexByPart = indexByPart;
            }

            public IReadOnlyList<IOperation> AllOperations => _flat;

            public static PartOperationsIndex Build(ImmutableArray<FirePart> parts)
            {
                if (parts.IsEmpty)
                {
                    return Empty;
                }

                var ops = new List<IOperation>();
                var starts = new int[parts.Length];
                var ends = new int[parts.Length];
                var indexByPart = new Dictionary<FirePart, int>(parts.Length);
                for (int i = 0; i < parts.Length; i++)
                {
                    FirePart part = parts[i];
                    starts[i] = ops.Count;
                    OperationWalk.Visit(part.Source, ref ops, CollectOperation);
                    ends[i] = ops.Count;
                    if (!indexByPart.ContainsKey(part))
                    {
                        indexByPart[part] = i;
                    }
                }

                return new PartOperationsIndex(ops.ToArray(), starts, ends, indexByPart);
            }

            public IReadOnlyList<IOperation> OperationsUpTo(FirePart part)
            {
                int end = EndOf(part);
                return end == _flat.Length ? _flat : new RangeSlice(_flat, end);
            }

            public RanOperationsList CreateRanUpTo(FirePart part) => new(this, _flat, EndOf(part));

            public bool TryGetRange(FirePart part, out int start, out int end)
            {
                if (_indexByPart.TryGetValue(part, out int index))
                {
                    start = _starts[index];
                    end = _ends[index];
                    return true;
                }

                start = 0;
                end = 0;
                return false;
            }

            private int EndOf(FirePart part) =>
                _indexByPart.TryGetValue(part, out int index) ? _ends[index] : _flat.Length;
        }

        private sealed class RangeSlice : IReadOnlyList<IOperation>
        {
            private readonly IOperation[] _flat;
            private readonly int _count;

            public RangeSlice(IOperation[] flat, int count)
            {
                _flat = flat;
                _count = count;
            }

            public int Count => _count;

            public IOperation this[int index] =>
                (uint)index < (uint)_count ? _flat[index] : throw new ArgumentOutOfRangeException(nameof(index));

            public IEnumerator<IOperation> GetEnumerator()
            {
                for (int i = 0; i < _count; i++)
                {
                    yield return _flat[i];
                }
            }

            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }

        private static bool CollectOperation(IOperation node, ref List<IOperation> collected)
        {
            collected.Add(node);
            return true;
        }
    }
}
