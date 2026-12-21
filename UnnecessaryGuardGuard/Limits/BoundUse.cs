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
        // .NET APIs whose integer argument is a length, capacity, count or size, or a clamp or check against a bound, by full symbol.
        private static readonly HashSet<string> BoundingApis = new(StringComparer.Ordinal)
        {
            "System.Collections.Generic.List..ctor",
            "System.Collections.Generic.Dictionary..ctor",
            "System.Collections.Generic.HashSet..ctor",
            "System.Collections.Generic.Queue..ctor",
            "System.Collections.Generic.Stack..ctor",
            "System.Text.StringBuilder..ctor",
            "System.Buffers.ArrayPool.Rent",
            "System.Array.Resize",
            "System.Span.Slice",
            "System.ReadOnlySpan.Slice",
            "System.Memory.Slice",
            "System.ReadOnlyMemory.Slice",
            "System.Linq.Enumerable.Take",
            "System.Linq.Enumerable.Skip",
            "System.Linq.Enumerable.TakeLast",
            "System.Linq.Enumerable.SkipLast",
            "System.Linq.Enumerable.Range",
            "System.Linq.Enumerable.Repeat",
            "System.Math.Min",
            "System.Math.Max",
            "System.Math.Clamp",
            "System.ArgumentOutOfRangeException.ThrowIfLessThan",
            "System.ArgumentOutOfRangeException.ThrowIfLessThanOrEqual",
            "System.ArgumentOutOfRangeException.ThrowIfGreaterThan",
            "System.ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual",
            "System.Threading.Tasks.Task.Delay",
            "System.Threading.CancellationTokenSource.CancelAfter",
        };

        private readonly Compilation _compilation;
        private readonly Func<SyntaxTree, SemanticModel> _modelOf;
        private readonly System.Collections.Concurrent.ConcurrentDictionary<ISymbol, BoundKind> _memo = new(SymbolEqualityComparer.Default);

        public BoundUse(Compilation compilation, Func<SyntaxTree, SemanticModel> modelOf)
        {
            _compilation = compilation;
            _modelOf = modelOf;
        }

        /// <summary>What the uses of the constant do: bound or decide something, leave the analysed code unproven, or nothing.</summary>
        public BoundKind Of(IFieldSymbol constant)
        {
            var cuts = 0;
            return Evaluate(constant.OriginalDefinition, new HashSet<ISymbol>(SymbolEqualityComparer.Default), ref cuts);
        }

        // Every use is followed through the callee's body, memoised and cycle-safe (as H2 follows a callee to its end). A result reached
        // while a cycle was cut is not memoised unless it is a Bound, which no cut can change.
        private BoundKind Evaluate(ISymbol symbol, HashSet<ISymbol> visiting, ref int cuts)
        {
            symbol = symbol.OriginalDefinition;
            if (_memo.TryGetValue(symbol, out var known))
            {
                return known;
            }

            if (!visiting.Add(symbol))
            {
                cuts++;
                return BoundKind.None;
            }

            var cutsBefore = cuts;
            var result = BoundKind.None;
            foreach (var scope in ScopesOf(symbol))
            {
                SemanticModel? model = null;
                foreach (var name in scope.DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (!string.Equals(name.Identifier.ValueText, symbol.Name, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    model ??= _modelOf(scope.SyntaxTree);
                    if (!SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, symbol))
                    {
                        continue;
                    }

                    var kind = Classify(name, model, visiting, ref cuts);
                    if (kind > result)
                    {
                        result = kind;
                    }

                    if (result == BoundKind.Bound)
                    {
                        break;
                    }
                }

                if (result == BoundKind.Bound)
                {
                    break;
                }
            }

            visiting.Remove(symbol);
            if (result == BoundKind.Bound || cuts == cutsBefore)
            {
                _memo[symbol] = result;
            }

            return result;
        }

        // Where to look for the uses: a local or a parameter is used inside its member; a field or a constant anywhere in the compilation.
        private IEnumerable<SyntaxNode> ScopesOf(ISymbol symbol)
        {
            if (symbol is ILocalSymbol or IParameterSymbol)
            {
                foreach (var reference in symbol.DeclaringSyntaxReferences)
                {
                    var member = reference.GetSyntax().AncestorsAndSelf().OfType<MemberDeclarationSyntax>().FirstOrDefault();
                    if (member is not null)
                    {
                        yield return member;
                    }
                }

                yield break;
            }

            foreach (var tree in _compilation.SyntaxTrees)
            {
                yield return tree.GetRoot();
            }
        }

        private BoundKind Classify(ExpressionSyntax use, SemanticModel model, HashSet<ISymbol> visiting, ref int cuts, bool direct = true)
        {
            SyntaxNode node = use;
            while (true)
            {
                var parent = node.Parent;
                if (parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, node))
                {
                    node = access;
                }
                else if (parent is ParenthesizedExpressionSyntax or CheckedExpressionSyntax or CastExpressionSyntax or PrefixUnaryExpressionSyntax)
                {
                    node = parent;
                }
                else
                {
                    break;
                }
            }

            switch (node.Parent)
            {
                case BinaryExpressionSyntax binary:
                    if (binary.IsKind(SyntaxKind.LessThanExpression) || binary.IsKind(SyntaxKind.LessThanOrEqualExpression)
                        || binary.IsKind(SyntaxKind.GreaterThanExpression) || binary.IsKind(SyntaxKind.GreaterThanOrEqualExpression))
                    {
                        return BoundKind.Bound;
                    }

                    if (binary.IsKind(SyntaxKind.CoalesceExpression))
                    {
                        return ReferenceEquals(binary.Right, node) ? BoundKind.Bound : BoundKind.None;
                    }

                    return IsArithmetic(binary) ? Classify(binary, model, visiting, ref cuts, direct: false) : BoundKind.None;
                case ArrayRankSpecifierSyntax:
                    return BoundKind.Bound;
                case ArgumentSyntax { Parent: BracketedArgumentListSyntax }:
                    return BoundKind.Bound;
                case ArgumentSyntax argument:
                    return ClassifyArgument(argument, model, visiting, ref cuts);
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }:
                    return model.GetDeclaredSymbol(declarator) is { } declared ? FollowTarget(declared, visiting, ref cuts, direct) : BoundKind.None;
                case AssignmentExpressionSyntax assignment when ReferenceEquals(assignment.Right, node):
                    return model.GetSymbolInfo(assignment.Left).Symbol is { } target ? FollowTarget(target, visiting, ref cuts, direct) : BoundKind.None;
                case AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression):
                    return BoundKind.Bound;
                default:
                    return BoundKind.None;
            }
        }

        // Storing into a target sets its value, a default (Overwatch 20 Dec, L1a ruling 2). It is a tag store, and no site, only when every read of
        // the target is itself an identity use, checked the same way down the chain. Code outside the analysed code can read a non-private
        // target, so that store cannot be proven identity-only and stays a default.
        private BoundKind FollowTarget(ISymbol target, HashSet<ISymbol> visiting, ref int cuts, bool direct)
        {
            if (!direct)
            {
                // The result of arithmetic stored somewhere bounds what its own uses bound.
                return Evaluate(target, visiting, ref cuts);
            }

            if (target is IFieldSymbol { DeclaredAccessibility: not Accessibility.Private } or IPropertySymbol { DeclaredAccessibility: not Accessibility.Private })
            {
                return BoundKind.Bound;
            }

            var own = Evaluate(target, visiting, ref cuts);
            return own == BoundKind.Bound || HasNonIdentityRead(target) ? BoundKind.Bound : BoundKind.None;
        }

        // A read of the symbol that is neither the target of a plain assignment nor an identity use (== or !=, a constant pattern, a case label).
        private bool HasNonIdentityRead(ISymbol symbol)
        {
            foreach (var scope in ScopesOf(symbol))
            {
                SemanticModel? model = null;
                foreach (var name in scope.DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (!string.Equals(name.Identifier.ValueText, symbol.Name, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    model ??= _modelOf(scope.SyntaxTree);
                    if (!SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, symbol.OriginalDefinition))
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
            }

            return false;
        }

        private static bool IsArithmetic(BinaryExpressionSyntax binary) =>
            binary.IsKind(SyntaxKind.AddExpression) || binary.IsKind(SyntaxKind.SubtractExpression) || binary.IsKind(SyntaxKind.MultiplyExpression)
            || binary.IsKind(SyntaxKind.DivideExpression) || binary.IsKind(SyntaxKind.ModuloExpression)
            || binary.IsKind(SyntaxKind.LeftShiftExpression) || binary.IsKind(SyntaxKind.RightShiftExpression);

        private BoundKind ClassifyArgument(ArgumentSyntax argument, SemanticModel model, HashSet<ISymbol> visiting, ref int cuts)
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
                if (BoundingApis.Contains(LimitNames.QualifiedName(method.ContainingType) + "." + method.Name))
                {
                    return BoundKind.Bound;
                }

                // Interlocked and Volatile store a tag; they bound nothing.
                if (LimitNames.QualifiedName(method.ContainingType) is "System.Threading.Interlocked" or "System.Threading.Volatile")
                {
                    return BoundKind.None;
                }

                // An opaque callee outside the analysed code: unproven when it takes a number, nothing when it takes an object (a hash, a format).
                return Literals.IsQuantityType(parameter.Type) ? BoundKind.Unproven : BoundKind.None;
            }

            return Evaluate(parameter, visiting, ref cuts);
        }
    }
}
