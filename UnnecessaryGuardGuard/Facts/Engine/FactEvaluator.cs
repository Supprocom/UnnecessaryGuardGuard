using System;
using System.Collections.Immutable;
using System.Linq;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Computes what is known about the value of an expression in a given state.</summary>
    internal sealed class FactEvaluator
    {
        private static readonly Interval LengthRange = Interval.Range(0, int.MaxValue);

        private readonly FactContext _context;
        private FactAssumer? _assumer;

        // What each call applied so far returns, read with what it was passed before the call was applied.
        private readonly System.Collections.Generic.Dictionary<IInvocationOperation, Interval> _callLengths = new();

        /// <summary>Builds an evaluator for one method; with <paramref name="callResults"/> it reads what calls return from their bodies.</summary>
        public FactEvaluator(FactContext context, CallResults? callResults = null)
        {
            _context = context;
            CallResults = callResults;
        }

        internal CallResults? CallResults { get; }

        /// <summary>Reads what the call returns in the state it runs in; the value of the call is then read with it.</summary>
        internal void ReadCallResult(FactState state, IInvocationOperation invocation)
        {
            if (CallResults is null)
            {
                return;
            }

            if (!state.IsBottom && CallResults.LengthOf(this, state, invocation) is { } length)
            {
                _callLengths[invocation] = length;
            }
            else
            {
                _ = _callLengths.Remove(invocation);
            }
        }

        private FactAssumer Assumer => _assumer ?? throw new InvalidOperationException();

        /// <summary>The fact of an expression. Anything the engine does not model is Top of its type.</summary>
        public ValueFact Evaluate(FactState state, IOperation operation)
        {
            if (!DeepStack.HasSufficientExecutionStack())
            {
                return EvaluateOnFreshStack(state, operation);
            }

            IOperation current = operation;
            System.Collections.Generic.List<EvalFrame>? frames = null;
            while (true)
            {
                if (!TryEvaluateDirectOrStep(state, ref current, ref frames, out ValueFact? produced))
                {
                    continue;
                }

                ValueFact value = produced;
                while (true)
                {
                    if (frames is null || frames.Count == 0)
                    {
                        return value;
                    }

                    int last = frames.Count - 1;
                    EvalFrame frame = frames[last];
                    frames.RemoveAt(last);
                    if (frame.Kind == EvalFrameKind.BinaryPendingRight)
                    {
                        var binary = (IBinaryOperation)frame.Operation;
                        frames.Add(new EvalFrame(EvalFrameKind.BinaryCombine, binary, value));
                        current = binary.RightOperand;
                        break;
                    }

                    value = ApplyEvalFrame(state, frame, value);
                }
            }
        }

        // Apart from Evaluate, so the closure is only allocated when the stack is low.
        private ValueFact EvaluateOnFreshStack(FactState state, IOperation operation) =>
            DeepStack.RunOnSufficientStack(() => Evaluate(state, operation));

        private bool TryEvaluateDirectOrStep(
            FactState state,
            ref IOperation current,
            ref System.Collections.Generic.List<EvalFrame>? frames,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ValueFact? value)
        {
            if (current.ConstantValue.HasValue)
            {
                value = FromConstant(current.Type, current.ConstantValue.Value);
                return true;
            }

            switch (current)
            {
                case IParenthesizedOperation parenthesized:
                    current = parenthesized.Operand;
                    value = null;
                    return false;
                case IConversionOperation conversion:
                    return TryStepConversion(conversion, ref current, ref frames, out value);
                case IBinaryOperation binary:
                    return TryStepBinary(state, binary, ref current, ref frames, out value);
                case IUnaryOperation unary:
                    return TryStepUnary(state, unary, ref current, ref frames, out value);
                default:
                    value = EvaluateNonChain(state, current);
                    return true;
            }
        }

        private ValueFact EvaluateNonChain(FactState state, IOperation operation) =>
            operation switch
            {
                ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation
                    or IArrayElementReferenceOperation or IFlowCaptureReferenceOperation => EvaluateReference(state, operation),
                IInstanceReferenceOperation => NotNullOf(operation.Type),
                IInvocationOperation invocation => EvaluateInvocation(state, invocation),
                IPropertyReferenceOperation property => EvaluateProperty(state, property),
                IObjectCreationOperation creation => EvaluateObjectCreation(creation),
                // `new T()` of a type parameter that is a class is never null; of any other it can be, T being `int?`.
                ITypeParameterObjectCreationOperation { Type.IsReferenceType: true } => NotNullOf(operation.Type),
                ICollectionExpressionOperation collection => EvaluateCollectionExpression(collection),
                IAnonymousObjectCreationOperation or IDelegateCreationOperation
                    or IInterpolatedStringOperation or ITypeOfOperation => NotNullOf(operation.Type),
                _ when operation.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.StackAllocArrayCreationExpressionSyntax
                    or Microsoft.CodeAnalysis.CSharp.Syntax.ImplicitStackAllocArrayCreationExpressionSyntax => EvaluateStackAlloc(state, operation),
                IArrayCreationOperation array => EvaluateArrayCreation(state, array),
                IConditionalOperation conditional => EvaluateConditional(state, conditional),
                ISwitchExpressionOperation switchExpression => EvaluateSwitchExpression(state, switchExpression),
                ISimpleAssignmentOperation assignment => ValueOfTarget(state, assignment.Target, operation.Type),
                ICompoundAssignmentOperation compound => ValueOfTarget(state, compound.Target, operation.Type),
                IIncrementOrDecrementOperation { IsPostfix: false } increment => ValueOfTarget(state, increment.Target, operation.Type),
                IIsPatternOperation => EvaluateBool(state, operation),
                _ => FactTypes.TopOfExpression(operation.Type),
            };

        private static void PushFrame(ref System.Collections.Generic.List<EvalFrame>? frames, EvalFrameKind kind, IOperation operation) =>
            (frames ??= new System.Collections.Generic.List<EvalFrame>()).Add(new EvalFrame(kind, operation, left: null));

        private ValueFact ApplyEvalFrame(FactState state, EvalFrame frame, ValueFact value)
        {
            switch (frame.Kind)
            {
                case EvalFrameKind.BinaryCombine when frame.Left is { } left:
                    return FinishBinary(state, (IBinaryOperation)frame.Operation, left, value);
                case EvalFrameKind.UnaryMinus:
                    var unary = (IUnaryOperation)frame.Operation;
                    return FactArithmetic.Negate(value, unary.Type, unary.IsChecked);
                case EvalFrameKind.SpanConversion:
                    return NotNullOf(frame.Operation.Type).WithLength(value.Length);
                case EvalFrameKind.Conversion:
                    return FinishConversion((IConversionOperation)frame.Operation, value);
                default:
                    throw new System.Diagnostics.UnreachableException("An EvalFrameKind member has no branch here.");
            }
        }

        private enum EvalFrameKind : byte
        {
            Conversion,
            SpanConversion,
            UnaryMinus,
            BinaryPendingRight,
            BinaryCombine,
        }

        private readonly struct EvalFrame
        {
            public EvalFrame(EvalFrameKind kind, IOperation operation, ValueFact? left)
            {
                Kind = kind;
                Operation = operation;
                Left = left;
            }

            public EvalFrameKind Kind { get; }

            public IOperation Operation { get; }

            public ValueFact? Left { get; }
        }

        /// <summary>The fact of a boolean expression: 1 when it cannot be false, 0 when it cannot be true.</summary>
        public ValueFact EvaluateBool(FactState state, IOperation operation) => Assumer.TruthOf(state, operation);

        /// <summary>Connects the assumer, which evaluates the operands of comparisons.</summary>
        internal void Attach(FactAssumer assumer) => _assumer = assumer;

        /// <summary>Assumes a condition from inside a transfer step (such as a single-condition user throw helper).</summary>
        internal FactState AssumeInTransfer(FactState state, IOperation condition, bool truth) => Assumer.Assume(state, condition, truth);

        private static ValueFact EvaluateObjectCreation(IObjectCreationOperation creation)
        {
            ValueFact result = NotNullOf(creation.Type);
            // Each element of a collection initializer is one call of List<T>.Add, which adds one. A call of anything else, such as
            // an extension Add or an indexer write, counts nothing.
            var written = creation.Initializer?.Initializers ?? ImmutableArray<IOperation>.Empty;
            bool onlyAdds = written.All(static element => element is IInvocationOperation add
                && WellKnown.IsLibraryType(add.TargetMethod.ContainingType, "System.Collections.Generic.List`1"));
            if (onlyAdds
                && WellKnown.IsLibraryType(creation.Type, "System.Collections.Generic.List`1")
                && (creation.Arguments.IsEmpty
                    || creation.Arguments.All(argument => argument.Parameter?.Type.SpecialType == SpecialType.System_Int32)))
            {
                return result.WithLength(Interval.Point(written.Length));
            }

            return result;
        }

        private ValueFact EvaluateCollectionExpression(ICollectionExpressionOperation collection)
        {
            // A [CollectionBuilder] type gets its value from a Create method, and one that is not .NET's may return null.
            if (collection.ConstructMethod is { MethodKind: not MethodKind.Constructor } builder
                && (_context.Compilation is not { } compilation || !DotNetAssemblies.ShipsWithSdk(compilation, builder)))
            {
                return FactTypes.TopOfExpression(collection.Type);
            }

            return collection.Elements.All(static el => el is not ISpreadOperation)
                ? NotNullOf(collection.Type).WithLength(Interval.Point(collection.Elements.Length))
                : NotNullOf(collection.Type);
        }

        private ValueFact EvaluateStackAlloc(FactState state, IOperation alloc)
        {
            if (alloc.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.StackAllocArrayCreationExpressionSyntax { Type: Microsoft.CodeAnalysis.CSharp.Syntax.ArrayTypeSyntax { RankSpecifiers: var ranks } }
                && ranks.Count == 1
                && ranks[0].Sizes.Count == 1)
            {
                SyntaxNode sizeSyntax = ranks[0].Sizes[0];
                IOperation? countOp = alloc.Descendants().FirstOrDefault(child => child.Syntax == sizeSyntax)
                    ?? (alloc.ChildOperations.Count == 1 ? alloc.ChildOperations.First() : null);
                if (countOp is not null)
                {
                    return NotNullOf(alloc.Type).WithLength(Evaluate(state, countOp).Range.Meet(LengthRange));
                }
            }

            if (alloc.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.ImplicitStackAllocArrayCreationExpressionSyntax { Initializer.Expressions: var exprs })
            {
                return NotNullOf(alloc.Type).WithLength(Interval.Point(exprs.Count));
            }

            return NotNullOf(alloc.Type);
        }

        private static ValueFact NotNullOf(ITypeSymbol? type) => FactTypes.TopOfExpression(type).WithNullness(NullState.NotNull);

        /// <summary>The fact of a constant of the given type. The value comes from IOperation.ConstantValue, an untyped object, and this is where it is read.</summary>
        [GuardBoundary]
        internal static ValueFact FromConstant(ITypeSymbol? type, object? value)
        {
            ValueFact typed = FactTypes.TopOfExpression(type);
            switch (value)
            {
                case null:
                    return typed.WithNullness(NullState.Null);
                case string text:
                    return typed.WithNullness(NullState.NotNull).WithLength(Interval.Point(text.Length));
                case bool flag:
                    return Integer(typed, flag ? 1 : 0);
                case char character:
                    return Integer(typed, character);
                case float or double:
                    var number = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
                    return typed.WithNullness(NullState.NotNull).WithFloats(FloatClass.Of(number)).WithFloatRange(FloatInterval.Point(number));
                case sbyte or byte or short or ushort or int or uint or long:
                    return Integer(typed, System.Convert.ToInt64(value, CultureInfo.InvariantCulture));
                case ulong big:
                    return big <= long.MaxValue ? Integer(typed, (long)big) : typed.WithNullness(NullState.NotNull).WithRange(Interval.AtLeast(long.MaxValue));
                default:
                    return typed.WithNullness(NullState.NotNull);
            }
        }

        private static ValueFact Integer(ValueFact typed, long value) =>
            typed.WithNullness(NullState.NotNull).WithRange(Interval.Point(value)).WithSet(SmallSet.Of(value));

        private ValueFact EvaluateReference(FactState state, IOperation operation)
        {
            if (operation is IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true, Type: IArrayTypeSymbol } staticArrayField }
                && TryReadStaticArrayFieldLength(staticArrayField) is { } fixedLen)
            {
                return _context.AsRead(staticArrayField, NotNullOf(operation.Type).WithLength(Interval.Point(fixedLen)));
            }

            if (_context.TryGetKey(operation) is { } key)
            {
                return state.Get(key);
            }

            // A field of another instance: what every constructor leaves in a readonly one, or what one nothing sets started with.
            return operation is IFieldReferenceOperation { Field.IsConst: false } field
                ? FactTypes.TopOfExpression(operation.Type).Meet(_context.AsRead(field.Field, _context.SymbolFacts.FactOf(field.Field)))
                : FactTypes.TopOfExpression(operation.Type);
        }

        private int? TryReadStaticArrayFieldLength(IFieldSymbol field)
        {
            if (_context.Compilation is not { } compilation)
            {
                return null;
            }

            foreach (SyntaxReference syntaxRef in field.DeclarationsIn(compilation))
            {
                if (compilation.ContainsSyntaxTree(syntaxRef.SyntaxTree)
                    && syntaxRef.GetSyntax() is Microsoft.CodeAnalysis.CSharp.Syntax.VariableDeclaratorSyntax { Initializer.Value: { } initSyntax })
                {
                    IOperation? initOp = Guards.ValidityTests.StripConversions(Analysis.CompilationModels.Of(compilation, syntaxRef.SyntaxTree).GetOperation(initSyntax));
                    if (initOp is IArrayCreationOperation { Initializer: { } arrInit } && arrInit.ElementValues.Length > 0)
                    {
                        return arrInit.ElementValues.Length;
                    }

                    if (initOp is ICollectionExpressionOperation col && col.Elements.All(static e => e is not ISpreadOperation))
                    {
                        return col.Elements.Length;
                    }
                }
            }

            return null;
        }

        private ValueFact ValueOfTarget(FactState state, IOperation target, ITypeSymbol? type) =>
            _context.TryGetKey(target) is { } key ? state.Get(key) : FactTypes.TopOfExpression(type);

        private static bool TryStepConversion(
            IConversionOperation conversion,
            ref IOperation current,
            ref System.Collections.Generic.List<EvalFrame>? frames,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ValueFact? value)
        {
            ITypeSymbol? to = conversion.Type;
            ITypeSymbol? from = conversion.Operand.Type;
            if (to is null || from is null || conversion.IsTryCast)
            {
                value = FactTypes.TopOfExpression(to);
                return true;
            }

            if (IsImplicitSpanConversion(conversion))
            {
                PushFrame(ref frames, EvalFrameKind.SpanConversion, conversion);
                current = conversion.Operand;
                value = null;
                return false;
            }

            if (conversion.Conversion.IsUserDefined || conversion.OperatorMethod is not null)
            {
                value = FactTypes.TopOfExpression(to);
                return true;
            }

            PushFrame(ref frames, EvalFrameKind.Conversion, conversion);
            current = conversion.Operand;
            value = null;
            return false;
        }

        private static ValueFact FinishConversion(IConversionOperation conversion, ValueFact source)
        {
            if (conversion.Type is not { } to || conversion.Operand.Type is not { } from)
            {
                return FactTypes.TopOfExpression(conversion.Type);
            }

            ValueFact converted = FactTypes.FamilyOf(from) != FactFamily.Other && FactTypes.FamilyOf(to) != FactFamily.Other
                ? FactArithmetic.Convert(source, from, to, conversion.IsChecked)
                : FactTypes.TopOfExpression(to).WithLength(source.Length);
            return converted.WithNullness(ConvertedNullness(source, from, to, conversion.Conversion));
        }

        internal static bool IsImplicitSpanConversion(IConversionOperation conversion) =>
            !conversion.IsTryCast
            && conversion.OperatorMethod is { Name: "op_Implicit", ContainingType: { } owner }
            && WellKnown.IsLibraryType(owner, "System.Span`1", "System.ReadOnlySpan`1")
            // A reference-type array converted to a span of another element type (a covariant array) can throw ArrayTypeMismatchException.
            && !(conversion.Operand.Type is IArrayTypeSymbol { ElementType.IsReferenceType: true } sourceArray
                && conversion.Type is INamedTypeSymbol { TypeArguments.IsEmpty: false } spanType
                && !SymbolEqualityComparer.Default.Equals(sourceArray.ElementType, spanType.TypeArguments[0]));

        private static NullState ConvertedNullness(ValueFact source, ITypeSymbol from, ITypeSymbol to, CommonConversion conversion)
        {
            if (FactTypes.IsNullableValue(to))
            {
                if (FactTypes.IsNullableValue(from))
                {
                    return source.Nullness;
                }

                // A value wraps to one that has it. Unboxing a null reference gives a Nullable<T> without a value, and anything else is
                // there or throws. Of a dynamic value, or a type parameter that may be either, nothing is known.
                if (from.IsValueType)
                {
                    return NullState.NotNull;
                }

                return from.IsReferenceType && from.TypeKind != TypeKind.Dynamic ? source.Nullness : NullState.Either;
            }

            if (to.IsValueType)
            {
                return NullState.NotNull;
            }

            // Between reference types the reference itself is passed on, as around a target-typed new or a collection expression, which are
            // neither identity nor reference conversions. From dynamic a user's operator can run.
            if (conversion.IsIdentity || conversion.IsReference
                || (from.IsReferenceType && to.IsReferenceType && from.TypeKind != TypeKind.Dynamic))
            {
                return source.Nullness;
            }

            return from.IsValueType && !FactTypes.IsNullableValue(from) ? NullState.NotNull : NullState.Either;
        }

        private bool TryStepBinary(
            FactState state,
            IBinaryOperation binary,
            ref IOperation current,
            ref System.Collections.Generic.List<EvalFrame>? frames,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ValueFact? value)
        {
            if (binary.Type?.SpecialType == SpecialType.System_Boolean && IsLogical(binary.OperatorKind))
            {
                value = EvaluateBool(state, binary);
                return true;
            }

            if (binary.OperatorMethod is { } method && !FactCalls.IsOperationTable(method))
            {
                value = FactTypes.TopOfExpression(binary.Type);
                return true;
            }

            if (binary.OperatorKind == BinaryOperatorKind.Add && binary.Type?.SpecialType == SpecialType.System_String)
            {
                value = NotNullOf(binary.Type);
                return true;
            }

            PushFrame(ref frames, EvalFrameKind.BinaryPendingRight, binary);
            current = binary.LeftOperand;
            value = null;
            return false;
        }

        private ValueFact FinishBinary(FactState state, IBinaryOperation binary, ValueFact left, ValueFact right)
        {
            ValueFact result = FactArithmetic.Binary(binary.OperatorKind, left, right, binary.Type, binary.IsChecked);
            if (binary.OperatorKind == BinaryOperatorKind.Divide && IsIntegerByItself(state, binary))
            {
                return FromConstant(binary.Type, 1.0);
            }

            if (binary.OperatorKind == BinaryOperatorKind.Subtract && HalfRelation.DifferenceFloor(_context, this, state, binary) is { } floor)
            {
                return result.WithRange(result.Range.Meet(floor));
            }

            return binary.OperatorKind == BinaryOperatorKind.Add && HalfRelation.SumRange(_context, this, state, binary) is { } sumRange
                ? result.WithRange(result.Range.Meet(sumRange))
                : result;
        }

        // A float division of an integer converted to float by the same integer converted the same way, when the integer is not zero:
        // both sides round to one finite nonzero value, so the quotient is exactly 1.
        private bool IsIntegerByItself(FactState state, IBinaryOperation binary)
        {
            if (binary.Type?.SpecialType is not (SpecialType.System_Single or SpecialType.System_Double)
                || IntegerBehind(state, binary.LeftOperand, binary.Type) is not { } dividend
                || IntegerBehind(state, binary.RightOperand, binary.Type) is not { } divisor
                || IntegerKey(dividend) is not { } x
                || IntegerKey(divisor) is not { } y
                || !(x.Equals(y) || (state.HoldsDifferenceAtMost(x, y, 0) && state.HoldsDifferenceAtMost(y, x, 0))))
            {
                return false;
            }

            Interval range = Evaluate(state, divisor).Range;
            return !range.IsEmpty && (range.Lo > 0 || range.Hi < 0);
        }

        /// <summary>
        /// The key a relation between integers is held under: the value's own, or, for the count of a parameter's collection (which
        /// has none of its own), the member of that parameter. Only a relation recorded where the parameter is never written uses the latter.
        /// </summary>
        private TrackedValue? IntegerKey(IOperation value) =>
            _context.TryGetKey(value)
            ?? (value is IPropertyReferenceOperation { Instance: IParameterReferenceOperation owner, Property: var property } && _context.TryGetKey(owner) is { } ownerKey
                ? TrackedValue.ForMember(ownerKey, property)
                : null);

        // The int a float operand is converted from, seen through `+ 0` and `- 0`; null when it is not such a conversion.
        private IOperation? IntegerBehind(FactState state, IOperation operand, ITypeSymbol floating)
        {
            while (operand is IParenthesizedOperation parenthesized)
            {
                operand = parenthesized.Operand;
            }

            if (operand is not IConversionOperation { OperatorMethod: null, Operand: { Type.SpecialType: SpecialType.System_Int32 } value } conversion
                || !SymbolEqualityComparer.Default.Equals(conversion.Type, floating))
            {
                return null;
            }

            while (true)
            {
                switch (value)
                {
                    case IParenthesizedOperation inner:
                        value = inner.Operand;
                        break;
                    case IBinaryOperation { OperatorMethod: null, OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum when IsZeroIn(state, sum.RightOperand):
                        value = sum.LeftOperand;
                        break;
                    case IBinaryOperation { OperatorMethod: null, OperatorKind: BinaryOperatorKind.Add } sum when IsZeroIn(state, sum.LeftOperand):
                        value = sum.RightOperand;
                        break;
                    default:
                        return value;
                }
            }
        }

        private bool IsZeroIn(FactState state, IOperation value)
        {
            Interval range = Evaluate(state, value).Range;
            return range.IsPoint && range.Lo == 0;
        }

        private static bool IsLogical(BinaryOperatorKind kind) =>
            FactRelations.IsComparison(kind)
            || kind is BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.And or BinaryOperatorKind.Or;

        private bool TryStepUnary(
            FactState state,
            IUnaryOperation unary,
            ref IOperation current,
            ref System.Collections.Generic.List<EvalFrame>? frames,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out ValueFact? value)
        {
            if (unary.OperatorMethod is { } method && !FactCalls.IsOperationTable(method))
            {
                value = FactTypes.TopOfExpression(unary.Type);
                return true;
            }

            switch (unary.OperatorKind)
            {
                case UnaryOperatorKind.Not when unary.Type?.SpecialType == SpecialType.System_Boolean:
                    value = EvaluateBool(state, unary);
                    return true;
                case UnaryOperatorKind.Minus:
                    PushFrame(ref frames, EvalFrameKind.UnaryMinus, unary);
                    current = unary.Operand;
                    value = null;
                    return false;
                case UnaryOperatorKind.Plus:
                    current = unary.Operand;
                    value = null;
                    return false;
                default:
                    value = FactTypes.TopOfExpression(unary.Type);
                    return true;
            }
        }

        private ValueFact EvaluateInvocation(FactState state, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (method.ReturnsVoid)
            {
                return FactTypes.TopOfExpression(invocation.Type);
            }

            if (KeyUnionModel.MinimumLength(invocation, _context.Root, _context.SymbolFacts, _context.Compilation) is { } minimumLength)
            {
                return NotNullOf(invocation.Type).WithLength(Interval.AtLeast(minimumLength));
            }

            if (KeyUnionModel.CountPreservingSource(invocation, _context.Root, _context.Compilation) is { } preservedSource)
            {
                Interval sourceLength = Evaluate(state, preservedSource).Length;
                if (sourceLength.Lo.HasValue || sourceLength.Hi.HasValue)
                {
                    return NotNullOf(invocation.Type).WithLength(sourceLength);
                }
            }

            if (invocation.Type?.SpecialType == SpecialType.System_Boolean)
            {
                return EvaluateBool(state, invocation);
            }

            if (FactCalls.IsMathType(method.ContainingType))
            {
                return EvaluateMath(state, invocation);
            }

            if (FactCalls.Log2Width(invocation) is { } log2Width)
            {
                // System.Numerics.BitOperations.Log2: the index of the highest set bit, 0 for 0 (documented), so 0 to width - 1.
                return FactTypes.TopOfExpression(invocation.Type).WithRange(Interval.Range(0, log2Width - 1));
            }

            if (TryEvaluateSdkSpecialInvocation(state, invocation) is { } sdkResult)
            {
                return sdkResult;
            }

            ValueFact result = WithLengthRead(invocation, FactTypes.TopOfExpression(invocation.Type).Meet(_context.SymbolFacts.FactOf(method)));
            if (invocation.Instance is IInstanceReferenceOperation
                && _context.CompilationFacts is { } compFacts
                && compFacts.InstanceFieldBasedReturnFact(method, state) is { } instReturned)
            {
                result = result.Meet(instReturned);
            }
            else if (TryEvaluatePrivateStaticCallWithNarrowedArgs(state, invocation) is { } staticReturned)
            {
                result = result.Meet(staticReturned);
            }

            return FactTypes.FamilyOf(invocation.Type) == FactFamily.Float && PropagatesNonFiniteArgument(state, invocation)
                ? result.WithFloats(result.Floats.Intersect(FloatClass.NonFinite))
                : result;
        }

        // With the length read from the body of the method called (see ReadCallResult), when there is one.
        private ValueFact WithLengthRead(IInvocationOperation invocation, ValueFact result) =>
            _callLengths.TryGetValue(invocation, out Interval length) ? result.Meet(NotNullOf(invocation.Type).WithLength(length)) : result;

        private ValueFact? TryEvaluatePrivateStaticCallWithNarrowedArgs(FactState state, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (invocation.Instance is not null
                || method.DeclaredAccessibility != Accessibility.Private
                || method.ReturnsVoid
                // An array's and a string's length is what the call made: nothing changes it afterwards.
                || !(method.ReturnType.IsValueType || method.ReturnType is IArrayTypeSymbol or { SpecialType: SpecialType.System_String })
                || invocation.Arguments.IsEmpty
                || _context.CompilationFacts is not { } compFacts
                || (!compFacts.HasContractAttributes && WellKnown.IsAlwaysSaturatedStruct(method.ReturnType)))
            {
                return null;
            }

            IMethodSymbol def = method.OriginalDefinition;
            ImmutableArray<ValueFact>.Builder? args = null;
            foreach (IArgumentOperation arg in invocation.Arguments)
            {
                if (arg.Parameter is { RefKind: RefKind.None } param && param.Ordinal < def.Parameters.Length)
                {
                    ValueFact evaluated = Evaluate(state, arg.Value);
                    if (!evaluated.SameAs(FactTypes.TopOf(param.Type)))
                    {
                        args ??= CreateDefaultArgsBuilder(def.Parameters);
                        args[param.Ordinal] = evaluated;
                    }
                }
            }

            return args is null ? null : compFacts.EvaluateCallWithArguments(def, args.MoveToImmutable(), compFacts);
        }

        private static ImmutableArray<ValueFact>.Builder CreateDefaultArgsBuilder(ImmutableArray<IParameterSymbol> parameters)
        {
            ImmutableArray<ValueFact>.Builder builder = ImmutableArray.CreateBuilder<ValueFact>(parameters.Length);
            for (int i = 0; i < parameters.Length; i++)
            {
                builder.Add(FactTypes.TopOf(parameters[i].Type));
            }

            return builder;
        }

        private ValueFact? TryEvaluateSdkSpecialInvocation(FactState state, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            INamedTypeSymbol? owner = method.ContainingType;
            if (owner is null)
            {
                return null;
            }

            if (WellKnown.IsLibraryType(owner, "System.MemoryExtensions")
                && FactCalls.NameIs(method.Name, "AsSpan")
                && invocation.Arguments.Length == 1)
            {
                return NotNullOf(invocation.Type).WithLength(Evaluate(state, invocation.Arguments[0].Value).Length);
            }

            if (!WellKnown.IsLibraryType(owner, "System.BitConverter") || invocation.Arguments.Length != 1)
            {
                return null;
            }

            ValueFact argFact = Evaluate(state, invocation.Arguments[0].Value);
            if (FactCalls.NameIs(method.Name, "SingleToInt32Bits") && argFact.Floats == FloatClass.Zero)
            {
                return FactTypes.TopOfExpression(invocation.Type)
                    .WithRange(Interval.Range(int.MinValue, 0))
                    .WithSet(SmallSet.Of(0).Join(SmallSet.Of(int.MinValue)));
            }

            if (FactCalls.NameIs(method.Name, "Int32BitsToSingle") && argFact.Range.IsPoint && argFact.Range.Lo is { } bits)
            {
                float converted = BitConverter.ToSingle(BitConverter.GetBytes(unchecked((int)bits)), 0);
                return FromConstant(invocation.Type, converted);
            }

            return null;
        }

        // A call of a method whose parameter is marked PropagatesNonFinite, with a value for it that cannot be finite.
        private bool PropagatesNonFiniteArgument(FactState state, IInvocationOperation invocation)
        {
            foreach (IArgumentOperation argument in invocation.Arguments)
            {
                if (argument.Parameter is { } parameter
                    && _context.SymbolFacts.PropagatesNonFinite(parameter)
                    && Evaluate(state, argument.Value).Floats.Intersect(FloatClass.Finite).IsEmpty)
                {
                    return true;
                }
            }

            return false;
        }

        private ValueFact EvaluateMath(FactState state, IInvocationOperation invocation)
        {
            ValueFact typed = FactTypes.TopOfExpression(invocation.Type);
            switch (FactTypes.FamilyOf(invocation.TargetMethod.ReturnType))
            {
                case FactFamily.Float:
                    return EvaluateFloatMath(state, invocation, typed);
                case FactFamily.Integer:
                    return typed.WithRange(IntegerMath(state, invocation));
                case FactFamily.Other:
                    return typed;
                default:
                    throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here.");
            }
        }

        private ValueFact EvaluateFloatMath(FactState state, IInvocationOperation invocation, ValueFact typed)
        {
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            string name = invocation.TargetMethod.Name;
            bool single = FactTypes.IsSingle(invocation.Type);
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET unary System.Math / System.MathF signatures (`Abs`, `Sqrt`, `Log`, `Floor`, `Round`, `Sin`, `Cos`, `Exp`, `Atan`, `Tanh`), which take one argument.
            if (arguments is [var onlyArgument])
            {
                ValueFact a = Evaluate(state, onlyArgument.Value);
                FloatInterval range = FactTypes.FamilyOf(onlyArgument.Value.Type) == FactFamily.Float
                    ? FloatUnaryRange(name, a.FloatRange, single)
                    : FloatInterval.Top;
                return typed.WithFloats(FloatUnaryClass(name, a.Floats)).WithFloatRange(range);
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET binary System.Math / System.MathF signatures (`Pow(x, y)`, `Min(a, b)`, `Max(a, b)`), which take two arguments.
            if (arguments is [var firstArgument, var secondArgument])
            {
                ValueFact a = Evaluate(state, firstArgument.Value);
                ValueFact b = Evaluate(state, secondArgument.Value);
                FloatInterval range = FactTypes.FamilyOf(firstArgument.Value.Type) == FactFamily.Float
                    && FactTypes.FamilyOf(secondArgument.Value.Type) == FactFamily.Float
                        ? FloatBinaryRange(name, a.FloatRange, b.FloatRange)
                        : FloatInterval.Top;
                return typed.WithFloats(FloatBinaryClass(name, a.Floats, b.Floats)).WithFloatRange(range);
            }

            return typed.WithFloats(FloatClass.All).WithFloatRange(FloatInterval.Top);
        }

        private static FloatInterval FloatUnaryRange(string name, FloatInterval a, bool single) =>
            name switch
            {
                "Abs" => FloatInterval.Abs(a),
                "Ceiling" => FloatInterval.Ceiling(a),
                "Sqrt" => FloatInterval.Sqrt(a, single),
                _ => FloatInterval.Top,
            };

        private static FloatInterval FloatBinaryRange(string name, FloatInterval a, FloatInterval b) =>
            name switch
            {
                "Min" => FloatInterval.Min(a, b),
                "Max" => FloatInterval.Max(a, b),
                _ => FloatInterval.Top,
            };

        private static FloatClass FloatUnaryClass(string name, FloatClass a) =>
            name switch
            {
                "Abs" => FloatOps.Abs(a),
                "Ceiling" => FloatOps.Ceiling(a),
                "Sqrt" => FloatOps.Sqrt(a),
                "Log" => FloatOps.Log(a),
                "Floor" => FloatOps.Floor(a),
                "Round" => FloatOps.Round(a),
                "Sin" => FloatOps.Sin(a),
                "Cos" => FloatOps.Cos(a),
                "Exp" => FloatOps.Exp(a),
                "Atan" => FloatOps.Atan(a),
                "Tanh" => FloatOps.Tanh(a),
                _ => FloatClass.All,
            };

        private static FloatClass FloatBinaryClass(string name, FloatClass a, FloatClass b) =>
            name switch
            {
                "Pow" => FloatOps.Pow(a, b),
                "Min" => FloatOps.Min(a, b),
                "Max" => FloatOps.Max(a, b),
                _ => FloatClass.All,
            };

        private Interval IntegerMath(FactState state, IInvocationOperation invocation)
        {
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            string name = invocation.TargetMethod.Name;
            ITypeSymbol returnType = invocation.TargetMethod.ReturnType;
            FactTypes.TryGetRange(returnType, out Interval typeRange);
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET signature of `System.Math.Abs(x)`, which takes one argument.
            if (arguments is [var onlyArgument] && FactCalls.NameIs(name, "Abs"))
            {
                return FactArithmetic.AbsRange(Evaluate(state, onlyArgument.Value).Range).Meet(typeRange);
            }

            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signatures of `System.Math.Min(a, b)` and `Max(a, b)`, which take two arguments.
            if (arguments is [var firstArgument, var secondArgument] && name is "Min" or "Max")
            {
                Interval a = Evaluate(state, firstArgument.Value).Range;
                Interval b = Evaluate(state, secondArgument.Value).Range;
                return (FactCalls.NameIs(name, "Min") ? FactArithmetic.MinRange(a, b) : FactArithmetic.MaxRange(a, b)).Meet(typeRange);
            }

            return typeRange;
        }

        private ValueFact EvaluateProperty(FactState state, IPropertyReferenceOperation reference)
        {
            IPropertySymbol property = reference.Property;
            if (_context.TryGetKey(reference) is { } key)
            {
                ValueFact held = state.Get(key);
                return IsOperationTreeValue(reference) ? held.WithNullness(held.Nullness.Meet(NullState.NotNull)) : held;
            }

            ValueFact typed = FactTypes.TopOfExpression(property.Type);
            if (property.Type.SpecialType == SpecialType.System_Boolean
                && (WellKnown.IsNullableProperty(property, "HasValue") || WellKnown.IsEmptiness(property, _context.Compilation)))
            {
                return EvaluateBool(state, reference);
            }

            if (reference.Instance is not { } instance)
            {
                return typed;
            }

            // The length of a sequence of buffers is the sum of the lengths of its segments: never negative.
            if (FrameworkApi.Is(property, "System.Buffers.ReadOnlySequence<T>.Length"))
            {
                return typed.WithRange(Evaluate(state, instance).Length.Meet(typed.Range).Meet(Interval.AtLeast(0)));
            }

            if (property.Type.SpecialType == SpecialType.System_Int32
                && WellKnown.IsMeasure(property, instance.Type, _context.Compilation))
            {
                return typed.WithRange(Evaluate(state, instance).Length.Meet(LengthRange));
            }

            if (WellKnown.IsNullableProperty(property, "Value") && FactTypes.IsNullableValue(instance.Type))
            {
                return Evaluate(state, instance).WithNullness(NullState.NotNull);
            }

            if (IsOperationTreeValue(reference))
            {
                return typed.WithNullness(NullState.NotNull);
            }

            // A get-only or init-only auto-property of another instance: what every constructor leaves in it.
            return property.Parameters.IsEmpty ? typed.Meet(_context.AsRead(property, _context.SymbolFacts.FactOf(property))) : typed;
        }

        // Only Roslyn implements its operation tree ([InternalImplementationOnly]), so a get-only property that an IOperation interface
        // declares non-null is what Roslyn documents it to be. Not through `?.`, whose result is null with its receiver.
        private static bool IsOperationTreeValue(IPropertyReferenceOperation reference) =>
            reference.Property is { SetMethod: null, Type.IsReferenceType: true, NullableAnnotation: NullableAnnotation.NotAnnotated, ContainingType: { TypeKind: TypeKind.Interface } declaring }
            && reference.Property.OriginalDefinition.NullableAnnotation == NullableAnnotation.NotAnnotated
            && reference.Instance is not (null or IConditionalAccessInstanceOperation)
            && (IsOperationInterface(declaring) || declaring.AllInterfaces.Any(IsOperationInterface));

        private static bool IsOperationInterface(INamedTypeSymbol type) => WellKnown.IsLibraryType(type, "Microsoft.CodeAnalysis.IOperation");

        private ValueFact EvaluateArrayCreation(FactState state, IArrayCreationOperation creation)
        {
            ValueFact result = NotNullOf(creation.Type);
            if (creation.Type is not IArrayTypeSymbol { IsSZArray: true })
            {
                return result;
            }

            return result.WithLength(Evaluate(state, creation.DimensionSizes[0]).Range.Meet(LengthRange));
        }

        // The join of the values of the arms, each read in the state before the switch (a weaker state than the arm's own, so the answer is
        // never narrower than the truth); a switch no arm matches throws, so no other value comes out.
        private ValueFact EvaluateSwitchExpression(FactState state, ISwitchExpressionOperation switchExpression)
        {
            ValueFact? joined = null;
            foreach (ISwitchExpressionArmOperation arm in switchExpression.Arms)
            {
                ValueFact value = Evaluate(state, arm.Value);
                joined = joined is null ? value : joined.Join(value);
            }

            return joined ?? FactTypes.TopOfExpression(switchExpression.Type);
        }

        private ValueFact EvaluateConditional(FactState state, IConditionalOperation conditional)
        {
            if (conditional.WhenFalse is null)
            {
                return FactTypes.TopOfExpression(conditional.Type);
            }

            FactState whenTrue = Assumer.Assume(state, conditional.Condition, truth: true);
            FactState whenFalse = Assumer.Assume(state, conditional.Condition, truth: false);
            if (whenTrue.IsBottom)
            {
                return whenFalse.IsBottom ? FactTypes.TopOfExpression(conditional.Type) : Evaluate(whenFalse, conditional.WhenFalse);
            }

            ValueFact first = Evaluate(whenTrue, conditional.WhenTrue);
            return whenFalse.IsBottom ? first : first.Join(Evaluate(whenFalse, conditional.WhenFalse));
        }
    }
}
