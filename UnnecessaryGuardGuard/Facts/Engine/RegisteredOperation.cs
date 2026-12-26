using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// Roslyn documents that an action given to RegisterOperationAction runs only for operations of the registered kinds. So in a lambda
    /// that is used only for one such registration, <c>context.Operation</c> is non-null and implements the documented interface of one of
    /// those kinds.
    /// </summary>
    internal static class RegisteredOperation
    {
        /// <summary>
        /// The documented interface of every kind <paramref name="value"/> can be when it is the operation of a registered action's
        /// context; null when it is not, or when a registered kind has no interface of its own.
        /// </summary>
        public static IReadOnlyList<INamedTypeSymbol>? InterfacesOf(IOperation? root, IOperation value)
        {
            if (FactContext.Unwrap(value) is not IPropertyReferenceOperation { Property: { } property, Instance: { } instance }
                || !WellKnown.IsLibraryType(property.ContainingType, "Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext")
                || !FactCalls.NameIs(property.Name, "Operation")
                || FactContext.Unwrap(instance) is not IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } context }
                || context.ContainingSymbol is not IMethodSymbol { MethodKind: MethodKind.AnonymousFunction } function
                || root?.SemanticModel is not { } model
                || function.DeclarationsIn(model.Compilation).FirstOrDefault() is not { } reference
                || reference.SyntaxTree != model.SyntaxTree
                || model.GetOperation(reference.GetSyntax()) is not IAnonymousFunctionOperation lambda
                || RegistrationOf(lambda) is not { } registration
                || !IsOnlyRead(lambda, context))
            {
                return null;
            }

            return InterfacesOfKinds(registration, property.ContainingAssembly);
        }

        // The registration that the lambda itself (not something it is wrapped in) is the action of.
        private static IInvocationOperation? RegistrationOf(IAnonymousFunctionOperation lambda)
        {
            IOperation? current = lambda.Parent;
            while (current is IDelegateCreationOperation or IConversionOperation)
            {
                current = current.Parent;
            }

            return current is IArgumentOperation { Parent: IInvocationOperation call, Parameter: { } action }
                && call.Arguments.Length > action.Ordinal
                && action.Ordinal == 0
                && FactCalls.NameIs(call.TargetMethod.Name, "RegisterOperationAction")
                && WellKnown.IsLibraryType(
                    call.TargetMethod.ContainingType,
                    "Microsoft.CodeAnalysis.Diagnostics.AnalysisContext",
                    "Microsoft.CodeAnalysis.Diagnostics.CompilationStartAnalysisContext",
                    "Microsoft.CodeAnalysis.Diagnostics.OperationBlockStartAnalysisContext")
                    ? call
                    : null;
        }

        // The context parameter still holds what the caller passed: it is only read, or passed on by value.
        private static bool IsOnlyRead(IAnonymousFunctionOperation lambda, IParameterSymbol context) =>
            lambda.Body.Descendants()
                .OfType<IParameterReferenceOperation>()
                .Where(use => SymbolEqualityComparer.Default.Equals(use.Parameter, context))
                .All(use => use.Parent is IPropertyReferenceOperation or IInvocationOperation
                    or IArgumentOperation { Parameter.RefKind: RefKind.None or RefKind.In });

        /// <summary>The interface Roslyn documents for the kind of this name, where there is one named after it; else null.</summary>
        internal static INamedTypeSymbol? InterfaceOfKind(IAssemblySymbol roslyn, string kind) =>
            roslyn.GetTypeByMetadataName("Microsoft.CodeAnalysis.Operations.I" + kind + "Operation");

        private static List<INamedTypeSymbol>? InterfacesOfKinds(IInvocationOperation registration, IAssemblySymbol roslyn)
        {
            var interfaces = new List<INamedTypeSymbol>();
            foreach (IArgumentOperation argument in registration.Arguments.Where(a => a.Parameter is { Ordinal: > 0 }))
            {
                if (argument.Value is not IArrayCreationOperation { Initializer: { } initializer })
                {
                    return null;
                }

                foreach (IOperation element in initializer.ElementValues)
                {
                    if (element is not IFieldReferenceOperation { Field: var kind }
                        || !WellKnown.IsLibraryType(kind.ContainingType, "Microsoft.CodeAnalysis.OperationKind")
                        || InterfaceOfKind(roslyn, kind.Name) is not { } documented)
                    {
                        return null;
                    }

                    interfaces.Add(documented);
                }
            }

            return interfaces.Count == 0 ? null : interfaces;
        }
    }
}
