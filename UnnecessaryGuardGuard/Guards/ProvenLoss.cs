using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Semantic proofs that a narrowing site loses something (a Warning instead of an Info). Each function answers one
    /// question about one shape and nothing else, so it can be tested alone and reused by other proofs.
    /// </summary>
    internal static class ProvenLoss
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, Lazy<System.Collections.Generic.HashSet<ISymbol>>> SpreadWritersCache = new();
        /// <summary>
        /// A catch whose handler only leaves: an empty block, or a lone return of nothing or of a constant, continue or break.
        /// The exception, its type and its message reach nothing, so what it carried is lost. A handler that assigns,
        /// calls or stores anything is not proven here: it may be the code's own fallback for the failure.
        /// </summary>
        internal static bool HandlerOnlyLeaves(ICatchClauseOperation clause) => OnlyLeaves(clause.Handler);

        /// <summary>
        /// A catch that returns and hands the exception to nothing: no statement of the handler reads it (or what the filter took from
        /// it) other than into a discard, and none throws. Whether something else records the failure is the trace's question.
        /// </summary>
        internal static bool ReturnsWithoutTheException(ICatchClauseOperation clause)
        {
            var returns = false;
            foreach (var operation in clause.Handler.DescendantsAndSelf())
            {
                switch (operation)
                {
                    case IThrowOperation:
                        return false;
                    case IReturnOperation { Kind: OperationKind.Return } returned:
                        returns |= !IsInsideFunctionOf(returned, clause.Handler);
                        break;
                    case ILocalReferenceOperation read when clause.Locals.Contains(read.Local, SymbolEqualityComparer.Default) && !IsDiscarded(read):
                        return false;
                }
            }

            return returns;
        }

        private static bool IsInsideFunctionOf(IOperation operation, IOperation root)
        {
            for (var current = operation.Parent; current is not null && !ReferenceEquals(current, root); current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }

        // `_ = e;` and `_ = e.Message;` hand the value to nothing.
        private static bool IsDiscarded(IOperation read)
        {
            var current = read;
            while (current.Parent is IPropertyReferenceOperation or IFieldReferenceOperation or IConversionOperation)
            {
                current = current.Parent;
            }

            return current.Parent is ISimpleAssignmentOperation { Target: IDiscardOperation };
        }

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
            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signatures of `System.Math.Min(a, b)` and `Max(a, b)`, which take two arguments.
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
            var scope = StateWrites.ScopeOf(conditional);
            var callsWithZero = CallsWithZeroBeforeReturn(leaving);
            if ((!OnlyReturns(leaving) && !callsWithZero)
                || !(callsWithZero
                    ? TestsParameterOrDerivedLocalAgainstZero(conditional.Condition, firesWhenConditionFalse, scope)
                    : TestsParameterAgainstZero(conditional.Condition, firesWhenConditionFalse)))
            {
                return false;
            }

            return GuardWalker.RegionOf(conditional).Any(root => DoesWorkOutsideLoops(root, bodyOf, constantBool, new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)));
        }

        private static bool CallsWithZeroBeforeReturn(IOperation? branch) =>
            branch is IBlockOperation { Operations: [IExpressionStatementOperation { Operation: IInvocationOperation call }, IReturnOperation { ReturnedValue: null }] }
            && call.Arguments.Any(arg => IsZeroValue(ValidityTests.StripConversions(arg.Value)));

        private static bool TestsParameterOrDerivedLocalAgainstZero(IOperation condition, bool negated, IOperation scope)
        {
            if (TestsParameterAgainstZero(condition, negated))
            {
                return true;
            }

            if (negated || ValidityTests.StripConversions(condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } equals)
            {
                return false;
            }

            var left = ValidityTests.StripConversions(equals.LeftOperand);
            var right = ValidityTests.StripConversions(equals.RightOperand);
            var candidate = IsZeroValue(right) ? left : IsZeroValue(left) ? right : null;
            if (candidate is not ILocalReferenceOperation { Local: var local }
                || local.Type.SpecialType is not (SpecialType.System_Byte or SpecialType.System_SByte or SpecialType.System_Int16 or SpecialType.System_UInt16
                    or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
                    or SpecialType.System_IntPtr or SpecialType.System_UIntPtr))
            {
                return false;
            }

            return scope.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>()
                .Any(decl => SymbolEqualityComparer.Default.Equals(decl.Symbol, local)
                    && decl.Initializer?.Value is { } init
                    && init.DescendantsAndSelf().Any(IsIntegralParameter)
                    && !init.DescendantsAndSelf().OfType<IInvocationOperation>().Any());
        }

        // UGG override: UGG7001
        // Why: the source of the 1 is the meaning of "a block of one statement": a braced single-statement return branch unwraps to its lone statement.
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
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Span`1", "System.ReadOnlySpan`1");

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

                if (node is not (ILockOperation or IAssignmentOperation or IIncrementOrDecrementOperation))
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

                if (WriteTargets.AssignedBy(node).Any(static target => target is IFieldReferenceOperation or IPropertyReferenceOperation))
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

        // System.Math.Min and System.Math.Max (or the MathF ones) as the compilation resolves them, compared by symbol, never by name.
        private static bool IsSystemMathMinOrMax(IMethodSymbol method) =>
            UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(method, "Min", "Max");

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
            IOperation operand;
            if (left is not null && right is { ConstantValue.HasValue: true })
            {
                operand = left;
            }
            else if (right is not null && left is { ConstantValue.HasValue: true })
            {
                operand = right;
            }
            else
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
            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signatures of `System.Math.Min(a, b)` and `Max(a, b)`, which take two arguments.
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
                || !TryExtractParameterAndDivisor(firstIsConstant ? secondValue : firstValue, out var parameter, out var divisor)
                || !IsIntegralType(parameter.Type)
                || constantOperand is null
                || ToLong(constantOperand.ConstantValue.Value) is not { } constant
                || WritesParameter(methodBody, parameter))
            {
                return false;
            }

            var isMax = UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(invocation.TargetMethod, "Max");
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
                        && (accepted.Lo is not null || accepted.Hi is not null))
                    {
                        var effectiveLo = accepted.Lo is { } lo ? lo / divisor : (long?)null;
                        var effectiveHi = accepted.Hi is { } hi ? hi / divisor : (long?)null;
                        if ((isMax
                                ? (effectiveLo is null || effectiveLo < constant) && (effectiveHi is null || constant <= effectiveHi)
                                : (effectiveLo is null || effectiveLo <= constant) && (effectiveHi is null || constant < effectiveHi))
                            && (accepted.Lo is null || accepted.Hi is null || accepted.Lo <= accepted.Hi)
                            && (isMax ? accepted.Lo is not null : accepted.Hi is not null))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static bool TryExtractParameterAndDivisor(
            IOperation? operand,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IParameterSymbol? parameter,
            out long divisor)
        {
            if (operand is IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } directParam })
            {
                parameter = directParam;
                divisor = 1L;
                return true;
            }

            if (operand is IBinaryOperation { OperatorKind: BinaryOperatorKind.Divide, LeftOperand: var divLeft, RightOperand: var divRight }
                && ValidityTests.StripConversions(divLeft) is IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } divParam }
                && ValidityTests.StripConversions(divRight) is { ConstantValue.HasValue: true } divConst
                && ToLong(divConst.ConstantValue.Value) is > 0 and var posDivisor)
            {
                parameter = divParam;
                divisor = posDivisor;
                return true;
            }

            parameter = null;
            divisor = 1L;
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

        // UGG override: UGG7001
        // Why: the source of the 1 is the meaning of "a block of one statement": a braced single-statement throw branch unwraps to its lone statement.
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
                WriteTargets.TargetsOf(node).Any(target => target is IParameterReferenceOperation written && SymbolEqualityComparer.Default.Equals(written.Parameter, parameter))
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

        // The value itself is read from a field or property of an object or type: directly, through "?." or "??", or as the result of a
        // nested System.Math.Min or System.Math.Max that has such a read as an argument. A computed value (arithmetic, a call's
        // result) is not the input any more: a capacity or a chunk length derived from it is the code's own sizing.
        private static bool IsMemberRead(IOperation operation)
        {
            switch (ValidityTests.StripConversions(operation))
            {
                case IParenthesizedOperation parenthesized:
                    return IsMemberRead(parenthesized.Operand);
                case IPropertyReferenceOperation { Property.IsIndexer: false }:
                case IFieldReferenceOperation { Field: { IsConst: false } field } fieldRef when fieldRef.Instance is not null || !field.IsReadOnly:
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

        /// <summary>
        /// Math.Min or Math.Max of a direct by-value parameter against a non-zero constant on a method with outside callers and no
        /// earlier guard constraining the parameter: any caller argument past the constant is replaced by the constant with no trace.
        /// </summary>
        internal static bool IsUnconstrainedParameterClamp(IInvocationOperation invocation, IOperation? methodBody, bool hasUnknownCallers)
        {
            if (!hasUnknownCallers
                || methodBody is null
                || !invocation.TargetMethod.IsStatic
                || !IsSystemMathMinOrMax(invocation.TargetMethod)
                || invocation.Arguments.IsEmpty)
            {
                return false;
            }

            var first = invocation.Arguments[0];
            var second = invocation.Arguments[invocation.Arguments.Length - 1];
            if (ReferenceEquals(first, second))
            {
                return false;
            }

            var firstValue = ValidityTests.StripConversions(first.Value);
            var secondValue = ValidityTests.StripConversions(second.Value);
            var firstIsConstant = firstValue is not null && firstValue.ConstantValue.HasValue;
            var secondIsConstant = secondValue is not null && secondValue.ConstantValue.HasValue;
            if (firstIsConstant == secondIsConstant)
            {
                return false;
            }

            var constant = firstIsConstant ? firstValue : secondValue;
            var data = firstIsConstant ? secondValue : firstValue;
            return constant is not null
                && !IsZero(constant.ConstantValue.Value)
                && data is IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } parameter }
                && IsConditionalSwitchedParameterClamp(invocation, parameter)
                && !WritesParameter(methodBody, parameter)
                && !HasPriorGuardOnParameter(invocation, parameter);
        }

        private static bool IsConditionalSwitchedParameterClamp(IInvocationOperation invocation, IParameterSymbol parameter)
        {
            IOperation? current = invocation;
            while (current?.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            if (current?.Parent is not IConditionalOperation ternary)
            {
                return false;
            }

            var otherArm = ReferenceEquals(current, ternary.WhenTrue) ? ternary.WhenFalse : ternary.WhenTrue;
            return ValidityTests.StripConversions(otherArm) is IParameterReferenceOperation { Parameter: var otherParam }
                && SymbolEqualityComparer.Default.Equals(otherParam, parameter);
        }

        private static bool HasPriorGuardOnParameter(IInvocationOperation invocation, IParameterSymbol parameter)
        {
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

                    if (earlier is IConditionalOperation guard
                        && (OnlyThrows(guard.WhenTrue) || OnlyLeaves(guard.WhenTrue) || (guard.WhenFalse is not null && (OnlyThrows(guard.WhenFalse) || OnlyLeaves(guard.WhenFalse))))
                        && guard.Condition.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Any(p => SymbolEqualityComparer.Default.Equals(p.Parameter, parameter)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Math.Max of a positive integral constant floor against an integral quotient or right-shift whose result can be zero,
        /// when used as a bound or result (not solely passed to a .NET collection/builder constructor capacity parameter).
        /// </summary>
        internal static bool IsPositiveFloorOnQuotient(IInvocationOperation invocation)
        {
            if (!invocation.TargetMethod.IsStatic
                || !UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(invocation.TargetMethod, "Max")
                || invocation.Arguments.IsEmpty
                || !IsIntegralType(invocation.TargetMethod.ReturnType))
            {
                return false;
            }

            var first = invocation.Arguments[0];
            var second = invocation.Arguments[invocation.Arguments.Length - 1];
            if (ReferenceEquals(first, second))
            {
                return false;
            }

            var firstValue = ValidityTests.StripConversions(first.Value);
            var secondValue = ValidityTests.StripConversions(second.Value);
            var firstIsConstant = firstValue is not null && firstValue.ConstantValue.HasValue;
            var secondIsConstant = secondValue is not null && secondValue.ConstantValue.HasValue;
            if (firstIsConstant == secondIsConstant)
            {
                return false;
            }

            var floorOp = firstIsConstant ? firstValue : secondValue;
            var exprOp = firstIsConstant ? secondValue : firstValue;
            if (floorOp is null
                || ToLong(floorOp.ConstantValue.Value) is not > 0
                || exprOp is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Divide or BinaryOperatorKind.RightShift })
            {
                return false;
            }

            return !IsSdkConstructorCapacityArgument(invocation);
        }

        private static bool IsSdkConstructorCapacityArgument(IInvocationOperation invocation)
        {
            IOperation? current = invocation;
            while (current?.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current?.Parent is IArgumentOperation { Parent: IObjectCreationOperation { Constructor: { } ctor } }
                && invocation.SemanticModel?.Compilation is { } compilation
                && UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(compilation, ctor.ContainingAssembly);
        }

        /// <summary>
        /// Math.Min of an array or collection length on a member whose writers grow it via a spread collection expression
        /// ("[.. existing, item]") against a member or parameter bound: the grown length exceeds the bound and is silently capped.
        /// </summary>
        internal static bool IsUnboundedLengthClamp(IInvocationOperation invocation, Compilation compilation)
        {
            if (!invocation.TargetMethod.IsStatic
                || !UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(invocation.TargetMethod, "Min")
                || invocation.Arguments.IsEmpty)
            {
                return false;
            }

            var first = invocation.Arguments[0];
            var second = invocation.Arguments[invocation.Arguments.Length - 1];
            if (ReferenceEquals(first, second))
            {
                return false;
            }

            var firstValue = ValidityTests.StripConversions(first.Value);
            var secondValue = ValidityTests.StripConversions(second.Value);
            if (firstValue is null || secondValue is null || firstValue.ConstantValue.HasValue || secondValue.ConstantValue.HasValue)
            {
                return false;
            }

            var firstMeasured = MeasuredMemberOf(firstValue);
            var secondMeasured = MeasuredMemberOf(secondValue);
            if ((firstMeasured is null) == (secondMeasured is null))
            {
                return false;
            }

            if ((firstMeasured ?? secondMeasured) is not { } measuredMember)
            {
                return false;
            }
            var boundOperand = firstMeasured is not null ? secondValue : firstValue;
            if (!IsMemberRead(boundOperand) && boundOperand is not IParameterReferenceOperation)
            {
                return false;
            }

            return HasSpreadWriter(compilation, measuredMember);
        }

        internal static ISymbol? MeasuredMemberOf(IOperation? operation)
        {
            if (ValidityTests.StripConversions(operation) is not IPropertyReferenceOperation { Property: var prop, Instance: { } receiver }
                || !UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsMeasure(prop, receiver.Type, operation?.SemanticModel?.Compilation))
            {
                return null;
            }

            return ValidityTests.StripConversions(receiver) switch
            {
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation { Property.IsIndexer: false } receiverProp => receiverProp.Property,
                _ => null,
            };
        }

        private static bool HasSpreadWriter(Compilation compilation, ISymbol member)
        {
            var writers = SpreadWritersCache.GetValue(
                compilation,
                comp => new Lazy<System.Collections.Generic.HashSet<ISymbol>>(() =>
                {
                    var set = new System.Collections.Generic.HashSet<ISymbol>(SymbolEqualityComparer.Default);
                    foreach (var nodes in ProgramIndex.Of(comp).Trees)
                    {
                        foreach (var assign in nodes.SpreadAssignments)
                        {
                            if (UnnecessaryGuardGuard.Analysis.CompilationModels.Of(comp, nodes.Tree).GetSymbolInfo(assign.Left).Symbol is { } assigned)
                            {
                                set.Add(assigned);
                                set.Add(assigned.OriginalDefinition);
                            }
                        }
                    }

                    return set;
                })).Value;

            return writers.Contains(member) || writers.Contains(member.OriginalDefinition);
        }
    }
}
