using System.Collections.Concurrent;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        /// <summary>The key of the marker the targets file writes into an assembly UGG analyzed.</summary>
        public const string AnalyzedMarkerKey = "UnnecessaryGuardGuard.Analyzed";

        private readonly ConcurrentDictionary<IAssemblySymbol, bool> _marked = new(SymbolEqualityComparer.Default);

        /// <summary>
        /// True when the symbol's contract attributes count: it is declared in this compilation, or in an assembly that
        /// carries the analyzed marker (spec 18). Otherwise they are ignored: no fact and no error.
        /// </summary>
        public bool ContractVisible(ISymbol symbol)
        {
            var assembly = symbol.ContainingAssembly;
            if (assembly is null)
            {
                return false;
            }

            return SymbolEqualityComparer.Default.Equals(assembly, _compilation.Assembly) || _marked.GetOrAdd(assembly, HasMarker);
        }

        /// <inheritdoc />
        public ValueFact ElementFactOf(ISymbol symbol)
        {
            var key = symbol.OriginalDefinition;
            var type = TypeOf(key);
            return type is not null && ContractOf(key) is { } contract && contract.ElementFact(type) is { } fact ? fact : ValueFact.Top;
        }

        /// <inheritdoc />
        public bool PropagatesNonFinite(IParameterSymbol parameter)
        {
            var original = parameter.OriginalDefinition;
            if (original.ContainingSymbol is not IMethodSymbol method || Contract.Of(original) is not { PropagatesNonFinite: true })
            {
                return false;
            }

            // An extern method has no body to check: taken as given, marker or not.
            return method.IsExtern || ContractVisible(original);
        }

        /// <summary>What the member's contract says about its value (a reader's fact); Top when there is none.</summary>
        public ValueFact ContractFactOf(ISymbol symbol)
        {
            var key = symbol.OriginalDefinition;
            var type = TypeOf(key);
            return type is not null && ContractOf(key) is { } contract ? contract.FactOfValue(type) : ValueFact.Top;
        }

        /// <summary>
        /// The contract of a parameter, a method's return value, a field or a property that counts as a fact. A parameter of a
        /// public or protected member of a packable project does not: its callers outside are not checked (spec 18).
        /// </summary>
        private Contract? ContractOf(ISymbol key)
        {
            if (!ContractVisible(key))
            {
                return null;
            }

            switch (key)
            {
                case IParameterSymbol { RefKind: RefKind.None, ContainingSymbol: IMethodSymbol method } parameter:
                    return _isPackable && FactContext.IsExternallyVisible(method) ? null : Contract.Of(parameter);
                case IFieldSymbol { AssociatedSymbol: IPropertySymbol property }:
                    return Contract.Of(property);
                case IParameterSymbol:
                    return null;
                default:
                    return Contract.Of(key);
            }
        }

        private static ITypeSymbol? TypeOf(ISymbol key) =>
            key switch
            {
                IParameterSymbol parameter => parameter.Type,
                IMethodSymbol method => method.ReturnType,
                IFieldSymbol field => field.Type,
                IPropertySymbol property => property.Type,
                _ => null,
            };

        private static bool HasMarker(IAssemblySymbol assembly) =>
            assembly.GetAttributes().Any(attribute =>
                string.Equals(attribute.AttributeClass?.ToDisplayString(), "System.Reflection.AssemblyMetadataAttribute", System.StringComparison.Ordinal)
                && attribute.ConstructorArguments.Length > 0
                && string.Equals(ConstantReads.StringOf(attribute.ConstructorArguments[0]), AnalyzedMarkerKey, System.StringComparison.Ordinal));
    }
}
