using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Decides whether a condition part is a validity test (spec 2.1).</summary>
    internal static class ValidityTests
    {
        private static readonly HashSet<string> FloatClassMethods = new(StringComparer.Ordinal)
        {
            "IsFinite",
            "IsNaN",
            "IsInfinity",
            "IsPositiveInfinity",
            "IsNegativeInfinity",
            "IsNormal",
            "IsSubnormal",
        };

        private static readonly string[] NumericTypeNames =
        {
            "System.Half",
            "System.Int128",
            "System.UInt128",
            "System.Numerics.BigInteger",
            "System.Numerics.Complex",
        };

        /// <summary>True when any part of the condition (through <c>&amp;&amp;</c>, <c>||</c>, <c>!</c> and parentheses) is a validity test.</summary>
        public static bool HoldsValidityTest(IOperation? condition) => HoldsValidityTest(condition, null, negated: false);

        /// <summary>
        /// As <see cref="HoldsValidityTest(IOperation?)"/>, but a <c>Try*</c> call for which <paramref name="isMemoLookup"/>
        /// (the call, and whether it is read negated) answers true is a cache lookup, not a validity test (spec 2.1).
        /// </summary>
        public static bool HoldsValidityTest(IOperation? condition, Func<IInvocationOperation, bool, bool>? isMemoLookup) =>
            HoldsValidityTest(condition, isMemoLookup, negated: false);

        private static bool HoldsValidityTest(IOperation? condition, Func<IInvocationOperation, bool, bool>? isMemoLookup, bool negated)
        {
            var operation = StripConversions(condition);
            switch (operation)
            {
                case null:
                    return false;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                    return HoldsValidityTest(negation.Operand, isMemoLookup, !negated);
                case IBinaryOperation binary when IsLogical(binary):
                    var left = HoldsValidityTest(binary.LeftOperand, isMemoLookup, negated);
                    var right = HoldsValidityTest(binary.RightOperand, isMemoLookup, negated);
                    return left || right;
                case IInvocationOperation invocation when isMemoLookup is not null && IsTryCall(invocation) && isMemoLookup(invocation, negated):
                    return false;
                default:
                    return IsLeafValidityTest(operation);
            }
        }

        private static bool IsTryCall(IInvocationOperation invocation) =>
            IsTryPattern(invocation.TargetMethod);

        // The shape of a try-call, what it does and not what it is called: a method that answers bool and hands its result back through an out parameter.
        private static bool IsTryPattern(IMethodSymbol method) =>
            method.ReturnType.SpecialType == SpecialType.System_Boolean && method.Parameters.Any(static parameter => parameter.RefKind == RefKind.Out);

        /// <summary>True when the condition part itself (possibly negated or in parentheses) is a validity test.</summary>
        public static bool IsValidityTest(IOperation? part)
        {
            var operation = StripConversions(part);
            while (operation is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation)
            {
                operation = StripConversions(negation.Operand);
            }

            return operation is not null && IsLeafValidityTest(operation);
        }

        /// <summary>
        /// Which value of the condition is the failing side (spec 2.2): the side on which the tested value is null, of the wrong
        /// type, empty, not finite or refused by a <c>Try*</c> call. An order comparison, or a condition with no validity test,
        /// is <see cref="FailSide.Unknown"/>.
        /// </summary>
        public static FailSide FailingSide(IOperation? condition)
        {
            var operation = StripConversions(condition);
            return operation switch
            {
                IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation => Flip(FailingSide(negation.Operand)),
                IBinaryOperation binary when IsLogical(binary) => SideOfLogical(binary),
                IBinaryOperation binary => SideOfComparison(binary),
                IIsTypeOperation => FailSide.Unknown,
                IIsPatternOperation isPattern => SideOfPattern(isPattern.Pattern),
                IPropertyReferenceOperation property => SideOfProperty(property.Property),
                IInvocationOperation invocation => SideOfInvocation(invocation),
                IOperation => FailSide.Unknown,
                null => FailSide.Unknown,
            };
        }

        private static FailSide Flip(FailSide side) => side switch
        {
            FailSide.WhenTrue => FailSide.WhenFalse,
            FailSide.WhenFalse => FailSide.WhenTrue,
            _ => side,
        };

        // A && B fails on false when every conjunct is a validity test that does; A || B fails on true likewise. A part that is
        // no validity test (a flag, a call) can flip which side fails, so it leaves the answer unknown.
        private static FailSide SideOfLogical(IBinaryOperation binary)
        {
            var wanted = binary.OperatorKind is BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.And ? FailSide.WhenFalse : FailSide.WhenTrue;
            var sides = new[] { binary.LeftOperand, binary.RightOperand }
                .Select(part => HoldsValidityTest(part) ? FailingSide(part) : FailSide.Unknown)
                .ToList();
            return sides.All(side => side == wanted) ? wanted : FailSide.Unknown;
        }

        private static FailSide SideOfComparison(IBinaryOperation binary)
        {
            var left = StripConversions(binary.LeftOperand);
            var right = StripConversions(binary.RightOperand);
            var isEquality = binary.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals;
            var isNullTest = IsNullConstant(left) || IsNullConstant(right);
            var isEmptyTest = (IsLengthOrCount(left) && IsZero(right)) || (IsLengthOrCount(right) && IsZero(left));
            var side = binary.OperatorKind == BinaryOperatorKind.Equals ? FailSide.WhenTrue : FailSide.WhenFalse;
            return isEquality && (isNullTest || isEmptyTest) ? side : FailSide.Unknown;
        }

        // The value comes from IOperation.ConstantValue, an untyped object, and this is where it is read (by its text).
        [GuardBoundary]
        private static bool IsZero(IOperation? operation) =>
            operation is { ConstantValue.HasValue: true } && string.Equals(operation.ConstantValue.Value?.ToString(), "0", StringComparison.Ordinal);

        private static FailSide SideOfProperty(IPropertySymbol property) =>
            IsValidityProperty(property) ? (string.Equals(property.Name, "IsEmpty", StringComparison.Ordinal) ? FailSide.WhenTrue : FailSide.WhenFalse) : FailSide.Unknown;

        private static FailSide SideOfInvocation(IInvocationOperation invocation)
        {
            var name = invocation.TargetMethod.Name;
            var isTry = IsTryPattern(invocation.TargetMethod);
            var passesOnTrue = isTry || name is "IsFinite" or "IsNormal" or "IsDefined";
            return IsValidityInvocation(invocation) ? (passesOnTrue ? FailSide.WhenFalse : FailSide.WhenTrue) : FailSide.Unknown;
        }

        // The side on which the pattern matches: a null pattern matches the failing value, a type or non-null pattern the passing one.
        private static FailSide SideOfPattern(IPatternOperation pattern) => pattern switch
        {
            IConstantPatternOperation constant when IsNullConstant(constant.Value) => FailSide.WhenTrue,
            INegatedPatternOperation negated => IsBareTypeTest(negated.Pattern) ? FailSide.WhenTrue : Flip(SideOfPattern(negated.Pattern)),
            IDeclarationPatternOperation declaration => declaration.MatchesNull || declaration.DeclaredSymbol is null ? FailSide.Unknown : FailSide.WhenFalse,
            IRecursivePatternOperation recursive => IsBareTypeTest(recursive) ? FailSide.Unknown : FailSide.WhenFalse,
            ITypePatternOperation => FailSide.Unknown,
            IBinaryPatternOperation binary => SideOfBinaryPattern(binary),
            IPatternOperation => FailSide.Unknown,
        };

        // A type test that binds nothing (x is T, x is A or B, x is T { }) may test for a wanted kind or an unwanted one.
        private static bool IsBareTypeTest(IPatternOperation pattern) => pattern switch
        {
            ITypePatternOperation => true,
            IDeclarationPatternOperation declaration => !declaration.MatchesNull && declaration.DeclaredSymbol is null,
            IRecursivePatternOperation recursive => recursive.DeclaredSymbol is null && recursive.Syntax is Microsoft.CodeAnalysis.CSharp.Syntax.RecursivePatternSyntax { Type: not null },
            IBinaryPatternOperation binary => IsBareTypeTest(binary.LeftPattern) && IsBareTypeTest(binary.RightPattern),
            INegatedPatternOperation negated => IsBareTypeTest(negated.Pattern),
            IPatternOperation => false,
        };

        private static FailSide SideOfBinaryPattern(IBinaryPatternOperation binary)
        {
            var sides = new[] { binary.LeftPattern, binary.RightPattern }
                .Where(part => IsPatternValidityTest(part))
                .Select(part => SideOfPattern(part))
                .Distinct()
                .ToList();
            // UGG override: UGG7001
            // Why: the source of the 1 is unanimity: all distinct failing sides of a binary pattern agree only when their distinct set has one element (`FailSide` unanimous); two distinct sides conflict and yield `Unknown`.
            return sides is [var side] ? side : FailSide.Unknown;
        }

        /// <summary>The operation itself, or the outermost conversion around it: its parent is what uses the value.</summary>
        public static IOperation WithConversions(IOperation operation)
        {
            var outermost = operation;
            while (outermost.Parent is { } parent and (IConversionOperation or IParenthesizedOperation))
            {
                outermost = parent;
            }

            return outermost;
        }

        /// <summary>The operation without parentheses and conversions around it.</summary>
        public static IOperation? StripConversions(IOperation? operation)
        {
            var current = operation;
            while (true)
            {
                switch (current)
                {
                    case IParenthesizedOperation parenthesized:
                        current = parenthesized.Operand;
                        break;
                    case IConversionOperation conversion:
                        current = conversion.Operand;
                        break;
                    default:
                        return current;
                }
            }
        }

        /// <summary>True for a constant <c>null</c> (a <c>null</c> literal or <c>default</c> of a reference type).</summary>
        public static bool IsNullConstant(IOperation? operation)
        {
            var stripped = StripConversions(operation);
            return stripped is not null && ConstantReads.IsNull(stripped);
        }

        /// <summary>True for a numeric type: the built-in numbers, Half, Int128, BigInteger, and generic number types.</summary>
        public static bool IsNumeric(ITypeSymbol? type)
        {
            var current = type;
            if (current is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable && nullable.TypeArguments.Length == 1)
            {
                current = nullable.TypeArguments[0];
            }

            if (current is null)
            {
                return false;
            }

            switch (current.SpecialType)
            {
                case SpecialType.System_SByte:
                case SpecialType.System_Byte:
                case SpecialType.System_Int16:
                case SpecialType.System_UInt16:
                case SpecialType.System_Int32:
                case SpecialType.System_UInt32:
                case SpecialType.System_Int64:
                case SpecialType.System_UInt64:
                case SpecialType.System_Single:
                case SpecialType.System_Double:
                case SpecialType.System_Decimal:
                case SpecialType.System_IntPtr:
                case SpecialType.System_UIntPtr:
                    return true;
                default:
                    break;
            }

            if (current is ITypeParameterSymbol parameter)
            {
                return parameter.ConstraintTypes.Any(constraint => IsNumberInterface(constraint) || constraint.AllInterfaces.Any(IsNumberInterface));
            }

            return UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(current, NumericTypeNames);
        }

        /// <summary>True for the generic-math interfaces (INumber, INumberBase, IFloatingPoint and the like).</summary>
        public static bool IsNumberInterface(ITypeSymbol? type) =>
            type is INamedTypeSymbol { TypeKind: TypeKind.Interface } named
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(named, NumberInterfaces);

        // The generic-math interfaces of System.Numerics, each the type its own assembly resolves the metadata name to.
        private static readonly string[] NumberInterfaces =
        {
            "System.Numerics.INumber`1",
            "System.Numerics.INumberBase`1",
            "System.Numerics.IFloatingPoint`1",
            "System.Numerics.IFloatingPointIeee754`1",
            "System.Numerics.IFloatingPointConstants`1",
            "System.Numerics.IBinaryInteger`1",
            "System.Numerics.ISignedNumber`1",
            "System.Numerics.IUnsignedNumber`1",
        };

        private static bool IsLogical(IBinaryOperation binary) =>
            binary.OperatorKind is BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr
            || (binary.OperatorKind is BinaryOperatorKind.And or BinaryOperatorKind.Or && binary.Type?.SpecialType == SpecialType.System_Boolean);

        private static bool IsLeafValidityTest(IOperation operation)
        {
            switch (operation)
            {
                case IBinaryOperation binary:
                    return IsComparisonValidityTest(binary);
                case IIsTypeOperation:
                    return true;
                case IIsPatternOperation isPattern:
                    return IsPatternValidityTest(isPattern.Pattern);
                case IPropertyReferenceOperation property:
                    return IsValidityProperty(property.Property);
                case IInvocationOperation invocation:
                    return IsValidityInvocation(invocation);
                default:
                    return false;
            }
        }

        private static bool IsComparisonValidityTest(IBinaryOperation binary)
        {
            if (binary.OperatorKind is not (BinaryOperatorKind.Equals
                or BinaryOperatorKind.NotEquals
                or BinaryOperatorKind.LessThan
                or BinaryOperatorKind.LessThanOrEqual
                or BinaryOperatorKind.GreaterThan
                or BinaryOperatorKind.GreaterThanOrEqual))
            {
                return false;
            }

            var left = StripConversions(binary.LeftOperand);
            var right = StripConversions(binary.RightOperand);
            if (IsNullConstant(left) || IsNullConstant(right))
            {
                return true;
            }

            if (IsNumeric(TypeOf(left)) && IsNumeric(TypeOf(right)))
            {
                return true;
            }

            return IsLengthOrCount(left) || IsLengthOrCount(right);
        }

        private static ITypeSymbol? TypeOf(IOperation? operation) => operation?.Type;

        private static bool IsLengthOrCount(IOperation? operation) =>
            operation is IPropertyReferenceOperation property
            && (UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsMeasure(property.Property, property.Instance?.Type, UnnecessaryGuardGuard.Facts.Engine.WellKnown.CompilationOf(property))
                || (property.Property is { Name: "LongLength", ContainingType.SpecialType: SpecialType.System_Array }));

        private static bool IsPatternValidityTest(IPatternOperation pattern)
        {
            switch (pattern)
            {
                case IConstantPatternOperation constant:
                    return IsNullConstant(constant.Value) || IsNumeric(pattern.InputType);
                case IRelationalPatternOperation:
                    return IsNumeric(pattern.InputType);
                case ITypePatternOperation:
                case IRecursivePatternOperation:
                    return true;
                case IDeclarationPatternOperation declaration:
                    return !declaration.MatchesNull;
                case INegatedPatternOperation negated:
                    return IsPatternValidityTest(negated.Pattern);
                case IBinaryPatternOperation binary:
                    return IsPatternValidityTest(binary.LeftPattern) || IsPatternValidityTest(binary.RightPattern);
                default:
                    return false;
            }
        }

        private static bool IsValidityProperty(IPropertySymbol property) =>
            UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsEmptiness(property, null)
            || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsNullableProperty(property, "HasValue");

        /// <summary>
        /// True when the invocation is a stateless, side-effect-free BCL validity predicate (never a name-based <c>Try*</c> assumption).
        /// </summary>
        public static bool IsPureValidityInvocation(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            if (!method.IsStatic
                || method.Parameters.Any(static parameter => parameter.RefKind != RefKind.None)
                || method.ContainingType is not { } owner)
            {
                return false;
            }

            var name = method.Name;
            if (owner.SpecialType == SpecialType.System_String)
            {
                return string.Equals(name, "IsNullOrEmpty", StringComparison.Ordinal)
                    || string.Equals(name, "IsNullOrWhiteSpace", StringComparison.Ordinal);
            }

            if (string.Equals(name, "IsDefined", StringComparison.Ordinal) && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Enum"))
            {
                // The overload being matched is Enum.IsDefined<TEnum>(TEnum value): its one parameter has the method's own type parameter as its type.
                return method.IsGenericMethod && method.Parameters is [{ Type: ITypeParameterSymbol }];
            }

            if (FloatClassMethods.Contains(name))
            {
                return owner.SpecialType is SpecialType.System_Double or SpecialType.System_Single
                    || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Half");
            }

            return string.Equals(name, "ReferenceEquals", StringComparison.Ordinal) && owner.SpecialType == SpecialType.System_Object;
        }

        private static bool IsValidityInvocation(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            var name = method.Name;
            if (IsTryPattern(method))
            {
                return true;
            }

            if (method.ContainingType is not { } owner)
            {
                return false;
            }

            if (owner.SpecialType == SpecialType.System_String)
            {
                return string.Equals(name, "IsNullOrEmpty", StringComparison.Ordinal)
                    || string.Equals(name, "IsNullOrWhiteSpace", StringComparison.Ordinal);
            }

            if (string.Equals(name, "IsDefined", StringComparison.Ordinal))
            {
                return UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Enum");
            }

            if (FloatClassMethods.Contains(name))
            {
                return IsFloatClassOwner(owner);
            }

            if (string.Equals(name, "ReferenceEquals", StringComparison.Ordinal) && owner.SpecialType == SpecialType.System_Object)
            {
                return invocation.Arguments.Any(argument => IsNullConstant(argument.Value));
            }

            return false;
        }

        private static bool IsFloatClassOwner(INamedTypeSymbol owner) =>
            owner.SpecialType is SpecialType.System_Double or SpecialType.System_Single
            || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Half")
            || IsNumberInterface(owner);
    }
}
