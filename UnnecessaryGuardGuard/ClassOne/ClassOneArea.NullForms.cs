using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    // The forms that decide on null without an `if` that leaves: `??`, `??=`, `?.`, `!= null`, and the tests that only null fails
    // (`{ }`, `not null`, a type the value already has) in `is`, `is not` and switch arms. Each is judged by the facts an
    // `is null` check would be judged by, after the removals the guards committed.
    internal sealed partial class ClassOneArea
    {
        // A form, the value it decides on, and the syntax before which nothing in the statement may change that value.
        private readonly record struct NullForm(IOperation Operation, IOperation Value, SyntaxNode Reached);

        private static void ReportNullForms(CompilationAnalysisContext context, UggCompilationState state, List<Location> reported)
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
                index => found[index] = JudgeNullForms(blocks[index].Block, blocks[index].Owner!, state, reported),
                context.CancellationToken);
            foreach (ClassOneFinding finding in found.SelectMany(static list => list ?? Enumerable.Empty<ClassOneFinding>()))
            {
                state.Sink.Report(CreateDiagnostic(finding, NullableEnding.Message(finding, state)), context.ReportDiagnostic);
            }
        }

        private static List<ClassOneFinding>? JudgeNullForms(IOperation block, IMethodSymbol owner, UggCompilationState state, List<Location> reported)
        {
            List<NullForm> forms = block.DescendantsAndSelf().Select(NullFormOf).Where(static form => form is not null).Select(static form => form!.Value).ToList();

            // A test that stands in a guard's condition, and that the guard's own finding is about, is not reported a second time.
            forms.RemoveAll(form => !ReadsTheOtherSide(form.Operation) && SaidByAGuard(form.Operation.Syntax, reported));
            if (forms.Count == 0)
            {
                return null;
            }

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

            bool otherSide = ReadsTheOtherSide(form.Operation);
            // `not null` turns the one test that null passes: it is true of every other value, as `{ }` is.
            bool never = otherSide
                || form.Operation is IIsPatternOperation { Pattern: INegatedPatternOperation { Pattern: not IConstantPatternOperation } } or IIsTypeOperation { IsNegated: true };
            string text = form.Operation switch
            {
                _ when otherSide => ProofText.Normalize(form.Value.Syntax) + " is null",
                IPatternOperation => ProofText.Normalize(form.Value.Syntax) + " is { }",
                _ => ProofText.Normalize(form.Operation.Syntax),
            };
            var part = new FirePart(
                form.Operation.Syntax,
                text,
                form.Value,
                (context, state, truth) => context.AssumeNull(state, form.Value, wantNull: truth),
                deciding: (engine, state) => OperandProof.DecidingNull(engine, state, form.Value, wantNull: true));
            string reason = "'" + text + "' is " + (never ? "never" : "always") + " true here: "
                + ProofText.Describe(start, facts, new[] { part }, observed: never) + ".";

            // A switch arm is not deleted for being always taken; the message then stops at the proof.
            Removal removal = form.Operation is IPatternOperation ? Removal.None : Removal.Delete;
            return new ClassOneFinding(never ? DiagnosticIds.NeverFires : DiagnosticIds.AlwaysTrue, part, reason, removal);
        }

        // `??`, `??=` and `?.` are edits of their own, whatever the guard around them says.
        private static bool ReadsTheOtherSide(IOperation form) =>
            form is ICoalesceOperation or ICoalesceAssignmentOperation or IConditionalAccessOperation;

        private static bool SaidByAGuard(SyntaxNode form, List<Location> reported) =>
            reported.Exists(location => location.SourceTree == form.SyntaxTree
                && (location.SourceSpan.Contains(form.Span) || form.Span.Contains(location.SourceSpan)));

        private static NullForm? NullFormOf(IOperation operation)
        {
            (IOperation? value, SyntaxNode? reached) = operation switch
            {
                ICoalesceOperation coalesce when ValidityTests.StripConversions(coalesce.WhenNull) is not IThrowOperation => (coalesce.Value, coalesce.Value.Syntax),
                ICoalesceAssignmentOperation assignment => (assignment.Target, assignment.Target.Syntax),

                // `?.` on a nullable struct reads through `.Value`, so taking the '?' out is no edit that compiles.
                IConditionalAccessOperation access when !IsNullableStruct(access.Operation.Type) => (access.Operation, access.Operation.Syntax),
                IRecursivePatternOperation { Parent: ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation choice } } pattern when IsNotNullPattern(pattern) => (choice.Value, pattern.Syntax),
                IRecursivePatternOperation { Parent: IPatternCaseClauseOperation { Parent: ISwitchCaseOperation { Parent: ISwitchOperation choice } } } pattern when IsNotNullPattern(pattern) => (choice.Value, pattern.Syntax),
                _ => NullTestOf(operation),
            };
            if (value is null || reached is null || value.ConstantValue.HasValue
                || value.Type is ITypeParameterSymbol { IsReferenceType: false }
                || value.DescendantsAndSelf().Any(static node => node is IConditionalAccessInstanceOperation)
                || IsInExpressionTree(operation) || IsInAssertion(operation))
            {
                return null;
            }

            return new NullForm(operation, value, reached);
        }

        // A test that only null fails, or its negation: `!= null`, `is { }`, `is not null`, `is T` where the value is a T already.
        private static (IOperation? Value, SyntaxNode? Reached) NullTestOf(IOperation operation)
        {
            IOperation? value = operation switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals, OperatorMethod: null } comparison when IsNullConstant(comparison.RightOperand) => Unconverted(comparison.LeftOperand),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals, OperatorMethod: null } comparison when IsNullConstant(comparison.LeftOperand) => Unconverted(comparison.RightOperand),
                IIsTypeOperation test when OnlyNullFails(test.ValueOperand.Type, test.TypeOperand) => test.ValueOperand,
                IIsPatternOperation test when OnlyNullFails(test.Value.Type, test.Pattern is INegatedPatternOperation negation ? negation.Pattern : test.Pattern, negated: test.Pattern is INegatedPatternOperation) => test.Value,
                _ => null,
            };
            return value?.Type is { IsReferenceType: true } || IsNullableStruct(value?.Type) ? (value, value!.Syntax) : (null, null);
        }

        // `not null` is the one negation that only null fails; every other pattern is read through a `not` around it.
        private static bool OnlyNullFails(ITypeSymbol? value, IPatternOperation pattern, bool negated) => pattern switch
        {
            IConstantPatternOperation constant => negated && IsNullConstant(constant.Value),
            IDeclarationPatternOperation { MatchesNull: false, MatchedType: { } type } => OnlyNullFails(value, type),
            ITypePatternOperation test => OnlyNullFails(value, test.MatchedType),
            _ => IsNotNullPattern(pattern),
        };

        // True when every value of the type that is not null is a <paramref name="tested"/>.
        private static bool OnlyNullFails(ITypeSymbol? value, ITypeSymbol tested)
        {
            if (value is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
            {
                value = nullable.TypeArguments[0];
            }

            for (ITypeSymbol? type = value; type is not null; type = type.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(type, tested))
                {
                    return true;
                }
            }

            return value is not null && value.AllInterfaces.Contains(tested, SymbolEqualityComparer.Default);
        }

        private static bool IsNullConstant(IOperation operation) => Unconverted(operation).ConstantValue is { HasValue: true, Value: null };

        // The operand as written, without the conversions the language adds around it.
        private static IOperation Unconverted(IOperation operation)
        {
            while (operation is IConversionOperation { OperatorMethod: null } conversion)
            {
                operation = conversion.Operand;
            }

            return operation;
        }

        // An assertion states what is true; that it always holds is its purpose.
        private static bool IsInAssertion(IOperation operation)
        {
            for (IOperation? current = operation.Parent; current is not null; current = current.Parent)
            {
                if (current is IInvocationOperation { TargetMethod: { Name: nameof(System.Diagnostics.Debug.Assert) } method } call
                    && (WellKnown.IsSdkType(call, method.ContainingType, "System.Diagnostics.Debug")
                        || WellKnown.IsSdkType(call, method.ContainingType, "System.Diagnostics.Trace")))
                {
                    return true;
                }
            }

            return false;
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
