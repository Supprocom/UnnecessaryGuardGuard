using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Contracts
{
    /// <summary>
    /// UGG6003: a <c>PropagatesNonFinite</c> parameter of a method with a body. The parameter is assumed non-finite and the
    /// others as declared; every return must then be non-finite, through the operation table.
    /// </summary>
    internal static class NonFiniteProof
    {
        public static void Run(UggCompilationState state, IMethodSymbol method, IOperation block, Action<Diagnostic> report)
        {
            // UGG override: UGG3105
            // Why: a method without a body has no return to prove.
            if (method.IsExtern || method.IsAbstract)
            {
                return;
            }

            foreach (var parameter in method.Parameters)
            {
                if (!RequiresNonFinitePropagation(state, method, parameter) || WhyNotProven(state, method, block, parameter, out bool stoppedAtLimit, out IOperation? unproven) is not { } reason)
                {
                    continue;
                }

                if (unproven is not null && state.Facts.HelperChainPassesDepth(unproven, block))
                {
                    stoppedAtLimit = true;
                    reason += "; " + HelperDepthReason(state.Facts);
                    DialHits.Note(DialKind.CrossMethodDepth, method.DeclarationsIn(state.Compilation).FirstOrDefault()?.GetSyntax());
                }

                if (stoppedAtLimit)
                {
                    var props = System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.UnprovenMaybe, "true");
                    var infoMessage = $"'{parameter.Name}' is marked PropagatesNonFinite, and UGG stopped at its analysis budget before proving non-finite propagation in '{method.Name}' ({reason}); consider verifying non-finite propagation.";
                    state.Sink.Report(
                        Diagnostic.Create(UggDescriptors.For(DiagnosticIds.PropagatesNonFiniteUnproven, DiagnosticSeverity.Info), method.Locations[0], props, infoMessage),
                        report);
                    continue;
                }

                var message = $"'{parameter.Name}' is marked PropagatesNonFinite, but the body of '{method.Name}' does not prove that a non-finite '{parameter.Name}' gives a non-finite result ({reason}).";
                state.Sink.Report(Diagnostic.Create(UggDescriptors.PropagatesNonFiniteUnproven, method.Locations[0], message), report);
            }
        }

        internal static string HelperDepthReason(CompilationFacts facts) =>
            "the cross-method depth cap was reached (setting ugg_limit_cross_method_depth = " + facts.MaxDepth.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")";

        private static bool RequiresNonFinitePropagation(UggCompilationState state, IMethodSymbol method, IParameterSymbol parameter) =>
            InterfaceImplementations.CalledThrough(state.Compilation, method).Any(member =>
                parameter.Ordinal < member.Parameters.Length
                && member.Parameters[parameter.Ordinal].OriginalDefinition is { } there
                && state.Facts.ContractVisible(there)
                && Contract.Of(there) is { PropagatesNonFinite: true });

        private static string? WhyNotProven(UggCompilationState state, IMethodSymbol method, IOperation block, IParameterSymbol parameter, out bool stoppedAtLimit, out IOperation? unproven)
        {
            stoppedAtLimit = false;
            unproven = null;
            if (FactTypes.FamilyOf(method.ReturnType) != FactFamily.Float)
            {
                return "the result is not a float";
            }

            var root = block;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            var seeds = new AssumedParameter(state.Facts, method, parameter);
            var facts = MethodFacts.Create(method, root, state.Build.IsPackable, seeds);
            if (facts is null)
            {
                stoppedAtLimit = true;
                return "no flow graph";
            }

            if (!facts.Converged)
            {
                stoppedAtLimit = true;
                return "flow iteration did not converge";
            }

            foreach (var returned in block.DescendantsAndSelf().OfType<IReturnOperation>())
            {
                if (returned.Kind != OperationKind.Return || returned.ReturnedValue is not { } value || IsInsideFunction(returned))
                {
                    continue;
                }

                var before = facts.FactsBefore(value);
                if (before is null)
                {
                    stoppedAtLimit = true;
                    return "a return is not in the flow graph";
                }

                if (!before.IsBottom && facts.Evaluate(before, value).Floats is var floats && !floats.Intersect(FloatClass.Finite).IsEmpty)
                {
                    stoppedAtLimit = facts.Cuts != DialCuts.None;
                    string cutSuffix = facts.Cuts == DialCuts.None ? string.Empty : "; " + DialCutNames.Describe(facts.Cuts);
                    unproven = value;
                    return "a return can be " + floats + cutSuffix;
                }
            }

            return null;
        }

        private static bool IsInsideFunction(IOperation operation)
        {
            for (var parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The facts for the proof: the parameter is non-finite, the method's other parameters are as declared.</summary>
        private sealed class AssumedParameter : ISymbolFacts
        {
            private readonly ISymbolFacts _inner;
            private readonly IMethodSymbol _method;
            private readonly IParameterSymbol _assumed;

            public System.Action<ClassOne.ProofReason>? ProofObserver => _inner.ProofObserver;

            public Facts.CrossMethod.CompilationFacts? UnderlyingCompilationFacts => _inner.UnderlyingCompilationFacts;

            public bool SeedsFields => _inner.SeedsFields;

            public AssumedParameter(ISymbolFacts inner, IMethodSymbol method, IParameterSymbol assumed)
            {
                _inner = inner;
                _method = method;
                _assumed = assumed;
            }

            public ValueFact FactOf(ISymbol symbol)
            {
                if (symbol is IParameterSymbol parameter && SymbolEqualityComparer.Default.Equals(parameter.ContainingSymbol, _method))
                {
                    return SymbolEqualityComparer.Default.Equals(parameter, _assumed) ? ValueFact.Top.WithFloats(FloatClass.NonFinite) : ValueFact.Top;
                }

                return _inner.FactOf(symbol);
            }

            public DialCuts CutsOfFact(ISymbol symbol) =>
                symbol is IParameterSymbol parameter && SymbolEqualityComparer.Default.Equals(parameter.ContainingSymbol, _method)
                    ? DialCuts.None
                    : _inner.CutsOfFact(symbol);

            public bool IsPure(IMethodSymbol method) => _inner.IsPure(method);

            public DialCuts CutsOfPure(IMethodSymbol method) => _inner.CutsOfPure(method);

            public ValueFact ElementFactOf(ISymbol symbol) => _inner.ElementFactOf(symbol);

            public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member) => _inner.MemberFactOf(parameter, member);

            public ValueFact? ReturnFactOfCall(IMethodSymbol method, System.Collections.Immutable.ImmutableArray<ValueFact> arguments) => _inner.ReturnFactOfCall(method, arguments);

            public bool IsShared(IFieldSymbol field) => _inner.IsShared(field);

            public bool PropagatesNonFinite(IParameterSymbol parameter) => _inner.PropagatesNonFinite(parameter);

            public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => _inner.ThrowHelperOf(method);

            public Microsoft.CodeAnalysis.IOperation? ForwardedReturnOf(IMethodSymbol method) => _inner.ForwardedReturnOf(method);
        }
    }
}
