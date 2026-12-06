using System.Collections.Concurrent;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// What the limits area collects while the members are analyzed. Which properties are limit properties is only known when every
    /// member has been seen, so the decisions are made from this at the end of the compilation.
    /// </summary>
    internal sealed class LimitsStore
    {
        public ConcurrentBag<LoaderCall> Loaders { get; } = new();

        public ConcurrentBag<GenericCall> GenericCalls { get; } = new();

        /// <summary>Properties whose value reaches a bound position (candidates for limit properties).</summary>
        public ConcurrentBag<IPropertySymbol> ReachedProperties { get; } = new();

        public ConcurrentBag<LiteralBoundSite> LiteralBounds { get; } = new();

        public ConcurrentBag<ParameterDefaultSite> ParameterDefaults { get; } = new();

        public ConcurrentBag<LiteralWriteSite> LiteralWrites { get; } = new();

        public ConcurrentBag<LiteralDefaultSite> LiteralDefaults { get; } = new();

        public ConcurrentBag<NarrowingSite> Narrowings { get; } = new();

        public ConcurrentBag<RefusalSite> Refusals { get; } = new();

        /// <summary><c>static readonly</c> fields initialized from a literal.</summary>
        public ConcurrentDictionary<IFieldSymbol, byte> LiteralFields { get; } = new(SymbolEqualityComparer.Default);
    }
}
