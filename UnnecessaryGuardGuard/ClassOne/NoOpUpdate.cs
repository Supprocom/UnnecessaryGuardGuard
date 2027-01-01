using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Limits;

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

        /// <summary>
        /// True for an operator of <c>Vector128&lt;T&gt;</c> that works lane by lane and throws for no value: the lane type is a number,
        /// for over another one, or a type parameter that may be another one, the operator throws.
        /// </summary>
        public static bool IsLaneOperator(IBinaryOperation binary) =>
            binary is { OperatorMethod: { } method, OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr }
            && WellKnown.IsLibraryType(method.ContainingType, "System.Runtime.Intrinsics.Vector128`1")
            && method.ContainingType.TypeArguments.All(static lane => IsInteger(lane)
                || lane.SpecialType is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_IntPtr or SpecialType.System_UIntPtr);

        /// <summary>
        /// True for <c>BitOperations.PopCount</c> and for <c>Vector128.Sum</c> over integer lanes: each gives a number for every input,
        /// throws for none and changes nothing.
        /// </summary>
        // UGG override: UGG7001
        // Why: the 1 is the .NET signature: BitOperations.PopCount and Vector128.Sum each take one value.
        public static bool IsCountOrSum(IInvocationOperation call) =>
            call.Arguments is [var only]
            && (FrameworkApi.IsAny(call.TargetMethod, "System.Numerics.BitOperations.PopCount(uint)", "System.Numerics.BitOperations.PopCount(ulong)")
                || (string.Equals(call.TargetMethod.Name, "Sum", System.StringComparison.Ordinal)
                    && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Runtime.Intrinsics.Vector128")
                    && IsIntegerVector(only.Value.Type)));

        /// <summary>True when the update adds nothing in the state. The value is read from the body as written, not as lowered.</summary>
        public static bool Keeps(ICompoundAssignmentOperation update, IOperation root, MethodFacts facts, FactState state) =>
            CanBe(update)
            && root.DescendantsAndSelf().OfType<ICompoundAssignmentOperation>().FirstOrDefault(written => written.Syntax == update.Syntax) is { } original
            && new Reader(root, facts, state).IsZero(original.Value);

        private const int VectorBits = 128;

        private static bool IsInteger(ITypeSymbol? type) =>
            type?.SpecialType is SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
                or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64;

        // UGG override: UGG7001
        // Why: the 1 is the .NET declaration Vector128<T>: one type argument, the lane type.
        private static bool IsIntegerVector(ITypeSymbol? type) =>
            type is INamedTypeSymbol { TypeArguments: [var lane] } vector
            && WellKnown.IsLibraryType(vector, "System.Runtime.Intrinsics.Vector128`1")
            && IsInteger(lane);

        private sealed record Reader(IOperation Root, MethodFacts Facts, FactState State)
        {
            // True when every bit of the value is zero. Only constants, locals written once and operations on those are followed. A
            // local the update itself names holds what the state says now; a local met inside an initializer was read earlier, so it
            // counts only when it is written once.
            public bool IsZero(IOperation value, bool inInitializer = false)
            {
                if (!DeepStack.HasSufficientExecutionStack())
                {
                    return IsZeroOnFreshStack(value, inInitializer);
                }

                // UGG override: UGG7001
                // Why: the 1 is the .NET signature of the calls IsCountOrSum accepts: PopCount and Sum take one argument, whose zero is asked for.
                switch (value)
                {
                    case { ConstantValue: { HasValue: true } constant }:
                        return ConstantReads.IntegerOfConstant(constant.Value) == 0;
                    case IParenthesizedOperation parenthesized:
                        return IsZero(parenthesized.Operand, inInitializer);
                    case IConversionOperation { OperatorMethod: null } conversion when IsInteger(conversion.Type) && IsInteger(conversion.Operand.Type):
                        return IsZero(conversion.Operand, inInitializer);
                    case IBinaryOperation binary when binary.OperatorMethod is null || IsLaneOperator(binary):
                        return IsZeroResult(binary, inInitializer);
                    case IConditionalOperation { WhenFalse: { } otherwise } choice:
                        return IsZero(choice.WhenTrue, inInitializer) && IsZero(otherwise, inInitializer);
                    case IInvocationOperation { Arguments: [var only] } call when IsCountOrSum(call):
                        return IsZero(only.Value, inInitializer);
                    case ILocalReferenceOperation reference:
                        return IsZeroLocal(reference, inInitializer);
                    default:
                        return false;
                }
            }

            // Apart from IsZero, so the closure is only allocated when the stack is low.
            private bool IsZeroOnFreshStack(IOperation value, bool inInitializer) =>
                DeepStack.RunOnSufficientStack(() => IsZero(value, inInitializer));

            private bool IsZeroResult(IBinaryOperation binary, bool inInitializer) =>
                binary.OperatorKind switch
                {
                    BinaryOperatorKind.And or BinaryOperatorKind.Multiply =>
                        IsZero(binary.LeftOperand, inInitializer) || IsZero(binary.RightOperand, inInitializer),
                    BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr =>
                        IsZero(binary.LeftOperand, inInitializer) && IsZero(binary.RightOperand, inInitializer),
                    _ => false,
                };

            private bool IsZeroLocal(ILocalReferenceOperation reference, bool inInitializer)
            {
                IOperation? initial = OnlyValueOf(reference.Local);
                if ((!inInitializer || initial is not null) && IsKnownZero(reference))
                {
                    return true;
                }

                if (initial is null)
                {
                    return false;
                }

                return IsLaneComparison(initial) ? HasZeroMask(reference.Local) : IsZero(initial, inInitializer: true);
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

            // An assignment (a deconstruction writes every name in its target), an increment, a ref or out argument, or a reference
            // taken for a ref local, a ref return or a pointer.
            private static bool Writes(IOperation node, ISymbol symbol)
            {
                IOperation? target = node switch
                {
                    IAssignmentOperation assignment => assignment.Target,
                    IIncrementOrDecrementOperation increment => increment.Target,
                    IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => CalleeEffects.Unwrap(argument.Value),
                    ILocalReferenceOperation or IParameterReferenceOperation when FactAssumer.IsTakenByReference(node.Syntax) => node,
                    _ => null,
                };
                return target is not null
                    && target.DescendantsAndSelf().Any(written => SymbolEqualityComparer.Default.Equals(StatementSafety.SymbolOf(written), symbol));
            }

            // `Vector128.Equals` over integer lanes: each lane of the result is all ones or all zeros.

            // UGG override: UGG7001
            // Why: the 2 is the .NET signature: Vector128.Equals takes a left and a right vector.
            private static bool IsLaneComparison(IOperation value) =>
                value is IInvocationOperation { Arguments: [var left, _] } call
                && string.Equals(call.TargetMethod.Name, "Equals", System.StringComparison.Ordinal)
                && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Runtime.Intrinsics.Vector128")
                && IsIntegerVector(left.Value.Type);

            // A local the state holds zero was made by a method that returns the masks of its arguments, this vector among them.
            private bool HasZeroMask(ILocalSymbol vector)
            {
                if (OnlyValueOf(vector) is null)
                {
                    return false;
                }

                foreach (IVariableDeclaratorOperation declarator in Root.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>())
                {
                    if (declarator.GetVariableInitializer()?.Value is IInvocationOperation { Instance: null } call
                        && OnlyValueOf(declarator.Symbol) is not null
                        && IsInScopeOfTheVector(declarator, vector)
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

            // The mask's local is declared in the vector's own block or below, so it was made from the vector's present value.

            // UGG override: UGG7001
            // Why: the 1 is the language: a local is declared exactly once.
            private static bool IsInScopeOfTheVector(IVariableDeclaratorOperation mask, ILocalSymbol vector) =>
                vector.DeclaringSyntaxReferences is [var declared]
                && declared.GetSyntax().FirstAncestorOrSelf<BlockSyntax>() is { } block
                && block.Span.Contains(mask.Syntax.Span);

            // The method's body is one return of an OR in which the parameter's mask of most significant bits keeps all its bits:
            // unshifted, or shifted left by no more than the bits its lanes leave free in a uint.
            private bool ReturnsTheMaskOf(IMethodSymbol method, IParameterSymbol parameter) =>
                parameter.RefKind == RefKind.None
                && Facts.Context.CompilationFacts?.BodyRootOf(method.OriginalDefinition) is { } body
                && body.DescendantsAndSelf().OfType<IReturnOperation>().ToArray() is [{ ReturnedValue: { } returned }]
                && !body.DescendantsAndSelf().Any(node => Writes(node, method.OriginalDefinition.Parameters[parameter.Ordinal]))
                && KeepsMask(returned, parameter.Ordinal);

            private static bool KeepsMask(IOperation value, int ordinal) =>
                DeepStack.HasSufficientExecutionStack()
                    ? KeepsMaskHere(value, ordinal)
                    : KeepsMaskOnFreshStack(value, ordinal);

            private static bool KeepsMaskOnFreshStack(IOperation value, int ordinal) =>
                DeepStack.RunOnSufficientStack(() => KeepsMaskHere(value, ordinal));

            private static bool KeepsMaskHere(IOperation value, int ordinal) =>
                value switch
                {
                    IParenthesizedOperation parenthesized => KeepsMask(parenthesized.Operand, ordinal),
                    IBinaryOperation { OperatorMethod: null, OperatorKind: BinaryOperatorKind.Or } union =>
                        KeepsMask(union.LeftOperand, ordinal) || KeepsMask(union.RightOperand, ordinal),
                    IBinaryOperation { OperatorMethod: null, OperatorKind: BinaryOperatorKind.LeftShift } shift when shift.Type?.SpecialType == SpecialType.System_UInt32 =>
                        MaskBits(shift.LeftOperand, ordinal) is { } bits && ShiftOf(shift.RightOperand) is { } by && by >= 0
                        && bits + by <= LimitsCollector.IntegerBitWidth(shift.Type),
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

            // The lanes of a Vector128<T>: its bits divided by the bits of the lane type; null for another type or lane.

            // UGG override: UGG7001
            // Why: the 1 is the single type argument of Vector128<T>, from which the lane count follows.
            private static int? Lanes(ITypeSymbol? type) =>
                type is INamedTypeSymbol { TypeArguments: [var lane] } vector
                && WellKnown.IsLibraryType(vector, "System.Runtime.Intrinsics.Vector128`1")
                && LimitsCollector.IntegerBitWidth(lane) is var bits and > 0
                    ? VectorBits / bits
                    : null;
        }
    }
}
