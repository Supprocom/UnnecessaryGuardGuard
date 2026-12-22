using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<INamedTypeSymbol, bool> _calledBackByBase = new(SymbolEqualityComparer.Default);

        private readonly ConcurrentDictionary<ISymbol, bool> _setBeforeAnyRead = new(SymbolEqualityComparer.Default);

        /// <summary>
        /// True when nothing can read the field or auto-property before it holds a value that meets the contract. A contract
        /// on a member that can be read earlier is no fact: nothing checks what is read then. An initializer is a write, checked
        /// as one.
        /// </summary>
        internal bool StartsWithin(ISymbol member, Contract contract)
        {
            ITypeSymbol? type = member switch
            {
                IFieldSymbol { AssociatedSymbol: null } field => field.Type,
                IPropertySymbol property when TrackedValue.BackingFieldOf(property) is not null => property.Type,
                _ => null,
            };

            // Anything else holds no value of its own: what it hands out is checked where it is returned. A member of another
            // assembly is that build's business.
            if (type is null || member.DeclaringSyntaxReferences.IsEmpty || DefaultMeets(type, contract))
            {
                return true;
            }

            return _setBeforeAnyRead.GetOrAdd(member, IsSetBeforeAnyRead);
        }

        // Whether an initializer or every way of creating the object gives the member a value before anything reads it.
        private bool IsSetBeforeAnyRead(ISymbol member)
        {
            INamedTypeSymbol owner = member.ContainingType;
            if (!member.IsStatic && (owner.TypeKind != TypeKind.Class || Routes.Uninvited.ContainsKey(owner.OriginalDefinition)))
            {
                return false;
            }

            if (member.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax()
                is VariableDeclaratorSyntax { Initializer: not null } or PropertyDeclarationSyntax { Initializer: not null } or ParameterSyntax)
            {
                return true;
            }

            if (member.IsStatic)
            {
                return !owner.StaticConstructors.IsEmpty && owner.StaticConstructors.All(constructor => AssignsFirst(constructor, member));
            }

            if (_calledBackByBase.GetOrAdd(owner.OriginalDefinition, IsCalledBackByBase))
            {
                return false;
            }

            // Every creation sets a required member, except through a constructor that says it has done so.
            bool required = member is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true };
            // A record's own copy constructor only copies what another instance already holds.
            IMethodSymbol[] constructors = owner.InstanceConstructors
                .Where(constructor => !(owner.IsRecord && constructor.IsImplicitlyDeclared && constructor.Parameters.Length == 1
                    && SymbolEqualityComparer.Default.Equals(constructor.Parameters[0].Type, owner)))
                .ToArray();

            // A constructor that leaves a required member to its caller must not read it itself.
            return required
                ? constructors.All(constructor => SaysItSetsRequiredMembers(constructor)
                    ? AssignsFirst(constructor, member)
                    : !MayReadAnywhere(constructor, member))
                : constructors.Length > 0 && constructors.All(constructor => AssignsFirst(constructor, member));
        }

        private bool MayReadAnywhere(IMethodSymbol constructor, ISymbol member)
        {
            if (constructor.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not ConstructorDeclarationSyntax declaration)
            {
                return false;
            }

            SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
            return declaration.DescendantNodes().Any(node => MayRead(model, node, member));
        }

        private static bool SaysItSetsRequiredMembers(IMethodSymbol constructor) =>
            constructor.GetAttributes().Any(static attribute =>
                WellKnown.IsLibraryType(attribute.AttributeClass, "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute"));

        // A base constructor runs before this type's, and a virtual call it makes can land in an override that reads the member.
        private bool IsCalledBackByBase(INamedTypeSymbol owner) =>
            owner.BaseType is { SpecialType: not (SpecialType.System_Object or SpecialType.System_ValueType) }
            && SourceNamedTypes().Any(type => IsOrDerivesFrom(type, owner) && type.GetMembers().Any(static member => member.IsOverride && !member.IsImplicitlyDeclared));

        private static bool IsOrDerivesFrom(INamedTypeSymbol type, INamedTypeSymbol ancestor)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, ancestor.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        private IEnumerable<INamedTypeSymbol> SourceNamedTypes()
        {
            var pending = new Stack<INamespaceOrTypeSymbol>();
            pending.Push(_compilation.Assembly.GlobalNamespace);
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

        private static bool DefaultMeets(ITypeSymbol type, Contract contract)
        {
            if (type.IsValueType && type.SpecialType != SpecialType.None && contract.ClaimsValue(type))
            {
                return contract.ValueProven(type, Contract.ZeroOf(type));
            }

            return !contract.NotEmpty;
        }

        // The constructor delegates to another of the type's, or assigns the member before it does anything that could read it.
        private bool AssignsFirst(IMethodSymbol constructor, ISymbol member)
        {
            if (constructor.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not ConstructorDeclarationSyntax declaration)
            {
                return false;
            }

            if (declaration.Initializer is { } chained && chained.ThisOrBaseKeyword.IsKind(SyntaxKind.ThisKeyword))
            {
                return true;
            }

            SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
            IEnumerable<SyntaxNode> statements = declaration.ExpressionBody is { } arrow
                ? new SyntaxNode[] { arrow.Expression }
                : declaration.Body?.Statements ?? Enumerable.Empty<SyntaxNode>();
            foreach (SyntaxNode statement in statements)
            {
                if (statement.DescendantNodesAndSelf().Any(node => node is ReturnStatementSyntax || MayRead(model, node, member)))
                {
                    return false;
                }

                SyntaxNode expression = statement is ExpressionStatementSyntax evaluated ? evaluated.Expression : statement;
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
    }
}
