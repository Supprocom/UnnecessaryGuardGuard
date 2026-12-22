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
    /// What a field or property is known to hold: the contracts on what is written into it, whether the value it has before
    /// any write meets them, and whether a private field is filled only with values that do.
    /// </summary>
    internal static class HeldMembers
    {
        /// <summary>
        /// The member's own contract on what is written into it and, for a property, that of every property it overrides or
        /// implements. An interface may declare only one of the two accessors, so both are asked.
        /// </summary>
        public static IEnumerable<Contract> WriteContracts(UggCompilationState state, ISymbol member)
        {
            IEnumerable<ISymbol> members = member is IPropertySymbol property
                ? new[] { property.GetMethod, property.SetMethod }
                    .OfType<IMethodSymbol>()
                    .SelectMany(accessor => InterfaceImplementations.CalledThrough(state.Compilation, accessor))
                    .Select(static held => (ISymbol?)held.AssociatedSymbol)
                    .OfType<ISymbol>()
                    .Distinct(SymbolEqualityComparer.Default)
                : new[] { member };
            return members.Where(state.Facts.ContractVisible)
                .Select(static held => Contract.Of(held))
                .OfType<Contract>()
                .Where(static contract => contract.HasClaim);
        }

        /// <summary>
        /// The fields and auto-properties that nothing gives a value before they can be read, and whose type's default does not
        /// meet a contract on them.
        /// </summary>
        public static IEnumerable<(ISymbol Member, Contract Contract)> UnmetDefaults(UggCompilationState state)
        {
            foreach (INamedTypeSymbol type in SourceTypes(state.Compilation))
            {
                if (type.TypeKind is not (TypeKind.Class or TypeKind.Struct))
                {
                    continue;
                }

                foreach (ISymbol member in type.GetMembers())
                {
                    IFieldSymbol? storage = member switch
                    {
                        IFieldSymbol { IsConst: false, IsImplicitlyDeclared: false } field => field,
                        IPropertySymbol property => TrackedValue.BackingFieldOf(property),
                        _ => null,
                    };
                    if (storage is null
                        || member.DeclaringSyntaxReferences.FirstOrDefault() is not { } reference
                        || !state.IsAnalyzed(reference.SyntaxTree)
                        || HasInitializerOrParameter(reference.GetSyntax())
                        || GivesNoRange(state, member))
                    {
                        continue;
                    }

                    foreach (Contract contract in WriteContracts(state, member))
                    {
                        if (!StartsMet(state, member, storage.Type, contract))
                        {
                            yield return (member, contract);
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// True when every value the private field can hold meets the contract: what it starts with does, and each write is a
        /// constant that does or a setter's <c>value</c> of a property whose every write is held to as much.
        /// </summary>
        public static bool FieldHolds(UggCompilationState state, IFieldSymbol field, Contract contract)
        {
            if (field.DeclaredAccessibility != Accessibility.Private
                || field.IsConst
                || field.AssociatedSymbol is not null
                || !(field.Type.SpecialType == SpecialType.System_String || (field.Type.IsValueType && field.Type.SpecialType != SpecialType.None))
                || contract.ClaimsElements(field.Type)
                || state.Facts.IsWrittenBehindTheCode(field)
                || field.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not VariableDeclaratorSyntax declarator
                || !StartsMet(state, field, field.Type, declarator, contract))
            {
                return false;
            }

            foreach (SyntaxReference declaration in field.ContainingType.DeclaringSyntaxReferences)
            {
                SyntaxNode type = declaration.GetSyntax();
                SemanticModel model = CompilationModels.Of(state.Compilation, type.SyntaxTree);
                foreach (IdentifierNameSyntax name in type.DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (string.Equals(name.Identifier.ValueText, field.Name, StringComparison.Ordinal)
                        && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, field.OriginalDefinition)
                        && !UseKeeps(state, model, name, field, contract))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // A use of the field that only reads it, or writes it a value that meets the contract.
        private static bool UseKeeps(UggCompilationState state, SemanticModel model, IdentifierNameSyntax name, IFieldSymbol field, Contract contract)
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

            if (Converted(model, assignment.Right) is { ConstantValue.HasValue: true } constant)
            {
                return ConstantMeets(contract, field.Type, constant);
            }

            return model.GetSymbolInfo(assignment.Right).Symbol is IParameterSymbol
            {
                ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.PropertySet, AssociatedSymbol: IPropertySymbol { IsIndexer: false } property } setter,
            } value
                && assignment.FirstAncestorOrSelf<AccessorDeclarationSyntax>() is { } accessor
                && !accessor.DescendantNodes().OfType<AssignmentExpressionSyntax>().Any(other => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(other.Left).Symbol, value))
                && SetterHolds(state, property, setter, contract);
        }

        // Every way to write the property is checked against a contract at least as tight.
        private static bool SetterHolds(UggCompilationState state, IPropertySymbol property, IMethodSymbol setter, Contract contract)
        {
            if (GivesNoRange(state, property) || state.Facts.IsWrittenBehindTheCode(property))
            {
                return false;
            }

            return InterfaceImplementations.CalledThrough(state.Compilation, setter).All(route =>
                route.AssociatedSymbol is { } written
                && (SymbolEqualityComparer.Default.Equals(written, property) || !state.Facts.IsOpenToOutside(written))
                && WriteContracts(state, written).Any(asked => asked.IsAtLeastAsTightAs(contract)));
        }

        // Code outside a packable library writes what it likes into a member it can reach.
        private static bool GivesNoRange(UggCompilationState state, ISymbol member) =>
            member switch
            {
                IFieldSymbol { IsReadOnly: false } field => state.Facts.IsOpenInALibrary(field),
                IPropertySymbol { SetMethod: { } setter } => state.Facts.IsOpenInALibrary(setter),
                _ => false,
            };

        private static bool HasInitializerOrParameter(SyntaxNode declaration) =>
            declaration is VariableDeclaratorSyntax { Initializer: not null } or PropertyDeclarationSyntax { Initializer: not null } or ParameterSyntax;

        private static bool StartsMet(UggCompilationState state, ISymbol member, ITypeSymbol type, VariableDeclaratorSyntax declarator, Contract contract)
        {
            if (declarator.Initializer is not { } initializer)
            {
                return StartsMet(state, member, type, contract);
            }

            return Converted(CompilationModels.Of(state.Compilation, initializer.SyntaxTree), initializer.Value) is { ConstantValue.HasValue: true } constant
                && ConstantMeets(contract, type, constant);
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

        private static bool ConstantMeets(Contract contract, ITypeSymbol type, IOperation constant) =>
            contract.ValueProven(type, FactEvaluator.FromConstant(constant.Type, constant.ConstantValue.Value));

        // With no initializer: the default meets the contract, or the member is assigned before anything can read it.
        private static bool StartsMet(UggCompilationState state, ISymbol member, ITypeSymbol type, Contract contract)
        {
            if (DefaultMeets(type, contract) || member is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true })
            {
                return true;
            }

            // default(T) of a struct runs no constructor.
            INamedTypeSymbol owner = member.ContainingType;
            if (owner.TypeKind != TypeKind.Class)
            {
                return false;
            }

            var constructors = member.IsStatic ? owner.StaticConstructors : owner.InstanceConstructors;
            return !constructors.IsEmpty && constructors.All(constructor => AssignsFirst(state, constructor, member));
        }

        private static bool DefaultMeets(ITypeSymbol type, Contract contract)
        {
            if (type.IsValueType && type.SpecialType != SpecialType.None && contract.ClaimsValue(type))
            {
                return contract.ValueProven(type, Contract.ZeroOf(type));
            }

            return !contract.NotEmpty;
        }

        // The constructor delegates to another of the type's, or assigns the member before it does anything that could read it.
        private static bool AssignsFirst(UggCompilationState state, IMethodSymbol constructor, ISymbol member)
        {
            if (constructor.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not ConstructorDeclarationSyntax declaration)
            {
                return false;
            }

            if (declaration.Initializer is { } chained && chained.ThisOrBaseKeyword.IsKind(SyntaxKind.ThisKeyword))
            {
                return true;
            }

            SemanticModel model = CompilationModels.Of(state.Compilation, declaration.SyntaxTree);
            IEnumerable<SyntaxNode> statements = declaration.ExpressionBody is { } arrow
                ? new SyntaxNode[] { arrow.Expression }
                : declaration.Body?.Statements ?? Enumerable.Empty<SyntaxNode>();
            foreach (SyntaxNode statement in statements)
            {
                if (statement.DescendantNodesAndSelf().Any(node => node is ReturnStatementSyntax || MayRead(model, node, member)))
                {
                    return false;
                }

                SyntaxNode? expression = statement is ExpressionStatementSyntax evaluated ? evaluated.Expression : statement;
                if (expression is AssignmentExpressionSyntax assignment && assignment.IsKind(SyntaxKind.SimpleAssignmentExpression))
                {
                    IEnumerable<ExpressionSyntax> targets = assignment.Left is TupleExpressionSyntax tuple
                        ? tuple.Arguments.Select(static argument => argument.Expression)
                        : new[] { assignment.Left };
                    if (targets.Any(target => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(target).Symbol, member)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // Code in a constructor that can see the member: a read of it, the object handed on, or a call that runs the type's own code
        // on it (for a static member, any code of the compilation).
        private static bool MayRead(SemanticModel model, SyntaxNode node, ISymbol member)
        {
            switch (node)
            {
                case ThisExpressionSyntax self:
                    return self.Parent is not MemberAccessExpressionSyntax;
                case InvocationExpressionSyntax or ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax:
                    if (model.GetSymbolInfo(node).Symbol is not IMethodSymbol called)
                    {
                        return false;
                    }

                    if (member.IsStatic)
                    {
                        return !called.DeclaringSyntaxReferences.IsEmpty;
                    }

                    return called.MethodKind == MethodKind.LocalFunction
                        || (!called.IsStatic
                            && node is InvocationExpressionSyntax
                            {
                                Expression: SimpleNameSyntax or MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax or BaseExpressionSyntax },
                            });
                case IdentifierNameSyntax name:
                    ISymbol? read = model.GetSymbolInfo(name).Symbol;
                    ExpressionSyntax use = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
                    if (use.Parent is AssignmentExpressionSyntax assigned && assigned.Left == use)
                    {
                        return false;
                    }

                    // A property of the object with a body of its own may read the member.
                    return SymbolEqualityComparer.Default.Equals(read, member)
                        || (read is IPropertySymbol property
                            && SymbolEqualityComparer.Default.Equals(property.ContainingType, member.ContainingType)
                            && TrackedValue.BackingFieldOf(property) is null);
                default:
                    return false;
            }
        }

        private static IEnumerable<INamedTypeSymbol> SourceTypes(Compilation compilation)
        {
            var pending = new Stack<INamespaceOrTypeSymbol>();
            pending.Push(compilation.Assembly.GlobalNamespace);
            while (pending.Count > 0)
            {
                INamespaceOrTypeSymbol current = pending.Pop();
                foreach (INamespaceOrTypeSymbol member in current.GetMembers().OfType<INamespaceOrTypeSymbol>())
                {
                    pending.Push(member);
                }

                if (current is INamedTypeSymbol type)
                {
                    yield return type;
                }
            }
        }
    }
}
