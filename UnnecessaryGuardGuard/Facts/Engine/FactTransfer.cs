using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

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

        /// <summary>Builds a transfer function for one method.</summary>
        public FactTransfer(FactContext context, FactEvaluator evaluator)
        {
            _context = context;
            _evaluator = evaluator;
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

        private static bool HasLocalSideEffects(IOperation operation) =>
            operation.DescendantsAndSelf().Any(node =>
                node is ISimpleAssignmentOperation or ICompoundAssignmentOperation or IIncrementOrDecrementOperation or IDeconstructionAssignmentOperation
                || (node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out }));

        private static bool IsStableNode(IOperation node) =>
            node switch
            {
                IInvocationOperation invocation => FactCalls.IsOperationTable(invocation.TargetMethod),
                IPropertyReferenceOperation property => FactContext.IsSpanIndexer(property)
                    || (WellKnown.IsMeasure(property.Property, property.Instance?.Type, WellKnown.CompilationOf(property), countToo: false)
                        && (property.Instance?.Type is IArrayTypeSymbol
                            || FactContext.IsSpanType(property.Instance?.Type, WellKnown.CompilationOf(property))
                            || property.Property.ContainingType.SpecialType == SpecialType.System_String)),
                IObjectCreationOperation or IAwaitOperation or IEventReferenceOperation or IFlowCaptureOperation => false,
                ISimpleAssignmentOperation or ICompoundAssignmentOperation or IIncrementOrDecrementOperation => false,
                _ => true,
            };

        private static IOperation Declared(IOperation operation) =>
            operation is IDeclarationExpressionOperation declaration ? declaration.Expression : operation;

        private FactState Walk(FactState state, IOperation operation, bool havoc)
        {
            if (state.IsBottom || operation.Kind is OperationKind.AnonymousFunction or OperationKind.LocalFunction or OperationKind.FlowAnonymousFunction)
            {
                return state;
            }

            FactState current = state;
            foreach (IOperation child in operation.ChildOperations)
            {
                current = Walk(current, child, havoc);
            }

            return Effect(current, operation, havoc);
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
                case IDeconstructionAssignmentOperation deconstruction:
                    return KillTargets(state, deconstruction.Target);
                case IVariableDeclaratorOperation declarator:
                    return Declare(state, declarator, havoc);
                case IInvocationOperation invocation:
                    return AfterCall(state, operation, invocation.Arguments);
                case IObjectCreationOperation creation:
                    return AfterCall(state, operation, creation.Arguments);
                case IFlowCaptureOperation capture:
                    return Capture(state, capture, havoc);
                case ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation when operation.Type is IArrayTypeSymbol:
                    return AfterArrayUse(state, operation);
                default:
                    return FactCalls.IsKillingCall(operation, _context.Compilation) ? KillNonLocals(state) : state;
            }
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
            if (havoc || HasLocalSideEffects(value))
            {
                return Write(state, key, FactContext.UnknownFor(key), definition: null);
            }

            ValueFact fact = _evaluator.Evaluate(state, value);
            FactDefinition? preservedNonFinite = PreservedNonFiniteDefinition(state, key, value, out TrackedValue? sourceKey);
            FactState written = Write(state, key, fact, DefinitionFor(key, value));
            if (!written.IsBottom && preservedNonFinite is not null && sourceKey is not null)
            {
                written = written.WithDefinition(sourceKey, preservedNonFinite);
            }

            if (!written.IsBottom && HalfRelation.TagOfStore(_context, _evaluator, state, key, value) is { } tag)
            {
                written = written.WithPredicate(tag, true);
            }

            return written.IsBottom ? written : CopyConstraints(written, key, value);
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

        private FactState CopyConstraints(FactState state, TrackedValue key, IOperation value)
        {
            FactTarget? source = _context.TryGetTarget(value, FactFamily.Integer);
            bool applies = source is { IsLength: false }
                && FactTypes.FamilyOf(key.Type) == FactFamily.Integer
                && !source.Key.Equals(key);
            return applies && source is not null
                ? state.WithConstraint(key, source.Key, 0).WithConstraint(source.Key, key, 0)
                : state;
        }

        private FactDefinition? DefinitionFor(TrackedValue key, IOperation value)
        {
            if (FactTypes.FamilyOf(key.Type) == FactFamily.Other || value.ConstantValue.HasValue || !value.DescendantsAndSelf().All(IsStableNode))
            {
                return null;
            }

            ImmutableArray<TrackedValue> reads = _context.ReadsOf(value);
            bool selfReference = reads.Any(read => read.Equals(key) || read.DependsOn(key));
            return reads.IsEmpty || selfReference ? null : new FactDefinition(value, reads);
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
            foreach (IArgumentOperation argument in arguments)
            {
                if (argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out })
                {
                    current = KillTarget(current, Declared(argument.Value));
                }
            }

            return FactCalls.IsKillingCall(call, _context.Compilation) ? KillNonLocals(current) : current;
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

        private static FactState KillUntracked(FactState state, IOperation target)
        {
            switch (FactContext.Unwrap(target))
            {
                case IArrayElementReferenceOperation:
                    return state.KillWhere(static k => k.Kind == TrackedKind.Element);
                case IPropertyReferenceOperation spanIndexer when FactContext.IsSpanIndexer(spanIndexer):
                    return state.KillWhere(k => k.Kind == TrackedKind.Element && SymbolEqualityComparer.Default.Equals(k.Type, spanIndexer.Type));
                case IFieldReferenceOperation field:
                    return state.Kill(TrackedValue.ForField(field.Field));
                case IPropertyReferenceOperation property when TrackedValue.BackingFieldOf(property.Property) is { } backing:
                    return state.Kill(TrackedValue.ForField(backing));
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

        private static FactState KillNonLocals(FactState state) =>
            state
                .TaintFieldArrays()
                .KillWhere(static k => k.IsNonLocal)
                .MapFacts(static (key, fact) => key.Type is IArrayTypeSymbol || key.Type?.SpecialType == SpecialType.System_String ? fact : fact.WithLength(Interval.Top));
    }
}
