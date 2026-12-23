using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    internal sealed partial class ClassOneArea
    {
        // True when the facts of the value's own method say it is not null, whatever a test that repeats them made the compiler think.
        internal static bool IsProvenNotNull(IOperation value, ISymbol owner, UggCompilationState state)
        {
            IOperation root = value;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            using var limitScope = AnalysisLimits.Enter(state.LimitsFor(value.Syntax.SyntaxTree));
            using var dials = state.Dials.Enter();
            IOperation function = EnclosingFunction(value) ?? root;
            return !ChangesBefore(new NullForm(value, value, value.Syntax))
                && FunctionSymbolOf(function, owner) is { } symbol
                && MethodFacts.Create(symbol, function, state.Build.IsPackable) is { Converged: true } facts
                && facts.FactsBefore(value) is { IsBottom: false } start
                && facts.AssumeNull(start, value, wantNull: true).IsBottom;
        }
    }
}
