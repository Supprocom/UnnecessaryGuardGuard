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
            && method.Name is "FromMilliseconds" or "FromSeconds" or "FromMinutes" or "FromHours" or "FromDays" or "FromTicks" or "FromMicroseconds"
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(method.ContainingType, TimeSpanName);

        /// <summary>True for a constructor of <c>TimeSpan</c>.</summary>
        public static bool IsTimeSpanConstructor(IMethodSymbol constructor) =>
            UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(constructor.ContainingType, TimeSpanName);

        /// <summary>True for a number, an enum or a <c>TimeSpan</c>: the kinds of value a bound can be.</summary>
        public static bool IsQuantityType(ITypeSymbol? type)
        {
            if (type is null)
            {
                return false;
            }

            return ValidityTests.IsNumeric(type)
                || type.TypeKind == TypeKind.Enum
                || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(type, TimeSpanName);
        }

        /// <summary>
        /// The value of a TimeSpan in milliseconds when it is computable from constants (TimeSpan.Zero, default, Timeout.InfiniteTimeSpan, FromMilliseconds(c),
        /// FromSeconds(c) and the other From* factories, and a TimeSpan constructor with constant arguments); null otherwise.
        /// </summary>
        public static double? TimeSpanMilliseconds(IOperation? operation)
        {
            var stripped = ValidityTests.StripConversions(operation);
            switch (stripped)
            {
                case null:
                    return null;
                case IDefaultValueOperation:
                    return 0;
                case IFieldReferenceOperation { Field: { IsStatic: true } field } when UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(field.ContainingType, TimeSpanName):
                    return field.Name switch
                    {
                        "Zero" => 0,
                        "MaxValue" => double.MaxValue,
                        "MinValue" => double.MinValue,
                        _ => null,
                    };
                case IFieldReferenceOperation { Field: { IsStatic: true, Name: "InfiniteTimeSpan" } infinite }
                    when UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(infinite.ContainingType, "System.Threading.Timeout"):
                    return -1;
                case IInvocationOperation { Arguments: [{ Value.ConstantValue: { HasValue: true, Value: { } amount } }] } factory when IsTimeSpanFactory(factory.TargetMethod)
                    && ConstantReads.DoubleOfValue(amount) is { } number:
                    return factory.TargetMethod.Name switch
                    {
                        "FromMilliseconds" => number,
                        "FromSeconds" => number * 1000,
                        "FromMinutes" => number * 60000,
                        "FromHours" => number * 3600000,
                        "FromDays" => number * 86400000,
                        "FromTicks" => number / 10000,
                        "FromMicroseconds" => number / 1000,
                        _ => null,
                    };
                case IObjectCreationOperation { Constructor: { } constructor } creation when IsTimeSpanConstructor(constructor)
                    && creation.Arguments.All(argument => argument.Value.ConstantValue.HasValue):
                    return TimeSpanConstructorMilliseconds(creation.Arguments);
                default:
                    return null;
            }
        }

        private static double? TimeSpanConstructorMilliseconds(System.Collections.Immutable.ImmutableArray<IArgumentOperation> arguments)
        {
            double? ticks = null;
            double? days = null;
            double? hours = null;
            double? minutes = null;
            double? seconds = null;
            double? milliseconds = null;
            double? microseconds = null;
            foreach (var argument in arguments)
            {
                if (argument.Parameter is not { } parameter || ConstantReads.DoubleOfValue(argument.Value.ConstantValue.Value) is not { } number)
                {
                    return null;
                }

                switch (parameter.Name)
                {
                    case "ticks":
                        ticks = number;
                        break;
                    case "days":
                        days = number;
                        break;
                    case "hours":
                        hours = number;
                        break;
                    case "minutes":
                        minutes = number;
                        break;
                    case "seconds":
                        seconds = number;
                        break;
                    case "milliseconds":
                        milliseconds = number;
                        break;
                    case "microseconds":
                        microseconds = number;
                        break;
                    default:
                        return null;
                }
            }

            if (ticks is { } tickCount)
            {
                return tickCount / 10000;
            }

            if (hours is { } h && minutes is { } m && seconds is { } s)
            {
                return ((days ?? 0) * 86400000) + (h * 3600000) + (m * 60000) + (s * 1000) + (milliseconds ?? 0) + ((microseconds ?? 0) / 1000);
            }

            return null;
        }

        /// <summary>True for <c>TimeSpan.Zero</c> and <c>default(TimeSpan)</c>.</summary>
        public static bool IsZeroTimeSpanValue(IOperation operation) =>
            operation switch
            {
                IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true, Name: "Zero" } field } =>
                    UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(field.ContainingType, TimeSpanName),
                IDefaultValueOperation { Type: { } type } => UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(type, TimeSpanName),
                _ => false,
            };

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
        public static bool ContainsNamedSource(
            IOperation? operation,
            Compilation? compilation = null,
            Func<SyntaxTree, SemanticModel>? modelProvider = null,
            bool dotNetNamedClears = true)
        {
            // A member of an enum as a number, or the length of a written string, is a source only where the bound counts that.
            if (compilation is not null && operation is not null && (SizeofBound.CastEnum(operation) is not null || SizeofBound.IsTextLength(operation)))
            {
                return SizeofBound.Of(operation, compilation) == SizeofVerdict.Connected;
            }

            if (!ContainsNamedSource(operation, compilation, modelProvider, visitedSymbols: null, dotNetNamedClears, sizes: true))
            {
                return false;
            }

            var bound = ValidityTests.StripConversions(operation);

            // A size is a source only of a bound about the bytes or bits of its type, alone or beside a variable.
            return compilation is null
                || bound is null
                || ContainsNamedSource(operation, compilation, modelProvider, visitedSymbols: null, dotNetNamedClears, sizes: false)
                || (SizeofBound.IsFixed(bound)
                    ? SizeofBound.Of(bound, compilation) == SizeofVerdict.Connected
                    : SizeofBound.FixedSizes(bound).All(size => SizeofBound.Of(size, compilation) == SizeofVerdict.Connected));
        }

        private static bool ContainsNamedSource(
            IOperation? operation,
            Compilation? compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            HashSet<ISymbol>? visitedSymbols,
            bool dotNetNamedClears,
            bool sizes)
        {
            var stripped = ValidityTests.StripConversions(operation);
            if (stripped is null)
            {
                return false;
            }

            foreach (var node in stripped.DescendantsAndSelf())
            {
                if (IsDirectNamedSource(node) && (sizes || !SizeofBound.IsSize(node)))
                {
                    return true;
                }

                if (compilation is not null
                    && node is IFieldReferenceOperation { Field: { IsStatic: true } staticField }
                    && (staticField.IsConst || staticField.IsReadOnly)
                    && FieldInitializerHasNamedSource(staticField, compilation, modelProvider, ref visitedSymbols, dotNetNamedClears, sizes))
                {
                    return true;
                }

                if (compilation is not null
                    && node is IPropertyReferenceOperation { Property: { IsStatic: true } staticProp }
                    && PropertyExpressionHasNamedSource(staticProp, compilation, modelProvider, ref visitedSymbols, dotNetNamedClears, sizes))
                {
                    return true;
                }
            }

            // A .NET-named field clears the bound only when every operand of the bound clears.
            return dotNetNamedClears
                && stripped.DescendantsAndSelf().Any(IsDotNetNamedField)
                && AllOperandsClear(stripped, compilation, modelProvider, visitedSymbols);
        }

        // Operands that clear: a .NET-named field or other named source, sizeof, a checked quantity (a length or a collection count),
        // a member of a configuration type, an identity-only constant, a constant whose source is such an expression, and arithmetic of those.
        private static bool AllOperandsClear(
            IOperation operation,
            Compilation? compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            HashSet<ISymbol>? visitedSymbols)
        {
            var operand = ValidityTests.StripConversions(operation);
            switch (operand)
            {
                case null:
                    return false;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift } binary:
                    return AllOperandsClear(binary.LeftOperand, compilation, modelProvider, visitedSymbols)
                        && AllOperandsClear(binary.RightOperand, compilation, modelProvider, visitedSymbols);
                case IParenthesizedOperation parenthesized:
                    return AllOperandsClear(parenthesized.Operand, compilation, modelProvider, visitedSymbols);
            }

            if (IsDotNetNamedField(operand) || IsDirectNamedSource(operand))
            {
                return true;
            }

            if (compilation is null)
            {
                return false;
            }

            switch (operand)
            {
                case IPropertyReferenceOperation property:
                    return IdentityUse.PropertyFact(property.Property, property.Instance?.Type, compilation) is not null
                        || ConfigurationTypes.IsMemberOf(property.Property, ConfigurationTypes.Of(compilation))
                        || (property.Property.IsStatic && PropertyExpressionHasNamedSource(property.Property, compilation, modelProvider, ref visitedSymbols, dotNetNamedClears: true, sizes: true));
                case IInvocationOperation { TargetMethod: { Name: "Count" or "LongCount", ContainingType: { } owner } }:
                    return UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Linq.Enumerable", "System.Linq.Queryable");
                case IFieldReferenceOperation { Field: { } field }:
                    return ConfigurationTypes.IsMemberOf(field, ConfigurationTypes.Of(compilation))
                        || (field.IsConst && IdentityUse.For(compilation).IsIdentityOnlyConstant(operand))
                        || (field.IsStatic && (field.IsConst || field.IsReadOnly)
                            && FieldInitializerHasNamedSource(field, compilation, modelProvider, ref visitedSymbols, dotNetNamedClears: true, sizes: true));
                default:
                    return false;
            }
        }

        /// <summary>True when the bound written here is a size whose use doesn't show what it counts.</summary>
        internal static bool IsUnshownSizeAt(Location location, Compilation compilation, IOperation? origin = null)
        {
            var written = origin;
            if (written is null)
            {
                if (location.SourceTree is not { } tree)
                {
                    return false;
                }

                var node = tree.GetRoot().FindNode(location.SourceSpan, getInnermostNodeForTie: true);
                if (node is VariableDeclaratorSyntax { Initializer.Value: { } initial })
                {
                    node = initial;
                }

                written = Analysis.CompilationModels.Of(compilation, tree).GetOperation(node);
            }

            if (written is not null && (SizeofBound.CastEnum(written) is not null || SizeofBound.IsTextLength(written)))
            {
                return SizeofBound.Of(written, compilation) == SizeofVerdict.Unshown;
            }

            return ValidityTests.StripConversions(written) is { } bound
                && SizeofBound.IsFixed(bound)
                && ContainsNamedSource(bound, compilation, null, visitedSymbols: null, dotNetNamedClears: true, sizes: true)
                && !ContainsNamedSource(bound, compilation, null, visitedSymbols: null, dotNetNamedClears: true, sizes: false)
                && SizeofBound.Of(bound, compilation) == SizeofVerdict.Unshown;
        }

        /// <summary>
        /// The numbers and time spans written in the operand by the name .NET gives them (<c>int.MaxValue</c>, <c>Timeout.Infinite</c>,
        /// <c>Array.MaxLength</c>). An enum member or a string is a value of another kind.
        /// </summary>
        public static IEnumerable<IOperation> DotNetValuesIn(IOperation? operand) =>
            operand is null
                ? Enumerable.Empty<IOperation>()
                : operand.DescendantsAndSelf().Where(node => node is IFieldReferenceOperation or IPropertyReferenceOperation
                    && node.Type is { TypeKind: not TypeKind.Enum } type
                    && IsQuantityType(type)
                    && (IsTypeExtremeField(node) || IsDotNetNamedField(node) || IsArrayMaxLengthProperty(node) || IsSimdVectorCountProperty(node)));

        private static bool IsDirectNamedSource(IOperation node) =>
            node is ISizeOfOperation
            || IsTypeExtremeField(node)
            || IsArrayMaxLengthProperty(node)
            || IsSimdVectorCountProperty(node)
            || (node is IInvocationOperation invocation && IsSizeOfCall(invocation.TargetMethod, invocation.SemanticModel?.Compilation));

        /// <summary>
        /// True for a constant or static readonly field that a <c>System</c> type declares, written by name (<c>SHA256.HashSizeInBytes</c>,
        /// <c>double.Epsilon</c>): the .NET API defines its value.
        /// </summary>
        private static bool IsDotNetNamedField(IOperation node) =>
            ValidityTests.StripConversions(node) is IFieldReferenceOperation { Field: { IsStatic: true } field }
            && (field.IsConst || field.IsReadOnly)
            && field.ContainingType is { } owner
            && owner.Locations.All(location => location.IsInMetadata)
            && node.SemanticModel?.Compilation is { } compilation
            && UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(compilation, owner);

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
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(
                owner,
                "System.Numerics.Vector",
                "System.Runtime.Intrinsics.Vector64",
                "System.Runtime.Intrinsics.Vector128",
                "System.Runtime.Intrinsics.Vector256",
                "System.Runtime.Intrinsics.Vector512");

        internal static bool IsSizeOfCall(IMethodSymbol method, Compilation? compilation) =>
            method.IsStatic
            && string.Equals(method.Name, "SizeOf", StringComparison.Ordinal)
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsType(method.ContainingType, compilation, "System.Runtime.CompilerServices.Unsafe", "System.Runtime.InteropServices.Marshal");

        private static bool FieldInitializerHasNamedSource(
            IFieldSymbol constField,
            Compilation compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            ref HashSet<ISymbol>? visited,
            bool dotNetNamedClears,
            bool sizes)
        {
            var definition = constField.OriginalDefinition;
            visited ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            if (!visited.Add(definition))
            {
                return false;
            }

            if (definition.DeclarationsIn(compilation).FirstOrDefault()?.GetSyntax() is not VariableDeclaratorSyntax { Initializer.Value: { } initSyntax }
                || !compilation.ContainsSyntaxTree(initSyntax.SyntaxTree))
            {
                return false;
            }

            SemanticModel model = modelProvider is not null ? modelProvider(initSyntax.SyntaxTree) : Analysis.CompilationModels.Of(compilation, initSyntax.SyntaxTree);
            var initOperation = model.GetOperation(initSyntax);
            return ContainsNamedSource(initOperation, compilation, modelProvider, visited, dotNetNamedClears, sizes);
        }

        private static bool PropertyExpressionHasNamedSource(
            IPropertySymbol property,
            Compilation compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            ref HashSet<ISymbol>? visited,
            bool dotNetNamedClears,
            bool sizes)
        {
            var definition = property.OriginalDefinition;
            visited ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            if (!visited.Add(definition))
            {
                return false;
            }

            if (definition.DeclarationsIn(compilation).FirstOrDefault()?.GetSyntax() is not PropertyDeclarationSyntax propSyntax)
            {
                return false;
            }

            if (propSyntax.ExpressionBody is { } arrow)
            {
                return ExpressionSyntaxHasNamedSource(arrow.Expression, compilation, modelProvider, visited, dotNetNamedClears, sizes);
            }

            return propSyntax.Initializer is { } initializer
                && ExpressionSyntaxHasNamedSource(initializer.Value, compilation, modelProvider, visited, dotNetNamedClears, sizes);
        }

        private static bool ExpressionSyntaxHasNamedSource(
            ExpressionSyntax expr,
            Compilation compilation,
            Func<SyntaxTree, SemanticModel>? modelProvider,
            HashSet<ISymbol> visited,
            bool dotNetNamedClears,
            bool sizes)
        {
            if (!compilation.ContainsSyntaxTree(expr.SyntaxTree))
            {
                return false;
            }

            SemanticModel model = modelProvider is not null ? modelProvider(expr.SyntaxTree) : Analysis.CompilationModels.Of(compilation, expr.SyntaxTree);
            return ContainsNamedSource(model.GetOperation(expr), compilation, modelProvider, visited, dotNetNamedClears, sizes);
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
                || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.Int128", "System.UInt128", "System.Half", TimeSpanName));

        /// <summary>
        /// E4 (spec 20.3): true when the constant is an extreme of <paramref name="type"/> itself: <c>T.MinValue</c> or
        /// <c>T.MaxValue</c> of an integer type, or an infinity or <c>±MaxValue</c> of float or double. A constant of another
        /// type (an <c>int.MaxValue</c> in a clamp that works in <c>long</c>) is not an extreme of this one.
        /// The value comes from IOperation.ConstantValue, an untyped object, and this is where it is read.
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

        /// <summary>
        /// The element count a list pattern of discards states, judged as the comparison it equals: <c>[_]</c> is <c>Length == 1</c>, <c>[_, _, ..]</c> is
        /// <c>Length &gt;= 2</c>. <c>[_, ..]</c> is <c>Length &gt; 0</c> and <c>[]</c> is <c>Length == 0</c>: a zero bound, not a count (null).
        /// </summary>
        public static (int Count, bool IsEquality)? CountOfListPattern(IOperation? operation)
        {
            if (operation is not IListPatternOperation list)
            {
                return null;
            }

            var count = 0;
            var slices = 0;
            foreach (var pattern in list.Patterns)
            {
                switch (pattern)
                {
                    case IDiscardPatternOperation or IDeclarationPatternOperation:
                        count++;
                        break;
                    case ISlicePatternOperation { Pattern: null }:
                        slices++;
                        break;
                    default:
                        return null;
                }
            }

            // UGG override: UGG7001
            // Why: the numbers are the shapes of a list pattern, as Roslyn defines them: [_] is one element and no slice, [_, _, ..] is two or more elements and one slice, [_, ..] is one element (a zero bound) and one slice; the counts are of this pattern's elements and slices.
            return slices switch
            {
                0 when count > 0 => (count, true),
                1 when count > 1 => (count, false),
                _ => null,
            };
        }

        /// <summary>True for a list pattern that states an element count (<see cref="CountOfListPattern"/>).</summary>
        public static bool IsCountListPattern(IOperation? operation) => CountOfListPattern(operation) is not null;

        /// <summary>
        /// True for <c>x.GetValueOrDefault()</c> on a nullable value: judged as <c>x ?? 0</c>. The method is identified by its symbol, not by a name: the one
        /// instance method of <c>System.Nullable&lt;T&gt;</c> (found by its special type) that takes nothing and returns T, which is the type's own parameter.
        /// The other members of the type are the properties, <c>Equals</c>, <c>GetHashCode</c>, <c>ToString</c> and the one-parameter overload.
        /// </summary>
        public static bool IsParameterlessGetValueOrDefault(IOperation? operation) =>
            operation is IInvocationOperation { Instance: not null, TargetMethod.OriginalDefinition: { MethodKind: MethodKind.Ordinary, IsStatic: false, Parameters.Length: 0 } method }
            && method.ContainingType.SpecialType == SpecialType.System_Nullable_T
            && method.ReturnType is ITypeParameterSymbol returned
            && SymbolEqualityComparer.Default.Equals(returned, method.ContainingType.TypeParameters[0]);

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

            if (CountOfListPattern(origin) is { } count)
            {
                return (capitalize ? "The count " : "the count ") + count.Count.ToString(CultureInfo.InvariantCulture) + " of the list pattern " + fallbackText;
            }

            if (IsParameterlessGetValueOrDefault(origin))
            {
                return (capitalize ? "The zero " : "the zero ") + "that GetValueOrDefault() gives";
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
                : CountOfListPattern(origin) is { } count
                    ? "This count " + count.Count.ToString(CultureInfo.InvariantCulture) + " of the list pattern " + fallbackText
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
