using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.NullSafety
{
    /// <summary>A declaration a value is written into: its type, its declared annotation and the symbol that may carry [AllowNull].</summary>
    internal sealed class NullTarget
    {
        private readonly ITypeSymbol _type;
        private readonly NullableAnnotation _annotation;
        private readonly ISymbol? _attributes;

        public NullTarget(ITypeSymbol type, NullableAnnotation annotation, ISymbol? attributes)
        {
            _type = type;
            _annotation = annotation;
            _attributes = attributes;
        }

        /// <summary>True when the declaration is a non-null reference type that does not accept null by attribute.</summary>
        public bool RejectsNull =>
            NullFlow.IsNonNullDeclaration(_type, _annotation) && !NullFlow.HasAttribute(_attributes, NullFlow.AllowNull);

        public static NullTarget Of(IFieldSymbol field) => new(field.Type, field.NullableAnnotation, field);

        public static NullTarget Of(IPropertySymbol property) => new(property.Type, property.NullableAnnotation, property);

        public static NullTarget Of(IParameterSymbol parameter) => new(parameter.Type, parameter.NullableAnnotation, parameter);

        public static NullTarget Of(ILocalSymbol local) => new(local.Type, local.NullableAnnotation, null);

        public static NullTarget? Of(IOperation? operation)
        {
            switch (operation)
            {
                case ILocalReferenceOperation local:
                    return Of(local.Local);
                case IFieldReferenceOperation field:
                    return Of(field.Field);
                case IPropertyReferenceOperation property:
                    return Of(property.Property);
                case IParameterReferenceOperation parameter:
                    return Of(parameter.Parameter);
                case IArrayElementReferenceOperation { ArrayReference.Type: IArrayTypeSymbol array }:
                    return new NullTarget(array.ElementType, array.ElementNullableAnnotation, null);
                case IDeclarationExpressionOperation declaration:
                    return Of(declaration.Expression);
                default:
                    return null;
            }
        }
    }
}
