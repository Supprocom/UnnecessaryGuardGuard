using System;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// A call of a throw helper that cannot return where it stands: the facts of the engine at the call leave one of the helper's
    /// throwing conditions no way to be false. The branch that makes such a call throws.
    /// </summary>
    internal static class ImpliedThrows
    {
        private static readonly ConditionalWeakTable<Compilation, UggCompilationState> States = new();

        [ThreadStatic]
        private static bool _asking;

        /// <summary>What this class keeps per thread, for work that goes on on another thread while this one waits.</summary>
        internal struct PerThread
        {
            private bool _wasAsking;

            public static PerThread Capture() => new() { _wasAsking = _asking };

            public readonly void TakeOver() => _asking = _wasAsking;
        }

        /// <summary>Gives this class the facts of the compilation's methods.</summary>
        public static void Register(Compilation compilation, UggCompilationState state) => States.GetValue(compilation, _ => state);

        public static bool Certain(Compilation compilation, IOperation node)
        {
            if (_asking
                || node is not IInvocationOperation call
                || SiteColumnRules.IsCompiledOut(compilation, call)
                || !States.TryGetValue(compilation, out var state)
                || state.Facts.ThrowHelperOf(call.TargetMethod) is not { } helper)
            {
                return false;
            }

            // Solving the caller's facts must not come back here for the same call.
            _asking = true;
            try
            {
                return state.GetSemanticModel(call.Syntax.SyntaxTree).GetEnclosingSymbol(call.Syntax.SpanStart) is IMethodSymbol caller
                    && state.GetOrCreateStrictMethodFacts(caller, FunctionOf(call), new IOperation[] { call }) is { } facts
                    && facts.FactsBefore(call) is { IsBottom: false } before
                    && helper.MustFire(facts, before, call);
            }
            finally
            {
                _asking = false;
            }
        }

        // The body that holds the call: the nearest lambda or local function, else the whole member.
        private static IOperation FunctionOf(IOperation operation)
        {
            var current = operation;
            while (current.Parent is { } parent && current is not (IAnonymousFunctionOperation or ILocalFunctionOperation))
            {
                current = parent;
            }

            return current;
        }
    }
}
