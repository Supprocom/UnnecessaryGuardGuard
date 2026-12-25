using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// A comparison with a limit whose result travels before it is tested: handed to a call, returned, kept in a variable, or turned
    /// into an entry of a list or a returned value that is there only when the limit was passed. It is followed to where it is tested,
    /// and the question there is the one every limit gets: does that side throw, log or print.
    /// </summary>
    internal sealed partial class TracedLimits
    {
        private enum Sign
        {
            // A true or false that answers the comparison.
            Answer,

            // A value that is there, and not null, only when the limit was passed.
            Present,

            // A collection that holds something only when the limit was passed.
            Filled,
        }

        // Past: for an answer, its value when the limit was passed; null where one comparison alone doesn't say which that is.
        private readonly record struct Signal(Sign Sign, bool? Past = null, BinaryOperatorKind Kind = BinaryOperatorKind.Equals);

        // The value of a test made of an upper and a lower bound, past them: false for "and" (inside), true for "or" (outside).
        private static bool? PastOf(IOperation limit, IOperation test)
        {
            bool? past = null;
            for (var node = limit; node.Parent is { } parent && !ReferenceEquals(node, test); node = parent)
            {
                past = parent switch
                {
                    IBinaryPatternOperation both => both.OperatorKind != BinaryOperatorKind.And,
                    INegatedPatternOperation => !past,
                    _ => past,
                };
            }

            return past;
        }

        // Follows a value that says the limit was passed, to a throw, a log or a print.
        private bool Tells(IOperation value, Signal signal, HashSet<ISymbol> followed)
        {
            var current = value;
            while (current.Parent is { } parent)
            {
                // `.Any(x => ..)`: the answer of the predicate is the answer of the call that asks it.
                if (signal.Sign == Sign.Answer && QuantifierOver(current) is { } asked)
                {
                    current = asked;
                    continue;
                }

                switch (parent)
                {
                    case ISwitchExpressionArmOperation arm when ReferenceEquals(arm.Guard, current):
                        return signal.Sign == Sign.Answer && GuardTells(arm, signal.Past);
                    case IConversionOperation or IParenthesizedOperation or ISwitchExpressionArmOperation or ISwitchExpressionOperation
                        or IInterpolationOperation or IInterpolatedStringOperation:
                        break;
                    case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } when signal.Sign == Sign.Answer:
                        signal = signal with { Past = !signal.Past, Kind = Negated(signal.Kind) };
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } logical
                        when signal.Sign == Sign.Answer:
                        if (signal.Past is null && logical.LeftOperand is IBinaryOperation left && logical.RightOperand is IBinaryOperation right
                            && IsComparison(left.OperatorKind) && IsComparison(right.OperatorKind))
                        {
                            signal = signal with { Past = logical.OperatorKind == BinaryOperatorKind.ConditionalOr };
                        }

                        break;
                    case IBinaryOperation comparison when signal.Sign == Sign.Present && IsComparison(comparison.OperatorKind)
                        && (ConstantReads.IsNull(ValidityTests.StripConversions(comparison.LeftOperand) ?? comparison.LeftOperand)
                            || ConstantReads.IsNull(ValidityTests.StripConversions(comparison.RightOperand) ?? comparison.RightOperand)):
                        signal = new Signal(Sign.Answer, comparison.OperatorKind == BinaryOperatorKind.NotEquals);
                        break;
                    case IBinaryOperation text when signal.Sign != Sign.Answer && text.Type?.SpecialType == SpecialType.System_String:
                        break;
                    // How many it holds, compared with none.
                    case IPropertyReferenceOperation { Parent: IBinaryOperation counted } when signal.Sign == Sign.Filled
                        && counted.RightOperand.ConstantValue is { HasValue: true, Value: 0 }:
                        signal = new Signal(Sign.Answer, counted.OperatorKind != BinaryOperatorKind.Equals);
                        current = counted;
                        continue;
                    case IIsPatternOperation test when signal.Sign != Sign.Answer:
                        signal = new Signal(Sign.Answer, !IsNullPattern(test.Pattern));
                        break;
                    case IConditionalOperation conditional when ReferenceEquals(conditional.Condition, current):
                        return signal.Sign == Sign.Answer && ArmTells(conditional, signal, followed);
                    case IConditionalOperation:
                        break;
                    case IThrowOperation:
                        return true;
                    case IForEachLoopOperation each when signal.Sign == Sign.Filled && ReferenceEquals(each.Collection, current):
                        return Traces(ImmutableArray.Create(each.Body));
                    case IReturnOperation { Kind: OperationKind.Return }:
                        return CallersTell(current, signal, followed);
                    case IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator }:
                        return ReadsTell(declarator.Symbol, signal, followed);
                    case ISimpleAssignmentOperation write when ReferenceEquals(write.Value, current):
                        return write.Target switch
                        {
                            ILocalReferenceOperation local => ReadsTell(local.Local, signal, followed),
                            IFieldReferenceOperation field => ReadsTell(field.Field, signal, followed),
                            _ => false,
                        };
                    case IArgumentOperation argument:
                        return ArgumentTells(argument, signal, followed);
                    case IObjectCreationOperation when signal.Sign != Sign.Answer:
                        break;
                    default:
                        return false;
                }

                current = parent;
            }

            return false;
        }

        private static bool IsNullPattern(IPatternOperation pattern) => pattern switch
        {
            IConstantPatternOperation constant => ConstantReads.IsNull(ValidityTests.StripConversions(constant.Value) ?? constant.Value),
            INegatedPatternOperation negated => !IsNullPattern(negated.Pattern),
            _ => false,
        };

        private bool ArgumentTells(IArgumentOperation argument, Signal signal, HashSet<ISymbol> followed)
        {
            var (call, method) = argument.Parent switch
            {
                IInvocationOperation invoked => ((IOperation)invoked, invoked.TargetMethod),
                IObjectCreationOperation { Constructor: { } constructor } made => (made, constructor),
                _ => (null, null),
            };
            if (call is null || method is null)
            {
                return false;
            }

            if (signal.Sign != Sign.Answer && call is IInvocationOperation sink
                && (SiteColumnRules.IsLogging(Compilation, sink) || SiteColumnRules.IsThrowing(Compilation, sink)
                    || Traces(ImmutableArray.Create<IOperation>(sink))))
            {
                return true;
            }

            if (!method.DeclaringSyntaxReferences.IsEmpty)
            {
                return argument.Parameter is { } held && ReadsTell(held.OriginalDefinition, signal, followed);
            }

            // A library call or an exception that takes the value in hands it on in what it makes.
            return signal.Sign != Sign.Answer && Tells(call, signal, followed);
        }

        private bool ReadsTell(ISymbol symbol, Signal signal, HashSet<ISymbol> followed) =>
            followed.Add(symbol) && UsesOf(symbol.OriginalDefinition).Any(use => Tells(use.Use, signal, followed));

        // The method hands the value to whoever calls it: each caller has to test it, and there has to be one.
        private bool CallersTell(IOperation returned, Signal signal, HashSet<ISymbol> followed)
        {
            for (var up = returned.Parent; up is not null; up = up.Parent)
            {
                if (up is IAnonymousFunctionOperation)
                {
                    return false;
                }
            }

            if (MethodOf(returned) is not { } method || !followed.Add(method))
            {
                return false;
            }

            var calls = CallsOf(method).ToList();
            return calls.Count > 0 && calls.TrueForAll(call => Tells(call, signal, followed));
        }

        private IMethodSymbol? MethodOf(IOperation operation) =>
            _state.GetSemanticModel(operation.Syntax.SyntaxTree).GetEnclosingSymbol(operation.Syntax.SpanStart) as IMethodSymbol;

        private IEnumerable<IInvocationOperation> CallsOf(IMethodSymbol method)
        {
            if (!ProgramIndex.Of(Compilation).Names.TryGetValue(method.Name, out var names))
            {
                yield break;
            }

            foreach (var name in names.Where(name => _state.IsAnalyzed(name.SyntaxTree)))
            {
                SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, name) ? access : name;
                if (node.Parent is InvocationExpressionSyntax invocation && ReferenceEquals(invocation.Expression, node)
                    && _state.GetSemanticModel(name.SyntaxTree).GetOperation(invocation) is IInvocationOperation call
                    && SymbolEqualityComparer.Default.Equals(call.TargetMethod.OriginalDefinition, method.OriginalDefinition))
                {
                    yield return call;
                }
            }
        }

        // The tested side: it throws, logs or prints, or it leaves an entry or a value that says so to whoever reads it.
        private bool ArmTells(IConditionalOperation conditional, Signal signal, HashSet<ISymbol> followed)
        {
            var arm = ArmOf(conditional, signal.Past);
            return TracesBranch(conditional, arm) || Carries(conditional, arm, followed);
        }

        // `x when bound => ..`: the arm traces, or the bound is what keeps the value in the arm and the arm for all else traces.
        private bool GuardTells(ISwitchExpressionArmOperation arm, bool? past) =>
            (past != false && Traces(ImmutableArray.Create(arm.Value)))
            || (past != true && arm.Parent is ISwitchExpressionOperation choice
                && choice.Arms.Any(other => other is { Guard: null, Pattern: IDiscardPatternOperation } && Traces(ImmutableArray.Create(other.Value))));

        // The side past the limit; where the comparison doesn't say, the one that leaves, or the only one there is.
        private static bool ArmOf(IConditionalOperation conditional, bool? past) =>
            past ?? (conditional.WhenFalse is null || Diverts(conditional.WhenTrue) || !Diverts(conditional.WhenFalse));

        private bool Carries(IConditionalOperation conditional, bool arm, HashSet<ISymbol> followed)
        {
            if ((arm ? conditional.WhenTrue : conditional.WhenFalse) is not { } branch)
            {
                return false;
            }

            // `passed ? violation : null`: the value is there only past the limit.
            if (conditional.Syntax is ConditionalExpressionSyntax)
            {
                var other = arm ? conditional.WhenFalse : conditional.WhenTrue;
                return other is not null && ConstantReads.IsNull(ValidityTests.StripConversions(other) ?? other)
                    && Tells(conditional, new Signal(Sign.Present), followed);
            }

            foreach (var node in branch.DescendantsAndSelf())
            {
                if (node is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } value }
                    && !ConstantReads.IsNull(ValidityTests.StripConversions(value) ?? value)
                    && ReturnsNullElsewhere(node)
                    && CallersTell(node, new Signal(Sign.Present), followed))
                {
                    return true;
                }

                if (node is IInvocationOperation call && (AddedTo(call) is { } list ? Holds(list, call, followed) : AddsThrough(call, followed)))
                {
                    return true;
                }
            }

            return false;
        }

        private bool ReturnsNullElsewhere(IOperation returned)
        {
            var root = returned;
            while (root.Parent is { } parent and not ILocalFunctionOperation)
            {
                root = parent;
            }

            return root.DescendantsAndSelf().Any(node =>
                node is IReturnOperation { ReturnedValue: { } value } && ConstantReads.IsNull(ValidityTests.StripConversions(value) ?? value));
        }

        // The collection a call adds one item to: its Add, by the interface it implements.
        private IOperation? AddedTo(IInvocationOperation call) =>
            call.TargetMethod is { ReturnsVoid: true, Parameters.Length: 1 } method && call.Instance is { } list
                && WellKnown.ImplementsSdkInterface(Compilation, method, "System.Collections.Generic.ICollection`1")
                ? list
                : null;

        private bool Holds(IOperation list, IOperation at, HashSet<ISymbol> followed)
        {
            switch (list)
            {
                case IParameterReferenceOperation { Parameter: { ContainingSymbol: IMethodSymbol owner } parameter }:
                    return followed.Add(parameter) && CallsOf(owner).Any(call =>
                        call.Arguments.FirstOrDefault(argument => argument.Parameter?.Ordinal == parameter.Ordinal) is { } given
                        && Holds(given.Value, call, followed));
                case ILocalReferenceOperation local:
                    return ReadsTell(local.Local, new Signal(Sign.Filled), followed);
                case IFieldReferenceOperation field:
                    return ReadsTell(field.Field, new Signal(Sign.Filled), followed);
                default:
                    return false;
            }
        }

        // A helper of this source that adds to a list: its own, one it captured, or one it was given here.
        private bool AddsThrough(IInvocationOperation call, HashSet<ISymbol> followed)
        {
            var method = call.TargetMethod.OriginalDefinition;
            if (!SiteColumnRules.CanInspectHelperBody(Compilation, method, out var body) || body is null || !followed.Add(method))
            {
                return false;
            }

            foreach (var added in SiteColumnRules.Nodes(body).OfType<IInvocationOperation>())
            {
                if (AddedTo(added) is not { } list)
                {
                    continue;
                }

                var target = list is IParameterReferenceOperation { Parameter: { } parameter }
                    && SymbolEqualityComparer.Default.Equals(parameter.ContainingSymbol.OriginalDefinition, method)
                        ? call.Arguments.FirstOrDefault(argument => argument.Parameter?.Ordinal == parameter.Ordinal)?.Value
                        : list;
                if (target is not null && Holds(target, call, followed))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
