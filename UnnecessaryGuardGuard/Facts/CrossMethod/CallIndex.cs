using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// What the whole compilation does with each method: every call, every conversion of a method group to a delegate,
    /// and every write of an init-only property outside its own constructors. Built once, on first use.
    /// </summary>
    internal sealed class CallIndex
    {
        private readonly Dictionary<ISymbol, List<CallSite>> _sites = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _escaped = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _foreignInitWrites = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _handedOut = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _writtenInAForm = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _filledByExpression = new(SymbolEqualityComparer.Default);

        private readonly List<CreationSite> _creations = new();

        private BreakRoutes.Collector? _collector;

        private CallIndex()
        {
        }

        /// <summary>The routes that can break a caller or write fact: reflection, deserialization, unsafe code and interop, concurrency.</summary>
        public BreakRoutes Routes { get; private set; } = BreakRoutes.Empty;

        /// <summary>Every object creation, <c>with</c> expression and constructor call, with the member that holds it.</summary>
        public IReadOnlyList<CreationSite> Creations => _creations;

        public IReadOnlyList<CallSite> SitesOf(IMethodSymbol method) =>
            _sites.TryGetValue(method.OriginalDefinition, out var sites) ? sites : (IReadOnlyList<CallSite>)System.Array.Empty<CallSite>();

        /// <summary>True when the method is used as a method group (converted to a delegate or function pointer).</summary>
        public bool IsEscaped(IMethodSymbol method) => _escaped.Contains(method.OriginalDefinition);

        /// <summary>True when the field is passed by <c>ref</c> or <c>out</c>, referred to by a <c>ref</c>, or has its address taken.</summary>
        public bool IsHandedOut(IFieldSymbol field) => _handedOut.Contains(field.OriginalDefinition);

        /// <summary>True when a <c>??=</c> or a deconstruction writes the field or property.</summary>
        public bool IsWrittenByCoalesceOrDeconstruction(ISymbol member) => _writtenInAForm.Contains(member.OriginalDefinition);

        /// <summary>True when a collection expression builds the type, or a type derived from it, by its constructor.</summary>
        public bool IsFilledByExpression(INamedTypeSymbol type) => _filledByExpression.Contains(type.OriginalDefinition);

        /// <summary>True when any collection expression is filled through <c>Add</c>.</summary>
        public bool HasFilledExpressions => _filledByExpression.Count > 0;

        private void NoteUncheckedForms(IOperation operation)
        {
            if (operation is ICoalesceAssignmentOperation or IDeconstructionAssignmentOperation)
            {
                foreach (IOperation target in WriteTargets.AssignedBy(operation))
                {
                    ISymbol? written = target switch
                    {
                        IFieldReferenceOperation field => field.Field,
                        IPropertyReferenceOperation property => property.Property,
                        _ => null,
                    };
                    if (written is not null)
                    {
                        _writtenInAForm.Add(written.OriginalDefinition);
                    }
                }
            }
            else if (operation is ICollectionExpressionOperation { ConstructMethod.MethodKind: MethodKind.Constructor } collection)
            {
                for (INamedTypeSymbol? built = collection.Type as INamedTypeSymbol; built is not null; built = built.BaseType)
                {
                    _filledByExpression.Add(built.OriginalDefinition);
                }
            }
        }

        /// <summary>True when an init-only property is written by an object initializer, a <c>with</c> or another type's code.</summary>
        public bool HasForeignInitWrite(IPropertySymbol property) => _foreignInitWrites.Contains(property.OriginalDefinition);

        public static CallIndex Build(Compilation compilation, BodySource bodies, bool isPackable = false)
        {
            var trees = System.Linq.Enumerable.ToList(compilation.SyntaxTrees);
            var boundTrees = Guards.ProgramIndex.InParallel(trees, tree => BindTreeDeclarations(bodies, tree));
            var index = new CallIndex { _collector = new BreakRoutes.Collector(compilation, isPackable) };
            for (int i = 0; i < boundTrees.Length; i++)
            {
                List<(IOperation Operation, IMethodSymbol? Function)> items = boundTrees[i];
                for (int j = 0; j < items.Count; j++)
                {
                    (IOperation operation, IMethodSymbol? function) = items[j];
                    index.Visit(operation, function, function is null ? null : operation);
                }
            }

            index.Routes = index._collector.Complete(index);
            index._collector = null;
            return index;
        }

        private static List<(IOperation Operation, IMethodSymbol? Function)> BindTreeDeclarations(BodySource bodies, SyntaxTree tree)
        {
            var bound = new List<(IOperation Operation, IMethodSymbol? Function)>();
            SemanticModel? model = null;
            foreach (var node in tree.GetRoot().DescendantNodes(ShouldDescendIntoDeclarationChildren))
            {
                BindDeclaration(bodies, tree, ref model, node, bound);
            }

            return bound;
        }

        private static bool ShouldDescendIntoDeclarationChildren(SyntaxNode node) =>
            node is not (BlockSyntax
                or ArrowExpressionClauseSyntax
                or EqualsValueClauseSyntax
                or AttributeListSyntax
                or GlobalStatementSyntax);

        private static void BindDeclaration(
            BodySource bodies,
            SyntaxTree tree,
            ref SemanticModel? model,
            SyntaxNode node,
            List<(IOperation Operation, IMethodSymbol? Function)> bound)
        {
            switch (node)
            {
                case BaseMethodDeclarationSyntax { Body: not null } or BaseMethodDeclarationSyntax { ExpressionBody: not null }:
                case AccessorDeclarationSyntax { Body: not null } or AccessorDeclarationSyntax { ExpressionBody: not null }:
                    AddDeclaredFunctionBody(bodies, tree, ref model, node, bound);
                    break;
                case ArrowExpressionClauseSyntax { Parent: (PropertyDeclarationSyntax or IndexerDeclarationSyntax) and { } owner } arrow:
                    AddArrowPropertyBody(bodies, tree, ref model, arrow, owner, bound);
                    break;
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Parent: FieldDeclarationSyntax fieldDecl } } }
                    when !fieldDecl.Modifiers.Any(SyntaxKind.ConstKeyword):
                case EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax }:
                case GlobalStatementSyntax:
                case PrimaryConstructorBaseTypeSyntax:
                    AddInitializerBody(bodies, tree, ref model, node, bound);
                    break;
                default:
                    break;
            }
        }

        private static void AddDeclaredFunctionBody(
            BodySource bodies,
            SyntaxTree tree,
            ref SemanticModel? model,
            SyntaxNode node,
            List<(IOperation Operation, IMethodSymbol? Function)> bound)
        {
            if (bodies.TryGetSeededDeclaration(node, out (IOperation Operation, IMethodSymbol? Function) seeded))
            {
                bound.Add(seeded);
                return;
            }

            model ??= bodies.ModelOf(tree);
            AddBoundBody(model, node, model.GetDeclaredSymbol(node) as IMethodSymbol, bound);
        }

        private static void AddArrowPropertyBody(
            BodySource bodies,
            SyntaxTree tree,
            ref SemanticModel? model,
            ArrowExpressionClauseSyntax arrow,
            SyntaxNode owner,
            List<(IOperation Operation, IMethodSymbol? Function)> bound)
        {
            if (bodies.TryGetSeededDeclaration(arrow, out (IOperation Operation, IMethodSymbol? Function) seeded))
            {
                bound.Add(seeded);
                return;
            }

            model ??= bodies.ModelOf(tree);
            AddBoundBody(model, arrow, (model.GetDeclaredSymbol(owner) as IPropertySymbol)?.GetMethod, bound);
        }

        private static void AddInitializerBody(
            BodySource bodies,
            SyntaxTree tree,
            ref SemanticModel? model,
            SyntaxNode node,
            List<(IOperation Operation, IMethodSymbol? Function)> bound)
        {
            if (bodies.TryGetSeededDeclaration(node, out (IOperation Operation, IMethodSymbol? Function) seeded))
            {
                bound.Add((seeded.Operation, null));
                return;
            }

            model ??= bodies.ModelOf(tree);
            AddBoundBody(model, node, function: null, bound);
        }

        private static void AddBoundBody(SemanticModel model, SyntaxNode syntax, IMethodSymbol? function, List<(IOperation Operation, IMethodSymbol? Function)> bound)
        {
            if (model.GetOperation(syntax) is { } operation)
            {
                bound.Add((operation, function));
            }
        }

        private void Visit(IOperation operation, IMethodSymbol? function, IOperation? root)
        {
            NoteUncheckedForms(operation);
            if (operation is IFieldReferenceOperation taken
                && (taken.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } or IAddressOfOperation
                    || taken.Syntax.Parent is RefExpressionSyntax))
            {
                _handedOut.Add(taken.Field.OriginalDefinition);
            }

            switch (operation)
            {
                case IAnonymousFunctionOperation lambda:
                    function = lambda.Symbol;
                    root = lambda;
                    break;
                case ILocalFunctionOperation local:
                    function = local.Symbol;
                    root = local;
                    break;
                case IInvocationOperation invocation:
                    AddSite(invocation.TargetMethod, new CallSite(invocation, invocation.Arguments, function, root));
                    AddInvocationCreation(invocation, function);

                    break;
                case IObjectCreationOperation creation:
                    if (creation.Constructor is { } constructor)
                    {
                        AddSite(constructor, new CallSite(creation, creation.Arguments, function, root));
                    }

                    if (creation.Type is { } createdType)
                    {
                        _creations.Add(new CreationSite(createdType, function, isConstructorCall: false));
                    }

                    break;
                case ITypeParameterObjectCreationOperation:
                    _creations.Add(new CreationSite(null, function, isConstructorCall: false));
                    break;
                case IWithOperation { Type: { } copiedType }:
                    _creations.Add(new CreationSite(copiedType, function, isConstructorCall: false));
                    break;
                case IDefaultValueOperation { Type: { IsValueType: true } defaultType }:
                    _creations.Add(new CreationSite(defaultType, function, isConstructorCall: false));
                    break;
                case IArrayCreationOperation { Type: IArrayTypeSymbol arrayType }:
                    AddArrayCreation(arrayType, function);
                    break;
                case IMethodReferenceOperation reference:
                    _escaped.Add(reference.Method.OriginalDefinition);
                    break;
                case ISimpleAssignmentOperation { Target: IPropertyReferenceOperation { Property.SetMethod.IsInitOnly: true } target }:
                    if (!IsOwnConstructorWrite(target, function))
                    {
                        _foreignInitWrites.Add(target.Property.OriginalDefinition);
                    }

                    break;
                default:
                    break;
            }

            _collector?.Visit(operation, function, root);
            foreach (var child in operation.ChildOperations)
            {
                Visit(child, function, root);
            }
        }

        private void AddArrayCreation(IArrayTypeSymbol arrayType, IMethodSymbol? function)
        {
            ITypeSymbol elementType = arrayType.ElementType;
            while (elementType is IArrayTypeSymbol nestedArray)
            {
                elementType = nestedArray.ElementType;
            }

            if (elementType.IsValueType)
            {
                _creations.Add(new CreationSite(elementType, function, isConstructorCall: false));
            }
        }

        private void AddInvocationCreation(IInvocationOperation invocation, IMethodSymbol? function)
        {
            var method = invocation.TargetMethod;
            if (method.MethodKind == MethodKind.Constructor)
            {
                _creations.Add(new CreationSite(method.ContainingType, function, isConstructorCall: true));
            }
            else if (UnnecessaryGuardGuard.Limits.ConfigurationTypes.LoadedType(invocation) is { } loaded)
            {
                // A loader makes a value of the type it loads; for a type parameter nobody knows which type.
                _creations.Add(new CreationSite(loaded is ITypeParameterSymbol ? null : loaded, function, isConstructorCall: false, isLoader: true));
            }
            else if (string.Equals(method.Name, "CreateInstance", System.StringComparison.Ordinal)
                && Engine.WellKnown.IsLibraryType(method.ContainingType, "System.Activator"))
            {
                _creations.Add(new CreationSite(null, function, isConstructorCall: false));
            }
        }

        private static bool IsOwnConstructorWrite(IPropertyReferenceOperation target, IMethodSymbol? function) =>
            function is { MethodKind: MethodKind.Constructor }
            && SymbolEqualityComparer.Default.Equals(function.ContainingType, target.Property.ContainingType)
            && target.Instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance };

        private void AddSite(IMethodSymbol method, CallSite site)
        {
            var key = method.OriginalDefinition;
            if (!_sites.TryGetValue(key, out var list))
            {
                list = new List<CallSite>();
                _sites.Add(key, list);
            }

            list.Add(site);
        }
    }
}
