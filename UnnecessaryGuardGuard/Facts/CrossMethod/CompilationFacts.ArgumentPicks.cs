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
        /// True when every return of the method hands back one of its parameters, or NaN: its result is then never above a bound
        /// that all of them are within. Read through the calls it forwards its own parameters to.
        /// </summary>
        public bool IsArgumentPick(IMethodSymbol method)
        {
            Tracked<bool> tracked = _argumentPicks.GetOrAdd(method.OriginalDefinition, TrackIsArgumentPick);
            Footprint.Use(tracked.Reads);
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
                || method.Parameters.IsEmpty
                || !method.Parameters.All(parameter => parameter.RefKind == RefKind.None && SymbolEqualityComparer.Default.Equals(parameter.Type, method.ReturnType))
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

        // Apart from Picks, so the closure is only allocated when the stack is low.
        private static bool PicksOnFreshStack(CompilationFacts compilation, IOperation value, HashSet<IMethodSymbol> inProgress) =>
            Analysis.DeepStack.RunOnSufficientStack(() => Picks(compilation, value, inProgress));

        private static bool Picks(CompilationFacts compilation, IOperation value, HashSet<IMethodSymbol> inProgress)
        {
            if (!Analysis.DeepStack.HasSufficientExecutionStack())
            {
                return PicksOnFreshStack(compilation, value, inProgress);
            }

            IOperation core = FactContext.Unwrap(value);
            if (core.ConstantValue is { HasValue: true, Value: float.NaN or double.NaN })
            {
                return true;
            }

            return core switch
            {
                IParameterReferenceOperation => true,
                IConditionalOperation { WhenFalse: { } whenFalse } conditional =>
                    Picks(compilation, conditional.WhenTrue, inProgress) && Picks(compilation, whenFalse, inProgress),
                IInvocationOperation call when IsNaNFromBits(compilation, call) => true,
                IInvocationOperation call =>
                    call.Arguments.All(argument => Picks(compilation, argument.Value, inProgress))
                    && ((FactCalls.IsMathType(call.TargetMethod.ContainingType)
                            && (FactCalls.NameIs(call.TargetMethod.Name, "Min") || FactCalls.NameIs(call.TargetMethod.Name, "Max")))
                        || Read(compilation, call.TargetMethod.OriginalDefinition, inProgress)),
                _ => false,
            };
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
