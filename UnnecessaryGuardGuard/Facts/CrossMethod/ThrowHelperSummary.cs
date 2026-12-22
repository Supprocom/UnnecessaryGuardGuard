using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// A method of the compilation whose body is only tests that throw: <c>if (C1) throw ...; if (C2) throw ...;</c>.
    /// It never returns when one of the conditions holds, so a call of it is a guard of kind refuse (spec section 15).
    /// The conditions are written over the method's parameters; a call's fire condition is them with the arguments
    /// substituted.
    /// </summary>
    internal sealed class ThrowHelperSummary
    {
        private readonly Lazy<Tracked<(MethodFacts? Facts, ImmutableArray<ValueFact> ParameterDefaults)>> _facts;
        private readonly TrackedValue[] _parameterKeys;

        public ThrowHelperSummary(
            IMethodSymbol method,
            ImmutableArray<IOperation> conditions,
            ITypeSymbol? exceptionType,
            Lazy<Tracked<(MethodFacts? Facts, ImmutableArray<ValueFact> ParameterDefaults)>> facts)
        {
            Method = method;
            Conditions = conditions;
            ExceptionType = exceptionType;
            _facts = facts;
            _parameterKeys = new TrackedValue[method.Parameters.Length];
            for (int i = 0; i < _parameterKeys.Length; i++)
            {
                _parameterKeys[i] = TrackedValue.ForParameter(method.Parameters[i]);
            }
        }

        /// <summary>The helper.</summary>
        public IMethodSymbol Method { get; }

        /// <summary>The condition of each test, in order, as operations of the helper's body.</summary>
        public ImmutableArray<IOperation> Conditions { get; }

        /// <summary>The exception the helper throws when all its tests throw the same type; otherwise null.</summary>
        public ITypeSymbol? ExceptionType { get; }

        /// <summary>
        /// True unless the call can be shown never to throw: the arguments' facts in the caller's state are put on the
        /// helper's parameters, and every condition is assumed true. A condition no value satisfies cannot fire.
        /// </summary>
        public bool CanFire(MethodFacts callerFacts, FactState callerState, IInvocationOperation call)
        {
            for (int index = 0; index < Conditions.Length; index++)
            {
                if (CanFireCondition(index, callerFacts, callerState, call))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>As <see cref="CanFire"/>, for the one condition at <paramref name="index"/>.</summary>
        public bool CanFireCondition(int index, MethodFacts callerFacts, FactState callerState, IInvocationOperation call)
        {
            Tracked<(MethodFacts? Facts, ImmutableArray<ValueFact> ParameterDefaults)> tracked = _facts.Value;
            Footprint.Current?.Add(tracked.Reads);
            MethodFacts? helper = tracked.Value.Facts;
            if (helper is null || callerState.IsBottom)
            {
                return true;
            }

            ImmutableArray<ValueFact> defaults = tracked.Value.ParameterDefaults;
            FactState state = helper.EntryState;
            foreach (IArgumentOperation argument in call.Arguments)
            {
                if (argument.Parameter is { RefKind: RefKind.None } parameter && parameter.Ordinal < _parameterKeys.Length)
                {
                    TrackedValue key = _parameterKeys[parameter.Ordinal];
                    ValueFact defaultFact = defaults[parameter.Ordinal];
                    ValueFact value = callerFacts.Evaluate(callerState, argument.Value);
                    state = state.WithPrecheckedDefault(key, value.Meet(defaultFact), defaultFact);
                }
            }

            return !state.IsBottom && !helper.AssumeIsolated(state, Conditions[index], truth: true).IsBottom;
        }
    }
}
