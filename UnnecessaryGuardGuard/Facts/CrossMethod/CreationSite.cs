using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>One place that makes a value of a type: <c>new</c>, <c>with</c>, or a constructor call.</summary>
    internal sealed class CreationSite
    {
        public CreationSite(ITypeSymbol type, IMethodSymbol? function, bool isConstructorCall)
        {
            Type = type;
            Function = function;
            IsConstructorCall = isConstructorCall;
        }

        /// <summary>The type made (for a constructor call, the type whose constructor runs).</summary>
        public ITypeSymbol Type { get; }

        /// <summary>The method, lambda or local function that holds it; null for a field or property initializer.</summary>
        public IMethodSymbol? Function { get; }

        /// <summary>True for a call of a constructor, such as <c>: base(...)</c>, not an object creation.</summary>
        public bool IsConstructorCall { get; }
    }
}
