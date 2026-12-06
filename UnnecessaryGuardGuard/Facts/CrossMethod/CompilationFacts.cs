using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The facts that come from outside a method (spec section 3, items 5 to 8): what every caller passes to a
    /// parameter, what every constructor leaves in a readonly field or write-once property, what a method returns, and
    /// which methods are pure predicates. One instance serves a compilation. Answers are computed on first request and
    /// cached per symbol. A cycle, a chain deeper than <see cref="MaxDepth"/> and a request after the time cap
    /// <see cref="TimeCap"/> give no knowledge (Top). The cap and the depth are release constants, not settings (spec 14).
    /// </summary>
    internal sealed partial class CompilationFacts : ISymbolFacts
    {
        /// <summary>How deep one answer may reach into the answers it needs.</summary>
        public const int MaxDepth = 8;

        /// <summary>The wall time all cross-method computations of a compilation may use together.</summary>
        public static readonly TimeSpan TimeCap = TimeSpan.FromSeconds(2);

        private readonly object _gate = new();
        private readonly Compilation _compilation;
        private readonly bool _isPackable;
        private readonly TimeSpan _cap;
        private readonly Stopwatch _clock = new();
        private readonly BodySource _bodies;
        private readonly Dictionary<ISymbol, ValueFact> _facts = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _active = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _cyclic = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _activePure = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, bool> _pure = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<SyntaxNode, MethodFacts?> _methodFacts = new();
        private readonly ConcurrentDictionary<ISymbol, ThrowHelperSummary?> _helpers = new(SymbolEqualityComparer.Default);
        private CallIndex? _index;
        private int _depth;

        public CompilationFacts(Compilation compilation, bool isPackable)
            : this(compilation, isPackable, TimeCap)
        {
        }

        internal CompilationFacts(Compilation compilation, bool isPackable, TimeSpan cap)
        {
            _compilation = compilation;
            _isPackable = isPackable;
            _cap = cap;
            _bodies = new BodySource(compilation);
        }

        /// <inheritdoc />
        public ValueFact FactOf(ISymbol symbol)
        {
            ISymbol key = symbol.OriginalDefinition;
            if (key is not (IParameterSymbol or IFieldSymbol or IPropertySymbol or IMethodSymbol))
            {
                return ValueFact.Top;
            }

            lock (_gate)
            {
                if (TimeIsUp)
                {
                    return ContractFactOf(key);
                }

                if (_facts.TryGetValue(key, out ValueFact? cached))
                {
                    return cached;
                }

                if (_depth >= MaxDepth)
                {
                    return ContractFactOf(key);
                }

                if (!_active.Add(key))
                {
                    // A symbol that needs itself: the whole cycle is Top, so the one that asked first gets no fact either.
                    _cyclic.Add(key);
                    return ContractFactOf(key);
                }

                ValueFact result = ValueFact.Top;
                Enter();
                try
                {
                    result = Compute(key);
                }
                finally
                {
                    Leave();
                    _active.Remove(key);
                }

                if (_cyclic.Remove(key))
                {
                    result = ValueFact.Top;
                }

                var contract = ContractFactOf(key);
                if (!ReferenceEquals(contract, ValueFact.Top))
                {
                    var met = result.Meet(contract);
                    result = met.IsEmpty ? contract : met;
                }

                _facts[key] = result;
                return result;
            }
        }

        /// <inheritdoc />
        public bool IsPure(IMethodSymbol method)
        {
            ISymbol key = method.OriginalDefinition;
            lock (_gate)
            {
                if (_pure.TryGetValue(key, out bool known))
                {
                    return known;
                }

                if (TimeIsUp || _depth >= MaxDepth || !_activePure.Add(key))
                {
                    return false;
                }

                bool result = false;
                Enter();
                try
                {
                    result = ComputePurity((IMethodSymbol)key);
                }
                finally
                {
                    Leave();
                    _activePure.Remove(key);
                }

                _pure[key] = result;
                return result;
            }
        }

        /// <inheritdoc />
        public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method)
        {
            if (method.OriginalDefinition.DeclaringSyntaxReferences.IsEmpty)
            {
                return null;
            }

            return _helpers.GetOrAdd(method.OriginalDefinition, DetectThrowHelper);
        }

        private bool TimeIsUp => _clock.Elapsed >= _cap;

        private void Enter()
        {
            if (_depth == 0)
            {
                _clock.Start();
            }

            _depth++;
        }

        private void Leave()
        {
            _depth--;
            if (_depth == 0)
            {
                _clock.Stop();
            }
        }

        private CallIndex Index => _index ??= CallIndex.Build(_compilation, _bodies);

        private ValueFact Compute(ISymbol symbol) =>
            symbol switch
            {
                IParameterSymbol parameter => ParameterFact(parameter),
                IFieldSymbol field => FieldFact(field),
                IPropertySymbol property => PropertyFact(property),
                IMethodSymbol method => ReturnFact(method),
                _ => ValueFact.Top,
            };

        /// <summary>The facts of a method body, computed once; null when the engine has no graph for the body.</summary>
        private MethodFacts? MethodFactsOf(IMethodSymbol method, IOperation root)
        {
            if (_methodFacts.TryGetValue(root.Syntax, out MethodFacts? cached))
            {
                return cached;
            }

            MethodFacts? facts = MethodFacts.Create(method, root, _isPackable, this);
            _methodFacts[root.Syntax] = facts;
            return facts;
        }

        /// <summary>Every operation of a body, except those inside a lambda or local function nested in it.</summary>
        private static IEnumerable<IOperation> OwnOperations(IOperation root)
        {
            var pending = new Stack<IOperation>();
            pending.Push(root);
            while (pending.Count > 0)
            {
                IOperation current = pending.Pop();
                yield return current;
                foreach (IOperation child in current.ChildOperations)
                {
                    if (child is not (IAnonymousFunctionOperation or ILocalFunctionOperation))
                    {
                        pending.Push(child);
                    }
                }
            }
        }
    }
}
