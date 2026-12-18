using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Splits a guard's fire condition into the parts the proof tests one by one (spec 3). A guard whose shape is not
    /// understood has no parts, and nothing is proven about it.
    /// </summary>
    internal static class FireParts
    {
        /// <summary>The parts of the fire condition of a guard, in source order.</summary>
        public static ImmutableArray<FirePart> Build(GuardSite site)
        {
            ImmutableArray<FirePart>.Builder parts = ImmutableArray.CreateBuilder<FirePart>();
            switch (site.Operation)
            {
                case IConditionalOperation conditional when site.Node is IfStatementSyntax:
                    Decompose(conditional.Condition, !site.FiresWhenConditionFalse, shown: null, parts);
                    break;
                case IConditionalOperation conditional when site.Kind == GuardKind.Refuse:
                    Decompose(conditional.Condition, !site.FiresWhenConditionFalse, shown: null, parts);
                    break;
                case IConditionalOperation conditional when site.Kind == GuardKind.Clamp:
                    bool constantWhenTrue = ValidityTests.StripConversions(conditional.WhenTrue)?.ConstantValue.HasValue == true;
                    Decompose(conditional.Condition, constantWhenTrue, shown: null, parts);
                    break;
                case ICoalesceOperation coalesce:
                    parts.Add(NullPart(coalesce.Value, coalesce.Value.Syntax));
                    break;
                case IInvocationOperation invocation:
                    AddInvocationParts(invocation, site.ThrowHelper, parts);
                    break;
                default:
                    break;
            }

            return parts.ToImmutable();
        }

        private static void Decompose(IOperation? operation, bool want, IOperation? shown, ImmutableArray<FirePart>.Builder parts)
        {
            IOperation? stripped = ValidityTests.StripConversions(operation);
            switch (stripped)
            {
                case null:
                    return;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    Decompose(not.Operand, !want, shown ?? not, parts);
                    return;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } disjunction when want:
                    Decompose(disjunction.LeftOperand, want, shown: null, parts);
                    Decompose(disjunction.RightOperand, want, shown: null, parts);
                    return;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } conjunction when !want:
                    Decompose(conjunction.LeftOperand, want, shown: null, parts);
                    Decompose(conjunction.RightOperand, want, shown: null, parts);
                    return;
                default:
                    parts.Add(ConditionPart(stripped, want, shown));
                    return;
            }
        }

        private static FirePart ConditionPart(IOperation operation, bool want, IOperation? shown)
        {
            SyntaxNode syntax = (shown ?? operation).Syntax;
            string written = ProofText.Normalize(syntax);
            string text = shown is null && !want ? ProofText.Negate(written, operation) : written;
            return new FirePart(
                syntax,
                text,
                operation,
                (context, state, truth) => context.Assume(state, operation, truth == want),
                OperandProof.OperandsOf(operation).ToList(),
                (facts, state) => OperandProof.Deciding(facts, state, operation, want));
        }

        private static FirePart NullPart(IOperation value, SyntaxNode syntax) =>
            new(
                syntax,
                ProofText.Normalize(value.Syntax) + " is null",
                value,
                (context, state, truth) => context.AssumeNull(state, value, wantNull: truth),
                deciding: (facts, state) => OperandProof.DecidingNull(facts, state, value, wantNull: true));

        private static FirePart StringPart(IOperation argument, string name, SyntaxNode syntax)
        {
            string text = string.Equals(name, "IsNullOrEmpty", StringComparison.Ordinal)
                ? ProofText.Normalize(argument.Syntax) + " is null or empty"
                : ProofText.Normalize(argument.Syntax) + " is null or white space";
            return new FirePart(
                syntax,
                text,
                argument,
                (context, state, truth) => context.AssumeString(state, argument, name, truth),
                deciding: string.Equals(name, "IsNullOrEmpty", StringComparison.Ordinal) ? (facts, state) => OperandProof.DecidingNotEmpty(facts, state, argument) : null);
        }

        private static FirePart RelationPart(IOperation operand, BinaryOperatorKind kind, IOperation other, SyntaxNode syntax) =>
            new(
                syntax,
                ProofText.Normalize(operand.Syntax) + " " + ProofText.Symbol(kind) + " " + ProofText.Normalize(other.Syntax),
                operand,
                (context, state, truth) => context.AssumeRelation(state, operand, kind, other, truth),
                new[] { operand, other },
                (facts, state) => OperandProof.DecidingRelation(facts, state, operand, kind, other, truth: true));

        private static FirePart AgainstZeroPart(IOperation operand, BinaryOperatorKind kind, SyntaxNode syntax)
        {
            ValueFact zero = FactTypes.TopOf(operand.Type).WithRange(Interval.Point(0)).WithFloats(FloatClass.Zero);
            return new FirePart(
                syntax,
                ProofText.Normalize(operand.Syntax) + " " + ProofText.Symbol(kind) + " 0",
                operand,
                (context, state, truth) => context.AssumeAgainst(state, operand, kind, zero, truth));
        }

        private static bool IsType(INamedTypeSymbol type, string fullName) =>
            string.Equals(type.ToDisplayString(), fullName, StringComparison.Ordinal);

        private static bool IsName(IMethodSymbol method, string name) => string.Equals(method.Name, name, StringComparison.Ordinal);

        private static void AddInvocationParts(IInvocationOperation invocation, ThrowHelperSummary? helper, ImmutableArray<FirePart>.Builder parts)
        {
            IMethodSymbol method = invocation.TargetMethod;
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            SyntaxNode syntax = invocation.Syntax;
            if (helper is not null)
            {
                AddHelperParts(invocation, helper, parts);
                return;
            }

            if (arguments.IsEmpty)
            {
                return;
            }

            if (method.IsStatic && method.ContainingType is { } owner && AddKnownHelper(owner, method, arguments, syntax, parts))
            {
                return;
            }

            if (GuardWalker.IsThrowHelper(method) || HasDoesNotReturnIf(method))
            {
                AddOtherHelperParts(method, arguments, parts);
                return;
            }

            AddClampParts(invocation, parts);
        }

        // A user throw helper: each of its conditions, over the helper's parameters, is one part. The caller's state
        // can't be narrowed by them, so a part only says whether it can be true for the arguments at the call.
        private static void AddHelperParts(IInvocationOperation call, ThrowHelperSummary helper, ImmutableArray<FirePart>.Builder parts)
        {
            string callText = ProofText.Normalize(call.Syntax);
            for (int position = 0; position < helper.Conditions.Length; position++)
            {
                int index = position;
                string text = callText + " throws when " + ProofText.Normalize(helper.Conditions[index].Syntax);
                parts.Add(new FirePart(
                    call.Syntax,
                    text,
                    call,
                    (context, state, truth) =>
                    {
                        context.Charge();
                        return truth && !helper.CanFireCondition(index, context.Facts, state, call) ? state.AsBottom() : state;
                    }));
            }
        }

        private static bool AddKnownHelper(
            INamedTypeSymbol owner,
            IMethodSymbol method,
            ImmutableArray<IArgumentOperation> arguments,
            SyntaxNode syntax,
            ImmutableArray<FirePart>.Builder parts)
        {
            IOperation first = arguments[0].Value;
            if (IsType(owner, "System.ArgumentNullException") && IsName(method, "ThrowIfNull"))
            {
                parts.Add(NullPart(first, syntax));
                return true;
            }

            if (IsType(owner, "System.ArgumentException") && (IsName(method, "ThrowIfNullOrEmpty") || IsName(method, "ThrowIfNullOrWhiteSpace")))
            {
                parts.Add(StringPart(first, IsName(method, "ThrowIfNullOrEmpty") ? "IsNullOrEmpty" : "IsNullOrWhiteSpace", syntax));
                return true;
            }

            if (IsType(owner, "System.ObjectDisposedException") && IsName(method, "ThrowIf"))
            {
                Decompose(first, want: true, shown: null, parts);
                return true;
            }

            return IsType(owner, "System.ArgumentOutOfRangeException") && AddRangeHelper(method, arguments, syntax, parts);
        }

        private static bool AddRangeHelper(IMethodSymbol method, ImmutableArray<IArgumentOperation> arguments, SyntaxNode syntax, ImmutableArray<FirePart>.Builder parts)
        {
            IOperation value = arguments[0].Value;
            // UGG override: UGG7001
            // Why: the next line reads arguments[1]: it exists only when the call has two arguments.
            bool hasOther = arguments.Length >= 2 && !arguments[1].IsImplicit && !arguments[1].Value.IsImplicit;
            IOperation? other = hasOther ? arguments[1].Value : null;
            switch (method.Name)
            {
                case "ThrowIfNegative":
                    parts.Add(AgainstZeroPart(value, BinaryOperatorKind.LessThan, syntax));
                    return true;
                case "ThrowIfNegativeOrZero":
                    parts.Add(AgainstZeroPart(value, BinaryOperatorKind.LessThanOrEqual, syntax));
                    return true;
                case "ThrowIfZero":
                    parts.Add(AgainstZeroPart(value, BinaryOperatorKind.Equals, syntax));
                    return true;
                case "ThrowIfGreaterThan":
                    return AddRelation(parts, value, BinaryOperatorKind.GreaterThan, other, syntax);
                case "ThrowIfGreaterThanOrEqual":
                    return AddRelation(parts, value, BinaryOperatorKind.GreaterThanOrEqual, other, syntax);
                case "ThrowIfLessThan":
                    return AddRelation(parts, value, BinaryOperatorKind.LessThan, other, syntax);
                case "ThrowIfLessThanOrEqual":
                    return AddRelation(parts, value, BinaryOperatorKind.LessThanOrEqual, other, syntax);
                case "ThrowIfEqual":
                    return AddRelation(parts, value, BinaryOperatorKind.Equals, other, syntax);
                case "ThrowIfNotEqual":
                    return AddRelation(parts, value, BinaryOperatorKind.NotEquals, other, syntax);
                default:
                    return false;
            }
        }

        private static bool AddRelation(ImmutableArray<FirePart>.Builder parts, IOperation value, BinaryOperatorKind kind, IOperation? other, SyntaxNode syntax)
        {
            if (other is not null)
            {
                parts.Add(RelationPart(value, kind, other, syntax));
            }

            return true;
        }

        private static bool HasDoesNotReturnIf(IMethodSymbol method) =>
            method.Parameters.Any(parameter => DoesNotReturnIfValue(parameter) is not null);

        private static bool? DoesNotReturnIfValue(IParameterSymbol parameter)
        {
            foreach (AttributeData attribute in parameter.GetAttributes())
            {
                if (attribute.AttributeClass is { } type
                    && string.Equals(type.ToDisplayString(), "System.Diagnostics.CodeAnalysis.DoesNotReturnIfAttribute", StringComparison.Ordinal)
                    && attribute.ConstructorArguments is [var argument]
                    && ConstantReads.BoolOf(argument) is { } value)
                {
                    return value;
                }
            }

            return null;
        }

        private static void AddOtherHelperParts(IMethodSymbol method, ImmutableArray<IArgumentOperation> arguments, ImmutableArray<FirePart>.Builder parts)
        {
            foreach (IArgumentOperation argument in arguments)
            {
                if (argument.Parameter is { } parameter && DoesNotReturnIfValue(parameter) is { } fires)
                {
                    Decompose(argument.Value, fires, shown: null, parts);
                    return;
                }
            }

            if (!GuardWalker.IsThrowHelper(method))
            {
                return;
            }

            IArgumentOperation? condition = arguments.FirstOrDefault(argument => argument.Parameter?.Type.SpecialType == SpecialType.System_Boolean);
            if (condition is not null)
            {
                Decompose(condition.Value, want: true, shown: null, parts);
            }
        }

        private static void AddClampParts(IInvocationOperation invocation, ImmutableArray<FirePart>.Builder parts)
        {
            IMethodSymbol method = invocation.TargetMethod;
            ImmutableArray<IArgumentOperation> arguments = invocation.Arguments;
            SyntaxNode syntax = invocation.Syntax;
            if (!method.IsStatic || method.ContainingType is not { } owner || !IsClampOwner(owner))
            {
                return;
            }

            // UGG override: UGG7001
            // Why: Math.Clamp takes exactly three arguments: a fixed shape of the call.
            if (IsName(method, "Clamp") && arguments.Length == 3)
            {
                IOperation value = arguments[0].Value;
                parts.Add(RelationPart(value, BinaryOperatorKind.LessThan, arguments[1].Value, syntax));
                parts.Add(RelationPart(value, BinaryOperatorKind.GreaterThan, arguments[2].Value, syntax));
                return;
            }

            bool isMin = IsName(method, "Min");
            // UGG override: UGG7001
            // Why: Math.Min and Math.Max take exactly two arguments: a fixed shape of the call.
            if (!(isMin || IsName(method, "Max")) || arguments.Length != 2)
            {
                return;
            }

            IArgumentOperation constant = arguments.FirstOrDefault(argument => argument.Value.ConstantValue.HasValue) ?? arguments[0];
            IArgumentOperation variable = ReferenceEquals(constant, arguments[0]) ? arguments[1] : arguments[0];
            if (variable.Value.ConstantValue.HasValue)
            {
                return;
            }

            parts.Add(RelationPart(variable.Value, isMin ? BinaryOperatorKind.GreaterThan : BinaryOperatorKind.LessThan, constant.Value, syntax));
        }

        private static bool IsClampOwner(INamedTypeSymbol owner) =>
            IsType(owner, "System.Math")
            || IsType(owner, "System.MathF")
            || ValidityTests.IsNumeric(owner)
            || ValidityTests.IsNumberInterface(owner);
    }
}
