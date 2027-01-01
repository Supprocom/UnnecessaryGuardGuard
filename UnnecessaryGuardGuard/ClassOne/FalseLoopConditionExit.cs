using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// A <c>break</c> that only saves the loop's own way out: when it fires, the rest of the pass does nothing a caller can see and
    /// leaves the <c>while</c> condition false. Proven for a string walk: the break's condition gives the walked string the length of a
    /// second one, the step leaves it null or strictly shorter, and the condition's body, read as it is written, returns false for both.
    /// </summary>
    internal static class FalseLoopConditionExit
    {
        /// <summary>True when the loop's condition is false after the rest of the pass, whenever the guard's condition is true.</summary>
        public static bool Holds(MethodFacts facts, GuardScope scope, IConditionalOperation guard, ILoopOperation loop, FactState start)
        {
            // UGG override: UGG3105
            // Why: false is this proof's own answer: it applies to a while loop whose body holds the guard.
            if (loop is not IWhileLoopOperation { Condition: { } condition, Body: IBlockOperation body }
                || scope.List != body
                || scope.Site.FiresWhenConditionFalse
                || EqualStrings(facts, start, FactContext.Unwrap(guard.Condition)) is not { } equal
                || FactContext.Unwrap(condition) is not IInvocationOperation { Instance: null } call)
            {
                return false;
            }

            return Holds(facts, scope, loop, call, equal.First, equal.Second, start)
                || Holds(facts, scope, loop, call, equal.Second, equal.First, start);
        }

        private static bool Holds(MethodFacts facts, GuardScope scope, ILoopOperation loop, IInvocationOperation call, ISymbol walked, ISymbol bound, FactState start)
        {
            if (walked is not ILocalSymbol local || scope.List is not { } list || !IsReadOnlyByTheLoop(local, loop)
                || !StepShortens(list, scope.Statement, local))
            {
                return false;
            }

            IMethodSymbol callee = call.TargetMethod.OriginalDefinition;
            if (callee.IsVirtual || callee.IsAbstract || callee.IsOverride
                || facts.Context.CompilationFacts is not { } compilation
                || compilation.BodyRootOf(callee) is not { } root
                || compilation.RemovedConditionsIn(root) is not null
                || BlockOf(root) is not { } block)
            {
                return false;
            }

            IParameterSymbol? walkedParameter = null;
            IParameterSymbol? boundParameter = null;
            var ordinal = new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default);
            foreach (IArgumentOperation argument in call.Arguments)
            {
                if (argument.Parameter is not { RefKind: RefKind.None } parameter)
                {
                    return false;
                }

                if (SymbolEqualityComparer.Default.Equals(VariableOf(argument.Value), walked))
                {
                    walkedParameter = callee.Parameters[parameter.Ordinal];
                }
                else if (SymbolEqualityComparer.Default.Equals(VariableOf(argument.Value), bound))
                {
                    boundParameter = callee.Parameters[parameter.Ordinal];
                }
                else if (VariableOf(argument.Value) is null && !argument.Value.ConstantValue.HasValue)
                {
                    return false;
                }

                if (IsOrdinal(facts, start, argument.Value))
                {
                    ordinal.Add(callee.Parameters[parameter.Ordinal]);
                }
            }

            return walkedParameter is not null && boundParameter is not null
                && new Reading(walkedParameter, boundParameter, ordinal, walkedIsNull: true).ReturnsFalse(block, out bool nullFalls) && !nullFalls
                && new Reading(walkedParameter, boundParameter, ordinal, walkedIsNull: false).ReturnsFalse(block, out bool shorterFalls) && !shorterFalls;
        }

        // The two string variables a true condition gives one length: an ordinal equality (a culture's equality can ignore characters).
        private static (ISymbol First, ISymbol Second)? EqualStrings(MethodFacts facts, FactState state, IOperation condition)
        {
            // UGG override: UGG7001
            // Why: the 2 is the two operands of an equality: string.Equals compares its first two parameters, or its receiver and its argument.
            (IOperation Left, IOperation Right)? operands = condition switch
            {
                IInvocationOperation { TargetMethod: { Name: nameof(string.Equals), ContainingType.SpecialType: SpecialType.System_String } } call
                    when call.Arguments.Where(IsComparison).All(a => IsOrdinal(facts, state, a.Value))
                        && Compared(call) is [var left, var right, ..]
                    => (left, right),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } binary
                    when binary.LeftOperand.Type?.SpecialType == SpecialType.System_String && binary.RightOperand.Type?.SpecialType == SpecialType.System_String
                    => (binary.LeftOperand, binary.RightOperand),
                _ => null,
            };
            return operands is { } pair && IsString(pair.Left) && IsString(pair.Right) && VariableOf(pair.Left) is { } first && VariableOf(pair.Right) is { } second
                && !SymbolEqualityComparer.Default.Equals(first, second)
                ? (first, second)
                : null;
        }

        // The operands of an Equals in order: the receiver of an instance call, then the arguments by their parameters.
        private static IOperation[] Compared(IInvocationOperation call)
        {
            IEnumerable<IOperation> arguments = call.Arguments.OrderBy(argument => argument.Parameter?.Ordinal).Select(argument => argument.Value);
            return (call.Instance is { } receiver ? arguments.Prepend(receiver) : arguments).ToArray();
        }

        // Equals(object) takes any object; only a string one is read.
        private static bool IsString(IOperation value) => FactContext.Unwrap(value).Type?.SpecialType == SpecialType.System_String;

        private static bool IsComparison(IArgumentOperation argument) =>
            argument.Parameter?.Type is { } type && WellKnown.IsLibraryType(type, "System.StringComparison");

        private static ISymbol? VariableOf(IOperation operation) =>
            FactContext.Unwrap(operation) switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => null,
            };

        private static bool IsOrdinal(MethodFacts facts, FactState state, IOperation value)
        {
            if (value.Type is not { TypeKind: TypeKind.Enum } type || !WellKnown.IsLibraryType(type, "System.StringComparison"))
            {
                return false;
            }

            Interval range = facts.Evaluate(state, value).Range;
            return range.Lo is >= (int)StringComparison.Ordinal && range.Hi is <= (int)StringComparison.OrdinalIgnoreCase;
        }

        // Every statement below the guard assigns the walked local a value that is null or strictly shorter than it was, and cannot throw.
        private static bool StepShortens(IBlockOperation body, IOperation? guard, ILocalSymbol walked)
        {
            var shortened = false;
            foreach (IOperation statement in body.Operations.SkipWhile(operation => operation != guard).Where(operation => operation != guard))
            {
                if (statement is not IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { IsRef: false, Target: ILocalReferenceOperation target } assignment }
                    || !SymbolEqualityComparer.Default.Equals(target.Local, walked)
                    || !IsShorterOrNull(FactContext.Unwrap(assignment.Value), walked))
                {
                    return false;
                }

                shortened = true;
            }

            return shortened;
        }

        // System.IO.Path.GetDirectoryName cuts at least the last segment off its argument, and returns null when there is none to cut.

        // UGG override: UGG7001
        // Why: the 1 is the .NET signature: Path.GetDirectoryName takes one path.
        private static bool IsShorterOrNull(IOperation value, ILocalSymbol walked) =>
            value.ConstantValue is { HasValue: true, Value: null }
            || (value is IInvocationOperation { TargetMethod: { Name: nameof(System.IO.Path.GetDirectoryName), ReturnType.SpecialType: SpecialType.System_String } method, Arguments: [var path] }
                && WellKnown.IsLibraryType(method.ContainingType, "System.IO.Path")
                && path.Value.Type?.SpecialType == SpecialType.System_String
                && SymbolEqualityComparer.Default.Equals(VariableOf(path.Value), walked));

        // The value the walk leaves in the local differs between the two exits, so nothing outside the loop may read it: not the code
        // after it, a lambda, an alias, or the next pass of an enclosing loop.
        private static bool IsReadOnlyByTheLoop(ILocalSymbol local, ILoopOperation loop)
        {
            IOperation top = loop;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            SyntaxNode? declaration = local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax();
            for (IOperation? outer = loop.Parent; outer is not null; outer = outer.Parent)
            {
                if (outer is ILoopOperation && (declaration is null || !outer.Syntax.Span.Contains(declaration.Span)))
                {
                    return false;
                }
            }

            foreach (IOperation node in top.DescendantsAndSelf())
            {
                if (node is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, local)
                    && (!loop.Syntax.Span.Contains(reference.Syntax.Span) || IsAliasedOrCaptured(reference, loop)))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsAliasedOrCaptured(IOperation reference, ILoopOperation loop)
        {
            if (reference.Parent is IArgumentOperation { Parameter.RefKind: not RefKind.None }
                || reference.Syntax.Parent is Microsoft.CodeAnalysis.CSharp.Syntax.RefExpressionSyntax)
            {
                return true;
            }

            for (IOperation? parent = reference.Parent; parent is not null && parent != loop; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }

        private static IBlockOperation? BlockOf(IOperation root) =>
            root switch
            {
                IMethodBodyOperation method => method.BlockBody ?? method.ExpressionBody,
                IBlockOperation block => block,
                _ => null,
            };

        // The condition's body, read for a walked string that is null, or not null and strictly shorter than a bound that is not null.
        // Only ifs, returns and the tests below are read; anything else that would run ends the reading with "not proven".
        private sealed class Reading
        {
            private readonly IParameterSymbol _walked;
            private readonly IParameterSymbol _bound;
            private readonly ISet<IParameterSymbol> _ordinal;
            private readonly bool _walkedIsNull;

            public Reading(IParameterSymbol walked, IParameterSymbol bound, ISet<IParameterSymbol> ordinal, bool walkedIsNull)
            {
                _walked = walked;
                _bound = bound;
                _ordinal = ordinal;
                _walkedIsNull = walkedIsNull;
            }

            public bool ReturnsFalse(IOperation statement, out bool fallsThrough)
            {
                fallsThrough = true;
                switch (statement)
                {
                    case IBlockOperation block:
                        foreach (IOperation inner in block.Operations)
                        {
                            if (!ReturnsFalse(inner, out fallsThrough))
                            {
                                return false;
                            }

                            if (!fallsThrough)
                            {
                                break;
                            }
                        }

                        return true;
                    case IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } value }:
                        fallsThrough = false;
                        return Truth(value) is (false, true);
                    case IConditionalOperation branch:
                        if (Truth(branch.Condition) is not (bool mayBeTrue, bool mayBeFalse))
                        {
                            return false;
                        }

                        var thenFalls = false;
                        var elseFalls = false;
                        if (mayBeTrue && !ReturnsFalse(branch.WhenTrue, out thenFalls))
                        {
                            return false;
                        }

                        if (mayBeFalse)
                        {
                            elseFalls = true;
                            if (branch.WhenFalse is not null && !ReturnsFalse(branch.WhenFalse, out elseFalls))
                            {
                                return false;
                            }
                        }

                        fallsThrough = thenFalls || elseFalls;
                        return true;
                    default:
                        return false;
                }
            }

            // Apart from Truth, so the closure is only allocated when the stack is low.
            private (bool MayBeTrue, bool MayBeFalse)? TruthOnFreshStack(IOperation test) =>
                Analysis.DeepStack.RunOnSufficientStack(() => Truth(test));

            // Which values the test can have, or null when it is not one that is read.
            private (bool MayBeTrue, bool MayBeFalse)? Truth(IOperation test)
            {
                if (!Analysis.DeepStack.HasSufficientExecutionStack())
                {
                    return TruthOnFreshStack(test);
                }

                IOperation value = FactContext.Unwrap(test);
                if (value.ConstantValue is { HasValue: true, Value: bool constant })
                {
                    return (constant, !constant);
                }

                switch (value)
                {
                    case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, OperatorMethod: null } not:
                        return Truth(not.Operand) is (bool t, bool f) ? (f, t) : null;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd, OperatorMethod: null } and:
                        return Truth(and.LeftOperand) is not (bool andTrue, bool andFalse) ? null
                            : !andTrue ? (false, true)
                            : Truth(and.RightOperand) is (bool secondTrue, bool secondFalse) ? (secondTrue, andFalse || secondFalse) : null;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr, OperatorMethod: null } or:
                        return Truth(or.LeftOperand) is not (bool orTrue, bool orFalse) ? null
                            : !orFalse ? (true, false)
                            : Truth(or.RightOperand) is (bool otherTrue, bool otherFalse) ? (orTrue || otherTrue, otherFalse) : null;
                    case IBinaryOperation comparison when IsLengthOf(comparison.LeftOperand, _walked) && IsLengthOf(comparison.RightOperand, _bound):
                        return _walkedIsNull ? null : OfShorter(comparison.OperatorKind);
                    case IInvocationOperation { TargetMethod.ContainingType.SpecialType: SpecialType.System_String } call
                        when call.TargetMethod.IsStatic || string.Equals(call.TargetMethod.Name, nameof(string.Equals), StringComparison.Ordinal):
                        return TruthOfCall(call);
                    default:
                        return null;
                }
            }

            private (bool MayBeTrue, bool MayBeFalse)? TruthOfCall(IInvocationOperation call)
            {
                IMethodSymbol method = call.TargetMethod;
                ImmutableArray<IArgumentOperation> arguments = call.Arguments;

                // UGG override: UGG7001
                // Why: the 1 is the .NET signature: string.IsNullOrEmpty and string.IsNullOrWhiteSpace take one string.
                if (method.Name is nameof(string.IsNullOrEmpty) or nameof(string.IsNullOrWhiteSpace) && arguments is [var tested])
                {
                    return IsParameter(tested.Value, _walked) ? (true, !_walkedIsNull) : (true, true);
                }

                // UGG override: UGG7001
                // Why: the 2 is the .NET signature: string.Equals compares two strings.
                if (!string.Equals(method.Name, nameof(string.Equals), StringComparison.Ordinal)
                    || !arguments.Where(IsComparison).All(a => IsOrdinalHere(a.Value))
                    || Compared(call) is not [var first, var second, ..]
                    || MayThrowOnItsReceiver(call))
                {
                    return null;
                }

                bool theTwo = (IsParameter(first, _walked) && IsParameter(second, _bound)) || (IsParameter(first, _bound) && IsParameter(second, _walked));
                return theTwo && !_walkedIsNull ? (false, true) : (true, true);
            }

            // An instance call throws on a null receiver: only the bound, and the walked string where it isn't null, are known to be there.
            private bool MayThrowOnItsReceiver(IInvocationOperation call) =>
                call.Instance is { } receiver && !IsParameter(receiver, _bound) && (_walkedIsNull || !IsParameter(receiver, _walked));

            private bool IsOrdinalHere(IOperation value) =>
                value.ConstantValue is { HasValue: true, Value: int number }
                    ? number is (int)StringComparison.Ordinal or (int)StringComparison.OrdinalIgnoreCase
                    : FactContext.Unwrap(value) is IParameterReferenceOperation parameter && _ordinal.Contains(parameter.Parameter);

            private static (bool MayBeTrue, bool MayBeFalse)? OfShorter(BinaryOperatorKind kind) =>
                kind switch
                {
                    BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.NotEquals => (true, false),
                    BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual or BinaryOperatorKind.Equals => (false, true),
                    _ => null,
                };

            private static bool IsParameter(IOperation value, IParameterSymbol parameter) =>
                FactContext.Unwrap(value) is IParameterReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Parameter, parameter);

            private static bool IsLengthOf(IOperation value, IParameterSymbol parameter) =>
                FactContext.Unwrap(value) is IPropertyReferenceOperation { Property: { Name: nameof(string.Length), ContainingType.SpecialType: SpecialType.System_String }, Instance: { } instance }
                && IsParameter(instance, parameter);
        }
    }
}
