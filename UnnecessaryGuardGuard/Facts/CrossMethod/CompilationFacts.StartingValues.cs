using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<ISymbol, bool> _startsWithin = new(SymbolEqualityComparer.Default);

        /// <summary>
        /// True when nothing can read the field or auto-property before it holds a value that meets the contract. A contract
        /// on a member that can be read earlier is no fact: nothing checks what is read then. An initializer is a write, checked
        /// as one.
        /// </summary>
        internal bool StartsWithin(ISymbol member, Contract contract)
        {
            IFieldSymbol? field = member switch
            {
                IFieldSymbol { AssociatedSymbol: null } declared => declared,
                IPropertySymbol property => TrackedValue.WrittenFieldOf(property, _compilation),
                _ => null,
            };

            // Anything else holds no value of its own: what it hands out is checked where it is returned. A member of another
            // assembly is that build's business.
            ITypeSymbol? type = field?.Type;
            bool isPositional = member.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax() is ParameterSyntax;
            if (field is null || type is null || member.DeclarationsIn(_compilation).IsEmpty || (!isPositional && DefaultMeets(type, contract)))
            {
                return true;
            }

            // A finalizer runs on an object whose constructor or initializer threw before the member held its value.
            var seenByFinalizers = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            if (!member.IsStatic && FinalizersRunOn(member.ContainingType).Any(finalizer => Follow(finalizer, member, seenByFinalizers)))
            {
                return false;
            }

            // A positional member is assigned from its parameter with no statement to check: only the parameter's own contract,
            // checked at each creation, holds what arrives.
            if (member.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax() is ParameterSyntax positional)
            {
                return CompilationModels.Of(_compilation, positional.SyntaxTree).GetDeclaredSymbol(positional) is IParameterSymbol given
                    && Contract.Of(given) is { } asked
                    && asked.IsAtLeastAsTightAs(contract);
            }

            return IsWrittenWithinBeforeAnyRead(member, field, contract);
        }

        // A member that holds what is written to it: the writes that come first meet the contract, and nothing reads ahead of them.
        private bool IsWrittenWithinBeforeAnyRead(ISymbol member, IFieldSymbol field, Contract contract)
        {
            INamedTypeSymbol owner = member.ContainingType;
            if (!member.IsStatic && (owner.TypeKind != TypeKind.Class || Routes.Uninvited.ContainsKey(owner.OriginalDefinition)))
            {
                return false;
            }

            if (member.IsStatic && AnEarlierInitializerSees(member))
            {
                return false;
            }

            if (member.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax()
                is VariableDeclaratorSyntax { Initializer: not null } or PropertyDeclarationSyntax { Initializer: not null })
            {
                return true;
            }

            // An override of the property takes the write a constructor makes, and this one's field keeps its default.
            if (member is IPropertySymbol { IsVirtual: true } open
                && SourceNamedTypes().Any(other => other.GetMembers(open.Name).OfType<IPropertySymbol>().Any(replacing => Overrides(replacing, open))))
            {
                return false;
            }

            if (member.IsStatic)
            {
                return !owner.StaticConstructors.IsEmpty
                    && owner.StaticConstructors.All(constructor => ConstructorLeavesWithin(constructor, member, field, contract));
            }

            return !BaseConstructorCanRead(member) && EveryConstructionLeavesWithin(member, field, contract);
        }

        // Each instance constructor leaves the member in the range, or every creation through it sets the member.
        private bool EveryConstructionLeavesWithin(ISymbol member, IFieldSymbol field, Contract contract)
        {
            INamedTypeSymbol owner = member.ContainingType;

            // Every creation sets a required member, except through a constructor that says it has done so.
            // A derived type's constructor that says it has set them lets its creations leave the member out.
            bool required = member is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true }
                && !SourceNamedTypes().Any(other => !SymbolEqualityComparer.Default.Equals(other, owner)
                    && IsOrDerivesFrom(other, owner)
                    && other.InstanceConstructors.Any(SaysItSetsRequiredMembers));
            // A record's own copy constructor only copies what another instance already holds; C# synthesizes only the parameterless and single-parameter copy constructors.
            IMethodSymbol[] constructors = owner.InstanceConstructors
                .Where(constructor => !(owner.IsRecord && constructor.IsImplicitlyDeclared
                    && constructor.Parameters.FirstOrDefault() is { } single
                    && SymbolEqualityComparer.Default.Equals(single.Type, owner)))
                .ToArray();
            return constructors.Length > 0 && constructors.All(constructor =>
                (required && !SaysItSetsRequiredMembers(constructor) && !ConstructorReads(constructor, member))
                || ConstructorLeavesWithin(constructor, member, field, contract)
                || EveryCreationSets(constructor, member));
        }

        // Static initializers run in the order they stand in, and before the static constructor: one that can see the member ahead
        // of its own initializer reads the default. Across the parts of a partial type the order is not defined.
        private bool AnEarlierInitializerSees(ISymbol member)
        {
            SyntaxNode? own = member.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax();
            SyntaxNode? initialized = own is VariableDeclaratorSyntax { Initializer: not null } or PropertyDeclarationSyntax { Initializer: not null } ? own : null;
            foreach (SyntaxReference reference in member.ContainingType.DeclarationsIn(_compilation))
            {
                if (reference.GetSyntax() is not TypeDeclarationSyntax declaration)
                {
                    continue;
                }

                SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
                IEnumerable<EqualsValueClauseSyntax?> initializers = declaration.Members.SelectMany(static held => held switch
                {
                    FieldDeclarationSyntax field when field.Modifiers.Any(SyntaxKind.StaticKeyword) => field.Declaration.Variables.Select(static variable => variable.Initializer),
                    PropertyDeclarationSyntax property when property.Modifiers.Any(SyntaxKind.StaticKeyword) => new[] { property.Initializer },
                    _ => Enumerable.Empty<EqualsValueClauseSyntax?>(),
                });
                foreach (EqualsValueClauseSyntax initializer in initializers.OfType<EqualsValueClauseSyntax>())
                {
                    if (initialized is { } ownNode && ownNode.Span.Contains(initializer.Span) && ownNode.SyntaxTree == initializer.SyntaxTree)
                    {
                        continue;
                    }

                    bool later = initialized is { } afterNode && afterNode.SyntaxTree == initializer.SyntaxTree && initializer.SpanStart > afterNode.SpanStart;
                    if (!later && initializer.Value.DescendantNodesAndSelf().Any(node => Sees(model, node, member)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool SaysItSetsRequiredMembers(IMethodSymbol constructor) =>
            constructor.GetAttributes().Any(static attribute =>
                WellKnown.IsLibraryType(attribute.AttributeClass, "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute"));

        private static bool DefaultMeets(ITypeSymbol type, Contract contract)
        {
            if (type.IsValueType && type.SpecialType != SpecialType.None && contract.ClaimsValue(type))
            {
                return contract.ValueProven(type, Contract.ZeroOf(type));
            }

            return !contract.NotEmpty;
        }

        // The constructor, solved with the field holding its default at the start, leaves it in the range at every normal exit, and
        // reads it only where it is.
        private bool ConstructorLeavesWithin(IMethodSymbol constructor, ISymbol member, IFieldSymbol field, Contract contract)
        {
            if (constructor.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax() is not ConstructorDeclarationSyntax declaration)
            {
                return false;
            }

            // The other constructor of the type is held to the same.
            if (declaration.Initializer is { } chained && chained.ThisOrBaseKeyword.IsKind(SyntaxKind.ThisKeyword))
            {
                return true;
            }

            if (_bodies.BodyOf(constructor)?.Root is not { } root)
            {
                return false;
            }

            using var scope = EnterLimitsOf(root);
            if (MethodFacts.Create(constructor, root, _isPackable, new StartingValueFacts(this, field)) is not { } facts
                || !facts.TryGetExitState(out FactState? exit))
            {
                return false;
            }

            TrackedValue key = TrackedValue.ForField(field);
            bool Within(FactState state) => state.IsBottom || contract.ValueProven(field.Type, state.Get(key));
            if (exit is not null && !Within(exit))
            {
                return false;
            }

            SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
            return declaration.DescendantNodes()
                .Where(node => Sees(model, node, member))
                .All(node => model.GetOperation(node) is { } read && facts.FactsBefore(read) is { } before && Within(before));
        }

        private bool ConstructorReads(IMethodSymbol constructor, ISymbol member)
        {
            if (constructor.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax() is not ConstructorDeclarationSyntax declaration)
            {
                return false;
            }

            SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
            return declaration.DescendantNodes().Any(node => Sees(model, node, member));
        }

        // Every creation through the constructor is in the code, and each one's object initializer sets the member.
        private bool EveryCreationSets(IMethodSymbol constructor, ISymbol member)
        {
            INamedTypeSymbol owner = member.ContainingType;
            if (!HasNoUnknownCallers(constructor)
                || HasUnresolvedRouteTo(constructor)
                || HasUnresolvedRouteTo(member)
                || ConstructorReads(constructor, member)
                // A derived type's constructor calls this one with no operation to see it, and `new T()` names no type.
                || SourceNamedTypes().Any(type => !SymbolEqualityComparer.Default.Equals(type, owner) && IsOrDerivesFrom(type, owner))
                || (Index.Creations.Any(static creation => creation.Type is null && !creation.IsConstructorCall) && IsGivenAsATypeArgument(owner)))
            {
                return false;
            }

            IReadOnlyList<CallSite> creations = Index.SitesOf(constructor);
            return creations.Count > 0 && creations.All(site =>
                site.Call is IObjectCreationOperation { Initializer: { } initializer }
                && SetsBeforeAnyCodeOfTheObjectRuns(initializer, member, _compilation));
        }

        // The initializer assigns in order: a setter with a body that runs ahead of the member's own assignment can read it.
        private static bool SetsBeforeAnyCodeOfTheObjectRuns(IObjectOrCollectionInitializerOperation initializer, ISymbol member, Compilation compilation)
        {
            foreach (IOperation set in initializer.Initializers)
            {
                ISymbol? target = set is ISimpleAssignmentOperation assignment
                    ? assignment.Target switch
                    {
                        IPropertyReferenceOperation property => property.Property.OriginalDefinition,
                        IFieldReferenceOperation field => field.Field.OriginalDefinition,
                        _ => null,
                    }
                    : null;
                if (SymbolEqualityComparer.Default.Equals(target, member.OriginalDefinition))
                {
                    return true;
                }

                if (!(target is IFieldSymbol || (target is IPropertySymbol plain && TrackedValue.StoresInItsField(plain, compilation))))
                {
                    return false;
                }
            }

            return false;
        }

        private bool IsGivenAsATypeArgument(INamedTypeSymbol type)
        {
            bool IsIt(ITypeSymbol argument) => SymbolEqualityComparer.Default.Equals(argument.OriginalDefinition, type.OriginalDefinition);
            foreach (SyntaxTree tree in _compilation.SyntaxTrees)
            {
                SemanticModel model = CompilationModels.Of(_compilation, tree);
                foreach (SyntaxNode node in tree.GetRoot().DescendantNodes())
                {
                    ImmutableArray<ITypeSymbol> arguments = node switch
                    {
                        GenericNameSyntax or InvocationExpressionSyntax => model.GetSymbolInfo(node).Symbol switch
                        {
                            INamedTypeSymbol named => named.TypeArguments,
                            IMethodSymbol method => method.TypeArguments,
                            _ => ImmutableArray<ITypeSymbol>.Empty,
                        },
                        _ => ImmutableArray<ITypeSymbol>.Empty,
                    };
                    if (arguments.Any(IsIt))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // A base constructor runs before this type's own. It matters only when a virtual call it makes can land in an override that
        // reads the member or hands the object on.
        private bool BaseConstructorCanRead(ISymbol member)
        {
            INamedTypeSymbol owner = member.ContainingType;
            var slots = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var walked = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            bool anything = false;
            for (INamedTypeSymbol? type = owner.BaseType; type is not null && type.SpecialType is not (SpecialType.System_Object or SpecialType.System_ValueType); type = type.BaseType)
            {
                // Nobody sees what a constructor of another assembly calls.
                anything |= type.DeclarationsIn(_compilation).IsEmpty
                    || type.InstanceConstructors.Any(constructor => CallsOut(constructor, slots, walked));
            }

            var seen = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            IEnumerable<ISymbol> run = anything
                ? SourceNamedTypes()
                    .Where(type => IsOrDerivesFrom(type, owner))
                    .SelectMany(static type => type.GetMembers())
                    .Where(static overriding => overriding.IsOverride && !overriding.IsImplicitlyDeclared && overriding is IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary })
                : slots;
            return run.Any(slot => Follow(slot, member, seen));
        }

        // The virtual members a constructor or a method it calls on the object names; true when it hands the object to code nobody sees.
        private bool CallsOut(IMethodSymbol body, HashSet<ISymbol> slots, HashSet<ISymbol> walked)
        {
            // The bodies still to read, so that a long chain of calls takes no stack.
            var pending = new Stack<IMethodSymbol>();
            pending.Push(body);
            while (pending.Count > 0)
            {
                foreach (SyntaxReference reference in pending.Pop().DeclarationsIn(_compilation))
                {
                    SyntaxNode declaration = reference.GetSyntax();
                    SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
                    foreach (SyntaxNode node in declaration.DescendantNodes())
                    {
                        if (node is ThisExpressionSyntax self && self.Parent is not MemberAccessExpressionSyntax)
                        {
                            return true;
                        }

                        if (node is not SimpleNameSyntax name || CalledOnTheObject(model, name) is not { } called)
                        {
                            continue;
                        }

                        if (called.IsVirtual || called.IsAbstract || called.IsOverride)
                        {
                            slots.Add(called);
                        }
                        else if (called.DeclarationsIn(_compilation).IsEmpty)
                        {
                            if (called.ContainingType.SpecialType != SpecialType.System_Object)
                            {
                                return true;
                            }
                        }
                        else if (walked.Add(called))
                        {
                            IEnumerable<IMethodSymbol> bodies = called is IPropertySymbol property
                                ? new[] { property.GetMethod, property.SetMethod }.OfType<IMethodSymbol>()
                                : new[] { (IMethodSymbol)called };
                            foreach (IMethodSymbol next in bodies)
                            {
                                pending.Push(next);
                            }
                        }
                    }
                }
            }

            return false;
        }

        // The method or property a name calls or reads on the object the code runs on; null for anything else.
        private static ISymbol? CalledOnTheObject(SemanticModel model, SimpleNameSyntax name)
        {
            if (model.GetSymbolInfo(name).Symbol is not { IsStatic: false } called
                || called is not (IPropertySymbol or IMethodSymbol { MethodKind: MethodKind.Ordinary }))
            {
                return null;
            }

            return name.Parent is MemberAccessExpressionSyntax access && access.Name == name
                ? access.Expression is ThisExpressionSyntax or BaseExpressionSyntax ? called : null
                : name.Parent is MemberBindingExpressionSyntax or NameColonSyntax || name.Parent is AssignmentExpressionSyntax { Parent: InitializerExpressionSyntax }
                    ? null
                    : called;
        }

        // Code that can see the member on the object: a read of it, the object handed on, or a call that runs code that does either.
        private bool Sees(SemanticModel model, SyntaxNode node, ISymbol member, HashSet<ISymbol>? seen = null)
        {
            if (node is ThisExpressionSyntax self)
            {
                return self.Parent is not MemberAccessExpressionSyntax;
            }

            if (member.IsStatic && node is ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax)
            {
                return model.GetSymbolInfo(node).Symbol is IMethodSymbol made && Follow(made, member, seen ?? new HashSet<ISymbol>(SymbolEqualityComparer.Default));
            }

            if (node is not SimpleNameSyntax name || model.GetSymbolInfo(name).Symbol is not { } named
                || name.Ancestors().OfType<InvocationExpressionSyntax>().Any(call => call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" } && model.GetSymbolInfo(call).Symbol is null))
            {
                return false;
            }

            if (SymbolEqualityComparer.Default.Equals(named.OriginalDefinition, member.OriginalDefinition))
            {
                ExpressionSyntax use = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
                return !(use.Parent is AssignmentExpressionSyntax assigned && assigned.Left == use && assigned.IsKind(SyntaxKind.SimpleAssignmentExpression));
            }

            ISymbol? followed = member.IsStatic
                ? named is IPropertySymbol or IMethodSymbol && !named.DeclarationsIn(_compilation).IsEmpty ? named : null
                : CalledOnTheObject(model, name);
            return followed is not null && Follow(followed, member, seen ?? new HashSet<ISymbol>(SymbolEqualityComparer.Default));
        }

        // Whether running the method or property, or an override of it, can see the member.
        private bool Follow(ISymbol called, ISymbol member, HashSet<ISymbol> seen)
        {
            if (!seen.Add(called.OriginalDefinition))
            {
                return false;
            }

            if (called.DeclarationsIn(_compilation).IsEmpty && !called.IsAbstract && !called.IsVirtual)
            {
                // Code of another assembly given the object can call back into it; what `object` declares does not.
                return !called.IsStatic && !called.IsImplicitlyDeclared && called.ContainingType.SpecialType != SpecialType.System_Object;
            }

            foreach (SyntaxReference reference in called.DeclarationsIn(_compilation))
            {
                SyntaxNode declaration = reference.GetSyntax();
                SemanticModel model = CompilationModels.Of(_compilation, declaration.SyntaxTree);
                if (declaration.DescendantNodes().Any(node => Sees(model, node, member, seen)))
                {
                    return true;
                }
            }

            return (called.IsVirtual || called.IsAbstract || called.IsOverride)
                && SourceNamedTypes()
                    .Where(type => IsOrDerivesFrom(type, called.ContainingType)
                        && (IsOrDerivesFrom(type, member.ContainingType) || IsOrDerivesFrom(member.ContainingType, type)))
                    .SelectMany(type => type.GetMembers(called.Name))
                    .Where(other => other.IsOverride)
                    .Any(other => Follow(other, member, seen));
        }

        // The finalizers that run on an instance of the type: its own, its bases' and those of the types derived from it.
        private IEnumerable<IMethodSymbol> FinalizersRunOn(INamedTypeSymbol owner) =>
            SourceNamedTypes()
                .Where(type => IsOrDerivesFrom(type, owner) || IsOrDerivesFrom(owner, type))
                .SelectMany(static type => type.GetMembers().OfType<IMethodSymbol>())
                .Where(static method => method.MethodKind == MethodKind.Destructor);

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

        // Listed once: the walks ask for them again at every virtual member they follow.
        private INamedTypeSymbol[] SourceNamedTypes() => _sourceNamedTypes.Value;

        private IEnumerable<INamedTypeSymbol> ListSourceNamedTypes()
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
    }
}
