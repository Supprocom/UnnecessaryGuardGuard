using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Fixed shape: not a limit (spec 20.3). A literal bound that equals the size the walked or cut value has by type or by
    /// construction narrows nothing. E1: a collection created in the same method with exactly that literal size. E2: fixed-size
    /// types (Vector2/3/4, inline arrays, <c>fixed</c> buffers, the bit width of the integer whose bits are walked). E3, zero, is
    /// applied where comparisons and clamps are handled.
    /// </summary>
    internal static class FixedShape
    {
        /// <summary>The sizes the collection is known to have: its creation size (E1) or its type's fixed size (E2).</summary>
        public static ImmutableArray<long> SizesOf(IOperation? collection, ValueFlow flow)
        {
            var operation = ValidityTests.StripConversions(collection);
            var sizes = ImmutableArray.CreateBuilder<long>();
            switch (operation)
            {
                case ILocalReferenceOperation local:
                    foreach (var assignment in flow.AssignmentsOf(local.Local).OfType<IOperation>())
                    {
                        AddCreationSize(ValidityTests.StripConversions(assignment), sizes);
                    }

                    break;
                case IFieldReferenceOperation { Field.IsFixedSizeBuffer: true } buffer:
                    sizes.Add(buffer.Field.FixedSize);
                    break;
                default:
                    AddCreationSize(operation, sizes);
                    break;
            }

            AddTypeSize(operation?.Type, sizes);
            return sizes.ToImmutable();
        }

        /// <summary>The bit width of an integer type; zero when the type is not an integer.</summary>
        public static int BitWidth(ITypeSymbol? type) => type?.SpecialType switch
        {
            SpecialType.System_Byte or SpecialType.System_SByte => 8,
            SpecialType.System_Int16 or SpecialType.System_UInt16 => 16,
            SpecialType.System_Int32 or SpecialType.System_UInt32 => 32,
            SpecialType.System_Int64 or SpecialType.System_UInt64 => 64,
            _ => type is not null && LimitNames.QualifiedName(type) is "System.Int128" or "System.UInt128" ? 128 : 0,
        };

        private static void AddCreationSize(IOperation? creation, ImmutableArray<long>.Builder sizes)
        {
            if (creation is IArrayCreationOperation array)
            {
                if (array.DimensionSizes is [var onlySize] && Literals.IntegerValue(onlySize) is { } size)
                {
                    sizes.Add(size);
                }
                else if (array.Initializer is { } initializer)
                {
                    sizes.Add(initializer.ElementValues.Length);
                }
            }
        }

        private static void AddTypeSize(ITypeSymbol? type, ImmutableArray<long>.Builder sizes)
        {
            if (type is null)
            {
                return;
            }

            switch (LimitNames.QualifiedName(type))
            {
                case "System.Numerics.Vector2":
                    sizes.Add(2);
                    break;
                case "System.Numerics.Vector3":
                    sizes.Add(3);
                    break;
                case "System.Numerics.Vector4":
                case "System.Numerics.Quaternion":
                    sizes.Add(4);
                    break;
                default:
                    break;
            }

            foreach (var attribute in type.GetAttributes())
            {
                if (string.Equals(attribute.AttributeClass?.ToDisplayString(), "System.Runtime.CompilerServices.InlineArrayAttribute", StringComparison.Ordinal)
                    && attribute.ConstructorArguments is [var lengthArgument]
                    && ConstantReads.IntOf(lengthArgument) is { } length)
                {
                    sizes.Add(length);
                }
            }
        }

        /// <summary>The sizes that exempt a bound of a loop whose body shifts by the counter: the bit width of the shifted integer.</summary>
        public static ImmutableArray<long> ShiftedWidths(IOperation loopBody, Func<IOperation, bool> isCounter)
        {
            var widths = new HashSet<long>();
            foreach (var operation in loopBody.DescendantsAndSelf())
            {
                if (operation is IBinaryOperation { OperatorKind: BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift } shift
                    && isCounter(shift.RightOperand)
                    && BitWidth(ValidityTests.StripConversions(shift.LeftOperand)?.Type) is var width and > 0)
                {
                    widths.Add(width);
                }
            }

            return widths.ToImmutableArray();
        }

        /// <summary>
        /// True when <paramref name="literalOrigin"/> equals the integer bit width (or total multi-word bit width) of values shifted
        /// by <paramref name="value"/> inside <paramref name="memberBlocks"/>.
        /// </summary>
        public static bool IsShiftBitWidthBound(IOperation value, IOperation literalOrigin, ImmutableArray<IOperation> memberBlocks)
        {
            if (Literals.IntegerValue(literalOrigin) is not { } boundValue || boundValue <= 0 || (boundValue & 7L) != 0L)
            {
                return false;
            }

            var target = StorageSymbolOf(value);
            if (target is null)
            {
                return false;
            }

            var shiftSymbols = CollectDerivedShiftSymbols(target, memberBlocks);
            var shiftedByWidth = new Dictionary<int, HashSet<ISymbol>>();
            foreach (var block in memberBlocks)
            {
                foreach (var shift in block.DescendantsAndSelf().OfType<IBinaryOperation>())
                {
                    if (shift.OperatorKind is not (BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift)
                        || !MentionsAny(shift.RightOperand, shiftSymbols)
                        || BitWidth(ValidityTests.StripConversions(shift.LeftOperand)?.Type) is not (var width and > 0))
                    {
                        continue;
                    }

                    if (boundValue == width)
                    {
                        return true;
                    }

                    if (StorageSymbolOf(shift.LeftOperand) is { } shiftedValue)
                    {
                        if (!shiftedByWidth.TryGetValue(width, out var set))
                        {
                            set = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
                            shiftedByWidth[width] = set;
                        }

                        set.Add(shiftedValue);
                    }
                }
            }

            // UGG override: UGG7001
            // Why: a width shows a bound only when more than one shifted value shares it, so the question is "more than one"; the count is of this width's values, and no symbol or API gives it.
            return shiftedByWidth.Any(pair => pair.Value.Skip(1).Any() && boundValue == (long)pair.Key * pair.Value.Count);
        }

        private static HashSet<ISymbol> CollectDerivedShiftSymbols(ISymbol target, ImmutableArray<IOperation> memberBlocks)
        {
            var symbols = new HashSet<ISymbol>(SymbolEqualityComparer.Default) { target };
            foreach (var block in memberBlocks)
            {
                foreach (var declarator in block.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>())
                {
                    if (declarator.Initializer?.Value is { } init && MentionsAny(init, symbols))
                    {
                        symbols.Add(declarator.Symbol);
                    }
                }
            }

            return symbols;
        }

        private static bool MentionsAny(IOperation operation, HashSet<ISymbol> symbols) =>
            operation.DescendantsAndSelf().Any(node => StorageSymbolOf(node) is { } candidate && symbols.Contains(candidate));

        private static ISymbol? StorageSymbolOf(IOperation? operation) =>
            ValidityTests.StripConversions(operation) switch
            {
                IParameterReferenceOperation parameter => parameter.Parameter.OriginalDefinition,
                ILocalReferenceOperation local => local.Local,
                _ => null,
            };
    }
}
