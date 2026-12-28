using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The effect of an operation on a state: assignments, increments, declarations, by-reference arguments and
    /// calls. Operations that evaluate conditionally do not occur: the control flow graph has already split them.
    /// </summary>
    internal sealed class FactTransfer
    {
        private readonly FactContext _context;
        private readonly FactEvaluator _evaluator;
        private readonly System.Func<IOperation, bool>? _isRemoved;
        // Solved states are cached and read by every thread, and a read applies operations: so the plans are written by many threads. A
        // plan reads the context's outside facts (which fields are shared), so each view of them keeps its own.
        private readonly System.Collections.Concurrent.ConcurrentDictionary<(TrackedValue Key, IOperation Value), StorePlan> _storePlans = new(StorePlanKeyComparer.Instance);

        private readonly record struct StorePlan(bool HasSideEffects, FactDefinition? Definition, bool CanHaveHalfRelation);

        private sealed class StorePlanKeyComparer : System.Collections.Generic.IEqualityComparer<(TrackedValue Key, IOperation Value)>
        {
            public static StorePlanKeyComparer Instance { get; } = new();

            public bool Equals((TrackedValue Key, IOperation Value) x, (TrackedValue Key, IOperation Value) y) =>
                ReferenceEquals(x.Value, y.Value) && x.Key.Equals(y.Key);

            public int GetHashCode((TrackedValue Key, IOperation Value) obj) =>
                unchecked((obj.Key.GetHashCode() * 397) ^ System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj.Value));
        }

        private static readonly ConditionalWeakTable<Compilation, ConditionalWeakTable<IOperation, TextSpan[]>> ConditionalCallsCache = new();

        private TextSpan[]? _conditionalCalls;

        /// <summary>Builds a transfer function for one method.</summary>
        public FactTransfer(FactContext context, FactEvaluator evaluator, System.Func<IOperation, bool>? isRemoved = null)
        {
            _context = context;
            _evaluator = evaluator;
            _isRemoved = isRemoved;
        }

        /// <summary>The state after the operation and everything inside it ran, in evaluation order.</summary>
        public FactState Apply(FactState state, IOperation operation) => Walk(state, operation, havoc: false);

        /// <summary>
        /// The state after the operation ran in some unknown order and some unknown number of times: every value it
        /// may write is forgotten instead of computed. Used for code of a <c>finally</c> block.
        /// </summary>
        public FactState Havoc(FactState state, IOperation operation) => Walk(state, operation, havoc: true);

        /// <summary>The state after the tracked value <paramref name="key"/> was assigned <paramref name="value"/>.</summary>
        public FactState AssignKey(FactState state, TrackedValue key, IOperation value) => Store(state, key, value, havoc: false);

        private static bool HasLocalSideEffects(IOperation operation)
        {
            var state = new SideEffectScanState();
            OperationWalk.Visit(operation, ref state, VisitSideEffectNode);
            return state.HasSideEffects
                || (state.PendingOutLocals is not null && HasUnfreshOutLocal(operation, state.PendingOutLocals));
        }

        private static bool VisitSideEffectNode(IOperation node, ref SideEffectScanState state)
        {
            if (node is IAssignmentOperation or IIncrementOrDecrementOperation)
            {
                state.HasSideEffects = true;
                return false;
            }

            if (node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } arg)
            {
                if (arg.Parameter is { RefKind: RefKind.Out }
                    && arg.Value is IDeclarationExpressionOperation { Expression: ILocalReferenceOperation outLoc })
                {
                    (state.PendingOutLocals ??= new List<ILocalSymbol>()).Add(outLoc.Local);
                    return true;
                }

                state.HasSideEffects = true;
                return false;
            }

            return true;
        }

        private static bool HasUnfreshOutLocal(IOperation root, List<ILocalSymbol> outLocals)
        {
            var counts = new Dictionary<ISymbol, int>(outLocals.Count, SymbolEqualityComparer.Default);
            for (int i = 0; i < outLocals.Count; i++)
            {
                counts[outLocals[i]] = 0;
            }

            OperationWalk.Visit(root, ref counts, CountLocalReference);
            foreach (int count in counts.Values)
            {
                if (count != 1)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool CountLocalReference(IOperation node, ref Dictionary<ISymbol, int> counts)
        {
            if (node is ILocalReferenceOperation localRef && counts.TryGetValue(localRef.Local, out int count))
            {
                counts[localRef.Local] = count + 1;
            }

            return true;
        }

        private struct SideEffectScanState
        {
            public bool HasSideEffects;
            public List<ILocalSymbol>? PendingOutLocals;
        }

        private struct ConditionalCallState
        {
            public ConditionalCallState(Compilation compilation)
            {
                Compilation = compilation;
                Spans = null;
            }

            public Compilation Compilation { get; }

            public List<TextSpan>? Spans;
        }

        private struct StoreScanState
        {
            public readonly FactContext Context;
            public readonly TrackedValue Key;
            public bool HasSideEffects;
            public List<ILocalSymbol>? PendingOutLocals;
            public bool CollectDefinition;
            public bool AllStable;
            public bool SelfReference;
            public TrackedValue? FirstRead;
            public HashSet<TrackedValue>? SeenReads;
            public ImmutableArray<TrackedValue>.Builder? Reads;

            public StoreScanState(FactContext context, TrackedValue key, bool collectDefinition)
            {
                Context = context;
                Key = key;
                HasSideEffects = false;
                PendingOutLocals = null;
                CollectDefinition = collectDefinition;
                AllStable = collectDefinition;
                SelfReference = false;
                FirstRead = null;
                SeenReads = null;
                Reads = null;
            }

            public void RecordRead(TrackedValue read)
            {
                if (read.Equals(Key) || read.DependsOn(Key))
                {
                    SelfReference = true;
                    CollectDefinition = false;
                    return;
                }

                if (Reads is null)
                {
                    if (FirstRead is null)
                    {
                        FirstRead = read;
                        return;
                    }

                    if (FirstRead.Equals(read))
                    {
                        return;
                    }

                    SeenReads = new HashSet<TrackedValue> { FirstRead };
                    Reads = ImmutableArray.CreateBuilder<TrackedValue>();
                    Reads.Add(FirstRead);
                }

                if (SeenReads is not null && SeenReads.Add(read))
                {
                    Reads.Add(read);
                }
            }

            public readonly ImmutableArray<TrackedValue> BuildReads() =>
                Reads is not null
                    ? Reads.ToImmutable()
                    : FirstRead is not null
                        ? ImmutableArray.Create(FirstRead)
                        : ImmutableArray<TrackedValue>.Empty;
        }

        private readonly struct WalkFrame
        {
            public WalkFrame(IOperation node, bool expanded)
            {
                Node = node;
                Expanded = expanded;
            }

            public IOperation Node { get; }

            public bool Expanded { get; }
        }

        private static bool IsStableNode(IOperation node) =>
            node switch
            {
                IInvocationOperation invocation => FactCalls.IsOperationTable(invocation.TargetMethod),
                IPropertyReferenceOperation property => IsStableProperty(property),
                IObjectCreationOperation or IAwaitOperation or IEventReferenceOperation or IFlowCaptureOperation => false,
                IAssignmentOperation or IIncrementOrDecrementOperation => false,
                _ => true,
            };

        private static bool IsStableProperty(IPropertyReferenceOperation property)
        {
            if (FactContext.IsSpanIndexer(property))
            {
                return true;
            }

            Compilation? compilation = WellKnown.CompilationOf(property);
            return WellKnown.IsMeasure(property.Property, property.Instance?.Type, compilation, countToo: false)
                && (property.Instance?.Type is IArrayTypeSymbol
                    || FactContext.IsSpanType(property.Instance?.Type, compilation)
                    || property.Property.ContainingType.SpecialType == SpecialType.System_String);
        }

        private static IOperation Declared(IOperation operation) =>
            operation is IDeclarationExpressionOperation declaration ? declaration.Expression : operation;

        // A [Conditional] call is compiled in one configuration and not in another: what it, or an argument of it, would prove is no
        // fact in either.
        private TextSpan[] GetConditionalCalls()
        {
            if (_conditionalCalls is not null)
            {
                return _conditionalCalls;
            }

            if (_context.Compilation is not { } compilation || _context.Root is not { } root)
            {
                return _conditionalCalls = Array.Empty<TextSpan>();
            }

            if (!ConditionalCallsCache.TryGetValue(compilation, out var byRoot))
            {
                byRoot = ConditionalCallsCache.GetValue(compilation, static _ => new ConditionalWeakTable<IOperation, TextSpan[]>());
            }

            if (byRoot.TryGetValue(root, out var calls))
            {
                return _conditionalCalls = calls;
            }

            return _conditionalCalls = byRoot.GetValue(root, key => CollectConditionalCalls(compilation, key));
        }

        private static TextSpan[] CollectConditionalCalls(Compilation compilation, IOperation root)
        {
            var state = new ConditionalCallState(compilation);
            OperationWalk.Visit(root, ref state, CollectConditionalCall);
            return state.Spans is null ? Array.Empty<TextSpan>() : state.Spans.ToArray();
        }

        private static bool CollectConditionalCall(IOperation node, ref ConditionalCallState state)
        {
            if (node is IInvocationOperation call && Guards.SiteColumnRules.IsConditional(state.Compilation, call.TargetMethod))
            {
                (state.Spans ??= new List<TextSpan>()).Add(call.Syntax.Span);
            }

            return true;
        }

        private bool InConditionalCall(IOperation operation)
        {
            TextSpan[] calls = GetConditionalCalls();
            if (calls.Length == 0)
            {
                return false;
            }

            TextSpan span = operation.Syntax.Span;
            for (int i = 0; i < calls.Length; i++)
            {
                if (calls[i].Contains(span))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsSkippedNestedFunction(IOperation operation) =>
            operation.Kind is OperationKind.AnonymousFunction or OperationKind.LocalFunction or OperationKind.FlowAnonymousFunction;

        private FactState Walk(FactState state, IOperation operation, bool havoc)
        {
            if (state.IsBottom || IsSkippedNestedFunction(operation))
            {
                return state;
            }

            if (operation.ChildOperations.Count == 0)
            {
                return ApplyNode(state, operation, havoc);
            }

            var frames = new List<WalkFrame> { new(operation, expanded: true) };
            PushChildrenReversed(frames, operation);
            FactState current = state;
            while (frames.Count > 0)
            {
                int last = frames.Count - 1;
                WalkFrame frame = frames[last];
                frames.RemoveAt(last);
                if (frame.Expanded)
                {
                    current = ApplyNode(current, frame.Node, havoc);
                    continue;
                }

                if (current.IsBottom || IsSkippedNestedFunction(frame.Node))
                {
                    continue;
                }

                if (frame.Node.ChildOperations.Count == 0)
                {
                    current = ApplyNode(current, frame.Node, havoc);
                    continue;
                }

                frames.Add(new WalkFrame(frame.Node, expanded: true));
                PushChildrenReversed(frames, frame.Node);
            }

            return current;
        }

        private FactState ApplyNode(FactState state, IOperation operation, bool havoc)
        {
            FactState current = Effect(state, operation, havoc || InConditionalCall(operation));
            return AfterHiddenCode(current, operation);
        }

        private static void PushChildrenReversed(List<WalkFrame> frames, IOperation node)
        {
            int start = frames.Count;
            foreach (IOperation child in node.ChildOperations)
            {
                frames.Add(new WalkFrame(child, expanded: false));
            }

            for (int lo = start, hi = frames.Count - 1; lo < hi; lo++, hi--)
            {
                WalkFrame temp = frames[lo];
                frames[lo] = frames[hi];
                frames[hi] = temp;
            }
        }

        // Code that runs unwritten: a known method of the program changes what a written call of it can, anything else everything.
        private FactState AfterHiddenCode(FactState state, IOperation operation)
        {
            if (FactCalls.HiddenCalleesOf(operation, _context.Compilation) is not { } callees)
            {
                return KillNonLocals(state);
            }

            foreach (IMethodSymbol callee in callees)
            {
                state = _context.CompilationFacts is { } facts ? KillNonLocalsPreservingFields(state, facts, callee) : KillNonLocals(state);
            }

            return state;
        }

        private FactState Effect(FactState state, IOperation operation, bool havoc)
        {
            switch (operation)
            {
                case ISimpleAssignmentOperation assignment:
                    return assignment.IsRef ? KillTarget(state, assignment.Target) : Assign(state, assignment.Target, assignment.Value, havoc);
                case ICompoundAssignmentOperation compound:
                    return CompoundAssign(state, compound, havoc);
                case IIncrementOrDecrementOperation increment:
                    return Increment(state, increment, havoc);
                // The graph lowers `??=`; where it is met as it is, what it may have written is forgotten.
                case ICoalesceAssignmentOperation coalesce:
                    return KillTarget(state, coalesce.Target);
                case IDeconstructionAssignmentOperation deconstruction:
                    return KillTargets(state, deconstruction.Target);
                case IVariableDeclaratorOperation declarator:
                    return Declare(state, declarator, havoc);
                case IInvocationOperation invocation:
                    FactState afterInvRecv = MarkReceiverNotNullIfDereferenced(state, operation, invocation.Instance, havoc);
                    return AfterCall(afterInvRecv, operation, invocation.Arguments);
                case IObjectCreationOperation creation:
                    return AfterCall(state, operation, creation.Arguments);
                case IFlowCaptureOperation capture:
                    return Capture(state, capture, havoc);
                case IPropertyReferenceOperation propRef:
                    FactState afterPropRecv = MarkReceiverNotNullIfDereferenced(state, operation, propRef.Instance, havoc);
                    // What a hidden getter changes is judged after the operation, as for any hidden code.
                    return FactCalls.IsKillingAsWritten(propRef, _context.Compilation)
                        ? KillNonLocals(afterPropRecv)
                        : afterPropRecv;
                case IFieldReferenceOperation fieldRef:
                    FactState afterFieldRecv = MarkReceiverNotNullIfDereferenced(state, operation, fieldRef.Instance, havoc);
                    return fieldRef.Type is IArrayTypeSymbol ? AfterArrayUse(afterFieldRecv, fieldRef) : afterFieldRecv;
                case ILocalReferenceOperation or IParameterReferenceOperation when operation.Type is IArrayTypeSymbol:
                    return AfterArrayUse(state, operation);
                default:
                    return FactCalls.IsKillingAsWritten(operation, _context.Compilation)
                        ? KillNonLocals(state)
                        : state;
            }
        }

        private FactState MarkReceiverNotNullIfDereferenced(FactState state, IOperation operation, IOperation? instance, bool havoc)
        {
            if (havoc
                || state.IsBottom
                || instance is not { Type.IsReferenceType: true }
                || _isRemoved?.Invoke(operation) == true
                || _context.TryGetKey(FactContext.Unwrap(instance)) is not { } recvKey)
            {
                return state;
            }

            ValueFact current = state.Get(recvKey);
            return current.Nullness != NullState.Either ? state : state.With(recvKey, current.WithNullness(NullState.NotNull));
        }

        private FactState Assign(FactState state, IOperation target, IOperation value, bool havoc)
        {
            TrackedValue? key = _context.TryGetKey(target);
            if (key is null)
            {
                return KillUntracked(state, target);
            }

            return Store(state, key, value, havoc);
        }

        private FactState Store(FactState state, TrackedValue key, IOperation value, bool havoc)
        {
            if (havoc)
            {
                return Write(state, key, FactContext.UnknownFor(key), definition: null);
            }

            StorePlan plan = GetStorePlan(key, value);
            if (plan.HasSideEffects)
            {
                return Write(state, key, FactContext.UnknownFor(key), definition: null);
            }

            ValueFact fact = _evaluator.Evaluate(state, value);
            FactDefinition? preservedNonFinite = PreservedNonFiniteDefinition(state, key, value, out TrackedValue? sourceKey);
            FactState written = Write(state, key, fact, plan.Definition);
            if (!written.IsBottom && preservedNonFinite is not null && sourceKey is not null)
            {
                written = written.WithDefinition(sourceKey, preservedNonFinite);
            }

            if (!written.IsBottom && plan.CanHaveHalfRelation && HalfRelation.TagOfStore(_context, _evaluator, state, key, value) is { } tag)
            {
                written = written.WithPredicate(tag, true);
            }

            return written.IsBottom ? written : CopyConstraints(written, key, value, plan);
        }

        private StorePlan GetStorePlan(TrackedValue key, IOperation value)
        {
            var planKey = (key, value);
            if (_storePlans.TryGetValue(planKey, out StorePlan cached))
            {
                return cached;
            }

            bool wantDefinition = FactTypes.FamilyOf(key.Type) != FactFamily.Other && !value.ConstantValue.HasValue;
            var scan = new StoreScanState(_context, key, wantDefinition);
            OperationWalk.Visit(value, ref scan, VisitStoreNode);
            bool hasSideEffects = scan.HasSideEffects
                || (scan.PendingOutLocals is not null && HasUnfreshOutLocal(value, scan.PendingOutLocals));
            FactDefinition? definition = !hasSideEffects && wantDefinition && scan.AllStable && !scan.SelfReference && scan.FirstRead is not null
                ? new FactDefinition(value, scan.BuildReads())
                : null;
            bool canHalf = !hasSideEffects
                && key.Kind is TrackedKind.Local or TrackedKind.Parameter
                && FactTypes.FamilyOf(key.Type) == FactFamily.Integer
                && UnwrapsToMultiArgumentCall(value);
            var created = new StorePlan(hasSideEffects, definition, canHalf);
            _storePlans[planKey] = created;
            return created;
        }

        private static bool VisitStoreNode(IOperation node, ref StoreScanState state)
        {
            if (node is IAssignmentOperation or IIncrementOrDecrementOperation)
            {
                state.HasSideEffects = true;
                return false;
            }

            if (node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } arg)
            {
                if (arg.Parameter is { RefKind: RefKind.Out }
                    && arg.Value is IDeclarationExpressionOperation { Expression: ILocalReferenceOperation outLoc })
                {
                    (state.PendingOutLocals ??= new List<ILocalSymbol>()).Add(outLoc.Local);
                }
                else
                {
                    state.HasSideEffects = true;
                    return false;
                }
            }

            if (state.CollectDefinition)
            {
                if (!IsStableNode(node))
                {
                    state.AllStable = false;
                    state.CollectDefinition = false;
                }
                else if (state.Context.TryGetKey(node) is { } read)
                {
                    RecordReadWithDependencies(read, ref state);
                }
            }

            return true;
        }

        private static void RecordReadWithDependencies(TrackedValue read, ref StoreScanState state)
        {
            state.RecordRead(read);
            if (state.CollectDefinition && read.Array is not null && read.Index is not null)
            {
                state.RecordRead(read.Array);
                if (state.CollectDefinition)
                {
                    state.RecordRead(read.Index);
                }
            }
        }

        private static bool UnwrapsToMultiArgumentCall(IOperation value)
        {
            IOperation core = value;
            while (core is IConversionOperation { IsTryCast: false, OperatorMethod: null } conv)
            {
                core = conv.Operand;
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is that a half-relation or upper-bound pick compares at least two arguments (x and n - x); every operand and type fit are verified before tagging.
            return core is IInvocationOperation { Arguments.Length: >= 2 };
        }

        // "result[i] = v" where v was defined as "a[i] op b[i]" with op one of +, - and *: the store may alias a or b (two spans
        // over one array), so v's exact definition dies with the element facts. One implication survives any aliasing: each
        // element at index i either kept its value or now holds v, and under IEEE 754 a non-finite operand of +, - or * always
        // gives a non-finite result (inf - inf and inf * 0 are NaN). So v keeps a definition that carries non-finiteness only.
        // Division is left out: x / inf is 0, a finite result.
        private FactDefinition? PreservedNonFiniteDefinition(FactState state, TrackedValue writtenKey, IOperation value, out TrackedValue? sourceKey)
        {
            sourceKey = null;
            if (writtenKey is not { Kind: TrackedKind.Element, Index: { } writeIndex }
                || _context.TryGetKey(FactContext.Unwrap(value)) is not { Kind: TrackedKind.Local or TrackedKind.Parameter } valueKey
                || state.DefinitionOf(valueKey) is not { } definition
                || FactContext.Unwrap(definition.Expression) is not IBinaryOperation
                {
                    OperatorMethod: null,
                    OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply,
                } binary
                || FactTypes.FamilyOf(binary.Type) != FactFamily.Float
                || !definition.Reads.All(read => read.Kind != TrackedKind.Element || (read.Index is not null && read.Index.Equals(writeIndex))))
            {
                return null;
            }

            sourceKey = valueKey;
            return definition.AsNonFiniteOnly();
        }

        private FactState CopyConstraints(FactState state, TrackedValue key, IOperation value, StorePlan plan)
        {
            if (FactTypes.FamilyOf(key.Type) != FactFamily.Integer)
            {
                return state;
            }

            IOperation candidate;
            if (value is IBinaryOperation { OperatorMethod: null, OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum)
            {
                if (plan.Definition is null || FactTypes.FamilyOf(sum.Type) != FactFamily.Integer)
                {
                    return state;
                }

                candidate = AddendOfZeroSum(state, sum);
                if (ReferenceEquals(candidate, sum))
                {
                    return state;
                }
            }
            else
            {
                candidate = value;
            }

            FactTarget? source = _context.TryGetTarget(candidate, FactFamily.Integer);
            return source is { IsLength: false } && !source.Key.Equals(key)
                ? state.WithConstraint(key, source.Key, 0).WithConstraint(source.Key, key, 0)
                : state;
        }

        // `x + 0`, `0 + x` and `x - 0` are x, so what is stored is tied to x as a copy is. The caller verified via StorePlan
        // that the sum is stable and does not read the key being written.
        private IOperation AddendOfZeroSum(FactState state, IBinaryOperation sum)
        {
            if (CanBeTarget(sum.LeftOperand) && IsZero(state, sum.RightOperand))
            {
                return sum.LeftOperand;
            }

            if (sum.OperatorKind == BinaryOperatorKind.Add && CanBeTarget(sum.RightOperand) && IsZero(state, sum.LeftOperand))
            {
                return sum.RightOperand;
            }

            return sum;
        }

        private static bool CanBeTarget(IOperation operand) =>
            FactContext.Unwrap(operand) is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation
                or IPropertyReferenceOperation or IArrayElementReferenceOperation or IFlowCaptureReferenceOperation;

        private bool IsZero(FactState state, IOperation operand)
        {
            Interval range = _evaluator.Evaluate(state, operand).Range;
            return !range.IsEmpty && range.IsPoint && range.Lo == 0;
        }

        private FactState Write(FactState state, TrackedValue key, ValueFact fact, FactDefinition? definition)
        {
            return KillElementsOfSameArray(state, key).Assign(key, fact, definition);
        }

        private FactState CompoundAssign(FactState state, ICompoundAssignmentOperation compound, bool havoc)
        {
            TrackedValue? key = _context.TryGetKey(compound.Target);
            if (key is null)
            {
                return KillUntracked(state, compound.Target);
            }

            bool plain = compound.OperatorMethod is null
                && (!compound.InConversion.Exists || compound.InConversion.IsIdentity)
                && (!compound.OutConversion.Exists || compound.OutConversion.IsIdentity);
            if (havoc || !plain || HasLocalSideEffects(compound.Value))
            {
                return Write(state, key, FactContext.UnknownFor(key), definition: null);
            }

            ValueFact right = _evaluator.Evaluate(state, compound.Value);
            ValueFact result = FactArithmetic.Binary(compound.OperatorKind, state.Get(key), right, compound.Target.Type, compound.IsChecked);
            return Write(state, key, result, definition: null);
        }

        private FactState Increment(FactState state, IIncrementOrDecrementOperation increment, bool havoc)
        {
            TrackedValue? key = _context.TryGetKey(increment.Target);
            if (key is null)
            {
                return KillUntracked(state, increment.Target);
            }

            if (havoc || increment.OperatorMethod is not null)
            {
                return Write(state, key, FactContext.UnknownFor(key), definition: null);
            }

            ValueFact one = FactTypes.TopOf(increment.Target.Type).WithRange(Interval.Point(1)).WithFloats(FloatClass.Positive);
            BinaryOperatorKind kind = increment.Kind == OperationKind.Increment ? BinaryOperatorKind.Add : BinaryOperatorKind.Subtract;
            ValueFact result = FactArithmetic.Binary(kind, state.Get(key), one, increment.Target.Type, increment.IsChecked);
            return Write(state, key, result, definition: null);
        }

        private FactState Declare(FactState state, IVariableDeclaratorOperation declarator, bool havoc)
        {
            TrackedValue? key = _context.KeyOfLocal(declarator.Symbol);
            if (key is null)
            {
                return state;
            }

            return declarator.Initializer is { } initializer
                ? Store(state, key, initializer.Value, havoc)
                : Write(state, key, FactContext.UnknownFor(key), definition: null);
        }

        private FactState Capture(FactState state, IFlowCaptureOperation capture, bool havoc)
        {
            if (_context.IsLocationCapture(capture.Id))
            {
                return state;
            }

            TrackedValue key = TrackedValue.ForCapture(capture.Id, capture.Value.Type);
            if (havoc || HasLocalSideEffects(capture.Value))
            {
                return state.Assign(key, FactContext.UnknownFor(key), definition: null);
            }

            FactState assigned = state.Assign(key, _evaluator.Evaluate(state, capture.Value), definition: null);
            TrackedValue? source = _context.TryGetKey(FactContext.Unwrap(capture.Value));
            bool sameFamily = source is not null && FactTypes.FamilyOf(source.Type) == FactTypes.FamilyOf(key.Type);
            return sameFamily && source is not null && source.Kind != TrackedKind.Capture ? assigned.WithAlias(capture.Id, source) : assigned;
        }

        private FactState AfterCall(FactState state, IOperation call, ImmutableArray<IArgumentOperation> arguments)
        {
            FactState current = state;
            bool outResolved = call is IInvocationOperation outInv && TryApplyOutFacts(state, outInv, out current);
            if (!outResolved)
            {
                current = state;
                foreach (IArgumentOperation argument in arguments)
                {
                    if (argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out })
                    {
                        current = KillTarget(current, Declared(argument.Value));
                    }
                }
            }

            if (call is IInvocationOperation invocation)
            {
                _evaluator.ReadCallResult(current, invocation);
                bool nonKillingSummary;
                current = ApplyInvocationSummaries(current, invocation, out nonKillingSummary);
                if (nonKillingSummary)
                {
                    return current;
                }
            }

            if (call is IObjectCreationOperation { Constructor: { } ctor }
                && _context.CompilationFacts is { } ctorFacts
                && ctorFacts.IsPureOwnInstanceConstructor(ctor))
            {
                return current;
            }

            FactState afterKill = !FactCalls.IsKillingAsWritten(call, _context.Compilation)
                ? current
                : (call is IInvocationOperation killInv && _context.CompilationFacts is { } compFacts
                    ? KillNonLocalsPreservingFields(current, compFacts, killInv.TargetMethod)
                    : KillNonLocals(current));
            return call is IInvocationOperation postInv && _context.CompilationFacts is { } postFacts && _isRemoved?.Invoke(postInv) != true && !InConditionalCall(postInv)
                ? ApplyArrayIndexPostFacts(afterKill, state, postInv, postFacts)
                : afterKill;
        }

        private FactState ApplyArrayIndexPostFacts(FactState afterKill, FactState beforeCall, IInvocationOperation inv, CrossMethod.CompilationFacts compFacts)
        {
            ImmutableArray<(int ArrayOrdinal, int IndexOrdinal, int Offset)> post = compFacts.ArrayIndexPostFactsOf(inv.TargetMethod);
            if (post.IsDefaultOrEmpty || afterKill.IsBottom)
            {
                return afterKill;
            }

            FactState narrowed = afterKill;
            foreach (var (arrayOrd, indexOrd, offset) in post)
            {
                IArgumentOperation? arrArg = FindArgumentByOrdinal(inv.Arguments, arrayOrd);
                IArgumentOperation? idxArg = FindArgumentByOrdinal(inv.Arguments, indexOrd);
                if (arrArg is not null
                    && idxArg is { Parameter.RefKind: RefKind.None }
                    && !HasLocalSideEffects(idxArg.Value)
                    && _evaluator.Evaluate(beforeCall, arrArg.Value).Length.Hi is { } maxLen
                    && _context.TryGetKey(FactContext.Unwrap(idxArg.Value)) is { } idxKey
                    && IsPreservedAcrossCall(idxKey, compFacts, inv.TargetMethod))
                {
                    Interval valid = Interval.Range(-offset, maxLen - 1 - offset);
                    ValueFact cur = narrowed.Get(idxKey);
                    narrowed = narrowed.With(idxKey, FactReduction.Reduce(cur.WithRange(cur.Range.Meet(valid))));
                }
            }

            return narrowed;
        }

        private static IArgumentOperation? FindArgumentByOrdinal(ImmutableArray<IArgumentOperation> arguments, int ordinal)
        {
            for (int i = 0; i < arguments.Length; i++)
            {
                IArgumentOperation argument = arguments[i];
                if (argument.Parameter?.Ordinal == ordinal)
                {
                    return argument;
                }
            }

            return null;
        }

        private bool IsPreservedAcrossCall(TrackedValue key, CrossMethod.CompilationFacts compFacts, IMethodSymbol callee) =>
            !_context.MayChangeByRoute(key)
            && (!key.IsNonLocal
                || (key is { Kind: TrackedKind.Field, Symbol: IFieldSymbol field }
                    && compFacts.CanPreservePrivateFieldAcrossCall(field, callee)));

        private bool TryApplyOutFacts(FactState beforeCall, IInvocationOperation inv, out FactState updated)
        {
            updated = beforeCall;
            if (_context.CompilationFacts is not { } compFacts
                || !inv.Arguments.Any(static a => a.Parameter is { RefKind: RefKind.Out })
                || inv.Arguments.Any(static a => a.Parameter is { RefKind: RefKind.Ref }))
            {
                return false;
            }

            var inArgs = new ValueFact[inv.TargetMethod.OriginalDefinition.Parameters.Length];
            for (int i = 0; i < inArgs.Length; i++)
            {
                inArgs[i] = FactTypes.TopOf(inv.TargetMethod.OriginalDefinition.Parameters[i].Type);
            }

            foreach (IArgumentOperation arg in inv.Arguments)
            {
                if (arg.Parameter is { RefKind: RefKind.None } p && p.Ordinal < inArgs.Length)
                {
                    inArgs[p.Ordinal] = _evaluator.Evaluate(beforeCall, arg.Value);
                }
            }

            if (compFacts.OutFactsOfCall(inv.TargetMethod, ImmutableArray.Create(inArgs)) is not { } outFacts)
            {
                return false;
            }

            FactState current = beforeCall;
            foreach (IArgumentOperation arg in inv.Arguments)
            {
                if (arg.Parameter is { RefKind: RefKind.Out } p)
                {
                    IOperation target = Declared(arg.Value);
                    current = _context.TryGetKey(target) is { } key && outFacts.TryGetValue(p.Ordinal, out ValueFact? fact)
                        ? Write(current, key, fact, definition: null)
                        : KillTarget(current, target);
                }
            }

            updated = current;
            return true;
        }

        private FactState ApplyInvocationSummaries(FactState state, IInvocationOperation inv, out bool nonKillingSummary)
        {
            nonKillingSummary = false;
            bool removed = _isRemoved?.Invoke(inv) == true || InConditionalCall(inv);
            IMethodSymbol method = inv.TargetMethod;
            if (!removed && !inv.Arguments.IsEmpty)
            {
                state = ApplyBclThrowHelperPostCondition(state, inv, method);
            }

            if (_context.CompilationFacts is not { } compFacts)
            {
                return state;
            }

            if (compFacts.ThrowHelperOf(method) is { } helper)
            {
                nonKillingSummary = true;
                if (!removed
                    && helper.Conditions.Length == 1
                    && inv.Arguments.Length == 1
                    && helper.Conditions[0] is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: IParameterReferenceOperation })
                {
                    return _evaluator.AssumeInTransfer(state, inv.Arguments[0].Value, truth: true);
                }

                return state;
            }

            if (inv.Arguments.IsEmpty
                && inv.Instance is { } recv
                && _context.TryGetKey(FactContext.Unwrap(recv)) is { Kind: TrackedKind.Local or TrackedKind.Parameter } recvKey
                && compFacts.ValidatorPostFactsOf(method) is { IsDefaultOrEmpty: false } postFacts)
            {
                nonKillingSummary = true;
                if (removed)
                {
                    return state;
                }

                FactState narrowed = state;
                foreach (var (prop, fact) in postFacts)
                {
                    TrackedValue memberKey = TrackedValue.ForMember(recvKey, prop);
                    narrowed = narrowed.With(memberKey, narrowed.Get(memberKey).Meet(fact));
                }

                return narrowed;
            }

            return state;
        }

        private FactState ApplyBclThrowHelperPostCondition(FactState state, IInvocationOperation inv, IMethodSymbol method)
        {
            if (!method.IsStatic || method.ContainingType is not { } owner)
            {
                return state;
            }

            IOperation first = inv.Arguments[0].Value;
            if (FactCalls.NameIs(method.Name, "ThrowIfNull")
                && WellKnown.IsLibraryType(owner, "System.ArgumentNullException"))
            {
                if (_context.TryGetKey(FactContext.Unwrap(first)) is not { } key)
                {
                    return state;
                }

                ValueFact cur = state.Get(key);
                return cur.Nullness == NullState.NotNull
                    ? state
                    : state.With(key, cur.WithNullness(cur.Nullness.Meet(NullState.NotNull)));
            }

            bool isNegOrZero = FactCalls.NameIs(method.Name, "ThrowIfNegativeOrZero");
            bool isNeg = !isNegOrZero && FactCalls.NameIs(method.Name, "ThrowIfNegative");
            if ((isNegOrZero || isNeg)
                && WellKnown.IsLibraryType(owner, "System.ArgumentOutOfRangeException")
                && _context.TryGetKey(FactContext.Unwrap(first)) is { } intKey
                && FactTypes.FamilyOf(intKey.Type) == FactFamily.Integer)
            {
                ValueFact cur = state.Get(intKey);
                return state.With(intKey, FactReduction.Reduce(cur.WithRange(cur.Range.Meet(Interval.AtLeast(isNegOrZero ? 1 : 0)))));
            }

            return state;
        }

        private static FactState KillNonLocalsPreservingFields(FactState state, CrossMethod.CompilationFacts compFacts, IMethodSymbol callee)
        {
            FactState killed = state
                .TaintFieldArrays()
                .KillNonLocalKeys(f => compFacts.CanPreservePrivateFieldAcrossCall(f, callee));
            return compFacts.NeverChangesALength(callee) ? killed : killed.ForgetMutableLengths();
        }

        private FactState KillTargets(FactState state, IOperation target)
        {
            if (target is ITupleOperation tuple)
            {
                FactState current = state;
                foreach (IOperation element in tuple.Elements)
                {
                    current = KillTargets(current, element);
                }

                return current;
            }

            return KillTarget(state, Declared(target));
        }

        private FactState KillTarget(FactState state, IOperation target)
        {
            TrackedValue? key = _context.TryGetKey(target);
            if (key is null)
            {
                return KillUntracked(state, target);
            }

            return KillElementsOfSameArray(state, key).Kill(key);
        }

        // A write to an element of a tracked array forgets every element of that array. A write the engine cannot
        // place (the array is not a tracked local or parameter) forgets every element.
        private FactState KillElementsOfSameArray(FactState state, TrackedValue key)
        {
            if (key.Kind != TrackedKind.Element || key.Array is not { } array)
            {
                return state;
            }

            return FactContext.IsSpanType(array.Type, _context.Compilation)
                ? state.KillWhere(k => k.Kind == TrackedKind.Element && SymbolEqualityComparer.Default.Equals(k.Type, key.Type))
                : state.KillWhere(k => k.Kind == TrackedKind.Element
                    && (array.Equals(k.Array)
                        || (FactContext.IsSpanType(k.Array?.Type, _context.Compilation) && SymbolEqualityComparer.Default.Equals(k.Type, key.Type))));
        }

        private FactState KillUntracked(FactState state, IOperation target)
        {
            switch (FactContext.Unwrap(target))
            {
                case IArrayElementReferenceOperation:
                    return state.KillWhere(static k => k.Kind == TrackedKind.Element);
                case IPropertyReferenceOperation spanIndexer when FactContext.IsSpanIndexer(spanIndexer):
                    return state.KillWhere(k => k.Kind == TrackedKind.Element && SymbolEqualityComparer.Default.Equals(k.Type, spanIndexer.Type));
                case IPropertyReferenceOperation keyed when MayAddAnEntry(keyed.Property):
                    return state.ForgetMutableLengths();
                case IFieldReferenceOperation field:
                    return state.Kill(TrackedValue.ForField(field.Field));
                case IPropertyReferenceOperation property when TrackedValue.WrittenFieldOf(property.Property, _context.Compilation) is { } written:
                    return state.Kill(TrackedValue.ForField(written));
                default:
                    return state;
            }
        }

        // An array used as a value, not just indexed or measured: whatever received it may write its elements.
        private FactState AfterArrayUse(FactState state, IOperation reference)
        {
            TrackedValue? key = _context.TryGetKey(reference);
            if (key is null)
            {
                return state;
            }

            IOperation child = reference;
            IOperation? parent = reference.Parent;
            while (parent is IConversionOperation)
            {
                child = parent;
                parent = parent.Parent;
            }

            switch (parent)
            {
                case IArrayElementReferenceOperation element when ReferenceEquals(element.ArrayReference, child):
                case IPropertyReferenceOperation property when ReferenceEquals(property.Instance, child)
                    && WellKnown.IsMeasure(property.Property, property.Instance?.Type, _context.Compilation):
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals }:
                case IIsPatternOperation:
                case ISimpleAssignmentOperation assignment when ReferenceEquals(assignment.Target, child):
                case ICompoundAssignmentOperation compound when ReferenceEquals(compound.Target, child):
                    return state;
                case IArgumentOperation { Parameter: { } parameter } when KeepsContract(key, parameter):
                    // The callee only writes elements that meet the same contract; what else was known about them is gone.
                    return state.KillWhere(k => k.Kind == TrackedKind.Element && key.Equals(k.Array));
                default:
                    return state.TaintArray(key);
            }
        }

        private bool KeepsContract(TrackedValue array, IParameterSymbol parameter)
        {
            if (array.Symbol is not { } symbol)
            {
                return false;
            }

            ValueFact held = _context.SymbolFacts.ElementFactOf(symbol);
            ValueFact promised = _context.SymbolFacts.ElementFactOf(parameter);
            return !held.SameAs(ValueFact.Top) && !promised.SameAs(ValueFact.Top) && promised.Meet(held).SameAs(promised);
        }

        private FactState KillNonLocals(FactState state) =>
            state
                .TaintFieldArrays()
                .KillNonLocalKeys(_context.HeldField is { } held ? field => SymbolEqualityComparer.Default.Equals(field, held) : null)
                .ForgetMutableLengths();

        internal static bool HasImmutableLength(ITypeSymbol? type, Compilation? compilation) =>
            type is IArrayTypeSymbol
            || type?.SpecialType == SpecialType.System_String
            || FactContext.IsSpanType(type, compilation);

        // `map[key] = value` adds an entry when the key is new, and it is a write, not a call. So it is for any keyed
        // collection: only an indexer by position surely leaves the count as it was.
        internal static bool MayAddAnEntry(IPropertySymbol property) =>
            property.IsIndexer
            && (IsDictionary(property.ContainingType) || property.ContainingType.AllInterfaces.Any(IsDictionary)
                || property.Parameters.Any(static parameter => parameter.Type.SpecialType != SpecialType.System_Int32));

        private static bool IsDictionary(INamedTypeSymbol type) =>
            WellKnown.IsLibraryType(type, "System.Collections.Generic.IDictionary`2", "System.Collections.IDictionary");
    }
}
