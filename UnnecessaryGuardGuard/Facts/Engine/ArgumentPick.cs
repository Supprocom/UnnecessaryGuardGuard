using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.CrossMethod;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// A method of two numbers whose every return hands back one of them, or NaN: its result is never above a bound that both are
    /// within. Read from every return of its body, through the calls it forwards its own parameters to.
    /// </summary>
    internal static class ArgumentPick
    {
        private static readonly ConditionalWeakTable<CompilationFacts, ConcurrentDictionary<IMethodSymbol, bool>> Cache = new();

        /// <summary>True when the method returns only its first parameter, its second, or NaN.</summary>
        public static bool Is(FactContext context, IMethodSymbol method) =>
            context.CompilationFacts is { } compilation
            && Cache.GetValue(compilation, static _ => new ConcurrentDictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default))
                .GetOrAdd(method.OriginalDefinition, target => Read(context, compilation, target, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)));

        private static bool Read(FactContext context, CompilationFacts compilation, IMethodSymbol method, HashSet<IMethodSymbol> inProgress)
        {
            if (!method.IsStatic
                || method.Parameters is not [{ RefKind: RefKind.None } first, { RefKind: RefKind.None } second]
                || !SymbolEqualityComparer.Default.Equals(first.Type, method.ReturnType)
                || !SymbolEqualityComparer.Default.Equals(second.Type, method.ReturnType)
                || compilation.BodyRootOf(method) is not { } body
                || compilation.RemovedConditionsIn(body) is not null)
            {
                return false;
            }

            // A recursive call hands back what some return outside the cycle does.
            if (!inProgress.Add(method))
            {
                return true;
            }

            var returns = 0;
            foreach (IOperation node in body.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IAssignmentOperation { Target: IParameterReferenceOperation }:
                    case IIncrementOrDecrementOperation { Target: IParameterReferenceOperation }:
                    case IArgumentOperation { Parameter.RefKind: not RefKind.None, Value: IParameterReferenceOperation }:
                    case IAnonymousFunctionOperation or ILocalFunctionOperation:
                        return false;
                    case IReturnOperation { ReturnedValue: { } value }:
                        returns++;
                        if (!Picks(context, compilation, value, inProgress))
                        {
                            return false;
                        }

                        break;
                    default:
                        break;
                }
            }

            return returns > 0;
        }

        private static bool Picks(FactContext context, CompilationFacts compilation, IOperation value, HashSet<IMethodSymbol> inProgress)
        {
            IOperation core = FactContext.Unwrap(value);
            if (core.ConstantValue is { HasValue: true, Value: float.NaN or double.NaN })
            {
                return true;
            }

            switch (core)
            {
                case IParameterReferenceOperation:
                    return true;
                case IConditionalOperation { WhenFalse: { } whenFalse } conditional:
                    return Picks(context, compilation, conditional.WhenTrue, inProgress) && Picks(context, compilation, whenFalse, inProgress);
                case IInvocationOperation call when IsNaNFromBits(context, call):
                    return true;
                case IInvocationOperation { Arguments: [var left, var right] } call:
                    return FactContext.Unwrap(left.Value) is IParameterReferenceOperation
                        && FactContext.Unwrap(right.Value) is IParameterReferenceOperation
                        && ((FactCalls.IsMathType(call.TargetMethod.ContainingType)
                                && (FactCalls.NameIs(call.TargetMethod.Name, "Min") || FactCalls.NameIs(call.TargetMethod.Name, "Max")))
                            || Read(context, compilation, call.TargetMethod.OriginalDefinition, inProgress));
                default:
                    return false;
            }
        }

        // A call with constants only whose result the facts of the callee give as NaN (a NaN written by its bit pattern).
        private static bool IsNaNFromBits(FactContext context, IInvocationOperation call) =>
            FactTypes.FamilyOf(call.Type) == FactFamily.Float
            && call.Arguments.All(static argument => argument.Value.ConstantValue.HasValue)
            && context.SymbolFacts.ReturnFactOfCall(
                call.TargetMethod,
                call.Arguments.Select(static argument => FactEvaluator.FromConstant(argument.Value.Type, argument.Value.ConstantValue.Value)).ToImmutableArray()) is { } returned
            && returned.Floats == FloatClass.NaN;
    }
}
