using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The seam for facts that come from outside the method: what every caller passes to a parameter, what every
    /// constructor leaves in a readonly field, what a method returns, what a contract attribute promises
    /// (spec section 3, items 5 to 9).
    /// </summary>
    internal interface ISymbolFacts
    {
        /// <summary>Told of every reason a message builds, when a test reads the reasons of this analysis; null otherwise. It belongs to one compilation's analysis, never to the process.</summary>
        System.Action<ClassOne.ProofReason>? ProofObserver { get; }

        /// <summary>The fact known about a parameter, a readonly field or a method's return value.</summary>
        ValueFact FactOf(ISymbol symbol);

        /// <summary>The dials that cut the computation of <see cref="FactOf"/> for the symbol, if any.</summary>
        DialCuts CutsOfFact(ISymbol symbol);

        /// <summary>True when the method is a pure predicate (spec section 3, item 8).</summary>
        bool IsPure(IMethodSymbol method);

        /// <summary>The dials that cut the computation of <see cref="IsPure"/> for the method, if any.</summary>
        DialCuts CutsOfPure(IMethodSymbol method);

        /// <summary>What a contract attribute says about every element of an array, span or list (spec section 18).</summary>
        ValueFact ElementFactOf(ISymbol symbol);

        /// <summary>
        /// True when the field may be accessed by several threads while one of them writes it (a thread, a task, a callback or an entry
        /// point of a library the code starts or offers): a read of it is then never narrowed by an earlier read or check.
        /// </summary>
        bool IsShared(IFieldSymbol field);

        /// <summary>True when a non-finite value of the parameter always gives a non-finite result (spec section 18).</summary>
        bool PropagatesNonFinite(IParameterSymbol parameter);

        /// <summary>
        /// The summary of a method of this compilation that throws whenever a condition on its parameters holds, or null
        /// when the method is not such a helper (spec section 15).
        /// </summary>
        ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method);

        /// <summary>
        /// The expression a method of this compilation returns when its whole body is that one <c>return</c> (or an expression body), and no
        /// override can replace the method; null otherwise. Its operations belong to the method's own body, so a parameter of the method is read there.
        /// </summary>
        Microsoft.CodeAnalysis.IOperation? ForwardedReturnOf(IMethodSymbol method);

    }
}
