using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Contracts
{
    /// <summary>
    /// Spec 5.1, UGG6001: a call is defended at run time when the callee itself still refuses every violation of the parameter's
    /// contract with a throw at the top of its body, before it changes the parameter. The callee's own top-level checks are read: an
    /// <c>if</c> that throws, and the <c>ThrowIf*</c> helpers. Only a live check counts: one the contract itself already rules out
    /// (<c>v &lt; 0</c> under <c>InRange(0, 10)</c>, <c>IsNaN</c> under <c>Finite</c>) never fires, is UGG1001 in the callee, and
    /// does not defend the call. A callee that can be replaced (virtual, abstract, an interface member),
    /// has no source, or whose checks cover only part of the contract does not refuse it.
    /// </summary>
    internal static class CalleeRefusal
    {
        /// <summary>True when the body of <paramref name="callee"/> refuses every violation of <paramref name="contract"/> by <paramref name="parameter"/>.</summary>
        public static bool Refuses(UggCompilationState state, IMethodSymbol? callee, IParameterSymbol parameter, Contract contract)
        {
            if (callee is null || IsReplaceable(callee) || parameter.Type is not { } type || contract.ClaimsElements(type))
            {
                return false;
            }

            var method = callee.OriginalDefinition;
            foreach (var declarationReference in method.DeclarationsIn(state.Compilation))
            {
                if (declarationReference.GetSyntax() is not BaseMethodDeclarationSyntax { Body: { } body } declaration)
                {
                    continue;
                }

                if (!state.Compilation.ContainsSyntaxTree(declaration.SyntaxTree)
                    || parameter.Ordinal >= method.Parameters.Length
                    || state.GetSemanticModel(declaration.SyntaxTree).GetOperation(body) is not IBlockOperation block)
                {
                    return false;
                }

                var target = method.Parameters[parameter.Ordinal];
                var coverage = new Coverage(contract, FactTypes.FamilyOf(type) == FactFamily.Float);
                foreach (var statement in block.Operations.TakeWhile(operation => !ChangesOrPassesOn(operation, target)))
                {
                    if (state.IsClassOneGuard(statement.Syntax.GetLocation()))
                    {
                        continue;
                    }

                    switch (statement)
                    {
                        case IConditionalOperation conditional when ThrowExits.EndsInThrow(conditional.WhenTrue):
                            coverage.Add(conditional.Condition, true, target);
                            break;
                        case IConditionalOperation { WhenFalse: { } otherwise } conditional when ThrowExits.EndsInThrow(otherwise):
                            coverage.Add(conditional.Condition, false, target);
                            break;
                        case IExpressionStatementOperation { Operation: IInvocationOperation helper }:
                            coverage.AddHelper(helper, target);
                            break;
                        default:
                            break;
                    }
                }

                return coverage.Covers(type);
            }

            return false;
        }

        // An override or an interface implementation is reached through the base member; a callee that can be replaced says nothing.
        private static bool IsReplaceable(IMethodSymbol callee) =>
            callee.IsAbstract
            || callee.IsVirtual
            || callee.ContainingType?.TypeKind == TypeKind.Interface
            || (callee.IsOverride && !callee.IsSealed && callee.ContainingType is { IsSealed: false });

        // Anything that writes the parameter, or hands it on by reference, ends what the top of the body can say about it.
        private static bool ChangesOrPassesOn(IOperation statement, IParameterSymbol parameter) =>
            statement.DescendantsAndSelf().Any(node =>
                WriteTargets.AssignedBy(node).Any(target => IsParameter(target, parameter))
                || (node is IArgumentOperation { Parameter.RefKind: not RefKind.None and not RefKind.In } argument && IsParameter(argument.Value, parameter)));

        private static bool IsParameter(IOperation? operation, IParameterSymbol parameter) =>
            ValidityTests.StripConversions(operation) is IParameterReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Parameter, parameter);

        /// <summary>What the refusing checks of a body cover of one contract.</summary>
        private sealed class Coverage
        {
            private readonly Contract _contract;
            private readonly bool _isFloat;
            private bool _lower;
            private bool _upper;
            private bool _nan;
            private bool _empty;

            public Coverage(Contract contract, bool isFloat)
            {
                _contract = contract;
                _isFloat = isFloat;
            }

            public bool Covers(ITypeSymbol type)
            {
                if (_contract.NotEmpty && !_empty)
                {
                    return false;
                }

                if (!_contract.ClaimsValue(type))
                {
                    return true;
                }

                // A claim about a float's value says it is finite as well: NaN is refused too, and the two bounds refuse the infinities.
                // Without a range there is no live check that could (IsFinite and IsNaN are ruled out by the contract itself).
                return _contract.HasRange && _lower && _upper && (!_isFloat || _nan);
            }

            // Apart from Add, so the closure is only allocated when the stack is low.
            private void AddOnFreshStack(IOperation? condition, bool refusesWhenTrue, IParameterSymbol parameter) =>
                DeepStack.RunOnSufficientStack(() => Add(condition, refusesWhenTrue, parameter));

            public void Add(IOperation? condition, bool refusesWhenTrue, IParameterSymbol parameter)
            {
                if (!DeepStack.HasSufficientExecutionStack())
                {
                    AddOnFreshStack(condition, refusesWhenTrue, parameter);
                    return;
                }

                switch (ValidityTests.StripConversions(condition))
                {
                    case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } negation:
                        Add(negation.Operand, !refusesWhenTrue, parameter);
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } or_ when refusesWhenTrue:
                        Add(or_.LeftOperand, true, parameter);
                        Add(or_.RightOperand, true, parameter);
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } and_ when !refusesWhenTrue:
                        Add(and_.LeftOperand, false, parameter);
                        Add(and_.RightOperand, false, parameter);
                        break;
                    case IBinaryOperation comparison:
                        AddComparison(comparison, refusesWhenTrue, parameter);
                        break;
                    case IInvocationOperation call:
                        AddCall(call, refusesWhenTrue, parameter);
                        break;
                    default:
                        break;
                }
            }

            public void AddHelper(IInvocationOperation helper, IParameterSymbol parameter)
            {
                var method = helper.TargetMethod;
                if (!method.IsStatic || helper.Arguments.IsEmpty || !IsParameter(helper.Arguments[0].Value, parameter))
                {
                    return;
                }

                var owner = method.ContainingType;
                var other = helper.Arguments.FirstOrDefault(static a => string.Equals(a.Parameter?.Name, "other", StringComparison.Ordinal))?.Value.ConstantValue ?? default;
                var limit = other.HasValue ? ConstantReads.DoubleOfValue(other.Value) : null;
                string? helperName = WellKnown.IsLibraryType(owner, "System.ArgumentOutOfRangeException") ? "ArgumentOutOfRangeException." + method.Name
                    : WellKnown.IsLibraryType(owner, "System.ArgumentException") ? "ArgumentException." + method.Name
                    : null;
                switch (helperName)
                {
                    case "ArgumentOutOfRangeException.ThrowIfNegative":
                        AddBound(BinaryOperatorKind.LessThan, 0);
                        break;
                    case "ArgumentOutOfRangeException.ThrowIfNegativeOrZero":
                        AddBound(BinaryOperatorKind.LessThanOrEqual, 0);
                        break;
                    case "ArgumentOutOfRangeException.ThrowIfLessThan" when limit is { } low:
                        AddBound(BinaryOperatorKind.LessThan, low);
                        break;
                    case "ArgumentOutOfRangeException.ThrowIfLessThanOrEqual" when limit is { } low:
                        AddBound(BinaryOperatorKind.LessThanOrEqual, low);
                        break;
                    case "ArgumentOutOfRangeException.ThrowIfGreaterThan" when limit is { } high:
                        AddBound(BinaryOperatorKind.GreaterThan, high);
                        break;
                    case "ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual" when limit is { } high:
                        AddBound(BinaryOperatorKind.GreaterThanOrEqual, high);
                        break;
                    case "ArgumentException.ThrowIfNullOrWhiteSpace":
                        // Whitespace passes NotEmpty, so this check can fire. ThrowIfNullOrEmpty cannot: the contract rules it out.
                        _empty = true;
                        break;
                    default:
                        break;
                }
            }

            private void AddCall(IInvocationOperation call, bool refusesWhenTrue, IParameterSymbol parameter)
            {
                var argument = call.Arguments.FirstOrDefault()?.Value ?? call.Instance;
                if (IsParameter(argument, parameter) && refusesWhenTrue && call.TargetMethod is { IsStatic: true, ContainingType.SpecialType: SpecialType.System_String }
                    && string.Equals(call.TargetMethod.Name, "IsNullOrWhiteSpace", StringComparison.Ordinal))
                {
                    _empty = true;
                }
            }

            private void AddComparison(IBinaryOperation comparison, bool refusesWhenTrue, IParameterSymbol parameter)
            {
                var left = ValidityTests.StripConversions(comparison.LeftOperand);
                var right = ValidityTests.StripConversions(comparison.RightOperand);
                var kind = comparison.OperatorKind;
                if (right is not null && IsMeasureOrParameter(right, parameter) && left?.ConstantValue is { HasValue: true })
                {
                    (left, right) = (right, left);
                    kind = Mirror(kind);
                }

                if (left is null || right?.ConstantValue is not { HasValue: true } constant || ConstantReads.DoubleOfValue(constant.Value) is not { } limit)
                {
                    return;
                }

                var isParameter = IsParameter(left, parameter);
                if (!isParameter && !IsMeasureOf(left, parameter))
                {
                    return;
                }

                if (!refusesWhenTrue)
                {
                    kind = Negate(kind);
                }

                if (isParameter)
                {
                    // The negation of a comparison is also true for NaN, so a live negated bound refuses it.
                    if (AddBound(kind, limit) && !refusesWhenTrue && _isFloat)
                    {
                        _nan = true;
                    }
                }
                else
                // UGG override: UGG7001
                // Why: the number is the contract's own minimum, not a limit: NotEmpty (the contract being checked) rules out a length of 0 and nothing else, so 1 is the least length it allows; a bound above 1 (or at least 1 when inclusive) refuses a length the contract allows. The bound is a double read from the callee, so no list pattern, .Length or enum member gives the 1, and it is not a setting: it is what NotEmpty means.
                if ((kind == BinaryOperatorKind.LessThan && limit > 1) || (kind == BinaryOperatorKind.LessThanOrEqual && limit >= 1))
                {
                    // A length below a bound the contract allows (the contract rules out a length of 0 and nothing else).
                    _empty = true;
                }
            }

            // A live bound: p < c refuses everything below the minimum when c is above it (at c = minimum the contract already rules
            // the check out); p <= c when c is at least the minimum. The mirror image for the maximum.
            private bool AddBound(BinaryOperatorKind kind, double limit)
            {
                if (_contract.Minimum is { } minimum
                    && ((kind == BinaryOperatorKind.LessThan && limit > minimum) || (kind == BinaryOperatorKind.LessThanOrEqual && limit >= minimum)))
                {
                    _lower = true;
                    return true;
                }

                if (_contract.Maximum is { } maximum
                    && ((kind == BinaryOperatorKind.GreaterThan && limit < maximum) || (kind == BinaryOperatorKind.GreaterThanOrEqual && limit <= maximum)))
                {
                    _upper = true;
                    return true;
                }

                return false;
            }

            private static bool IsMeasureOrParameter(IOperation operation, IParameterSymbol parameter) =>
                IsParameter(operation, parameter) || IsMeasureOf(operation, parameter);

            private static bool IsMeasureOf(IOperation operation, IParameterSymbol parameter) =>
                operation is IPropertyReferenceOperation property
                && IsParameter(property.Instance, parameter)
                && WellKnown.IsMeasure(property.Property, property.Instance?.Type, WellKnown.CompilationOf(operation));

            private static BinaryOperatorKind Mirror(BinaryOperatorKind kind) => kind switch
            {
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThan,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThanOrEqual,
                _ => kind,
            };

            private static BinaryOperatorKind Negate(BinaryOperatorKind kind) => kind switch
            {
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThanOrEqual,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThan,
                BinaryOperatorKind.Equals => BinaryOperatorKind.NotEquals,
                BinaryOperatorKind.NotEquals => BinaryOperatorKind.Equals,
                _ => kind,
            };
        }
    }
}
