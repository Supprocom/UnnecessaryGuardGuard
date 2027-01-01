using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Whether a value handed to the analysed code's own parameter or property reaches a time limit: a time position of .NET or a package, or a
    /// comparison with measured time. Asked at the end of the compilation for the zeros that need it; each symbol's uses are read once.
    /// </summary>
    internal sealed class TimeLimitSearch
    {
        private readonly Compilation _compilation;
        private readonly Func<SyntaxTree, SemanticModel> _modelOf;
        private readonly ValueFlow _noFlow;
        private readonly Dictionary<ISymbol, Step> _reads = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<ISymbol, Step> _writes = new(SymbolEqualityComparer.Default);
        private ILookup<ISymbol, ISymbol>? _implementations;
        private ILookup<ISymbol, IArgumentOperation>? _constructions;

        public TimeLimitSearch(Compilation compilation, Func<SyntaxTree, SemanticModel> modelOf)
        {
            _compilation = compilation;
            _modelOf = modelOf;
            _noFlow = new ValueFlow(Array.Empty<IOperation>(), compilation);
        }

        // What one symbol says by itself, and the symbols the question goes on to.
        private sealed class Step
        {
            public bool Found { get; set; }

            public List<ISymbol> Next { get; } = new();
        }

        /// <summary>True when a value handed to <paramref name="target"/> can reach a time limit.</summary>
        public bool Reaches(ISymbol target) => Search(target.OriginalDefinition, _reads, ReadStep);

        private static bool Search(ISymbol start, Dictionary<ISymbol, Step> memo, Func<ISymbol, Step> expand)
        {
            var seen = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var pending = new Stack<ISymbol>();
            pending.Push(start);
            while (pending.Count > 0)
            {
                var symbol = pending.Pop();
                if (!seen.Add(symbol))
                {
                    continue;
                }

                if (!memo.TryGetValue(symbol, out var step))
                {
                    step = expand(symbol);
                    memo.Add(symbol, step);
                }

                if (step.Found)
                {
                    return true;
                }

                foreach (var next in step.Next)
                {
                    pending.Push(next);
                }
            }

            return false;
        }

        // Where the value of a symbol goes.
        private Step ReadStep(ISymbol symbol)
        {
            var step = new Step();
            step.Next.AddRange(AlsoHolding(symbol));

            // What is put into an `out` or `ref` parameter lands in what each call passes there.
            if (symbol is IParameterSymbol { RefKind: RefKind.Out or RefKind.Ref, ContainingSymbol: IMethodSymbol method } handedBack)
            {
                foreach (var argument in ArgumentsTo(method.OriginalDefinition).Where(argument => argument.Parameter?.Ordinal == handedBack.Ordinal))
                {
                    AddEachStorage(argument.Value, step);
                }
            }

            foreach (var use in UsesOf(symbol))
            {
                Follow(use, step);
                if (step.Found)
                {
                    break;
                }
            }

            return step;
        }

        // Climbs from one use through what passes the value on, to what takes it. A container that holds the value passes it on as a whole, and
        // so does every read of an element of it: no index is followed.
        private void Follow(IOperation use, Step step)
        {
            var current = use;
            while (current.Parent is { } parent && !step.Found)
            {
                if (NamedBy(parent, current) is { } named)
                {
                    step.Next.AddRange(named);
                    return;
                }

                HandOut(parent, current, step);
                switch (parent)
                {
                    // An element of a collection initializer: the value goes on in what is created.
                    case IArgumentOperation { Parameter: { } added, Parent: IInvocationOperation { Parent: IObjectOrCollectionInitializerOperation { Parent: { } holder } } }
                        when !TimeLimitFlow.IsOwn(added, _compilation):
                        current = holder;
                        continue;
                    case IArgumentOperation argument:
                        if (!Takes(argument, step))
                        {
                            return;
                        }

                        break;
                    case ISimpleAssignmentOperation assignment when ReferenceEquals(assignment.Value, current):
                        TakenByAssignment(assignment, assignment.Target, step);
                        return;
                    case ICoalesceAssignmentOperation assignment when ReferenceEquals(assignment.Value, current):
                        AddStorage(assignment.Target, step);
                        return;
                    // `total += by` carries the value into what is added to.
                    case ICompoundAssignmentOperation assignment when ReferenceEquals(assignment.Value, current):
                        AddStorage(assignment.Target, step);
                        return;
                    case IDeconstructionAssignmentOperation deconstruction when ReferenceEquals(deconstruction.Value, current):
                        AddEachStorage(deconstruction.Target, step);
                        return;
                    case IReturnOperation:
                        AddReturnTarget(parent, step);
                        return;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual } comparison:
                        step.Found = IsMeasured(ReferenceEquals(comparison.LeftOperand, current) ? comparison.RightOperand : comparison.LeftOperand);
                        return;
                    default:
                        if (!PassesOn(parent, current))
                        {
                            return;
                        }

                        break;
                }

                current = parent;
            }
        }

        // A call on what holds the value, such as a dictionary's TryGetValue, may hand it back through an `out` that takes a time.
        private void HandOut(IOperation parent, IOperation holder, Step step)
        {
            if (parent is not IInvocationOperation call || !ReferenceEquals(call.Instance, holder) || TimeLimitFlow.IsOwn(call.TargetMethod, _compilation))
            {
                return;
            }

            foreach (var argument in call.Arguments)
            {
                if (argument.Parameter is { RefKind: RefKind.Out } parameter && IsTimeOrNullable(parameter.Type))
                {
                    AddEachStorage(argument.Value, step);
                }
            }
        }

        private static bool PassesOn(IOperation parent, IOperation value) =>
            parent switch
            {
                IConversionOperation or IParenthesizedOperation or IAwaitOperation or IBinaryOperation or ICoalesceOperation or ISwitchExpressionArmOperation or ISwitchExpressionOperation => true,
                IConditionalOperation conditional => !ReferenceEquals(conditional.Condition, value),
                IArrayInitializerOperation or ICollectionExpressionOperation or ISpreadOperation or ITupleOperation => true,
                IArrayCreationOperation creation => ReferenceEquals(creation.Initializer, value),
                IArrayElementReferenceOperation element => ReferenceEquals(element.ArrayReference, value),
                IFieldReferenceOperation field => ReferenceEquals(field.Instance, value) && field.Field.ContainingType.IsTupleType,
                IPropertyReferenceOperation property => IsTimeOrNullable(property.Property.ContainingType)
                    || (property.Property.IsIndexer && ReferenceEquals(property.Instance, value)),
                IDelegateCreationOperation creation => ReferenceEquals(creation.Target, value),
                IInvocationOperation invocation => IsComputation(invocation.TargetMethod)
                    || (invocation.TargetMethod.MethodKind == MethodKind.DelegateInvoke && ReferenceEquals(invocation.Instance, value)),
                IObjectCreationOperation creation => IsTimeOrNullable(creation.Type),
                IUnaryOperation => true,
                IWithOperation copy => ReferenceEquals(copy.Operand, value),
                IConditionalAccessOperation access => ReferenceEquals(access.WhenNotNull, value) || KeepsItsReceiver(access.WhenNotNull),
                _ => false,
            };

        // What follows `?.` computes with its receiver, so the receiver's value goes on in the result.
        private static bool KeepsItsReceiver(IOperation access) =>
            ValidityTests.StripConversions(access) switch
            {
                IInvocationOperation invocation => IsComputation(invocation.TargetMethod)
                    || invocation.TargetMethod.MethodKind == MethodKind.DelegateInvoke,
                IPropertyReferenceOperation property => IsTimeOrNullable(property.Property.ContainingType),
                _ => false,
            };

        // True when the argument only feeds a computation, so that the value goes on in its result.
        private bool Takes(IArgumentOperation argument, Step step)
        {
            var call = argument.Parent;
            if (argument.Parameter is not { } parameter || call is null)
            {
                return false;
            }

            if (IsTimeLimit(call, argument.Value, parameter))
            {
                step.Found = true;
                return false;
            }

            if (TimeLimitFlow.IsOwn(parameter, _compilation))
            {
                step.Next.Add(parameter.OriginalDefinition);
                return false;
            }

            return call is IInvocationOperation invocation ? IsComputation(invocation.TargetMethod) : call is IObjectCreationOperation creation && IsTimeOrNullable(creation.Type);
        }

        private void TakenByAssignment(ISimpleAssignmentOperation assignment, IOperation target, Step step)
        {
            if (ValidityTests.StripConversions(target) is IPropertyReferenceOperation { Property: var property }
                && !TimeLimitFlow.IsOwn(property, _compilation)
                && IsTimeLimit(assignment, assignment.Value, property))
            {
                step.Found = true;
                return;
            }

            AddStorage(target, step);
        }

        // A time position (BoundPositions) that can be a limit and whose documentation gives zero no meaning.
        private bool IsTimeLimit(IOperation call, IOperation value, ISymbol target)
        {
            if (target is IParameterSymbol parameter && DotNetMeaning.DefinesParameterLiteral(parameter, 0, _compilation))
            {
                return false;
            }

            return BoundPositions.Of(call, call, _noFlow).Any(candidate => ReferenceEquals(candidate.Value, value)
                && IsTimePosition(candidate.Position)
                && (!string.Equals(candidate.Position, "timeout", StringComparison.Ordinal)
                    || (!TimeLimitFlow.IsOwn(target, _compilation) && (IsNumber(target) || TimeLimitFlow.CanBeTimeLimit(target, _compilation)))));
        }

        private static bool IsTimePosition(string position) =>
            position is "extern argument" or "CancelAfter" or "WaitForExit" or "Task.Delay" or "Task.Delay in WhenAny" or "timeout" or "new CancellationTokenSource"
            || position.StartsWith("Timer ", StringComparison.Ordinal);

        // A timeout in milliseconds.
        private static bool IsNumber(ISymbol target) =>
            target is IParameterSymbol { Type.SpecialType: SpecialType.System_Int32 or SpecialType.System_Int64 }
                or IPropertySymbol { Type.SpecialType: SpecialType.System_Int32 or SpecialType.System_Int64 };

        // The symbols that name what the parent makes of the value: a declaration it initializes, a pattern's or a loop's variables.
        private static IEnumerable<ISymbol>? NamedBy(IOperation parent, IOperation value) =>
            parent switch
            {
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => new ISymbol[] { declarator.Symbol },
                IFieldInitializerOperation initializer => initializer.InitializedFields,
                IPropertyInitializerOperation initializer => initializer.InitializedProperties,
                IIsPatternOperation isPattern when ReferenceEquals(isPattern.Value, value) =>
                    isPattern.Pattern.DescendantsAndSelf().Select(DeclaredBy).OfType<ILocalSymbol>(),
                IForEachLoopOperation loop when ReferenceEquals(loop.Collection, value) => loop.Locals,
                _ => null,
            };

        private void AddEachStorage(IOperation target, Step step)
        {
            switch (target)
            {
                case IDeclarationExpressionOperation declaration:
                    AddEachStorage(declaration.Expression, step);
                    break;
                case ITupleOperation tuple:
                    foreach (var element in tuple.Elements)
                    {
                        AddEachStorage(element, step);
                    }

                    break;
                default:
                    AddStorage(target, step);
                    break;
            }
        }

        private void AddStorage(IOperation target, Step step)
        {
            // A write into an element is a write into what holds it.
            switch (ValidityTests.StripConversions(target))
            {
                case IArrayElementReferenceOperation element:
                    AddStorage(element.ArrayReference, step);
                    return;
                case IPropertyReferenceOperation { Property.IsIndexer: true, Instance: { } holder }:
                    AddStorage(holder, step);
                    return;
                default:
                    break;
            }

            ISymbol? symbol = ValidityTests.StripConversions(target) switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation { Property.IsIndexer: false } property => property.Property,
                _ => null,
            };
            if (symbol is not null && TimeLimitFlow.IsOwn(symbol, _compilation))
            {
                step.Next.Add(symbol.OriginalDefinition);
            }
        }

        private void AddReturnTarget(IOperation returned, Step step)
        {
            for (var current = returned.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case ILocalFunctionOperation local:
                        step.Next.Add(local.Symbol);
                        return;
                    case IAnonymousFunctionOperation anonymous:
                        Follow(anonymous, step);
                        return;
                    default:
                        break;
                }
            }

            var owner = _modelOf(returned.Syntax.SyntaxTree).GetEnclosingSymbol(returned.Syntax.SpanStart);
            if (owner is IMethodSymbol { AssociatedSymbol: IPropertySymbol property })
            {
                step.Next.Add(property.OriginalDefinition);
            }
            else if (owner is IMethodSymbol or IPropertySymbol)
            {
                step.Next.Add(owner.OriginalDefinition);
            }
        }

        private static ISymbol? DeclaredBy(IOperation pattern) =>
            pattern switch
            {
                IDeclarationPatternOperation declaration => declaration.DeclaredSymbol,
                IRecursivePatternOperation recursive => recursive.DeclaredSymbol,
                _ => null,
            };

        // The .NET members that only change a time's unit or size.
        private static bool IsComputation(IMethodSymbol method) =>
            IsTimeOrNullable(method.ContainingType) || WellKnown.IsLibraryType(method.ContainingType, "System.Math");

        private static bool IsTimeOrNullable(ITypeSymbol? type) =>
            type is { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T }
            || WellKnown.IsLibraryType(type, "System.TimeSpan", "System.DateTime", "System.DateTimeOffset");

        // The operations that read a symbol: for a method, its calls.
        private IEnumerable<IOperation> UsesOf(ISymbol symbol)
        {
            var index = ProgramIndex.Of(_compilation);
            IEnumerable<SimpleNameSyntax> names;
            var scope = symbol is IParameterSymbol or ILocalSymbol ? ScopeOf(symbol) : null;
            if (scope is not null)
            {
                names = index.NamesInTree(scope.SyntaxTree, symbol.Name).Where(name => scope.Span.Contains(name.Span));
            }
            else
            {
                names = index.Names.TryGetValue(symbol.Name, out var all) ? all : Enumerable.Empty<SimpleNameSyntax>();
            }

            foreach (var name in names)
            {
                var model = _modelOf(name.SyntaxTree);
                var found = model.GetSymbolInfo(name).Symbol;
                if (found is IMethodSymbol { ReducedFrom: { } reduced })
                {
                    found = reduced;
                }

                if (SymbolEqualityComparer.Default.Equals(found?.OriginalDefinition, symbol)
                    && model.GetOperation(Expression(name)) is { } operation)
                {
                    yield return operation;
                }
            }
        }

        // What is handed to a method's parameters: the arguments of its calls, or of what constructs through it. A constructor is named by
        // no call: `new T(...)`, `new(...)`, `: this(...)`, `: base(...)` and a primary constructor's base arguments are read as they stand.
        private IEnumerable<IArgumentOperation> ArgumentsTo(IMethodSymbol method)
        {
            if (method.MethodKind != MethodKind.Constructor)
            {
                return UsesOf(method).OfType<IInvocationOperation>().SelectMany(call => call.Arguments);
            }

            _constructions ??= _compilation.SyntaxTrees
                .SelectMany(tree => tree.GetRoot().DescendantNodes()
                    .Where(node => node is BaseObjectCreationExpressionSyntax or ConstructorInitializerSyntax or PrimaryConstructorBaseTypeSyntax)
                    .Select(node => _modelOf(tree).GetOperation(node)))
                .SelectMany(Constructed)
                .ToLookup(pair => pair.Constructor, pair => pair.Argument, SymbolEqualityComparer.Default);
            return _constructions[method];
        }

        private static IEnumerable<(ISymbol Constructor, IArgumentOperation Argument)> Constructed(IOperation? operation) =>
            operation switch
            {
                IObjectCreationOperation { Constructor: { } constructor } creation =>
                    creation.Arguments.Select(argument => ((ISymbol)constructor.OriginalDefinition, argument)),
                IInvocationOperation invocation => invocation.Arguments.Select(argument => ((ISymbol)invocation.TargetMethod.OriginalDefinition, argument)),
                _ => Enumerable.Empty<(ISymbol Constructor, IArgumentOperation Argument)>(),
            };

        // The member that holds every use of a local or parameter; a setter's `value` is declared by its property.
        private SyntaxNode? ScopeOf(ISymbol symbol)
        {
            var declared = symbol is IParameterSymbol { IsImplicitlyDeclared: true, ContainingSymbol: IMethodSymbol { AssociatedSymbol: { } property } } ? property : symbol;
            var member = declared.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax().AncestorsAndSelf().OfType<MemberDeclarationSyntax>().FirstOrDefault();

            // Each top-level statement is a member of its own; their locals are the file's.
            return member is GlobalStatementSyntax ? member.Parent : member;
        }

        // The expression a name stands for: the member access it ends, and the call of a method it names.
        private static ExpressionSyntax Expression(SimpleNameSyntax name)
        {
            ExpressionSyntax node = name;
            if ((node.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, node))
                || node.Parent is MemberBindingExpressionSyntax)
            {
                node = (ExpressionSyntax)node.Parent;
            }

            return node.Parent is InvocationExpressionSyntax call && ReferenceEquals(call.Expression, node) ? call : node;
        }

        // Where a value handed to this symbol also lands: a setter's `value`, the property a record parameter declares, and the members that
        // override or implement it (both ways for a property, which is read through either).
        private IEnumerable<ISymbol> AlsoHolding(ISymbol symbol)
        {
            switch (symbol)
            {
                case IParameterSymbol { ContainingSymbol: IMethodSymbol method } parameter:
                    var implemented = ImplementationsOf(method).OfType<IMethodSymbol>()
                        .Select(found => (ISymbol)found.Parameters[parameter.Ordinal].OriginalDefinition);
                    var declared = method.ContainingType.GetMembers(parameter.Name).OfType<IPropertySymbol>()
                        .Where(property => SameDeclaration(property, parameter));
                    return implemented.Concat(declared);
                case IPropertySymbol property:
                    var written = property.SetMethod is { Parameters: [.., var value] } setter && !setter.DeclarationsIn(_compilation).IsEmpty
                        ? new ISymbol[] { value }
                        : Array.Empty<ISymbol>();
                    return written.Concat(BasesOf(property)).Concat(ImplementationsOf(property));
                default:
                    return Enumerable.Empty<ISymbol>();
            }
        }

        private bool SameDeclaration(ISymbol first, ISymbol second) =>
            first.DeclarationsIn(_compilation).Any(one => second.DeclarationsIn(_compilation).Any(other => one.SyntaxTree == other.SyntaxTree && one.Span == other.Span));

        private IEnumerable<ISymbol> ImplementationsOf(ISymbol member)
        {
            if (!(member.IsVirtual || member.IsAbstract || member.IsOverride || member.ContainingType.TypeKind == TypeKind.Interface))
            {
                return Enumerable.Empty<ISymbol>();
            }

            _implementations ??= TypesOf(_compilation.Assembly.GlobalNamespace)
                .SelectMany(type => type.GetMembers())
                .Where(found => found is IMethodSymbol or IPropertySymbol)
                .SelectMany(found => BasesOf(found).Select(based => (Based: based, Found: found.OriginalDefinition)))
                .ToLookup(pair => pair.Based, pair => pair.Found, SymbolEqualityComparer.Default);
            return _implementations[member];
        }

        private static IEnumerable<INamedTypeSymbol> TypesOf(INamespaceOrTypeSymbol container) =>
            container.GetMembers().OfType<INamespaceOrTypeSymbol>()
                .SelectMany(member => member is INamedTypeSymbol type ? TypesOf(type).Prepend(type) : TypesOf(member));

        private static IEnumerable<ISymbol> BasesOf(ISymbol member)
        {
            ISymbol? overridden = member switch
            {
                IMethodSymbol method => method.OverriddenMethod,
                IPropertySymbol property => property.OverriddenProperty,
                _ => null,
            };
            var implemented = member.ContainingType.AllInterfaces
                .SelectMany(contract => contract.GetMembers())
                .Where(candidate => candidate.Kind == member.Kind
                    && SymbolEqualityComparer.Default.Equals(member.ContainingType.FindImplementationForInterfaceMember(candidate), member));
            return (overridden is null ? implemented : implemented.Append(overridden)).Select(found => found.OriginalDefinition);
        }

        // Measured time: the clock of this moment or since a start, or a value some write into which holds it.
        private bool IsMeasured(IOperation value) =>
            ReadsClock(value) || ReferencedBy(value).Any(symbol => Search(symbol, _writes, WriteStep));

        private Step WriteStep(ISymbol symbol)
        {
            var step = new Step();

            // A record's property holds what its primary constructor's parameter is handed.
            if (symbol is IPropertySymbol property)
            {
                step.Next.AddRange(property.ContainingType.InstanceConstructors
                    .SelectMany(constructor => constructor.Parameters)
                    .Where(parameter => SameDeclaration(property, parameter)));
            }

            foreach (var value in WritesInto(symbol))
            {
                step.Found |= ReadsClock(value);
                step.Next.AddRange(ReferencedBy(value));
            }

            return step;
        }

        private bool ReadsClock(IOperation value) =>
            value.DescendantsAndSelf().Any(operation => operation switch
            {
                IPropertyReferenceOperation { Property: var property } =>
                    (property.Name is "Now" or "UtcNow" && WellKnown.IsLibraryType(property.ContainingType, "System.DateTime", "System.DateTimeOffset"))
                    || LimitsCollector.IsStopwatchElapsed(property, _compilation),
                IInvocationOperation { TargetMethod: var method } =>
                    string.Equals(method.Name, "GetElapsedTime", StringComparison.Ordinal) && WellKnown.IsLibraryType(method.ContainingType, "System.Diagnostics.Stopwatch"),
                _ => false,
            });

        private IEnumerable<ISymbol> ReferencedBy(IOperation value) =>
            value.DescendantsAndSelf()
                .Select(operation => operation switch
                {
                    ILocalReferenceOperation local => local.Local,
                    IParameterReferenceOperation parameter => parameter.Parameter,
                    IFieldReferenceOperation field => field.Field,
                    IPropertyReferenceOperation property => property.Property,
                    IInvocationOperation invocation => (ISymbol)invocation.TargetMethod,
                    _ => null,
                })
                .OfType<ISymbol>()
                .Where(symbol => TimeLimitFlow.IsOwn(symbol, _compilation))
                .Select(symbol => symbol.OriginalDefinition);

        // The values written into a symbol: its initializer or returned expressions, the assignments to it, and a parameter's arguments.
        private IEnumerable<IOperation> WritesInto(ISymbol symbol)
        {
            if (symbol is IParameterSymbol { ContainingSymbol: IMethodSymbol method } parameter)
            {
                return ArgumentsTo(method.OriginalDefinition)
                    .Where(argument => argument.Parameter?.Ordinal == parameter.Ordinal)
                    .Select(argument => argument.Value);
            }

            var declared = symbol.DeclarationsIn(_compilation).SelectMany(reference => DeclaredValues(reference.GetSyntax()));
            var assigned = symbol is IMethodSymbol
                ? Enumerable.Empty<IOperation>()
                : UsesOf(symbol).Select(use => use.Parent)
                    .OfType<IAssignmentOperation>()
                    .Where(assignment => ReferencedBy(assignment.Target).Contains(symbol, SymbolEqualityComparer.Default))
                    .Select(assignment => assignment.Value);
            return declared.Concat(assigned);
        }

        private IEnumerable<IOperation> DeclaredValues(SyntaxNode declaration)
        {
            IEnumerable<ExpressionSyntax> expressions = declaration switch
            {
                VariableDeclaratorSyntax { Initializer.Value: var value } => new[] { value },
                PropertyDeclarationSyntax { Initializer.Value: var value } => new[] { value },
                SingleVariableDesignationSyntax designation => designation.Ancestors().OfType<IsPatternExpressionSyntax>().Select(pattern => pattern.Expression),
                _ => declaration.DescendantNodesAndSelf().SelectMany(node => node switch
                {
                    ReturnStatementSyntax { Expression: { } returned } => new[] { returned },
                    ArrowExpressionClauseSyntax arrow => new[] { arrow.Expression },
                    _ => Array.Empty<ExpressionSyntax>(),
                }),
            };
            var model = _modelOf(declaration.SyntaxTree);
            return expressions.Select(expression => model.GetOperation(expression)).OfType<IOperation>();
        }
    }
}
