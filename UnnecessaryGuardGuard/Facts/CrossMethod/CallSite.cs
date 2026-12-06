using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>One call of a method or constructor in the compilation.</summary>
    internal sealed class CallSite
    {
        public CallSite(IOperation call, ImmutableArray<IArgumentOperation> arguments, IMethodSymbol? function, IOperation? functionRoot)
        {
            Call = call;
            Arguments = arguments;
            Function = function;
            FunctionRoot = functionRoot;
        }

        public IOperation Call { get; }

        public ImmutableArray<IArgumentOperation> Arguments { get; }

        /// <summary>The method, lambda or local function that holds the call; null for a field initializer and similar.</summary>
        public IMethodSymbol? Function { get; }

        /// <summary>The operation tree of <see cref="Function"/>.</summary>
        public IOperation? FunctionRoot { get; }
    }
}
