using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using System.Linq;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>
    /// The one exception of spec 6: a parameter whose type is fixed by a member or delegate type declared in an assembly
    /// that is neither this compilation's nor one of the build's project references may be read.
    /// </summary>
    internal sealed class ForeignSignatures
    {
        private readonly UggCompilationState _state;
        private readonly Carriers _carriers;

        public ForeignSignatures(UggCompilationState state, Carriers carriers)
        {
            _state = state;
            _carriers = carriers;
        }

        /// <summary>True when <paramref name="value"/> is a plain read of a parameter whose type a foreign signature fixes.</summary>
        public bool IsForeignParameter(IOperation? value)
        {
            if (value is not IParameterReferenceOperation reference)
            {
                return false;
            }

            var parameter = reference.Parameter;
            if (parameter.ContainingSymbol is not IMethodSymbol method)
            {
                return false;
            }

            if (method.MethodKind == MethodKind.AnonymousFunction)
            {
                return IsFixedByDelegate(reference, method, parameter.Ordinal);
            }

            return IsFixedByOverride(method, parameter.Ordinal) || IsFixedByInterface(method, parameter.Ordinal);
        }

        private bool IsFixedByOverride(IMethodSymbol method, int ordinal)
        {
            for (var overridden = method.OverriddenMethod; overridden is not null; overridden = overridden.OverriddenMethod)
            {
                if (IsForeign(overridden.ContainingAssembly) && FixesParameter(overridden, ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsFixedByInterface(IMethodSymbol method, int ordinal)
        {
            if (method.ExplicitInterfaceImplementations.Any(explicitImplementation => IsForeign(explicitImplementation.ContainingAssembly) && FixesParameter(explicitImplementation, ordinal)))
            {
                return true;
            }

            var type = method.ContainingType;
            if (type is null)
            {
                return false;
            }

            return type.AllInterfaces
                .Where(contract => IsForeign(contract.ContainingAssembly))
                .SelectMany(contract => contract.GetMembers().OfType<IMethodSymbol>())
                .Any(contractMethod => FixesParameter(contractMethod, ordinal)
                    && SymbolEqualityComparer.Default.Equals(type.FindImplementationForInterfaceMember(contractMethod), method));
        }

        private bool IsFixedByDelegate(IOperation reference, IMethodSymbol lambda, int ordinal)
        {
            for (var current = reference.Parent; current is not null; current = current.Parent)
            {
                if (current is not IAnonymousFunctionOperation function || !SymbolEqualityComparer.Default.Equals(function.Symbol, lambda))
                {
                    continue;
                }

                var delegateType = function.Parent switch
                {
                    IDelegateCreationOperation creation => creation.Type,
                    IConversionOperation conversion => conversion.Type,
                    _ => null,
                };

                return delegateType is INamedTypeSymbol { TypeKind: TypeKind.Delegate, DelegateInvokeMethod: { } invoke }
                    && IsForeign(delegateType.ContainingAssembly)
                    && FixesParameter(invoke, ordinal);
            }

            return false;
        }

        /// <summary>The signature itself, not a type argument chosen by the user, names a carrier type at this position.</summary>
        private bool FixesParameter(IMethodSymbol declared, int ordinal)
        {
            var parameters = declared.OriginalDefinition.Parameters;
            return ordinal >= 0 && ordinal < parameters.Length && _carriers.Classify(parameters[ordinal].Type) != CarrierKind.None;
        }

        private bool IsForeign(IAssemblySymbol? assembly) =>
            assembly is not null
            && !SymbolEqualityComparer.Default.Equals(assembly, _state.Compilation.Assembly)
            && !_state.Build.ProjectReferenceAssemblies.Contains(assembly.Name);
    }
}
