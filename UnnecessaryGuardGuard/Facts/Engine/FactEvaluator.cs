using System;
using System.Collections.Immutable;
using System.Linq;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Computes what is known about the value of an expression in a given state.</summary>
    internal sealed class FactEvaluator
    {
        private static readonly Interval LengthRange = Interval.Range(0, int.MaxValue);

        private readonly FactContext _context;
        private FactAssumer? _assumer;

        /// <summary>Builds an evaluator for one method.</summary>
        public FactEvaluator(FactContext context) => _context = context;

        private FactAssumer Assumer => _assumer ?? throw new InvalidOperationException();

        /// <summary>The fact of an expression. Anything the engine does not model is Top of its type.</summary>
        public ValueFact Evaluate(FactState state, IOperation operation)
        {
            if (operation.ConstantValue.HasValue)
            {
                return FromConstant(operation.Type, operation.ConstantValue.Value);
            }

            return operation switch
            {
                ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation
                    or IArrayElementReferenceOperation or IFlowCaptureReferenceOperation => EvaluateReference(state, operation),
                IInstanceReferenceOperation => NotNullOf(operation.Type),
                IConversionOperation conversion => EvaluateConversion(state, conversion),
                IBinaryOperation binary => EvaluateBinary(state, binary),
                IUnaryOperation unary => EvaluateUnary(state, unary),
                IInvocationOperation invocation => EvaluateInvocation(state, invocation),
                IPropertyReferenceOperation property => EvaluateProperty(state, property),
                IObjectCreationOperation or IAnonymousObjectCreationOperation or IDelegateCreationOperation
                    or IInterpolatedStringOperation or ITypeOfOperation => NotNullOf(operation.Type),
                IArrayCreationOperation array => EvaluateArrayCreation(state, array),
                IConditionalOperation conditional => EvaluateConditional(state, conditional),
                ISimpleAssignmentOperation assignment => ValueOfTarget(state, assignment.Target, operation.Type),
                ICompoundAssignmentOperation compound => ValueOfTarget(state, compound.Target, operation.Type),
                IIncrementOrDecrementOperation { IsPostfix: false } increment => ValueOfTarget(state, increment.Target, operation.Type),
                IIsPatternOperation => EvaluateBool(state, operation),
                _ => FactTypes.TopOfExpression(operation.Type),
            };
        }

        /// <summary>The fact of a boolean expression: 1 when it cannot be false, 0 when it cannot be true.</summary>
        public ValueFact EvaluateBool(FactState state, IOperation operation)
        {
            bool canBeTrue = !Assumer.Assume(state, operation, truth: true).IsBottom;
            bool canBeFalse = !Assumer.Assume(state, operation, truth: false).IsBottom;
            ValueFact result = FactTypes.TopOfExpression(operation.Type);
            if (canBeTrue && !canBeFalse)
            {
                return result.WithRange(Interval.Point(1)).WithSet(SmallSet.Of(1));
            }

            return canBeFalse && !canBeTrue ? result.WithRange(Interval.Point(0)).WithSet(SmallSet.Of(0)) : result;
        }

        /// <summary>Connects the assumer, which evaluates the operands of comparisons.</summary>
        internal void Attach(FactAssumer assumer) => _assumer = assumer;

        private static ValueFact NotNullOf(ITypeSymbol? type) => FactTypes.TopOfExpression(type).WithNullness(NullState.NotNull);

        /// <summary>The fact of a constant of the given type.</summary>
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
                    return big <= long.MaxValue ? Integer(typed, (long)big) : typed.WithNullness(NullState.NotNull);
                default:
                    return typed.WithNullness(NullState.NotNull);
            }
        }

        private static ValueFact Integer(ValueFact typed, long value) =>
            typed.WithNullness(NullState.NotNull).WithRange(Interval.Point(value)).WithSet(SmallSet.Of(value));

        private ValueFact EvaluateReference(FactState state, IOperation operation)
        {
            if (_context.TryGetKey(operation) is { } key)
            {
                return state.Get(key);
            }

            // A readonly field of another instance: what every constructor leaves in it.
            return operation is IFieldReferenceOperation { Field.IsReadOnly: true } field
                ? FactTypes.TopOfExpression(operation.Type).Meet(_context.SymbolFacts.FactOf(field.Field))
                : FactTypes.TopOfExpression(operation.Type);
        }

        private ValueFact ValueOfTarget(FactState state, IOperation target, ITypeSymbol? type) =>
            _context.TryGetKey(target) is { } key ? state.Get(key) : FactTypes.TopOfExpression(type);

        private ValueFact EvaluateConversion(FactState state, IConversionOperation conversion)
        {
            ITypeSymbol? to = conversion.Type;
            ITypeSymbol? from = conversion.Operand.Type;
            if (to is null || from is null || conversion.IsTryCast || conversion.Conversion.IsUserDefined || conversion.OperatorMethod is not null)
            {
                return FactTypes.TopOfExpression(to);
            }

            ValueFact source = Evaluate(state, conversion.Operand);
            ValueFact converted = FactTypes.FamilyOf(from) != FactFamily.Other && FactTypes.FamilyOf(to) != FactFamily.Other
                ? FactArithmetic.Convert(source, from, to, conversion.IsChecked)
                : FactTypes.TopOfExpression(to).WithLength(source.Length);
            return converted.WithNullness(ConvertedNullness(source, from, to, conversion.Conversion));
        }

        private static NullState ConvertedNullness(ValueFact source, ITypeSymbol from, ITypeSymbol to, CommonConversion conversion)
        {
            if (FactTypes.IsNullableValue(to))
            {
                return FactTypes.IsNullableValue(from) ? source.Nullness : NullState.NotNull;
            }

            if (to.IsValueType)
            {
                return NullState.NotNull;
            }

            if (conversion.IsIdentity || conversion.IsReference)
            {
                return source.Nullness;
            }

            return from.IsValueType && !FactTypes.IsNullableValue(from) ? NullState.NotNull : NullState.Either;
        }

        private ValueFact EvaluateBinary(FactState state, IBinaryOperation binary)
        {
            if (binary.Type?.SpecialType == SpecialType.System_Boolean && IsLogical(binary.OperatorKind))
            {
                return EvaluateBool(state, binary);
            }

            if (binary.OperatorMethod is { } method && !FactCalls.IsOperationTable(method))
            {
                return FactTypes.TopOfExpression(binary.Type);
            }

            if (binary.OperatorKind == BinaryOperatorKind.Add && binary.Type?.SpecialType == SpecialType.System_String)
            {
                return NotNullOf(binary.Type);
            }

            ValueFact left = Evaluate(state, binary.LeftOperand);
            ValueFact right = Evaluate(state, binary.RightOperand);
            return FactArithmetic.Binary(binary.OperatorKind, left, right, binary.Type, binary.IsChecked);
        }

        private static bool IsLogical(BinaryOperatorKind kind) =>
            FactRelations.IsComparison(kind)
            || kind is BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.And or BinaryOperatorKind.Or;

        private ValueFact EvaluateUnary(FactState state, IUnaryOperation unary)
        {
            if (unary.OperatorMethod is { } method && !FactCalls.IsOperationTable(method))
            {
                return FactTypes.TopOfExpression(unary.Type);
            }

            switch (unary.OperatorKind)
            {
                case UnaryOperatorKind.Not when unary.Type?.SpecialType == SpecialType.System_Boolean:
                    return EvaluateBool(state, unary);
                case UnaryOperatorKind.Minus:
                    return FactArithmetic.Negate(Evaluate(state, unary.Operand), unary.Type, unary.IsChecked);
                case UnaryOperatorKind.Plus:
                    return Evaluate(state, unary.Operand);
                default:
                    return FactTypes.TopOfExpression(unary.Type);
            }
        }

        private ValueFact EvaluateInvocation(FactState state, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (invocation.Type?.SpecialType == SpecialType.System_Boolean)
            {
                return EvaluateBool(state, invocation);
            }

            if (FactCalls.IsMathType(method.ContainingType))
            {
                return EvaluateMath(state, invocation);
            }

            ValueFact result = FactTypes.TopOfExpression(invocation.Type).Meet(_context.SymbolFacts.FactOf(method));
            return FactTypes.FamilyOf(invocation.Type) == FactFamily.Float && PropagatesNonFiniteArgument(state, invocation)
                ? result.WithFloats(result.Floats.Intersect(FloatClass.NonFinite))
                : result;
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
                    return typed.WithFloats(FloatMath(state, invocation)).WithFloatRange(FloatRangeMath(state, invocation));
                case FactFamily.Integer:
                    return typed.WithRange(IntegerMath(state, invocation));
                case FactFamily.Other:
                    return typed;
                default:
                    throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here.");
            }
        }

        // The range of Abs, Min, Max and Sqrt; every other function gives the whole range of its classes.
        private FloatInterval FloatRangeMath(FactState state, IInvocationOperation invocation)
        {
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            string name = invocation.TargetMethod.Name;
            bool single = FactTypes.IsSingle(invocation.Type);
            if (arguments.Length == 1 && FactTypes.FamilyOf(arguments[0].Value.Type) == FactFamily.Float)
            {
                FloatInterval a = Evaluate(state, arguments[0].Value).FloatRange;
                return name switch
                {
                    "Abs" => FloatInterval.Abs(a),
                    "Sqrt" => FloatInterval.Sqrt(a, single),
                    _ => FloatInterval.Top,
                };
            }

            if (arguments.Length == 2 && arguments.All(argument => FactTypes.FamilyOf(argument.Value.Type) == FactFamily.Float))
            {
                FloatInterval a = Evaluate(state, arguments[0].Value).FloatRange;
                FloatInterval b = Evaluate(state, arguments[1].Value).FloatRange;
                return name switch
                {
                    "Min" => FloatInterval.Min(a, b),
                    "Max" => FloatInterval.Max(a, b),
                    _ => FloatInterval.Top,
                };
            }

            return FloatInterval.Top;
        }

        private FloatClass FloatMath(FactState state, IInvocationOperation invocation)
        {
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            string name = invocation.TargetMethod.Name;
            if (arguments.Length == 1)
            {
                FloatClass a = Evaluate(state, arguments[0].Value).Floats;
                return name switch
                {
                    "Abs" => FloatOps.Abs(a),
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
            }

            if (arguments.Length == 2)
            {
                FloatClass a = Evaluate(state, arguments[0].Value).Floats;
                FloatClass b = Evaluate(state, arguments[1].Value).Floats;
                return name switch
                {
                    "Pow" => FloatOps.Pow(a, b),
                    "Min" => FloatOps.Min(a, b),
                    "Max" => FloatOps.Max(a, b),
                    _ => FloatClass.All,
                };
            }

            return FloatClass.All;
        }

        private Interval IntegerMath(FactState state, IInvocationOperation invocation)
        {
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            string name = invocation.TargetMethod.Name;
            ITypeSymbol returnType = invocation.TargetMethod.ReturnType;
            FactTypes.TryGetRange(returnType, out Interval typeRange);
            if (arguments.Length == 1 && FactCalls.NameIs(name, "Abs"))
            {
                return FactArithmetic.AbsRange(Evaluate(state, arguments[0].Value).Range).Meet(typeRange);
            }

            if (arguments.Length == 2 && name is "Min" or "Max")
            {
                Interval a = Evaluate(state, arguments[0].Value).Range;
                Interval b = Evaluate(state, arguments[1].Value).Range;
                return (FactCalls.NameIs(name, "Min") ? FactArithmetic.MinRange(a, b) : FactArithmetic.MaxRange(a, b)).Meet(typeRange);
            }

            return typeRange;
        }

        private ValueFact EvaluateProperty(FactState state, IPropertyReferenceOperation reference)
        {
            IPropertySymbol property = reference.Property;
            if (_context.TryGetKey(reference) is { } key)
            {
                return state.Get(key);
            }

            ValueFact typed = FactTypes.TopOfExpression(property.Type);
            if (property.Type.SpecialType == SpecialType.System_Boolean && property.Name is "HasValue" or "IsEmpty")
            {
                return EvaluateBool(state, reference);
            }

            if (reference.Instance is not { } instance)
            {
                return typed;
            }

            if (property.Name is "Length" or "Count" && FactTypes.IsInSystemNamespace(property))
            {
                return typed.WithRange(Evaluate(state, instance).Length.Meet(LengthRange));
            }

            if (FactCalls.NameIs(property.Name, "Value") && FactTypes.IsNullableValue(instance.Type))
            {
                return Evaluate(state, instance).WithNullness(NullState.NotNull);
            }

            // A get-only or init-only auto-property of another instance: what every constructor leaves in it.
            return property.Parameters.IsEmpty ? typed.Meet(_context.SymbolFacts.FactOf(property)) : typed;
        }

        private ValueFact EvaluateArrayCreation(FactState state, IArrayCreationOperation creation)
        {
            ValueFact result = NotNullOf(creation.Type);
            if (creation.DimensionSizes.Length != 1)
            {
                return result;
            }

            return result.WithLength(Evaluate(state, creation.DimensionSizes[0]).Range.Meet(LengthRange));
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
