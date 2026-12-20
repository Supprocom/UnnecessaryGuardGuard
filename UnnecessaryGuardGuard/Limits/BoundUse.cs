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
        private readonly int _maxDepth;
        private readonly System.Collections.Concurrent.ConcurrentDictionary<IFieldSymbol, bool> _constants = new(SymbolEqualityComparer.Default);

        public BoundUse(Compilation compilation, Func<SyntaxTree, SemanticModel> modelOf, int maxDepth)
        {
            _compilation = compilation;
            _modelOf = modelOf;
            _maxDepth = maxDepth;
        }

        /// <summary>True when some use of the constant in the compilation bounds or decides something.</summary>
        public bool IsBound(IFieldSymbol constant) =>
            _constants.GetOrAdd(constant.OriginalDefinition, field => HasBoundUse(field, 0, new HashSet<ISymbol>(SymbolEqualityComparer.Default)));

        private bool HasBoundUse(ISymbol symbol, int depth, HashSet<ISymbol> visiting)
        {
            if (depth > _maxDepth || !visiting.Add(symbol))
            {
                return false;
            }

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
                    if (SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, symbol.OriginalDefinition) && IsBoundContext(name, model, depth, visiting))
                    {
                        return true;
                    }
                }
            }

            return false;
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

        private bool IsBoundContext(ExpressionSyntax use, SemanticModel model, int depth, HashSet<ISymbol> visiting)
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
                        return true;
                    }

                    if (binary.IsKind(SyntaxKind.CoalesceExpression))
                    {
                        return ReferenceEquals(binary.Right, node);
                    }

                    return IsArithmetic(binary) && IsBoundContext(binary, model, depth, visiting);
                case ArrayRankSpecifierSyntax:
                    return true;
                case ArgumentSyntax { Parent: BracketedArgumentListSyntax }:
                    return true;
                case ArgumentSyntax argument:
                    return ArgumentIsBound(argument, model, depth, visiting);
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }:
                    return model.GetDeclaredSymbol(declarator) is { } declared && FollowTarget(declared, depth, visiting);
                case AssignmentExpressionSyntax assignment when ReferenceEquals(assignment.Right, node):
                    return model.GetSymbolInfo(assignment.Left).Symbol is { } target && FollowTarget(target, depth, visiting);
                case AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression):
                    return true;
                default:
                    return false;
            }
        }

        // Storing into a target sets its value, a default. A target that code outside the analysed code can read is a default; a private one is as bounding as its own uses.
        private bool FollowTarget(ISymbol target, int depth, HashSet<ISymbol> visiting) =>
            target is IFieldSymbol { DeclaredAccessibility: not Accessibility.Private } or IPropertySymbol { DeclaredAccessibility: not Accessibility.Private }
            || HasBoundUse(target, depth + 1, visiting);

        private static bool IsArithmetic(BinaryExpressionSyntax binary) =>
            binary.IsKind(SyntaxKind.AddExpression) || binary.IsKind(SyntaxKind.SubtractExpression) || binary.IsKind(SyntaxKind.MultiplyExpression)
            || binary.IsKind(SyntaxKind.DivideExpression) || binary.IsKind(SyntaxKind.ModuloExpression)
            || binary.IsKind(SyntaxKind.LeftShiftExpression) || binary.IsKind(SyntaxKind.RightShiftExpression);

        private bool ArgumentIsBound(ArgumentSyntax argument, SemanticModel model, int depth, HashSet<ISymbol> visiting)
        {
            var passed = model.GetOperation(argument.Expression)?.Parent;
            while (passed is IConversionOperation or IParenthesizedOperation)
            {
                passed = passed.Parent;
            }

            if (passed is not IArgumentOperation { Parameter: { } parameter })
            {
                return false;
            }

            var method = parameter.ContainingSymbol as IMethodSymbol;
            if (method is null)
            {
                return false;
            }

            if (method.DeclaringSyntaxReferences.IsEmpty)
            {
                return BoundingApis.Contains(LimitNames.QualifiedName(method.ContainingType) + "." + method.Name);
            }

            return HasBoundUse(parameter.OriginalDefinition, depth + 1, visiting);
        }
    }
}
