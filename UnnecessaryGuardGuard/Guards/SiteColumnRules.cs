using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Reads the trace and value columns of a site off its diverting branch (spec 2.2).</summary>
    internal static class SiteColumnRules
    {
        /// <summary>The columns of a site whose diverting branch is <paramref name="branch"/> and whose substitute value is <paramref name="value"/>.</summary>
        public static SiteColumns Of(Compilation compilation, string failing, GuardKind kind, ImmutableArray<IOperation> branch, ITypeSymbol? returnType, IOperation? value)
        {
            var (trace, unproven) = EvaluateTrace(compilation, kind, branch, returnType, branchIsValue: false, value);
            return new SiteColumns(failing, trace, ValueOf(kind, value), UnprovenMaybe: unproven is not null, TraceUnproven: unproven, Phrase: kind is GuardKind.Replace or GuardKind.Reject ? ReplacementPhrase(value) : null, Chain: ChainFor(compilation, trace, kind, branch, returnType, branchIsValue: false));
        }

        private static string ChainFor(Compilation compilation, string trace, GuardKind kind, ImmutableArray<IOperation> branch, ITypeSymbol? returnType, bool branchIsValue) =>
            string.Equals(trace, "logs", StringComparison.Ordinal) ? ChainOf(compilation, kind, branch, returnType, branchIsValue) : string.Empty;

        /// <summary>The columns of an expression arm whose value is <paramref name="value"/>.</summary>
        public static SiteColumns OfExpression(Compilation compilation, string failing, GuardKind kind, IOperation value, ITypeSymbol? returnType)
        {
            var (trace, unproven) = EvaluateTrace(compilation, kind, Branch(value), returnType, branchIsValue: true, value);
            return new SiteColumns(failing, trace, ValueOf(kind, value), UnprovenMaybe: unproven is not null, TraceUnproven: unproven, Phrase: kind is GuardKind.Replace or GuardKind.Reject ? ReplacementPhrase(value) : null, Chain: ChainFor(compilation, trace, kind, Branch(value), returnType, branchIsValue: true));
        }

        /// <summary>The columns of a null-coalescing expression whose fallback is <paramref name="whenNull"/>.</summary>
        public static SiteColumns OfCoalesce(Compilation compilation, ICoalesceOperation coalesce, IOperation whenNull, ITypeSymbol? returnType) =>
            OfNullableFallback(compilation, coalesce, coalesce.Value, whenNull, ConstantFold.Folded.OfConstant(coalesce.WhenNull.Type, coalesce.WhenNull.ConstantValue), returnType);

        /// <summary>
        /// The columns of a fallback for a missing value: <c>x ?? d</c> (<paramref name="node"/> is the coalesce, <paramref name="value"/> is x), or
        /// <c>x.GetValueOrDefault()</c> (<paramref name="node"/> is the call and <paramref name="whenNull"/> too: it is <c>x ?? 0</c>).
        /// </summary>
        public static SiteColumns OfNullableFallback(Compilation compilation, IOperation node, IOperation value, IOperation whenNull, ConstantFold.Folded fallback, ITypeSymbol? returnType)
        {
            if (IsInsideLoudStatement(compilation, node, fallback))
            {
                return new SiteColumns("known", "throws", ClassifyCoalesceValue(compilation, whenNull, depth: 0), Phrase: ReplacementPhrase(whenNull));
            }

            // The default is recorded where it is taken: every path on which the variable may be null logs, or throws, before the value is used.
            if (RecordedNullPath.Holds(compilation, node, value))
            {
                return new SiteColumns("known", "logs", ClassifyCoalesceValue(compilation, whenNull, depth: 0), Phrase: ReplacementPhrase(whenNull));
            }

            var (trace, unproven) = EvaluateTrace(compilation, GuardKind.Replace, Branch(whenNull), returnType, branchIsValue: true, whenNull);
            string? via = null;
            if (!TraceRule.IsTrace(trace))
            {
                // The value is on record when it reaches a print, a log, a throw or a reported diagnostic on every path it takes; when the
                // left operand is also passed on, the same holds for each passing on. A path UGG can't follow leaves an Info.
                var flow = RecordedFlow.Of(compilation, node, value, fallback);
                var passedOn = flow.End == FlowEnd.Loud ? null : RecordedFlow.PassedOn(compilation, node, value, fallback);
                var loudVia = flow.End == FlowEnd.Loud ? flow.Via : passedOn is { End: FlowEnd.Loud } loudPassOn ? "passed on, " + loudPassOn.Via : null;
                if (loudVia is not null)
                {
                    trace = "reason";
                    unproven = null;
                    via = "flow=traced: " + loudVia;
                }
                else if (passedOn is { End: FlowEnd.Unfollowable, ThroughCall: true } || (passedOn?.End != FlowEnd.Silent && flow is { End: FlowEnd.Unfollowable, ThroughCall: true }))
                {
                    unproven = new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, Kind: UnprovenKind.Reason);
                    via = passedOn?.End == FlowEnd.Unfollowable ? "flow=passed-on-unfollowable: " + passedOn.Value.Via : "flow=call-unfollowable: " + flow.Via;
                }
                else
                {
                    via = passedOn?.End == FlowEnd.Silent ? "flow=passed-on-dropped: a passing on of the left operand ends without a sink"
                        : flow.End == FlowEnd.Silent ? "flow=dropped: the value ends without a sink"
                        : "flow=exposed-unchanged: " + (flow.Via ?? "the value leaves through an unknown consumer") + "; the verdict is the one without the follower";
                }
            }

            if (unproven is null && !TraceRule.IsTrace(trace) && EnclosingThrowsOnSomePathsHelper(compilation, node)is { } helper)
            {
                unproven = new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.ThrowsOnSomePaths, helper.Helper, UnprovenKind.Throw);
            }

            return new SiteColumns("known", trace, ClassifyCoalesceValue(compilation, whenNull, depth: 0), UnprovenMaybe: unproven is not null, TraceUnproven: unproven, Phrase: ReplacementPhrase(whenNull), TraceVia: via);
        }

        // The call the value is passed to, when it is to a helper that throws on some paths only.
        private static HelperRead? EnclosingThrowsOnSomePathsHelper(Compilation compilation, IOperation operation)
        {
            for (var current = operation.Parent; current is not null; current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return null;
                }

                if (ThrowsOnSomePathsHelper(compilation, current) is { } helper)
                {
                    return helper;
                }
            }

            return null;
        }

        private static bool IsInsideLoudStatement(Compilation compilation, IOperation operation, ConstantFold.Folded fallback)
        {
            bool hasOwnText = fallback is { IsText: true, Text.Length: > 0 };
            for (var current = operation.Parent; current is not null; current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return false;
                }

                if (current is IThrowOperation || (current is IInvocationOperation call && (((IsKnownLoggingApi(compilation, call) || hasOwnText) && IsLogging(compilation, call, 0)) || IsDiagnosticReport(compilation, call) || IsThrowing(compilation, call))))
                {
                    return true;
                }
            }

            return false;
        }

        private static string ClassifyCoalesceValue(Compilation compilation, IOperation value, int depth)
        {
            var basic = Classify(value);
            if (!string.Equals(basic, "computed", StringComparison.Ordinal) || depth >= Analysis.AnalysisLimits.Current.InputDepth)
            {
                return basic;
            }

            var stripped = ValidityTests.StripConversions(value) ?? value;
            if (IsConstantCollectionOrRange(stripped))
            {
                return "constant";
            }

            var staticInit = ResolveStaticDefaultInitializer(compilation, stripped);
            return staticInit is not null && !string.Equals(ClassifyCoalesceValue(compilation, staticInit, depth + 1), "computed", StringComparison.Ordinal)
                ? "constant"
                : "computed";
        }

        private static bool IsConstantCollectionOrRange(IOperation operation)
        {
            switch (operation)
            {
                case ICollectionExpressionOperation collection:
                    return !collection.Elements.IsEmpty && collection.Elements.All(el => ValidityTests.StripConversions(el) is { ConstantValue.HasValue: true });
                case IArrayCreationOperation { Initializer: { } init } when init.ElementValues.Length > 0:
                    return init.ElementValues.All(el => ValidityTests.StripConversions(el) is { ConstantValue.HasValue: true });
                case IInvocationOperation call:
                    return IsConstantEnumerableRangeOrReadOnlyWrapper(call);
                default:
                    return false;
            }
        }

        private static bool IsConstantEnumerableRangeOrReadOnlyWrapper(IInvocationOperation call)
        {
            var method = call.TargetMethod;
            var owner = method.ContainingType;
            var isEnumerable = WellKnown.IsSdkType(call, owner, "System.Linq.Enumerable");
            if (isEnumerable && string.Equals(method.Name, "Range", StringComparison.Ordinal))
            {
                return call.Arguments.All(arg => ValidityTests.StripConversions(arg.Value) is { ConstantValue.HasValue: true });
            }

            if ((isEnumerable && method.Name is "ToArray" or "ToList")
                || (WellKnown.IsSdkType(call, owner, "System.Array") && string.Equals(method.Name, "AsReadOnly", StringComparison.Ordinal)))
            {
                var inner = call.Instance ?? call.Arguments.FirstOrDefault()?.Value;
                return inner is not null && IsConstantCollectionOrRange(ValidityTests.StripConversions(inner) ?? inner);
            }

            return false;
        }

        private static ISymbol? StaticDefaultSymbolOf(IOperation operation)
        {
            if (operation is IFieldReferenceOperation fieldRef && fieldRef.Field.IsStatic && fieldRef.Field.IsReadOnly)
            {
                return fieldRef.Field;
            }

            if (operation is IPropertyReferenceOperation propRef && propRef.Property.IsStatic && propRef.Property.SetMethod is null)
            {
                return propRef.Property;
            }

            return null;
        }

        private static IOperation? ResolveStaticDefaultInitializer(Compilation compilation, IOperation operation)
        {
            if (StaticDefaultSymbolOf(operation) is not { } symbol || symbol.DeclaringSyntaxReferences.IsEmpty)
            {
                return null;
            }

            var declSyntax = symbol.DeclaringSyntaxReferences[0].GetSyntax();
            if (!compilation.ContainsSyntaxTree(declSyntax.SyntaxTree))
            {
                return null;
            }

            var initSyntax = declSyntax switch
            {
                VariableDeclaratorSyntax declarator => declarator.Initializer?.Value,
                PropertyDeclarationSyntax prop => prop.Initializer?.Value ?? prop.ExpressionBody?.Expression,
                _ => null,
            };
            return initSyntax is null ? null : UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, initSyntax.SyntaxTree).GetOperation(initSyntax);
        }

        /// <summary>The branch as a list of statements: none for a branch the site does not have.</summary>
        public static ImmutableArray<IOperation> Branch(IOperation? branch) =>
            branch is null ? ImmutableArray<IOperation>.Empty : ImmutableArray.Create(branch);

        /// <summary>The value the branch returns when its last statement is a <c>return</c>.</summary>
        public static IOperation? ReturnedValueOf(IOperation? branch) =>
            branch is IBlockOperation block ? ReturnedValueOf(block.Operations.LastOrDefault())
            : branch is IReturnOperation { Kind: OperationKind.Return } returned ? returned.ReturnedValue
            : null;

        /// <summary>The value column: only a reject or replace puts a value in place of the tested one.</summary>
        public static string ValueOf(GuardKind kind, IOperation? value) =>
            kind is GuardKind.Reject or GuardKind.Replace ? (value is null ? "computed" : Classify(value)) : "none";

        /// <summary>
        /// The one bound of a clamp that has no range, as the Warning words it: "above 6" for System.Math.Min(x, 6) or System.MathF.Min and for a ternary
        /// that stops a value above its limit, "below 1" for Max(1, x) and for a ternary that stops a value below its limit. The limit is written as it is in
        /// the code. Null when the clamp has no bound that is a constant. The method is the System.Math or System.MathF member the compilation resolves (FactCalls.IsMathMember), never a name.
        /// </summary>
        public static string? OneSidedClamp(IOperation clamp)
        {
            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signatures of `System.Math.Min(a, b)` and `Max(a, b)`, which take two arguments.
            switch (clamp)
            {
                case IInvocationOperation { TargetMethod: { IsStatic: true } method, Arguments: [var first, var second] }
                    when UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(method, "Min", "Max"):
                    var isMin = UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(method, "Min");
                    var bound = first.Value.ConstantValue.HasValue ? first.Value : second.Value.ConstantValue.HasValue ? second.Value : null;
                    if (bound is null && (ProvenLoss.MeasuredMemberOf(first.Value) is not null) != (ProvenLoss.MeasuredMemberOf(second.Value) is not null))
                    {
                        bound = ProvenLoss.MeasuredMemberOf(first.Value) is not null ? second.Value : first.Value;
                    }

                    return bound is null ? null : (isMin ? "above " : "below ") + bound.Syntax.ToString();
                case IConditionalOperation conditional when ValidityTests.StripConversions(conditional.Condition) is IBinaryOperation comparison:
                    var limit = comparison.RightOperand.ConstantValue.HasValue ? comparison.RightOperand : comparison.LeftOperand.ConstantValue.HasValue ? comparison.LeftOperand : null;
                    if (limit is null)
                    {
                        return null;
                    }

                    var limitOnRight = ReferenceEquals(limit, comparison.RightOperand);
                    return comparison.OperatorKind switch
                    {
                        BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual => (limitOnRight ? "above " : "below ") + limit.Syntax.ToString(),
                        BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual => (limitOnRight ? "below " : "above ") + limit.Syntax.ToString(),
                        _ => null,
                    };
                default:
                    return null;
            }
        }

        /// <summary>The range a two-sided clamp call holds a value in, "lo to hi" with both bounds as written; null for a one-sided clamp.</summary>
        public static string? ClampRange(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            var arguments = invocation.Arguments;
            // UGG override: UGG7001
            // Why: the source of the 3 is the .NET signature of `System.Math.Clamp(value, min, max)`, which takes three arguments.
            if (ClampCalls.IsClamp(invocation) && arguments is [_, var clampLow, var clampHigh])
            {
                return clampLow.Value.Syntax.ToString() + " to " + clampHigh.Value.Syntax.ToString();
            }

            // The member is System.Math or System.MathF Min or Max by the compilation's symbols (FactCalls.IsMathMember), as in OneSidedClamp: a lookalike gives no range.
            bool outerIsMin = UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(method, "Min");
            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signatures of `System.Math.Min(a, b)` and `Max(a, b)`, which take two arguments.
            if (!method.IsStatic
                || (!outerIsMin && !UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(method, "Max"))
                || arguments is not [var firstArgument, var secondArgument])
            {
                return null;
            }

            foreach (var (inner, outer) in new[] { (firstArgument, secondArgument), (secondArgument, firstArgument) })
            {
                // UGG override: UGG7001
                // Why: the source of the 2 is the .NET signatures of nested `System.Math.Min(a, b)` and `Max(a, b)`, which take two arguments.
                if (ValidityTests.StripConversions(inner.Value) is IInvocationOperation { Arguments: [var nestedFirst, var nestedSecond] } nested
                    && UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(nested.TargetMethod, outerIsMin ? "Max" : "Min")
                    && SymbolEqualityComparer.Default.Equals(nested.TargetMethod.ContainingType, method.ContainingType))
                {
                    var outerBound = outer.Value;
                    if (ConstantBoundArgumentOf(nestedFirst, nestedSecond) is not { } innerBound)
                    {
                        return null;
                    }

                    var low = outerIsMin ? innerBound : outerBound;
                    var high = outerIsMin ? outerBound : innerBound;
                    return low.Syntax.ToString() + " to " + high.Syntax.ToString();
                }
            }

            return null;
        }

        private static IOperation? ConstantBoundArgumentOf(IArgumentOperation first, IArgumentOperation second) =>
            first.Value.ConstantValue.HasValue ? first.Value : second.Value.ConstantValue.HasValue ? second.Value : null;

        /// <summary>The words for what takes the tested value's place, as the warning names it, or null when the site has no value to name.</summary>
        public static string? ReplacementPhrase(IOperation? value)
        {
            if (value is null)
            {
                return null;
            }

            var stripped = ValidityTests.StripConversions(value) ?? value;
            var code = SyntaxSnippet.Of(stripped.Syntax);
            switch (stripped)
            {
                case IDefaultValueOperation:
                    return "default";
                case ICollectionExpressionOperation { Elements.IsEmpty: true }:
                    return "an empty collection";
                case IInvocationOperation call when IsEmptyFactory(call, call.TargetMethod):
                    return "an empty collection";
                case IObjectCreationOperation creation when IsEmptyCollection(creation):
                    return "an empty collection";
                case IFieldReferenceOperation { Field.IsConst: true } constant:
                    return "the constant " + constant.Field.Name + " (" + System.Convert.ToString(constant.ConstantValue.Value, System.Globalization.CultureInfo.InvariantCulture) + ")";
                case ILiteralOperation:
                    return "the constant " + code;
                default:
                    return stripped.ConstantValue.HasValue ? "the constant " + code : "'" + code + "'";
            }
        }

        /// <summary>constant (null included), default, empty or computed.</summary>
        public static string Classify(IOperation value)
        {
            var stripped = ValidityTests.StripConversions(value) ?? value;
            return stripped switch
            {
                IDefaultValueOperation => "default",
                _ when IsEmptyValue(stripped) => "empty",
                _ => stripped.ConstantValue.HasValue ? "constant" : "computed",
            };
        }

        // Clamp(value, min, max): the parameters after the value.
        private const int ClampMinOrdinal = 1;
        private const int ClampMaxOrdinal = 2;

        /// <summary>The value column of a clamp call: the bounds it puts in place are constants unless a <c>Clamp</c> takes computed ones.</summary>
        public static string ClampValue(IInvocationOperation invocation) =>
            ClampCalls.IsClamp(invocation)
            && !invocation.Arguments.Where(argument => argument.Parameter is { Ordinal: ClampMinOrdinal or ClampMaxOrdinal }).All(argument => argument.Value.ConstantValue.HasValue)
                ? "computed"
                : "constant";

        /// <summary>The trace column of a branch (the first that holds): throws, logs, counts, reason, result-reason, none.</summary>
        public static string TraceOf(Compilation compilation, GuardKind kind, ImmutableArray<IOperation> branch, ITypeSymbol? returnType, bool branchIsValue, IOperation? value = null) =>
            EvaluateTrace(compilation, kind, branch, returnType, branchIsValue, value).Trace;

        private static (string Trace, LoudSinkOutcome? Unproven) EvaluateTrace(
            Compilation compilation,
            GuardKind kind,
            ImmutableArray<IOperation> branch,
            ITypeSymbol? returnType,
            bool branchIsValue,
            IOperation? value)
        {
            _ = returnType;
            if (kind == GuardKind.Refuse)
            {
                return ("throws", null);
            }

            var allNodes = branch.SelectMany(Nodes).ToList();
            var nodes = TraceNodes(compilation, kind, branch, returnType, branchIsValue);
            var calls = nodes.OfType<IInvocationOperation>().ToList();
            if (nodes.Any(node => IsThrowing(compilation, node) || IsImpliedThrow(compilation, kind, branch, node)))
            {
                return ("throws", null);
            }

            if (calls.Any(call => IsLogging(compilation, call, 0)))
            {
                return ("logs", null);
            }

            var countOutcome = EvaluateCountsOutcome(compilation, nodes, calls);
            if (countOutcome == LoudSinkOutcome.ProvenLoud)
            {
                return ("counts", null);
            }

            if (calls.Any(call => IsDiagnosticReport(compilation, call)))
            {
                return ("reason", null);
            }

            var reasonOutcome = EvaluateReasonWritesOutcome(compilation, nodes, calls);
            if (reasonOutcome == LoudSinkOutcome.ProvenLoud)
            {
                return ("reason", null);
            }

            var returned = allNodes.OfType<IReturnOperation>().Where(statement => statement.Kind == OperationKind.Return).Select(statement => statement.ReturnedValue);
            var replacements = kind == GuardKind.Replace
                ? returned.Concat(branchIsValue ? branch : Enumerable.Empty<IOperation>()).Append(value).OfType<IOperation>().Distinct().ToList()
                : new List<IOperation>();
            var resultReasonOutcome = ResultReason.Evaluate(compilation, replacements);
            if (resultReasonOutcome == LoudSinkOutcome.ProvenLoud)
            {
                return ("result-reason", null);
            }

            var someHelper = nodes.Select(node => ThrowsOnSomePathsHelper(compilation, node)).FirstOrDefault(helper => helper is not null);
            LoudSinkOutcome? unproven =
                countOutcome.Level == LoudLevel.Unproven ? countOutcome with { Kind = UnprovenKind.Count }
                : reasonOutcome.Level == LoudLevel.Unproven ? reasonOutcome with { Kind = UnprovenKind.Reason }
                : resultReasonOutcome.Level == LoudLevel.Unproven ? resultReasonOutcome with { Kind = UnprovenKind.Reason }
                : someHelper is { } read ? new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.ThrowsOnSomePaths, read.Helper, UnprovenKind.Throw)
                : calls.Select(call => UnprovenLoggingOutcome(compilation, call)).FirstOrDefault(outcome => outcome is not null);
            return ("none", unproven);
        }

        // The nodes that can trace the branch. A node on one arm of a conditional counts only when the conditional is a switch
        // the code base's own configuration holds; a conditional whose arms both trace switches neither.
        // A helper call the facts make certain to throw records the skip only where it runs whenever the branch does, and what it
        // throws is not dropped.
        private static bool IsImpliedThrow(Compilation compilation, GuardKind kind, ImmutableArray<IOperation> branch, IOperation node) =>
            node is IInvocationOperation call
            && RunsWithBranch(branch, call)
            && !IsCaughtSilently(compilation, kind, call)
            && ImpliedThrows.Certain(compilation, call);

        // No `?.`, loop, switch or catch handler between the call and the branch it stands in.
        private static bool RunsWithBranch(ImmutableArray<IOperation> branch, IOperation node)
        {
            for (var current = node; !branch.Contains(current) && current.Parent is { } parent; current = parent)
            {
                if (parent is ILoopOperation or ISwitchOperation or ICatchClauseOperation
                    || (parent is IConditionalAccessOperation access && access.WhenNotNull == current))
                {
                    return false;
                }
            }

            return true;
        }

        // A try around the call, in the branch or around the guard, with a catch that neither rethrows nor records.
        private static bool IsCaughtSilently(Compilation compilation, GuardKind kind, IOperation node)
        {
            for (var current = node; current.Parent is { } parent && current is not (IAnonymousFunctionOperation or ILocalFunctionOperation); current = parent)
            {
                if (parent is ITryOperation attempt && attempt.Body == current
                    && attempt.Catches.Any(clause => string.Equals(EvaluateTrace(compilation, kind, ImmutableArray.Create<IOperation>(clause.Handler), null, false, null).Trace, "none", StringComparison.Ordinal)))
                {
                    return true;
                }
            }

            return false;
        }

        private static List<IOperation> TraceNodes(Compilation compilation, GuardKind kind, ImmutableArray<IOperation> branch, ITypeSymbol? returnType, bool branchIsValue)
        {
            var result = new List<IOperation>();
            foreach (var root in branch)
            {
                CollectTraceNodes(compilation, kind, root, returnType, branchIsValue, result);
            }

            return result;
        }

        private static void CollectTraceNodes(Compilation compilation, GuardKind kind, IOperation operation, ITypeSymbol? returnType, bool branchIsValue, List<IOperation> result)
        {
            result.Add(operation);
            var conditional = operation as IConditionalOperation;
            var fixedValue = conditional is null ? null : ConstantTruth(conditional.Condition);
            foreach (var child in operation.ChildOperations.Where(child => child is not (IAnonymousFunctionOperation or ILocalFunctionOperation)))
            {
                if (conditional is not null && !ReferenceEquals(child, conditional.Condition))
                {
                    // A condition that is always true runs its first arm every time (an unswitched trace) and never the other; always false is the reverse.
                    var isFirstArm = ReferenceEquals(child, conditional.WhenTrue);
                    if (fixedValue is { } always)
                    {
                        if (isFirstArm != always)
                        {
                            continue;
                        }
                    }
                    else if (!IsConfigurationSwitch(compilation, conditional.Condition)
                        && !BothArmsTrace(compilation, kind, conditional, returnType, branchIsValue))
                    {
                        continue;
                    }
                }

                CollectTraceNodes(compilation, kind, child, returnType, branchIsValue, result);
            }
        }

        private static bool BothArmsTrace(Compilation compilation, GuardKind kind, IConditionalOperation conditional, ITypeSymbol? returnType, bool branchIsValue) =>
            conditional.WhenFalse is { } whenFalse
            && !string.Equals(EvaluateTrace(compilation, kind, ImmutableArray.Create(conditional.WhenTrue), returnType, branchIsValue, null).Trace, "none", StringComparison.Ordinal)
            && !string.Equals(EvaluateTrace(compilation, kind, ImmutableArray.Create(whenFalse), returnType, branchIsValue, null).Trace, "none", StringComparison.Ordinal);

        // The value of a condition that does not depend on anything run: Roslyn's constant, or ! && || folded over constant leaves.
        // Null when something non-constant decides it.
        internal static bool? ConstantTruth(IOperation operation)
        {
            if (operation.ConstantValue is { HasValue: true, Value: bool constant })
            {
                return constant;
            }

            switch (ValidityTests.StripConversions(operation))
            {
                case IParenthesizedOperation parenthesized:
                    return ConstantTruth(parenthesized.Operand);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return ConstantTruth(not.Operand) is { } inner ? !inner : null;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.And } and:
                    {
                        var left = ConstantTruth(and.LeftOperand);
                        var right = ConstantTruth(and.RightOperand);
                        return left == false || right == false ? false : left == true && right == true ? true : null;
                    }

                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.Or } or:
                    {
                        var left = ConstantTruth(or.LeftOperand);
                        var right = ConstantTruth(or.RightOperand);
                        return left == true || right == true ? true : left == false && right == false ? false : null;
                    }

                default:
                    return null;
            }
        }

        // A condition the code base's configuration holds: every non-constant leaf it reads (through !, &&, ||, comparisons,
        // parentheses and conversions) is a member of a configuration type. A condition that is constant as a whole is not.
        internal static bool IsConfigurationSwitch(Compilation compilation, IOperation condition) =>
            ConstantTruth(condition) is null && ReadsOnlyConfiguration(compilation, condition);

        private static bool ReadsOnlyConfiguration(Compilation compilation, IOperation operation)
        {
            if (operation.ConstantValue.HasValue || ConstantTruth(operation) is not null)
            {
                return true;
            }

            switch (ValidityTests.StripConversions(operation))
            {
                case IParenthesizedOperation parenthesized:
                    return ReadsOnlyConfiguration(compilation, parenthesized.Operand);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return ReadsOnlyConfiguration(compilation, not.Operand);
                case IBinaryOperation binary:
                    return ReadsOnlyConfiguration(compilation, binary.LeftOperand)
                        && ReadsOnlyConfiguration(compilation, binary.RightOperand);
                case IPropertyReferenceOperation property:
                    return Limits.ConfigurationTypes.IsMemberOf(property.Property, Limits.ConfigurationTypes.Of(compilation));
                case IFieldReferenceOperation field:
                    return Limits.ConfigurationTypes.IsMemberOf(field.Field, Limits.ConfigurationTypes.Of(compilation));
                default:
                    return false;
            }
        }

        private static LoudSinkOutcome EvaluateCountsOutcome(Compilation compilation, List<IOperation> nodes, List<IInvocationOperation> calls)
        {
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var node in nodes)
            {
                best = SymbolReads.Max(best, CountNodeOutcome(compilation, node));
            }

            foreach (var call in calls)
            {
                best = SymbolReads.Max(best, InterlockedOutcome(compilation, call));
            }

            return best;
        }

        private static LoudSinkOutcome EvaluateReasonWritesOutcome(Compilation compilation, List<IOperation> nodes, List<IInvocationOperation> calls)
        {
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var node in nodes)
            {
                best = SymbolReads.Max(best, ElementWriteOutcome(compilation, node));
                best = SymbolReads.Max(best, WriteOutcome(compilation, node));
            }

            foreach (var call in calls)
            {
                best = SymbolReads.Max(best, StoreOutcome(compilation, call));
            }

            return best;
        }

        internal static IEnumerable<IOperation> Nodes(IOperation root)
        {
            yield return root;
            foreach (var child in root.ChildOperations.Where(child => child is not (IAnonymousFunctionOperation or ILocalFunctionOperation)))
            {
                foreach (var node in Nodes(child))
                {
                    yield return node;
                }
            }
        }

        internal static bool IsThrowing(Compilation compilation, IOperation node)
        {
            if (node is IThrowOperation)
            {
                return true;
            }

            if (node is not IInvocationOperation call || IsCompiledOut(compilation, call))
            {
                return false;
            }

            if (GuardWalker.IsThrowHelper(compilation, call) || GuardWalker.IsDoesNotReturn(compilation, call))
            {
                return true;
            }

            return FollowedOnce(ThrowingMemo, compilation, call.TargetMethod, false, () =>
                CanInspectHelperBody(compilation, call.TargetMethod, out var helperBody)
                && helperBody is { } helperOp
                && EndPointUnreachable(compilation, call.TargetMethod, helperOp)
                && Nodes(helperOp).Any(inner => !ReferenceEquals(inner, helperOp) && IsThrowing(compilation, inner)));
        }

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, bool>> ThrowingMemo = new();

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, bool>> SomePathsMemo = new();

        private enum OuterDescriptorState : byte
        {
            None = 0,
            NonHidden = 1,
            Hidden = 2,
        }

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<(IMethodSymbol Method, OuterDescriptorState OuterKind), bool>> ReportsStateMemo = new();

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, IOperation?>> HelperBodyMemo = new();

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, bool>> EndPointUnreachableMemo = new();

        private sealed class HelperWalkState
        {
            public readonly HashSet<IMethodSymbol> InProgress = new(SymbolEqualityComparer.Default);
            public readonly HashSet<IMethodSymbol> Explored = new(SymbolEqualityComparer.Default);
            public bool CycleCut;
        }

        [ThreadStatic]
        private static HelperWalkState? _throwingWalk;

        [ThreadStatic]
        private static HelperWalkState? _somePathsWalk;

        // A helper chain is followed to its end, each helper once per top-level search on the same table (a call back into one
        // already explored on this search answers cycleValue in O(V + E)). Each table owns its own walk state so nested IsThrowing
        // queries inside ReadHelperChain never mark helpers as explored in SomePathsMemo.
        private static bool FollowedOnce(ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, bool>> table, Compilation compilation, IMethodSymbol method, bool cycleValue, Func<bool> read)
        {
            var key = method.OriginalDefinition;
            var memo = table.GetValue(compilation, static _ => new ConcurrentDictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default));
            if (memo.TryGetValue(key, out var known))
            {
                return known;
            }

            HelperWalkState walk = ReferenceEquals(table, ThrowingMemo)
                ? (_throwingWalk ??= new HelperWalkState())
                : (_somePathsWalk ??= new HelperWalkState());
            var isRoot = walk.InProgress.Count == 0;
            if (isRoot)
            {
                walk.Explored.Clear();
            }

            if (!walk.InProgress.Add(key) || !walk.Explored.Add(key))
            {
                walk.CycleCut = true;
                return cycleValue;
            }

            var outerCut = walk.CycleCut;
            walk.CycleCut = false;
            try
            {
                var verdict = read();
                if (verdict || !walk.CycleCut)
                {
                    memo[key] = verdict;
                }

                return verdict;
            }
            finally
            {
                walk.InProgress.Remove(key);
                if (isRoot)
                {
                    walk.Explored.Clear();
                }

                walk.CycleCut |= outerCut;
            }
        }

        /// <summary>
        /// The helper a call reaches whose body throws on some paths only: it has a throw, no return statement, and its end point can
        /// be reached, so the call may return. Null for a call to a helper that always throws, to one that never does, or to one UGG can't read.
        /// </summary>
        internal static HelperRead? ThrowsOnSomePathsHelper(Compilation compilation, IOperation node) => ReadHelperChain(compilation, node);

        private static HelperRead? ReadHelperChain(Compilation compilation, IOperation node)
        {
            if (node is not IInvocationOperation call
                || GuardWalker.IsThrowHelper(compilation, call)
                || GuardWalker.IsDoesNotReturn(compilation, call))
            {
                return null;
            }

            var someThrow = FollowedOnce(SomePathsMemo, compilation, call.TargetMethod, false, () =>
                CanInspectHelperBody(compilation, call.TargetMethod, out var helperBody)
                && helperBody is { } helperOp
                && !EndPointUnreachable(compilation, call.TargetMethod, helperOp)
                && !Nodes(helperOp).OfType<IReturnOperation>().Any(ret => ret.Kind == OperationKind.Return)
                && Nodes(helperOp).Where(inner => !ReferenceEquals(inner, helperOp))
                    .Any(inner => inner is IThrowOperation || IsThrowing(compilation, inner) || ReadHelperChain(compilation, inner) is not null));
            return someThrow ? new HelperRead(call.TargetMethod) : null;
        }

        // A helper throws only when no path reaches its end and no return statement leaves it. A conditional throw
        // (if (!ok) throw ...) lets the call return, so it is no throw at its call site. An expression body counts only as a throw expression.
        private static bool EndPointUnreachable(Compilation compilation, IMethodSymbol method, IOperation helperOp)
        {
            var memo = EndPointUnreachableMemo.GetValue(compilation, static _ => new ConcurrentDictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default));
            return memo.GetOrAdd(method.OriginalDefinition, _ => ComputeEndPointUnreachable(compilation, helperOp));
        }

        private static bool ComputeEndPointUnreachable(Compilation compilation, IOperation helperOp)
        {
            var syntax = helperOp.Syntax;
            ArrowExpressionClauseSyntax? arrow;
            BlockSyntax? block;
            switch (syntax)
            {
                case BaseMethodDeclarationSyntax method:
                    block = method.Body;
                    arrow = method.ExpressionBody;
                    break;
                case LocalFunctionStatementSyntax local:
                    block = local.Body;
                    arrow = local.ExpressionBody;
                    break;
                default:
                    return false;
            }

            if (block is not null)
            {
                var flow = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, syntax.SyntaxTree).AnalyzeControlFlow(block);
                return flow.Succeeded && !flow.EndPointIsReachable && flow.ReturnStatements.IsEmpty;
            }

            return arrow?.Expression is ThrowExpressionSyntax;
        }

        /// <summary>Why <see cref="CanInspectHelperBody"/> refuses a method, in words; null when it doesn't.</summary>
        internal static string? WhyNotInspectable(Compilation compilation, IMethodSymbol method)
        {
            var definition = method.OriginalDefinition;
            if (definition.IsAbstract)
            {
                return "abstract";
            }

            if (definition.IsVirtual)
            {
                return "virtual";
            }

            if (definition.IsOverride && !definition.IsSealed)
            {
                return "override" + (definition.ContainingType?.IsSealed == true ? " in a sealed type" : " that is not sealed");
            }

            if (definition.ContainingType?.TypeKind == TypeKind.Interface)
            {
                return "interface member";
            }

            if (!SymbolEqualityComparer.Default.Equals(definition.ContainingAssembly, compilation.Assembly))
            {
                return "declared in another assembly (" + definition.ContainingAssembly?.Name + ")";
            }

            if (definition.DeclaringSyntaxReferences.IsEmpty)
            {
                return "no declaring syntax (implicit)";
            }

            var syntax = definition.DeclaringSyntaxReferences[0].GetSyntax();
            if (!compilation.ContainsSyntaxTree(syntax.SyntaxTree))
            {
                return "declaring syntax tree is not in this compilation";
            }

            return UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, syntax.SyntaxTree).GetOperation(syntax) is null ? "no operation for its declaration (" + Microsoft.CodeAnalysis.CSharp.CSharpExtensions.Kind(syntax) + ")" : null;
        }

        internal static bool CanInspectHelperBody(Compilation compilation, IMethodSymbol method, out IOperation? bodyOperation)
        {
            var definition = method.OriginalDefinition;
            if (definition.IsAbstract
                || definition.IsVirtual
                || (definition.IsOverride && !definition.IsSealed)
                || definition.ContainingType?.TypeKind == TypeKind.Interface
                || !SymbolEqualityComparer.Default.Equals(definition.ContainingAssembly, compilation.Assembly)
                || definition.DeclaringSyntaxReferences.IsEmpty)
            {
                bodyOperation = null;
                return false;
            }

            var memo = HelperBodyMemo.GetValue(compilation, static _ => new ConcurrentDictionary<IMethodSymbol, IOperation?>(SymbolEqualityComparer.Default));
            bodyOperation = memo.GetOrAdd(definition, def =>
            {
                var syntax = def.DeclaringSyntaxReferences[0].GetSyntax();
                return compilation.ContainsSyntaxTree(syntax.SyntaxTree)
                    ? UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, syntax.SyntaxTree).GetOperation(syntax)
                    : null;
            });
            return bodyOperation is not null;
        }

        private static SyntaxNode WritingStatement(IOperation node) =>
            node.Syntax.FirstAncestorOrSelf<StatementSyntax>() ?? node.Syntax;

        internal static ISymbol? SymbolOfTarget(IOperation? target) =>
            target is IFieldReferenceOperation field ? field.Field
            : target is IPropertyReferenceOperation property ? property.Property
            : target is IParameterReferenceOperation { Parameter.RefKind: RefKind.Out or RefKind.Ref } parameter ? parameter.Parameter
            : null;

        internal static ISymbol? SymbolOfCollection(IOperation? collection) =>
            collection is ILocalReferenceOperation local ? local.Local
            : collection is IParameterReferenceOperation parameter ? parameter.Parameter
            : SymbolOfTarget(collection);

        // A count traces only when the field or property it moves is then logged, printed or thrown on.
        internal static LoudSinkOutcome CountNodeOutcome(Compilation compilation, IOperation node)
        {
            var target = CountedTarget(node);
            return target is IFieldReferenceOperation or IPropertyReferenceOperation && SymbolOfTarget(target) is { } symbol
                ? SymbolReads.EvaluateLoudSink(compilation, symbol, WritingStatement(node))
                : LoudSinkOutcome.ProvenSilent;
        }

        // What a count moves: the target of `++` or `--`, of `+=` or `-=`, or of `n = n + x` and `n = n - x` (not text joined this way).
        private static IOperation? CountedTarget(IOperation node) => node switch
        {
            IIncrementOrDecrementOperation increment => increment.Target,
            ICompoundAssignmentOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } compound => compound.Target,
            ISimpleAssignmentOperation { Target: var target, Value: var value }
                when target.Type?.SpecialType != SpecialType.System_String
                    && ValidityTests.StripConversions(value) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum
                    && (IsSameExpression(sum.LeftOperand, target) || (sum.OperatorKind == BinaryOperatorKind.Add && IsSameExpression(sum.RightOperand, target))) => target,
            _ => null,
        };

        private static bool IsSameExpression(IOperation operand, IOperation target) =>
            ValidityTests.StripConversions(operand) is { } read && read.Syntax.IsEquivalentTo(target.Syntax);

        /// <summary>True when the operation only moves a count: one <see cref="CountedTarget"/> knows, or an <c>Interlocked</c> add.</summary>
        internal static bool IsCount(Compilation compilation, IOperation operation) =>
            CountedTarget(operation) is not null
            || (operation is IInvocationOperation call
                && WellKnown.IsSdkType(compilation, call.TargetMethod.ContainingType, "System.Threading.Interlocked")
                && new[] { nameof(System.Threading.Interlocked.Increment), nameof(System.Threading.Interlocked.Decrement), nameof(System.Threading.Interlocked.Add) }
                    .Contains(call.TargetMethod.Name, System.StringComparer.Ordinal));

        private static LoudSinkOutcome InterlockedOutcome(Compilation compilation, IInvocationOperation call)
        {
            if (!WellKnown.IsSdkType(compilation, call.TargetMethod.ContainingType, "System.Threading.Interlocked")
                || call.Arguments.IsEmpty
                || SymbolOfTarget(ValidityTests.StripConversions(call.Arguments[0].Value)) is not { } symbol)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            return SymbolReads.EvaluateLoudSink(compilation, symbol, WritingStatement(call));
        }

        private sealed class ReportStateKeyComparer : IEqualityComparer<(IMethodSymbol Method, OuterDescriptorState OuterKind)>
        {
            public static readonly ReportStateKeyComparer Instance = new();

            public bool Equals((IMethodSymbol Method, OuterDescriptorState OuterKind) x, (IMethodSymbol Method, OuterDescriptorState OuterKind) y) =>
                x.OuterKind == y.OuterKind && SymbolEqualityComparer.Default.Equals(x.Method, y.Method);

            public int GetHashCode((IMethodSymbol Method, OuterDescriptorState OuterKind) obj) =>
                unchecked((SymbolEqualityComparer.Default.GetHashCode(obj.Method) * 397) ^ (int)obj.OuterKind);
        }

        [ThreadStatic]
        private static HashSet<(IMethodSymbol Method, OuterDescriptorState OuterKind)>? _reportsInProgress;

        [ThreadStatic]
        private static HashSet<(IMethodSymbol Method, OuterDescriptorState OuterKind)>? _reportsExplored;

        [ThreadStatic]
        private static bool _reportCycleCut;

        internal static bool IsDiagnosticReport(Compilation compilation, IInvocationOperation call, IOperation? outerDescriptor = null)
        {
            if (compilation.GetTypeByMetadataName("Microsoft.CodeAnalysis.Diagnostic") is null)
            {
                return false;
            }

            var outerKind = OuterDescriptorKind(compilation, outerDescriptor);
            return IsDiagnosticReportCore(compilation, call, outerKind);
        }

        private static OuterDescriptorState OuterDescriptorKind(Compilation compilation, IOperation? descriptor)
        {
            if (descriptor is null)
            {
                return OuterDescriptorState.None;
            }

            return ResolveDescriptorCreation(compilation, descriptor) is { } creation && IsHiddenDescriptorCreation(compilation, creation)
                ? OuterDescriptorState.Hidden
                : OuterDescriptorState.NonHidden;
        }

        private static bool IsDiagnosticReportCore(Compilation compilation, IInvocationOperation call, OuterDescriptorState outerKind)
        {
            if (IsRoslynReport(compilation, call.TargetMethod))
            {
                return !IsHiddenDiagnosticReport(compilation, call, outerKind);
            }

            var forwardedKind = outerKind != OuterDescriptorState.None ? outerKind : OuterDescriptorKind(compilation, FindDescriptorArgument(compilation, call));
            return FollowedReportOnce(compilation, call.TargetMethod, forwardedKind, () =>
                CanInspectHelperBody(compilation, call.TargetMethod, out var helperBody)
                && helperBody is { } helperOp
                && Nodes(helperOp).OfType<IInvocationOperation>().Any(inner => IsDiagnosticReportCore(compilation, inner, forwardedKind)));
        }

        private static bool FollowedReportOnce(Compilation compilation, IMethodSymbol method, OuterDescriptorState outerKind, Func<bool> read)
        {
            var key = (method.OriginalDefinition, outerKind);
            var memo = ReportsStateMemo.GetValue(compilation, static _ => new ConcurrentDictionary<(IMethodSymbol Method, OuterDescriptorState OuterKind), bool>(ReportStateKeyComparer.Instance));
            if (memo.TryGetValue(key, out var known))
            {
                return known;
            }

            var inProgress = _reportsInProgress ??= new HashSet<(IMethodSymbol Method, OuterDescriptorState OuterKind)>(ReportStateKeyComparer.Instance);
            var isRoot = inProgress.Count == 0;
            var explored = _reportsExplored ??= new HashSet<(IMethodSymbol Method, OuterDescriptorState OuterKind)>(ReportStateKeyComparer.Instance);
            if (isRoot)
            {
                explored.Clear();
            }

            if (!inProgress.Add(key) || !explored.Add(key))
            {
                _reportCycleCut = true;
                return false;
            }

            var outerCut = _reportCycleCut;
            _reportCycleCut = false;
            try
            {
                var verdict = read();
                if (verdict || !_reportCycleCut)
                {
                    memo[key] = verdict;
                }

                return verdict;
            }
            finally
            {
                inProgress.Remove(key);
                if (isRoot)
                {
                    explored.Clear();
                }

                _reportCycleCut |= outerCut;
            }
        }

        // ReportDiagnostic of one of Roslyn's analysis contexts, each a referenced type compared as a symbol.
        private static readonly string[] AnalysisContexts =
        {
            "Microsoft.CodeAnalysis.Diagnostics.SyntaxNodeAnalysisContext", "Microsoft.CodeAnalysis.Diagnostics.SymbolAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.CompilationAnalysisContext", "Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.SemanticModelAnalysisContext", "Microsoft.CodeAnalysis.Diagnostics.SyntaxTreeAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.CodeBlockAnalysisContext", "Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.AdditionalFileAnalysisContext", "Microsoft.CodeAnalysis.Diagnostics.CompilationEndAnalysisContext",
            "Microsoft.CodeAnalysis.Diagnostics.SymbolStartAnalysisContext",
        };

        private static bool IsRoslynReport(Compilation compilation, IMethodSymbol method) =>
            string.Equals(method.Name, "ReportDiagnostic", StringComparison.Ordinal)
            && AnalysisContexts.Any(context => WellKnown.IsType(method.ContainingType, compilation, context));

        private static IOperation? FindDescriptorArgument(Compilation compilation, IInvocationOperation call) =>
            call.Arguments
                .Select(arg => ValidityTests.StripConversions(arg.Value))
                .FirstOrDefault(val => WellKnown.IsSdkType(compilation, val?.Type, "Microsoft.CodeAnalysis.DiagnosticDescriptor"));

        private static bool IsHiddenDiagnosticReport(Compilation compilation, IInvocationOperation reportCall, OuterDescriptorState outerKind)
        {
            IOperation? descriptorOp = null;
            if (!reportCall.Arguments.IsEmpty
                && ValidityTests.StripConversions(reportCall.Arguments[0].Value) is IInvocationOperation createCall
                && WellKnown.IsSdkType(compilation, createCall.TargetMethod.ContainingType, "Microsoft.CodeAnalysis.Diagnostic")
                && string.Equals(createCall.TargetMethod.Name, "Create", StringComparison.Ordinal)
                && !createCall.Arguments.IsEmpty)
            {
                descriptorOp = ValidityTests.StripConversions(createCall.Arguments[0].Value);
            }

            if (descriptorOp is null or IParameterReferenceOperation)
            {
                if (outerKind != OuterDescriptorState.None)
                {
                    return outerKind == OuterDescriptorState.Hidden;
                }
            }

            return ResolveDescriptorCreation(compilation, descriptorOp) is { } creation
                && IsHiddenDescriptorCreation(compilation, creation);
        }

        private static IObjectCreationOperation? ResolveDescriptorCreation(Compilation compilation, IOperation? descriptorOp)
        {
            var stripped = ValidityTests.StripConversions(descriptorOp);
            if (stripped is IObjectCreationOperation direct)
            {
                return direct;
            }

            var symbol = stripped switch
            {
                IFieldReferenceOperation field => (ISymbol)field.Field,
                IPropertyReferenceOperation property => property.Property,
                ILocalReferenceOperation local => local.Local,
                _ => null,
            };
            if (symbol is null || symbol.DeclaringSyntaxReferences.IsEmpty)
            {
                return null;
            }

            var declSyntax = symbol.DeclaringSyntaxReferences[0].GetSyntax();
            if (!compilation.ContainsSyntaxTree(declSyntax.SyntaxTree))
            {
                return null;
            }

            var initSyntax = declSyntax switch
            {
                VariableDeclaratorSyntax declarator => declarator.Initializer?.Value,
                PropertyDeclarationSyntax prop => prop.Initializer?.Value ?? prop.ExpressionBody?.Expression,
                _ => null,
            };
            return initSyntax is null
                ? null
                : ValidityTests.StripConversions(UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, initSyntax.SyntaxTree).GetOperation(initSyntax)) as IObjectCreationOperation;
        }

        private static bool IsHiddenDescriptorCreation(Compilation compilation, IObjectCreationOperation creation)
        {
            var arg = creation.Arguments.FirstOrDefault(a => WellKnown.IsType(a.Parameter?.Type, compilation, "Microsoft.CodeAnalysis.DiagnosticSeverity"));
            if (arg is null)
            {
                return false;
            }

            var value = ValidityTests.StripConversions(arg.Value);
            return value is { ConstantValue.HasValue: true } && IsZeroSeverity(value.ConstantValue.Value);
        }

        // The value of a severity argument comes from IOperation.ConstantValue, an untyped object, and this is where it is read.
        [GuardBoundary]
        private static bool IsZeroSeverity(object? value) =>
            value is int number && number == 0;

        // The value of an assignment to a field, property or out parameter is followed to a loud sink: a reason or a flag that is written is a
        // trace when what was written is then logged, printed, thrown or returned to a caller that does.
        private static LoudSinkOutcome WriteOutcome(Compilation compilation, IOperation node) =>
            node is IAssignmentOperation assignment
            && assignment.Parent is not IObjectOrCollectionInitializerOperation
            && !IsNullDefaultOrEmptyStoreReset(compilation, assignment.Value)
            && SymbolOfTarget(assignment.Target) is { } symbol
                ? SymbolReads.EvaluateLoudSink(compilation, symbol, WritingStatement(node))
                : LoudSinkOutcome.ProvenSilent;

        private static bool IsNullDefaultOrEmptyStoreReset(Compilation compilation, IOperation value)
        {
            var stripped = ValidityTests.StripConversions(value);
            if (stripped is null || stripped is IDefaultValueOperation || ValidityTests.IsNullConstant(stripped))
            {
                return true;
            }

            return (stripped is IFieldReferenceOperation { Field: { IsStatic: true, Name: "Empty" } emptyField }
                    && (DotNetAssemblies.ShipsWithSdk(compilation, emptyField)
                        || WellKnown.IsLibraryType(emptyField.ContainingType, "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableArray`1", "System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableDictionary`2")))
                || (stripped is IPropertyReferenceOperation { Property: { IsStatic: true, Name: "Empty" } emptyProp }
                    && (DotNetAssemblies.ShipsWithSdk(compilation, emptyProp)
                        || WellKnown.IsLibraryType(emptyProp.ContainingType, "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableArray`1", "System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableDictionary`2")));
        }

        // A call that stores its argument into a collection held by a local, parameter, field or property, followed the same way.
        private static LoudSinkOutcome StoreOutcome(Compilation compilation, IInvocationOperation call) =>
            CollectionStores.IsStore(compilation, call.TargetMethod) && SymbolOfCollection(call.Instance) is { } symbol
                ? SymbolReads.EvaluateLoudSink(compilation, symbol, WritingStatement(call))
                : LoudSinkOutcome.ProvenSilent;

        // Device code: a write into an element of an array held by a local or a parameter, followed to a loud sink.
        private static LoudSinkOutcome ElementWriteOutcome(Compilation compilation, IOperation node)
        {
            if (node is not IAssignmentOperation assignment)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var statement = WritingStatement(node);
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var part in assignment.Target.DescendantsAndSelf())
            {
                ISymbol symbol;
                switch (part)
                {
                    case IArrayElementReferenceOperation { ArrayReference: ILocalReferenceOperation local }:
                        symbol = local.Local;
                        break;
                    case IArrayElementReferenceOperation { ArrayReference: IParameterReferenceOperation parameter }:
                        symbol = parameter.Parameter;
                        break;
                    default:
                        continue;
                }

                if (!EnclosingLoopWritesElementOnNormalPath(assignment, symbol))
                {
                    best = SymbolReads.Max(best, SymbolReads.EvaluateLoudSink(compilation, symbol, statement));
                }
            }

            return best;
        }

        private static bool EnclosingLoopWritesElementOnNormalPath(IAssignmentOperation assignment, ISymbol arraySymbol)
        {
            IConditionalOperation? branchConditional = null;
            ILoopOperation? enclosingLoop = null;
            for (var current = assignment.Parent; current is not null; current = current.Parent)
            {
                if (branchConditional is null && current is IConditionalOperation cond)
                {
                    branchConditional = cond;
                }
                else if (current is ILoopOperation loop)
                {
                    enclosingLoop = loop;
                    break;
                }
            }

            if (branchConditional is null || enclosingLoop is null)
            {
                return false;
            }

            return enclosingLoop.Body.DescendantsAndSelf().OfType<IAssignmentOperation>().Any(other =>
                !StateWrites.IsInside(other, branchConditional)
                && !IsInsideCatchOrExitingConditional(other, enclosingLoop)
                && other.Target is IArrayElementReferenceOperation { ArrayReference: var otherArr }
                && ((otherArr is ILocalReferenceOperation l && SymbolEqualityComparer.Default.Equals(l.Local, arraySymbol))
                    || (otherArr is IParameterReferenceOperation p && SymbolEqualityComparer.Default.Equals(p.Parameter, arraySymbol))));
        }

        private static bool IsInsideCatchOrExitingConditional(IOperation operation, ILoopOperation enclosingLoop)
        {
            for (var current = operation.Parent; current is not null && !ReferenceEquals(current, enclosingLoop); current = current.Parent)
            {
                if (current is ICatchClauseOperation)
                {
                    return true;
                }

                if (current.Parent is IConditionalOperation cond
                    && ((ReferenceEquals(current, cond.WhenTrue) && (GuardWalker.SkipExitOf(cond.WhenTrue) is not null || ThrowExits.EndsInThrow(cond.WhenTrue)))
                        || (ReferenceEquals(current, cond.WhenFalse) && cond.WhenFalse is not null && (GuardWalker.SkipExitOf(cond.WhenFalse) is not null || ThrowExits.EndsInThrow(cond.WhenFalse)))))
                {
                    return true;
                }
            }

            return false;
        }

        // A call is logging by what it does. A known logging API: Microsoft.Extensions.Logging, System.Console (also through Console.Out
        // and Console.Error), a [LoggerMessage] method. A callee whose source UGG has counts only when it reaches such a call on every
        // path from its entry (its control flow graph); on some paths only, the call is an unproven trace. Followed to the cross-method
        // depth. A call at LogLevel.None, or one [Conditional] leaves out of the build, is not.
        internal static bool IsLogging(Compilation compilation, IInvocationOperation call, int depth) =>
            FollowCall(compilation, call, depth).Level == CallSink.Every;

        /// <summary>How far <paramref name="call"/> reaches a logging sink, and the chain to it.</summary>
        internal static CallSinkResult FollowCall(Compilation compilation, IInvocationOperation call, int depth)
        {
            var method = call.TargetMethod;
            if (IsCompiledOut(compilation, call))
            {
                return CallSinkResult.None;
            }

            if (IsKnownLoggingApi(compilation, call))
            {
                return IsAtNoLevel(compilation, call) ? CallSinkResult.None : new CallSinkResult(CallSink.Every, PlaceOf(call.Syntax.GetLocation()), 0);
            }

            if (!CanInspectHelperBody(compilation, method, out var helperOp) || helperOp is not { } inspected)
            {
                return CallSinkResult.None;
            }

            if (depth >= Analysis.AnalysisLimits.Current.CrossMethodDepth)
            {
                _incompleteFollow = true;
                return CallSinkResult.None;
            }

            return FollowInspected(compilation, method, inspected, depth);
        }

        // What a callee reaches does not depend on who calls it, so it is worked out once. A result that was cut short (the depth cap, or a
        // call back into a callee being followed) is not kept: it would depend on where the walk started.
        private static CallSinkResult FollowInspected(Compilation compilation, IMethodSymbol method, IOperation helperOp, int depth)
        {
            var key = method.OriginalDefinition;
            var memo = FollowMemo.GetValue(compilation, _ => new ConcurrentDictionary<IMethodSymbol, CallSinkResult>(SymbolEqualityComparer.Default));
            if (memo.TryGetValue(key, out var cached))
            {
                // A kept result is the same as a fresh walk only where the depth leaves room for the levels it went down.
                if (depth + cached.Height > Analysis.AnalysisLimits.Current.CrossMethodDepth)
                {
                    _incompleteFollow = true;
                    return CallSinkResult.None;
                }

                return cached;
            }

            if (!FollowsInProgress.Add(key))
            {
                _incompleteFollow = true;
                return CallSinkResult.None;
            }

            var outerIncomplete = _incompleteFollow;
            _incompleteFollow = false;
            CallSinkResult result;
            try
            {
                result = FollowBody(compilation, method, helperOp, depth);
            }
            finally
            {
                FollowsInProgress.Remove(key);
            }

            if (!_incompleteFollow)
            {
                memo[key] = result;
            }

            _incompleteFollow |= outerIncomplete;
            return result;
        }

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<IMethodSymbol, CallSinkResult>> FollowMemo = new();

        [ThreadStatic]
        private static HashSet<IMethodSymbol>? _followsInProgress;

        [ThreadStatic]
        private static bool _incompleteFollow;

        private static HashSet<IMethodSymbol> FollowsInProgress => _followsInProgress ??= new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);

        private static CallSinkResult FollowBody(Compilation compilation, IMethodSymbol method, IOperation helperOp, int depth)
        {
            var graph = GraphOf(helperOp);
            var calls = graph is null
                ? Nodes(helperOp).OfType<IInvocationOperation>().Select(inner => (Block: (BasicBlock?)null, Inner: inner))
                : graph.Blocks.Where(static block => block.IsReachable).SelectMany(block => block.Operations.Concat(block.BranchValue is { } value ? new[] { value } : Array.Empty<IOperation>())
                    .SelectMany(operation => operation.DescendantsAndSelf()).OfType<IInvocationOperation>().Select(inner => (Block: (BasicBlock?)block, Inner: inner)));
            var sinkBlocks = new HashSet<BasicBlock>();
            var chain = string.Empty;
            var any = false;
            var deepest = 0;
            foreach (var (block, inner) in calls)
            {
                var found = FollowCall(compilation, inner, depth + 1);
                deepest = Math.Max(deepest, found.Height);
                if (found.Level == CallSink.None)
                {
                    continue;
                }

                any = true;
                chain = chain.Length == 0 ? found.Chain : chain;
                if (found.Level == CallSink.Every && block is not null)
                {
                    sinkBlocks.Add(block);
                }
            }

            if (!any)
            {
                return new CallSinkResult(CallSink.None, string.Empty, deepest + 1);
            }

            var named = PlaceOf(method.Locations.FirstOrDefault(location => location.IsInSource)) + " > " + chain;
            return graph is not null && sinkBlocks.Count > 0 && !ExitAvoidingBlocks(graph, sinkBlocks)
                ? new CallSinkResult(CallSink.Every, named, deepest + 1)
                : new CallSinkResult(CallSink.Some, named, deepest + 1);
        }

        private static ControlFlowGraph? GraphOf(IOperation body) =>
            body switch
            {
                IMethodBodyOperation method => ControlFlowGraph.Create(method),
                IBlockOperation block => ControlFlowGraph.Create(block),
                _ => null,
            };

        // True when the exit can be reached from the entry without passing through one of the blocks (a throw ends a path).
        private static bool ExitAvoidingBlocks(ControlFlowGraph graph, HashSet<BasicBlock> blocked)
        {
            var seen = new HashSet<BasicBlock>();
            var pending = new Stack<BasicBlock>();
            pending.Push(graph.Blocks[0]);
            while (pending.Count > 0)
            {
                var block = pending.Pop();
                if (blocked.Contains(block) || !seen.Add(block))
                {
                    continue;
                }

                if (block.Kind == BasicBlockKind.Exit)
                {
                    return true;
                }

                foreach (var next in new[] { block.FallThroughSuccessor?.Destination, block.ConditionalSuccessor?.Destination })
                {
                    if (next is { IsReachable: true })
                    {
                        pending.Push(next);
                    }
                }
            }

            return false;
        }

        private static string PlaceOf(Location? location)
        {
            if (location is null)
            {
                return string.Empty;
            }

            var span = location.GetLineSpan();
            return span.Path + ":" + (span.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>The chain of the first call in the branch that reaches a sink on every path, for the listing.</summary>
        private static string ChainOf(Compilation compilation, GuardKind kind, ImmutableArray<IOperation> branch, ITypeSymbol? returnType, bool branchIsValue) =>
            TraceNodes(compilation, kind, branch, returnType, branchIsValue)
                .OfType<IInvocationOperation>()
                .Select(call => FollowCall(compilation, call, 0))
                .FirstOrDefault(found => found.Level == CallSink.Every).Chain ?? string.Empty;

        /// <summary>
        /// True when the method is <c>[Conditional]</c> on symbols none of which is defined where the call stands (the tree's own symbols, as the
        /// project sets them, and the <c>#define</c> and <c>#undef</c> directives before the call): the call is not compiled, so it records nothing.
        /// A default Release build defines TRACE and not DEBUG: Trace.WriteLine is a record, Debug.WriteLine is not.
        /// </summary>
        internal static bool IsCompiledOut(Compilation compilation, IInvocationOperation call)
        {
            var conditional = false;
            var defined = false;
            foreach (var attribute in ConditionalsOf(compilation, call.TargetMethod))
            {
                conditional = true;
                if (attribute.ConstructorArguments is [{ Value: string symbol }, ..] && IsDefinedAt(call.Syntax, symbol))
                {
                    defined = true;
                }
            }

            return conditional && !defined;
        }

        /// <summary>True when the method is <c>[Conditional]</c>: some configuration compiles its calls and another leaves them out.</summary>
        internal static bool IsConditional(Compilation compilation, IMethodSymbol method) => ConditionalsOf(compilation, method).Any();

        // An override is conditional as the method it overrides is: only that one may carry the attribute.
        private static IEnumerable<AttributeData> ConditionalsOf(Compilation compilation, IMethodSymbol method)
        {
            var slot = method;
            while (slot.OverriddenMethod is { } overridden)
            {
                slot = overridden;
            }

            return slot.GetAttributes()
                .Where(attribute => WellKnown.IsSdkType(compilation, attribute.AttributeClass, "System.Diagnostics.ConditionalAttribute"));
        }

        private static bool IsDefinedAt(SyntaxNode node, string symbol)
        {
            var tree = node.SyntaxTree;
            var defined = tree.Options.PreprocessorSymbolNames.Contains(symbol, StringComparer.Ordinal);
            foreach (var directive in tree.GetRoot().DescendantTrivia(descendIntoTrivia: true).Where(trivia => trivia.SpanStart < node.SpanStart).Select(trivia => trivia.GetStructure()))
            {
                switch (directive)
                {
                    case Microsoft.CodeAnalysis.CSharp.Syntax.DefineDirectiveTriviaSyntax { IsActive: true } define when string.Equals(define.Name.ValueText, symbol, StringComparison.Ordinal):
                        defined = true;
                        break;
                    case Microsoft.CodeAnalysis.CSharp.Syntax.UndefDirectiveTriviaSyntax { IsActive: true } undef when string.Equals(undef.Name.ValueText, symbol, StringComparison.Ordinal):
                        defined = false;
                        break;
                    default:
                        break;
                }
            }

            return defined;
        }

        /// <summary>
        /// A call that might be a trace UGG can't prove: it reaches a logging sink on some paths of its body only (a call that reaches one on
        /// every path is a log, and a call into code UGG can't read is not taken for one).
        /// </summary>
        internal static LoudSinkOutcome? UnprovenLoggingOutcome(Compilation compilation, IInvocationOperation call)
        {
            var method = call.TargetMethod;
            var followed = FollowCall(compilation, call, 0);
            if (followed.Level == CallSink.Some)
            {
                return new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.SomePaths, method, UnprovenKind.Call);
            }

            if (followed.Level == CallSink.Every
                || IsKnownLoggingApi(compilation, call)
                || IsCompiledOut(compilation, call)
                || IsSdkOperationWalkerDispatch(compilation, method)
                || CanInspectHelperBody(compilation, method, out _))
            {
                return null;
            }

            // A call into a library that does not ship with the SDK, whose body UGG can't read (metadata, not followable), may log: the Info "consider"
            // (owner, 14 Dec 21:52:51Z: a maybe is an Info). A .NET API that ships with the SDK and is no logging API is known not to log: the Warning stays.
            if (method.OriginalDefinition.DeclaringSyntaxReferences.IsEmpty
                && !SymbolEqualityComparer.Default.Equals(method.ContainingAssembly, compilation.Assembly)
                && !DotNetAssemblies.ShipsWithSdk(compilation, method))
            {
                return new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, method, UnprovenKind.Call);
            }

            return null;
        }

        private static bool IsSdkOperationWalkerDispatch(Compilation compilation, IMethodSymbol method) =>
            (compilation.GetTypeByMetadataName("Microsoft.CodeAnalysis.Operations.OperationWalker") is { } walkerType
                && SymbolEqualityComparer.Default.Equals(method.ContainingType?.OriginalDefinition, walkerType))
            || (compilation.GetTypeByMetadataName("Microsoft.CodeAnalysis.Operations.OperationVisitor") is { } visitorType
                && SymbolEqualityComparer.Default.Equals(method.ContainingType?.OriginalDefinition, visitorType));

        // The logging APIs, each one a symbol: ILogger.Log and the LoggerExtensions methods that log (they return void; BeginScope returns the
        // scope), System.Console (also through Console.Out and Console.Error, and a TextWriter that is always one of them), System.Diagnostics.Trace
        // and Debug, a [LoggerMessage] method.
        internal static bool IsKnownLoggingApi(Compilation compilation, IInvocationOperation call)
        {
            var method = call.TargetMethod;
            return IsLoggerCall(compilation, method)
                || IsConsole(compilation, method.ContainingType)
                || IsDiagnosticsTrace(compilation, method.ContainingType)
                || (ValidityTests.StripConversions(call.Instance) is IPropertyReferenceOperation { Property.ContainingType: { } owner }
                    && IsConsole(compilation, owner))
                || ConsoleWriters.IsConsoleWrite(compilation, call)
                || Facts.Engine.WellKnown.HasAttribute(method, "Microsoft.Extensions.Logging.LoggerMessageAttribute", compilation);
        }

        private static bool IsLoggerCall(Compilation compilation, IMethodSymbol method) =>
            method.ReturnsVoid
            && Facts.Engine.WellKnown.IsType(method.ContainingType, compilation, "Microsoft.Extensions.Logging.ILogger", "Microsoft.Extensions.Logging.LoggerExtensions");

        // System.Diagnostics.Trace and Debug write to the trace listeners; whether the call is compiled at all is IsCompiledOut's question.
        private static bool IsDiagnosticsTrace(Compilation compilation, INamedTypeSymbol? type) =>
            Facts.Engine.WellKnown.IsType(type, compilation, "System.Diagnostics.Trace", "System.Diagnostics.Debug");

        private static bool IsConsole(Compilation compilation, INamedTypeSymbol? type) =>
            Facts.Engine.WellKnown.IsType(type, compilation, "System.Console");

        // The level is None when its enum is Microsoft.Extensions.Logging.LogLevel, found by its full name, and its value is the one that enum gives to
        // its own None member. A user enum that is also called LogLevel is not that enum.
        // The value comes from IOperation.ConstantValue or an attribute argument's TypedConstant.Value, both untyped objects, and this is where it is read.
        [GuardBoundary]
        private static bool IsNoneLevel(Compilation compilation, ITypeSymbol? type, object? value) =>
            type is INamedTypeSymbol { TypeKind: TypeKind.Enum } named
            && Facts.Engine.WellKnown.IsType(named, compilation, "Microsoft.Extensions.Logging.LogLevel")
            && value is int level
            && named.GetMembers("None").OfType<IFieldSymbol>().Select(field => field.ConstantValue).OfType<int>().Any(none => level == none);

        // Log(LogLevel.None, ...) and a [LoggerMessage] method at that level: no configuration turns it on. Every other level is a trace,
        // switched on or not.
        private static bool IsAtNoLevel(Compilation compilation, IInvocationOperation call) =>
            call.Arguments.Any(argument => IsNoneLevel(compilation, argument.Value.Type, argument.Value.ConstantValue.Value))
            || call.TargetMethod.GetAttributes()
                .Where(attribute => Facts.Engine.WellKnown.IsType(attribute.AttributeClass, compilation, "Microsoft.Extensions.Logging.LoggerMessageAttribute"))
                .SelectMany(attribute => attribute.ConstructorArguments.Concat(attribute.NamedArguments.Select(named => named.Value)))
                .Any(argument => IsNoneLevel(compilation, argument.Type, argument.Value));

        private static bool IsEmptyValue(IOperation? value) =>
            value is ICollectionExpressionOperation { Elements.IsEmpty: true }
            || (value is IInvocationOperation call && IsEmptyFactory(call, call.TargetMethod))
            || (value is IFieldReferenceOperation field && IsEmptyField(field, field.Field))
            || (value is IObjectCreationOperation creation && IsEmptyCollection(creation));

        private static bool IsEmptyFactory(IOperation context, IMethodSymbol method) =>
            string.Equals(method.Name, "Empty", StringComparison.Ordinal)
            && (WellKnown.IsSdkType(context, method.ContainingType, "System.Array") || WellKnown.IsSdkType(context, method.ContainingType, "System.Linq.Enumerable"));

        private static bool IsEmptyField(IOperation context, IFieldSymbol field) =>
            string.Equals(field.Name, "Empty", StringComparison.Ordinal)
            && (field.ContainingType?.SpecialType == SpecialType.System_String
                || WellKnown.IsSdkType(context, field.ContainingType, "System.Collections.Immutable.ImmutableArray`1")
                || WellKnown.IsSdkType(context, field.ContainingType, "System.Collections.Immutable.ImmutableList`1"));

        // new T() of a collection, with no arguments and no initializer.
        private static bool IsEmptyCollection(IObjectCreationOperation creation) =>
            creation.Arguments.IsEmpty
            && (creation.Initializer?.Initializers.IsEmpty ?? true)
            && creation.Type is { } type
            && type.SpecialType != SpecialType.System_String
            && type.AllInterfaces.Any(contract => contract.SpecialType == SpecialType.System_Collections_IEnumerable);
    }
}
