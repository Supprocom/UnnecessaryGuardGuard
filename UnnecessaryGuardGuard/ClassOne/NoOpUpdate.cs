using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// An update that writes back what is there: <c>x += 0</c>, <c>x -= 0</c>, <c>x |= 0</c> and <c>x ^= 0</c> on an integer. The
    /// value is zero when the state says so, or when .NET's definitions make it so from values that are: a bit operation, a sum or a
    /// bit count of zeros, and a lane comparison whose mask of most significant bits is zero.
    /// </summary>
    internal static class NoOpUpdate
    {
        /// <summary>True when the operation's shape can be such an update, before any state is read.</summary>
        public static bool CanBe(ICompoundAssignmentOperation update) =>
            update is { OperatorMethod: null, OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr }
            && IsInteger(update.Target.Type);

        /// <summary>True for an operator of <c>Vector128&lt;T&gt;</c> that works lane by lane and throws for no value.</summary>
        public static bool IsLaneOperator(IBinaryOperation binary) =>
            binary is { OperatorMethod: { } method, OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr }
            && WellKnown.IsLibraryType(method.ContainingType, "System.Runtime.Intrinsics.Vector128`1");

        /// <summary>True when the update adds nothing in the state. The value is read from the body as written, not as lowered.</summary>
        public static bool Keeps(ICompoundAssignmentOperation update, IOperation root, MethodFacts facts, FactState state) =>
            CanBe(update)
            && root.DescendantsAndSelf().OfType<ICompoundAssignmentOperation>().FirstOrDefault(written => written.Syntax == update.Syntax) is { } original
            && new Reader(root, facts, state).IsZero(original.Value);

        private static bool IsInteger(ITypeSymbol? type) =>
            type?.SpecialType is SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
                or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64;

        private readonly record struct Reader(IOperation Root, MethodFacts Facts, FactState State)
        {
            // True when every bit of the value is zero. Only constants, locals written once and operations on those are followed.
            public bool IsZero(IOperation value)
            {
                switch (value)
                {
                    case { ConstantValue: { HasValue: true } constant }:
                        return ConstantReads.IntegerOfConstant(constant.Value) == 0;
                    case IParenthesizedOperation parenthesized:
                        return IsZero(parenthesized.Operand);
                    case IConversionOperation { OperatorMethod: null } conversion when IsInteger(conversion.Type) && IsInteger(conversion.Operand.Type):
                        return IsZero(conversion.Operand);
                    case IBinaryOperation binary when binary.OperatorMethod is null || IsLaneOperator(binary):
                        return IsZeroResult(binary);
                    case IConditionalOperation { WhenFalse: { } otherwise } choice:
                        return IsZero(choice.WhenTrue) && IsZero(otherwise);
                    case IInvocationOperation { Arguments: [var only] } call
                        when FrameworkApi.IsAny(call.TargetMethod, "System.Numerics.BitOperations.PopCount(uint)", "System.Numerics.BitOperations.PopCount(ulong)")
                            || (string.Equals(call.TargetMethod.Name, "Sum", System.StringComparison.Ordinal)
                                && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Runtime.Intrinsics.Vector128")
                                && IsIntegerVector(only.Value.Type)):
                        return IsZero(only.Value);
                    case ILocalReferenceOperation reference:
                        return IsZeroLocal(reference);
                    default:
                        return false;
                }
            }

            private bool IsZeroResult(IBinaryOperation binary) =>
                binary.OperatorKind switch
                {
                    BinaryOperatorKind.And or BinaryOperatorKind.Multiply => IsZero(binary.LeftOperand) || IsZero(binary.RightOperand),
                    BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr =>
                        IsZero(binary.LeftOperand) && IsZero(binary.RightOperand),
                    _ => false,
                };

            private bool IsZeroLocal(ILocalReferenceOperation reference)
            {
                if (IsKnownZero(reference))
                {
                    return true;
                }

                if (OnlyValueOf(reference.Local) is not { } initial)
                {
                    return false;
                }

                return IsLaneComparison(initial) ? HasZeroMask(reference.Local) : IsZero(initial);
            }

            private bool IsKnownZero(ILocalReferenceOperation reference)
            {
                if (!IsInteger(reference.Type))
                {
                    return false;
                }

                Interval range = Facts.Evaluate(State, reference).Range;
                return range.IsPoint && range.Lo == 0;
            }

            // The initializer of a local nothing writes again and nothing takes by reference, or null.
            private IOperation? OnlyValueOf(ILocalSymbol local)
            {
                IVariableDeclaratorOperation? declarator = null;
                foreach (IOperation node in Root.DescendantsAndSelf())
                {
                    if (node is IVariableDeclaratorOperation found && SymbolEqualityComparer.Default.Equals(found.Symbol, local))
                    {
                        declarator = found;
                    }
                    else if (Writes(node, local))
                    {
                        return null;
                    }
                }

                return local.IsRef ? null : declarator?.GetVariableInitializer()?.Value;
            }

            private static bool Writes(IOperation node, ILocalSymbol local)
            {
                IOperation? target = node switch
                {
                    IAssignmentOperation assignment => assignment.Target,
                    IIncrementOrDecrementOperation increment => increment.Target,
                    IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => CalleeEffects.Unwrap(argument.Value),
                    _ => null,
                };
                return target is ILocalReferenceOperation written && SymbolEqualityComparer.Default.Equals(written.Local, local);
            }

            // `Vector128.Equals` over integer lanes: each lane of the result is all ones or all zeros.
            private static bool IsLaneComparison(IOperation value) =>
                value is IInvocationOperation { Arguments: [var left, _] } call
                && string.Equals(call.TargetMethod.Name, "Equals", System.StringComparison.Ordinal)
                && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Runtime.Intrinsics.Vector128")
                && IsIntegerVector(left.Value.Type);

            private static bool IsIntegerVector(ITypeSymbol? type) =>
                type is INamedTypeSymbol { TypeArguments: [var lane] } vector
                && WellKnown.IsLibraryType(vector, "System.Runtime.Intrinsics.Vector128`1")
                && IsInteger(lane);

            // A local the state holds zero was made by a method that returns the masks of its arguments, this vector among them.
            private bool HasZeroMask(ILocalSymbol vector)
            {
                foreach (IVariableDeclaratorOperation declarator in Root.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>())
                {
                    if (declarator.GetVariableInitializer()?.Value is IInvocationOperation { Instance: null } call
                        && OnlyValueOf(declarator.Symbol) is not null
                        && Facts.Context.KeyOfLocal(declarator.Symbol) is { } mask
                        && State.Get(mask).Range is { IsPoint: true, Lo: 0 }
                        && call.Arguments.Any(argument => argument.Value is ILocalReferenceOperation passed
                            && SymbolEqualityComparer.Default.Equals(passed.Local, vector)
                            && argument.Parameter is { } parameter
                            && ReturnsTheMaskOf(call.TargetMethod, parameter)))
                    {
                        return true;
                    }
                }

                return false;
            }

            // The method's body is one return of an OR in which the parameter's mask of most significant bits keeps all its bits:
            // unshifted, or shifted left by no more than the bits its lanes leave free in a uint.
            private bool ReturnsTheMaskOf(IMethodSymbol method, IParameterSymbol parameter) =>
                Facts.Context.CompilationFacts?.BodyRootOf(method.OriginalDefinition) is { } body
                && body.DescendantsAndSelf().OfType<IReturnOperation>().ToArray() is [{ ReturnedValue: { } returned }]
                && !body.DescendantsAndSelf().Any(static node => node is IAssignmentOperation or IIncrementOrDecrementOperation)
                && KeepsMask(returned, parameter.Ordinal);

            private static bool KeepsMask(IOperation value, int ordinal) =>
                value switch
                {
                    IParenthesizedOperation parenthesized => KeepsMask(parenthesized.Operand, ordinal),
                    IBinaryOperation { OperatorMethod: null, OperatorKind: BinaryOperatorKind.Or } union =>
                        KeepsMask(union.LeftOperand, ordinal) || KeepsMask(union.RightOperand, ordinal),
                    IBinaryOperation { OperatorMethod: null, OperatorKind: BinaryOperatorKind.LeftShift } shift when shift.Type?.SpecialType == SpecialType.System_UInt32 =>
                        MaskBits(shift.LeftOperand, ordinal) is { } bits && ShiftOf(shift.RightOperand) is { } by && by >= 0 && bits + by <= sizeof(uint) * 8,
                    _ => MaskBits(value, ordinal) is not null,
                };

            // The number of lanes when the value is ExtractMostSignificantBits of the parameter, or null.
            private static int? MaskBits(IOperation value, int ordinal) =>
                value is IInvocationOperation { Arguments: [{ Value: IParameterReferenceOperation read }] } call
                && read.Parameter.Ordinal == ordinal
                && string.Equals(call.TargetMethod.Name, "ExtractMostSignificantBits", System.StringComparison.Ordinal)
                && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Runtime.Intrinsics.Vector128")
                    ? Lanes(read.Type)
                    : null;

            // A constant, or Vector128<T>.Count.
            private static long? ShiftOf(IOperation by)
            {
                if (by is { ConstantValue: { HasValue: true } constant })
                {
                    return ConstantReads.IntegerOfConstant(constant.Value);
                }

                return by is IPropertyReferenceOperation { Property: { ContainingType: { } vector, IsStatic: true } property }
                    && string.Equals(property.Name, "Count", System.StringComparison.Ordinal)
                    ? Lanes(vector)
                    : null;
            }

            private static int? Lanes(ITypeSymbol? type) =>
                type is INamedTypeSymbol { TypeArguments: [var lane] } vector && WellKnown.IsLibraryType(vector, "System.Runtime.Intrinsics.Vector128`1")
                    ? lane.SpecialType switch
                    {
                        SpecialType.System_SByte or SpecialType.System_Byte => sizeof(long) + sizeof(long),
                        SpecialType.System_Int16 or SpecialType.System_UInt16 => sizeof(long),
                        SpecialType.System_Int32 or SpecialType.System_UInt32 => sizeof(int),
                        SpecialType.System_Int64 or SpecialType.System_UInt64 => sizeof(short),
                        _ => null,
                    }
                    : null;
        }
    }
}
