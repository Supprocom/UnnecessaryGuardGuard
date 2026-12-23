using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<IMethodSymbol, Tracked<bool>> _argumentPicks = new(SymbolEqualityComparer.Default);

        /// <summary>
        /// True when every return of the method hands back its first parameter, its second, or NaN: its result is then never above
        /// a bound that both are within. Read through the calls it forwards its own parameters to.
        /// </summary>
        public bool IsArgumentPick(IMethodSymbol method)
        {
            Tracked<bool> tracked = _argumentPicks.GetOrAdd(method.OriginalDefinition, TrackIsArgumentPick);
            Footprint.Current?.Add(tracked.Reads);
            return tracked.Value;
        }

        private Tracked<bool> TrackIsArgumentPick(IMethodSymbol method)
        {
            using Footprint.Recording recording = Footprint.Record(out Footprint reads);
            return new Tracked<bool>(Read(this, method, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)), reads);
        }

        private static bool Read(CompilationFacts compilation, IMethodSymbol method, HashSet<IMethodSymbol> inProgress)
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
                    case IAssignmentOperation or IIncrementOrDecrementOperation when WriteTargets.AssignedBy(node).Any(static target => target is IParameterReferenceOperation):
                    case IArgumentOperation { Parameter.RefKind: not RefKind.None, Value: IParameterReferenceOperation }:
                    case IAnonymousFunctionOperation or ILocalFunctionOperation:
                        return false;
                    case IReturnOperation { ReturnedValue: { } value }:
                        returns++;
                        if (!Picks(compilation, value, inProgress))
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

        private static bool Picks(CompilationFacts compilation, IOperation value, HashSet<IMethodSymbol> inProgress)
        {
            IOperation core = FactContext.Unwrap(value);
            if (core.ConstantValue is { HasValue: true, Value: float.NaN or double.NaN })
            {
                return true;
            }

            // UGG override: UGG7001
            // Why: the 2 is the pick that is modelled: one of a left and a right operand, as Math.Min and Math.Max. A pick among three or more arguments is not read yet, a limit of UGG.
            switch (core)
            {
                case IParameterReferenceOperation:
                    return true;
                case IConditionalOperation { WhenFalse: { } whenFalse } conditional:
                    return Picks(compilation, conditional.WhenTrue, inProgress) && Picks(compilation, whenFalse, inProgress);
                case IInvocationOperation call when IsNaNFromBits(compilation, call):
                    return true;
                case IInvocationOperation { Arguments: [var left, var right] } call:
                    return FactContext.Unwrap(left.Value) is IParameterReferenceOperation
                        && FactContext.Unwrap(right.Value) is IParameterReferenceOperation
                        && ((FactCalls.IsMathType(call.TargetMethod.ContainingType)
                                && (FactCalls.NameIs(call.TargetMethod.Name, "Min") || FactCalls.NameIs(call.TargetMethod.Name, "Max")))
                            || Read(compilation, call.TargetMethod.OriginalDefinition, inProgress));
                default:
                    return false;
            }
        }

        // A call with constants only whose result the facts of the callee give as NaN (a NaN written by its bit pattern).
        private static bool IsNaNFromBits(CompilationFacts compilation, IInvocationOperation call) =>
            FactTypes.FamilyOf(call.Type) == FactFamily.Float
            && call.Arguments.All(static argument => argument.Value.ConstantValue.HasValue)
            && compilation.ReturnFactOfCall(
                call.TargetMethod,
                call.Arguments.Select(static argument => FactEvaluator.FromConstant(argument.Value.Type, argument.Value.ConstantValue.Value)).ToImmutableArray()) is { } returned
            && returned.Floats == FloatClass.NaN;
    }
}
