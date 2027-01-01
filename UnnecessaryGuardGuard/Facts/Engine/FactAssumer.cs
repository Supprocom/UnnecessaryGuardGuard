using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Narrows a state by a condition being true or false. The result is unreachable when the condition cannot have
    /// that truth. A condition the engine does not understand narrows nothing.
    /// </summary>
    internal sealed class FactAssumer
    {
        private static readonly ConditionalWeakTable<IOperation, StrongBox<bool>> PairableLengths = new();


        // The nesting of Assume and Refine, per thread (one engine may be asked from several analysis threads) and per
        // engine: an engine built while another one is assuming (a cross-method summary computed on demand) starts at depth
        // zero, so what it computes, and caches, never depends on which caller asked for it first.
        [System.ThreadStatic]
        private static FactAssumer? _owner;

        [System.ThreadStatic]
        private static int _assumeDepth;

        [System.ThreadStatic]
        private static int _refineDepth;

        // The truth of each boolean expression, per state, while one engine is asked one question on this thread. Assuming a
        // comparison evaluates its operands, and a boolean operand is evaluated by assuming it both ways, so nested boolean
        // comparisons would otherwise be assumed again for every way their parent is assumed: exponential in the nesting.
        [System.ThreadStatic]
        private static Dictionary<TruthKey, ValueFact>? _truths;

        private readonly FactContext _context;
        private readonly FactEvaluator _evaluator;
        private readonly int _refinementDepth;

        /// <summary>Builds an assumer and connects it to its evaluator.</summary>
        public FactAssumer(FactContext context, FactEvaluator evaluator)
        {
            _context = context;
            _evaluator = evaluator;
            _refinementDepth = Analysis.AnalysisLimits.Current.RefinementDepth;
            evaluator.Attach(this);
        }

        /// <summary>True when a condition assumption in this engine stopped at the refinement depth dial.</summary>
        public bool RefinementDepthHit { get; private set; }

        /// <summary>The state when <paramref name="condition"/> evaluates to <paramref name="truth"/>.</summary>
        public FactState Assume(FactState state, IOperation condition, bool truth)
        {
            using var scope = EngineScope.Enter(this);

            // The backstop: conditions assumed inside one another without end (an evaluation that assumes, a refinement that
            // evaluates, ...) answer "no narrowing" at the depth of the dial. Not narrowing is always sound.
            if (_assumeDepth >= _refinementDepth)
            {
                RefinementDepthHit = true;
                Analysis.Budgets.CountRefinementDepth(condition.Syntax);
                return state;
            }

            _assumeDepth++;
            try
            {
                return WithEqualLengthParameters(Refine(AssumeCore(state, condition, truth)));
            }
            finally
            {
                _assumeDepth--;
            }
        }

        // Two span parameters that every call cuts to one length have one length: what narrows one narrows the other.
        private FactState WithEqualLengthParameters(FactState state)
        {
            if (state.IsBottom || _context.CompilationFacts is not { } compilationFacts || !MayHaveEqualLengthParameters())
            {
                return state;
            }

            // What the callers pass decides the answer, an empty one too, and the solve's receipt does not record it.
            SolveReceipt.NoteUncacheable();
            FactState current = state;
            ImmutableArray<(int First, int Second)> pairs = compilationFacts.EqualLengthParameterPairsOf(_context.Method);
            foreach ((int first, int second) in pairs)
            {
                TrackedValue one = TrackedValue.ForParameter(_context.Method.Parameters[first]);
                TrackedValue other = TrackedValue.ForParameter(_context.Method.Parameters[second]);
                ValueFact oneFact = current.Get(one);
                ValueFact otherFact = current.Get(other);
                Interval shared = oneFact.Length.Meet(otherFact.Length);
                if (shared != oneFact.Length || shared != otherFact.Length)
                {
                    current = current.With(one, oneFact.WithLength(shared)).With(other, otherFact.WithLength(shared));
                }
            }

            return current;
        }

        /// <summary>
        /// What the body alone must show before anything outside it is read, computed once per body: two or more span parameters,
        /// and no parameter written or handed out by reference (a ref local, a ref return or a pointer writes it under another name).
        /// </summary>
        // UGG override: UGG7001
        // Why: equal lengths relate a pair, so skipping one and finding another says there are two span parameters.
        private bool MayHaveEqualLengthParameters() =>
            _context.Method.Parameters is [_, _, ..]
            && _context.Root is { } root
            && PairableLengths.GetValue(root, body => new StrongBox<bool>(
                _context.Method.Parameters.Where(parameter => FactContext.IsSpanType(parameter.Type, _context.Compilation)).Skip(1).Any()
                && !body.DescendantsAndSelf().Any(WritesOrHandsOutAParameter))).Value;

        private static bool WritesOrHandsOutAParameter(IOperation node) =>
            WriteTargets.TargetsOf(node).Any(static target => target is IParameterReferenceOperation)
            || (node is IParameterReferenceOperation && IsTakenByReference(node.Syntax));

        // `ref p` (a ref local, a ref reassignment, a ref return or a ref conditional) and `&p`; a `ref` argument is read from its operation.
        internal static bool IsTakenByReference(SyntaxNode use)
        {
            SyntaxNode node = use;
            while (node.Parent is ParenthesizedExpressionSyntax or ConditionalExpressionSyntax)
            {
                node = node.Parent;
            }

            return node.Parent is RefExpressionSyntax
                || node.Parent.IsKind(SyntaxKind.AddressOfExpression);
        }

        /// <summary>The fact of a boolean expression: 1 when it cannot be false, 0 when it cannot be true.</summary>
        public ValueFact TruthOf(FactState state, IOperation operation)
        {
            using var scope = EngineScope.Enter(this);
            var key = new TruthKey(state, operation, _assumeDepth, _refineDepth > 0);
            Dictionary<TruthKey, ValueFact> truths = _truths ??= new Dictionary<TruthKey, ValueFact>();
            if (truths.TryGetValue(key, out ValueFact? known))
            {
                return known;
            }

            bool canBeTrue = !Assume(state, operation, truth: true).IsBottom;
            bool canBeFalse = !Assume(state, operation, truth: false).IsBottom;
            ValueFact result = FactTypes.TopOfExpression(operation.Type);
            if (canBeTrue && !canBeFalse)
            {
                result = result.WithRange(Interval.Point(1)).WithSet(SmallSet.Of(1));
            }
            else if (canBeFalse && !canBeTrue)
            {
                result = result.WithRange(Interval.Point(0)).WithSet(SmallSet.Of(0));
            }

            truths[key] = result;
            return result;
        }

        /// <summary>The state when <c>left op right</c> has the given truth.</summary>
        public FactState AssumeRelation(FactState state, IOperation left, BinaryOperatorKind kind, IOperation right, bool truth) =>
            Refine(AssumeComparison(state, left, kind, right, truth));

        /// <summary>
        /// The state when <c>operand op other</c> has the given truth, where the other side is only known as a fact
        /// (a constant the code does not hold as an operation, such as the zero of <c>ThrowIfNegative</c>).
        /// </summary>
        public FactState AssumeAgainst(FactState state, IOperation operand, BinaryOperatorKind kind, ValueFact other, bool truth)
        {
            if (state.IsBottom)
            {
                return state;
            }

            bool lifted = FactTypes.IsNullableValue(operand.Type);
            if (lifted && !truth && FactRelations.IsOrdering(kind))
            {
                return state;
            }

            switch (FactTypes.FamilyOf(operand.Type))
            {
                case FactFamily.Integer:
                    return Refine(NarrowInteger(state, operand, truth ? kind : FactRelations.Negate(kind), other, lifted));
                case FactFamily.Float:
                    FloatClass allowed = FactRelations.NarrowFloat(_evaluator.Evaluate(state, operand).Floats, kind, other.Floats, truth);
                    return Refine(NarrowFloats(state, operand, allowed));
                case FactFamily.Other:
                    return state;
                default:
                    throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here.");
            }
        }

        /// <summary>The state when the operand is (or is not) null.</summary>
        public FactState AssumeNullTest(FactState state, IOperation operand, bool wantNull) => Refine(AssumeNull(state, operand, wantNull));

        /// <summary>The state when the value matches (or does not match) the pattern.</summary>
        public FactState AssumePatternTest(FactState state, IOperation value, IPatternOperation pattern, bool truth) =>
            Refine(AssumePattern(state, value, pattern, truth));

        /// <summary>The state when <c>string.IsNullOrEmpty(argument)</c> or <c>IsNullOrWhiteSpace</c> has the given truth.</summary>
        public FactState AssumeStringTest(FactState state, IOperation argument, string name, bool truth) =>
            Refine(AssumeStringPredicate(state, name, argument, truth));

        private FactState AssumeCore(FactState state, IOperation condition, bool truth)
        {
            if (state.IsBottom)
            {
                return state;
            }

            if (condition.ConstantValue is { HasValue: true, Value: bool constant })
            {
                return constant == truth ? state : state.AsBottom();
            }

            if (!Analysis.DeepStack.HasSufficientExecutionStack())
            {
                return AssumeCoreOnFreshStack(state, condition, truth);
            }

            switch (condition)
            {
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return AssumeCore(state, not.Operand, !truth);
                case IBinaryOperation binary:
                    return AssumeBinary(state, binary, truth);
                case IIsPatternOperation isPattern:
                    return AssumePattern(state, isPattern.Value, isPattern.Pattern, truth);
                case IIsTypeOperation isType:
                    return AssumeType(state, isType.ValueOperand, isType.TypeOperand, truth != isType.IsNegated);
                case IInvocationOperation invocation:
                    return AssumeInvocation(state, invocation, truth);
                case IPropertyReferenceOperation property:
                    return AssumeProperty(state, property, truth);
                case IConversionOperation { Conversion.IsIdentity: true } conversion:
                    return AssumeCore(state, conversion.Operand, truth);
                default:
                    return AssumeBooleanValue(state, condition, truth);
            }
        }

        // Apart from AssumeCore, so the closure is only allocated when the stack is low.
        private FactState AssumeCoreOnFreshStack(FactState state, IOperation condition, bool truth) =>
            Analysis.DeepStack.RunOnSufficientStack(() => AssumeCore(state, condition, truth));

        private FactState AssumePatternOnFreshStack(FactState state, IOperation value, IPatternOperation pattern, bool truth) =>
            Analysis.DeepStack.RunOnSufficientStack(() => AssumePattern(state, value, pattern, truth));

        private FactState AssumeBinary(FactState state, IBinaryOperation binary, bool truth)
        {
            if (binary.OperatorMethod is { } method && !FactCalls.IsOperationTable(method) && !IsTypeNullTest(binary, method))
            {
                return state;
            }

            switch (binary.OperatorKind)
            {
                case BinaryOperatorKind.ConditionalAnd:
                case BinaryOperatorKind.And when binary.Type?.SpecialType == SpecialType.System_Boolean:
                    return truth
                        ? AssumeCore(AssumeCore(state, binary.LeftOperand, truth: true), binary.RightOperand, truth: true)
                        : AssumeCore(state, binary.LeftOperand, truth: false)
                            .Join(AssumeCore(AssumeCore(state, binary.LeftOperand, truth: true), binary.RightOperand, truth: false));
                case BinaryOperatorKind.ConditionalOr:
                case BinaryOperatorKind.Or when binary.Type?.SpecialType == SpecialType.System_Boolean:
                    return truth
                        ? AssumeCore(state, binary.LeftOperand, truth: true)
                            .Join(AssumeCore(AssumeCore(state, binary.LeftOperand, truth: false), binary.RightOperand, truth: true))
                        : AssumeCore(AssumeCore(state, binary.LeftOperand, truth: false), binary.RightOperand, truth: false);
                default:
                    return FactRelations.IsComparison(binary.OperatorKind)
                        ? AssumeComparison(state, binary.LeftOperand, binary.OperatorKind, binary.RightOperand, truth)
                        : state;
            }
        }

        private FactState AssumeComparison(FactState state, IOperation left, BinaryOperatorKind kind, IOperation right, bool truth)
        {
            bool leftNull = IsNullConstant(left);
            bool rightNull = IsNullConstant(right);
            if (kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals && (leftNull || rightNull))
            {
                IOperation operand = rightNull ? left : right;
                return AssumeNull(state, operand, wantNull: (kind == BinaryOperatorKind.Equals) == truth);
            }

            // Pointers are compared as `void*`, and a null converted to a pointer type is no constant. A pointer found null takes its count
            // with it; nothing is concluded about the pointer itself here.
            if (kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals
                && (IsNullPointer(left) || IsNullPointer(right))
                && (kind == BinaryOperatorKind.Equals) == truth)
            {
                return AssumeZeroPartner(state, IsNullPointer(right) ? left : right);
            }

            if ((kind == BinaryOperatorKind.Equals && truth) || (kind == BinaryOperatorKind.NotEquals && !truth))
            {
                state = AssumeZeroFields(AssumeZeroFields(state, left, right), right, left);
            }

            bool lifted = FactTypes.IsNullableValue(left.Type) || FactTypes.IsNullableValue(right.Type);
            if (lifted && !truth && FactRelations.IsOrdering(kind))
            {
                return state;
            }

            FactFamily family = FactTypes.FamilyOf(left.Type);
            if (family != FactTypes.FamilyOf(right.Type))
            {
                return state;
            }

            switch (family)
            {
                case FactFamily.Integer:
                    return AssumeInteger(state, left, truth ? kind : FactRelations.Negate(kind), right, lifted);
                case FactFamily.Float:
                    return AssumeFloat(state, left, kind, right, truth);
                case FactFamily.Other:
                    return state;
                default:
                    throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here.");
            }
        }

        private FactState AssumeInteger(FactState state, IOperation left, BinaryOperatorKind kind, IOperation right, bool lifted)
        {
            FactState narrowed = NarrowInteger(state, left, kind, _evaluator.Evaluate(state, right), lifted);
            if (narrowed.IsBottom)
            {
                return narrowed;
            }

            narrowed = NarrowInteger(narrowed, right, FactRelations.Mirror(kind), _evaluator.Evaluate(narrowed, left), lifted);
            return narrowed.IsBottom ? narrowed : AddConstraint(narrowed, left, kind, right);
        }

        private FactState NarrowInteger(FactState state, IOperation operand, BinaryOperatorKind kind, ValueFact otherFact, bool lifted)
        {
            FactTarget? target = _context.TryGetTarget(operand, FactFamily.Integer);
            if (target is null)
            {
                bool possible = !FactReduction.NarrowInteger(_evaluator.Evaluate(state, operand), kind, otherFact, lifted).IsEmpty;
                return possible ? state : state.AsBottom();
            }

            ValueFact current = state.Get(target.Key);
            if (target.IsLength)
            {
                Interval length = FactReduction.NarrowInterval(current.Length, kind, otherFact.Range);
                return Narrow(state, target.Key, current.WithLength(length));
            }

            return Narrow(state, target.Key, FactReduction.NarrowInteger(current, kind, otherFact, lifted));
        }

        private FactState AddConstraint(FactState state, IOperation left, BinaryOperatorKind kind, IOperation right)
        {
            FactTarget? x = _context.TryGetTarget(left, FactFamily.Integer);
            FactTarget? y = _context.TryGetTarget(right, FactFamily.Integer);
            if (x is null || y is null || x.IsLength || y.IsLength || x.Key.Equals(y.Key))
            {
                return state;
            }

            switch (kind)
            {
                case BinaryOperatorKind.LessThan:
                    return state.WithConstraint(x.Key, y.Key, -1);
                case BinaryOperatorKind.LessThanOrEqual:
                    return state.WithConstraint(x.Key, y.Key, 0);
                case BinaryOperatorKind.GreaterThan:
                    return state.WithConstraint(y.Key, x.Key, -1);
                case BinaryOperatorKind.GreaterThanOrEqual:
                    return state.WithConstraint(y.Key, x.Key, 0);
                case BinaryOperatorKind.Equals:
                    return state.WithConstraint(x.Key, y.Key, 0).WithConstraint(y.Key, x.Key, 0);
                default:
                    return state;
            }
        }

        private FactState AssumeFloat(FactState state, IOperation left, BinaryOperatorKind kind, IOperation right, bool truth)
        {
            ValueFact leftFact = _evaluator.Evaluate(state, left);
            ValueFact rightFact = _evaluator.Evaluate(state, right);
            FloatClass leftClasses = leftFact.Floats;
            FloatClass rightClasses = rightFact.Floats;
            FloatClass newLeft = FactRelations.NarrowFloat(leftClasses, kind, rightClasses, truth);
            FloatClass newRight = FactRelations.NarrowFloat(rightClasses, FactRelations.Mirror(kind), leftClasses, truth);
            FactState narrowed = NarrowFloats(state, left, newLeft, leftClasses);
            narrowed = NarrowFloats(narrowed, right, newRight, ReferenceEquals(narrowed, state) ? rightClasses : null);
            BinaryOperatorKind effective = truth ? kind : FactRelations.Negate(kind);
            FloatInterval leftRange = leftFact.FloatRange;
            FloatInterval rightRange = rightFact.FloatRange;
            if (!narrowed.IsBottom && IsStrictRangeImpossible(effective, leftRange, rightRange))
            {
                return NarrowImpossibleStrictFloatRange(narrowed, left, leftClasses, right, rightClasses, truth);
            }

            if (truth || rightClasses.Intersect(FloatClass.NaN).IsEmpty)
            {
                narrowed = NarrowFloatRange(narrowed, left, RangeAllowed(effective, rightRange));
            }

            if (truth || leftClasses.Intersect(FloatClass.NaN).IsEmpty)
            {
                narrowed = NarrowFloatRange(narrowed, right, RangeAllowed(FactRelations.Mirror(effective), leftRange));
            }

            return narrowed;
        }

        // Strict `<` and `>` over closed float intervals: when left's lower bound is already >= right's upper bound
        // (for `<`) or left's upper bound is already <= right's lower bound (for `>`), no non-NaN pair satisfies it.
        private static bool IsStrictRangeImpossible(BinaryOperatorKind effective, FloatInterval leftRange, FloatInterval rightRange) =>
            !leftRange.IsEmpty
            && !rightRange.IsEmpty
            && ((effective == BinaryOperatorKind.LessThan && leftRange.Lo >= rightRange.Hi)
                || (effective == BinaryOperatorKind.GreaterThan && leftRange.Hi <= rightRange.Lo));

        private FactState NarrowImpossibleStrictFloatRange(
            FactState narrowed,
            IOperation left,
            FloatClass leftClasses,
            IOperation right,
            FloatClass rightClasses,
            bool truth)
        {
            if (truth)
            {
                return narrowed.AsBottom();
            }

            bool leftNoNaN = leftClasses.Intersect(FloatClass.NaN).IsEmpty;
            bool rightNoNaN = rightClasses.Intersect(FloatClass.NaN).IsEmpty;
            if (leftNoNaN && rightNoNaN)
            {
                return narrowed.AsBottom();
            }

            if (rightNoNaN)
            {
                return NarrowFloatRange(narrowed, left, FloatInterval.Empty);
            }

            return leftNoNaN ? NarrowFloatRange(narrowed, right, FloatInterval.Empty) : narrowed;
        }

        // The values a comparison with a value in the other range allows; NaN is the classes' business.
        internal static FloatInterval RangeAllowed(BinaryOperatorKind kind, FloatInterval other)
        {
            if (other.IsEmpty)
            {
                return FloatInterval.Top;
            }

            return kind switch
            {
                BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual => new FloatInterval(double.NegativeInfinity, other.Hi),
                BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual => new FloatInterval(other.Lo, double.PositiveInfinity),
                BinaryOperatorKind.Equals => other,
                _ => FloatInterval.Top,
            };
        }

        private FactState NarrowFloatRange(FactState state, IOperation operand, FloatInterval allowed)
        {
            if (state.IsBottom || allowed.IsTop)
            {
                return state;
            }

            FactTarget? target = _context.TryGetTarget(operand, FactFamily.Float);
            if (target is null || target.IsLength)
            {
                return state;
            }

            ValueFact current = state.Get(target.Key);
            return Narrow(state, target.Key, current.WithFloatRange(current.FloatRange.Meet(allowed)));
        }

        private FactState NarrowFloats(FactState state, IOperation operand, FloatClass allowed, FloatClass? preEvaluated = null)
        {
            if (state.IsBottom)
            {
                return state;
            }

            FactTarget? target = _context.TryGetTarget(operand, FactFamily.Float);
            if (target is null || target.IsLength)
            {
                FloatClass evaluated = preEvaluated ?? _evaluator.Evaluate(state, operand).Floats;
                bool possible = !evaluated.Intersect(allowed).IsEmpty;
                return possible ? state : state.AsBottom();
            }

            ValueFact current = state.Get(target.Key);
            return Narrow(state, target.Key, current.WithFloats(current.Floats.Intersect(allowed)));
        }

        private FactState AssumeNull(FactState state, IOperation operand, bool wantNull)
        {
            if (wantNull)
            {
                state = AssumeZeroPartner(state, operand);
            }

            NullState wanted = wantNull ? NullState.Null : NullState.NotNull;
            FactTarget? target = _context.TryGetTarget(operand, FactFamily.Other);
            if (target is null || target.IsLength)
            {
                bool possible = !_evaluator.Evaluate(state, operand).Nullness.Meet(wanted).IsEmpty();
                return possible ? state : state.AsBottom();
            }

            ValueFact current = state.Get(target.Key);
            return Narrow(state, target.Key, current.WithNullness(current.Nullness.Meet(wanted)));
        }

        // A null pointer parameter whose callers pass it in a pair with its count: the count is 0.
        private FactState AssumeZeroPartner(FactState state, IOperation operand)
        {
            // "p == null" compares a pointer converted to another pointer type, which is null exactly when p is.
            IOperation tested = operand;
            while (tested is IConversionOperation { OperatorMethod: null, Type: IPointerTypeSymbol, Operand: { Type: IPointerTypeSymbol } inner })
            {
                tested = inner;
            }

            if (FactContext.Unwrap(tested) is not IParameterReferenceOperation { Parameter: var pointer }
                || !SymbolEqualityComparer.Default.Equals(pointer.ContainingSymbol, _context.Method)
                || _context.CompilationFacts is not { } facts
                || _context.Root is not { } body
                || !CrossMethod.CompilationFacts.MayHaveZeroPartner(pointer, body))
            {
                return state;
            }

            // What the class and the callers write isn't in the solve's receipt, so the solve isn't kept for another compilation.
            SolveReceipt.NoteUncacheable();
            if (facts.ZeroWhenNull(pointer) is not { } count)
            {
                return state;
            }

            TrackedValue key = TrackedValue.ForParameter(count);
            ValueFact current = state.Get(key);
            return Narrow(state, key, current.WithRange(current.Range.Meet(Interval.Range(0, 0))));
        }

        // A field of a readonly struct is 0 and every value of the struct keeps another field 0 with it.
        private FactState AssumeZeroFields(FactState state, IOperation operand, IOperation zero)
        {
            // The operand first: most comparisons read no such field, and their constants are of every type.
            if (FactContext.Unwrap(operand) is not IFieldReferenceOperation { Field: var field } reference
                || !CrossMethod.CompilationFacts.MayHaveZeroPartner(field, _context.Compilation)
                || FactContext.Unwrap(zero).ConstantValue is not { HasValue: true, Value: var compared }
                || Analysis.ConstantReads.IntegerOfConstant(compared) != 0
                || _context.CompilationFacts is not { } facts
                || _context.TryGetKey(reference) is not { Kind: TrackedKind.Member, Instance: { } owner })
            {
                return state;
            }

            // What the constructors and their callers write isn't in the solve's receipt, so the solve isn't kept for another compilation.
            SolveReceipt.NoteUncacheable();
            foreach (IFieldSymbol partner in facts.ZeroWhenZero(field))
            {
                TrackedValue key = TrackedValue.ForMember(owner, partner);
                ValueFact current = state.Get(key);
                state = Narrow(state, key, current.WithRange(current.Range.Meet(Interval.Range(0, 0))));
            }

            return state;
        }

        private FactState AssumePattern(FactState state, IOperation value, IPatternOperation pattern, bool truth)
        {
            if (!Analysis.DeepStack.HasSufficientExecutionStack())
            {
                return AssumePatternOnFreshStack(state, value, pattern, truth);
            }

            switch (pattern)
            {
                case IConstantPatternOperation constant when IsNullConstant(constant.Value):
                    return AssumeNull(state, value, wantNull: truth);
                case IConstantPatternOperation constant:
                    return AssumeComparison(state, value, BinaryOperatorKind.Equals, constant.Value, truth);
                case INegatedPatternOperation negated:
                    return AssumePattern(state, value, negated.Pattern, !truth);
                case IRelationalPatternOperation relational:
                    return AssumeComparison(state, value, relational.OperatorKind, relational.Value, truth);
                case IBinaryPatternOperation binary:
                    return AssumeBinaryPattern(state, value, binary, truth);
                case ITypePatternOperation typePattern:
                    return AssumeType(state, value, typePattern.MatchedType, truth);
                case IDeclarationPatternOperation { MatchesNull: false } declaration:
                    return declaration.MatchedType is { } matched ? AssumeType(state, value, matched, truth) : state;
                default:
                    return state;
            }
        }

        // A type test whose result follows from the static types: the type is already (or derives from) the tested type, so
        // only null fails it; or the types are sealed and unrelated, so it never matches.
        private FactState AssumeType(FactState state, IOperation value, ITypeSymbol target, bool truth)
        {
            bool? always = RegisteredTypeMatch(value, target) ?? StaticTypeMatch(value.Type, target);
            if (always is false)
            {
                return truth ? state.AsBottom() : state;
            }

            if (truth)
            {
                return AssumeNull(state, value, wantNull: false);
            }

            if (always is true)
            {
                if (RegisteredOperation.InterfacesOf(_context.Root, value) is not null)
                {
                    return state.AsBottom();
                }

                return value.Type is { IsValueType: true } and not INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }
                    ? state.AsBottom()
                    : AssumeNull(state, value, wantNull: true);
            }

            return state;
        }

        // A registered action's operation: it matches when every registered kind's interface does, and never when none can.
        private bool? RegisteredTypeMatch(IOperation value, ITypeSymbol target)
        {
            if (RegisteredOperation.InterfacesOf(_context.Root, value) is not { } registered)
            {
                return null;
            }

            bool? first = StaticTypeMatch(registered[0], target);
            return registered.All(kind => StaticTypeMatch(kind, target) == first) ? first : null;
        }

        // True: every non-null value of the static type matches. False: none does. Null: not known.
        private static bool? StaticTypeMatch(ITypeSymbol? source, ITypeSymbol target)
        {
            if (source is not INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Struct or TypeKind.Interface or TypeKind.Enum } from
                || target is not INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Struct or TypeKind.Interface or TypeKind.Enum } to
                || from.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T
                || to.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
            {
                return null;
            }

            for (ITypeSymbol? current = from; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current, to))
                {
                    return true;
                }
            }

            if (from.AllInterfaces.Any(candidate => SymbolEqualityComparer.Default.Equals(candidate, to)))
            {
                return true;
            }

            bool sourceClosed = from.IsSealed || from.IsValueType;
            bool targetDerivesFromSource = false;
            for (ITypeSymbol? current = to; current is not null; current = current.BaseType)
            {
                targetDerivesFromSource |= SymbolEqualityComparer.Default.Equals(current, from);
            }

            bool targetClosedAndUnrelated = (to.IsSealed || to.IsValueType) && from.TypeKind != TypeKind.Interface && !targetDerivesFromSource;
            return sourceClosed || targetClosedAndUnrelated ? false : null;
        }

        private FactState AssumeBinaryPattern(FactState state, IOperation value, IBinaryPatternOperation pattern, bool truth)
        {
            bool isAnd = pattern.OperatorKind == BinaryOperatorKind.And;
            if (isAnd == truth)
            {
                FactState first = AssumePattern(state, value, pattern.LeftPattern, truth);
                return AssumePattern(first, value, pattern.RightPattern, truth);
            }

            FactState left = AssumePattern(state, value, pattern.LeftPattern, truth);
            FactState afterLeft = AssumePattern(state, value, pattern.LeftPattern, !truth);
            return left.Join(AssumePattern(afterLeft, value, pattern.RightPattern, truth));
        }

        private FactState AssumeInvocation(FactState state, IInvocationOperation invocation, bool truth)
        {
            if (PredicateOf(invocation) is { } predicate)
            {
                bool? known = state.PredicateValue(predicate);
                if (known is { } value)
                {
                    return value == truth ? state : state.AsBottom();
                }

                return state.WithPredicate(predicate, truth);
            }

            IMethodSymbol method = invocation.TargetMethod;
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET static predicate signatures (`double.IsNaN(d)`, `string.IsNullOrEmpty(s)`), each taking one argument; the count is of the call's arguments.
            if (invocation.Arguments is not [var onlyArgument] || !method.IsStatic)
            {
                return state;
            }

            IOperation argument = onlyArgument.Value;
            switch (method.ContainingType.SpecialType)
            {
                case SpecialType.System_Single:
                case SpecialType.System_Double:
                    return AssumeFloatPredicate(state, method.Name, argument, truth);
                case SpecialType.System_String:
                    return AssumeStringPredicate(state, method.Name, argument, truth);
                default:
                    return state;
            }
        }

        // A call of a pure predicate on constants and on tracked values of simple types, on this instance or none.
        private PredicateKey? PredicateOf(IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod.OriginalDefinition;
            bool plainReceiver = invocation.Instance is null
                || invocation.Instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance };
            if (!plainReceiver || method.ReturnType.SpecialType != SpecialType.System_Boolean || invocation.Arguments.IsEmpty
                || !WellKnown.HasSourceLocation(method, _context.Compilation) || !_context.SymbolFacts.IsPure(method))
            {
                return null;
            }

            ImmutableArray<TrackedValue?>.Builder keys = ImmutableArray.CreateBuilder<TrackedValue?>(invocation.Arguments.Length);
            ImmutableArray<object?>.Builder constants = ImmutableArray.CreateBuilder<object?>(invocation.Arguments.Length);
            foreach (IArgumentOperation argument in invocation.Arguments)
            {
                if (argument.Parameter is not { RefKind: RefKind.None })
                {
                    return null;
                }

                if (argument.Value.ConstantValue.HasValue)
                {
                    keys.Add(null);
                    constants.Add(argument.Value.ConstantValue.Value);
                    continue;
                }

                TrackedValue? key = _context.TryGetKey(FactContext.Unwrap(argument.Value));
                bool simple = key is { Kind: TrackedKind.Local or TrackedKind.Parameter or TrackedKind.Field }
                    && (FactTypes.FamilyOf(key.Type) != FactFamily.Other || key.Type?.SpecialType == SpecialType.System_String);
                if (!simple)
                {
                    return null;
                }

                keys.Add(key);
                constants.Add(null);
            }

            return new PredicateKey(method, keys.ToImmutable(), constants.ToImmutable());
        }

        private FactState AssumeFloatPredicate(FactState state, string name, IOperation argument, bool truth)
        {
            FloatClass classes;
            switch (name)
            {
                case "IsFinite":
                    classes = FloatClass.Finite;
                    break;
                case "IsNaN":
                    classes = FloatClass.NaN;
                    break;
                case "IsInfinity":
                    classes = FloatClass.NegativeInfinity.Union(FloatClass.PositiveInfinity);
                    break;
                case "IsPositiveInfinity":
                    classes = FloatClass.PositiveInfinity;
                    break;
                case "IsNegativeInfinity":
                    classes = FloatClass.NegativeInfinity;
                    break;
                default:
                    return state;
            }

            FloatClass allowed = truth ? classes : Complement(classes);
            return NarrowFloats(state, argument, allowed);
        }

        private FactState AssumeStringPredicate(FactState state, string name, IOperation argument, bool truth)
        {
            bool isEmptyTest = FactCalls.NameIs(name, "IsNullOrEmpty");
            if (!isEmptyTest && !FactCalls.NameIs(name, "IsNullOrWhiteSpace"))
            {
                return state;
            }

            FactTarget? target = _context.TryGetTarget(argument, FactFamily.Other);
            if (target is null || target.IsLength)
            {
                return state;
            }

            ValueFact current = state.Get(target.Key);
            if (truth)
            {
                // A null string is also "null or empty", so only a string known to be non-null has its length narrowed.
                bool nonNull = current.Nullness == NullState.NotNull;
                return isEmptyTest && nonNull ? Narrow(state, target.Key, current.WithLength(current.Length.Meet(Interval.Point(0)))) : state;
            }

            ValueFact notNull = current.WithNullness(current.Nullness.Meet(NullState.NotNull)).WithLength(current.Length.Meet(Interval.AtLeast(1)));
            return Narrow(state, target.Key, notNull);
        }

        private FactState AssumeProperty(FactState state, IPropertyReferenceOperation reference, bool truth)
        {
            IPropertySymbol property = reference.Property;
            if (reference.Instance is not { } instance)
            {
                return state;
            }

            if (WellKnown.IsNullableProperty(property, "HasValue") && FactTypes.IsNullableValue(instance.Type))
            {
                return AssumeNull(state, instance, wantNull: !truth);
            }

            if (!WellKnown.IsEmptiness(property, _context.Compilation))
            {
                return TryAssumeComputedBoolProperty(state, property, instance, truth);
            }

            FactTarget? target = _context.TryGetTarget(instance, FactFamily.Other);
            if (target is null || target.IsLength)
            {
                return state;
            }

            ValueFact current = state.Get(target.Key);
            Interval length = current.Length.Meet(truth ? Interval.Point(0) : Interval.AtLeast(1));
            return Narrow(state, target.Key, current.WithLength(length));
        }

        private FactState TryAssumeComputedBoolProperty(FactState state, IPropertySymbol property, IOperation instance, bool truth)
        {
            if (_context.Compilation is not { } compilation
                || property.IsStatic || property.IsVirtual || property.IsAbstract || (property.IsOverride && !property.IsSealed)
                || property.Type.SpecialType != SpecialType.System_Boolean
                || property.GetMethod is not { } getter
                || _context.TryGetKey(FactContext.Unwrap(instance)) is not { Kind: TrackedKind.Local or TrackedKind.Parameter } ownerKey
                || _context.CompilationFacts is not { } compFacts
                || compFacts.BodyRootOf(getter) is not { } getterBody)
            {
                return state;
            }

            IOperation? returnedExpr = ExtractSingleReturnedExpression(getterBody);
            if (returnedExpr is not IBinaryOperation { OperatorMethod: null } cmp
                || !FactRelations.IsComparison(cmp.OperatorKind)
                || FactContext.Unwrap(cmp.LeftOperand) is not IPropertyReferenceOperation { Instance: IInstanceReferenceOperation, Property: var testedProp }
                || TrackedValue.BackingFieldOf(testedProp, _context.Compilation) is null
                || !cmp.RightOperand.ConstantValue.HasValue)
            {
                return state;
            }

            TrackedValue memberKey = TrackedValue.ForMember(ownerKey, testedProp);
            BinaryOperatorKind effective = truth ? cmp.OperatorKind : FactRelations.Negate(cmp.OperatorKind);
            ValueFact rightFact = _evaluator.Evaluate(state, cmp.RightOperand);
            ValueFact narrowedProp = FactReduction.NarrowInteger(state.Get(memberKey), effective, rightFact, lifted: false);
            FactState updated = Narrow(state, memberKey, narrowedProp);
            if (updated.IsBottom || testedProp.ContainingType is not { IsSealed: true } closedOwner)
            {
                return updated;
            }

            // What the constructor and its one caller leave decides a sibling's answer, Top too, and the solve's receipt does not record it.
            SolveReceipt.NoteUncacheable();
            foreach (IPropertySymbol sibling in closedOwner.GetMembers().OfType<IPropertySymbol>())
            {
                if (!SymbolEqualityComparer.Default.Equals(sibling, testedProp) && TrackedValue.BackingFieldOf(sibling, _context.Compilation) is not null)
                {
                    ValueFact derivedSibling = _context.AsRead(sibling, compFacts.ConditionalPropertyFactOf(closedOwner, testedProp, narrowedProp, sibling));
                    if (!derivedSibling.SameAs(ValueFact.Top))
                    {
                        TrackedValue sibKey = TrackedValue.ForMember(ownerKey, sibling);
                        updated = Narrow(updated, sibKey, updated.Get(sibKey).Meet(derivedSibling));
                    }
                }
            }

            return updated;
        }

        private static IOperation? ExtractSingleReturnedExpression(IOperation body)
        {
            var returns = body.DescendantsAndSelf().OfType<IReturnOperation>().ToList();
            if (returns.Count == 1)
            {
                return returns[0].ReturnedValue;
            }

            return body is not (Microsoft.CodeAnalysis.Operations.IMethodBodyOperation or Microsoft.CodeAnalysis.Operations.IBlockOperation)
                ? body
                : null;
        }

        private FactState AssumeBooleanValue(FactState state, IOperation condition, bool truth)
        {
            FactTarget? target = _context.TryGetTarget(condition, FactFamily.Integer);
            if (target is null || target.IsLength)
            {
                return state;
            }

            long value = truth ? 1 : 0;
            ValueFact current = state.Get(target.Key);
            ValueFact narrowed = current.WithRange(current.Range.Meet(Interval.Point(value))).WithSet(current.Set.AssumeEqual(value));
            FactState updated = Narrow(state, target.Key, FactReduction.Reduce(narrowed));
            return updated.IsBottom ? updated : NarrowWriteOnceTernaryDependents(updated, target.Key, truth);
        }

        private FactState NarrowWriteOnceTernaryDependents(FactState state, TrackedValue flagKey, bool truth)
        {
            if (flagKey is not { Kind: TrackedKind.Local, Symbol: ILocalSymbol flagLocal })
            {
                return state;
            }

            IReadOnlyDictionary<ISymbol, ImmutableArray<(ILocalSymbol Dependent, IConditionalOperation Ternary)>>? precomputed =
                _context.WriteOnceTernaries ?? (_context.Root is { } root ? MethodFacts.ScanWriteOnceTernaries(root) : null);
            return precomputed is { Count: > 0 } && precomputed.TryGetValue(flagLocal, out ImmutableArray<(ILocalSymbol Dependent, IConditionalOperation Ternary)> dependents)
                ? ApplyTernaryDependents(state, dependents, truth)
                : state;
        }

        private FactState ApplyTernaryDependents(
            FactState state,
            ImmutableArray<(ILocalSymbol Dependent, IConditionalOperation Ternary)> dependents,
            bool truth)
        {
            FactState current = state;
            for (int i = 0; i < dependents.Length; i++)
            {
                var (depSymbol, ternary) = dependents[i];
                if (ternary.WhenFalse is { } wf && _context.KeyOfLocal(depSymbol) is { } depKey)
                {
                    IOperation chosen = truth ? ternary.WhenTrue : wf;
                    if (chosen.ConstantValue.HasValue)
                    {
                        ValueFact constFact = FactEvaluator.FromConstant(depKey.Type, chosen.ConstantValue.Value);
                        current = Narrow(current, depKey, FactReduction.Reduce(current.Get(depKey).Meet(constFact)));
                        if (current.IsBottom)
                        {
                            return current;
                        }
                    }
                }
            }

            return current;
        }

        // Narrows a key; a flow capture is a copy of a tracked value, so what holds for the copy holds for the value.
        private static FactState Narrow(FactState state, TrackedValue key, ValueFact fact)
        {
            FactState narrowed = state.With(key, fact);
            if (narrowed.IsBottom || key.Kind != TrackedKind.Capture)
            {
                return narrowed;
            }

            return narrowed.AliasOf(key.Capture) is { } source ? narrowed.With(source, narrowed.Get(source).Meet(fact)) : narrowed;
        }

        /// <summary>
        /// Re-evaluates the definitions of the tracked values against what the state now knows. Evaluating a definition
        /// can itself assume a condition (a boolean local defined from a comparison), and that assumption would refine
        /// the same definitions again, without end: a refinement inside a refinement is skipped, which only costs
        /// precision, because what it would add the outer refinement derives by its own rounds.
        /// </summary>
        public FactState Refine(FactState state)
        {
            using var scope = EngineScope.Enter(this);
            if (_refineDepth > 0)
            {
                return state;
            }

            _refineDepth++;
            try
            {
                return RefineDefinitions(state);
            }
            finally
            {
                _refineDepth--;
            }
        }

        private FactState RefineDefinitions(FactState state)
        {
            if (state.HasNoDefinitions)
            {
                return state;
            }

            if (state.HasNoUnsettledDefinitions)
            {
                return state.Settled();
            }

            HashSet<int> dirtySlots = SeedDirtyDefinitionSlots(state);
            FactState current = state;
            for (int round = 0; round < Analysis.AnalysisLimits.Current.RefineSteps && !current.IsBottom; round++)
            {
                if (!TryRefineFirstDirtyDefinition(ref current, dirtySlots))
                {
                    return current.Settled();
                }
            }

            return current;
        }

        private HashSet<int> SeedDirtyDefinitionSlots(FactState state)
        {
            var dirty = new HashSet<int>();
            if (state.UnsettledKeys is { } unsettled)
            {
                foreach (TrackedValue changed in unsettled)
                {
                    MarkDirtyForChangedKey(state, changed, dirty);
                }

                return dirty;
            }

            FactMap<FactDefinition>.Entry[] all = state.DefinitionMap.RawEntries;
            for (int i = 0; i < all.Length; i++)
            {
                dirty.Add(all[i].Slot);
            }

            return dirty;
        }

        private bool TryRefineFirstDirtyDefinition(ref FactState current, HashSet<int> dirtySlots)
        {
            if (dirtySlots.Count == 0)
            {
                return false;
            }

            FactMap<FactDefinition>.Entry[] entries = current.DefinitionMap.RawEntries;
            for (int i = 0; i < entries.Length; i++)
            {
                FactMap<FactDefinition>.Entry entry = entries[i];
                if (dirtySlots.Contains(entry.Slot))
                {
                    ValueFact stored = current.Get(entry.Key);
                    if (TryNarrowLengthOwnerFromDefinition(current, entry.Value.Expression, stored, out FactState narrowedOwnerState, out TrackedValue? narrowedOwner))
                    {
                        current = narrowedOwnerState;
                        if (!current.IsBottom && narrowedOwner is not null)
                        {
                            MarkDirtyForChangedKey(current, narrowedOwner, dirtySlots);
                        }

                        return true;
                    }

                    if (!entry.Value.NonFiniteOnly && TryNarrowOperandsOfMinOrMax(ref current, entry.Key, entry.Value.Expression, stored, dirtySlots))
                    {
                        return true;
                    }

                    ValueFact evaluated = _evaluator.Evaluate(current, entry.Value.Expression);
                    ValueFact derived = entry.Value.NonFiniteOnly
                        ? (evaluated.Floats.Intersect(FloatClass.Finite).IsEmpty
                            ? FactReduction.Reduce(stored.WithFloats(stored.Floats.Intersect(FloatClass.NonFinite)))
                            : stored)
                        : FactReduction.Reduce(stored.Meet(evaluated));
                    dirtySlots.Remove(entry.Slot);
                    if (!derived.SameAs(stored))
                    {
                        current = current.With(entry.Key, derived);
                        if (!current.IsBottom)
                        {
                            MarkDirtyForChangedKey(current, entry.Key, dirtySlots);
                        }

                        return true;
                    }
                }
            }

            return false;
        }

        private void MarkDirtyForChangedKey(FactState state, TrackedValue changed, HashSet<int> dirtySlots)
        {
            if (state.DefinitionOf(changed) is not null)
            {
                dirtySlots.Add(_context.SlotOf(changed));
            }

            IReadOnlyList<TrackedValue> readers = _context.ReadersOf(changed);
            for (int i = 0; i < readers.Count; i++)
            {
                TrackedValue reader = readers[i];
                if (state.DefinitionOf(reader) is { } definition && definition.Reads.Contains(changed))
                {
                    dirtySlots.Add(_context.SlotOf(reader));
                }
            }
        }

        // The smaller of two numbers is at most each of them, so what bounds it from below bounds both; the larger bounds both from
        // above. Nothing goes the other way: the smaller being small says nothing of which one is.
        private bool TryNarrowOperandsOfMinOrMax(ref FactState current, TrackedValue result, IOperation expression, ValueFact stored, HashSet<int> dirtySlots)
        {
            if (FactContext.Unwrap(expression) is not IInvocationOperation
                {
                    Arguments: [var first, var second],
                    TargetMethod: var method,
                }
                || !FactCalls.IsMathMember(method, "Min", "Max"))
            {
                return false;
            }

            FactFamily family = FactTypes.FamilyOf(method.ReturnType);
            // A result that may be NaN is above and below nothing, and a conversion into another family may round.
            if (family == FactFamily.Other
                || FactTypes.FamilyOf(result.Type) != family
                || (family == FactFamily.Float && !stored.Floats.Intersect(FloatClass.NaN).IsEmpty))
            {
                return false;
            }

            BinaryOperatorKind kind = FactCalls.NameIs(method.Name, "Min") ? BinaryOperatorKind.GreaterThanOrEqual : BinaryOperatorKind.LessThanOrEqual;
            bool narrowed = false;
            foreach (IOperation operand in new[] { first.Value, second.Value })
            {
                narrowed |= TryNarrowOperand(ref current, operand, kind, stored, dirtySlots);
                narrowed |= !current.IsBottom && TryNarrowOperandsOfMinOrMaxWithin(ref current, operand, method.Name, result, stored, dirtySlots);
            }

            return narrowed;
        }

        // `Math.Min(Math.Min(a, b), c)`: what bounds the outer one bounds the inner one's operands.
        private bool TryNarrowOperandsOfMinOrMaxWithin(ref FactState current, IOperation operand, string outer, TrackedValue result, ValueFact stored, HashSet<int> dirtySlots) =>
            FactContext.Unwrap(operand) is IInvocationOperation inner
            && FactCalls.NameIs(inner.TargetMethod.Name, outer)
            && TryNarrowOperandsOfMinOrMax(ref current, result, inner, stored, dirtySlots);

        private bool TryNarrowOperand(ref FactState current, IOperation operand, BinaryOperatorKind kind, ValueFact bound, HashSet<int> dirtySlots)
        {
            FactFamily family = FactTypes.FamilyOf(operand.Type);
            if (current.IsBottom || _context.TryGetTarget(operand, family) is not { } target)
            {
                return false;
            }

            ValueFact before = current.Get(target.Key);
            FactState updated;
            switch (family)
            {
                case FactFamily.Integer:
                    updated = NarrowInteger(current, operand, kind, bound, lifted: false);
                    break;
                case FactFamily.Float:
                    FloatClass classes = _evaluator.Evaluate(current, operand).Floats;
                    updated = NarrowFloats(current, operand, FactRelations.NarrowFloat(classes, kind, bound.Floats, truth: true), classes);
                    updated = NarrowFloatRange(updated, operand, RangeAllowed(kind, bound.FloatRange));
                    break;
                case FactFamily.Other:
                    return false;
                default:
                    throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here.");
            }

            if (!updated.IsBottom && updated.Get(target.Key).SameAs(before))
            {
                return false;
            }

            current = updated;
            if (!current.IsBottom)
            {
                MarkDirtyForChangedKey(current, target.Key, dirtySlots);
            }

            return true;
        }

        private bool TryNarrowLengthOwnerFromDefinition(
            FactState current,
            IOperation expression,
            ValueFact stored,
            out FactState updated,
            out TrackedValue? narrowedOwner)
        {
            updated = current;
            narrowedOwner = null;
            if (stored.Range == Interval.Point(0) && ProductBound.OfZero(_context, expression) is { } bounded)
            {
                ValueFact factor = current.Get(bounded.Owner);
                ValueFact atMost = factor.WithLength(factor.Length.Meet(Interval.Range(0, bounded.Bound)));
                if (!atMost.SameAs(factor))
                {
                    updated = current.With(bounded.Owner, atMost);
                    narrowedOwner = bounded.Owner;
                    return true;
                }
            }

            if (_context.TryGetTarget(expression, FactFamily.Integer) is { IsLength: true } lengthOf
                && (lengthOf.Key.Type is IArrayTypeSymbol || FactContext.IsSpanType(lengthOf.Key.Type, _context.Compilation) || lengthOf.Key.Type?.SpecialType == SpecialType.System_String))
            {
                ValueFact owner = current.Get(lengthOf.Key);
                ValueFact narrowedFact = owner.WithLength(owner.Length.Meet(stored.Range));
                if (!narrowedFact.SameAs(owner))
                {
                    updated = current.With(lengthOf.Key, narrowedFact);
                    narrowedOwner = lengthOf.Key;
                    return true;
                }
            }

            return false;
        }

        private static FloatClass Complement(FloatClass classes) =>
            FloatClass.FromBits(FloatClass.AllBits & ~classes.Bits);

        // `==` and `!=` of System.Type itself against null: .NET's own operators, which answer what the built-in comparison would.
        private static bool IsTypeNullTest(IBinaryOperation binary, IMethodSymbol method) =>
            method is { MethodKind: MethodKind.UserDefinedOperator, Name: WellKnownMemberNames.EqualityOperatorName or WellKnownMemberNames.InequalityOperatorName }
            && WellKnown.IsLibraryType(method.ContainingType, "System.Type")
            && (IsNullConstant(binary.LeftOperand) || IsNullConstant(binary.RightOperand));

        private static bool IsNullConstant(IOperation operation) =>
            operation.ConstantValue is { HasValue: true, Value: null };

        private static bool IsNullPointer(IOperation operation) =>
            operation is IConversionOperation { OperatorMethod: null, Type: IPointerTypeSymbol, Operand: var value }
            && (IsNullConstant(value) || IsNullPointer(value));

        /// <summary>Makes an engine the owner of this thread's depths for a while, starting them at zero when it was not.</summary>
        private readonly struct EngineScope : System.IDisposable
        {
            private readonly bool _entered;
            private readonly FactAssumer? _previousOwner;
            private readonly int _previousAssumeDepth;
            private readonly int _previousRefineDepth;
            private readonly Dictionary<TruthKey, ValueFact>? _previousTruths;

            private EngineScope(FactAssumer? previousOwner, int previousAssumeDepth, int previousRefineDepth, Dictionary<TruthKey, ValueFact>? previousTruths)
            {
                _entered = true;
                _previousOwner = previousOwner;
                _previousAssumeDepth = previousAssumeDepth;
                _previousRefineDepth = previousRefineDepth;
                _previousTruths = previousTruths;
            }

            public static EngineScope Enter(FactAssumer engine)
            {
                if (ReferenceEquals(_owner, engine))
                {
                    return default;
                }

                var scope = new EngineScope(_owner, _assumeDepth, _refineDepth, _truths);
                _owner = engine;
                _assumeDepth = 0;
                _refineDepth = 0;
                _truths = null;
                return scope;
            }

            public void Dispose()
            {
                if (_entered)
                {
                    _owner = _previousOwner;
                    _assumeDepth = _previousAssumeDepth;
                    _refineDepth = _previousRefineDepth;
                    _truths = _previousTruths;
                }
            }
        }

        /// <summary>What this class keeps per thread, for work that goes on on another thread while this one waits.</summary>
        internal struct PerThread
        {
            private FactAssumer? _engine;
            private int _assuming;
            private int _refining;
            private Dictionary<TruthKey, ValueFact>? _known;

            public static PerThread Capture() => new() { _engine = _owner, _assuming = _assumeDepth, _refining = _refineDepth, _known = _truths };

            public readonly void TakeOver()
            {
                _owner = _engine;
                _assumeDepth = _assuming;
                _refineDepth = _refining;
                _truths = _known;
            }
        }

        /// <summary>A boolean expression in one state, at one nesting: the state and the expression by reference.</summary>
        private readonly struct TruthKey : System.IEquatable<TruthKey>
        {
            private readonly FactState _state;
            private readonly IOperation _operation;
            private readonly int _depth;
            private readonly bool _refining;

            public TruthKey(FactState state, IOperation operation, int depth, bool refining)
            {
                _state = state;
                _operation = operation;
                _depth = depth;
                _refining = refining;
            }

            public bool Equals(TruthKey other) =>
                ReferenceEquals(_state, other._state) && ReferenceEquals(_operation, other._operation) && _depth == other._depth && _refining == other._refining;

            public override bool Equals(object? obj) => obj is TruthKey other && Equals(other);

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(_state);
                    hash = (hash * 397) ^ System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(_operation);
                    return (hash * 397) ^ ((_depth << 1) | (_refining ? 1 : 0));
                }
            }
        }
    }
}
