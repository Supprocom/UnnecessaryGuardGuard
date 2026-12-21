using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Semantic proofs that a narrowing site loses something (a Warning instead of an Info). Each function answers one
    /// question about one shape and nothing else, so it can be tested alone and reused by other proofs.
    /// </summary>
    internal static class ProvenLoss
    {
        /// <summary>
        /// A catch whose handler only leaves: an empty block, or a lone return of nothing or of a constant, continue or break.
        /// The exception, its type and its message reach nothing, so what it carried is lost. A handler that assigns,
        /// calls or stores anything is not proven here: it may be the code's own fallback for the failure.
        /// </summary>
        internal static bool HandlerOnlyLeaves(ICatchClauseOperation clause) => OnlyLeaves(clause.Handler);

        internal static bool OnlyLeaves(IOperation? branch)
        {
            switch (branch)
            {
                case null:
                    return false;
                case IBlockOperation block:
                    // UGG override: UGG7001
                    // Why: the source of the 1 is the meaning of "a block of one statement": a block that holds exactly one statement is a leaf when that statement is, and the list pattern of the same count is itself a count comparison, so the number is written as the count it is.
                    return block.Operations.Length == 0 || (block.Operations.Length == 1 && OnlyLeaves(block.Operations[0]));
                case IBranchOperation:
                    return true;
                case IReturnOperation returned:
                    return returned.ReturnedValue is null || returned.ReturnedValue.ConstantValue.HasValue || returned.ReturnedValue is IDefaultValueOperation;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Math.Min or Math.Max of a value read from a field or property (data from outside the expression) against a literal
        /// other than zero. The amount beyond the literal is gone, and the call leaves no record of it. A zero literal is
        /// a floor at zero, the sign split of a signed quantity, which keeps both halves; it is not proven here.
        /// </summary>
        internal static bool IsDataClampAgainstLiteral(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            if (!method.IsStatic
                || !IsSystemMathMinOrMax(method)
                || invocation.Arguments is not [var first, var second])
            {
                return false;
            }

            var firstValue = ValidityTests.StripConversions(first.Value);
            var secondValue = ValidityTests.StripConversions(second.Value);
            var firstIsLiteral = firstValue is not null && firstValue.ConstantValue.HasValue;
            var secondIsLiteral = secondValue is not null && secondValue.ConstantValue.HasValue;
            if (firstIsLiteral == secondIsLiteral)
            {
                return false;
            }

            var literal = firstIsLiteral ? firstValue : secondValue;
            var data = firstIsLiteral ? secondValue : firstValue;
            return literal is not null && !IsZero(literal.ConstantValue.Value) && data is not null && IsMemberRead(data);
        }

        /// <summary>
        /// "if (n == 0) return;" (or IsEmpty, or == IntPtr.Zero) where n is a by-value parameter and the branch only returns:
        /// the zero-size call stops here, and the code it bypasses does work outside every loop (a lock, or a write to a
        /// field or property), so the zero-size call's effect (its lock, its accounting, its free) is lost.
        /// Loops are left out: the work inside a loop bounded by n does nothing at zero.
        /// </summary>
        internal static bool ZeroSizeCallSkipsWork(IConditionalOperation conditional, bool firesWhenConditionFalse, Func<IMethodSymbol, IOperation?> bodyOf, Func<ISymbol, bool?> constantBool)
        {
            var leaving = firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (!OnlyReturns(leaving) || !TestsParameterAgainstZero(conditional.Condition, firesWhenConditionFalse))
            {
                return false;
            }

            return GuardWalker.RegionOf(conditional).Any(root => DoesWorkOutsideLoops(root, bodyOf, constantBool, new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)));
        }

        private static bool OnlyReturns(IOperation? branch) =>
            branch switch
            {
                IBlockOperation { Operations: [var only] } => OnlyReturns(only),
                IReturnOperation => true,
                _ => false,
            };

        private static bool TestsParameterAgainstZero(IOperation condition, bool negated)
        {
            var stripped = ValidityTests.StripConversions(condition);
            if (negated)
            {
                return false;
            }

            switch (stripped)
            {
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } equals:
                    var left = ValidityTests.StripConversions(equals.LeftOperand);
                    var right = ValidityTests.StripConversions(equals.RightOperand);
                    return (IsIntegralParameter(left) && IsZeroValue(right)) || (IsIntegralParameter(right) && IsZeroValue(left));
                case IPropertyReferenceOperation { Property: { ContainingType.OriginalDefinition: var owner } property, Instance: { } instance }
                    when IsSpanIsEmpty(property, owner):
                    return IsByValueParameter(ValidityTests.StripConversions(instance));
                default:
                    return false;
            }
        }

        // A count, a size or a handle (an integer type, or a native-sized one), never a floating-point value: zero there is a data value.
        private static bool IsIntegralParameter(IOperation? operation) =>
            (IsByValueParameter(operation)
                || operation is IFieldReferenceOperation { Instance: var fieldOwner } && IsByValueParameter(ValidityTests.StripConversions(fieldOwner))
                || operation is IPropertyReferenceOperation { Property.IsIndexer: false, Instance: var propertyOwner } && IsByValueParameter(ValidityTests.StripConversions(propertyOwner)))
            && operation?.Type is { SpecialType: SpecialType.System_Byte or SpecialType.System_SByte or SpecialType.System_Int16 or SpecialType.System_UInt16
                or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
                or SpecialType.System_IntPtr or SpecialType.System_UIntPtr };

        private static bool IsByValueParameter(IOperation? operation) =>
            operation is IParameterReferenceOperation { Parameter.RefKind: RefKind.None };

        private static bool IsZeroValue(IOperation? operation) =>
            operation is not null
            && ((operation.ConstantValue.HasValue && IsZero(operation.ConstantValue.Value))
                || operation is IFieldReferenceOperation { Field: var field } && IsNativeIntZero(field));

        // System.Span<T>.IsEmpty and System.ReadOnlySpan<T>.IsEmpty, by their full symbols.
        private static bool IsSpanIsEmpty(IPropertySymbol property, INamedTypeSymbol owner) =>
            string.Equals(property.Name, "IsEmpty", StringComparison.Ordinal)
            && (string.Equals(owner.ToDisplayString(), "System.Span<T>", StringComparison.Ordinal)
                || string.Equals(owner.ToDisplayString(), "System.ReadOnlySpan<T>", StringComparison.Ordinal));

        // System.IntPtr.Zero and System.UIntPtr.Zero, by their full symbols.
        private static bool IsNativeIntZero(IFieldSymbol field) =>
            string.Equals(field.Name, "Zero", StringComparison.Ordinal)
            && field.ContainingType is { SpecialType: SpecialType.System_IntPtr or SpecialType.System_UIntPtr };

        private static bool DoesWorkOutsideLoops(IOperation root, Func<IMethodSymbol, IOperation?> bodyOf, Func<ISymbol, bool?> constantBool, System.Collections.Generic.HashSet<IMethodSymbol> followed)
        {
            var dead = DeadOperations(root, constantBool);
            foreach (var node in root.DescendantsAndSelf())
            {
                if (IsUnder(node, dead))
                {
                    continue;
                }

                if (node is IInvocationOperation call && !HasLoopBetween(node, root))
                {
                    // A call that hands a field or property by reference to its callee writes it; a source callee that itself locks or writes
                    // does its work whatever the argument was. Callee bodies are followed to their end (each method once, so a cycle ends);
                    // a callee whose body is not in the analysed code is unknown, and unknown is not proof.
                    if (call.Arguments.Any(argument => argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out }
                            && ValidityTests.StripConversions(argument.Value) is IFieldReferenceOperation or IPropertyReferenceOperation))
                    {
                        return true;
                    }

                    if (followed.Add(call.TargetMethod.OriginalDefinition) && bodyOf(call.TargetMethod) is { } body && DoesWorkOutsideLoops(body, bodyOf, constantBool, followed))
                    {
                        return true;
                    }
                }

                if (node is not (ILockOperation or ISimpleAssignmentOperation or ICompoundAssignmentOperation or IIncrementOrDecrementOperation))
                {
                    continue;
                }

                if (HasLoopBetween(node, root))
                {
                    continue;
                }

                if (node is ILockOperation)
                {
                    return true;
                }

                var target = node switch
                {
                    IAssignmentOperation assignment => assignment.Target,
                    IIncrementOrDecrementOperation step => step.Target,
                    _ => null,
                };
                // UGG override: UGG1003
                // Why: With this test (and the target above it) deleted, CanonicalCasesBatch21Tests CC-0964 fails: its bypassed code only assigns a field (`Name2 = value2;`), so the skip stops being a Warning. A field or property write outlives the call; the target of any other write (a local) does not.
                if (target is IFieldReferenceOperation or IPropertyReferenceOperation)
                {
                    return true;
                }
            }

            return false;
        }

        // The operations that never run because a condition on a boolean that is constant in the whole compilation decides them: the code after
        // "if (!flag) return;" when the flag is always false, and the branch of "if (flag) ..." when it is always false. The caller says which
        // symbols are constant (the compilation's own facts, where every writer of the symbol is enumerated); this never looks at a name.
        private static System.Collections.Generic.HashSet<IOperation> DeadOperations(IOperation root, Func<ISymbol, bool?> constantBool)
        {
            var dead = new System.Collections.Generic.HashSet<IOperation>();
            foreach (var node in root.DescendantsAndSelf())
            {
                if (node is IConditionalOperation { Syntax: Microsoft.CodeAnalysis.CSharp.Syntax.IfStatementSyntax } conditional
                    && ConstantTruth(conditional.Condition, constantBool) is { } truth)
                {
                    var dropped = truth ? conditional.WhenFalse : conditional.WhenTrue;
                    if (dropped is not null)
                    {
                        dead.Add(dropped);
                    }

                    if (truth && conditional.WhenTrue is { } taken && OnlyReturns(taken) && conditional.Parent is IBlockOperation block)
                    {
                        var after = false;
                        foreach (var sibling in block.Operations)
                        {
                            if (after)
                            {
                                dead.Add(sibling);
                            }
                            else if (ReferenceEquals(sibling, conditional))
                            {
                                after = true;
                            }
                        }
                    }
                }
            }

            return dead;
        }

        private static bool? ConstantTruth(IOperation condition, Func<ISymbol, bool?> constantBool)
        {
            var stripped = ValidityTests.StripConversions(condition);
            switch (stripped)
            {
                case null:
                    return null;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return ConstantTruth(not.Operand, constantBool) is { } inner ? !inner : null;
                case IPropertyReferenceOperation { Property: { Type.SpecialType: SpecialType.System_Boolean, IsIndexer: false } property }:
                    return constantBool(property);
                case IFieldReferenceOperation { Field: { Type.SpecialType: SpecialType.System_Boolean } field }:
                    return constantBool(field);
                default:
                    return stripped.ConstantValue is { HasValue: true, Value: bool value } ? value : null;
            }
        }

        private static bool IsUnder(IOperation node, System.Collections.Generic.HashSet<IOperation> dead)
        {
            if (dead.Count == 0)
            {
                return false;
            }

            for (var current = node; current is not null; current = current.Parent)
            {
                if (dead.Contains(current))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasLoopBetween(IOperation node, IOperation root)
        {
            if (root is ILoopOperation)
            {
                return true;
            }

            for (var current = node.Parent; current is not null && !ReferenceEquals(current, root.Parent); current = current.Parent)
            {
                if (current is ILoopOperation)
                {
                    return true;
                }
            }

            return false;
        }

        // The exact APIs System.Math.Min and System.Math.Max, by their full symbols.
        private static bool IsSystemMathMinOrMax(IMethodSymbol method) =>
            method.ContainingType is { } owner
            && string.Equals(owner.ToDisplayString(), "System.Math", StringComparison.Ordinal)
            && (string.Equals(method.Name, "Min", StringComparison.Ordinal) || string.Equals(method.Name, "Max", StringComparison.Ordinal));

        /// <summary>
        /// "x > T.MaxValue ? T.MaxValue : (T)x", also with the lower bound and nested: the value is clamped to the range of the type it
        /// is converted to, and the other arm is the plain narrowing conversion of the same operand, which wraps to its low bits. The
        /// clamp's result and the conversion's result differ for every operand outside the range, and nothing records which operands.
        /// </summary>
        internal static bool IsSaturatingNarrowing(IConditionalOperation conditional)
        {
            if (ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation comparison
                || comparison.OperatorKind is not (BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual or BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual))
            {
                return false;
            }

            var left = ValidityTests.StripConversions(comparison.LeftOperand);
            var right = ValidityTests.StripConversions(comparison.RightOperand);
            var operand = left is not null && right is not null && right.ConstantValue.HasValue ? left : right is not null && left is not null && left.ConstantValue.HasValue ? right : null;
            // UGG override: UGG1003
            // Why: removing this check fails the build (CS8602: operand.Type on a possibly null operand), and the null is real: a comparison with no constant side, such as `a < b ? a : b`, leaves operand null, so the check is the only thing between that input and a NullReferenceException.
            if (operand is null)
            {
                return false;
            }

            var operandType = operand.Type;

            foreach (var (clamped, other) in new[] { (conditional.WhenTrue, conditional.WhenFalse), (conditional.WhenFalse, conditional.WhenTrue) })
            {
                var bound = ValidityTests.StripConversions(clamped);
                if (bound is null || !bound.ConstantValue.HasValue)
                {
                    continue;
                }

                var rest = ValidityTests.StripConversions(other);
                if (rest is IConditionalOperation nested && IsSaturatingNarrowing(nested) && SameOperand(nested, operand))
                {
                    return IsRangeEnd(bound.ConstantValue.Value, NarrowTarget(nested));
                }

                if (other is IConversionOperation { IsImplicit: false, Type: { } target } conversion
                    && !SymbolEqualityComparer.Default.Equals(target, operandType)
                    && SymbolEqualityComparer.Default.Equals(ValidityTests.StripConversions(conversion.Operand)?.Type, operandType)
                    && IsRangeEnd(bound.ConstantValue.Value, target))
                {
                    return true;
                }
            }

            return false;
        }

        private static ITypeSymbol? NarrowTarget(IConditionalOperation conditional) =>
            conditional.WhenTrue is IConversionOperation { IsImplicit: false } a ? a.Type
            : conditional.WhenFalse is IConversionOperation { IsImplicit: false } b ? b.Type
            : null;

        private static bool SameOperand(IConditionalOperation nested, IOperation operand) =>
            ValidityTests.StripConversions(nested.Condition) is IBinaryOperation { } inner
            && (string.Equals(ValidityTests.StripConversions(inner.LeftOperand)?.Syntax.ToString(), operand.Syntax.ToString(), StringComparison.Ordinal)
                || string.Equals(ValidityTests.StripConversions(inner.RightOperand)?.Syntax.ToString(), operand.Syntax.ToString(), StringComparison.Ordinal));

        private static bool IsRangeEnd(object? value, ITypeSymbol? type)
        {
            (object Min, object Max)? range = type?.SpecialType switch
            {
                SpecialType.System_Byte => (byte.MinValue, byte.MaxValue),
                SpecialType.System_SByte => (sbyte.MinValue, sbyte.MaxValue),
                SpecialType.System_Int16 => (short.MinValue, short.MaxValue),
                SpecialType.System_UInt16 => (ushort.MinValue, ushort.MaxValue),
                SpecialType.System_Int32 => (int.MinValue, int.MaxValue),
                SpecialType.System_UInt32 => (uint.MinValue, uint.MaxValue),
                SpecialType.System_Int64 => (long.MinValue, long.MaxValue),
                SpecialType.System_UInt64 => (ulong.MinValue, ulong.MaxValue),
                _ => null,
            };
            return range is { } ends && (Equals(value, ends.Min) || Equals(value, ends.Max));
        }

        /// <summary>
        /// Math.Min or Math.Max of an integral parameter against a constant, where an earlier statement of the same method throws for every
        /// value outside an interval that the parameter is tested against, and the constant lies strictly inside that accepted interval: some
        /// accepted input is replaced by the constant and nothing records it. The parameter must not be written anywhere in the method, and
        /// every comparison of the throwing condition must be the parameter against a constant (else the accepted interval is not known).
        /// </summary>
        internal static bool IsClampInsideAcceptedRange(IInvocationOperation invocation, IOperation? methodBody)
        {
            if (methodBody is null
                || !IsSystemMathMinOrMax(invocation.TargetMethod)
                || invocation.Arguments is not [var first, var second])
            {
                return false;
            }

            var firstValue = ValidityTests.StripConversions(first.Value);
            var secondValue = ValidityTests.StripConversions(second.Value);
            var firstIsConstant = firstValue is not null && firstValue.ConstantValue.HasValue;
            var secondIsConstant = secondValue is not null && secondValue.ConstantValue.HasValue;
            var constantOperand = firstIsConstant ? firstValue : secondValue;
            if (firstIsConstant == secondIsConstant
                || (firstIsConstant ? secondValue : firstValue) is not IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } parameter }
                || !IsIntegralType(parameter.Type)
                || constantOperand is null
                || ToLong(constantOperand.ConstantValue.Value) is not { } constant
                || WritesParameter(methodBody, parameter))
            {
                return false;
            }

            var isMax = string.Equals(invocation.TargetMethod.Name, "Max", StringComparison.Ordinal);
            for (var statement = FindStatement(invocation); statement is not null; statement = FindStatement(statement.Parent))
            {
                if (statement.Parent is not IBlockOperation block)
                {
                    continue;
                }

                foreach (var earlier in block.Operations)
                {
                    if (ReferenceEquals(earlier, statement))
                    {
                        break;
                    }

                    if (earlier is IConditionalOperation { WhenFalse: null } guard
                        && OnlyThrows(guard.WhenTrue)
                        && AcceptedRange(guard.Condition, parameter) is { } accepted
                        && (accepted.Lo is not null || accepted.Hi is not null)
                        && (isMax
                            ? (accepted.Lo is null || accepted.Lo < constant) && (accepted.Hi is null || constant <= accepted.Hi)
                            : (accepted.Lo is null || accepted.Lo <= constant) && (accepted.Hi is null || constant < accepted.Hi))
                        && (accepted.Lo is null || accepted.Hi is null || accepted.Lo <= accepted.Hi)
                        && (isMax ? accepted.Lo is not null : accepted.Hi is not null))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static IOperation? FindStatement(IOperation? operation)
        {
            for (var current = operation; current is not null; current = current.Parent)
            {
                if (current.Parent is IBlockOperation)
                {
                    return current;
                }
            }

            return null;
        }

        private static bool OnlyThrows(IOperation? branch) =>
            branch switch
            {
                IThrowOperation => true,
                IExpressionStatementOperation { Operation: IThrowOperation } => true,
                IBlockOperation { Operations: [var only] } => OnlyThrows(only),
                _ => false,
            };

        private static bool WritesParameter(IOperation body, IParameterSymbol parameter) =>
            body.DescendantsAndSelf().Any(node =>
                (node is IAssignmentOperation { Target: IParameterReferenceOperation written } && SymbolEqualityComparer.Default.Equals(written.Parameter, parameter))
                || (node is IIncrementOrDecrementOperation { Target: IParameterReferenceOperation stepped } && SymbolEqualityComparer.Default.Equals(stepped.Parameter, parameter))
                || (node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out, Value: IParameterReferenceOperation passed } && SymbolEqualityComparer.Default.Equals(passed.Parameter, parameter))
                || (node is IAnonymousFunctionOperation or ILocalFunctionOperation));

        // The interval the parameter has when the condition is false, or null when the condition is not a disjunction of comparisons of the
        // parameter against constants.
        private static (long? Lo, long? Hi)? AcceptedRange(IOperation condition, IParameterSymbol parameter)
        {
            switch (ValidityTests.StripConversions(condition))
            {
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } or_:
                    if (AcceptedRange(or_.LeftOperand, parameter) is not { } left || AcceptedRange(or_.RightOperand, parameter) is not { } right)
                    {
                        return null;
                    }

                    return (Max(left.Lo, right.Lo), Min(left.Hi, right.Hi));
                case IBinaryOperation comparison:
                    var l = ValidityTests.StripConversions(comparison.LeftOperand);
                    var r = ValidityTests.StripConversions(comparison.RightOperand);
                    var kind = comparison.OperatorKind;
                    if (r is IParameterReferenceOperation && l is not null && l.ConstantValue.HasValue)
                    {
                        (l, r) = (r, l);
                        kind = kind switch
                        {
                            BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThan,
                            BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThanOrEqual,
                            BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThan,
                            BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThanOrEqual,
                            _ => kind,
                        };
                    }

                    if (l is not IParameterReferenceOperation { Parameter: var tested }
                        || !SymbolEqualityComparer.Default.Equals(tested, parameter)
                        || r is null || !r.ConstantValue.HasValue
                        || ToLong(r.ConstantValue.Value) is not { } bound)
                    {
                        return null;
                    }

                    // The condition throws when true; the accepted values are those that make it false.
                    return kind switch
                    {
                        BinaryOperatorKind.LessThanOrEqual => (bound + 1, null),
                        BinaryOperatorKind.LessThan => (bound, null),
                        BinaryOperatorKind.GreaterThan => (null, bound),
                        BinaryOperatorKind.GreaterThanOrEqual => (null, bound - 1),
                        _ => null,
                    };
                default:
                    return null;
            }
        }

        private static long? Max(long? a, long? b) => a is null ? b : b is null ? a : Math.Max(a.Value, b.Value);

        private static long? Min(long? a, long? b) => a is null ? b : b is null ? a : Math.Min(a.Value, b.Value);

        private static bool IsIntegralType(ITypeSymbol type) =>
            type.SpecialType is SpecialType.System_SByte or SpecialType.System_Int16 or SpecialType.System_Int32 or SpecialType.System_Int64
                or SpecialType.System_Byte or SpecialType.System_UInt16 or SpecialType.System_UInt32;

        private static long? ToLong(object? value)
        {
            // UGG override: UGG4002
            // Why: Roslyn's IOperation.ConstantValue is typed object by the API. The switch names each integral type it converts; any other type, and null, takes the default arm and the caller treats the constant as unknown (no proof), so nothing is read unchecked.
            return value switch
            {
                sbyte or short or int or long or byte or ushort or uint => Convert.ToInt64(value, System.Globalization.CultureInfo.InvariantCulture),
                _ => null,
            };
        }

        private static bool IsZero(object? value)
        {
            // UGG override: UGG4002
            // Why: Roslyn's IOperation.ConstantValue is typed object by the API. The switch names each numeric type and tests it as that type; null and every other type are "not zero", which only withholds a finding.
            return value switch
            {
                null => false,
                byte or sbyte or short or ushort or int or uint or long or ulong => Convert.ToDecimal(value, System.Globalization.CultureInfo.InvariantCulture) == 0m,
                float f => f == 0f,
                double d => d == 0d,
                decimal m => m == 0m,
                _ => false,
            };
        }

        // The value itself is read from a field or property of an object: directly, through "?." or "??", or as the result of a
        // nested System.Math.Min or System.Math.Max that has such a read as an argument. A computed value (arithmetic, a call's
        // result) is not the input any more: a capacity or a chunk length derived from it is the code's own sizing.
        private static bool IsMemberRead(IOperation operation)
        {
            switch (ValidityTests.StripConversions(operation))
            {
                case IParenthesizedOperation parenthesized:
                    return IsMemberRead(parenthesized.Operand);
                case IPropertyReferenceOperation { Property.IsIndexer: false, Instance: not null }:
                case IFieldReferenceOperation { Field.IsConst: false, Instance: not null }:
                    return true;
                case ICoalesceOperation coalesce:
                    return IsMemberRead(coalesce.Value) || IsMemberRead(coalesce.WhenNull);
                case IConditionalAccessOperation access:
                    return IsMemberRead(access.WhenNotNull);
                case IInvocationOperation nested when IsSystemMathMinOrMax(nested.TargetMethod):
                    return nested.Arguments.Any(argument => IsMemberRead(argument.Value));
                default:
                    return false;
            }
        }
    }
}
