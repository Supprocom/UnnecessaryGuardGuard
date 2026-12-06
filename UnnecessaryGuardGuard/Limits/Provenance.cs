using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>Where a value comes from inside one method (spec 20.4): a literal, a limit property, a parameter's literal default, or nothing known.</summary>
    internal sealed class Provenance
    {
        /// <summary>A value nothing is known about.</summary>
        public static readonly Provenance Unknown = new(isLiteral: false, ImmutableArray<IFieldSymbol>.Empty, ImmutableArray<IPropertySymbol>.Empty, origin: null, defaultOf: null);

        private Provenance(
            bool isLiteral,
            ImmutableArray<IFieldSymbol> pendingFields,
            ImmutableArray<IPropertySymbol> properties,
            IOperation? origin,
            IParameterSymbol? defaultOf,
            ImmutableArray<IParameterSymbol> parameters = default)
        {
            Parameters = parameters.IsDefault ? ImmutableArray<IParameterSymbol>.Empty : parameters;
            IsLiteral = isLiteral;
            PendingFields = pendingFields;
            Properties = properties;
            Origin = origin;
            DefaultOf = defaultOf;
        }

        /// <summary>True for a literal (spec 20.4), once every field in <see cref="PendingFields"/> is known to be literal-initialized.</summary>
        public bool IsLiteral { get; }

        /// <summary>The <c>static readonly</c> fields the literal depends on; they count as literals only when initialized from one.</summary>
        public ImmutableArray<IFieldSymbol> PendingFields { get; }

        /// <summary>The properties the value is read from (arithmetic on them included). Whether one is a limit property is decided at the end.</summary>
        public ImmutableArray<IPropertySymbol> Properties { get; }

        /// <summary>For a literal, the expression to report at.</summary>
        public IOperation? Origin { get; }

        /// <summary>The parameter whose literal default the value is, when it has no other assignment.</summary>
        public IParameterSymbol? DefaultOf { get; }

        /// <summary>
        /// The parameters the value is, as passed by the callers. Which properties they come from, or which literals the callers
        /// pass, is decided at the end of the compilation from the call index.
        /// </summary>
        public ImmutableArray<IParameterSymbol> Parameters { get; }

        /// <summary>True when the value is read from properties or comes in through parameters whose callers may pass such values.</summary>
        public bool IsFromProperty => !Properties.IsEmpty || !Parameters.IsEmpty;

        public static Provenance Literal(IOperation origin, ImmutableArray<IFieldSymbol> pendingFields) =>
            new(isLiteral: true, pendingFields, ImmutableArray<IPropertySymbol>.Empty, origin, defaultOf: null);

        public static Provenance FromProperties(ImmutableArray<IPropertySymbol> properties) =>
            new(isLiteral: false, ImmutableArray<IFieldSymbol>.Empty, properties, origin: null, defaultOf: null);

        public static Provenance FromSources(ImmutableArray<IPropertySymbol> properties, ImmutableArray<IParameterSymbol> parameters) =>
            new(isLiteral: false, ImmutableArray<IFieldSymbol>.Empty, properties, origin: null, defaultOf: null, parameters);

        /// <summary>A parameter nothing in its method assigns; <paramref name="hasLiteralDefault"/> when it has a default value.</summary>
        public static Provenance OfParameter(IParameterSymbol parameter, bool hasLiteralDefault) =>
            new(isLiteral: false, ImmutableArray<IFieldSymbol>.Empty, ImmutableArray<IPropertySymbol>.Empty, origin: null, hasLiteralDefault ? parameter : null, ImmutableArray.Create(parameter));

        /// <summary>The union of parameter sets, without duplicates.</summary>
        public static ImmutableArray<IParameterSymbol> Union(ImmutableArray<IParameterSymbol> first, ImmutableArray<IParameterSymbol> second) =>
            first.Concat(second).Distinct<IParameterSymbol>(SymbolEqualityComparer.Default).ToImmutableArray();

        /// <summary>A value from these properties, or nothing known when there are none.</summary>
        public static Provenance FromPropertiesOrUnknown(ImmutableArray<IPropertySymbol> properties) =>
            properties.IsEmpty ? Unknown : FromProperties(properties);

        /// <summary>The union of property sets, without duplicates.</summary>
        public static ImmutableArray<IPropertySymbol> Union(ImmutableArray<IPropertySymbol> first, ImmutableArray<IPropertySymbol> second) =>
            first.Concat(second).Distinct<IPropertySymbol>(SymbolEqualityComparer.Default).ToImmutableArray();

        /// <summary>The union of field sets, without duplicates.</summary>
        public static ImmutableArray<IFieldSymbol> Union(ImmutableArray<IFieldSymbol> first, ImmutableArray<IFieldSymbol> second) =>
            first.Concat(second).Distinct<IFieldSymbol>(SymbolEqualityComparer.Default).ToImmutableArray();
    }
}
