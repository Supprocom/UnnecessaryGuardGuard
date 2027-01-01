using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Writes that put a variable back to nothing: <c>n = 0</c>, <c>name = null</c>, <c>list = []</c>, <c>x = default</c>. What is printed or
    /// logged of it later says nothing of what was passed over or replaced. A false is an answer, so it is not among them.
    /// </summary>
    internal static class NothingWritten
    {
        public static bool Puts(IOperation node)
        {
            if (node is not ISimpleAssignmentOperation assignment)
            {
                return false;
            }

            var value = ValidityTests.StripConversions(assignment.Value) ?? assignment.Value;
            return value is IDefaultValueOperation || IsEmpty(value) || ConstantReads.IsNull(value) || ConstantReads.IsZero(value);
        }

        /// <summary>An empty string, array or collection.</summary>
        public static bool IsEmpty(IOperation value) => value switch
        {
            ICollectionExpressionOperation collection => collection.Elements.IsEmpty,
            IObjectCreationOperation creation => creation.Arguments.IsEmpty && creation.Initializer is null or { Initializers.IsEmpty: true }
                && creation.Type is INamedTypeSymbol type && type.AllInterfaces.Any(face => face.SpecialType == SpecialType.System_Collections_IEnumerable),
            IInvocationOperation { TargetMethod: { IsStatic: true, Name: "Empty", Parameters.IsEmpty: true } method } =>
                method.ContainingType.SpecialType == SpecialType.System_Array || IsLinq(method),
            IFieldReferenceOperation { Field: { IsStatic: true, Name: "Empty", ContainingType.SpecialType: SpecialType.System_String } } => true,
            _ => value.ConstantValue is { HasValue: true, Value: string { Length: 0 } },
        };

        public static bool IsLinq(IMethodSymbol method) =>
            UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(method.ContainingType, "System.Linq.Enumerable");
    }
}
