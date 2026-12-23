using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    // The forms that decide on null without an `if` that leaves: `??`, `??=`, `?.`, and the pattern `{ }` in `is`, `is not` and
    // switch arms. Each is judged by the facts an `is null` check would be judged by, after the removals the guards committed.
    internal sealed partial class ClassOneArea
    {
        // A form, the value it decides on, and the syntax before which nothing in the statement may change that value.
        private readonly record struct NullForm(IOperation Operation, IOperation Value, SyntaxNode Reached);

        private static void ReportNullForms(CompilationAnalysisContext context, UggCompilationState state)
        {
            var blocks = state.GetOrderedOperationBlockBatches()
                .SelectMany(static batch => batch.OperationBlocks.Select(block => (Block: block, Owner: batch.OwningSymbol as IMethodSymbol)))
                .Where(item => item.Owner is not null && state.IsAnalyzed(item.Block.Syntax.SyntaxTree))
                .OrderBy(static item => item.Block.Syntax.SyntaxTree.FilePath, System.StringComparer.Ordinal)
                .ThenBy(static item => item.Block.Syntax.SpanStart)
                .ThenBy(static item => item.Block.Syntax.Span.Length)
                .ToList();
            var found = new List<ClassOneFinding>?[blocks.Count];
            ForEachIndex(
                blocks.Count,
                index => blocks[index].Block.Syntax.SyntaxTree,
                state,
                index => found[index] = JudgeNullForms(blocks[index].Block, blocks[index].Owner!, state),
                context.CancellationToken);
            foreach (ClassOneFinding finding in found.SelectMany(static list => list ?? Enumerable.Empty<ClassOneFinding>()))
            {
                state.Sink.Report(CreateDiagnostic(finding, NullableEnding.Message(finding, state)), context.ReportDiagnostic);
            }
        }

        private static List<ClassOneFinding>? JudgeNullForms(IOperation block, IMethodSymbol owner, UggCompilationState state)
        {
            List<NullForm> forms = block.DescendantsAndSelf().Select(NullFormOf).Where(static form => form is not null).Select(static form => form!.Value).ToList();
            if (forms.Count == 0 || block.SemanticModel is not { } model)
            {
                return null;
            }

            // A pattern that is part of a guard's condition is judged with that guard.
            var parts = AllCandidatesOf(block, owner, state.FindAll(block, model, owner), out _).SelectMany(static guard => FireParts.Build(guard)).ToList();
            forms.RemoveAll(form => form.Operation is IIsPatternOperation && parts.Exists(part => part.Syntax.Span.Contains(form.Operation.Syntax.Span)));

            var findings = new List<ClassOneFinding>();
            foreach (IGrouping<IOperation, NullForm> group in forms.GroupBy(form => EnclosingFunction(form.Operation) ?? block))
            {
                MethodFacts? facts = CreateFacts(group.Key, owner, state, state.Facts, state.ProofMode, removedConditions: null, group.Select(static form => form.Value).ToList());
                if (facts is null)
                {
                    continue;
                }

                foreach (NullForm form in group)
                {
                    if (JudgeNullForm(facts, form) is { } finding)
                    {
                        findings.Add(finding);
                    }
                }
            }

            return findings;
        }

        private static ClassOneFinding? JudgeNullForm(MethodFacts facts, NullForm form)
        {
            if (ChangesBefore(form) || facts.FactsBefore(form.Value) is not { IsBottom: false } start
                || !facts.AssumeNull(start, form.Value, wantNull: true).IsBottom)
            {
                return null;
            }

            bool nullTest = form.Operation is ICoalesceOperation or ICoalesceAssignmentOperation or IConditionalAccessOperation;
            bool negated = form.Operation is IIsPatternOperation { Pattern: INegatedPatternOperation };
            string value = ProofText.Normalize(form.Value.Syntax);
            string text = value + (nullTest ? " is null" : negated ? " is not { }" : " is { }");
            var part = new FirePart(
                form.Operation.Syntax,
                text,
                form.Value,
                (context, state, truth) => context.AssumeNull(state, form.Value, wantNull: truth),
                deciding: (engine, state) => OperandProof.DecidingNull(engine, state, form.Value, wantNull: true));
            bool never = nullTest || negated;
            string reason = "'" + text + "' is " + (never ? "never" : "always") + " true here: "
                + ProofText.Describe(start, facts, new[] { part }, observed: never) + ".";

            // A switch arm is not deleted for being always taken; the message then stops at the proof.
            Removal removal = form.Operation is IPatternOperation ? Removal.None : Removal.Delete;
            return new ClassOneFinding(never ? DiagnosticIds.NeverFires : DiagnosticIds.AlwaysTrue, part, reason, removal);
        }

        private static NullForm? NullFormOf(IOperation operation)
        {
            (IOperation? value, SyntaxNode? reached) = operation switch
            {
                ICoalesceOperation coalesce when ValidityTests.StripConversions(coalesce.WhenNull) is not IThrowOperation => (coalesce.Value, coalesce.Value.Syntax),
                ICoalesceAssignmentOperation assignment => (assignment.Target, assignment.Target.Syntax),

                // `?.` on a nullable struct reads through `.Value`, so taking the '?' out is no edit that compiles.
                IConditionalAccessOperation access when !IsNullableStruct(access.Operation.Type) => (access.Operation, access.Operation.Syntax),
                IIsPatternOperation pattern when IsNotNullPattern(pattern.Pattern is INegatedPatternOperation negation ? negation.Pattern : pattern.Pattern) => (pattern.Value, pattern.Pattern.Syntax),
                IRecursivePatternOperation { Parent: ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation choice } } pattern when IsNotNullPattern(pattern) => (choice.Value, pattern.Syntax),
                IRecursivePatternOperation { Parent: IPatternCaseClauseOperation { Parent: ISwitchCaseOperation { Parent: ISwitchOperation choice } } } pattern when IsNotNullPattern(pattern) => (choice.Value, pattern.Syntax),
                _ => (null, null),
            };
            if (value is null || reached is null || value.ConstantValue.HasValue
                || value.Type is ITypeParameterSymbol { IsReferenceType: false }
                || value.DescendantsAndSelf().Any(static node => node is IConditionalAccessInstanceOperation)
                || IsInExpressionTree(operation))
            {
                return null;
            }

            return new NullForm(operation, value, reached);
        }

        private static bool IsNullableStruct(ITypeSymbol? type) =>
            type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };

        // `{ }`, with or without a name: no type, no member and no position is tested, so only null fails it.
        private static bool IsNotNullPattern(IPatternOperation pattern) =>
            pattern is IRecursivePatternOperation { PropertySubpatterns.IsEmpty: true, DeconstructionSubpatterns.IsEmpty: true }
            && pattern.Syntax is RecursivePatternSyntax { Type: null, PositionalPatternClause: null };

        // The facts are those at the start of the statement's block, so a write or a call earlier in the same statement hides
        // what the value is when the form reads it.
        private static bool ChangesBefore(NullForm form)
        {
            IOperation statement = form.Operation;
            while (statement.Parent is { } parent and not IBlockOperation)
            {
                statement = parent;
            }

            return statement.DescendantsAndSelf()
                .Where(node => node.Syntax.Span.End <= form.Reached.SpanStart)
                .Any(static node => node is IAssignmentOperation or IIncrementOrDecrementOperation or IAwaitOperation || FactCalls.IsKillingCall(node));
        }

        // What a query provider translates runs elsewhere, where a column can be null whatever its C# type says.
        private static bool IsInExpressionTree(IOperation operation)
        {
            for (IOperation? current = operation; current is not null; current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation { Parent: IConversionOperation { Type: INamedTypeSymbol type } }
                    && WellKnown.IsLibraryType(type.BaseType, "System.Linq.Expressions.LambdaExpression"))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
