using System;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Tests.Cost
{
    /// <summary>An area made of one registration delegate, to time a single rule class of a production area.</summary>
    internal sealed class DelegateArea : UggArea
    {
        private readonly Action<CompilationStartAnalysisContext, UggCompilationState> _register;

        public DelegateArea(Action<CompilationStartAnalysisContext, UggCompilationState> register) => _register = register;

        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) => _register(context, state);
    }
}
