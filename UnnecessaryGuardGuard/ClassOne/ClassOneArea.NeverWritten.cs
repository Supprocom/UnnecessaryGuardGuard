using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.ClassOne
{
    // A comparison of a local that nothing writes after its constant says the same thing every time. Where it decides an `if`
    // that leaves, the guard rules say so; here it decides a `?:` or an `if` that stays.
    internal sealed partial class ClassOneArea
    {
        private static IEnumerable<IBinaryOperation> NeverWrittenTests(IOperation block) =>
            block.DescendantsAndSelf().OfType<IBinaryOperation>().Where(static comparison =>
                comparison.OperatorMethod is null
                && comparison.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan
                    or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual
                && !comparison.ConstantValue.HasValue
                && (IsConstantOrNeverWritten(comparison.LeftOperand) && IsConstantOrNeverWritten(comparison.RightOperand))
                && IsInCondition(comparison)
                && !DecidesAnExit(comparison)
                && !IsInExpressionTree(comparison));

        private static bool IsConstantOrNeverWritten(IOperation operand)
        {
            if (operand.ConstantValue.HasValue)
            {
                return true;
            }

            return Unconverted(operand) is ILocalReferenceOperation { Local: { IsConst: false, RefKind: RefKind.None } local, SemanticModel: { } model }
                && local.DeclaringSyntaxReferences.Select(static reference => reference.GetSyntax()).OfType<VariableDeclaratorSyntax>()
                    .Any(declarator => declarator.Initializer is { } initializer
                        && model.GetConstantValue(initializer.Value).HasValue
                        && declarator.FirstAncestorOrSelf<MemberDeclarationSyntax>() is { } member
                        && !member.DescendantNodes().OfType<IdentifierNameSyntax>().Any(use =>
                            CompilationFacts.IsWriteOrAlias(use)
                            && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(use).Symbol, local)));
        }

        // The condition of an `if` or a `?:`, alone or joined with others.
        private static bool IsInCondition(IOperation test)
        {
            IOperation current = test;
            while (current.Parent is IParenthesizedOperation or IUnaryOperation { OperatorKind: UnaryOperatorKind.Not }
                or IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr })
            {
                current = current.Parent;
            }

            return current.Parent is IConditionalOperation conditional && ReferenceEquals(conditional.Condition, current);
        }

        private static ClassOneFinding? JudgeNeverWritten(MethodFacts facts, IBinaryOperation comparison)
        {
            if (facts.FactsBefore(comparison.LeftOperand) is not { IsBottom: false } start)
            {
                return null;
            }

            bool never = facts.Assume(start, comparison, truth: true).IsBottom;
            if (!never && !facts.Assume(start, comparison, truth: false).IsBottom)
            {
                return null;
            }

            string text = ProofText.Normalize(comparison.Syntax);
            var part = new FirePart(comparison.Syntax, text, comparison, (context, state, truth) => context.Assume(state, comparison, truth));
            string reason = "'" + text + "' is " + (never ? "never" : "always") + " true here: "
                + ProofText.Describe(start, facts, new[] { part }, observed: never) + ".";
            return new ClassOneFinding(never ? DiagnosticIds.NeverFires : DiagnosticIds.AlwaysTrue, part, reason, Removal.Delete);
        }
    }
}
