using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Contracts
{
    /// <summary>
    /// What a field or property is known to hold: the contracts on what is written into it, and whether a private field is
    /// filled only with values that meet one.
    /// </summary>
    internal static class HeldMembers
    {
        /// <summary>
        /// The member's own contract on what is written into it and, for a property, that of every property it overrides or
        /// implements. An interface may declare only one of the two accessors, so both are asked.
        /// </summary>
        public static IEnumerable<Contract> WriteContracts(UggCompilationState state, ISymbol member) =>
            WriteContracts(state.Compilation, state.Facts, member);

        public static IEnumerable<Contract> WriteContracts(Compilation compilation, CompilationFacts facts, ISymbol member)
        {
            IEnumerable<ISymbol> members = member is IPropertySymbol property
                ? new[] { property.GetMethod, property.SetMethod }
                    .OfType<IMethodSymbol>()
                    .SelectMany(accessor => InterfaceImplementations.CalledThrough(compilation, accessor))
                    .Select(static held => (ISymbol?)held.AssociatedSymbol)
                    .OfType<ISymbol>()
                    .Distinct(SymbolEqualityComparer.Default)
                : new[] { member };
            return members.Where(facts.ContractVisible)
                .Select(static held => Contract.Of(held))
                .OfType<Contract>()
                .Where(static contract => contract.HasClaim);
        }

        /// <summary>
        /// True when every value the private field can hold meets the contract: what it starts with does, and each write is a
        /// constant that does or a setter's <c>value</c> of a property whose every write is held to as much.
        /// </summary>
        public static bool FieldHolds(UggCompilationState state, IFieldSymbol field, Contract contract) =>
            FieldHolds(
                state.Compilation,
                state.Facts,
                (function, root) => state.GetOrCreateCurrentStrictMethodFacts(function, root),
                field,
                contract);

        public static bool FieldHolds(
            Compilation compilation,
            CompilationFacts facts,
            Func<IMethodSymbol, IOperation, MethodFacts?> resolveFacts,
            IFieldSymbol field,
            Contract contract)
        {
            if (field.DeclaredAccessibility != Accessibility.Private
                || field.IsConst
                || field.AssociatedSymbol is not null
                || !(field.Type.SpecialType == SpecialType.System_String || (field.Type.IsValueType && field.Type.SpecialType != SpecialType.None))
                || contract.ClaimsElements(field.Type)
                || facts.IsWrittenBehindTheCode(field)
                || field.DeclarationsIn(compilation).FirstOrDefault()?.GetSyntax() is not VariableDeclaratorSyntax declarator
                || !StartsMet(compilation, facts, field, declarator, contract))
            {
                return false;
            }

            foreach (SyntaxReference declaration in field.ContainingType.DeclarationsIn(compilation))
            {
                SyntaxNode type = declaration.GetSyntax();
                SemanticModel model = CompilationModels.Of(compilation, type.SyntaxTree);
                foreach (IdentifierNameSyntax name in type.DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (string.Equals(name.Identifier.ValueText, field.Name, StringComparison.Ordinal)
                        && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, field.OriginalDefinition)
                        && !UseKeeps(compilation, facts, resolveFacts, model, name, field, contract))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // A use of the field that only reads it, or writes it a value that meets the contract.
        private static bool UseKeeps(
            Compilation compilation,
            CompilationFacts facts,
            Func<IMethodSymbol, IOperation, MethodFacts?> resolveFacts,
            SemanticModel model,
            IdentifierNameSyntax name,
            IFieldSymbol field,
            Contract contract)
        {
            ExpressionSyntax use = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
            if (use.Parent is RefExpressionSyntax
                || use.Parent.IsKind(SyntaxKind.AddressOfExpression)
                || use.Parent.IsKind(SyntaxKind.PreIncrementExpression)
                || use.Parent.IsKind(SyntaxKind.PreDecrementExpression)
                || use.Parent.IsKind(SyntaxKind.PostIncrementExpression)
                || use.Parent.IsKind(SyntaxKind.PostDecrementExpression)
                || model.GetOperation(use)?.Parent is IArgumentOperation { Parameter.RefKind: not RefKind.None }
                || (use.Parent is ArgumentSyntax { Parent: TupleExpressionSyntax } && use.Ancestors().OfType<AssignmentExpressionSyntax>().Any(assigned => assigned.Left.Span.Contains(use.Span))))
            {
                return false;
            }

            if (use.Parent is not AssignmentExpressionSyntax assignment || assignment.Left != use)
            {
                return true;
            }

            if (!assignment.IsKind(SyntaxKind.SimpleAssignmentExpression))
            {
                return false;
            }

            // A setter's `value` is checked where the property is written, not where the setter passes it on.
            return IsCheckedSettersValue(compilation, facts, model, assignment.Right, contract)
                || ProvenAtTheWrite(resolveFacts, model, assignment, field.Type, contract);
        }

        /// <summary>
        /// True when the expression is a setter's <c>value</c>, unchanged in the setter, and every write of the property is
        /// checked against a contract at least as tight.
        /// </summary>
        public static bool IsCheckedSettersValue(UggCompilationState state, SemanticModel model, ExpressionSyntax expression, Contract contract) =>
            IsCheckedSettersValue(state.Compilation, state.Facts, model, expression, contract);

        public static bool IsCheckedSettersValue(Compilation compilation, CompilationFacts facts, SemanticModel model, ExpressionSyntax expression, Contract contract) =>
            model.GetSymbolInfo(expression).Symbol is IParameterSymbol
            {
                ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.PropertySet, AssociatedSymbol: IPropertySymbol { IsIndexer: false } property } setter,
            } value
            && expression.FirstAncestorOrSelf<AccessorDeclarationSyntax>() is { } accessor
            && !accessor.DescendantNodes().OfType<IdentifierNameSyntax>().Any(use =>
                SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(use).Symbol, value) && Changes(use))
            && SetterHolds(compilation, facts, property, setter, contract);

        private static bool Changes(IdentifierNameSyntax use) =>
            use.Parent is RefExpressionSyntax
            || (use.Parent is AssignmentExpressionSyntax assigned && assigned.Left == use)
            || use.Parent.IsKind(SyntaxKind.PreIncrementExpression)
            || use.Parent.IsKind(SyntaxKind.PreDecrementExpression)
            || use.Parent.IsKind(SyntaxKind.PostIncrementExpression)
            || use.Parent.IsKind(SyntaxKind.PostDecrementExpression)
            || use.Parent.IsKind(SyntaxKind.AddressOfExpression)
            || (use.Parent is ArgumentSyntax argument && (argument.RefKindKeyword.IsKind(SyntaxKind.RefKeyword) || argument.RefKindKeyword.IsKind(SyntaxKind.OutKeyword)))
            || use.Parent is ArgumentSyntax { Parent: TupleExpressionSyntax { Parent: AssignmentExpressionSyntax } };

        // Every way to write the property is checked against a contract at least as tight.
        private static bool SetterHolds(Compilation compilation, CompilationFacts facts, IPropertySymbol property, IMethodSymbol setter, Contract contract)
        {
            if (GivesNoRange(facts, property) || facts.IsWrittenBehindTheCode(property))
            {
                return false;
            }

            return InterfaceImplementations.CalledThrough(compilation, setter).All(route =>
                route.AssociatedSymbol is { } written
                && (SymbolEqualityComparer.Default.Equals(written, property) || !facts.IsOpenToOutside(written))
                && WriteContracts(compilation, facts, written).Any(asked => asked.IsAtLeastAsTightAs(contract)));
        }

        // Code outside a packable library writes what it likes into a member it can reach.
        private static bool GivesNoRange(CompilationFacts facts, ISymbol member) =>
            member switch
            {
                IFieldSymbol { IsReadOnly: false } field => facts.IsOpenInALibrary(field),
                IPropertySymbol { SetMethod: { } setter } => facts.IsOpenInALibrary(setter),
                _ => false,
            };

        // The initializer puts a value in the range there, or nothing can read the field before it holds one.
        private static bool StartsMet(Compilation compilation, CompilationFacts facts, IFieldSymbol field, VariableDeclaratorSyntax declarator, Contract contract)
        {
            if (!facts.StartsWithin(field, contract))
            {
                return false;
            }

            if (declarator.Initializer is not { } initializer)
            {
                return true;
            }

            IOperation? start = Converted(CompilationModels.Of(compilation, initializer.SyntaxTree), initializer.Value);
            return start switch
            {
                { ConstantValue.HasValue: true } constant => contract.ValueProven(field.Type, FactEvaluator.FromConstant(constant.Type, constant.ConstantValue.Value)),
                // A primary constructor's parameter is checked at each creation.
                IParameterReferenceOperation { Parameter: { } given } => Contract.Of(given) is { } asked && asked.IsAtLeastAsTightAs(contract),
                _ => false,
            };
        }

        // The value as the member receives it: an integer constant written into a floating-point member is a floating-point one.
        private static IOperation? Converted(SemanticModel model, ExpressionSyntax expression)
        {
            IOperation? value = model.GetOperation(expression);
            while (value?.Parent is IConversionOperation { IsImplicit: true } conversion && conversion.Syntax == value.Syntax)
            {
                value = conversion;
            }

            return value;
        }

        // The proof a write into a member under contract gets, with what is known at that write: a checked argument counts.
        private static bool ProvenAtTheWrite(
            Func<IMethodSymbol, IOperation, MethodFacts?> resolveFacts,
            SemanticModel model,
            AssignmentExpressionSyntax written,
            ITypeSymbol type,
            Contract contract)
        {
            if (model.GetOperation(written) is not ISimpleAssignmentOperation { IsRef: false } assignment)
            {
                return false;
            }

            IOperation root = assignment;
            IMethodSymbol? function = null;
            while (function is null && root.Parent is { } parent)
            {
                root = parent;
                function = root switch
                {
                    IAnonymousFunctionOperation lambda => lambda.Symbol,
                    ILocalFunctionOperation local => local.Symbol,
                    _ => null,
                };
            }

            function ??= model.GetEnclosingSymbol(written.SpanStart) as IMethodSymbol;
            MethodFacts? facts = function is null ? null : resolveFacts(function, root);
            return ContractChecker.ValueProven(contract, type, assignment.Value, facts);
        }
    }
}
