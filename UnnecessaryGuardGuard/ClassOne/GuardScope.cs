using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>One guard with its parts and the statement list it stands in, for the proof.</summary>
    internal sealed class GuardScope
    {
        /// <summary>Builds the scope of a guard.</summary>
        /// <param name="site">The guard.</param>
        /// <param name="parts">The parts of its fire condition.</param>
        /// <param name="statementGuards">The guards of the member body that are whole statements, by statement.</param>
        public GuardScope(GuardSite site, ImmutableArray<FirePart> parts, IReadOnlyDictionary<IOperation, GuardSite> statementGuards)
        {
            Site = site;
            Parts = parts;
            StatementGuards = statementGuards;
            Statement = StatementOf(site);
            List = Statement?.Parent as IBlockOperation;
            Index = List is null || Statement is null ? -1 : List.Operations.IndexOf(Statement);
        }

        /// <summary>The guard.</summary>
        public GuardSite Site { get; }

        /// <summary>The parts of the fire condition, in source order.</summary>
        public ImmutableArray<FirePart> Parts { get; }

        /// <summary>The guards of the member body that are whole statements, by statement.</summary>
        public IReadOnlyDictionary<IOperation, GuardSite> StatementGuards { get; }

        /// <summary>The statement that is the guard, or null for a guard inside a larger expression.</summary>
        public IOperation? Statement { get; }

        /// <summary>The statement list the guard stands in, or null.</summary>
        public IBlockOperation? List { get; }

        /// <summary>The position of the guard in <see cref="List"/>, or -1.</summary>
        public int Index { get; }

        /// <summary>The statement of a guard that is a whole statement: an <c>if</c>, or a helper call on its own.</summary>
        public static IOperation? StatementOf(GuardSite site)
        {
            switch (site.Operation)
            {
                case IConditionalOperation conditional when site.Node is IfStatementSyntax:
                    return conditional;
                case IInvocationOperation invocation:
                    return invocation.Parent as IExpressionStatementOperation;
                default:
                    return null;
            }
        }
    }
}
