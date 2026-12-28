using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// The literal 1 in <c>x &lt; 1</c> or <c>x &gt;= 1</c>, where <c>x</c> is an integer that can't be negative (a count or a length):
    /// the test is a test against zero.
    /// </summary>
    internal static class CountAgainstOne
    {
        /// <summary>The compared value as written and the zero form of its test, or null for any other literal.</summary>
        public static (string Count, string ZeroForm)? Of(IOperation? literal, CompilationFacts facts)
        {
            if (literal is not ILiteralOperation || Literals.IntegerValue(literal) is not { } number || number != System.Numerics.BigInteger.One)
            {
                return null;
            }

            var operand = literal;
            while (operand.Parent is IParenthesizedOperation or IConversionOperation)
            {
                operand = operand.Parent;
            }

            if (operand.Parent is not IBinaryOperation binary)
            {
                return null;
            }

            var literalOnTheRight = ReferenceEquals(binary.RightOperand, operand);
            var zeroForm = binary.OperatorKind switch
            {
                BinaryOperatorKind.LessThan when literalOnTheRight => "<= 0",
                BinaryOperatorKind.GreaterThan when !literalOnTheRight => "<= 0",
                BinaryOperatorKind.GreaterThanOrEqual when literalOnTheRight => "> 0",
                BinaryOperatorKind.LessThanOrEqual when !literalOnTheRight => "> 0",
                _ => null,
            };
            var value = ValidityTests.StripConversions(literalOnTheRight ? binary.LeftOperand : binary.RightOperand);
            return zeroForm is not null && value is not null && IsNeverNegative(value, facts)
                ? (value.Syntax.ToString(), zeroForm)
                : null;
        }

        private static bool IsNeverNegative(IOperation value, CompilationFacts facts)
        {
            if (value.Type is not { } type)
            {
                return false;
            }

            if (type.SpecialType is SpecialType.System_Byte or SpecialType.System_UInt16 or SpecialType.System_UInt32 or SpecialType.System_UInt64 or SpecialType.System_UIntPtr)
            {
                return true;
            }

            if (!Literals.IsQuantityType(type))
            {
                return false;
            }

            return value switch
            {
                IPropertyReferenceOperation property =>
                    (value.SemanticModel is { } model
                        && IdentityUse.PropertyFact(property.Property, property.Instance?.Type, model.Compilation) is not null)
                    || facts.FactOf(property.Property.OriginalDefinition).Range.Lo is >= 0,
                IFieldReferenceOperation field => facts.FactOf(field.Field.OriginalDefinition).Range.Lo is >= 0,
                IInvocationOperation call => IsLinqCount(call) || ReturnsNeverNegative(call.TargetMethod, facts),
                ILocalReferenceOperation local => InitializerIsNeverNegative(local, facts),
                _ => false,
            };
        }

        private static bool IsLinqCount(IInvocationOperation call) =>
            call.TargetMethod is { Name: "Count" or "LongCount", ContainingType: { } owner }
            && Facts.Engine.WellKnown.IsLibraryType(owner, "System.Linq.Enumerable", "System.Linq.Queryable");

        // A method that may be replaced by an override promises nothing about what it returns.
        private static bool ReturnsNeverNegative(IMethodSymbol method, CompilationFacts facts) =>
            !(method.IsAbstract || method.IsVirtual || method.IsOverride || method.ContainingType?.TypeKind == TypeKind.Interface)
            && facts.FactOf(method.OriginalDefinition).Range.Lo is >= 0;

        // A local that is given its value once, where it is declared, holds that value.
        private static bool InitializerIsNeverNegative(ILocalReferenceOperation reference, CompilationFacts facts)
        {
            if (reference.SemanticModel is not { } model
                || reference.Local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not VariableDeclaratorSyntax { Initializer.Value: { } initial } declaration
                || declaration.FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } member
                || ValidityTests.StripConversions(model.GetOperation(initial)) is not { } initialValue)
            {
                return false;
            }

            var written = member.DescendantNodes().OfType<IdentifierNameSyntax>()
                .Where(name => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, reference.Local))
                .Any(IsWrittenAt);
            return !written && IsNeverNegative(initialValue, facts);
        }

        internal static bool IsWrittenAt(IdentifierNameSyntax name) =>
            name.Parent switch
            {
                AssignmentExpressionSyntax assignment => assignment.Left == name,
                PrefixUnaryExpressionSyntax prefix => prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression) || prefix.IsKind(SyntaxKind.AddressOfExpression),
                PostfixUnaryExpressionSyntax postfix => postfix.IsKind(SyntaxKind.PostIncrementExpression) || postfix.IsKind(SyntaxKind.PostDecrementExpression),
                ArgumentSyntax argument => !argument.RefKindKeyword.IsKind(SyntaxKind.None),
                RefExpressionSyntax => true,
                _ => false,
            };
    }
}
