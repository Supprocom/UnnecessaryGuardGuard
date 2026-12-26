using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The facts that come from outside a method (spec section 3, items 5 to 8): what every caller passes to a
    /// parameter, what every constructor leaves in a readonly field or write-once property, what a method returns, and
    /// which methods are pure predicates. One instance serves a compilation. Answers are computed on first request and
    /// cached per symbol. A cycle, a chain deeper than <see cref="MaxDepth"/> and a question that needs more steps than the
    /// cross-method budget give no knowledge (Top). Every question is a request with its own budget (see
    /// <c>CompilationFacts.Requests.cs</c>), so answers do not depend on timing or on the order of questions. The budget and the depth are
    /// settings (<c>ugg_limit_cross_method_steps</c>, <c>ugg_limit_cross_method_depth</c>), read once per compilation.
    /// </summary>
    internal sealed partial class CompilationFacts : ISymbolFacts
    {
        /// <summary>How deep one answer may reach into the answers it needs (the <c>ugg_limit_cross_method_depth</c> setting).</summary>
        public int MaxDepth => _limits.CrossMethodDepth;

        private readonly Compilation _compilation;

        /// <summary>The compilation these facts are of.</summary>
        internal Compilation Compilation => _compilation;
        private readonly bool _isPackable;
        private readonly bool _hasInternalsVisibleTo;
        private readonly bool _hasContractAttributes;
        private readonly AnalysisLimits _limits;
        private readonly BodySource _bodies;
        private readonly ConcurrentDictionary<ISymbol, Tracked<ThrowHelperSummary?>> _helpers = new(SymbolEqualityComparer.Default);
        private readonly Answers _across;
        private readonly Lazy<CallIndex> _index;
        private readonly Lazy<INamedTypeSymbol[]> _sourceNamedTypes;
        private readonly RouteMode _mode;
        private readonly IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>>? _removedByTree;
        private readonly ConcurrentDictionary<RouteMode, CompilationFacts> _viewsByMode;

        public CompilationFacts(Compilation compilation, bool isPackable)
            : this(compilation, isPackable, AnalysisLimits.Defaults)
        {
        }

        internal CompilationFacts(Compilation compilation, bool isPackable, int stepBudget)
            : this(compilation, isPackable, AnalysisLimits.Defaults with { CrossMethodSteps = stepBudget })
        {
        }

        /// <summary>The facts of a compilation, with the compilation's limits: every question runs under them, whatever tree asks.</summary>
        internal CompilationFacts(Compilation compilation, bool isPackable, AnalysisLimits limits)
        {
            _compilation = compilation;
            _isPackable = isPackable;
            _hasInternalsVisibleTo = DetectInternalsVisibleTo(compilation);
            _hasContractAttributes = Contract.ExistsIn(compilation);
            _limits = limits;
            _bodies = new BodySource(compilation);
            _index = new Lazy<CallIndex>(() => CallIndex.Build(compilation, _bodies, isPackable, _hasContractAttributes), System.Threading.LazyThreadSafetyMode.ExecutionAndPublication);
            _sourceNamedTypes = new Lazy<INamedTypeSymbol[]>(() => ListSourceNamedTypes().ToArray(), System.Threading.LazyThreadSafetyMode.ExecutionAndPublication);
            _mode = RouteMode.Strict;
            _across = new Answers();
            _viewsByMode = new ConcurrentDictionary<RouteMode, CompilationFacts>();
            _viewsByMode[RouteMode.Strict] = this;
            ShareSlots();
        }

        // The same compilation, bodies and call index, asked under another mode or set of removed checks.
        private CompilationFacts(
            CompilationFacts core,
            RouteMode mode,
            IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>>? removedByTree,
            ConcurrentDictionary<RouteMode, CompilationFacts>? sharedModeGroup = null)
        {
            _compilation = core._compilation;
            _isPackable = core._isPackable;
            _hasInternalsVisibleTo = core._hasInternalsVisibleTo;
            _hasContractAttributes = core._hasContractAttributes;
            _limits = core._limits;
            _bodies = core._bodies;
            _index = core._index;
            _sourceNamedTypes = core._sourceNamedTypes;
            _mode = mode;
            _removedByTree = removedByTree is { Count: > 0 } ? removedByTree : null;
            ProofObserver = core.ProofObserver;
            TreeLimits = core.TreeLimits;
            _across = core._across;
            _viewsByMode = sharedModeGroup ?? new ConcurrentDictionary<RouteMode, CompilationFacts>();
            _viewsByMode[mode] = this;
            ShareSlots();
        }

        /// <summary>The limits of one tree of the compilation; null outside an analysis, where every body has the compilation's.</summary>
        public System.Func<SyntaxTree, AnalysisLimits>? TreeLimits { get; init; }

        /// <summary>
        /// A method is read under its own file's limits, so what is known of it does not depend on who asks. A question itself
        /// runs under the compilation's, whatever body it was asked from.
        /// </summary>
        internal AnalysisLimits.Scope EnterLimitsOf(IOperation body) =>
            AnalysisLimits.Enter(TreeLimits?.Invoke(body.Syntax.SyntaxTree) ?? _limits);

        /// <summary>Told of every reason a message builds in this compilation's analysis (a test of the reasons); null in a build.</summary>
        public System.Action<ClassOne.ProofReason>? ProofObserver { get; set; }

        /// <inheritdoc />
        public CompilationFacts? UnderlyingCompilationFacts => this;

        /// <inheritdoc />
        public bool SeedsFields => false;

        /// <summary>The same facts under another mode (what the proof may take as fact about the routes).</summary>
        public CompilationFacts ForMode(RouteMode mode) =>
            mode == _mode
                ? this
                : _viewsByMode.GetOrAdd(mode, targetMode => new CompilationFacts(this, targetMode, _removedByTree, _viewsByMode));

        /// <summary>The same facts with the checks in <paramref name="removedByTree"/> treated as already deleted.</summary>
        public CompilationFacts WithRemovedConditions(IReadOnlyDictionary<SyntaxTree, ImmutableArray<TextSpan>>? removedByTree) =>
            removedByTree is not { Count: > 0 }
                ? (_removedByTree is null ? this : new CompilationFacts(this, _mode, removedByTree: null))
                : new CompilationFacts(this, _mode, removedByTree);

        /// <summary>The removed checks that reach into <paramref name="root"/>, or null when none does.</summary>
        internal IReadOnlyList<TextSpan>? RemovedConditionsIn(IOperation root)
        {
            SyntaxTree tree = root.Syntax.SyntaxTree;
            TextSpan region = root.Syntax.Span;
            ImmutableArray<TextSpan> spans = default;
            bool any = _removedByTree is not null && _removedByTree.TryGetValue(tree, out spans);
            Footprint.Current?.Read(tree, region, any ? spans : null);
            if (!any)
            {
                return null;
            }

            TextSpan[] inside = spans.Where(span => span.OverlapsWith(region)).ToArray();
            return inside.Length > 0 ? inside : null;
        }

        internal bool IsRemovedCondition(SyntaxTree tree, TextSpan conditionSpan)
        {
            ImmutableArray<TextSpan> spans = default;
            bool any = _removedByTree is not null && _removedByTree.TryGetValue(tree, out spans);
            Footprint.Current?.Read(tree, conditionSpan, any ? spans : null);
            if (!any)
            {
                return false;
            }

            foreach (TextSpan span in spans)
            {
                if (span.Contains(conditionSpan))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The mode these facts answer under.</summary>
        public RouteMode Mode => _mode;

        /// <summary>The routes in the code that can break a caller or write fact.</summary>
        public BreakRoutes Routes => Index.Routes;

        /// <summary>
        /// True when a reflection, backing-field, or deserialization route in the analysed code can write this property
        /// (or its backing field) under the current route mode.
        /// </summary>
        internal bool MayBeWrittenByRoute(ISymbol member)
        {
            BreakRoutes routes = Routes;
            if (!routes.HasPotentialMemberWriteRoutes)
            {
                return false;
            }

            RouteWriteKind status = routes.WriteKindOfKey(BreakRoutes.KeyOf(member));
            if (status == RouteWriteKind.Definite)
            {
                return true;
            }

            if (status == RouteWriteKind.UnresolvedOnly)
            {
                SolveReceipt.NoteUncacheable();
                Footprint.Current?.ReadMode(strict: true, missed: false, closed: true);
                return _mode != RouteMode.AssumeUnresolvedMiss;
            }

            return false;
        }

        /// <summary>True when the compilation grants <c>[InternalsVisibleTo]</c> to another assembly.</summary>
        public bool HasInternalsVisibleTo => _hasInternalsVisibleTo;

        /// <summary>True when <paramref name="member"/> may have callers or writers outside this compilation under the current mode (Option 2A).</summary>
        internal bool IsOpenToOutside(ISymbol member)
        {
            bool reachable = FactContext.IsReachableFromOutside(member, _hasInternalsVisibleTo);
            Footprint.Current?.ReadMode(strict: reachable, missed: reachable, closed: false);
            return reachable && _mode != RouteMode.AssumeEntriesClosed;
        }

        private static bool DetectInternalsVisibleTo(Compilation compilation)
        {
            foreach (AttributeData attribute in compilation.Assembly.GetAttributes())
            {
                if (Engine.WellKnown.IsLibraryType(attribute.AttributeClass, "System.Runtime.CompilerServices.InternalsVisibleToAttribute"))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The cached semantic model for <paramref name="tree"/>.</summary>
        internal SemanticModel ModelOf(SyntaxTree tree) => _bodies.ModelOf(tree);

        /// <summary>Seeds already-bound compiler operation blocks so <see cref="BodySource"/> and <see cref="CallIndex"/> need not re-bind them.</summary>
        internal void SeedOperationBlocks(ISymbol owningSymbol, ImmutableArray<IOperation> blocks) =>
            _bodies.SeedOperationBlocks(owningSymbol, blocks);

        /// <inheritdoc />
        public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method)
        {
            IMethodSymbol original = method.OriginalDefinition;
            if (original.DeclarationsIn(_compilation).IsEmpty)
            {
                return null;
            }

            Tracked<ThrowHelperSummary?> helper = _helpers.GetOrAdd(original, target =>
            {
                using SolveReceipt.Scope suspended = SolveReceipt.Suspend();
                return TrackThrowHelper(target);
            });
            Footprint.Use(helper.Reads);
            SolveReceipt.Current?.RecordThrowHelper(original, helper.Value);
            return helper.Value;
        }

        /// <inheritdoc />
        public IOperation? ForwardedReturnOf(IMethodSymbol method)
        {
            bool replaceable = method.IsAbstract || method.IsVirtual || (method.IsOverride && !method.IsSealed)
                || method.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface;
            if (replaceable || method.MethodKind is not MethodKind.Ordinary || method.IsAsync || method.IsExtern || method.ReturnsVoid
                || method.RefKind != RefKind.None || System.Linq.Enumerable.Any(method.Parameters, parameter => parameter.RefKind != RefKind.None))
            {
                return null;
            }

            if (_bodies.BodyOf(method)?.Root is not IMethodBodyOperation body)
            {
                return null;
            }

            IBlockOperation? block = body.BlockBody ?? body.ExpressionBody;
            return block is { Operations: [IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned }] } ? returned : null;
        }

        private CallIndex Index => _index.Value;

        internal bool CallsDirectly(IMethodSymbol caller, IMethodSymbol callee)
        {
            foreach (CallSite site in Index.SitesOf(callee.OriginalDefinition))
            {
                if (site.Function is { } fn && SymbolEqualityComparer.Default.Equals(fn.OriginalDefinition, caller.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        private ValueFact Compute(Request request, ISymbol symbol) =>
            symbol switch
            {
                IParameterSymbol parameter => ParameterFact(request, parameter),
                IFieldSymbol field => OfStored(FieldFact(request, field), field.Type),
                IPropertySymbol property => OfStored(PropertyFact(request, property), property.Type),
                IMethodSymbol method => ReturnFact(request, method),
                _ => ValueFact.Top,
            };

        // What a field or property holds is joined over its writes, and an Add is not a write: the length of a collection that
        // can change is no fact of the member.
        private ValueFact OfStored(ValueFact written, ITypeSymbol type) =>
            FactTransfer.HasImmutableLength(type, _compilation) ? written : FactState.WithoutLength(written);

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
