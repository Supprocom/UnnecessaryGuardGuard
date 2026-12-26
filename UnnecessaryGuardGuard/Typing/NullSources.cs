using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>
    /// The calls that can give null for a text that holds the word null: <c>JsonSerializer.Deserialize</c>, and a method of this
    /// compilation that returns what such a call gave without testing it.
    /// </summary>
    internal sealed class NullSources
    {
        private readonly UggCompilationState _state;
        private readonly Wrappers _wrappers;
        private readonly ImmutableHashSet<ISymbol> _deserialize;
        private readonly ConcurrentDictionary<ISymbol, bool> _passes = new(SymbolEqualityComparer.Default);

        public NullSources(UggCompilationState state, Wrappers wrappers)
        {
            _state = state;
            _wrappers = wrappers;
            var serializer = state.Compilation.GetTypeByMetadataName("System.Text.Json.JsonSerializer");
            _deserialize = serializer is null
                ? ImmutableHashSet.Create<ISymbol>(SymbolEqualityComparer.Default)
                : serializer.GetMembers("Deserialize").Concat(serializer.GetMembers("DeserializeAsync")).ToImmutableHashSet(SymbolEqualityComparer.Default);
        }

        /// <summary>True for a call whose value can be that null.</summary>
        public bool IsSource(IOperation operation, Func<IOperation, ISymbol, bool> isTested) =>
            IsSource(operation, isTested, new HashSet<ISymbol>(SymbolEqualityComparer.Default));

        /// <summary>
        /// True when the value of <paramref name="source"/> is what its method returns, and every caller of that method is here:
        /// the test for null is asked of them.
        /// </summary>
        public bool IsJudgedAtTheCallers(IOperation source, ISymbol containing, Func<IOperation, ISymbol, bool> isTested) =>
            containing is IMethodSymbol method
            && Returned(method) is { } returned
            && Passes(method.OriginalDefinition, isTested, new HashSet<ISymbol>(SymbolEqualityComparer.Default))
            && Reaches(source, returned)
            && _wrappers.IsCalledHere(method);

        private bool IsSource(IOperation operation, Func<IOperation, ISymbol, bool> isTested, HashSet<ISymbol> visiting)
        {
            if (operation is not IInvocationOperation call)
            {
                return false;
            }

            var method = call.TargetMethod;
            if (_deserialize.Contains(method.OriginalDefinition))
            {
                return method.TypeArguments is [var target] && CanBeNull(target);
            }

            return CanBeNull(method.ReturnType) && Passes(method.OriginalDefinition, isTested, visiting);
        }

        private static bool CanBeNull(ITypeSymbol type) =>
            !type.IsValueType || type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T;

        // A recursive method is met again on the way down and passes nothing on by that way.
        private bool Passes(IMethodSymbol method, Func<IOperation, ISymbol, bool> isTested, HashSet<ISymbol> visiting)
        {
            if (_passes.TryGetValue(method, out var known))
            {
                return known;
            }

            var isFirst = visiting.Count == 0;
            if (!visiting.Add(method) || Returned(method) is not { } returned)
            {
                return false;
            }

            var value = Value(returned);
            var passes = IsSource(value, isTested, visiting)
                || (value is ILocalReferenceOperation local && SiteColumnRules.Nodes(Root(value)).Any(node =>
                    WrittenTo(node) is { } written
                    && SymbolEqualityComparer.Default.Equals(written.Local, local.Local)
                    && IsSource(written.Value, isTested, visiting)
                    && !isTested(written.Value, method)));
            // A no found on the way through a circle depends on where it was entered, so only the one asked for is kept.
            if (passes || isFirst)
            {
                _ = _passes.TryAdd(method, passes);
            }

            return passes;
        }

        // The source is the returned value, or what the returned local was given.
        private static bool Reaches(IOperation source, IOperation returned)
        {
            var value = Value(returned);
            if (value.Syntax == source.Syntax)
            {
                return true;
            }

            return value is ILocalReferenceOperation local && SiteColumnRules.Nodes(Root(source)).Any(node =>
                WrittenTo(node) is { } written
                && SymbolEqualityComparer.Default.Equals(written.Local, local.Local)
                && written.Value.Syntax == source.Syntax);
        }

        private static (ILocalSymbol Local, IOperation Value)? WrittenTo(IOperation node) =>
            node switch
            {
                IVariableDeclaratorOperation { Initializer.Value: var value } declarator => (declarator.Symbol, Value(value)),
                ISimpleAssignmentOperation { Target: ILocalReferenceOperation target } assignment => (target.Local, Value(assignment.Value)),
                _ => null,
            };

        private static IOperation Root(IOperation operation)
        {
            var root = operation;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return root;
        }

        private static IOperation Value(IOperation operation)
        {
            var current = operation;
            while (true)
            {
                switch (current)
                {
                    case IConversionOperation { IsImplicit: true } conversion:
                        current = conversion.Operand;
                        break;
                    case IParenthesizedOperation parenthesized:
                        current = parenthesized.Operand;
                        break;
                    case IAwaitOperation awaited:
                        current = awaited.Operation;
                        break;
                    default:
                        return current;
                }
            }
        }

        // What a method that nothing else can stand in for returns at its end.
        private IOperation? Returned(IMethodSymbol method)
        {
            if (method.DeclarationsIn(_state.Compilation).IsEmpty
                || method.ReturnsVoid || method.IsVirtual || method.IsAbstract || method.IsOverride
                || method.ContainingType.TypeKind == TypeKind.Interface
                || method.MethodKind is not (MethodKind.Ordinary or MethodKind.LocalFunction)
                || Boundaries.IsBoundary(method)
                || Wrappers.ImplementsAnInterface(method))
            {
                return null;
            }

            var expression = method.DeclarationsIn(_state.Compilation)[0].GetSyntax() switch
            {
                MethodDeclarationSyntax written => written.ExpressionBody?.Expression ?? Last(written.Body),
                LocalFunctionStatementSyntax local => local.ExpressionBody?.Expression ?? Last(local.Body),
                _ => null,
            };
            return expression is not null && _state.IsAnalyzed(expression.SyntaxTree)
                ? _state.GetSemanticModel(expression.SyntaxTree).GetOperation(expression)
                : null;
        }

        private static ExpressionSyntax? Last(BlockSyntax? body) =>
            body is { Statements: { Count: > 0 } statements } && statements[statements.Count - 1] is ReturnStatementSyntax last
                ? last.Expression
                : null;
    }
}
