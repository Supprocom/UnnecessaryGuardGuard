using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>What takes a value in a time position: whether it is the analysed code's own, and whether it can be a time limit at all.</summary>
    internal static class TimeLimitFlow
    {
        // .NET's time values: their members compute with a TimeSpan (an offset, an amount) and never wait.
        private static readonly string[] TimeValueTypes =
        {
            "System.DateTime", "System.DateTimeOffset", "System.DateOnly", "System.TimeOnly", "System.TimeSpan",
            "System.TimeZoneInfo", "System.TimeZoneInfo+AdjustmentRule", "System.TimeZoneInfo+TransitionTime",
        };

        /// <summary>The parameter or property a value is handed to directly, or null.</summary>
        public static ISymbol? TargetOf(IOperation value)
        {
            var current = value;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current.Parent switch
            {
                IArgumentOperation argument => argument.Parameter,
                ISimpleAssignmentOperation assignment when ValidityTests.StripConversions(assignment.Target) is IPropertyReferenceOperation target => target.Property,
                _ => null,
            };
        }

        /// <summary>False where the declared type is not TimeSpan (a type parameter) or the member belongs to a .NET time value.</summary>
        public static bool CanBeTimeLimit(ISymbol target, Compilation compilation)
        {
            var type = target.OriginalDefinition switch
            {
                IParameterSymbol parameter => parameter.Type,
                IPropertySymbol property => property.Type,
                _ => null,
            };
            if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, TypeArguments: [var underlying] })
            {
                type = underlying;
            }

            return type is not null
                && WellKnown.IsLibraryType(type, "System.TimeSpan")
                && (IsOwn(target, compilation) || !WellKnown.IsLibraryType(target.ContainingType, TimeValueTypes));
        }

        /// <summary>True for a .NET parameter that takes the UTC offset of a time, or the change a daylight saving rule makes to it.</summary>
        public static bool IsUtcOffset(ISymbol? target) =>
            target is IParameterSymbol { ContainingSymbol: IMethodSymbol method } parameter
            && WellKnown.IsLibraryType(parameter.Type, "System.TimeSpan")
            && ((WellKnown.IsLibraryType(method.ContainingType, "System.DateTimeOffset") && (method.MethodKind == MethodKind.Constructor || string.Equals(method.Name, "ToOffset", StringComparison.Ordinal)))
                || (WellKnown.IsLibraryType(method.ContainingType, "System.TimeZoneInfo") && string.Equals(method.Name, "CreateCustomTimeZone", StringComparison.Ordinal))
                || (WellKnown.IsLibraryType(method.ContainingType, "System.TimeZoneInfo+AdjustmentRule") && string.Equals(method.Name, "CreateAdjustmentRule", StringComparison.Ordinal)));

        public static bool IsOwn(ISymbol symbol, Compilation compilation) =>
            SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, compilation.Assembly);
    }
}
