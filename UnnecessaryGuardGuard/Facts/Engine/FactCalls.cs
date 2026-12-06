using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Which operations count as a call for the rule that calls remove facts about fields and elements.</summary>
    internal static class FactCalls
    {
        /// <summary>
        /// True when the operation can run code of the program or change what other code sees: an invocation outside
        /// the operation table, a constructor, a property access, <c>await</c> and <c>lock</c>.
        /// </summary>
        public static bool IsKillingCall(IOperation operation) =>
            operation switch
            {
                IInvocationOperation invocation => !IsOperationTable(invocation.TargetMethod),
                IObjectCreationOperation creation => creation.Constructor is { } constructor && !IsOperationTable(constructor),
                IPropertyReferenceOperation property => !IsLibraryProperty(property.Property) && !IsPlainAutoProperty(property.Property),
                IEventReferenceOperation => true,
                IAwaitOperation => true,
                ILockOperation => true,
                _ => false,
            };

        /// <summary>True for the methods of System.Math, System.MathF, and of the built-in types such as string and double.</summary>
        public static bool IsOperationTable(IMethodSymbol method)
        {
            INamedTypeSymbol type = method.ContainingType;
            if (type.SpecialType != SpecialType.None)
            {
                return type.SpecialType != SpecialType.System_Object;
            }

            return IsMathType(type);
        }

        /// <summary>Ordinal equality of two names.</summary>
        public static bool NameIs(string actual, string expected) => string.Equals(actual, expected, System.StringComparison.Ordinal);

        /// <summary>True for System.Math and System.MathF.</summary>
        public static bool IsMathType(INamedTypeSymbol type) =>
            FactTypes.IsInSystemNamespace(type) && type.Name is "Math" or "MathF";

        /// <summary>
        /// True for an auto-property that no subclass can replace: its accessors are generated and only read or write
        /// the backing field.
        /// </summary>
        public static bool IsPlainAutoProperty(IPropertySymbol property) =>
            !property.IsVirtual
            && !property.IsAbstract
            && !property.IsOverride
            && property.ExplicitInterfaceImplementations.IsEmpty
            && property.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property));

        /// <summary>True for a property of a library type in a System namespace, such as Array.Length.</summary>
        public static bool IsLibraryProperty(IPropertySymbol property) =>
            FactTypes.IsInSystemNamespace(property) && !property.Locations.Any(static location => location.IsInSource);
    }
}
