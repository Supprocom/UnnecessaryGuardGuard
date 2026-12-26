using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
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
        private static readonly List<(int ElementIndex, IMethodSymbol Add)> NoIndexedCollectionAddCalls = new();

        private readonly Dictionary<ISymbol, List<CallSite>> _sites = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _escaped = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ISymbol> _directEscaped = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<IMethodSymbol, HashSet<IMethodSymbol>> _delegateTargets = new(SymbolEqualityComparer.Default);
        private readonly HashSet<IMethodSymbol> _untypedDelegates = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<IMethodSymbol, List<CollectionAddSite>> _collectionAdds = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<SyntaxNode, List<(int ElementIndex, IMethodSymbol Add)>> _collectionAddCallsBySyntax = new();
        private readonly HashSet<ISymbol> _handedOut = new(SymbolEqualityComparer.Default);

        internal readonly record struct CollectionAddSite(IOperation Element, IOperation? Value, IMethodSymbol? Function, IOperation? FunctionRoot);
        private readonly HashSet<ISymbol> _foreignInitWrites = new(SymbolEqualityComparer.Default);

        private readonly List<CreationSite> _creations = new();
        private readonly HashSet<ISymbol> _setMembers = new(SymbolEqualityComparer.Default);
        private readonly HashSet<INamedTypeSymbol> _handedToLibraries = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ITypeParameterSymbol> _castTypeParameters = new(SymbolEqualityComparer.Default);
        private readonly List<(ITypeParameterSymbol Parameter, ITypeSymbol Argument)> _instantiations = new();
        private Compilation? _compilation;
        private bool _hasContracts;
        private bool _hasSourceAdd;
        private bool _hasSourceExtensionAdd;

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

        /// <summary>True when the method is used as a method group other than to create a known delegate type.</summary>
        public bool IsDirectlyEscaped(IMethodSymbol method) => _directEscaped.Contains(method.OriginalDefinition);

        /// <summary>The delegate <c>Invoke</c> methods that receive this method as a method group.</summary>
        public IReadOnlyCollection<IMethodSymbol> DelegateTargetsOf(IMethodSymbol method) =>
            _delegateTargets.TryGetValue(method.OriginalDefinition, out HashSet<IMethodSymbol>? targets)
                ? targets
                : Array.Empty<IMethodSymbol>();

        /// <summary>True when a delegate type whose <c>Invoke</c> method this is was converted to <c>object</c> or <c>Delegate</c>.</summary>
        public bool IsUntypedDelegate(IMethodSymbol invoke) => _untypedDelegates.Contains(invoke.OriginalDefinition);

        /// <summary>The collection-expression elements that fill a type through this <c>Add</c> method.</summary>
        public IReadOnlyList<CollectionAddSite> CollectionAddsOf(IMethodSymbol method) =>
            _collectionAdds.TryGetValue(method.OriginalDefinition, out List<CollectionAddSite>? sites)
                ? sites
                : Array.Empty<CollectionAddSite>();
        /// <summary>True when the field is passed by <c>ref</c> or <c>out</c>, referred to by a <c>ref</c>, or has its address taken.</summary>
        public bool IsHandedOut(IFieldSymbol field) => _handedOut.Contains(field.OriginalDefinition);

        /// <summary>True when an init-only property is written by an object initializer, a <c>with</c> or another type's code.</summary>
        public bool HasForeignInitWrite(IPropertySymbol property) => _foreignInitWrites.Contains(property.OriginalDefinition);

        /// <summary>
        /// True when some code of the compilation sets the field or property: assigns, increments, deconstructs into it, passes it by
        /// ref or out, takes its address or a ref to it.
        /// </summary>
        public bool IsSet(ISymbol member) => _setMembers.Contains(member.OriginalDefinition);

        /// <summary>Hands over what reaches a type parameter of the compilation that an object from outside is cast to.</summary>
        internal void HandCastTypeArguments()
        {
            bool grown = true;
            while (grown)
            {
                grown = false;
                foreach ((ITypeParameterSymbol parameter, ITypeSymbol argument) in _instantiations)
                {
                    if (!_castTypeParameters.Contains(parameter))
                    {
                        continue;
                    }

                    if (argument is ITypeParameterSymbol passedOn)
                    {
                        grown |= _castTypeParameters.Add(passedOn.OriginalDefinition);
                    }
                    else
                    {
                        NoteHanded(argument);
                    }
                }
            }
        }

        // An object from outside, taken for a type of the compilation: whoever made it filled it.
        private void NoteCast(ITypeSymbol? type)
        {
            if (type is ITypeParameterSymbol parameter && IsDeclaredHere(parameter))
            {
                _ = _castTypeParameters.Add(parameter.OriginalDefinition);
            }
            else
            {
                NoteHanded(type);
            }
        }

        private void NoteInstantiation(IMethodSymbol target)
        {
            if (!IsDeclaredHere(target.ContainingType))
            {
                return;
            }

            foreach (ITypeParameterSymbol parameter in target.OriginalDefinition.TypeParameters)
            {
                _instantiations.Add((parameter, target.TypeArguments[parameter.Ordinal]));
            }

            // A nested type also has the type parameters of every type around it.
            for (INamedTypeSymbol? type = target.ContainingType; type is not null; type = type.ContainingType)
            {
                foreach (ITypeParameterSymbol parameter in type.OriginalDefinition.TypeParameters)
                {
                    _instantiations.Add((parameter, type.TypeArguments[parameter.Ordinal]));
                }
            }
        }

        // Casts, `as`, type patterns and a `foreach` that names the type of its elements turn what the program didn't declare into its type.
        private void NoteTyped(IOperation operation, IMethodSymbol? function)
        {
            switch (operation)
            {
                case IConversionOperation { Operand.Type: { } from, Type: { } to, OperatorMethod: null } conversion
                    when !IsDeclaredHere(from) && !conversion.GetConversion().IsImplicit && !IsEqualsArgument(conversion.Operand, function):
                    NoteCast(to);
                    break;
                case IIsTypeOperation test when test.ValueOperand.Type is { } from && !IsDeclaredHere(from) && !IsEqualsArgument(test.ValueOperand, function):
                    NoteCast(test.TypeOperand);
                    break;
                case IPatternOperation pattern when !IsDeclaredHere(pattern.InputType) && !IsEqualsArgument(TestedBy(pattern), function):
                    NoteCast(pattern switch
                    {
                        IDeclarationPatternOperation declaration => declaration.MatchedType,
                        IRecursivePatternOperation recursive => recursive.MatchedType,
                        ITypePatternOperation type => type.MatchedType,
                        _ => null,
                    });
                    break;
                case IForEachLoopOperation { Syntax: ForEachStatementSyntax loop, SemanticModel: { } model }:
                    ForEachStatementInfo info = model.GetForEachStatementInfo(loop);
                    if (info.ElementType is { } element && !IsDeclaredHere(element) && info.ElementConversion.IsExplicit)
                    {
                        NoteCast(model.GetDeclaredSymbol(loop)?.Type);
                    }

                    break;
                case IInvocationOperation invocation:
                    NoteReinterpreted(invocation);
                    break;
                // From the address of one field of an object, arithmetic reaches the others.
                case IAddressOfOperation { Reference: IFieldReferenceOperation { Instance: not null } addressed }:
                    NoteHanded(addressed.Field.ContainingType);
                    break;
                case IDelegateCreationOperation creation:
                    NoteUntyped(creation, creation.Type);
                    break;
                default:
                    break;
            }

            if (operation is IConversionOperation { Type: { } target } untyped)
            {
                NoteUntyped(untyped.Operand, target);
            }
        }

        // Enumerable.OfType and Cast over elements the program didn't declare are casts; Unsafe reads an object as another type.
        private void NoteReinterpreted(IInvocationOperation invocation)
        {
            IMethodSymbol target = invocation.TargetMethod;
            bool reads = Engine.WellKnown.IsLibraryType(target.ContainingType, "System.Runtime.CompilerServices.Unsafe");
            bool casts = target.Name is "OfType" or "Cast"
                && (Engine.WellKnown.IsLibraryType(target.ContainingType, "System.Linq.Enumerable")
                    || Engine.WellKnown.IsLibraryType(target.ContainingType, "System.Linq.Queryable")
                    || Engine.WellKnown.IsLibraryType(target.ContainingType, "System.Linq.ParallelEnumerable"))
                && !(invocation.Arguments is [var source, ..] && HandsOutOnlyDeclared(Guards.ValidityTests.StripConversions(source.Value)?.Type));
            if (reads || Engine.WellKnown.IsLibraryType(target.ContainingType, "System.Runtime.InteropServices.MemoryMarshal"))
            {
                foreach (IArgumentOperation argument in invocation.Arguments)
                {
                    if (argument is { Parameter.RefKind: not RefKind.None, Value: IFieldReferenceOperation { Instance: not null } passed })
                    {
                        NoteHanded(passed.Field.ContainingType);
                    }
                }
            }

            if (reads || casts)
            {
                foreach (ITypeSymbol typeArgument in target.TypeArguments)
                {
                    NoteCast(typeArgument);
                }
            }
        }

        // True when what the source hands out is of types declared in the code (or KeyValuePair values holding only those,
        // strings, or non-generic Microsoft.NETCore.App structs): an array of one, or every IEnumerable<T> it is.
        private bool HandsOutOnlyDeclared(ITypeSymbol? source)
        {
            if (source is IArrayTypeSymbol array)
            {
                return IsDeclaredOrPair(array.ElementType);
            }

            if (source is not INamedTypeSymbol named)
            {
                return false;
            }

            var elements = named.AllInterfaces.Add(named)
                .Where(static type => Engine.WellKnown.IsLibraryType(type, "System.Collections.Generic.IEnumerable`1"))
                .Select(static type => type.TypeArguments[0])
                .ToList();
            return elements.Count > 0 && elements.All(IsDeclaredOrPair);
        }

        private bool IsDeclaredOrPair(ITypeSymbol type) =>
            IsDeclaredHere(type)
            || (type is INamedTypeSymbol pair
                && Engine.WellKnown.IsLibraryType(pair, "System.Collections.Generic.KeyValuePair`2")
                && pair.TypeArguments.All(IsDeclaredOrClosedPairPart));

        private bool IsDeclaredOrClosedPairPart(ITypeSymbol type) =>
            type is not ITypeParameterSymbol
            && (IsDeclaredOrPair(type)
                || (type is IArrayTypeSymbol array && IsDeclaredOrClosedPairPart(array.ElementType))
                || type.SpecialType == SpecialType.System_String
                || IsClosedNetCoreStruct(type));

        private bool IsClosedNetCoreStruct(ITypeSymbol type)
        {
            if (type is not INamedTypeSymbol { TypeKind: TypeKind.Struct } named
                || _compilation is null
                || !Engine.DotNetAssemblies.IsNetCoreApp(_compilation, named.ContainingAssembly))
            {
                return false;
            }

            for (INamedTypeSymbol? current = named; current is not null; current = current.ContainingType)
            {
                if (!current.TypeArguments.IsEmpty)
                {
                    return false;
                }
            }

            return true;
        }

        // A lambda or method group that loses its signature can be called later by whoever makes the arguments.
        private void NoteUntyped(IOperation value, ITypeSymbol? to)
        {
            if (to?.SpecialType is not (SpecialType.System_Object or SpecialType.System_Delegate or SpecialType.System_MulticastDelegate))
            {
                return;
            }

            if (value.Type is INamedTypeSymbol { TypeKind: TypeKind.Delegate, DelegateInvokeMethod: { } invoke })
            {
                _untypedDelegates.Add(invoke.OriginalDefinition);
            }

            IMethodSymbol? method = value is IDelegateCreationOperation creation
                ? creation.Target switch
                {
                    IAnonymousFunctionOperation lambda => lambda.Symbol,
                    IMethodReferenceOperation reference => reference.Method,
                    _ => null,
                }
                : (value.Type as INamedTypeSymbol)?.DelegateInvokeMethod;
            foreach (IParameterSymbol parameter in method?.Parameters ?? ImmutableArray<IParameterSymbol>.Empty)
            {
                NoteHanded(parameter.Type);
            }
        }

        private static IOperation? TestedBy(IPatternOperation pattern)
        {
            for (IOperation? current = pattern.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case IPropertySubpatternOperation:
                        return null;
                    case IIsPatternOperation test:
                        return test.Value;
                    case ISwitchExpressionOperation choice:
                        return choice.Value;
                    case ISwitchOperation choice:
                        return choice.Value;
                    default:
                        break;
                }
            }

            return null;
        }

        // The argument of an override of Equals(object) was made in the program, or another rule hands it over: without this every
        // class that compares itself would count as filled.
        private static bool IsEqualsArgument(IOperation? value, IMethodSymbol? function)
        {
            IMethodSymbol? root = function;
            while (root?.OverriddenMethod is { } overridden)
            {
                root = overridden;
            }

            return function is { IsOverride: true, Name: nameof(object.Equals) }
                && root is { ContainingType.SpecialType: SpecialType.System_Object }
                && Guards.ValidityTests.StripConversions(value) is IParameterReferenceOperation argument
                && SymbolEqualityComparer.Default.Equals(argument.Parameter.ContainingSymbol, function);
        }

        /// <summary>
        /// The source types whose objects can be filled out of the compilation's sight, where no route names it: a library outside
        /// Microsoft.NETCore.App is given the type or gives a value of it back, a value of it is converted to a type the compilation
        /// doesn't declare, the type derives from such a library's class, or it is a parameter of a method the program never calls;
        /// and what the fields and properties of such a type hold.
        /// </summary>
        public IReadOnlyCollection<INamedTypeSymbol> HandedToLibraries => _handedToLibraries;

        /// <summary>Counts the type as handed over; true when it was not yet.</summary>
        internal bool Hand(INamedTypeSymbol type) => _handedToLibraries.Add(type.OriginalDefinition);

        /// <summary>True for an assembly that is neither the compilation nor Microsoft.NETCore.App: its code can fill what it gets.</summary>
        internal bool Fills(IAssemblySymbol? assembly) =>
            _compilation is not null
            && !SymbolEqualityComparer.Default.Equals(assembly, _compilation.Assembly)
            && !Engine.DotNetAssemblies.IsNetCoreApp(_compilation, assembly);

        // What comes back from a library, as from a database or a cache, it filled. A collection of Microsoft.NETCore.App gives back
        // what the program put in.
        private void NoteReturned(ISymbol member, ITypeSymbol? type)
        {
            if (member.ContainingAssembly is { } assembly && Fills(assembly))
            {
                NoteHanded(type);
            }
        }

        private void NoteHanded(IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments)
        {
            if (!Fills(target.ContainingAssembly))
            {
                return;
            }

            foreach (ITypeSymbol typeArgument in target.TypeArguments)
            {
                NoteHanded(typeArgument);
            }

            foreach (ITypeSymbol typeArgument in target.ContainingType.TypeArguments)
            {
                NoteHanded(typeArgument);
            }

            foreach (IArgumentOperation argument in arguments)
            {
                IOperation? value = Guards.ValidityTests.StripConversions(argument.Value);
                NoteHanded(value is ITypeOfOperation typeOf ? typeOf.TypeOperand : value?.Type);
            }
        }

        private void NoteHanded(ITypeSymbol? type)
        {
            if (type is IArrayTypeSymbol array)
            {
                NoteHanded(array.ElementType);
            }
            else if (type is INamedTypeSymbol named)
            {
                // Whoever gets a delegate calls it with objects of its own making.
                foreach (IParameterSymbol parameter in named.DelegateInvokeMethod?.Parameters ?? ImmutableArray<IParameterSymbol>.Empty)
                {
                    NoteHanded(parameter.Type);
                }

                if (IsDeclaredHere(named))
                {
                    _ = _handedToLibraries.Add(named.OriginalDefinition);
                }

                foreach (ITypeSymbol typeArgument in named.TypeArguments)
                {
                    NoteHanded(typeArgument);
                }
            }
        }

        private void NoteSet(IOperation operation)
        {
            ISymbol? member = operation switch
            {
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation property => property.Property,
                _ => null,
            };
            // The operation shows a receiver passed by ref to an extension method, the syntax a reference or address taken.
            if (member is not null
                && (WriteTargets.IsTarget(operation) || IsRefExtensionReceiver(operation) || CompilationFacts.IsWriteOrAlias(operation.Syntax)))
            {
                _setMembers.Add(member.OriginalDefinition);
            }
        }

        private bool IsDeclaredHere(ITypeSymbol type) =>
            SymbolEqualityComparer.Default.Equals(type.OriginalDefinition.ContainingAssembly, _compilation?.Assembly);

        // As `object`, a library's interface or its base class the value is out of sight from there on. A comparison, a
        // concatenation, a `foreach` and the SDK calls that only read what they are given keep it nowhere.
        private void NoteConverted(IConversionOperation conversion)
        {
            if (conversion.Operand.Type is not INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Interface } from
                || !IsDeclaredHere(from)
                || conversion.Type is not { } to
                || IsDeclaredHere(to)
                || conversion.Parent is IBinaryOperation { OperatorMethod: null } or IForEachLoopOperation
                || (conversion.Parent is IArgumentOperation { Parent: IInvocationOperation call } && FillsNothing(call.TargetMethod)))
            {
                return;
            }

            _ = _handedToLibraries.Add(from.OriginalDefinition);
        }

        private bool FillsNothing(IMethodSymbol method) =>
            _compilation is not null
            && Engine.DotNetAssemblies.ShipsWithSdk(_compilation, method.ContainingAssembly)
            && (Engine.WellKnown.IsLibraryType(method.ContainingType, "System.Console")
                || Engine.WellKnown.IsLibraryType(method.ContainingType, "System.String")
                || Engine.WellKnown.IsLibraryType(method.ContainingType, "System.Object")
                || Engine.WellKnown.IsLibraryType(method.ContainingType, "System.GC")
                || Engine.WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentNullException"));

        private static bool IsRefExtensionReceiver(IOperation operation) =>
            operation.Parent switch
            {
                IInvocationOperation call => call.Instance == operation
                    && call.TargetMethod.ContainingType is { IsExtension: true, ExtensionParameter.RefKind: RefKind.Ref },
                IPropertyReferenceOperation read => read.Instance == operation
                    && read.Property.ContainingType is { IsExtension: true, ExtensionParameter.RefKind: RefKind.Ref },
                _ => false,
            };

        public static CallIndex Build(Compilation compilation, BodySource bodies, bool isPackable = false, bool hasContracts = true)
        {
            var trees = System.Linq.Enumerable.ToList(compilation.SyntaxTrees);
            var boundTrees = Guards.ProgramIndex.InParallel(trees, tree => BindTreeDeclarations(bodies, tree));
            (bool hasSourceAdd, bool hasSourceExtensionAdd) = hasContracts ? (false, false) : DetectSourceAddMethods(compilation);
            var index = new CallIndex
            {
                _compilation = compilation,
                _hasContracts = hasContracts,
                _hasSourceAdd = hasSourceAdd,
                _hasSourceExtensionAdd = hasSourceExtensionAdd,
                _collector = new BreakRoutes.Collector(compilation, isPackable),
            };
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

        private static (bool HasSourceAdd, bool HasSourceExtensionAdd) DetectSourceAddMethods(Compilation compilation)
        {
            if (!compilation.ContainsSymbolsWithName(WellKnownMemberNames.CollectionInitializerAddMethodName, SymbolFilter.Member))
            {
                return (false, false);
            }

            bool hasAdd = false;
            foreach (ISymbol symbol in compilation.GetSymbolsWithName(WellKnownMemberNames.CollectionInitializerAddMethodName, SymbolFilter.Member))
            {
                if (symbol is IMethodSymbol { Parameters.IsEmpty: false } method)
                {
                    hasAdd = true;
                    if ((method.IsExtensionMethod
                            && method.Parameters.FirstOrDefault() is { } first
                            && method.Parameters.Any(candidate => !SymbolEqualityComparer.Default.Equals(candidate, first)))
                        || method.ContainingType is { IsExtension: true })
                    {
                        return (true, true);
                    }
                }
            }

            return (hasAdd, false);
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
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Parent: BaseFieldDeclarationSyntax fieldDecl } } }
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

        private void Visit(IOperation rootOperation, IMethodSymbol? initialFunction, IOperation? initialRoot)
        {
            var pending = new List<(IOperation Operation, IMethodSymbol? Function, IOperation? Root)>
            {
                (rootOperation, initialFunction, initialRoot),
            };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                var (operation, function, root) = pending[last];
                pending.RemoveAt(last);
                (function, root) = VisitOperation(operation, function, root);
                PushChildrenReversed(pending, operation, function, root);
            }
        }

        private (IMethodSymbol? Function, IOperation? Root) VisitOperation(IOperation operation, IMethodSymbol? function, IOperation? root)
        {
            NoteSet(operation);
            NoteHandedOut(operation);
            NoteCollectionAdd(operation, function, root);
            NoteTyped(operation, function);
            if (operation is IConversionOperation converted)
            {
                NoteConverted(converted);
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
                default:
                    break;
            }

            NoteCallsAndCreations(operation, function, root);
            NoteUses(operation, function);

            _collector?.Visit(operation, function, root);
            return (function, root);
        }

        private static void PushChildrenReversed(
            List<(IOperation Operation, IMethodSymbol? Function, IOperation? Root)> pending,
            IOperation node,
            IMethodSymbol? function,
            IOperation? root)
        {
            if (node.ChildOperations.Count == 0)
            {
                return;
            }

            int start = pending.Count;
            foreach (var child in node.ChildOperations)
            {
                pending.Add((child, function, root));
            }

            for (int lo = start, hi = pending.Count - 1; lo < hi; lo++, hi--)
            {
                var temp = pending[lo];
                pending[lo] = pending[hi];
                pending[hi] = temp;
            }
        }

        // A field whose reference leaves: whoever has it can change it where no write names the field.
        private void NoteHandedOut(IOperation operation)
        {
            if (operation is IFieldReferenceOperation taken
                && (taken.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } or IAddressOfOperation
                    || taken.Syntax.Parent is RefExpressionSyntax))
            {
                _handedOut.Add(taken.Field.OriginalDefinition);
            }
        }

        private bool CanCallSourceAdd(ITypeSymbol? type) =>
            _hasSourceAdd && type is not null && (_hasSourceExtensionAdd || IsDeclaredHere(type));

        // A collection expression built by a constructor is filled through Add, which has no invocation node of its own.
        private void NoteCollectionAdd(IOperation operation, IMethodSymbol? function, IOperation? root)
        {
            if (operation is not ICollectionExpressionOperation { ConstructMethod.MethodKind: MethodKind.Constructor, Elements.IsEmpty: false } collection
                || (_compilation ?? collection.SemanticModel?.Compilation) is not { } compilation)
            {
                return;
            }

            if (!_hasContracts && !CanCallSourceAdd(collection.Type))
            {
                return;
            }

            IMethodSymbol[]? adds = ResolveAddMethods(collection);
            if (adds is null || adds.Length == 0)
            {
                if (_hasContracts)
                {
                    _collectionAddCallsBySyntax[collection.Syntax] = NoIndexedCollectionAddCalls;
                }

                return;
            }

            List<(int ElementIndex, IMethodSymbol Add)>? indexed = null;
            for (int elementIndex = 0; elementIndex < collection.Elements.Length; elementIndex++)
            {
                IOperation element = collection.Elements[elementIndex];
                IOperation? value = UnwrapCollectionElement(element);
                foreach (IMethodSymbol add in TakenBy(compilation, adds, value?.Type))
                {
                    IMethodSymbol key = (add.ReducedFrom ?? add).OriginalDefinition;
                    if (_hasContracts)
                    {
                        (indexed ??= new List<(int ElementIndex, IMethodSymbol Add)>()).Add((elementIndex, add));
                        AddCollectionAddSite(key, new CollectionAddSite(element, value, function, root));
                    }
                    else if (key.ContainingType is { } owner && IsDeclaredHere(owner) && !_collectionAdds.ContainsKey(key))
                    {
                        AddCollectionAddSite(key, new CollectionAddSite(element, value, function, root));
                    }
                }
            }

            if (_hasContracts)
            {
                _collectionAddCallsBySyntax[collection.Syntax] = indexed ?? NoIndexedCollectionAddCalls;
            }
        }

        private void AddCollectionAddSite(IMethodSymbol key, CollectionAddSite site)
        {
            if (!_collectionAdds.TryGetValue(key, out List<CollectionAddSite>? sites))
            {
                sites = new List<CollectionAddSite>();
                _collectionAdds.Add(key, sites);
            }

            sites.Add(site);
        }

        internal IEnumerable<(IOperation Element, IOperation? Value, IMethodSymbol Add)> CollectionAddCallsOf(
            Compilation compilation,
            ICollectionExpressionOperation collection)
        {
            if (collection.Elements.IsEmpty)
            {
                return Array.Empty<(IOperation Element, IOperation? Value, IMethodSymbol Add)>();
            }

            if (_hasContracts && _collectionAddCallsBySyntax.TryGetValue(collection.Syntax, out List<(int ElementIndex, IMethodSymbol Add)>? indexed))
            {
                return indexed.Count == 0
                    ? Array.Empty<(IOperation Element, IOperation? Value, IMethodSymbol Add)>()
                    : RebindIndexedCollectionAddCalls(collection, indexed);
            }

            return CollectionAddCalls(compilation, collection);
        }

        private static IEnumerable<(IOperation Element, IOperation? Value, IMethodSymbol Add)> RebindIndexedCollectionAddCalls(
            ICollectionExpressionOperation collection,
            List<(int ElementIndex, IMethodSymbol Add)> indexed)
        {
            foreach ((int elementIndex, IMethodSymbol add) in indexed)
            {
                if ((uint)elementIndex < (uint)collection.Elements.Length)
                {
                    IOperation element = collection.Elements[elementIndex];
                    yield return (element, UnwrapCollectionElement(element), add);
                }
            }
        }

        internal static IEnumerable<(IOperation Element, IOperation? Value, IMethodSymbol Add)> CollectionAddCalls(
            Compilation compilation,
            ICollectionExpressionOperation collection)
        {
            if (collection.Elements.IsEmpty || ResolveAddMethods(collection) is not { Length: > 0 } adds)
            {
                yield break;
            }

            foreach (IOperation element in collection.Elements)
            {
                IOperation? value = UnwrapCollectionElement(element);
                foreach (IMethodSymbol add in TakenBy(compilation, adds, value?.Type))
                {
                    yield return (element, value, add);
                }
            }
        }

        private static IMethodSymbol[]? ResolveAddMethods(ICollectionExpressionOperation collection)
        {
            if (collection.Type is not { } type || collection.SemanticModel is not { } model)
            {
                return null;
            }

            return model.LookupSymbols(
                    collection.Syntax.SpanStart,
                    type,
                    WellKnownMemberNames.CollectionInitializerAddMethodName,
                    includeReducedExtensionMethods: true)
                .OfType<IMethodSymbol>()
                .Where(static add => !add.Parameters.IsEmpty)
                .ToArray();
        }

        // What a spread puts in is not written out, so nothing proves it.
        private static IOperation? UnwrapCollectionElement(IOperation element) =>
            element switch
            {
                ISpreadOperation => null,
                IConversionOperation { IsImplicit: true, Type.SpecialType: SpecialType.System_Object } boxed => boxed.Operand,
                _ => element,
            };

        // The overloads an element can bind to: the one of its own type, or else every one it converts to.
        private static IMethodSymbol[] TakenBy(Compilation compilation, IMethodSymbol[] adds, ITypeSymbol? type)
        {
            if (type is null)
            {
                return adds;
            }

            IMethodSymbol[] own = adds.Where(add => SymbolEqualityComparer.Default.Equals(add.Parameters[0].Type, type)).ToArray();
            return own.Length > 0
                ? own
                : adds.Where(add => compilation.ClassifyCommonConversion(type, add.Parameters[0].Type).IsImplicit).ToArray();
        }

        private void AddDelegateTarget(IMethodSymbol method, IMethodSymbol invoke)
        {
            if (!_delegateTargets.TryGetValue(method, out HashSet<IMethodSymbol>? targets))
            {
                targets = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
                _delegateTargets.Add(method, targets);
            }

            targets.Add(invoke);
        }
        // The call sites and the values the operation makes.
        private void NoteCallsAndCreations(IOperation operation, IMethodSymbol? function, IOperation? root)
        {
            switch (operation)
            {
                case IInvocationOperation invocation:
                    AddSite(invocation.TargetMethod, new CallSite(invocation, invocation.Arguments, function, root));
                    NoteHanded(invocation.TargetMethod, invocation.Arguments);
                    NoteReturned(invocation.TargetMethod, invocation.Type);
                    NoteInstantiation(invocation.TargetMethod);
                    AddInvocationCreation(invocation, function);

                    break;
                case IObjectCreationOperation creation:
                    if (creation.Constructor is { } constructor)
                    {
                        AddSite(constructor, new CallSite(creation, creation.Arguments, function, root));
                        NoteHanded(constructor, creation.Arguments);
                        NoteInstantiation(constructor);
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
                default:
                    break;
            }
        }

        // What the operation reads, subscribes to, takes as a method group or writes.
        private void NoteUses(IOperation operation, IMethodSymbol? function)
        {
            switch (operation)
            {
                case IPropertyReferenceOperation property:
                    NoteReturned(property.Property, property.Type);
                    break;
                case IFieldReferenceOperation field:
                    NoteReturned(field.Field, field.Type);
                    break;
                case IEventAssignmentOperation { EventReference: IEventReferenceOperation subscribed } assignment
                    when Fills(subscribed.Event.ContainingAssembly):
                    NoteHanded(Guards.ValidityTests.StripConversions(assignment.HandlerValue)?.Type);
                    break;
                case IMethodReferenceOperation reference:
                    IMethodSymbol escaped = reference.Method.OriginalDefinition;
                    _escaped.Add(escaped);
                    if (reference.Parent is IDelegateCreationOperation { Type: INamedTypeSymbol { TypeKind: TypeKind.Delegate, DelegateInvokeMethod: { } invoke } })
                    {
                        AddDelegateTarget(escaped, invoke.OriginalDefinition);
                    }
                    else
                    {
                        _directEscaped.Add(escaped);
                    }

                    NoteInstantiation(reference.Method);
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
