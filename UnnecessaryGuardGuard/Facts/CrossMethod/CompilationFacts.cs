using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The facts that come from outside a method (spec section 3, items 5 to 8): what every caller passes to a
    /// parameter, what every constructor leaves in a readonly field or write-once property, what a method returns, and
    /// which methods are pure predicates. One instance serves a compilation. Answers are computed on first request and
    /// cached per symbol. A cycle, a chain deeper than <see cref="MaxDepth"/> and a question that needs more than
    /// <see cref="StepBudget"/> steps give no knowledge (Top). Every question is a request with its own budget (see
    /// <c>CompilationFacts.Requests.cs</c>), so answers do not depend on timing or on the order of questions. The budget and the depth are
    /// release constants, not settings (spec 14).
    /// </summary>
    internal sealed partial class CompilationFacts : ISymbolFacts
    {
        /// <summary>How deep one answer may reach into the answers it needs.</summary>
        public const int MaxDepth = 8;

        /// <summary>The engine steps one question to the facts may use, counting every nested question and every engine run it needs.</summary>
        public const int StepBudget = UnnecessaryGuardGuard.Analysis.Budgets.CrossMethodSteps;

        private readonly object _gate = new();
        private readonly Compilation _compilation;
        private readonly bool _isPackable;
        private readonly int _stepBudget;
        private readonly int _refinementDepth;
        private readonly BodySource _bodies;
        private readonly ConcurrentDictionary<ISymbol, ThrowHelperSummary?> _helpers = new(SymbolEqualityComparer.Default);
        private readonly Lazy<CallIndex> _index;
        private readonly RouteMode _mode;

        public CompilationFacts(Compilation compilation, bool isPackable)
            : this(compilation, isPackable, StepBudget, UnnecessaryGuardGuard.Analysis.Budgets.RefinementDepth)
        {
        }

        internal CompilationFacts(Compilation compilation, bool isPackable, int stepBudget, int refinementDepth = UnnecessaryGuardGuard.Analysis.Budgets.RefinementDepth)
        {
            _compilation = compilation;
            _isPackable = isPackable;
            _stepBudget = stepBudget;
            _refinementDepth = refinementDepth;
            _bodies = new BodySource(compilation);
            _index = new Lazy<CallIndex>(() => CallIndex.Build(compilation, _bodies, isPackable), System.Threading.LazyThreadSafetyMode.ExecutionAndPublication);
            _mode = RouteMode.Strict;
        }

        // The same compilation, bodies and call index, asked under another mode: its own answers, cached on its own.
        private CompilationFacts(CompilationFacts core, RouteMode mode)
        {
            _compilation = core._compilation;
            _isPackable = core._isPackable;
            _stepBudget = core._stepBudget;
            _refinementDepth = core._refinementDepth;
            _bodies = core._bodies;
            _index = core._index;
            _mode = mode;
        }

        /// <summary>The same facts under another mode (what the proof may take as fact about the routes).</summary>
        public CompilationFacts ForMode(RouteMode mode) => mode == _mode ? this : new CompilationFacts(this, mode);

        /// <summary>The mode these facts answer under.</summary>
        public RouteMode Mode => _mode;

        /// <summary>The routes in the code that can break a caller or write fact.</summary>
        public BreakRoutes Routes => Index.Routes;

        // A packable library's public members have callers outside, unless the proof takes its entries as closed.
        private bool OpenToOutside => _isPackable && _mode != RouteMode.AssumeEntriesClosed;

        /// <inheritdoc />
        public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method)
        {
            if (method.OriginalDefinition.DeclaringSyntaxReferences.IsEmpty)
            {
                return null;
            }

            return _helpers.GetOrAdd(method.OriginalDefinition, DetectThrowHelper);
        }

        private CallIndex Index => _index.Value;

        private ValueFact Compute(Request request, ISymbol symbol) =>
            symbol switch
            {
                IParameterSymbol parameter => ParameterFact(request, parameter),
                IFieldSymbol field => FieldFact(request, field),
                IPropertySymbol property => PropertyFact(request, property),
                IMethodSymbol method => ReturnFact(request, method),
                _ => ValueFact.Top,
            };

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
