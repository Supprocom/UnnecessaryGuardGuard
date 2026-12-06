using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>One place that makes a value of a type: <c>new</c>, <c>with</c>, or a constructor call.</summary>
    internal sealed class CreationSite
    {
        public CreationSite(ITypeSymbol? type, IMethodSymbol? function, bool isConstructorCall, bool isLoader = false)
        {
            Type = type;
            Function = function;
            IsConstructorCall = isConstructorCall;
            IsLoader = isLoader;
        }

        /// <summary>The type made (for a constructor call, the type whose constructor runs); null for <c>new T()</c> and <c>Activator.CreateInstance</c>, which make a type nobody can name.</summary>
        public ITypeSymbol? Type { get; }

        /// <summary>True when a configuration loader call makes the type, and the types its properties reach.</summary>
        public bool IsLoader { get; }

        /// <summary>The method, lambda or local function that holds it; null for a field or property initializer.</summary>
        public IMethodSymbol? Function { get; }

        /// <summary>True for a call of a constructor, such as <c>: base(...)</c>, not an object creation.</summary>
        public bool IsConstructorCall { get; }
    }
}
