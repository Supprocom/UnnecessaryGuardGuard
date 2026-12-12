using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    internal static class SwitchSpecs
    {
        /// <summary>The rewrite instruction for a guard; a clamp records where its input operand is.</summary>
        public static SwitchSpec For(ProofGuard guard, int number, SwitchMode mode) => For(guard.Site, number, mode);

        /// <summary>The rewrite instruction for a guard site.</summary>
        public static SwitchSpec For(GuardSite site, int number, SwitchMode mode)
        {
            var inputStart = -1;
            var inputEnd = -1;
            if (site.Kind == GuardKind.Clamp && ClampInput(site.Operation) is { } input)
            {
                inputStart = input.SpanStart;
                inputEnd = input.Span.End;
            }

            return new SwitchSpec(number, mode, site.Kind, site.FiresWhenConditionFalse, site.Node.SpanStart, site.Node.RawKind, inputStart, inputEnd);
        }

        /// <summary>The rewrite instruction for a drop: it keeps the dropped value when its switch is off.</summary>
        public static SwitchSpec For(DropSite drop, int number, SwitchMode mode)
        {
            var firesWhenFalse = drop.Operation is IConditionalOperation { WhenFalse: { } whenFalse } conditional
                && !Exits(conditional.WhenTrue)
                && Exits(whenFalse);
            return new SwitchSpec(number, mode, GuardKind.Skip, firesWhenFalse, drop.Node.SpanStart, drop.Node.RawKind);
        }

        private static bool Exits(IOperation branch) =>
            branch.DescendantsAndSelf().Any(operation => operation is IBranchOperation or IReturnOperation);

        /// <summary>
        /// The value a clamp passes through unchanged when it does not apply: the first argument of <c>Clamp</c>, the argument of
        /// <c>Min</c> or <c>Max</c> that is not a constant, or the arm of a conditional that is not a constant.
        /// </summary>
        private static SyntaxNode? ClampInput(IOperation operation)
        {
            switch (operation)
            {
                case IInvocationOperation invocation:
                    var arguments = invocation.Arguments;
                    if (arguments.IsEmpty)
                    {
                        return null;
                    }

                    if (string.Equals(invocation.TargetMethod.Name, "Clamp", System.StringComparison.Ordinal))
                    {
                        return arguments[0].Value.Syntax;
                    }

                    return arguments.FirstOrDefault(a => !a.Value.ConstantValue.HasValue)?.Value.Syntax;
                case IConditionalOperation conditional:
                    return (conditional.WhenTrue.ConstantValue.HasValue ? conditional.WhenFalse : conditional.WhenTrue)?.Syntax;
                default:
                    return null;
            }
        }
    }
}
