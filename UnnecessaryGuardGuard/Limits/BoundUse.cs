using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Whether a named value is a bound in the code as written: some use of it is an ordering comparison, a size, count, capacity,
    /// index or step argument (an argument the callee uses so, followed through the callee's body), arithmetic whose result is one of
    /// those, a <c>??</c> or other default, or a clamp. A value used only as an operand of a formula, hashed, formatted, or tested
    /// for identity bounds nothing, and one without a use bounds nothing (Overwatch 20 Dec, L1a).
    /// </summary>
    internal sealed class BoundUse
    {
        // .NET APIs whose integer argument is a length, capacity, count or size, or a clamp or check against a bound: the type by its metadata
        // name resolved from the compilation's references, and the members of that type. Never matched by name text alone.
        private static readonly (string Type, string[] Members)[] BoundingApis =
        {
            ("System.Collections.Generic.List`1", new[] { ".ctor" }),
            ("System.Collections.Generic.Dictionary`2", new[] { ".ctor" }),
            ("System.Collections.Generic.HashSet`1", new[] { ".ctor" }),
            ("System.Collections.Generic.Queue`1", new[] { ".ctor" }),
            ("System.Collections.Generic.Stack`1", new[] { ".ctor" }),
            ("System.Text.StringBuilder", new[] { ".ctor" }),
            ("System.Buffers.ArrayPool`1", new[] { "Rent" }),
            ("System.Array", new[] { "Resize" }),
            ("System.Span`1", new[] { "Slice" }),
            ("System.ReadOnlySpan`1", new[] { "Slice" }),
            ("System.Memory`1", new[] { "Slice" }),
            ("System.ReadOnlyMemory`1", new[] { "Slice" }),
            ("System.Linq.Enumerable", new[] { "Take", "Skip", "TakeLast", "SkipLast", "Range", "Repeat" }),
            ("System.Math", new[] { "Min", "Max", "Clamp" }),
            ("System.ArgumentOutOfRangeException", new[] { "ThrowIfLessThan", "ThrowIfLessThanOrEqual", "ThrowIfGreaterThan", "ThrowIfGreaterThanOrEqual" }),
            ("System.Threading.Tasks.Task", new[] { "Delay" }),
            ("System.Threading.CancellationTokenSource", new[] { "CancelAfter" }),
        };

        private bool IsApi(IMethodSymbol method, IEnumerable<(string Type, string[] Members)> apis)
        {
            foreach (var (type, members) in apis)
            {
                if (_compilation.GetTypeByMetadataName(type) is { } known
                    && SymbolEqualityComparer.Default.Equals(method.ContainingType.OriginalDefinition, known)
                    && members.Contains(method.Name, StringComparer.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private readonly Compilation _compilation;
        private readonly Func<SyntaxTree, SemanticModel> _modelOf;
        private readonly Func<Location, bool>? _isClassOneLocation;
        private readonly System.Collections.Concurrent.ConcurrentDictionary<ISymbol, BoundKind> _memo = new(SymbolEqualityComparer.Default);
        private readonly System.Collections.Concurrent.ConcurrentDictionary<ISymbol, string> _positions = new(SymbolEqualityComparer.Default);
        private ILookup<string, IdentifierNameSyntax>? _identifiersByName;
        private string _lastPosition = "default";

        // The word the finding names for this bound ("comparison", "size", "default", or the .NET API it bounds), as the approved UGG7001 text does.
        private BoundKind Bound(string position)
        {
            _lastPosition = position;
            return BoundKind.Bound;
        }

        /// <summary>The position word of the first bounding use found for the constant ("comparison", "size", "default", the API name).</summary>
        public string PositionOf(ISymbol constant)
        {
            if (_positions.TryGetValue(constant.OriginalDefinition, out var position))
            {
                return position;
            }

            return "default";
        }


        public BoundUse(Compilation compilation, Func<SyntaxTree, SemanticModel> modelOf, Func<Location, bool>? isClassOneLocation = null)
        {
            _compilation = compilation;
            _modelOf = modelOf;
            _isClassOneLocation = isClassOneLocation;
        }

        /// <summary>True when the symbol (a parameter, local or field) was reached by a constant's bounding use: the source of what it bounds is resolved.</summary>
        public bool IsBoundSymbol(ISymbol symbol) => _memo.TryGetValue(symbol.OriginalDefinition, out var kind) && kind == BoundKind.Bound;

        /// <summary>Whether some use of the constant bounds or decides something.</summary>
        public BoundKind Of(ISymbol constant)
        {
            var root = constant.OriginalDefinition;
            if (_memo.TryGetValue(root, out var cached))
            {
                return cached;
            }

            var cuts = 0;
            var result = Evaluate(
                root,
                new HashSet<ISymbol>(SymbolEqualityComparer.Default),
                new HashSet<ISymbol>(SymbolEqualityComparer.Default),
                ref cuts);
            _memo[root] = result;
            return result;
        }

        // Every use is followed through the callee's body, memoised and cycle-safe (as H2 follows a callee to its end). Within one top-level
        // Of(root) search, `explored` ensures each reachable symbol is expanded at most once (linear O(V + E) even across call cycles).
        private BoundKind Evaluate(ISymbol symbol, HashSet<ISymbol> visiting, HashSet<ISymbol> explored, ref int cuts)
        {
            symbol = symbol.OriginalDefinition;
            if (_memo.TryGetValue(symbol, out var known))
            {
                return known;
            }

            if (!visiting.Add(symbol) || !explored.Add(symbol))
            {
                cuts++;
                return BoundKind.None;
            }

            var cutsBefore = cuts;
            var result = ClassifyUses(symbol, visiting, explored, ref cuts);
            visiting.Remove(symbol);
            if (result == BoundKind.Bound)
            {
                _positions[symbol] = _lastPosition;
            }

            if (result == BoundKind.Bound || cuts == cutsBefore)
            {
                _memo[symbol] = result;
            }

            return result;
        }

        private static IPropertySymbol? RecordPropertyOf(ISymbol symbol) =>
            symbol is IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType: { IsRecord: true } recordType } } recordParam
                ? recordType.GetMembers(recordParam.Name).OfType<IPropertySymbol>().FirstOrDefault()
                : null;

        private IEnumerable<IdentifierNameSyntax> MatchingIdentifiers(ISymbol symbol)
        {
            if (symbol is ILocalSymbol or IParameterSymbol)
            {
                foreach (var scope in LocalScopesOf(symbol))
                {
                    foreach (var name in scope.DescendantNodes().OfType<IdentifierNameSyntax>())
                    {
                        if (string.Equals(name.Identifier.ValueText, symbol.Name, StringComparison.Ordinal))
                        {
                            yield return name;
                        }
                    }
                }

                yield break;
            }

            var index = _identifiersByName ??= _compilation.SyntaxTrees
                .SelectMany(static tree => tree.GetRoot().DescendantNodes().OfType<IdentifierNameSyntax>())
                .ToLookup(static id => id.Identifier.ValueText, StringComparer.Ordinal);
            foreach (var name in index[symbol.Name])
            {
                yield return name;
            }
        }

        private BoundKind ClassifyUses(ISymbol symbol, HashSet<ISymbol> visiting, HashSet<ISymbol> explored, ref int cuts)
        {
            var result = RecordPropertyOf(symbol) is { } recordProperty ? FollowTarget(recordProperty, visiting, explored, ref cuts, direct: true) : BoundKind.None;
            if (result == BoundKind.Bound)
            {
                return result;
            }

            string? firstPosition = null;
            SyntaxTree? lastTree = null;
            SemanticModel? model = null;
            foreach (var name in MatchingIdentifiers(symbol))
            {
                var tree = name.SyntaxTree;
                if (!ReferenceEquals(tree, lastTree))
                {
                    lastTree = tree;
                    model = _modelOf(tree);
                }

                if (model is null
                    || !SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, symbol)
                    || (_isClassOneLocation is not null && _isClassOneLocation(name.GetLocation())))
                {
                    continue;
                }

                var kind = Classify(name, model, visiting, explored, ref cuts);
                if (kind > result)
                {
                    result = kind;
                }

                if (kind == BoundKind.Bound && symbol is IFieldSymbol { IsConst: true } or ILocalSymbol { IsConst: true })
                {
                    // The role of a constant's declaration is the use that makes it a site: a use as a loop step (ruling-2026-12-21-class7step) wins
                    // over a bound that applies the same constant, so the scan goes on past the first bounding use to look for a step.
                    firstPosition ??= _lastPosition;
                    if (IsLoopStep(name))
                    {
                        _lastPosition = "loop step";
                        return BoundKind.Bound;
                    }

                    continue;
                }

                if (result == BoundKind.Bound)
                {
                    return result;
                }
            }

            if (firstPosition is not null)
            {
                _lastPosition = firstPosition;
            }

            return result;
        }

        // The value is applied to a variable by a compound assignment (`scale *= Divisor`, `i += Divisor`) inside a loop: the loop's step.
        private static bool IsLoopStep(ExpressionSyntax use)
        {
            SyntaxNode node = use;
            while (node.Parent is ParenthesizedExpressionSyntax or CheckedExpressionSyntax or CastExpressionSyntax)
            {
                node = node.Parent;
            }

            if (node.Parent is not AssignmentExpressionSyntax assignment || !ReferenceEquals(assignment.Right, node)
                || !(assignment.IsKind(SyntaxKind.AddAssignmentExpression) || assignment.IsKind(SyntaxKind.SubtractAssignmentExpression)
                    || assignment.IsKind(SyntaxKind.MultiplyAssignmentExpression) || assignment.IsKind(SyntaxKind.DivideAssignmentExpression)
                    || assignment.IsKind(SyntaxKind.LeftShiftAssignmentExpression) || assignment.IsKind(SyntaxKind.RightShiftAssignmentExpression)))
            {
                return false;
            }

            foreach (var ancestor in assignment.Ancestors())
            {
                if (ancestor is MemberDeclarationSyntax or LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax)
                {
                    return false;
                }

                bool isGeometricOrShiftStep = assignment.IsKind(SyntaxKind.MultiplyAssignmentExpression)
                    || assignment.IsKind(SyntaxKind.DivideAssignmentExpression)
                    || assignment.IsKind(SyntaxKind.LeftShiftAssignmentExpression)
                    || assignment.IsKind(SyntaxKind.RightShiftAssignmentExpression);
                switch (ancestor)
                {
                    case ForStatementSyntax forStmt:
                        return isGeometricOrShiftStep
                            || forStmt.Incrementors.Any(inc => inc.Span.Contains(assignment.Span))
                            || LoopConditionReferencesTarget(forStmt.Condition, assignment.Left);
                    case WhileStatementSyntax whileStmt:
                        return isGeometricOrShiftStep || LoopConditionReferencesTarget(whileStmt.Condition, assignment.Left);
                    case DoStatementSyntax doStmt:
                        return isGeometricOrShiftStep || LoopConditionReferencesTarget(doStmt.Condition, assignment.Left);
                    default:
                        break;
                }
            }

            return false;
        }

        private static bool LoopConditionReferencesTarget(ExpressionSyntax? condition, ExpressionSyntax target)
        {
            if (condition is null || target is not IdentifierNameSyntax id)
            {
                return false;
            }

            return condition.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(n =>
                string.Equals(n.Identifier.ValueText, id.Identifier.ValueText, StringComparison.Ordinal));
        }

        // Where to look for the uses of a local or parameter: inside its declaring member.
        private static IEnumerable<SyntaxNode> LocalScopesOf(ISymbol symbol)
        {
            foreach (var reference in symbol.DeclaringSyntaxReferences)
            {
                var member = reference.GetSyntax().AncestorsAndSelf().OfType<MemberDeclarationSyntax>().FirstOrDefault();
                if (member is not null)
                {
                    yield return member;
                }
            }
        }

        private static SyntaxNode UnwrapUseExpression(ExpressionSyntax use)
        {
            SyntaxNode node = use;
            while (true)
            {
                var parent = node.Parent;
                if (parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, node))
                {
                    node = access;
                }
                else if (parent is InvocationExpressionSyntax invocation && ReferenceEquals(invocation.Expression, node))
                {
                    node = invocation;
                }
                else if (parent is ParenthesizedExpressionSyntax or CheckedExpressionSyntax or CastExpressionSyntax or PrefixUnaryExpressionSyntax)
                {
                    node = parent;
                }
                else
                {
                    return node;
                }
            }
        }

        private BoundKind Classify(ExpressionSyntax use, SemanticModel model, HashSet<ISymbol> visiting, HashSet<ISymbol> explored, ref int cuts, bool direct = true)
        {
            SyntaxNode node = UnwrapUseExpression(use);

            switch (node.Parent)
            {
                case BinaryExpressionSyntax binary:
                    return ClassifyBinary(binary, node, model, visiting, explored, ref cuts, direct);
                case RelationalPatternSyntax pattern:
                    return Bound(ComparisonPosition(pattern));
                case ForStatementSyntax forStmt when ReferenceEquals(forStmt.Condition, node):
                    return Bound("loop");
                case ArrayRankSpecifierSyntax:
                case StackAllocArrayCreationExpressionSyntax:
                    return Bound("size");
                case ArgumentSyntax { Parent: BracketedArgumentListSyntax }:
                    return Bound("index");
                case ArgumentSyntax { Parent: TupleExpressionSyntax tuple }:
                    return Classify(tuple, model, visiting, explored, ref cuts, direct);
                case ArgumentSyntax argument:
                    return ClassifyArgument(argument, model, visiting, explored, ref cuts);
                case ConditionalExpressionSyntax conditional when ReferenceEquals(conditional.WhenTrue, node) || ReferenceEquals(conditional.WhenFalse, node):
                    return Classify(conditional, model, visiting, explored, ref cuts, direct);
                case SwitchExpressionArmSyntax arm when ReferenceEquals(arm.Expression, node) && arm.Parent is SwitchExpressionSyntax switchExpr:
                    return Classify(switchExpr, model, visiting, explored, ref cuts, direct);
                case EqualsValueClauseSyntax { Parent: ParameterSyntax }:
                    return Bound("default");
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }:
                    return model.GetDeclaredSymbol(declarator) is { } declared ? FollowTarget(declared, visiting, explored, ref cuts, direct) : BoundKind.None;
                case EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax property }:
                    return model.GetDeclaredSymbol(property) is { } declaredProperty ? FollowTarget(declaredProperty, visiting, explored, ref cuts, direct) : BoundKind.None;
                case ArrowExpressionClauseSyntax { Parent: PropertyDeclarationSyntax arrowProperty }:
                    return model.GetDeclaredSymbol(arrowProperty) is { } bodyProperty ? FollowTarget(bodyProperty, visiting, explored, ref cuts, direct) : BoundKind.None;
                case ReturnStatementSyntax:
                case ArrowExpressionClauseSyntax { Parent: MethodDeclarationSyntax or LocalFunctionStatementSyntax }:
                    return model.GetEnclosingSymbol(node.SpanStart) is IMethodSymbol returningMethod ? Evaluate(returningMethod, visiting, explored, ref cuts) : BoundKind.None;
                case AssignmentExpressionSyntax assignment when ReferenceEquals(assignment.Right, node):
                    if (node is ExpressionSyntax stepExpr && IsLoopStep(stepExpr))
                    {
                        return Bound("loop step");
                    }

                    if (assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression))
                    {
                        return Bound("default");
                    }

                    return model.GetSymbolInfo(assignment.Left).Symbol is { } target ? FollowTarget(target, visiting, explored, ref cuts, direct) : BoundKind.None;
                default:
                    return BoundKind.None;
            }
        }

        // Overwatch 21 Dec, rows 45 and 46: a store into a target that other code can set later (a non-readonly field, or a settable property
        // that isn't private) is a default, and a site under L1a ("a default"). A store into a readonly, get-only or const target is followed to
        // that target's uses, and they decide; if every use is outside the analysed code, it isn't a site.
        private BoundKind FollowTarget(ISymbol target, HashSet<ISymbol> visiting, HashSet<ISymbol> explored, ref int cuts, bool direct)
        {
            if (CannotBeSetLater(target))
            {
                return Evaluate(target, visiting, explored, ref cuts);
            }

            if (CanOtherCodeSetLater(target))
            {
                return Bound("default");
            }

            if (!direct)
            {
                // The result of arithmetic stored in a local or a private member bounds what its own uses bound.
                return Evaluate(target, visiting, explored, ref cuts);
            }

            var own = Evaluate(target, visiting, explored, ref cuts);
            if (own == BoundKind.Bound)
            {
                return own;
            }

            if (target is ILocalSymbol && !HasPlainReassignment(target))
            {
                return BoundKind.None;
            }

            return HasNonIdentityRead(target) ? Bound("default") : BoundKind.None;
        }

        private bool HasPlainReassignment(ISymbol local) =>
            MatchingIdentifiers(local).Any(name =>
                name.Parent is AssignmentExpressionSyntax assign
                && assign.IsKind(SyntaxKind.SimpleAssignmentExpression)
                && ReferenceEquals(assign.Left, name)
                && SymbolEqualityComparer.Default.Equals(_modelOf(name.SyntaxTree).GetSymbolInfo(name).Symbol?.OriginalDefinition, local.OriginalDefinition));

        private BoundKind ClassifyBinary(BinaryExpressionSyntax binary, SyntaxNode node, SemanticModel model, HashSet<ISymbol> visiting, HashSet<ISymbol> explored, ref int cuts, bool direct)
        {
            if (binary.IsKind(SyntaxKind.LessThanExpression) || binary.IsKind(SyntaxKind.LessThanOrEqualExpression)
                || binary.IsKind(SyntaxKind.GreaterThanExpression) || binary.IsKind(SyntaxKind.GreaterThanOrEqualExpression)
                || (!direct && (binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression))))
            {
                return Bound(ComparisonPosition(binary));
            }

            if (binary.IsKind(SyntaxKind.CoalesceExpression))
            {
                return ReferenceEquals(binary.Right, node) ? Bound("default") : BoundKind.None;
            }

            return IsArithmetic(binary) ? Classify(binary, model, visiting, explored, ref cuts, direct: false) : BoundKind.None;
        }

        private static string ComparisonPosition(SyntaxNode comparisonNode)
        {
            foreach (var ancestor in comparisonNode.Ancestors())
            {
                if (ancestor is ForStatementSyntax forStmt && forStmt.Condition is not null && forStmt.Condition.Span.Contains(comparisonNode.Span))
                {
                    return "loop";
                }

                if (ancestor is IfStatementSyntax ifStmt && ifStmt.Condition.Span.Contains(comparisonNode.Span) && ThrowsOnTrueBranch(ifStmt.Statement))
                {
                    return "refusal";
                }

                if (ancestor is StatementSyntax or MemberDeclarationSyntax or AnonymousFunctionExpressionSyntax)
                {
                    break;
                }
            }

            return "comparison";
        }

        private static bool ThrowsOnTrueBranch(StatementSyntax statement) =>
            statement switch
            {
                ThrowStatementSyntax => true,
                BlockSyntax { Statements.Count: > 0 } block => block.Statements[^1] is ThrowStatementSyntax,
                _ => false,
            };

        private static bool CannotBeSetLater(ISymbol target) =>
            target switch
            {
                IFieldSymbol field => field.IsConst || field.IsReadOnly,
                ILocalSymbol local => local.IsConst,
                IPropertySymbol property => property.SetMethod is null,
                _ => false,
            };

        private static bool CanOtherCodeSetLater(ISymbol target) =>
            target switch
            {
                IFieldSymbol field => !field.IsConst && !field.IsReadOnly && !IsEffectivelyPrivate(field),
                IPropertySymbol { SetMethod: { } setter } property => !IsEffectivelyPrivate(property) && !IsEffectivelyPrivate(setter),
                _ => false,
            };

        private static bool IsEffectivelyPrivate(ISymbol symbol)
        {
            for (ISymbol? current = symbol; current is not null and not INamespaceSymbol; current = current.ContainingType)
            {
                if (current.DeclaredAccessibility == Accessibility.Private)
                {
                    return true;
                }
            }

            return false;
        }

        // A read of the symbol that is neither the target of a plain assignment nor an identity use (== or !=, a constant pattern, a case label).
        private bool HasNonIdentityRead(ISymbol symbol)
        {
            SyntaxTree? lastTree = null;
            SemanticModel? model = null;
            foreach (var name in MatchingIdentifiers(symbol))
            {
                var tree = name.SyntaxTree;
                if (!ReferenceEquals(tree, lastTree))
                {
                    lastTree = tree;
                    model = _modelOf(tree);
                }

                if (model is null || !SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, symbol.OriginalDefinition))
                {
                    continue;
                }

                SyntaxNode node = name;
                if (node.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, node))
                {
                    node = access;
                }

                var isIdentity = node.Parent switch
                {
                    AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) => ReferenceEquals(assignment.Left, node),
                    BinaryExpressionSyntax binary => binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression),
                    ConstantPatternSyntax or CaseSwitchLabelSyntax => true,
                    SwitchStatementSyntax or SwitchExpressionSyntax => true,
                    _ => false,
                };
                if (!isIdentity)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsArithmetic(BinaryExpressionSyntax binary) =>
            binary.IsKind(SyntaxKind.AddExpression) || binary.IsKind(SyntaxKind.SubtractExpression) || binary.IsKind(SyntaxKind.MultiplyExpression)
            || binary.IsKind(SyntaxKind.DivideExpression) || binary.IsKind(SyntaxKind.ModuloExpression)
            || binary.IsKind(SyntaxKind.LeftShiftExpression) || binary.IsKind(SyntaxKind.RightShiftExpression);

        private BoundKind ClassifyArgument(ArgumentSyntax argument, SemanticModel model, HashSet<ISymbol> visiting, HashSet<ISymbol> explored, ref int cuts)
        {
            var passed = model.GetOperation(argument.Expression)?.Parent;
            while (passed is IConversionOperation or IParenthesizedOperation)
            {
                passed = passed.Parent;
            }

            if (passed is not IArgumentOperation { Parameter: { } parameter } || parameter.ContainingSymbol is not IMethodSymbol method)
            {
                return BoundKind.None;
            }

            if (method.DeclaringSyntaxReferences.IsEmpty)
            {
                if (IsApi(method, BoundingApis))
                {
                    if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentOutOfRangeException"))
                    {
                        return Bound("refusal");
                    }

                    return Bound(method.MethodKind == MethodKind.Constructor ? method.ContainingType.Name : method.Name);
                }

                // An opaque callee outside the analysed code that is not a documented .NET size, count or bound parameter: not a site (Overwatch 21 Dec).
                return BoundKind.None;
            }

            return Evaluate(parameter, visiting, explored, ref cuts);
        }
    }
}
