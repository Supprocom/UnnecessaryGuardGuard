using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>One place where a dial was hit: the dial, the setting that bounds it and its value in force, and the syntax it was hit at.</summary>
    internal sealed record DialHit(DialKind Kind, string LimitKey, int Limit, SyntaxTree Tree, TextSpan Span)
    {
        /// <summary>The name the listing and the summary print.</summary>
        public string DialName => Kind switch
        {
            DialKind.ClassOneSteps => "class-1 steps",
            DialKind.PathCap => "path cap",
            DialKind.CrossMethodBudget => "cross-method budget",
            DialKind.CrossMethodDepth => "cross-method depth",
            DialKind.RefinementDepth => "refinement depth",
            DialKind.NonConvergence => "non-convergence",
            DialKind.HelperBodyDepth => "helper body depth",
            _ => throw new InvalidOperationException("unknown dial"),
        };

        public Location Location => Location.Create(Tree, Span);

        public static DialHit Of(DialKind kind, SyntaxTree tree, TextSpan span, AnalysisLimits limits) => kind switch
        {
            DialKind.ClassOneSteps => new DialHit(kind, "ugg_limit_class_one_steps", limits.ClassOneSteps, tree, span),
            DialKind.PathCap => new DialHit(kind, "ugg_limit_path_cap", limits.PathCap, tree, span),
            DialKind.CrossMethodBudget => new DialHit(kind, "ugg_limit_cross_method_steps", limits.CrossMethodSteps, tree, span),
            DialKind.CrossMethodDepth => new DialHit(kind, "ugg_limit_cross_method_depth", limits.CrossMethodDepth, tree, span),
            DialKind.RefinementDepth => new DialHit(kind, "ugg_limit_refinement_depth", limits.RefinementDepth, tree, span),
            DialKind.NonConvergence => new DialHit(kind, "ugg_limit_steps_per_block", limits.StepsPerBlock, tree, span),
            DialKind.HelperBodyDepth => new DialHit(kind, "ugg_limit_helper_body_depth", limits.HelperBodyDepth, tree, span),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }
}
