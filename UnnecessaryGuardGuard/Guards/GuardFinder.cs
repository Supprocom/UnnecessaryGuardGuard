using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Finds the guards and drops in one member body and decides which guards need no override (spec 2.2, 2.3 and 5).
    /// Later areas call this entry point too.
    /// </summary>
    internal static class GuardFinder
    {
        /// <summary>
        /// Finds the guards and drops in <paramref name="body"/>, one operation block of <paramref name="containingSymbol"/>.
        /// </summary>
        /// <param name="body">The operation block.</param>
        /// <param name="model">The semantic model of the block's tree.</param>
        /// <param name="containingSymbol">The member that owns the block.</param>
        /// <param name="isPackable">True for a packable project (spec 2.5).</param>
        /// <param name="symbolFacts">
        /// The compilation's cross-method facts. With them a call of a user throw helper (a method of the compilation
        /// whose body is only tests that throw, spec 15) is a guard of kind refuse; without them only <c>ThrowIf*</c> on
        /// exception types and <c>[DoesNotReturnIf]</c> are.
        /// </param>
        public static (ImmutableArray<GuardSite> Guards, ImmutableArray<DropSite> Drops) Find(
            IOperation body,
            SemanticModel model,
            ISymbol containingSymbol,
            bool isPackable,
            ISymbolFacts? symbolFacts = null)
        {
            var found = FindAll(body, model, containingSymbol, isPackable, symbolFacts);
            return (found.Guards, found.Drops);
        }

        /// <summary>As <see cref="Find"/>, with the sites that are listed but are no guard (assertions, dispatching arms) too.</summary>
        public static GuardFindings FindAll(
            IOperation body,
            SemanticModel model,
            ISymbol containingSymbol,
            bool isPackable,
            ISymbolFacts? symbolFacts = null)
        {
            var insideBoundary = Boundaries.IsInsideBoundary(containingSymbol);
            var walker = new GuardWalker(model, containingSymbol, insideBoundary, symbolFacts);
            walker.Walk(body);
            var found = walker.Guards;
            var statements = TopLevelStatements(body);
            var guards = ImmutableArray.CreateBuilder<GuardSite>(found.Length);
            foreach (var site in found)
            {
                guards.Add(site.WithExemption(IsExempt(site, found, statements, isPackable)));
            }

            return new GuardFindings(guards.ToImmutable(), walker.Drops, walker.Listed, walker.NarrowingOnly);
        }

        private static bool IsExempt(GuardSite site, ImmutableArray<GuardSite> all, ImmutableArray<IOperation> statements, bool isPackable)
        {
            if (site.InsideBoundary && site.Kind is GuardKind.Refuse or GuardKind.Reject)
            {
                return true;
            }

            return isPackable
                && site.Kind == GuardKind.Refuse
                && IsExternallyVisible(site.ContainingSymbol)
                && IsArgumentFamily(site.ExceptionType)
                && IsAtStart(site, all, statements);
        }

        private static bool IsExternallyVisible(ISymbol member)
        {
            for (var current = member; current is not null; current = current.ContainingType)
            {
                if (current.DeclaredAccessibility is not (Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsArgumentFamily(ITypeSymbol? type)
        {
            for (var current = type; current is not null; current = current.BaseType)
            {
                var name = current.ToDisplayString();
                if (string.Equals(name, "System.ArgumentException", StringComparison.Ordinal)
                    || string.Equals(name, "System.ObjectDisposedException", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        private static ImmutableArray<IOperation> TopLevelStatements(IOperation body)
        {
            switch (body)
            {
                case IBlockOperation block:
                    return block.Operations;
                case IMethodBodyBaseOperation method:
                    return (method.BlockBody ?? method.ExpressionBody)?.Operations ?? ImmutableArray<IOperation>.Empty;
                default:
                    return ImmutableArray<IOperation>.Empty;
            }
        }

        private static bool IsAtStart(GuardSite site, ImmutableArray<GuardSite> all, ImmutableArray<IOperation> statements)
        {
            var decisive = statements.FirstOrDefault(statement => !IsRefusalStatement(statement, all) || statement.Syntax.Span.Contains(site.Node.Span));
            return decisive is not null && IsRefusalStatement(decisive, all);
        }

        private static bool IsAllowedRefusal(GuardSite site) =>
            site.Kind == GuardKind.Refuse && IsArgumentFamily(site.ExceptionType);

        private static bool IsRefusalStatement(IOperation statement, ImmutableArray<GuardSite> all)
        {
            if (statement is IThrowOperation thrown)
            {
                return IsArgumentFamily(GuardWalker.ThrownType(thrown));
            }

            var inside = all.Where(site => statement.Syntax.Span.Contains(site.Node.Span)).ToList();
            switch (statement)
            {
                case IConditionalOperation:
                    return inside.Any(site => site.Node == statement.Syntax && IsAllowedRefusal(site))
                        && inside.All(IsAllowedRefusal);
                case IExpressionStatementOperation:
                case IVariableDeclarationGroupOperation:
                case IReturnOperation:
                    return inside.Count > 0 && inside.All(IsAllowedRefusal);
                default:
                    return false;
            }
        }
    }
}
