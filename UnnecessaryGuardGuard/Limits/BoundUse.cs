using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Whether a named value is a bound in the code as written: some use of it is an ordering comparison, a size, count, capacity,
    /// index or step argument (an argument the callee uses so, followed through the callee's body), arithmetic whose result is one of
    /// those, a <c>??</c> or other default, or a clamp. A value used only as an operand of a formula, hashed, formatted, or tested
    /// for identity bounds nothing, and one without a use bounds nothing (Overwatch 20 Dec, L1a).
    /// </summary>
    internal sealed partial class BoundUse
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
            string methodName = method.Name;
            INamedTypeSymbol? owner = method.ContainingType;
            foreach (var (type, members) in apis)
            {
                if (Array.IndexOf(members, methodName) >= 0 && Facts.Engine.WellKnown.IsType(owner, _compilation, type))
                {
                    return true;
                }
            }

            return false;
        }

        // What has become of the value on its way to the use: the constant itself; a product or quotient of it with a value that
        // varies; or that product added to or taken from another value that varies, so that it is only a term of it (OSN-1).
        private enum Reach
        {
            Direct,
            Product,
            Term,
        }

        private sealed record Seen(HashSet<ISymbol> Visiting, HashSet<ISymbol> Explored)
        {
            public static Seen New() => new(new HashSet<ISymbol>(SymbolEqualityComparer.Default), new HashSet<ISymbol>(SymbolEqualityComparer.Default));
        }

        // Carried: the product has been kept in a variable, a parameter or a member, or returned. Visits holds one set for each Reach.
        // Flowed: the use looked at holds the constant after it was stored, passed or returned; it isn't the constant's own name.
        // Constructed: the value got here as a constructor's argument, so a member it lands in holds what the object was built from.
        private readonly record struct Walk(Reach Reach, bool Carried, Seen[] Visits, bool Flowed = false, bool Constructed = false);

        private readonly Compilation _compilation;
        private readonly Func<SyntaxTree, SemanticModel> _modelOf;
        private readonly Func<Location, bool>? _isClassOneLocation;
        // Answers no cycle cut short, which hold wherever the symbol is reached from.
        private readonly ConcurrentDictionary<(ISymbol Symbol, Reach Reach, bool Flowed, bool Constructed), BoundAnswer> _memo = new(new ReachedComparer());

        // Answers of a search that started at the symbol: a bounding answer past a cut depends on where the search started.
        private readonly ConcurrentDictionary<ISymbol, BoundAnswer> _asked = new(SymbolEqualityComparer.Default);

        private readonly ConcurrentDictionary<ISymbol, bool> _bound = new(SymbolEqualityComparer.Default);

        private Deconstructions? _deconstructions;

        // The word the finding names for this bound ("comparison", "size", "default", or the .NET API it bounds), as the approved UGG7001 text does.
        private static BoundAnswer Bound(string position) => new(BoundKind.Bound, position);

        /// <summary>The position word of the first bounding use in source order ("comparison", "size", "default", the API name).</summary>
        public string PositionOf(ISymbol constant) => Answer(constant).Position ?? "default";

        public BoundUse(Compilation compilation, Func<SyntaxTree, SemanticModel> modelOf, Func<Location, bool>? isClassOneLocation = null)
        {
            _compilation = compilation;
            _modelOf = modelOf;
            _isClassOneLocation = isClassOneLocation;
        }

        /// <summary>True when the symbol (a parameter, local or field) was reached by a constant's bounding use: the source of what it bounds is resolved.</summary>
        public bool IsBoundSymbol(ISymbol symbol) => _bound.ContainsKey(symbol.OriginalDefinition);

        /// <summary>Whether some use of the constant bounds or decides something.</summary>
        public BoundKind Of(ISymbol constant) => Answer(constant).Kind;

        /// <summary>Whether this one use of a value bounds or decides something.</summary>
        public bool Bounds(SimpleNameSyntax use, SemanticModel model)
        {
            var cuts = 0;
            var visits = new[] { Seen.New(), Seen.New(), Seen.New() };
            return Classify(use, model, new Walk(Reach.Direct, Carried: false, visits), ref cuts).Kind == BoundKind.Bound;
        }

        private BoundAnswer Answer(ISymbol constant)
        {
            var root = constant.OriginalDefinition;
            if (_asked.TryGetValue(root, out var cached))
            {
                return cached;
            }

            var cuts = 0;
            var visits = new[] { Seen.New(), Seen.New(), Seen.New() };
            var result = Evaluate(root, new Walk(Reach.Direct, Carried: false, visits), ref cuts);
            if (result.Kind != BoundKind.Bound && IsStartOfARange(root))
            {
                result = Bound("default");
            }

            return _asked.GetOrAdd(root, result);
        }

        // Every use is followed through the callee's body, memoised and cycle-safe (as H2 follows a callee to its end). Within one top-level
        // search, `explored` ensures each reachable symbol is expanded at most once (linear O(V + E) even across call cycles).
        private BoundAnswer Evaluate(ISymbol symbol, Walk walk, ref int cuts)
        {
            symbol = symbol.OriginalDefinition;
            walk = walk with { Carried = walk.Reach != Reach.Direct };
            var seen = walk.Visits[(int)walk.Reach];
            if (_memo.TryGetValue((symbol, walk.Reach, walk.Flowed, walk.Constructed), out var known))
            {
                return known;
            }

            if (!seen.Visiting.Add(symbol) || !seen.Explored.Add(symbol))
            {
                cuts++;
                return default;
            }

            var cutsBefore = cuts;
            // What is calculated from its own old value is no longer the number it started as.
            var result = _sizes is { } sizes && IsRemixed(symbol)
                ? sizes.Evaluate(symbol, Afresh(walk), ref cuts)
                : ClassifyUses(symbol, walk, ref cuts);
            seen.Visiting.Remove(symbol);
            if (result.Kind == BoundKind.Bound)
            {
                _bound[symbol] = true;
            }

            if (cuts == cutsBefore)
            {
                _memo[(symbol, walk.Reach, walk.Flowed, walk.Constructed)] = result;
            }

            return result;
        }

        private static IPropertySymbol? RecordPropertyOf(ISymbol symbol) =>
            symbol is IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType: { IsRecord: true } recordType } } recordParam
                ? recordType.GetMembers(recordParam.Name).OfType<IPropertySymbol>().FirstOrDefault()
                : null;

        private IEnumerable<SimpleNameSyntax> MatchingIdentifiers(ISymbol symbol)
        {
            ProgramIndex index = ProgramIndex.Of(_compilation);
            if (symbol is ILocalSymbol or IParameterSymbol)
            {
                foreach (var scope in LocalScopesOf(symbol))
                {
                    Microsoft.CodeAnalysis.Text.TextSpan scopeSpan = scope.Span;
                    foreach (var name in index.NamesInTree(scope.SyntaxTree, symbol.Name))
                    {
                        if (scopeSpan.Contains(name.Span))
                        {
                            yield return name;
                        }
                    }
                }

                yield break;
            }

            if (index.Names.TryGetValue(symbol.Name, out var candidates))
            {
                foreach (var name in candidates)
                {
                    yield return name;
                }
            }
        }

        // The names a symbol may be used by, in source order: the order that decides which use names the position.
        private IEnumerable<SimpleNameSyntax> InSourceOrder(ISymbol symbol) =>
            MatchingIdentifiers(symbol)
                .OrderBy(name => name.SyntaxTree.FilePath, StringComparer.Ordinal)
                .ThenBy(name => name.SpanStart);

        // A record's parameter is read as the property it sets, and its property also as what a deconstruction puts it in.
        private BoundAnswer BoundThroughARecord(ISymbol symbol, Walk walk, ref int cuts)
        {
            foreach (var holder in DeconstructedInto(symbol).OfType<ISymbol>())
            {
                var held = Evaluate(holder, walk, ref cuts);
                if (held.Kind == BoundKind.Bound)
                {
                    return held;
                }
            }

            return RecordPropertyOf(symbol) is { } recordProperty ? FollowTarget(recordProperty, walk, ref cuts, direct: true) : default;
        }

        private BoundAnswer ClassifyUses(ISymbol symbol, Walk walk, ref int cuts)
        {
            var result = BoundThroughARecord(symbol, walk, ref cuts);
            if (result.Kind == BoundKind.Bound)
            {
                return result;
            }

            BoundAnswer first = default;
            SyntaxTree? lastTree = null;
            SemanticModel? model = null;
            foreach (var name in InSourceOrder(symbol))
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

                var answer = Classify(name, model, walk, ref cuts);
                if (answer.Kind > result.Kind)
                {
                    result = answer;
                }

                if (answer.Kind == BoundKind.Bound && symbol is IFieldSymbol { IsConst: true } or ILocalSymbol { IsConst: true })
                {
                    // The role of a constant's declaration is the use that makes it a site: a use as a loop step (ruling-2026-12-21-class7step) wins
                    // over a bound that applies the same constant, so the scan goes on past the first bounding use to look for a step.
                    if (first.Kind == BoundKind.None)
                    {
                        first = answer;
                    }

                    if (IsLoopStep(name))
                    {
                        return Bound("loop step");
                    }

                    continue;
                }

                if (result.Kind == BoundKind.Bound)
                {
                    return result;
                }
            }

            return first.Kind == BoundKind.Bound ? first : result;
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
        private IEnumerable<SyntaxNode> LocalScopesOf(ISymbol symbol)
        {
            foreach (var reference in symbol.DeclarationsIn(_compilation))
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

        // Of a number that is followed for its size alone, only a use that allocates counts.
        private BoundAnswer Classify(ExpressionSyntax use, SemanticModel model, Walk walk, ref int cuts, bool direct = true)
        {
            var answer = ClassifyUse(use, model, walk, ref cuts, direct);
            return _counting == Counting.Sizes && !answer.Allocates ? default : answer;
        }

        private BoundAnswer ClassifyUse(ExpressionSyntax use, SemanticModel model, Walk walk, ref int cuts, bool direct)
        {
            SyntaxNode node = UnwrapUseExpression(use);

            switch (node.Parent)
            {
                case BinaryExpressionSyntax binary:
                    return ClassifyBinary(binary, node, model, walk, ref cuts, direct);
                case RelationalPatternSyntax pattern:
                    return Bound(ComparisonPosition(pattern));
                case ForStatementSyntax forStmt when ReferenceEquals(forStmt.Condition, node):
                    return Bound("loop");
                case ArrayRankSpecifierSyntax:
                case StackAllocArrayCreationExpressionSyntax:
                    return Bound("size") with { Allocates = true };
                case ArgumentSyntax { Parent: BracketedArgumentListSyntax }:
                    return AtIndex(node, model);
                case ArgumentSyntax { Parent: TupleExpressionSyntax tuple }:
                    return Classify(tuple, model, walk, ref cuts, direct);
                case ArgumentSyntax argument:
                    return ClassifyArgument(argument, model, walk, ref cuts);
                case ConditionalExpressionSyntax conditional when ReferenceEquals(conditional.WhenTrue, node) || ReferenceEquals(conditional.WhenFalse, node):
                    return Classify(conditional, model, walk, ref cuts, direct);
                case SwitchExpressionArmSyntax arm when ReferenceEquals(arm.Expression, node) && arm.Parent is SwitchExpressionSyntax switchExpr:
                    return Classify(switchExpr, model, walk, ref cuts, direct);
                case EqualsValueClauseSyntax { Parent: ParameterSyntax }:
                    return Bound("default");
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }:
                    return model.GetDeclaredSymbol(declarator) is { } declared ? FollowTarget(declared, walk, ref cuts, direct) : default;
                case EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax property }:
                    return model.GetDeclaredSymbol(property) is { } declaredProperty ? FollowTarget(declaredProperty, walk, ref cuts, direct) : default;
                case ArrowExpressionClauseSyntax { Parent: PropertyDeclarationSyntax arrowProperty }:
                    return model.GetDeclaredSymbol(arrowProperty) is { } bodyProperty ? FollowTarget(bodyProperty, walk, ref cuts, direct) : default;
                case ReturnStatementSyntax:
                case ArrowExpressionClauseSyntax { Parent: MethodDeclarationSyntax or LocalFunctionStatementSyntax }:
                    return model.GetEnclosingSymbol(node.SpanStart) is IMethodSymbol returningMethod ? Evaluate(returningMethod, walk with { Flowed = true }, ref cuts) : default;
                case AssignmentExpressionSyntax assignment when ReferenceEquals(assignment.Right, node):
                    return Assigned(assignment, node, model, walk, ref cuts, direct);
                default:
                    return default;
            }
        }

        private BoundAnswer Assigned(AssignmentExpressionSyntax assignment, SyntaxNode node, SemanticModel model, Walk walk, ref int cuts, bool direct)
        {
            if (_sizes is { } sizes && Calculates(assignment))
            {
                return sizes.Assigned(assignment, node, model, Afresh(walk), ref cuts, direct);
            }

            if (node is ExpressionSyntax stepExpr && IsLoopStep(stepExpr))
            {
                return Bound("loop step");
            }

            if (assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression))
            {
                return Bound("default");
            }

            var scaled = assignment.IsKind(SyntaxKind.MultiplyAssignmentExpression) || assignment.IsKind(SyntaxKind.DivideAssignmentExpression);
            var reached = scaled ? Multiplied(walk) : assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) ? walk : Termed(walk);
            return model.GetSymbolInfo(assignment.Left).Symbol is { } target ? FollowTarget(target, reached, ref cuts, direct) : default;
        }

        // Overwatch 21 Dec, rows 45 and 46: a store into a target that other code can set later (a non-readonly field, or a settable property
        // that isn't private) is a default, and a site under L1a ("a default"). A store into a readonly, get-only or const target is followed to
        // that target's uses, and they decide; if every use is outside the analysed code, it isn't a site.
        private BoundAnswer FollowTarget(ISymbol target, Walk walk, ref int cuts, bool direct)
        {
            walk = walk with { Flowed = true };

            if (CannotBeSetLater(target))
            {
                return Evaluate(target, walk, ref cuts);
            }

            if (CanOtherCodeSetLater(target))
            {
                // A kept term is part of a computed value, not the default of the member that holds it.
                if (walk is { Carried: true, Reach: Reach.Term })
                {
                    return Evaluate(target, walk, ref cuts);
                }

                // A member that is compared for equality with named constants holds a tag: a constant stored there is a default only
                // where one of the member's uses bounds.
                if (HoldsATag(target))
                {
                    return Evaluate(target, walk, ref cuts);
                }

                return walk.Constructed ? OfConstructedMember(target, walk, ref cuts) : Bound("default");
            }

            if (!direct || walk.Carried)
            {
                // The result of arithmetic stored in a local or a private member bounds what its own uses bound.
                return Evaluate(target, walk, ref cuts);
            }

            // A kept number is a limit only where a use of it is seen to bound.
            var own = Evaluate(target, walk, ref cuts);
            if (own.Kind == BoundKind.Bound || _counting != Counting.Every)
            {
                return own;
            }

            if (target is ILocalSymbol && !HasPlainReassignment(target))
            {
                return default;
            }

            return HasNonIdentityRead(target) ? Bound("default") : default;
        }

        // A value handed to a constructor for a member is a limit where a use of the member bounds or decides something: something is
        // compared with it, counted up to it or sized by it. It stays a default unless every read of the member is seen to calculate,
        // hash, compare or encode and nothing else, because where the value goes unseen (given to Console.WriteLine, say) UGG can't
        // say that none of those happens to it.
        private BoundAnswer OfConstructedMember(ISymbol member, Walk walk, ref int cuts)
        {
            if (ConfigurationTypes.IsMemberOf(member, ConfigurationTypes.Of(_compilation)))
            {
                return Bound("default");
            }

            var answer = Evaluate(member, walk, ref cuts);
            if (answer.Kind == BoundKind.Bound)
            {
                return answer;
            }

            return OnlyCalculates(member, new HashSet<ISymbol>(SymbolEqualityComparer.Default)) ? default : Bound("default");
        }

        // A member without a read in the analysed code shows nothing about what it is for.
        private bool OnlyCalculates(ISymbol symbol, HashSet<ISymbol> visited)
        {
            var definition = symbol.OriginalDefinition;
            if (!visited.Add(definition))
            {
                return true;
            }

            var reads = UsesOf(definition).Where(use => !IsWrittenOnly(use.Node)).ToList();
            return (reads.Count > 0 || definition is IParameterSymbol or ILocalSymbol)
                && reads.All(use => IsCalculationRead(use.Node, use.Model, definition, visited))
                && DeconstructedInto(definition).All(holder => IsHeldToCalculate(holder, visited));
        }

        // What a deconstruction of a positional record does with a member is a read of the member.
        private IEnumerable<ISymbol?> DeconstructedInto(ISymbol member) =>
            member is IPropertySymbol { ContainingType: { IsRecord: true } owner } property
                ? (_deconstructions ??= Deconstructions.Of(_compilation, _modelOf)).HoldersOf(owner, property)
                : Enumerable.Empty<ISymbol?>();

        private bool IsCalculationRead(SyntaxNode use, SemanticModel model, ISymbol symbol, HashSet<ISymbol> visited)
        {
            var node = Read(use);
            switch (node.Parent)
            {
                case BinaryExpressionSyntax binary when IsArithmetic(binary) || IsBitwise(binary):
                    return IsCalculationRead(binary, model, symbol, visited);
                case PrefixUnaryExpressionSyntax prefix:
                    return IsCalculationRead(prefix, model, symbol, visited);
                case ArgumentSyntax { Parent: TupleExpressionSyntax tuple }:
                    return IsTupleCalculated(tuple, model, symbol, visited);
                case ArgumentSyntax argument when !IsHarmlessRead(node, model, symbol):
                    return IsPassedToCalculation(argument, model, visited);
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }:
                    return IsHeldToCalculate(model.GetDeclaredSymbol(declarator), visited);
                case AssignmentExpressionSyntax assignment:
                    return IsHeldToCalculate(model.GetSymbolInfo(assignment.Left).Symbol, visited);
                case BaseExpressionColonSyntax:
                    return false;
                case IsPatternExpressionSyntax or SwitchExpressionSyntax or SwitchStatementSyntax:
                    return !TestsARange(node.Parent);
                default:
                    return IsHarmlessRead(node, model, symbol);
            }
        }

        private bool IsHeldToCalculate(ISymbol? holder, HashSet<ISymbol> visited) =>
            holder is not null && !holder.OriginalDefinition.DeclarationsIn(_compilation).IsEmpty && OnlyCalculates(holder, visited);

        // A tuple holds its elements unchanged, so what is done with the tuple decides: an element that is read, a local it is taken
        // apart into, and the same at every call where it is returned. Anything else hands the value on unseen.
        private bool IsTupleCalculated(SyntaxNode tuple, SemanticModel model, ISymbol symbol, HashSet<ISymbol> visited)
        {
            var node = Read(tuple);
            switch (node.Parent)
            {
                case ArgumentSyntax { Parent: TupleExpressionSyntax outer }:
                    return IsTupleCalculated(outer, model, symbol, visited);
                case MemberAccessExpressionSyntax access when ReferenceEquals(access.Expression, node):
                    return IsCalculationRead(access, model, symbol, visited);
                case BinaryExpressionSyntax binary when IsEquality(binary):
                    return true;
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }:
                    return model.GetDeclaredSymbol(declarator) is ILocalSymbol local && IsEveryTupleCalculated(local, symbol, visited);
                case AssignmentExpressionSyntax { Left: DeclarationExpressionSyntax { Designation: ParenthesizedVariableDesignationSyntax parts } }:
                    return parts.Variables.All(part => part is DiscardDesignationSyntax || (part is SingleVariableDesignationSyntax single && IsHeldToCalculate(model.GetDeclaredSymbol(single), visited)));
                case ReturnStatementSyntax:
                case ArrowExpressionClauseSyntax:
                    return model.GetEnclosingSymbol(node.SpanStart) is IMethodSymbol method && IsCalledOnlyByName(method)
                        && IsEveryTupleCalculated(method, symbol, visited);
                default:
                    return false;
            }
        }

        // Every local that holds the tuple, or every call that returns it.
        private bool IsEveryTupleCalculated(ISymbol carrier, ISymbol symbol, HashSet<ISymbol> visited) =>
            !visited.Add(carrier.OriginalDefinition)
            || UsesOf(carrier.OriginalDefinition).All(use => TupleAt(use.Node, carrier) is { } tuple && IsTupleCalculated(tuple, use.Model, symbol, visited));

        // A method named without being called goes where its calls aren't seen.
        private static SyntaxNode? TupleAt(SyntaxNode use, ISymbol carrier)
        {
            if (carrier is not IMethodSymbol)
            {
                return use;
            }

            return use.Parent is InvocationExpressionSyntax call && ReferenceEquals(call.Expression, use) ? call : null;
        }

        // No call reaches it through a base type, an interface or an extension's receiver.
        private static bool IsCalledOnlyByName(IMethodSymbol method) =>
            method is
            {
                MethodKind: MethodKind.Ordinary or MethodKind.LocalFunction,
                IsVirtual: false,
                IsOverride: false,
                IsAbstract: false,
                IsExtensionMethod: false,
            }
            && !method.ContainingType.AllInterfaces
                .SelectMany(contract => contract.GetMembers())
                .Any(member => SymbolEqualityComparer.Default.Equals(method.ContainingType.FindImplementationForInterfaceMember(member), method));

        // Given to a parameter of the analysed code, and for a positional record to the property that it sets; or written out as bytes.
        private bool IsPassedToCalculation(ArgumentSyntax argument, SemanticModel model, HashSet<ISymbol> visited) =>
            model.GetOperation(argument) is IArgumentOperation { Parameter: { } parameter }
            && (IsWrittenAsBytes(parameter)
                || (!parameter.ContainingSymbol.OriginalDefinition.DeclarationsIn(_compilation).IsEmpty
                    && OnlyCalculates(parameter, visited)
                    && (RecordPropertyOf(parameter.OriginalDefinition) is not { } property || OnlyCalculates(property, visited))));

        // The value that BinaryPrimitives puts into a span as its bytes: an encoding of the number, like a hash of it, where nothing
        // is compared with it, counted up to it or sized by it.
        private bool IsWrittenAsBytes(IParameterSymbol parameter) =>
            parameter.Ordinal > 0
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsType(parameter.ContainingSymbol.ContainingType, _compilation, "System.Buffers.Binary.BinaryPrimitives");

        private static bool IsBitwise(BinaryExpressionSyntax binary) =>
            binary.IsKind(SyntaxKind.ExclusiveOrExpression) || binary.IsKind(SyntaxKind.BitwiseAndExpression)
            || binary.IsKind(SyntaxKind.BitwiseOrExpression);

        // A constant that names something and is also computed with a value that varies (Family = Lifted, Index = Lifted + n) is
        // the start of a range and not only a name. A local it is stored into holds it too; a member holds other values as well. An
        // enum member stays a name.
        private bool IsStartOfARange(ISymbol constant)
        {
            if (constant is not (IFieldSymbol { IsConst: true, ContainingType.TypeKind: not TypeKind.Enum } or ILocalSymbol { IsConst: true }))
            {
                return false;
            }

            var named = false;
            var computed = false;
            var held = new HashSet<ISymbol>(SymbolEqualityComparer.Default) { constant };
            var next = new Queue<ISymbol>(held);
            while (next.Count > 0)
            {
                var symbol = next.Dequeue();
                foreach (var use in UsesOf(symbol))
                {
                    var node = Read(use.Node);
                    named |= ReferenceEquals(symbol, constant)
                        && (node.Parent is BinaryExpressionSyntax test && IsEquality(test)
                            || node.Parent is ConstantPatternSyntax or CaseSwitchLabelSyntax
                            || StoredInto(node, use.Model) is not null);
                    computed |= IsComputedWithAVaryingValue(node, use.Model);
                    if (StoredInto(node, use.Model) is ILocalSymbol holder && held.Add(holder))
                    {
                        next.Enqueue(holder);
                    }
                }
            }

            return named && computed;
        }

        // The variable or member the value is stored into unchanged.
        private static ISymbol? StoredInto(SyntaxNode node, SemanticModel model) => node.Parent switch
        {
            AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && ReferenceEquals(assignment.Right, node) =>
                model.GetSymbolInfo(assignment.Left).Symbol,
            EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator } => model.GetDeclaredSymbol(declarator),
            EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax property } => model.GetDeclaredSymbol(property),
            _ => null,
        };

        // An operand of +, -, * or << (or of their assignments) whose other side is not a constant; a constant added on the way
        // doesn't end the search.
        private static bool IsComputedWithAVaryingValue(SyntaxNode node, SemanticModel model)
        {
            while (node.Parent is BinaryExpressionSyntax binary
                && (binary.IsKind(SyntaxKind.AddExpression) || binary.IsKind(SyntaxKind.SubtractExpression)
                    || binary.IsKind(SyntaxKind.MultiplyExpression) || binary.IsKind(SyntaxKind.LeftShiftExpression)))
            {
                // A text put together with the name calculates nothing.
                if (IsNumber(binary, model) && !model.GetConstantValue(ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left).HasValue)
                {
                    return true;
                }

                node = Read(binary);
            }

            return node.Parent is AssignmentExpressionSyntax compound && ReferenceEquals(compound.Right, node) && IsNumber(compound, model)
                && (compound.IsKind(SyntaxKind.AddAssignmentExpression) || compound.IsKind(SyntaxKind.SubtractAssignmentExpression)
                    || compound.IsKind(SyntaxKind.MultiplyAssignmentExpression) || compound.IsKind(SyntaxKind.LeftShiftAssignmentExpression));
        }

        private static bool IsNumber(ExpressionSyntax expression, SemanticModel model) =>
            model.GetTypeInfo(expression).Type is { } type && Literals.IsQuantityType(type);

        private static bool IsEquality(BinaryExpressionSyntax binary) =>
            binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression);

        // The uses of the symbol, each as the whole expression that names it.
        private IEnumerable<(SyntaxNode Node, SemanticModel Model)> UsesOf(ISymbol symbol)
        {
            foreach (var name in MatchingIdentifiers(symbol))
            {
                var model = _modelOf(name.SyntaxTree);
                if (SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, symbol.OriginalDefinition))
                {
                    yield return (UnnecessaryGuardGuard.Facts.Engine.WriteTargets.Naming(name), model);
                }
            }
        }

        // The variable, parameter or member compared is changed by a computation somewhere: stepped, written from its own old value,
        // or passed on with a constant added or taken away.
        private bool IsCounted(SyntaxNode compared, SemanticModel model)
        {
            if (compared is not ExpressionSyntax expression || model.GetSymbolInfo(expression).Symbol is not { } held)
            {
                return false;
            }

            return UsesOf(held).Any(use => use.Node.Parent switch
            {
                PrefixUnaryExpressionSyntax step => step.IsKind(SyntaxKind.PreIncrementExpression) || step.IsKind(SyntaxKind.PreDecrementExpression),
                PostfixUnaryExpressionSyntax step => step.IsKind(SyntaxKind.PostIncrementExpression) || step.IsKind(SyntaxKind.PostDecrementExpression),
                AssignmentExpressionSyntax assignment when ReferenceEquals(assignment.Left, use.Node) =>
                    !assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && !assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression)
                    || assignment.Right.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(name =>
                        SymbolEqualityComparer.Default.Equals(use.Model.GetSymbolInfo(name).Symbol, held)),
                BinaryExpressionSyntax sum when sum.IsKind(SyntaxKind.AddExpression) || sum.IsKind(SyntaxKind.SubtractExpression) =>
                    use.Model.GetConstantValue(ReferenceEquals(sum.Left, use.Node) ? sum.Right : sum.Left).HasValue,
                _ => false,
            });
        }

        // A member that nothing outside the assembly sees, that is compared for equality with a named constant and of which every
        // read is known to be harmless. Its own uses then decide whether something bounds.
        private bool HoldsATag(ISymbol target)
        {
            if (IsSeenOutside(target))
            {
                return false;
            }

            var uses = UsesOf(target).ToList();
            return uses.Any(use => IsTestedForAName(use.Node, use.Model))
                && uses.All(use => IsWrittenOnly(use.Node) || IsHarmlessRead(use.Node, use.Model, target));
        }

        private static bool IsSeenOutside(ISymbol symbol)
        {
            for (ISymbol? current = symbol; current is not null and not INamespaceSymbol; current = current.ContainingType)
            {
                if (current.DeclaredAccessibility is Accessibility.Private or Accessibility.Internal or Accessibility.ProtectedAndInternal)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsNamedConstant(ExpressionSyntax expression, SemanticModel model) =>
            model.GetSymbolInfo(expression).Symbol is IFieldSymbol { IsConst: true } or ILocalSymbol { IsConst: true };

        private static SyntaxNode Read(SyntaxNode node)
        {
            while (node.Parent is ParenthesizedExpressionSyntax or CastExpressionSyntax or CheckedExpressionSyntax)
            {
                node = node.Parent;
            }

            return node;
        }

        private static bool IsTestedForAName(SyntaxNode use, SemanticModel model)
        {
            var node = Read(use);
            return node.Parent switch
            {
                BinaryExpressionSyntax binary when IsEquality(binary) => IsNamedConstant(ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left, model),
                IsPatternExpressionSyntax or SwitchExpressionSyntax or SwitchStatementSyntax => true,
                _ => false,
            };
        }

        private static bool IsWrittenOnly(SyntaxNode node) =>
            node.Parent is AssignmentExpressionSyntax assignment && assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && ReferenceEquals(assignment.Left, node);

        // The forms that neither bound nor hand the value on: == and !=, a pattern, a switch, the measured side against a constant,
        // a comparison of the member with itself, a text and .NET's own hash.
        private static bool IsHarmlessRead(SyntaxNode use, SemanticModel model, ISymbol target)
        {
            var node = Read(use);
            if (IsHashed(node, model))
            {
                return true;
            }

            return node.Parent switch
            {
                BinaryExpressionSyntax binary when IsEquality(binary) => true,
                BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.LessThanExpression) || binary.IsKind(SyntaxKind.LessThanOrEqualExpression)
                    || binary.IsKind(SyntaxKind.GreaterThanExpression) || binary.IsKind(SyntaxKind.GreaterThanOrEqualExpression) =>
                    IsMeasuredAgainst(ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left, model, target),
                IsPatternExpressionSyntax or SwitchExpressionSyntax or SwitchStatementSyntax => !TestsARange(node.Parent),
                BaseExpressionColonSyntax { Parent: SubpatternSyntax subpattern } => !TestsARange(subpattern.Pattern),
                BaseExpressionColonSyntax or InterpolationSyntax => true,
                // a.CompareTo(b) of the same member: as the receiver, and as the argument.
                MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax { ArgumentList.Arguments: var arguments } } access when ReferenceEquals(access.Expression, node) =>
                    arguments.Any(argument => Names(argument.Expression, model, target)),
                ArgumentSyntax { Parent.Parent: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: var receiver } } } =>
                    Names(receiver, model, target),
                _ => false,
            };
        }

        // `is > 5`, `{ Size: > 5 }`, `switch { > 5 => .. }`: the read is ordered against a number, which bounds.
        private static bool TestsARange(SyntaxNode test) => test.DescendantNodesAndSelf().OfType<RelationalPatternSyntax>().Any();

        // Given to HashCode.Combine or HashCode.Add, or asked for its own GetHashCode().
        private static bool IsHashed(SyntaxNode node, SemanticModel model) => node.Parent switch
        {
            ArgumentSyntax { Parent.Parent: InvocationExpressionSyntax call } =>
                model.GetSymbolInfo(call).Symbol is IMethodSymbol { Name: "Combine" or "Add", ContainingType: { } owner }
                && IdentityUse.IsMetadataType(owner, model.Compilation, "System.HashCode"),
            MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax call } access when ReferenceEquals(access.Expression, node) =>
                model.GetSymbolInfo(call).Symbol is IMethodSymbol { Name: nameof(GetHashCode), Parameters.IsEmpty: true } hash
                && !hash.IsDeclaredIn(model.Compilation),
            _ => false,
        };

        private static bool IsMeasuredAgainst(ExpressionSyntax other, SemanticModel model, ISymbol target) =>
            model.GetConstantValue(other).HasValue || Names(other, model, target);

        private static bool Names(ExpressionSyntax expression, SemanticModel model, ISymbol target) =>
            SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(expression).Symbol?.OriginalDefinition, target.OriginalDefinition);

        private bool HasPlainReassignment(ISymbol local) =>
            MatchingIdentifiers(local).Any(name =>
                name.Parent is AssignmentExpressionSyntax assign
                && assign.IsKind(SyntaxKind.SimpleAssignmentExpression)
                && ReferenceEquals(assign.Left, name)
                && SymbolEqualityComparer.Default.Equals(_modelOf(name.SyntaxTree).GetSymbolInfo(name).Symbol?.OriginalDefinition, local.OriginalDefinition));

        private BoundAnswer ClassifyBinary(BinaryExpressionSyntax binary, SyntaxNode node, SemanticModel model, Walk walk, ref int cuts, bool direct)
        {
            if (binary.IsKind(SyntaxKind.LessThanExpression) || binary.IsKind(SyntaxKind.LessThanOrEqualExpression)
                || binary.IsKind(SyntaxKind.GreaterThanExpression) || binary.IsKind(SyntaxKind.GreaterThanOrEqualExpression)
                || (!direct && IsEquality(binary))
                // A countdown that ends at a constant: the value that flowed in is what limits the counting.
                || (walk.Flowed && IsEquality(binary) && IsCounted(node, model)
                    && model.GetConstantValue(ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left).HasValue))
            {
                if (_counting != Counting.Every && !IsLimitingComparison(binary, node, model))
                {
                    return default;
                }

                var position = ComparisonPosition(binary);
                return IsBoundOfComparison(binary, node, model, walk, position) ? Bound(position) : default;
            }

            if (binary.IsKind(SyntaxKind.CoalesceExpression))
            {
                return ReferenceEquals(binary.Right, node)
                    && !(model.GetOperation(binary) is { } coalesceOp && LimitsCollector.IsCollectionAddElement(coalesceOp, model.Compilation))
                        ? Bound("default")
                        : default;
            }

            if (_counting == Counting.Every && binary.IsKind(SyntaxKind.LeftShiftExpression) && ReferenceEquals(binary.Right, node) && IsJoinedByBitwiseOr(binary))
            {
                return Bound("shift");
            }

            if (!IsArithmetic(binary))
            {
                return default;
            }

            var next = Through(walk, binary, node, model);
            return _sizes is { } sizes && !IsAddition(binary)
                ? sizes.Classify(binary, model, Afresh(next), ref cuts, direct: false)
                : Classify(binary, model, next, ref cuts, direct: false);
        }

        private static bool IsJoinedByBitwiseOr(SyntaxNode node)
        {
            var current = node;
            while (current.Parent is ParenthesizedExpressionSyntax or CastExpressionSyntax or CheckedExpressionSyntax)
            {
                current = current.Parent;
            }

            return current.Parent is BinaryExpressionSyntax orBinary && orBinary.IsKind(SyntaxKind.BitwiseOrExpression);
        }

        private static Walk Through(Walk walk, BinaryExpressionSyntax binary, SyntaxNode node, SemanticModel model)
        {
            if (IsCoefficient(binary, node, model))
            {
                return Multiplied(walk);
            }

            var other = ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left;
            var scales = binary.IsKind(SyntaxKind.MultiplyExpression) || binary.IsKind(SyntaxKind.DivideExpression);
            return scales || IsFixed(other, model) ? walk : Termed(walk);
        }

        private static Walk Multiplied(Walk walk) => walk.Reach == Reach.Direct ? walk with { Reach = Reach.Product } : walk;

        private static Walk Termed(Walk walk) => walk.Reach == Reach.Product ? walk with { Reach = Reach.Term } : walk;

        // Either side of a product, or the divisor of a quotient, next to a value that varies.
        private static bool IsCoefficient(BinaryExpressionSyntax binary, SyntaxNode node, SemanticModel model)
        {
            if (binary.IsKind(SyntaxKind.MultiplyExpression))
            {
                return !IsFixed(ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left, model);
            }

            return binary.IsKind(SyntaxKind.DivideExpression) && ReferenceEquals(binary.Right, node) && !IsFixed(binary.Left, model);
        }

        private static bool IsFixed(ExpressionSyntax operand, SemanticModel model) =>
            model.GetConstantValue(operand).HasValue
            || model.GetSymbolInfo(operand).Symbol is IFieldSymbol { IsStatic: true, IsReadOnly: true };

        // A product compared with a fixed number is the value and that number is its bound. Against something that varies the
        // product is a limit (value5 * 256), written there or kept first; a kept term of a further value is one only where the
        // comparison ends a loop or refuses.
        private bool IsBoundOfComparison(BinaryExpressionSyntax comparison, SyntaxNode node, SemanticModel model, Walk walk, string position)
        {
            var other = ReferenceEquals(comparison.Left, node) ? comparison.Right : comparison.Left;

            // A value the constant flowed into, not counted on the way, and tested against a constant is the measured side: the other
            // one bounds it.
            if (walk.Flowed && model.GetConstantValue(other).HasValue && !IsCounted(node, model)
                // Ordered against a bare number (its sign, say), the constant's own number decides; only a name can be the other side.
                && (IsEquality(comparison) || IsNamedConstant(other, model)))
            {
                return false;
            }

            if (walk.Reach == Reach.Direct)
            {
                return true;
            }

            return !IsFixed(other, model) && (StandsAsALimit(walk) || position is "loop" or "refusal");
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

        internal static bool CanOtherCodeSetLater(ISymbol target) =>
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

        // A read of the symbol that is neither the target of a plain assignment, a store into an unexposed readonly/get-only member with only identity reads, nor an identity use (== or !=, a constant pattern, a case label).
        private bool HasNonIdentityRead(ISymbol symbol) => HasNonIdentityRead(symbol, visited: null);

        private bool HasNonIdentityRead(ISymbol symbol, HashSet<ISymbol>? visited)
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
                    AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) =>
                        IsIdentityStore(assignment, node, model, symbol, ref visited),
                    BinaryExpressionSyntax binary => binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression),
                    ConstantPatternSyntax or CaseSwitchLabelSyntax => true,
                    SwitchStatementSyntax or SwitchExpressionSyntax or IsPatternExpressionSyntax => true,
                    _ => false,
                };
                if (!isIdentity)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsIdentityStore(
            AssignmentExpressionSyntax assignment,
            SyntaxNode node,
            SemanticModel model,
            ISymbol current,
            ref HashSet<ISymbol>? visited)
        {
            if (ReferenceEquals(assignment.Left, node))
            {
                return true;
            }

            if (ReferenceEquals(assignment.Right, node)
                && model.GetSymbolInfo(assignment.Left).Symbol?.OriginalDefinition is { } target
                && target is IFieldSymbol or IPropertySymbol
                && CannotBeSetLater(target)
                && !IsSeenOutside(target))
            {
                visited ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default) { current.OriginalDefinition };
                return !visited.Add(target) || !HasNonIdentityRead(target, visited);
            }

            return false;
        }

        private static bool IsArithmetic(BinaryExpressionSyntax binary) =>
            binary.IsKind(SyntaxKind.AddExpression) || binary.IsKind(SyntaxKind.SubtractExpression) || binary.IsKind(SyntaxKind.MultiplyExpression)
            || binary.IsKind(SyntaxKind.DivideExpression) || binary.IsKind(SyntaxKind.ModuloExpression)
            || binary.IsKind(SyntaxKind.LeftShiftExpression) || binary.IsKind(SyntaxKind.RightShiftExpression);

        private BoundAnswer ClassifyArgument(ArgumentSyntax argument, SemanticModel model, Walk walk, ref int cuts)
        {
            var passed = model.GetOperation(argument.Expression)?.Parent;
            while (passed is IConversionOperation or IParenthesizedOperation)
            {
                passed = passed.Parent;
            }

            if (passed is not IArgumentOperation { Parameter: { } parameter } || parameter.ContainingSymbol is not IMethodSymbol method
                || (passed.Parent is IInvocationOperation taking && TakenCounts.LosesNothing(taking)))
            {
                return default;
            }

            if (method.DeclarationsIn(_compilation).IsEmpty)
            {
                if (IsApi(method, BoundingApis) && !IsValueOfClamp(method, parameter, walk))
                {
                    if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentOutOfRangeException"))
                    {
                        return Bound("refusal");
                    }

                    var allocates = method.MethodKind == MethodKind.Constructor || IsApi(method, AllocatingApis);
                    return Bound(method.MethodKind == MethodKind.Constructor ? method.ContainingType.Name : method.Name) with { Allocates = allocates };
                }

                // An opaque callee outside the analysed code that is not a documented .NET size, count or bound parameter: not a site (Overwatch 21 Dec).
                return default;
            }

            var constructed = walk.Constructed || method.MethodKind == MethodKind.Constructor;
            return Evaluate(parameter, walk with { Flowed = true, Constructed = constructed }, ref cuts);
        }

        // A product given to Math.Min, Math.Max or the value of Math.Clamp is what gets bounded. Only as the minimum or maximum
        // of Math.Clamp is it a limit.
        private static bool IsValueOfClamp(IMethodSymbol method, IParameterSymbol parameter, Walk walk) =>
            walk.Reach != Reach.Direct
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(method.ContainingType, "System.Math")
            && !(StandsAsALimit(walk) && method.Name is "Clamp" && parameter.Ordinal > 0);

        // Written where it is used, or still the product itself where it was kept.
        private static bool StandsAsALimit(Walk walk) => !walk.Carried || walk.Reach == Reach.Product;

        private sealed class ReachedComparer : IEqualityComparer<(ISymbol Symbol, Reach Reach, bool Flowed, bool Constructed)>
        {
            public bool Equals((ISymbol Symbol, Reach Reach, bool Flowed, bool Constructed) x, (ISymbol Symbol, Reach Reach, bool Flowed, bool Constructed) y) =>
                x.Reach == y.Reach && x.Flowed == y.Flowed && x.Constructed == y.Constructed && SymbolEqualityComparer.Default.Equals(x.Symbol, y.Symbol);

            // The same symbol under another Reach is told apart by Equals.
            public int GetHashCode((ISymbol Symbol, Reach Reach, bool Flowed, bool Constructed) key) => SymbolEqualityComparer.Default.GetHashCode(key.Symbol);
        }
    }
}
