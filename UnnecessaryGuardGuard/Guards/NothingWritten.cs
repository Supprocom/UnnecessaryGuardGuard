using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Writes that put a variable back to nothing: <c>n = 0</c>, <c>name = null</c>, <c>list = []</c>, <c>x = default</c>. What is printed or
    /// logged of it later says nothing of what was passed over or replaced. A false and a named member of an enum are answers, so they are
    /// not among them.
    /// </summary>
    internal static class NothingWritten
    {
        public static bool Puts(IOperation node) => node is ISimpleAssignmentOperation assignment && IsNothing(assignment.Value);

        /// <summary>A value that says nothing. In <c>a = b = 0</c> the value of the outer write is that of the inner one.</summary>
        public static bool IsNothing(IOperation written)
        {
            var value = ValidityTests.StripConversions(written) ?? written;
            return value switch
            {
                ISimpleAssignmentOperation chained => IsNothing(chained.Value),
                IFieldReferenceOperation { Field.ContainingType.TypeKind: TypeKind.Enum } => false,
                _ => value is IDefaultValueOperation || IsEmpty(value) || IsDotNetEmpty(value) || ConstantReads.IsNull(value)
                    || ConstantReads.IsZero(value) || ConstantReads.IsNulCharacter(value),
            };
        }

        /// <summary>An empty string, array or collection.</summary>
        public static bool IsEmpty(IOperation value) => value switch
        {
            ICollectionExpressionOperation collection => collection.Elements.IsEmpty,
            IArrayCreationOperation array => array.Initializer is null or { ElementValues.IsEmpty: true } && array.DimensionSizes.Any(ConstantReads.IsZero),
            IObjectCreationOperation { Type: INamedTypeSymbol type } creation => creation.Initializer is null or { Initializers.IsEmpty: true }
                && IsEnumerable(type) && creation.Arguments.All(argument => BringsNoElements(type, argument.Parameter)),
            IInvocationOperation { TargetMethod: { IsStatic: true, Name: "Empty", Parameters.IsEmpty: true } method } =>
                method.ContainingType.SpecialType == SpecialType.System_Array || IsLinq(method),
            IMemberReferenceOperation member when IsDotNetEmpty(member) => IsEnumerable(member.Type),
            _ => value.ConstantValue is { HasValue: true, Value: string { Length: 0 } },
        };

        public static bool IsLinq(IMethodSymbol method) =>
            WellKnown.IsLibraryType(method.ContainingType, "System.Linq.Enumerable");

        // The static `Empty` of a .NET type: string.Empty, ImmutableArray<T>.Empty, Guid.Empty.
        private static bool IsDotNetEmpty(IOperation value) =>
            value is IMemberReferenceOperation { Member: { IsStatic: true, Name: "Empty" } member }
            && member is IFieldSymbol or IPropertySymbol
            && DotNetAssemblies.IsSignedAsDotNet(member);

        private static bool IsEnumerable(ITypeSymbol? type) =>
            type is not null && type.AllInterfaces.Any(face => face.SpecialType == SpecialType.System_Collections_IEnumerable);

        // A comparer brings no element. Nor does a number given to a generic collection of .NET, where it is the capacity.
        private static bool BringsNoElements(INamedTypeSymbol collection, IParameterSymbol? parameter) =>
            parameter is not null
            && (WellKnown.IsLibraryType(
                    parameter.Type, "System.Collections.Generic.IEqualityComparer`1", "System.Collections.Generic.IComparer`1")
                || (parameter.Type.SpecialType == SpecialType.System_Int32 && collection.IsGenericType && DotNetAssemblies.IsSignedAsDotNet(collection)));
    }
}
