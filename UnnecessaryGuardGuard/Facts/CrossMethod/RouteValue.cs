using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>A value a route passes or writes, computed in the route's own method.</summary>
    internal sealed class RouteValue
    {
        public RouteValue(IOperation expression, IMethodSymbol? function, IOperation? root)
        {
            Expression = expression;
            Function = function;
            Root = root;
        }

        public IOperation Expression { get; }

        public IMethodSymbol? Function { get; }

        public IOperation? Root { get; }
    }
}
