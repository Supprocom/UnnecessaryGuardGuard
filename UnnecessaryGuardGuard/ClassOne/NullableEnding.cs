using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Deleting a null check of a value the compiler still sees as maybe null leaves a CS86xx behind. The end of such a
    /// finding names the way out: drop the '?' where every write to the declaration is non-null and all of them are seen,
    /// and otherwise '!' with its override.
    /// </summary>
    internal static class NullableEnding
    {
        private const string Delete = " Delete this check.";

        public static string Apply(string message, SyntaxNode check, UggCompilationState state)
        {
            if (!message.EndsWith(Delete, StringComparison.Ordinal))
            {
                return message;
            }

            var model = state.GetSemanticModel(check.SyntaxTree);
            foreach (var operand in TestedForNull(model.GetOperation(check)))
            {
                if (model.GetTypeInfo(operand).Nullability.FlowState != Microsoft.CodeAnalysis.NullableFlowState.MaybeNull)
                {
                    continue;
                }

                var declared = SourceOfTheMark(model, model.GetSymbolInfo(operand).Symbol);
                var name = declared is IMethodSymbol ? operand.ToString() : declared?.Name ?? operand.ToString();
                var ending = declared is not null && CanDropTheMark(declared, state)
                    ? " Delete this check and declare '" + name + "' without '?'."
                    : " Delete this check and write '" + name + "!' where the compiler then warns, with '// UGG override: UGG4003' and a Why: that says why it can't be null.";
                return message.Substring(0, message.Length - Delete.Length) + ending;
            }

            return message;
        }

        // The expressions the check compares with null, matches against null, or hands to a parameter that says so.
        private static IEnumerable<ExpressionSyntax> TestedForNull(IOperation? check)
        {
            if (check is null)
            {
                yield break;
            }

            foreach (var operation in check.DescendantsAndSelf())
            {
                var tested = operation switch
                {
                    IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison when IsNull(comparison.RightOperand) => comparison.LeftOperand,
                    IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison when IsNull(comparison.LeftOperand) => comparison.RightOperand,
                    IIsPatternOperation pattern => pattern.Value,
                    ICoalesceOperation coalesce => coalesce.Value,
                    IConditionalAccessOperation access => access.Operation,
                    IArgumentOperation { Parameter: { } parameter } argument when SaysNullness(parameter) => argument.Value,
                    _ => null,
                };
                while (tested is IConversionOperation conversion)
                {
                    tested = conversion.Operand;
                }

                if (tested?.Syntax is ExpressionSyntax expression)
                {
                    yield return expression;
                }
            }
        }

        private static bool SaysNullness(IParameterSymbol parameter) =>
            parameter.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString()
                is "System.Diagnostics.CodeAnalysis.NotNullAttribute" or "System.Diagnostics.CodeAnalysis.NotNullWhenAttribute");

        private static bool IsNull(IOperation operation)
        {
            while (operation is IConversionOperation conversion)
            {
                operation = conversion.Operand;
            }

            return operation.ConstantValue is { HasValue: true, Value: null };
        }

        // A `var` or pattern local takes its '?' from what it is made of.
        private static ISymbol? SourceOfTheMark(SemanticModel model, ISymbol? symbol)
        {
            var seen = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            while (symbol is ILocalSymbol local && seen.Add(local) && local.DeclaringSyntaxReferences is [var reference])
            {
                var source = reference.GetSyntax() switch
                {
                    VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Type.IsVar: true }, Initializer.Value: var value } => value,
                    SingleVariableDesignationSyntax designation => designation.FirstAncestorOrSelf<IsPatternExpressionSyntax>()?.Expression,
                    _ => null,
                };
                if (source is null || !model.SyntaxTree.Equals(source.SyntaxTree))
                {
                    break;
                }

                symbol = model.GetSymbolInfo(source).Symbol;
            }

            return symbol;
        }

        // True when the '?' stands in this project's source, nothing else fixes the signature, and every write is non-null.
        private static bool CanDropTheMark(ISymbol declared, UggCompilationState state)
        {
            if (declared.DeclaringSyntaxReferences is not [var reference])
            {
                return false;
            }

            var declaration = reference.GetSyntax();
            var tree = declaration.SyntaxTree;
            if (!state.Compilation.ContainsSyntaxTree(tree) || !state.IsAnalyzed(tree) || MarkOf(declaration) is not NullableTypeSyntax)
            {
                return false;
            }

            var member = declared is IParameterSymbol or ILocalSymbol ? declared.ContainingSymbol : declared;
            if (FixedElsewhere(member))
            {
                return false;
            }

            return declared switch
            {
                IParameterSymbol parameter => ParameterTakesOnlyNonNull(parameter, declaration, state),
                ILocalSymbol local => declaration.FirstAncestorOrSelf<MemberDeclarationSyntax>() is { } owner
                    && declaration is VariableDeclaratorSyntax { Initializer: { } initializer }
                    && IsNotNull(initializer.Value, state)
                    && AssignmentsAreNotNull(owner, local, state),
                IFieldSymbol { DeclaredAccessibility: Accessibility.Private } field => declaration is VariableDeclaratorSyntax { Initializer: { } initializer }
                    && IsNotNull(initializer.Value, state)
                    && TypeAssignmentsAreNotNull(field, state),
                IMethodSymbol method => ReturnsOnlyNonNull(method, declaration, state),
                _ => false,
            };
        }

        private static TypeSyntax? MarkOf(SyntaxNode declaration) => declaration switch
        {
            ParameterSyntax parameter => parameter.Type,
            VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax variables } => variables.Type,
            MethodDeclarationSyntax method => method.ReturnType,
            LocalFunctionStatementSyntax function => function.ReturnType,
            _ => null,
        };

        // A signature a base class, an interface or another part gives.
        private static bool FixedElsewhere(ISymbol member)
        {
            if (member.IsOverride || (member is IMethodSymbol method && (method.ExplicitInterfaceImplementations.Length > 0 || method.PartialDefinitionPart is not null || method.PartialImplementationPart is not null)))
            {
                return true;
            }

            return member.ContainingType is { } type && type.AllInterfaces
                .SelectMany(face => face.GetMembers())
                .Any(required => SymbolEqualityComparer.Default.Equals(type.FindImplementationForInterfaceMember(required), member));
        }

        private static bool ParameterTakesOnlyNonNull(IParameterSymbol parameter, SyntaxNode declaration, UggCompilationState state)
        {
            if (parameter.RefKind != RefKind.None
                || parameter.ContainingSymbol is not IMethodSymbol method
                || (parameter.HasExplicitDefaultValue && parameter.ExplicitDefaultValue is null)
                || state.Facts.AnalyzedCallersOf(method) is not { } sites)
            {
                return false;
            }

            var passed = sites.SelectMany(site => site.Arguments)
                .Where(argument => argument.Parameter is { } received && received.Ordinal == parameter.Ordinal && argument.ArgumentKind != ArgumentKind.DefaultValue);
            return passed.All(argument => argument.Value.Syntax is ExpressionSyntax value && IsNotNull(value, state))
                && declaration.Parent?.Parent is { } body
                && AssignmentsAreNotNull(body, parameter, state);
        }

        private static bool ReturnsOnlyNonNull(IMethodSymbol method, SyntaxNode declaration, UggCompilationState state)
        {
            if (method.IsAsync || method.DeclaredAccessibility is Accessibility.Public && state.Facts.AnalyzedCallersOf(method) is null)
            {
                return false;
            }

            var returned = declaration.DescendantNodes(node => node == declaration || node is not (LocalFunctionStatementSyntax or LambdaExpressionSyntax))
                .Select(node => node switch
                {
                    ReturnStatementSyntax { Expression: { } value } => value,
                    ArrowExpressionClauseSyntax arrow when arrow.Parent == declaration => arrow.Expression,
                    _ => null,
                })
                .OfType<ExpressionSyntax>()
                .ToList();
            return returned.Count > 0 && returned.All(value => IsNotNull(value, state));
        }

        private static bool TypeAssignmentsAreNotNull(IFieldSymbol field, UggCompilationState state) =>
            field.ContainingType.DeclaringSyntaxReferences.All(part => AssignmentsAreNotNull(part.GetSyntax(), field, state));

        // Every assignment to the symbol below the node gives a non-null value, and nothing writes it by reference.
        private static bool AssignmentsAreNotNull(SyntaxNode scope, ISymbol symbol, UggCompilationState state)
        {
            var model = state.GetSemanticModel(scope.SyntaxTree);
            bool Names(ExpressionSyntax expression) => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(expression).Symbol, symbol);
            return scope.DescendantNodes().All(node => node switch
            {
                AssignmentExpressionSyntax { Left: TupleExpressionSyntax tuple } => !tuple.Arguments.Any(argument => Names(argument.Expression)),
                AssignmentExpressionSyntax assignment when Names(assignment.Left) => IsNotNull(assignment.Right, state),
                ArgumentSyntax argument when !argument.RefOrOutKeyword.IsKind(SyntaxKind.None) && !argument.RefOrOutKeyword.IsKind(SyntaxKind.InKeyword) => !Names(argument.Expression),
                RefExpressionSyntax reference => !Names(reference.Expression),
                _ => true,
            });
        }

        private static bool IsNotNull(ExpressionSyntax value, UggCompilationState state) =>
            state.GetSemanticModel(value.SyntaxTree).GetTypeInfo(value).Nullability.FlowState == Microsoft.CodeAnalysis.NullableFlowState.NotNull;
    }
}
