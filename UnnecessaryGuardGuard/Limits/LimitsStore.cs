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

        /// <summary>Values that reach a bound position: the properties or parameters they are read from (candidates for limit properties).</summary>
        public ConcurrentBag<Provenance> ReachedValues { get; } = new();

        /// <summary>Bound sites whose value comes from a property or parameter, checked for configured limits without a log or throw (UGG7006).</summary>
        public ConcurrentBag<(Location At, Provenance Value)> ConfiguredLimitCandidates { get; } = new();

        /// <summary>Bound positions held by a parameter, whose callers' arguments are looked at at the end of the compilation.</summary>
        public ConcurrentBag<ParameterBoundSite> ParameterBounds { get; } = new();

        /// <summary>Every write of a property in the compilation, to follow copies of limit properties.</summary>
        public ConcurrentBag<PropertyWriteSite> PropertyWrites { get; } = new();

        public ConcurrentBag<LiteralBoundSite> LiteralBounds { get; } = new();

        /// <summary>The expression of every value found in a bound position, whatever it turns out to be.</summary>
        public ConcurrentBag<SyntaxNode> BoundValues { get; } = new();

        /// <summary>The values that are no finding because .NET gives them their meaning: an Information each.</summary>
        public ConcurrentBag<IOperation> DotNetValues { get; } = new();

        /// <summary>The zeros that are no finding because indexes start there: an Information each.</summary>
        public ConcurrentBag<IOperation> IndexStarts { get; } = new();

        /// <summary>
        /// Writes of a field or property outside constructors and object initializers, with the truth value written; null when the
        /// write gives no constant one.
        /// </summary>
        public ConcurrentBag<(ISymbol Member, bool? Value)> LaterWrites { get; } = new();

        /// <summary>Zeros handed to a TimeSpan of the analysed code: a site only if <c>Target</c> reaches a time limit.</summary>
        public ConcurrentBag<(ISymbol Target, LiteralBoundSite? Zero, ParameterDefaultSite? Default)> OwnTimeZeros { get; } = new();

        /// <summary>Parameters compared with a literal or a constant: bounds (B6) once they are found on a cycle of <see cref="DepthEdges"/>.</summary>
        public ConcurrentBag<RecursionBoundSite> RecursionBounds { get; } = new();

        /// <summary>Calls that pass a parameter on as <c>p ± c</c>, to find the recursion (direct or through other methods).</summary>
        public ConcurrentBag<DepthEdge> DepthEdges { get; } = new();

        /// <summary>Fields and properties compared with a literal or a constant: bounds (B6) when a method under recursion steps them.</summary>
        public ConcurrentBag<MemberBoundSite> MemberBounds { get; } = new();

        /// <summary>Every <c>++</c>, <c>--</c>, <c>+= c</c> and <c>-= c</c> of a field or property, with the method that does it.</summary>
        public ConcurrentBag<MemberChange> MemberChanges { get; } = new();

        /// <summary>Every call from one method to another (a local function or lambda belongs to the method that holds it).</summary>
        public ConcurrentBag<CallEdge> CallEdges { get; } = new();

        public ConcurrentBag<ParameterDefaultSite> ParameterDefaults { get; } = new();

        public ConcurrentBag<LiteralWriteSite> LiteralWrites { get; } = new();

        public ConcurrentBag<LiteralDefaultSite> LiteralDefaults { get; } = new();

        public ConcurrentBag<NarrowingSite> Narrowings { get; } = new();

        /// <summary><c>static readonly</c> fields initialized from a literal, mapped to their formatted initializer value.</summary>
        public ConcurrentDictionary<IFieldSymbol, string> LiteralFields { get; } = new(SymbolEqualityComparer.Default);

        /// <summary>Constants declared in the compilation with a literal value, reported at their declaration unless every use is an identity use.</summary>
        public ConcurrentBag<DeclaredConstantSite> DeclaredConstants { get; } = new();

        /// <summary>Parameters whose meaning for a literal value is defined directly by an overridden or consumed .NET API.</summary>
        public ConcurrentBag<(IParameterSymbol Parameter, long Value)> DotNetDefinedParameters { get; } = new();

        /// <summary>Direct unwritten parameter-to-parameter forwarding edges inside the compilation.</summary>
        public ConcurrentBag<(IParameterSymbol From, IParameterSymbol To)> ParameterForwardings { get; } = new();

        /// <summary>Property initializers and static expression-bodied property forwardings evaluated once configuration types are resolved.</summary>
        public ConcurrentBag<(IPropertySymbol Property, Location At, string Text, IOperation Initializer, bool IsStaticForwarding)> PropertyInitializers { get; } = new();

        /// <summary>Constructor assignments from an unwritten quantity parameter to a readonly field or get-only property of the type.</summary>
        public ConcurrentBag<(ISymbol Member, IParameterSymbol Parameter)> CtorMemberAssignments { get; } = new();

        /// <summary>Fields and get-only properties compared in an ordering comparison.</summary>
        public ConcurrentBag<ISymbol> OrderingComparedMembers { get; } = new();

        /// <summary>Non-zero literal arms of switch expressions in quantity-returning methods.</summary>
        public ConcurrentBag<(IMethodSymbol Method, Location At, string Text, IOperation Origin)> MethodReturnLiterals { get; } = new();

        /// <summary>
        /// Numbers written in code that are kept in a field or a get-only property, returned, or handed on to a constructor's
        /// parameter: a site once some use of what keeps them is a bound.
        /// </summary>
        public ConcurrentBag<(ISymbol Holder, Location At, string Text, IOperation Origin)> KeptNumbers { get; } = new();

        /// <summary>Members that take a constructor's parameter as it is, beyond those of <see cref="CtorMemberAssignments"/>.</summary>
        public ConcurrentBag<(ISymbol Member, IParameterSymbol Parameter)> ParametersKeptIn { get; } = new();

        /// <summary>A constructor's parameter that a constructor initializer hands on to another constructor's parameter.</summary>
        public ConcurrentBag<(IParameterSymbol From, IParameterSymbol To)> ForwardedParameters { get; } = new();
    }
}
