using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        /// <summary>
        /// Every call of the method in the compilation, or null when the method may also be called from code the compilation does
        /// not show (the rules of fact 5: public or protected in a packable project, overrides, interface members, methods used as
        /// delegates, the entry point).
        /// </summary>
        public IReadOnlyList<CallSite>? AnalyzedCallersOf(IMethodSymbol method)
        {
            lock (_gate)
            {
                return HasNoUnknownCallers(method.OriginalDefinition) ? Index.SitesOf(method) : null;
            }
        }
    }
}
