using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Whether a limit has a moment at which it is reached, and whether the code throws, logs or prints then: a limit that does gets
    /// no finding (owner, 23 Dec). A trace is what counts for a guard (<see cref="SiteColumnRules.TraceOf"/>,
    /// <see cref="RecordedNullPath"/>).
    /// </summary>
    internal sealed class TracedLimits
    {
        private readonly UggCompilationState _state;
        private readonly Dictionary<ISymbol, LimitReach> _symbols = new(SymbolEqualityComparer.Default);

        public TracedLimits(UggCompilationState state) => _state = state;

        private Compilation Compilation => _state.Compilation;

        /// <summary>The limit written at <paramref name="at"/>, or of every use of the constant declared there.</summary>
        public LimitReach Of(Location at)
        {
            if (at.SourceTree is not { } tree || !_state.IsAnalyzed(tree))
            {
                return LimitReach.NoMoment;
            }

            var model = _state.GetSemanticModel(tree);
            var node = tree.GetRoot().FindNode(at.SourceSpan, getInnermostNodeForTie: true);
            if (ConstantDeclaredAt(node, model) is { } declared)
            {
                return OfAllUses(declared);
            }

            var operation = node.AncestorsAndSelf().Select(candidate => model.GetOperation(candidate)).FirstOrDefault(found => found is not null);
            return operation is null ? LimitReach.NoMoment : UseOf(operation);
        }

        private static ISymbol? ConstantDeclaredAt(SyntaxNode node, SemanticModel model)
        {
            var declarator = node.AncestorsAndSelf().OfType<VariableDeclaratorSyntax>().FirstOrDefault();
            var symbol = declarator is null ? null : model.GetDeclaredSymbol(declarator);
            return symbol is IFieldSymbol { IsConst: true } or IFieldSymbol { IsStatic: true, IsReadOnly: true } or ILocalSymbol { IsConst: true }
                ? symbol
                : null;
        }

        // A constant holds the limit of each of its uses: it is traced when one use is a traced limit and none is anything else.
        private LimitReach OfAllUses(ISymbol symbol)
        {
            var key = symbol.OriginalDefinition;
            if (_symbols.TryGetValue(key, out var known))
            {
                return known;
            }

            // A symbol asked for again while it is being answered adds nothing.
            _symbols[key] = LimitReach.NotABound;
            var reach = LimitReach.NotABound;
            foreach (var use in UsesOf(key))
            {
                var found = UseOf(use);
                reach = found > reach ? found : reach;
            }

            return _symbols[key] = reach;
        }

        private IEnumerable<IOperation> UsesOf(ISymbol symbol)
        {
            var index = ProgramIndex.Of(Compilation);
            if (!index.Names.TryGetValue(symbol.Name, out var names))
            {
                yield break;
            }

            foreach (var name in names.Where(name => _state.IsAnalyzed(name.SyntaxTree)))
            {
                var model = _state.GetSemanticModel(name.SyntaxTree);
                if (SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, symbol))
                {
                    SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, name) ? access : name;
                    if (model.GetOperation(node) is { } use)
                    {
                        yield return use;
                    }
                }
            }
        }

        private static LimitReach Reached(bool traced) => traced ? LimitReach.Traced : LimitReach.Silent;

        // What the code around a limit does with it.
        private LimitReach UseOf(IOperation operation)
        {
            if (operation is IInvocationOperation fallback && Literals.IsParameterlessGetValueOrDefault(fallback) && fallback.Instance is { } receiver)
            {
                return Reached(RecordedNullPath.Holds(Compilation, fallback, receiver));
            }

            var current = operation;
            while (current.Parent is { } parent && IsSameLimit(parent))
            {
                current = parent;
            }

            return current.Parent switch
            {
                IBinaryOperation comparison when IsComparison(comparison.OperatorKind) => Compared(comparison, current),
                IRelationalPatternOperation or IConstantPatternOperation or INegatedPatternOperation or IBinaryPatternOperation => Matched(current.Parent),
                ISingleValueCaseClauseOperation or IRelationalCaseClauseOperation =>
                    Reached(current.Parent.Parent is ISwitchCaseOperation section && Traces(section.Body)),
                IArgumentOperation argument => Passed(argument),
                ICoalesceOperation coalesce when ReferenceEquals(coalesce.WhenNull, current) =>
                    Reached(RecordedNullPath.Holds(Compilation, coalesce)),
                IRangeOperation range => Cut(range),
                IInterpolationOperation or INameOfOperation => LimitReach.NotABound,
                IReturnOperation or ISimpleAssignmentOperation or IVariableInitializerOperation =>
                    InTracedBranch(current) is { } traced ? Reached(traced) : LimitReach.NoMoment,
                _ => LimitReach.NoMoment,
            };
        }

        // Conversions, parentheses and arithmetic hand the same limit on.
        private static bool IsSameLimit(IOperation parent) =>
            parent is IConversionOperation or IParenthesizedOperation or IUnaryOperation { OperatorKind: not UnaryOperatorKind.Not }
            || (parent is IBinaryOperation binary && !IsComparison(binary.OperatorKind)
                && binary.OperatorKind is not (BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr));

        private static bool IsComparison(BinaryOperatorKind kind) =>
            kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
                or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;

        private LimitReach Compared(IBinaryOperation comparison, IOperation limit)
        {
            var kind = ReferenceEquals(comparison.RightOperand, limit) ? comparison.OperatorKind : Turned(comparison.OperatorKind);
            return Decided(comparison, kind);
        }

        private LimitReach Matched(IOperation pattern)
        {
            var kind = pattern is IRelationalPatternOperation relational ? relational.OperatorKind : BinaryOperatorKind.Equals;
            var current = pattern;
            while (current.Parent is IPatternOperation outer)
            {
                if (outer is INegatedPatternOperation)
                {
                    kind = Negated(kind);
                }

                current = outer;
            }

            return current.Parent switch
            {
                IIsPatternOperation test => Decided(test, kind),
                ISwitchExpressionArmOperation arm => Reached(Traces(ImmutableArray.Create(arm.Value))),
                IPatternCaseClauseOperation { Parent: ISwitchCaseOperation section } => Reached(Traces(section.Body)),
                _ => LimitReach.Silent,
            };
        }

        // The condition a test is part of, and the branch the limit's side of it takes. `kind` reads "value kind limit" when the test is true.
        private LimitReach Decided(IOperation test, BinaryOperatorKind kind)
        {
            var current = test;
            while (current.Parent is IConversionOperation or IParenthesizedOperation or IUnaryOperation { OperatorKind: UnaryOperatorKind.Not }
                or IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.And or BinaryOperatorKind.Or })
            {
                if (current.Parent is IUnaryOperation)
                {
                    kind = Negated(kind);
                }

                current = current.Parent;
            }

            return current.Parent switch
            {
                IConditionalOperation conditional when ReferenceEquals(conditional.Condition, current) => Reached(Sided(conditional, kind)),
                ISwitchExpressionArmOperation arm when ReferenceEquals(arm.Guard, current) => Reached(Traces(ImmutableArray.Create(arm.Value))),
                _ => LimitReach.Silent,
            };
        }

        private bool Sided(IConditionalOperation conditional, BinaryOperatorKind kind)
        {
            var whenTrue = TracesBranch(conditional, conditionIs: true);
            var whenFalse = TracesBranch(conditional, conditionIs: false);
            var trueDiverts = Diverts(conditional.WhenTrue);
            var falseDiverts = conditional.WhenFalse is { } other && Diverts(other);
            if (trueDiverts != falseDiverts)
            {
                return trueDiverts ? whenTrue : whenFalse;
            }

            return kind switch
            {
                BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual or BinaryOperatorKind.Equals => whenTrue,
                BinaryOperatorKind.NotEquals => whenFalse,
                _ => whenTrue && whenFalse,
            };
        }

        // A branch that leaves and hands out no computed work: what a guard does with the value it turns away.
        private static bool Diverts(IOperation branch)
        {
            var last = branch is IBlockOperation { Operations.IsEmpty: false } block ? block.Operations[^1] : branch;
            return ThrowExits.EndsInThrow(branch)
                || last is IBranchOperation
                || (last is IReturnOperation returned && (returned.ReturnedValue is not { } value || value.ConstantValue.HasValue));
        }

        // What runs when the condition has the given answer: its arm, or, where it has none and the other arm leaves, what follows.
        private bool TracesBranch(IConditionalOperation conditional, bool conditionIs)
        {
            if ((conditionIs ? conditional.WhenTrue : conditional.WhenFalse) is { } arm)
            {
                return Traces(ImmutableArray.Create(arm));
            }

            var statement = conditional.Parent is IExpressionStatementOperation expression ? expression : (IOperation)conditional;
            return Diverts(conditional.WhenTrue)
                && statement.Parent is IBlockOperation block
                && Traces(block.Operations.SkipWhile(other => !ReferenceEquals(other, statement)).Where(other => !ReferenceEquals(other, statement)).ToImmutableArray());
        }

        // Throws, logs, prints or counts: the trace column of a guard, with no untraced way out ahead of it.
        private bool Traces(ImmutableArray<IOperation> branch) =>
            !branch.IsEmpty
            && HasTrace(branch)
            && !branch.SelectMany(root => root.DescendantsAndSelf()).OfType<IConditionalOperation>().Any(LeavesUntraced);

        private bool HasTrace(ImmutableArray<IOperation> branch) =>
            TraceRule.IsTrace(SiteColumnRules.TraceOf(Compilation, GuardKind.Skip, branch, returnType: null, branchIsValue: false));

        private bool LeavesUntraced(IConditionalOperation inner) =>
            new[] { inner.WhenTrue, inner.WhenFalse }.Any(arm =>
                arm is not null
                && arm.DescendantsAndSelf().Any(node => node is IReturnOperation { Kind: OperationKind.Return } or IBranchOperation)
                && !HasTrace(ImmutableArray.Create(arm)));

        // A default handed out inside a branch or a catch: whether that same branch traces, or null outside any branch.
        private bool? InTracedBranch(IOperation value)
        {
            for (var current = value; current.Parent is { } parent; current = parent)
            {
                switch (parent)
                {
                    case IConditionalOperation conditional when !ReferenceEquals(conditional.Condition, current):
                        return Traces(ImmutableArray.Create(current));
                    case ICatchClauseOperation caught:
                        return Traces(ImmutableArray.Create<IOperation>(caught.Handler));
                    case ISwitchCaseOperation section:
                        return Traces(section.Body);
                    default:
                        break;
                }
            }

            return null;
        }

        // A limit handed to a call: a check that throws, or a cap.
        private LimitReach Passed(IArgumentOperation argument)
        {
            if (argument.Parent is IObjectCreationOperation { Type: { } created } && IsException(created))
            {
                return LimitReach.NotABound;
            }

            if (argument.Parent is not IInvocationOperation call)
            {
                return LimitReach.NoMoment;
            }

            var method = call.TargetMethod;
            if (WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentOutOfRangeException"))
            {
                return LimitReach.Traced;
            }

            if (CapSource(call, argument) is { } source)
            {
                return Reached(Capped(call, source, argument.Value, above: true));
            }

            return SiteColumnRules.IsLogging(Compilation, call, depth: 0) ? LimitReach.NotABound : LimitReach.NoMoment;
        }

        private static bool IsException(ITypeSymbol type)
        {
            for (ITypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (WellKnown.IsLibraryType(current, "System.Exception"))
                {
                    return true;
                }
            }

            return false;
        }

        // The sequence a call cuts to the argument's length, or null when the argument is no cap.
        private static IOperation? CapSource(IInvocationOperation call, IArgumentOperation argument)
        {
            var method = call.TargetMethod;
            var source = call.Instance ?? call.Arguments.FirstOrDefault(other => other.Parameter?.Ordinal == 0)?.Value;
            var takes = IsLinq(method) && method.Name is "Take" or "TakeLast" or "SkipLast" or "Chunk" && !ReferenceEquals(argument.Value, source);
            var cuts = argument.Parameter is { Name: "length" }
                && (method.ContainingType.SpecialType == SpecialType.System_String
                    || WellKnown.IsLibraryType(method.ContainingType, "System.MemoryExtensions", "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1"));
            return takes || cuts ? source : null;
        }

        private LimitReach Cut(IRangeOperation range) =>
            range.RightOperand is { } end
            && range.Parent is IArgumentOperation { Parent: IOperation access }
            && access.ChildOperations.FirstOrDefault() is { } source
                ? Reached(Capped(access, source, end, above: true))
                : LimitReach.NoMoment;

        private static bool IsLinq(IMethodSymbol method) =>
            WellKnown.IsLibraryType(method.ContainingType, "System.Linq.Enumerable", "System.Linq.Queryable", "System.Linq.AsyncEnumerable");

        // The source and what it was made from by calls that never make more items: a check on any of them bounds the source.
        private static IEnumerable<IOperation> Behind(IOperation source)
        {
            var current = ValidityTests.StripConversions(source) ?? source;
            yield return current;
            while (current is IInvocationOperation call && IsLinq(call.TargetMethod)
                && call.TargetMethod.Name is "Where" or "OrderBy" or "OrderByDescending" or "ThenBy" or "ThenByDescending" or "Select"
                    or "Distinct" or "DistinctBy" or "Reverse" or "ToList" or "ToArray" or "AsEnumerable" or "Skip" or "Take"
                && (call.Instance ?? call.Arguments.FirstOrDefault()?.Value) is { } from)
            {
                current = ValidityTests.StripConversions(from) ?? from;
                yield return current;
            }
        }

        // Every path to the cap passes a check that traces whenever the size (or value) is past the limit, and nothing changes it between.
        private bool Capped(IOperation cap, IOperation source, IOperation limit, bool above)
        {
            var sources = Behind(source).ToList();
            for (var current = cap; current.Parent is { } parent; current = parent)
            {
                if (parent is IBlockOperation block)
                {
                    var earlier = block.Operations.TakeWhile(other => !ReferenceEquals(other, current)).OfType<IConditionalOperation>();
                    if (earlier.Any(check => Covers(check, sources, limit, above) && Unchanged(sources, check, cap)))
                    {
                        return true;
                    }
                }
                else if (parent is IConditionalOperation around && !ReferenceEquals(around.Condition, current)
                    && Covers(around, sources, limit, above) && Unchanged(sources, around, cap))
                {
                    return true;
                }
            }

            return false;
        }

        private bool Covers(IConditionalOperation check, List<IOperation> sources, IOperation limit, bool above) =>
            sources.Any(source => Forced(check.Condition, source, limit, above) is { } answer && TracesBranch(check, answer));

        // The answer the condition has for every size (or value) past the limit, or null when they don't all give the same one.
        private static bool? Forced(IOperation condition, IOperation source, IOperation limit, bool above)
        {
            switch (ValidityTests.StripConversions(condition))
            {
                case IParenthesizedOperation parenthesized:
                    return Forced(parenthesized.Operand, source, limit, above);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return !Forced(not.Operand, source, limit, above);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.Or } or:
                    return Joined(Forced(or.LeftOperand, source, limit, above), Forced(or.RightOperand, source, limit, above), decides: true);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.And } and:
                    return Joined(Forced(and.LeftOperand, source, limit, above), Forced(and.RightOperand, source, limit, above), decides: false);
                case IBinaryOperation comparison when IsSizeOf(comparison.LeftOperand, source, above):
                    return PastLimit(comparison.OperatorKind, comparison.RightOperand, limit, above);
                case IBinaryOperation comparison when IsSizeOf(comparison.RightOperand, source, above):
                    return PastLimit(Turned(comparison.OperatorKind), comparison.LeftOperand, limit, above);
                case IIsPatternOperation test when IsSizeOf(test.Value, source, above):
                    return ForcedPattern(test.Pattern, limit, above);
                default:
                    return null;
            }
        }

        // `||` is decided by one true side and `&&` by one false side; with neither, both sides must be known.
        private static bool? Joined(bool? left, bool? right, bool decides) =>
            left == decides || right == decides ? decides : left is null || right is null ? null : !decides;

        private static bool? ForcedPattern(IPatternOperation pattern, IOperation limit, bool above) =>
            pattern switch
            {
                INegatedPatternOperation negated => !ForcedPattern(negated.Pattern, limit, above),
                IRelationalPatternOperation relational => PastLimit(relational.OperatorKind, relational.Value, limit, above),
                _ => null,
            };

        private static bool? PastLimit(BinaryOperatorKind kind, IOperation checkedAt, IOperation limit, bool above)
        {
            // Below a limit is above it with every number negated and every comparison turned.
            var turned = above ? kind : Turned(kind);
            if (ValueOf(checkedAt) is not { } k || ValueOf(limit) is not { } n)
            {
                // The same symbol: nothing is known about the two numbers but that they are equal.
                return !IsSame(checkedAt, limit) ? null : turned switch
                {
                    BinaryOperatorKind.GreaterThan or BinaryOperatorKind.NotEquals => true,
                    BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.Equals => false,
                    _ => null,
                };
            }

            var (at, bound) = above ? (k, n) : (-k, -n);
            var first = bound;
            if (limit.Type?.SpecialType is not (SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal))
            {
                // The first whole number past the limit.
                first++;
            }

            return turned switch
            {
                BinaryOperatorKind.GreaterThan when at <= bound => true,
                BinaryOperatorKind.GreaterThanOrEqual when at <= first => true,
                BinaryOperatorKind.LessThanOrEqual when at <= bound => false,
                BinaryOperatorKind.LessThan when at <= first => false,
                BinaryOperatorKind.NotEquals when at <= bound => true,
                BinaryOperatorKind.Equals when at <= bound => false,
                _ => null,
            };
        }

        private static decimal? ValueOf(IOperation operation) =>
            operation.ConstantValue.Value switch
            {
                sbyte or byte or short or ushort or int or uint or long or ulong or decimal => Convert.ToDecimal(operation.ConstantValue.Value, System.Globalization.CultureInfo.InvariantCulture),
                double wide when Math.Abs(wide) < (double)decimal.MaxValue => (decimal)wide,
                float narrow when Math.Abs(narrow) < (float)decimal.MaxValue => (decimal)narrow,
                _ => null,
            };

        private static BinaryOperatorKind Turned(BinaryOperatorKind kind) =>
            kind switch
            {
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThan,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThanOrEqual,
                _ => kind,
            };

        private static BinaryOperatorKind Negated(BinaryOperatorKind kind) =>
            kind switch
            {
                BinaryOperatorKind.LessThan => BinaryOperatorKind.GreaterThanOrEqual,
                BinaryOperatorKind.GreaterThanOrEqual => BinaryOperatorKind.LessThan,
                BinaryOperatorKind.GreaterThan => BinaryOperatorKind.LessThanOrEqual,
                BinaryOperatorKind.LessThanOrEqual => BinaryOperatorKind.GreaterThan,
                BinaryOperatorKind.Equals => BinaryOperatorKind.NotEquals,
                BinaryOperatorKind.NotEquals => BinaryOperatorKind.Equals,
                _ => kind,
            };

        // For a cap the operand is the source's count or length; for a value held to a bound it is the value itself.
        private static bool IsSizeOf(IOperation operand, IOperation source, bool above)
        {
            var stripped = ValidityTests.StripConversions(operand);
            return stripped switch
            {
                IPropertyReferenceOperation { Property.Name: "Count" or "Length" or "LongLength", Instance: { } counted } => IsSame(counted, source),
                IInvocationOperation call when IsLinq(call.TargetMethod) && call.TargetMethod.Name is "Count" or "LongCount" =>
                    call.Arguments.Length == call.TargetMethod.Parameters.Length && call.Arguments is [{ Value: var counted }] && IsSame(counted, source),
                _ => above && stripped is not null && Literals.IsQuantityType(stripped.Type) && IsSame(stripped, source),
            };
        }

        // The same local, parameter, or member of the same instance.
        private static bool IsSame(IOperation left, IOperation right) =>
            (ValidityTests.StripConversions(left), ValidityTests.StripConversions(right)) switch
            {
                (ILocalReferenceOperation a, ILocalReferenceOperation b) => SymbolEqualityComparer.Default.Equals(a.Local, b.Local),
                (IParameterReferenceOperation a, IParameterReferenceOperation b) => SymbolEqualityComparer.Default.Equals(a.Parameter, b.Parameter),
                (IInstanceReferenceOperation, IInstanceReferenceOperation) => true,
                (IMemberReferenceOperation a, IMemberReferenceOperation b) =>
                    a is IFieldReferenceOperation or IPropertyReferenceOperation
                    && SymbolEqualityComparer.Default.Equals(a.Member, b.Member)
                    && (a.Instance is null ? b.Instance is null : b.Instance is not null && IsSame(a.Instance, b.Instance)),
                _ => false,
            };

        // Nothing between the check and the cap writes a source, takes it by reference, or may change its length.
        private bool Unchanged(List<IOperation> sources, IConditionalOperation check, IOperation cap)
        {
            var from = cap.Syntax.Ancestors().Contains(check.Syntax) ? check.Condition.Syntax.Span.End : check.Syntax.Span.End;
            var to = cap.Syntax.SpanStart;
            var root = cap;
            while (root.Parent is { } up)
            {
                // A cap inside a loop runs again after what the rest of the loop does.
                // A foreach reads its collection once.
                if (up is ILoopOperation loop && loop.Syntax.SpanStart >= from
                    && !(loop is IForEachLoopOperation each && each.Collection.Syntax.Span.Contains(cap.Syntax.Span)))
                {
                    to = Math.Max(to, loop.Syntax.Span.End);
                }

                root = up;
            }

            return !root.DescendantsAndSelf()
                .Where(node => node.Syntax.SpanStart >= from && node.Syntax.SpanStart < to && !cap.Syntax.Span.Contains(node.Syntax.Span))
                .Any(node => sources.Any(source => Changes(node, source)));
        }

        private bool Changes(IOperation node, IOperation source)
        {
            switch (node)
            {
                case IAssignmentOperation assignment:
                    return Reaches(source, assignment.Target);
                case IIncrementOrDecrementOperation step:
                    return Reaches(source, step.Target);
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } passed:
                    return Reaches(source, passed.Value);
                case IInvocationOperation call:
                    var method = call.TargetMethod;
                    if (IsLinq(method) || method.ContainingType.SpecialType == SpecialType.System_String
                        || SiteColumnRules.IsLogging(Compilation, call, depth: 0) || _state.Facts.NeverChangesALength(method))
                    {
                        return false;
                    }

                    // A member may be reached by any code; a local or a parameter only by a call that is given it.
                    return source is IMemberReferenceOperation
                        || (call.Instance is { } instance && Reaches(source, instance))
                        || call.Arguments.Any(argument => Reaches(source, argument.Value));
                default:
                    return false;
            }
        }

        // The written or passed expression is the source or something the source is reached through.
        private static bool Reaches(IOperation source, IOperation target)
        {
            for (IOperation? current = source; current is not null and not IInstanceReferenceOperation; current = (current as IMemberReferenceOperation)?.Instance)
            {
                if (IsSame(current, target))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
