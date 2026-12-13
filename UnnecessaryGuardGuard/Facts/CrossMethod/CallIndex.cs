using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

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

        /// <summary>True when an init-only property is written by an object initializer, a <c>with</c> or another type's code.</summary>
        public bool HasForeignInitWrite(IPropertySymbol property) => _foreignInitWrites.Contains(property.OriginalDefinition);

        public static CallIndex Build(Compilation compilation, BodySource bodies, bool isPackable = false)
        {
            var index = new CallIndex { _collector = new BreakRoutes.Collector(compilation, isPackable) };
            foreach (var tree in compilation.SyntaxTrees)
            {
                var model = bodies.ModelOf(tree);
                foreach (var node in tree.GetRoot().DescendantNodes())
                {
                    index.ScanDeclaration(model, node);
                }
            }

            index.Routes = index._collector.Complete(index);
            index._collector = null;
            return index;
        }

        private void ScanDeclaration(SemanticModel model, SyntaxNode node)
        {
            switch (node)
            {
                case BaseMethodDeclarationSyntax { Body: not null } or BaseMethodDeclarationSyntax { ExpressionBody: not null }:
                    ScanBody(model, node, model.GetDeclaredSymbol(node) as IMethodSymbol);
                    break;
                case AccessorDeclarationSyntax { Body: not null } or AccessorDeclarationSyntax { ExpressionBody: not null }:
                    ScanBody(model, node, model.GetDeclaredSymbol(node) as IMethodSymbol);
                    break;
                case ArrowExpressionClauseSyntax { Parent: (PropertyDeclarationSyntax or IndexerDeclarationSyntax) and { } owner } arrow:
                    ScanBody(model, arrow, (model.GetDeclaredSymbol(owner) as IPropertySymbol)?.GetMethod);
                    break;
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Parent: FieldDeclarationSyntax } } }:
                case EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax }:
                case GlobalStatementSyntax:
                case PrimaryConstructorBaseTypeSyntax:
                    ScanBody(model, node, function: null);
                    break;
                default:
                    break;
            }
        }

        private void ScanBody(SemanticModel model, SyntaxNode syntax, IMethodSymbol? function)
        {
            var operation = model.GetOperation(syntax);
            if (operation is null)
            {
                return;
            }

            Visit(operation, function, function is null ? null : operation);
        }

        private void Visit(IOperation operation, IMethodSymbol? function, IOperation? root)
        {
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
                && string.Equals(method.ContainingType.ToDisplayString(), "System.Activator", System.StringComparison.Ordinal))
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
