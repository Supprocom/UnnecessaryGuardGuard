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
                if (array.DimensionSizes.Length == 1 && Literals.IntegerValue(array.DimensionSizes[0]) is { } size)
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
                    && attribute.ConstructorArguments.Length == 1
                    && ConstantReads.IntOf(attribute.ConstructorArguments[0]) is { } length)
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
    }
}
