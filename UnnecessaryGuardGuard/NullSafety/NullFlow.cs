using System;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.NullSafety
{
    /// <summary>Reads of the compiler's nullable flow state and declared annotations (spec 7).</summary>
    internal static class NullFlow
    {
        public const string AllowNull = "System.Diagnostics.CodeAnalysis.AllowNullAttribute";
        public const string MaybeNull = "System.Diagnostics.CodeAnalysis.MaybeNullAttribute";

        /// <summary>True when the compiler's flow state for the expression is MaybeNull, whatever its type.</summary>
        public static bool IsMaybeNullState(SemanticModel model, SyntaxNode? node, CancellationToken cancellationToken) =>
            node is ExpressionSyntax expression
            && model.GetTypeInfo(expression, cancellationToken).Nullability.FlowState == NullableFlowState.MaybeNull;

        /// <summary>True when the expression may be null and has a reference type (or a type parameter), so that dereferencing it can fail.</summary>
        public static bool IsMaybeNullReference(SemanticModel model, SyntaxNode? node, CancellationToken cancellationToken)
        {
            if (node is not ExpressionSyntax expression)
            {
                return false;
            }

            var info = model.GetTypeInfo(expression, cancellationToken);
            return info.Nullability.FlowState == NullableFlowState.MaybeNull
                && info.Type is { } type
                && (type.IsReferenceType || (type.TypeKind == TypeKind.TypeParameter && !type.IsValueType));
        }

        /// <summary>True for a declaration of a reference type (or a type parameter constrained to non-null) that is not annotated nullable.</summary>
        public static bool IsNonNullDeclaration(ITypeSymbol type, NullableAnnotation annotation)
        {
            if (annotation != NullableAnnotation.NotAnnotated)
            {
                return false;
            }

            if (type is ITypeParameterSymbol parameter)
            {
                return parameter.HasNotNullConstraint
                    || (parameter.HasReferenceTypeConstructor && parameter.ReferenceTypeConstraintNullableAnnotation == NullableAnnotation.NotAnnotated);
            }

            return type.IsReferenceType;
        }

        public static bool HasAttribute(ISymbol? symbol, string fullName)
        {
            if (symbol is null)
            {
                return false;
            }

            foreach (var attribute in symbol.GetAttributes())
            {
                if (attribute.AttributeClass is { } type && string.Equals(type.ToDisplayString(), fullName, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
