using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// What a literal is for the limits class (spec 20.4): any compile-time constant (Roslyn's <c>ConstantValue.HasValue</c>), a
    /// <c>static readonly</c> field initialized from one, and <c>TimeSpan.From*(…)</c> or <c>new TimeSpan(…)</c> of those.
    /// </summary>
    internal static class Literals
    {
        private const string TimeSpanName = "System.TimeSpan";

        /// <summary>True for a compile-time constant that is not <c>null</c>.</summary>
        public static bool IsConstant(IOperation operation) =>
            ConstantReads.IsNonNull(operation);

        /// <summary>True for a <c>static readonly</c> field (whether it is initialized from a literal is decided from its declaration).</summary>
        public static bool IsStaticReadonly(IFieldSymbol field) => field.IsStatic && field.IsReadOnly && !field.IsConst;

        /// <summary>True for <c>TimeSpan.FromSeconds</c> and the other <c>TimeSpan.From*</c> factories.</summary>
        public static bool IsTimeSpanFactory(IMethodSymbol method) =>
            method.IsStatic
            && method.Name.StartsWith("From", StringComparison.Ordinal)
            && string.Equals(LimitNames.QualifiedName(method.ContainingType), TimeSpanName, StringComparison.Ordinal);

        /// <summary>True for a constructor of <c>TimeSpan</c>.</summary>
        public static bool IsTimeSpanConstructor(IMethodSymbol constructor) =>
            string.Equals(LimitNames.QualifiedName(constructor.ContainingType), TimeSpanName, StringComparison.Ordinal);

        /// <summary>True for a number, an enum or a <c>TimeSpan</c>: the kinds of value a bound can be.</summary>
        public static bool IsQuantityType(ITypeSymbol? type)
        {
            if (type is null)
            {
                return false;
            }

            return ValidityTests.IsNumeric(type)
                || type.TypeKind == TypeKind.Enum
                || string.Equals(LimitNames.QualifiedName(type), TimeSpanName, StringComparison.Ordinal);
        }

        /// <summary>True when the operation is a compile-time constant or default that equals zero.</summary>
        public static bool IsZero(IOperation operation)
        {
            if (ConstantReads.IsZero(operation))
            {
                return true;
            }

            var stripped = ValidityTests.StripConversions(operation);
            return stripped switch
            {
                IDefaultValueOperation defaultOp => IsQuantityType(defaultOp.Type),
                IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true, Name: "Zero" } field } => IsQuantityType(field.Type),
                IInvocationOperation invocation when IsTimeSpanFactory(invocation.TargetMethod) => invocation.Arguments.All(arg => IsZero(arg.Value)),
                IObjectCreationOperation { Constructor: { } ctor } creation when IsTimeSpanConstructor(ctor) => creation.Arguments.All(arg => IsZero(arg.Value)),
                _ => false,
            };
        }

        /// <summary>
        /// True when the operation is written directly as a BCL numeric, character or <c>TimeSpan</c> type's own
        /// <c>MaxValue</c>, <c>MinValue</c>, <c>PositiveInfinity</c> or <c>NegativeInfinity</c> field (for example <c>int.MaxValue</c>
        /// or <c>byte.MaxValue</c>): named as its type-domain source rather than a bare literal (Owner ruling, 14 Dec 22:53:19Z).
        /// </summary>
        public static bool IsTypeExtremeField(IOperation? operation) =>
            ValidityTests.StripConversions(operation) is IFieldReferenceOperation
            {
                Field: { IsStatic: true, Name: "MaxValue" or "MinValue" or "PositiveInfinity" or "NegativeInfinity" } field,
            }
            && IsSystemExtremeOwner(field.ContainingType);

        /// <summary>
        /// True when the operation is written from a named type-domain or size source (<c>T.MaxValue</c>, <c>T.MinValue</c>,
        /// <c>sizeof(T)</c>, <c>Unsafe.SizeOf&lt;T&gt;()</c>, <c>Marshal.SizeOf</c>), directly or through constant arithmetic or a
        /// source-declared <c>const</c> field (Owner ruling, 14 Dec 22:53:19Z).
        /// </summary>
        public static bool ContainsNamedSource(IOperation? operation, Compilation? compilation = null, Func<SyntaxTree, SemanticModel>? modelProvider = null) =>
            ContainsNamedSource(operation, compilation, modelProvider, visitedSymbols: null);

        private static bool ContainsNamedSource(
            IOperation? operation,
            Compilation? compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            HashSet<ISymbol>? visitedSymbols)
        {
            var stripped = ValidityTests.StripConversions(operation);
            if (stripped is null)
            {
                return false;
            }

            foreach (var node in stripped.DescendantsAndSelf())
            {
                if (IsDirectNamedSource(node))
                {
                    return true;
                }

                if (compilation is not null
                    && node is IFieldReferenceOperation { Field: { IsStatic: true } staticField }
                    && (staticField.IsConst || staticField.IsReadOnly)
                    && FieldInitializerHasNamedSource(staticField, compilation, modelProvider, ref visitedSymbols))
                {
                    return true;
                }

                if (compilation is not null
                    && node is IPropertyReferenceOperation { Property: { IsStatic: true } staticProp }
                    && PropertyExpressionHasNamedSource(staticProp, compilation, modelProvider, ref visitedSymbols))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsDirectNamedSource(IOperation node) =>
            node is ISizeOfOperation
            || IsTypeExtremeField(node)
            || IsTimeoutInfiniteField(node)
            || IsArrayMaxLengthProperty(node)
            || IsSimdVectorCountProperty(node)
            || (node is IInvocationOperation invocation && IsSizeOfCall(invocation.TargetMethod));

        private static bool IsTimeoutInfiniteField(IOperation node) =>
            ValidityTests.StripConversions(node) is IFieldReferenceOperation
            {
                Field: { IsStatic: true, Name: "Infinite" or "InfiniteTimeSpan" } field,
            }
            && string.Equals(LimitNames.QualifiedName(field.ContainingType), "System.Threading.Timeout", StringComparison.Ordinal);

        private static bool IsArrayMaxLengthProperty(IOperation node) =>
            ValidityTests.StripConversions(node) is IPropertyReferenceOperation
            {
                Property: { IsStatic: true, Name: "MaxLength", ContainingType.SpecialType: SpecialType.System_Array },
            };

        private static bool IsSimdVectorCountProperty(IOperation node) =>
            ValidityTests.StripConversions(node) is IPropertyReferenceOperation
            {
                Property: { IsStatic: true, Name: "Count", ContainingType: { } owner },
            }
            && LimitNames.QualifiedName(owner) is
                "System.Numerics.Vector"
                or "System.Runtime.Intrinsics.Vector64"
                or "System.Runtime.Intrinsics.Vector128"
                or "System.Runtime.Intrinsics.Vector256"
                or "System.Runtime.Intrinsics.Vector512";

        private static bool IsSizeOfCall(IMethodSymbol method) =>
            method.IsStatic
            && string.Equals(method.Name, "SizeOf", StringComparison.Ordinal)
            && LimitNames.QualifiedName(method.ContainingType) is
                "System.Runtime.CompilerServices.Unsafe"
                or "System.Runtime.InteropServices.Marshal";

        private static bool FieldInitializerHasNamedSource(
            IFieldSymbol constField,
            Compilation compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            ref HashSet<ISymbol>? visited)
        {
            var definition = constField.OriginalDefinition;
            visited ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            if (!visited.Add(definition))
            {
                return false;
            }

            if (definition.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not VariableDeclaratorSyntax { Initializer.Value: { } initSyntax }
                || !compilation.ContainsSyntaxTree(initSyntax.SyntaxTree))
            {
                return false;
            }

            SemanticModel model = modelProvider is not null ? modelProvider(initSyntax.SyntaxTree) : compilation.GetSemanticModel(initSyntax.SyntaxTree);
            var initOperation = model.GetOperation(initSyntax);
            return ContainsNamedSource(initOperation, compilation, modelProvider, visited);
        }

        private static bool PropertyExpressionHasNamedSource(
            IPropertySymbol property,
            Compilation compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            ref HashSet<ISymbol>? visited)
        {
            var definition = property.OriginalDefinition;
            visited ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            if (!visited.Add(definition))
            {
                return false;
            }

            if (definition.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not PropertyDeclarationSyntax propSyntax)
            {
                return false;
            }

            if (propSyntax.ExpressionBody is { } arrow)
            {
                return ExpressionSyntaxHasNamedSource(arrow.Expression, compilation, modelProvider, visited);
            }

            return propSyntax.Initializer is { } initializer
                && ExpressionSyntaxHasNamedSource(initializer.Value, compilation, modelProvider, visited);
        }

        private static bool ExpressionSyntaxHasNamedSource(
            ExpressionSyntax expr,
            Compilation compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            HashSet<ISymbol> visited)
        {
            if (!compilation.ContainsSyntaxTree(expr.SyntaxTree))
            {
                return false;
            }

            SemanticModel model = modelProvider is not null ? modelProvider(expr.SyntaxTree) : compilation.GetSemanticModel(expr.SyntaxTree);
            return ContainsNamedSource(model.GetOperation(expr), compilation, modelProvider, visited);
        }

        private static bool IsSystemExtremeOwner(INamedTypeSymbol? owner) =>
            owner is not null
            && (owner.SpecialType is SpecialType.System_Byte or SpecialType.System_SByte
                    or SpecialType.System_Int16 or SpecialType.System_UInt16
                    or SpecialType.System_Int32 or SpecialType.System_UInt32
                    or SpecialType.System_Int64 or SpecialType.System_UInt64
                    or SpecialType.System_Single or SpecialType.System_Double
                    or SpecialType.System_Decimal or SpecialType.System_Char
                    or SpecialType.System_IntPtr or SpecialType.System_UIntPtr
                || LimitNames.QualifiedName(owner) is "System.Int128" or "System.UInt128" or "System.Half" or TimeSpanName);

        /// <summary>
        /// E4 (spec 20.3): true when the constant is an extreme of <paramref name="type"/> itself: <c>T.MinValue</c> or
        /// <c>T.MaxValue</c> of an integer type, or an infinity or <c>±MaxValue</c> of float or double. A constant of another
        /// type (an <c>int.MaxValue</c> in a clamp that works in <c>long</c>) is not an extreme of this one.
        /// </summary>
        [GuardBoundary]
        public static bool IsOwnExtreme(IOperation bound, ITypeSymbol? type)
        {
            if (type is null || !bound.ConstantValue.HasValue)
            {
                return false;
            }

            object? value = bound.ConstantValue.Value;
            return type.SpecialType switch
            {
                SpecialType.System_SByte => value is sbyte v && (v == sbyte.MinValue || v == sbyte.MaxValue),
                SpecialType.System_Byte => value is byte v && (v == byte.MinValue || v == byte.MaxValue),
                SpecialType.System_Int16 => value is short v && (v == short.MinValue || v == short.MaxValue),
                SpecialType.System_UInt16 => value is ushort v && (v == ushort.MinValue || v == ushort.MaxValue),
                SpecialType.System_Int32 => value is int v && (v == int.MinValue || v == int.MaxValue),
                SpecialType.System_UInt32 => value is uint v && (v == uint.MinValue || v == uint.MaxValue),
                SpecialType.System_Int64 => value is long v && (v == long.MinValue || v == long.MaxValue),
                SpecialType.System_UInt64 => value is ulong v && (v == ulong.MinValue || v == ulong.MaxValue),
                SpecialType.System_Single => value is float v && (float.IsInfinity(v) || v == float.MaxValue || v == float.MinValue),
                SpecialType.System_Double => value is double v && (double.IsInfinity(v) || v == double.MaxValue || v == double.MinValue),
                _ => false,
            };
        }

        /// <summary>The integer value of a constant, when it is one.</summary>
        public static long? IntegerValue(IOperation operation) => ConstantReads.IntegerOf(operation);

        /// <summary>The source text of the expression, for messages.</summary>
        public static string TextOf(IOperation operation) => operation.Syntax.ToString();

        /// <summary>
        /// Formats a bound expression for diagnostic messages: <c>"the constant &lt;name&gt; (&lt;value&gt;)"</c> when the expression is a
        /// named <c>const</c> local, <c>const</c> field, enum member, or literal-initialized <c>static readonly</c> field, and
        /// <c>"the literal &lt;text&gt;"</c> otherwise.
        /// </summary>
        public static string NounPhrase(
            IOperation? origin,
            string fallbackText,
            IReadOnlyDictionary<IFieldSymbol, string>? literalFields = null,
            bool capitalize = false)
        {
            if (TryNamedConstantDisplay(origin, literalFields, out var nameText, out var valueText))
            {
                return (capitalize ? "The constant " : "the constant ") + nameText + " (" + valueText + ")";
            }

            return (capitalize ? "The literal " : "the literal ") + fallbackText;
        }

        /// <summary>As <see cref="NounPhrase"/>, starting with <c>"This constant …"</c> or <c>"This literal …"</c>.</summary>
        public static string DemonstrativeNounPhrase(
            IOperation? origin,
            string fallbackText,
            IReadOnlyDictionary<IFieldSymbol, string>? literalFields = null) =>
            TryNamedConstantDisplay(origin, literalFields, out var nameText, out var valueText)
                ? "This constant " + nameText + " (" + valueText + ")"
                : "This literal " + fallbackText;

        private static bool TryNamedConstantDisplay(
            IOperation? origin,
            IReadOnlyDictionary<IFieldSymbol, string>? literalFields,
            out string nameText,
            out string valueText)
        {
            nameText = string.Empty;
            valueText = string.Empty;
            var stripped = ValidityTests.StripConversions(origin);
            switch (stripped)
            {
                case ILocalReferenceOperation { Local: { IsConst: true, HasConstantValue: true } local }:
                    nameText = stripped.Syntax.ToString();
                    valueText = ConstantReads.DisplayOfSymbolConstant(local) ?? ConstantReads.DisplayOfOperationConstant(stripped) ?? string.Empty;
                    return valueText.Length > 0;
                case IFieldReferenceOperation { Field: { IsConst: true, HasConstantValue: true } constField }:
                    nameText = stripped.Syntax.ToString();
                    valueText = ConstantReads.DisplayOfSymbolConstant(constField) ?? ConstantReads.DisplayOfOperationConstant(stripped) ?? string.Empty;
                    return valueText.Length > 0;
                case IFieldReferenceOperation { Field: var field } when IsStaticReadonly(field)
                    && literalFields is not null
                    && literalFields.TryGetValue(field.OriginalDefinition, out var initText)
                    && initText.Length > 0:
                    nameText = stripped.Syntax.ToString();
                    valueText = initText;
                    return true;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus or UnaryOperatorKind.Plus } unary
                    when TryNamedConstantDisplay(unary.Operand, literalFields, out _, out _):
                    nameText = stripped.Syntax.ToString();
                    valueText = ConstantReads.DisplayOfOperationConstant(stripped) ?? string.Empty;
                    return valueText.Length > 0;
                default:
                    return false;
            }
        }
    }
}
