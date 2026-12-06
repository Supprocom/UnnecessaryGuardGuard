using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        // Fact 5. A parameter of a method with no unknown callers is the join of the argument at every call.
        private ValueFact ParameterFact(IParameterSymbol parameter)
        {
            if (parameter.RefKind != RefKind.None || parameter.ContainingSymbol is not IMethodSymbol method || !HasNoUnknownCallersCore(method))
            {
                return ValueFact.Top;
            }

            var sites = Index.SitesOf(method);
            ValueFact? joined = null;
            foreach (var site in sites)
            {
                if (OverBudget(_request!))
                {
                    return ValueFact.Top;
                }

                var argument = site.Arguments.FirstOrDefault(a => a.Parameter is { } p && SymbolEqualityComparer.Default.Equals(p.OriginalDefinition, parameter));
                if (argument is null)
                {
                    return ValueFact.Top;
                }

                var fact = ArgumentFact(site, argument);
                if (fact is null)
                {
                    continue;
                }

                joined = joined is null ? fact : joined.Join(fact);
            }

            return joined ?? ValueFact.Top;
        }

        // The fact of an argument at its call; null when the call cannot run.
        private ValueFact? ArgumentFact(CallSite site, IArgumentOperation argument)
        {
            if (site.FunctionRoot is null || site.Function is null)
            {
                return argument.Value.ConstantValue.HasValue
                    ? FactEvaluator.FromConstant(argument.Value.Type, argument.Value.ConstantValue.Value)
                    : ValueFact.Top;
            }

            var facts = MethodFactsOf(site.Function, site.FunctionRoot);
            var state = facts?.FactsBefore(argument.Value);
            if (facts is null || state is null)
            {
                return ValueFact.Top;
            }

            return state.IsBottom ? null : facts.Evaluate(state, argument.Value);
        }

        /// <summary>
        /// True when every call of the method is in this compilation (spec 3, item 5): the rules of the parameter facts.
        /// </summary>
        public bool HasNoUnknownCallers(IMethodSymbol method)
        {
            lock (_gate)
            {
                return HasNoUnknownCallersCore(method.OriginalDefinition);
            }
        }

        /// <summary>The calls, method-group conversions and creations of the whole compilation; built on first use.</summary>
        public CallIndex GetCallIndex()
        {
            lock (_gate)
            {
                return Index;
            }
        }

        private bool HasNoUnknownCallersCore(IMethodSymbol method)
        {
            if (method.MethodKind is not (MethodKind.Ordinary or MethodKind.Constructor or MethodKind.LocalFunction)
                || method.IsOverride
                || method.IsExtern
                || !method.ExplicitInterfaceImplementations.IsEmpty
                || method.ContainingType is not { } owner
                || owner.TypeKind == TypeKind.Interface
                || (_isPackable && FactContext.IsExternallyVisible(method))
                || IsEntryPoint(method)
                || IsAttributeConstructor(method)
                || HasImplicitCalls(method)
                || IsInterfaceImplementation(method)
                || Index.IsEscaped(method))
            {
                return false;
            }

            return true;
        }

        // The runtime calls the entry point.
        private static bool IsEntryPoint(IMethodSymbol method) =>
            method.IsStatic && method.MethodKind == MethodKind.Ordinary && string.Equals(method.Name, "Main", System.StringComparison.Ordinal);

        // Attribute arguments are not operations of any body.
        private static bool IsAttributeConstructor(IMethodSymbol method)
        {
            if (method.MethodKind != MethodKind.Constructor)
            {
                return false;
            }

            for (var type = method.ContainingType; type is not null; type = type.BaseType)
            {
                if (string.Equals(type.ToDisplayString(), "System.Attribute", System.StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        // A constructor with an optional or params parameter may be run by an implicit base() call that no operation shows.
        private static bool HasImplicitCalls(IMethodSymbol method) =>
            method.MethodKind == MethodKind.Constructor && method.Parameters.Any(p => p.IsOptional || p.IsParams);

        private static bool IsInterfaceImplementation(IMethodSymbol method)
        {
            var owner = method.ContainingType;
            foreach (var contract in owner.AllInterfaces)
            {
                foreach (var member in contract.GetMembers().OfType<IMethodSymbol>())
                {
                    if (SymbolEqualityComparer.Default.Equals(owner.FindImplementationForInterfaceMember(member), method))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
