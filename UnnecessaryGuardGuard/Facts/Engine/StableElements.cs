using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Whether the element a <c>ref readonly</c> iteration variable names stays as it is for the whole iteration.</summary>
    internal static class StableElements
    {
        /// <summary>
        /// The loop runs over an array, or a span of one, and its body runs no other code and writes nothing of the element's type, so
        /// no name of the array, this one or another, changes an element.
        /// </summary>
        public static bool Holds(IOperation root, ILocalSymbol local) =>
            local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is ForEachStatementSyntax statement
            && root.DescendantsAndSelf().OfType<IForEachLoopOperation>().FirstOrDefault(loop => loop.Syntax == statement) is { } found
            && IsArray(found.Collection)
            && !found.Body.DescendantsAndSelf().Any(node => MayChange(node, local.Type));

        private static bool IsArray(IOperation collection)
        {
            IOperation value = collection;
            while (value is IConversionOperation { OperatorMethod: null } conversion)
            {
                value = conversion.Operand;
            }

            if (value is IInvocationOperation { TargetMethod: { Name: "AsSpan" } method, Arguments: var arguments }
                && WellKnown.IsLibraryType(method.ContainingType, "System.MemoryExtensions")
                && !arguments.IsEmpty)
            {
                return IsArray(arguments[0].Value);
            }

            return value.Type is IArrayTypeSymbol;
        }

        // Code the body doesn't show (a call, a creation, an accessor, an operator, a suspension), a write through a pointer, or a write of
        // a value of the element's type.
        private static bool MayChange(IOperation node, ITypeSymbol element) =>
            node switch
            {
                IInvocationOperation or IObjectCreationOperation or ITypeParameterObjectCreationOperation or IDynamicInvocationOperation
                    or IDynamicMemberReferenceOperation or IDynamicIndexerAccessOperation or IDynamicObjectCreationOperation
                    or IEventAssignmentOperation or IAwaitOperation or IInterpolatedStringOperation or IForEachLoopOperation
                    or IUsingOperation or IUsingDeclarationOperation
                    // Its target is a tuple, whatever it writes.
                    or IDeconstructionAssignmentOperation => true,
                IPropertyReferenceOperation property => property.Instance?.Type is not { TypeKind: TypeKind.Array }
                    && property.Instance?.Type?.SpecialType != SpecialType.System_String
                    && !FactContext.IsSpanType(property.Instance?.Type, WellKnown.CompilationOf(property)),
                IConversionOperation conversion => conversion.OperatorMethod is not null,
                IUnaryOperation unary => unary.OperatorMethod is not null,
                IBinaryOperation binary => binary.OperatorMethod is not null,
                IAssignmentOperation assignment => SymbolEqualityComparer.Default.Equals(assignment.Target.Type, element),
                IIncrementOrDecrementOperation increment => increment.OperatorMethod is not null,
                _ => node.Kind is OperationKind.None or OperationKind.YieldReturn or OperationKind.FunctionPointerInvocation,
            };
    }
}
