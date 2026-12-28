using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    // The forms that decide on null without an `if` that leaves: `??`, `??=`, `?.`, `== null`, `!= null`, and the tests that only
    // null passes or only null fails (`null`, `{ }`, a type the value already has) in `is`, `is not` and switch arms. Each is
    // judged by the facts an `is null` check would be judged by, after the removals the guards committed.
    internal sealed partial class ClassOneArea
    {
        // A form, the value it decides on, and the syntax before which nothing in the statement may change that value.
        private readonly record struct NullForm(IOperation Operation, IOperation Value, SyntaxNode Reached);

        private sealed class FunctionWork
        {
            public FunctionWork(IOperation function) => Function = function;

            public IOperation Function { get; }

            public List<NullForm> Forms { get; } = new();

            public List<IBinaryOperation> Comparisons { get; } = new();

            public MethodFacts? Facts { get; set; }
        }

        // Reported guard spans per tree, sorted by start with prefix furthest end so both containment directions skip earlier guards.
        private sealed class ReportedSpanIndex
        {
            private readonly TextSpan[] _spans;
            private readonly int[] _starts;
            private readonly int[] _reach;

            private ReportedSpanIndex(TextSpan[] spans, int[] starts, int[] reach)
            {
                _spans = spans;
                _starts = starts;
                _reach = reach;
            }

            public static ReportedSpanIndex Create(List<TextSpan> spans)
            {
                TextSpan[] ordered = spans.ToArray();
                System.Array.Sort(ordered, static (a, b) => a.Start.CompareTo(b.Start));
                var starts = new int[ordered.Length];
                var reach = new int[ordered.Length];
                int furthest = ordered[0].End;
                for (int i = 0; i < ordered.Length; i++)
                {
                    starts[i] = ordered[i].Start;
                    if (ordered[i].End > furthest)
                    {
                        furthest = ordered[i].End;
                    }

                    reach[i] = furthest;
                }

                return new ReportedSpanIndex(ordered, starts, reach);
            }

            public bool ContainsOrIsContainedBy(TextSpan span)
            {
                int first = FindFirstAtOrAfter(span.Start);
                if (first > 0 && _reach[first - 1] >= span.End)
                {
                    return true;
                }

                for (int i = first; i < _spans.Length && _starts[i] <= span.End; i++)
                {
                    if (_spans[i].Contains(span) || span.Contains(_spans[i]))
                    {
                        return true;
                    }
                }

                return false;
            }

            private int FindFirstAtOrAfter(int start)
            {
                int found = System.Array.BinarySearch(_starts, start);
                if (found < 0)
                {
                    return ~found;
                }

                while (found > 0 && _starts[found - 1] == start)
                {
                    found--;
                }

                return found;
            }
        }

        private static void ReportNullForms(CompilationAnalysisContext context, UggCompilationState state, List<Location> reported)
        {
            var blocks = state.GetOrderedOperationBlockBatches()
                .SelectMany(static batch => batch.OwningSymbol is IMethodSymbol owner
                    ? batch.OperationBlocks.Select(block => (Block: block, Owner: owner))
                    : Enumerable.Empty<(IOperation Block, IMethodSymbol Owner)>())
                .Where(item => state.IsAnalyzed(item.Block.Syntax.SyntaxTree))
                .OrderBy(static item => item.Block.Syntax.SyntaxTree.FilePath, System.StringComparer.Ordinal)
                .ThenBy(static item => item.Block.Syntax.SpanStart)
                .ThenBy(static item => item.Block.Syntax.Span.Length)
                .ToList();
            Dictionary<SyntaxTree, ReportedSpanIndex>? reportedByTree = BuildReportedByTree(reported);
            var found = new List<ClassOneFinding>?[blocks.Count];
            ForEachIndex(
                blocks.Count,
                index => blocks[index].Block.Syntax.SyntaxTree,
                state,
                index => found[index] = JudgeNullForms(blocks[index].Block, blocks[index].Owner, state, reportedByTree),
                context.CancellationToken);
            foreach (ClassOneFinding finding in found.SelectMany(static list => list ?? Enumerable.Empty<ClassOneFinding>()))
            {
                var diagnostic = CreateDiagnostic(finding, NullableEnding.Message(finding, state));

                // A default that is proven never taken replaces nothing: the unnecessary check is the one finding at `??` and `??=`.
                if (finding.Part.Syntax.IsKind(SyntaxKind.CoalesceExpression) || finding.Part.Syntax.IsKind(SyntaxKind.CoalesceAssignmentExpression))
                {
                    state.SubsumeGuard(diagnostic.Location);
                }

                state.Sink.Report(diagnostic, context.ReportDiagnostic);
            }
        }

        private static List<ClassOneFinding>? JudgeNullForms(
            IOperation block,
            IMethodSymbol owner,
            UggCompilationState state,
            Dictionary<SyntaxTree, ReportedSpanIndex>? reportedByTree)
        {
            var forms = new List<NullForm>();
            foreach (IOperation operation in block.DescendantsAndSelf())
            {
                // A test that stands in a guard's condition, and that the guard's own finding is about, is not reported a second time.
                if (NullFormOf(operation) is { } form
                    && (ReadsTheOtherSide(form.Operation) || !SaidByAGuard(form.Operation.Syntax, reportedByTree)))
                {
                    forms.Add(form);
                }
            }

            List<IBinaryOperation> comparisons = NeverWrittenTests(block).Where(test => !SaidByAGuard(test.Syntax, reportedByTree)).ToList();
            if (forms.Count == 0 && comparisons.Count == 0)
            {
                return null;
            }

            // A flow graph is built from the whole body: a block that has a parent is only a part of it.
            IOperation top = block;
            while (top.Parent is { } parent)
            {
                top = parent;
            }

            (List<FunctionWork> orderedWork, List<FunctionWork> comparisonOrder) = GroupByFunction(forms, comparisons, top);
            var findings = new List<ClassOneFinding>();
            foreach (FunctionWork work in orderedWork)
            {
                work.Facts = CreateFacts(work.Function, owner, state, state.Facts, state.ProofMode, removedConditions: null, AskedOperationsOf(work));
                if (work.Facts is { } facts)
                {
                    foreach (NullForm form in work.Forms)
                    {
                        if (JudgeNullForm(facts, form) is { } finding)
                        {
                            findings.Add(finding);
                        }
                    }
                }
            }

            AddComparisonFindings(comparisonOrder, findings);
            return findings;
        }

        private static (List<FunctionWork> OrderedWork, List<FunctionWork> ComparisonOrder) GroupByFunction(
            List<NullForm> forms,
            List<IBinaryOperation> comparisons,
            IOperation top)
        {
            var byFunction = new Dictionary<IOperation, FunctionWork>();
            var orderedWork = new List<FunctionWork>();
            foreach (NullForm form in forms)
            {
                FunctionWork work = GetOrAddWork(byFunction, orderedWork, EnclosingFunction(form.Operation) ?? top);
                work.Forms.Add(form);
            }

            var comparisonOrder = new List<FunctionWork>();
            foreach (IBinaryOperation test in comparisons)
            {
                FunctionWork work = GetOrAddWork(byFunction, orderedWork, EnclosingFunction(test) ?? top);
                if (work.Comparisons.Count == 0)
                {
                    comparisonOrder.Add(work);
                }

                work.Comparisons.Add(test);
            }

            return (orderedWork, comparisonOrder);
        }

        private static FunctionWork GetOrAddWork(Dictionary<IOperation, FunctionWork> byFunction, List<FunctionWork> orderedWork, IOperation function)
        {
            if (!byFunction.TryGetValue(function, out FunctionWork? work))
            {
                work = new FunctionWork(function);
                byFunction[function] = work;
                orderedWork.Add(work);
            }

            return work;
        }

        private static List<IOperation> AskedOperationsOf(FunctionWork work)
        {
            var asked = new List<IOperation>(work.Forms.Count + work.Comparisons.Count);
            foreach (NullForm form in work.Forms)
            {
                asked.Add(form.Value);
            }

            foreach (IBinaryOperation test in work.Comparisons)
            {
                asked.Add(test);
            }

            return asked;
        }

        private static void AddComparisonFindings(List<FunctionWork> comparisonOrder, List<ClassOneFinding> findings)
        {
            foreach (FunctionWork work in comparisonOrder)
            {
                if (work.Facts is not { } facts)
                {
                    continue;
                }

                foreach (IBinaryOperation test in work.Comparisons)
                {
                    if (JudgeNeverWritten(facts, test) is { } finding)
                    {
                        findings.Add(finding);
                    }
                }
            }
        }

        private static Dictionary<SyntaxTree, ReportedSpanIndex>? BuildReportedByTree(List<Location> reported)
        {
            if (reported.Count == 0)
            {
                return null;
            }

            Dictionary<SyntaxTree, List<TextSpan>>? buckets = null;
            foreach (Location location in reported)
            {
                if (location.SourceTree is not { } tree)
                {
                    continue;
                }

                buckets ??= new Dictionary<SyntaxTree, List<TextSpan>>();
                if (!buckets.TryGetValue(tree, out List<TextSpan>? spans))
                {
                    spans = new List<TextSpan>();
                    buckets[tree] = spans;
                }

                spans.Add(location.SourceSpan);
            }

            if (buckets is null)
            {
                return null;
            }

            var index = new Dictionary<SyntaxTree, ReportedSpanIndex>(buckets.Count);
            foreach (KeyValuePair<SyntaxTree, List<TextSpan>> entry in buckets)
            {
                index[entry.Key] = ReportedSpanIndex.Create(entry.Value);
            }

            return index;
        }

        private static ClassOneFinding? JudgeNullForm(MethodFacts facts, NullForm form)
        {
            if (ChangesBefore(form) || facts.FactsBefore(form.Value) is not { IsBottom: false } start
                || !facts.AssumeNull(start, form.Value, wantNull: true).IsBottom)
            {
                return null;
            }

            bool otherSide = ReadsTheOtherSide(form.Operation);
            bool never = otherSide || PassesOnlyNull(form.Operation);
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

        // `== null`, `is null`, `is not { }` and `is not T`. `not null` turns the one test that null passes, as `{ }` is.
        private static bool PassesOnlyNull(IOperation test) => test switch
        {
            IBinaryOperation comparison => comparison.OperatorKind == BinaryOperatorKind.Equals,
            IIsTypeOperation type => type.IsNegated,
            IIsPatternOperation { Pattern: IConstantPatternOperation } => true,
            IIsPatternOperation { Pattern: INegatedPatternOperation negation } => negation.Pattern is not IConstantPatternOperation,
            _ => false,
        };

        // A test for null that decides whether an `if` leaves is a guard, and the guard rules say what it is.
        private static bool DecidesAnExit(IOperation test)
        {
            IOperation current = test;
            while (current.Parent is IConversionOperation or IParenthesizedOperation or IUnaryOperation { OperatorKind: UnaryOperatorKind.Not }
                or IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr })
            {
                current = current.Parent;
            }

            return current.Parent is IConditionalOperation { Syntax: IfStatementSyntax } conditional
                && ReferenceEquals(conditional.Condition, current)
                && (Leaves(conditional.WhenTrue) || Leaves(conditional.WhenFalse));
        }

        private static bool Leaves(IOperation? branch) =>
            ThrowExits.EndsInThrow(branch)
            || (branch is IBlockOperation { Operations.IsEmpty: false } block ? block.Operations[^1] : branch) is IReturnOperation or IBranchOperation;

        // `??`, `??=` and `?.` are edits of their own, whatever the guard around them says.
        private static bool ReadsTheOtherSide(IOperation form) =>
            form is ICoalesceOperation or ICoalesceAssignmentOperation or IConditionalAccessOperation;

        private static bool SaidByAGuard(SyntaxNode form, Dictionary<SyntaxTree, ReportedSpanIndex>? reportedByTree) =>
            reportedByTree is not null
            && reportedByTree.TryGetValue(form.SyntaxTree, out ReportedSpanIndex? index)
            && index.ContainsOrIsContainedBy(form.Span);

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

        // A test that only null passes or only null fails: `== null`, `!= null`, `is null`, `is { }`, `is T` where the value is a T already, and their negations.
        private static (IOperation? Value, SyntaxNode? Reached) NullTestOf(IOperation operation)
        {
            IOperation? value = operation switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals, OperatorMethod: null } comparison when IsNullConstant(comparison.RightOperand) => Unconverted(comparison.LeftOperand),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals, OperatorMethod: null } comparison when IsNullConstant(comparison.LeftOperand) => Unconverted(comparison.RightOperand),
                IIsTypeOperation test when OnlyNullFails(test.ValueOperand.Type, test.TypeOperand) => test.ValueOperand,
                IIsPatternOperation test when TestsForNull(test.Value.Type, test.Pattern) => test.Value,
                _ => null,
            };
            if (value is null || (PassesOnlyNull(operation) && DecidesAnExit(operation)))
            {
                return (null, null);
            }

            return value.Type is { IsReferenceType: true } || IsNullableStruct(value.Type) ? (value, value.Syntax) : (null, null);
        }

        // `null`, or a pattern that only null fails, with or without one `not` around it.
        private static bool TestsForNull(ITypeSymbol? value, IPatternOperation pattern) => pattern switch
        {
            IConstantPatternOperation constant => IsNullConstant(constant.Value),
            INegatedPatternOperation negation => negation.Pattern is not INegatedPatternOperation && TestsForNull(value, negation.Pattern),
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
