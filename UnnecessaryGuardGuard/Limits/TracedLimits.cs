using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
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
    internal sealed partial class TracedLimits
    {
        private readonly UggCompilationState _state;
        private readonly Dictionary<ISymbol, LimitReach> _symbols = new(SymbolEqualityComparer.Default);

        // Its own instance: asking about one use must not add to what the report's instance has found bound.
        private readonly BoundUse _boundUse;

        private readonly LimitsStore _store;

        // What the code does around a condition is the same for every limit in it, so each is read once.
        private readonly Dictionary<(IConditionalOperation Conditional, bool Side), bool> _tracedSides = new();
        private readonly Dictionary<(IConditionalOperation Conditional, bool Side), bool> _carriedSides = new();
        private readonly Dictionary<ILoopOperation, bool> _tracedEnds = new();
        private readonly Dictionary<IOperation, bool> _tracedBranches = new();
        private readonly Dictionary<IOperation, ImmutableArray<IOperation>> _steppers = new();

        // In the order written, with where each starts.
        private readonly Dictionary<IOperation, (ImmutableArray<IOperation> Nodes, ImmutableArray<int> Starts)> _changers = new();

        public TracedLimits(UggCompilationState state, LimitsStore store)
        {
            _state = state;
            _store = store;
            _boundUse = new BoundUse(state.Compilation, state.GetSemanticModel);
        }

        private Compilation Compilation => _state.Compilation;

        /// <summary>The limit written at <paramref name="at"/>, or of every use of the constant declared there.</summary>
        /// <param name="at">Where the limit is written.</param>
        /// <param name="anyPlace">For a comparison that may name a kind or a state: it says when something applies and no moment
        /// reaches it, so its condition's traced exit covers it wherever it stands in that condition.</param>
        public LimitReach Of(Location at, bool anyPlace = false)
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
            return operation is null ? LimitReach.NoMoment : UseOf(operation, anyPlace);
        }

        /// <summary>The limit that <paramref name="holder"/> keeps or returns: what the code does at the uses of it that bound.</summary>
        public LimitReach OfHeld(ISymbol holder) => OfBoundUses(holder);

        private static ISymbol? ConstantDeclaredAt(SyntaxNode node, SemanticModel model)
        {
            // The finding of a constant stands on its name, which is the declarator itself; a literal further in is its own use.
            var declarator = node as VariableDeclaratorSyntax;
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
            foreach (var (use, name, model) in UsesOf(key))
            {
                var found = UseOf(use);

                // A use with no moment that would give no finding by itself (an argument, a factor) says nothing about the limit.
                if (found == LimitReach.NoMoment && !_boundUse.Bounds(name, model) && !IsInBoundPosition(name))
                {
                    continue;
                }

                reach = found > reach ? found : reach;
            }

            return _symbols[key] = reach;
        }

        private bool IsInBoundPosition(SyntaxNode use) =>
            _store.BoundValues.Any(value => value.SyntaxTree == use.SyntaxTree && value.Span.Contains(use.Span));

        private IEnumerable<(IOperation Use, SimpleNameSyntax Name, SemanticModel Model)> UsesOf(ISymbol symbol)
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
                    // A method's value is used where it is called.
                    if (symbol is IMethodSymbol && node.Parent is InvocationExpressionSyntax call && ReferenceEquals(call.Expression, node))
                    {
                        node = call;
                    }

                    if (model.GetOperation(node) is { } use)
                    {
                        yield return (use, name, model);
                    }
                }
            }
        }

        private static LimitReach Reached(bool traced) => traced ? LimitReach.Traced : LimitReach.Silent;

        // What the code around a limit does with it.
        private LimitReach UseOf(IOperation operation, bool anyPlace = false)
        {
            if (operation is IInvocationOperation fallback && Literals.IsParameterlessGetValueOrDefault(fallback) && fallback.Instance is { } receiver)
            {
                return Reached(RecordedNullPath.Holds(Compilation, fallback, receiver, onTheNullSide: true));
            }

            var current = operation;
            while (current.Parent is { } parent && IsSameLimit(parent))
            {
                current = parent;
            }

            return current.Parent switch
            {
                IAssignmentOperation write when ReferenceEquals(write.Target, current) => LimitReach.NotABound,
                IBinaryOperation comparison when IsComparison(comparison.OperatorKind) => Compared(comparison, current, anyPlace),
                IRelationalPatternOperation or IConstantPatternOperation or INegatedPatternOperation or IBinaryPatternOperation => Matched(current.Parent, anyPlace),
                ISingleValueCaseClauseOperation or IRelationalCaseClauseOperation =>
                    Reached(current.Parent.Parent is ISwitchCaseOperation section && Traces(section.Body)),
                IArgumentOperation argument => Passed(argument),
                ICoalesceOperation coalesce when ReferenceEquals(coalesce.WhenNull, current) =>
                    Reached(RecordedNullPath.Holds(Compilation, coalesce, coalesce.Value, onTheNullSide: true)),
                IRangeOperation range => Cut(range),
                IInterpolationOperation or INameOfOperation => LimitReach.NotABound,
                ISimpleAssignmentOperation { Target: IPropertyReferenceOperation written } when ThrowingTimeouts.Is(written.Property) =>
                    LimitReach.Traced,
                ISimpleAssignmentOperation assignment => Held(current, assignment.Target),
                IParameterInitializerOperation { Parameter: { } parameter } => OfBoundUses(parameter),
                ISymbolInitializerOperation initializer => Initialized(current, initializer),
                IReturnOperation => InTracedBranch(current) is { } traced ? Reached(traced) : LimitReach.NoMoment,
                _ => LimitReach.NoMoment,
            };
        }

        // A value put into a variable or member: a default taken in a traced branch, and otherwise what its uses there do with it.
        private LimitReach Held(IOperation value, IOperation target) =>
            InTracedBranch(value) is { } traced ? Reached(traced)
            : target switch
            {
                ILocalReferenceOperation local => OfBoundUses(local.Local),
                IMemberReferenceOperation member => OfBoundUses(member.Member),
                IParameterReferenceOperation parameter => OfBoundUses(parameter.Parameter),
                _ => LimitReach.NoMoment,
            };

        private LimitReach Initialized(IOperation value, ISymbolInitializerOperation initializer)
        {
            ISymbol? symbol = initializer switch
            {
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => declarator.Symbol,
                IFieldInitializerOperation field => field.InitializedFields.FirstOrDefault(),
                IPropertyInitializerOperation property => property.InitializedProperties.FirstOrDefault(),
                _ => null,
            };
            return InTracedBranch(value) is { } traced ? Reached(traced) : symbol is null ? LimitReach.NoMoment : OfBoundUses(symbol);
        }

        // What the bound uses of a parameter, variable or member do with the value it holds; with none it has no moment.
        private LimitReach OfBoundUses(ISymbol symbol)
        {
            var reach = OfAllUses(symbol);
            return reach == LimitReach.NotABound ? LimitReach.NoMoment : reach;
        }

        // Conversions, parentheses and arithmetic hand the same limit on.
        private static bool IsSameLimit(IOperation parent) =>
            parent is IConversionOperation or IParenthesizedOperation or IUnaryOperation { OperatorKind: not UnaryOperatorKind.Not }
            || (parent is IBinaryOperation binary && !IsComparison(binary.OperatorKind)
                && binary.OperatorKind is not (BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr));

        private static bool IsComparison(BinaryOperatorKind kind) =>
            kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual
                or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;

        private LimitReach Compared(IBinaryOperation comparison, IOperation limit, bool anyPlace)
        {
            var limitOnTheRight = ReferenceEquals(comparison.RightOperand, limit);
            var kind = limitOnTheRight ? comparison.OperatorKind : Turned(comparison.OperatorKind);
            return Decided(comparison, kind, limitOnTheRight ? comparison.LeftOperand : comparison.RightOperand, anyPlace);
        }

        private LimitReach Matched(IOperation pattern, bool anyPlace)
        {
            var kind = pattern is IRelationalPatternOperation relational ? relational.OperatorKind : BinaryOperatorKind.Equals;
            var current = pattern;
            // A property's pattern is part of the pattern around it.
            while (current.Parent is IPatternOperation or IPropertySubpatternOperation)
            {
                var outer = current.Parent;
                if (outer is INegatedPatternOperation)
                {
                    kind = Negated(kind);
                }

                current = outer;
            }

            return current.Parent switch
            {
                IIsPatternOperation test => Decided(test, kind, test.Value, anyPlace, PastOf(pattern, test)),
                ISwitchExpressionArmOperation arm => Reached(ArmPatternTraces(arm, kind, PastOf(pattern, arm))),
                IPatternCaseClauseOperation { Parent: ISwitchCaseOperation section } => Reached(Traces(section.Body)),
                _ => LimitReach.Silent,
            };
        }

        private bool ArmPatternTraces(ISwitchExpressionArmOperation arm, BinaryOperatorKind kind, bool? past) =>
            Traces(ImmutableArray.Create(arm.Value))
            || (arm.Parent is ISwitchExpressionOperation choice
                && choice.Arms.Any(other => other is { Guard: null, Pattern: IDiscardPatternOperation }
                    && OtherIsPast(arm.Value, other.Value, kind, past)
                    && Traces(ImmutableArray.Create(other.Value))))
            || Tells(arm, new Signal(Sign.Answer));

        // Whether the arm for all else is the side past the limit of a bound's own arm. Where the pattern doesn't say, as for a
        // condition: the side that refuses, by a throw or a fixed value, and else the side above the bound.
        private static bool OtherIsPast(IOperation own, IOperation other, BinaryOperatorKind kind, bool? past)
        {
            if (past is { } ownIsPast)
            {
                return !ownIsPast;
            }

            if (kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals)
            {
                return true;
            }

            return Refuses(own) != Refuses(other)
                ? Refuses(other)
                : kind is not (BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual);
        }

        private static bool Refuses(IOperation value) => value.ConstantValue.HasValue || EndsInThrow(value);

        // The condition a test is part of, and the branch the limit's side of it takes. `kind` reads "value kind limit" when the test is true.
        private LimitReach Decided(IOperation test, BinaryOperatorKind kind, IOperation compared, bool anyPlace, bool? past = null)
        {
            var (current, asked, sufficient, necessary) = ConditionOf(test, kind);
            (sufficient, necessary) = (sufficient || anyPlace, necessary || anyPlace);
            // A part of a condition that throws takes part in a refusal (PatternResearcher PR-8b), whatever is asked after it.
            sufficient |= current.Parent is IConditionalOperation refusing && ReferenceEquals(refusing.Condition, current) && EndsInThrow(refusing.WhenTrue);
            return current.Parent switch
            {
                IConditionalOperation conditional when ReferenceEquals(conditional.Condition, current) =>
                    Sided(conditional, asked, compared, sufficient, necessary)
                        || CarriesPast(conditional, past, asked, compared)
                        ? LimitReach.Traced : ChoosesAComputation(conditional) ? LimitReach.NoMoment : LimitReach.Silent,
                IWhileLoopOperation loop when ReferenceEquals(loop.Condition, current) => Reached((anyPlace || ReferenceEquals(test, current)) && EndsTraced(loop)),
                IForLoopOperation loop when ReferenceEquals(loop.Condition, current) => Reached((anyPlace || ReferenceEquals(test, current)) && EndsTraced(loop)),
                ISwitchExpressionArmOperation arm when ReferenceEquals(arm.Guard, current) => Reached(GuardTells(arm, past)),
                // The result travels first: handed on, returned or kept.
                _ => Reached(Tells(current, new Signal(Sign.Answer, past, asked))),
            };
        }

        // What an arm hands on says that the limit was passed, unless it is the arm that runs while there is still room.
        private bool CarriesPast(IConditionalOperation conditional, bool? past, BinaryOperatorKind kind, IOperation compared)
        {
            var arm = ArmOf(conditional, past);
            return Carries(conditional, arm) && !(arm && IsBelow(kind) && UsesTheRoom(conditional.WhenTrue, compared));
        }

        // Climbs from a test to the condition it is part of. "Sufficient": the limit's side makes the condition true. "Necessary": a true
        // condition means the limit's side. What is asked before the test says when it is asked at all and changes neither; what is asked
        // after it can still let the limit pass, so a test on the left of && is not sufficient and one on the left of || is not necessary.
        private static (IOperation Condition, BinaryOperatorKind Kind, bool Sufficient, bool Necessary) ConditionOf(IOperation test, BinaryOperatorKind kind)
        {
            var current = test;
            var (sufficient, necessary) = (true, true);
            while (true)
            {
                if (QuantifierOver(current) is { } asked)
                {
                    current = asked;
                    continue;
                }

                switch (current.Parent)
                {
                    case IConversionOperation or IParenthesizedOperation:
                        break;
                    case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not }:
                        kind = Negated(kind);
                        (sufficient, necessary) = (necessary, sufficient);
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.And } both:
                        sufficient &= !ReferenceEquals(both.LeftOperand, current);
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr or BinaryOperatorKind.Or } either:
                        necessary &= !ReferenceEquals(either.LeftOperand, current);
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } boolEq
                        when boolEq.LeftOperand.Type?.SpecialType == SpecialType.System_Boolean
                            && boolEq.RightOperand.Type?.SpecialType == SpecialType.System_Boolean:
                        sufficient = false;
                        necessary = false;
                        break;
                    // An arm of a `?:` that is itself the condition.
                    case IConditionalOperation { Type.SpecialType: SpecialType.System_Boolean } choice when !ReferenceEquals(choice.Condition, current):
                        break;
                    default:
                        return (current, kind, sufficient, necessary);
                }

                current = current.Parent;
            }
        }

        // The call that asks whether some or every item passes the predicate whose result `test` is: its answer is the test's.
        private static IInvocationOperation? QuantifierOver(IOperation test) =>
            test.Parent is IReturnOperation { Parent: IBlockOperation { Parent: IAnonymousFunctionOperation { Parent: IDelegateCreationOperation { Parent: IArgumentOperation { Parent: IInvocationOperation call } } } } }
            && ((call.TargetMethod.Name is "Any" or "All" && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Linq.Enumerable"))
                || (call.TargetMethod.Name is "Exists" or "TrueForAll"
                    && WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.Array", "System.Collections.Generic.List`1")))
                ? call
                : AskedOfKept(test);

        // `source.Where(x => ..).Any()`: Where keeps the items that pass and Any asks whether one was kept.
        private static IInvocationOperation? AskedOfKept(IOperation test) =>
            test.Parent is IReturnOperation { Parent: IBlockOperation { Parent: IAnonymousFunctionOperation { Parent: IDelegateCreationOperation { Parent: IArgumentOperation { Parent: IInvocationOperation filter } } } } }
            && IsEnumerable(filter.TargetMethod, "Where")
            && filter.Parent is IArgumentOperation { Parent: IInvocationOperation { Arguments.Length: 1 } any }
            && IsEnumerable(any.TargetMethod, "Any")
                ? any
                : null;

        private static bool IsEnumerable(IMethodSymbol method, string name) =>
            string.Equals(method.Name, name, StringComparison.Ordinal) && WellKnown.IsLibraryType(method.ContainingType, "System.Linq.Enumerable");

        // The statement after the loop says that the bound was reached only when the loop can also leave before it and not come past that
        // statement: a return in the body, and no jump that lands on it. It then has to throw, log or print.
        private bool EndsTraced(ILoopOperation loop) =>
            _tracedEnds.TryGetValue(loop, out var known) ? known : _tracedEnds[loop] = ReadsTracedEnd(loop);

        private bool ReadsTracedEnd(ILoopOperation loop) =>
            !loop.Body.DescendantsAndSelf().OfType<IBranchOperation>().Any(jump => jump.BranchKind != BranchKind.Continue && Leaves(jump, loop))
            && loop.Body.DescendantsAndSelf().OfType<IReturnOperation>().Any(left => ReturnsFrom(left, loop))
            && TracedExit.NextStatementTraces(Compilation, loop);

        // A jump that lands past this loop: not the `break` of a loop or switch inside it.
        private static bool Leaves(IBranchOperation jump, ILoopOperation loop)
        {
            for (var current = jump.Parent; current is not null && !ReferenceEquals(current, loop); current = current.Parent)
            {
                if (jump.BranchKind == BranchKind.Break && current is ILoopOperation or ISwitchOperation && jump.Syntax is BreakStatementSyntax)
                {
                    return false;
                }
            }

            return true;
        }

        // A return of the method the loop stands in, not of a lambda or local function inside the loop.
        private static bool ReturnsFrom(IReturnOperation left, ILoopOperation loop)
        {
            if (left.Kind != OperationKind.Return)
            {
                return false;
            }

            for (var current = left.Parent; current is not null && !ReferenceEquals(current, loop); current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return false;
                }
            }

            return true;
        }

        // `kind` reads "compared kind limit" when the condition's test is true.
        private bool Sided(IConditionalOperation conditional, BinaryOperatorKind kind, IOperation compared, bool sufficient, bool necessary)
        {
            var whenTrue = sufficient && TracesBranch(conditional, conditionIs: true);
            var whenFalse = necessary && TracesBranch(conditional, conditionIs: false);
            var below = kind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual;
            var above = kind is BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;

            // A value the code steps reaches the limit on the side it steps towards, whatever the other side does.
            var (up, down) = Steps(compared);
            if (up || down)
            {
                var reachedWhenTrue = kind == BinaryOperatorKind.Equals || (up && above) || (down && below);
                var reachedWhenFalse = kind == BinaryOperatorKind.NotEquals || (up && below) || (down && above);
                return (reachedWhenTrue || reachedWhenFalse)
                    && (!reachedWhenTrue || whenTrue)
                    && (!reachedWhenFalse || whenFalse);
            }

            // Under a bound, a branch that only records it (and may put the value right) leaves nothing else to depend on the number.
            if (below && conditional.WhenFalse is null && OnlyRecords(conditional.WhenTrue, compared))
            {
                return whenTrue;
            }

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
                // With an arm for each answer, the one past "below" or "at most" is the false one.
                BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual when conditional.WhenFalse is not null => whenFalse,
                _ => whenTrue && whenFalse,
            };
        }

        // Both answers hand out a computed result: the number picks which computation runs, and no moment reaches it.
        private static bool ChoosesAComputation(IConditionalOperation conditional)
        {
            var otherwise = conditional.WhenFalse;
            if (otherwise is null)
            {
                var statement = conditional.Parent is IExpressionStatementOperation expression ? expression : (IOperation)conditional;
                otherwise = statement.Parent is IBlockOperation block ? block.Operations.LastOrDefault() : null;
            }

            return ReturnsAComputation(conditional.WhenTrue) && otherwise is not null && ReturnsAComputation(otherwise);
        }

        private static bool ReturnsAComputation(IOperation branch) =>
            LastOf(branch) is IReturnOperation { ReturnedValue: { ConstantValue.HasValue: false } };

        // Whether the member the value belongs to counts it up or down.
        private (bool Up, bool Down) Steps(IOperation compared)
        {
            var value = ValidityTests.StripConversions(compared) ?? compared;
            if (value is IIncrementOrDecrementOperation stepped)
            {
                return (stepped.Kind == OperationKind.Increment, stepped.Kind == OperationKind.Decrement);
            }

            if (value is not (ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation or IPropertyReferenceOperation))
            {
                return (false, false);
            }

            var nodes = SteppersIn(RootOf(compared));
            bool Counted(OperationKind step, BinaryOperatorKind compound) => nodes.Any(node =>
                (node is IIncrementOrDecrementOperation one && one.Kind == step && IsSame(one.Target, value))
                || (node is ICompoundAssignmentOperation by && by.OperatorKind == compound && IsSame(by.Target, value) && Repeats(by)));
            return (Counted(OperationKind.Increment, BinaryOperatorKind.Add), Counted(OperationKind.Decrement, BinaryOperatorKind.Subtract));
        }

        // Everything under the root that steps a value, read once for all the values compared there.
        private ImmutableArray<IOperation> SteppersIn(IOperation root)
        {
            if (!_steppers.TryGetValue(root, out var found))
            {
                found = root.DescendantsAndSelf()
                    .Where(node =>
                    {
                        WalkMeter.Reading?.Invoke(node);
                        return node is IIncrementOrDecrementOperation or ICompoundAssignmentOperation;
                    })
                    .ToImmutableArray();
                _steppers[root] = found;
            }

            return found;
        }

        // `x += y` counts where the step is a fixed number or comes again in a loop. A single sum of two values of unknown sign
        // takes x either way, so it steps towards no side.
        private static bool Repeats(ICompoundAssignmentOperation step)
        {
            if (step.Value.ConstantValue.HasValue)
            {
                return true;
            }

            for (IOperation? parent = step.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is ILoopOperation)
                {
                    return true;
                }
            }

            return false;
        }

        private static IOperation RootOf(IOperation operation)
        {
            var root = operation;
            while (root.Parent is { } up)
            {
                root = up;
            }

            return root;
        }

        // Every statement is a log or a write of the compared value.
        private bool OnlyRecords(IOperation branch, IOperation compared) =>
            (branch is IBlockOperation block ? block.Operations : ImmutableArray.Create(branch)).All(statement =>
                statement is IExpressionStatementOperation expression
                && expression.Operation switch
                {
                    IInvocationOperation call => SiteColumnRules.IsLogging(Compilation, call),
                    IAssignmentOperation write => IsSame(write.Target, compared),
                    _ => false,
                });

        // A conditional throw expression can be wrapped in a conversion to the ternary's result type.
        private static bool EndsInThrow(IOperation? branch) =>
            ThrowExits.EndsInThrow(ValidityTests.StripConversions(branch) ?? branch);

        // A branch that leaves and hands out no computed work: what a guard does with the value it turns away.
        private static bool Diverts(IOperation branch) =>
            EndsInThrow(branch)
            || LastOf(branch) is IBranchOperation
            || (LastOf(branch) is IReturnOperation returned && (returned.ReturnedValue is not { } value || value.ConstantValue.HasValue));

        private static IOperation LastOf(IOperation branch) =>
            branch is IBlockOperation { Operations.IsEmpty: false } block ? block.Operations[^1] : branch;

        // What runs when the condition has the given answer: its arm, or, where it has none and the other arm leaves, what follows.
        private bool TracesBranch(IConditionalOperation conditional, bool conditionIs) =>
            _tracedSides.TryGetValue((conditional, conditionIs), out var known)
                ? known
                : _tracedSides[(conditional, conditionIs)] = ReadsTracedBranch(conditional, conditionIs);

        private bool ReadsTracedBranch(IConditionalOperation conditional, bool conditionIs)
        {
            WalkMeter.Reading?.Invoke(conditional);
            if ((conditionIs ? conditional.WhenTrue : conditional.WhenFalse) is { } arm)
            {
                return Traces(ImmutableArray.Create(conditionIs ? PastRepeats(conditional, arm) : arm));
            }

            var statement = conditional.Parent is IExpressionStatementOperation expression ? expression : (IOperation)conditional;
            return (EndsInThrow(conditional.WhenTrue) || LastOf(conditional.WhenTrue) is IBranchOperation or IReturnOperation)
                && statement.Parent is IBlockOperation block
                && Traces(block.Operations.SkipWhile(other => !ReferenceEquals(other, statement)).Where(other => !ReferenceEquals(other, statement)).ToImmutableArray());
        }

        // An arm that only asks the same question again runs what that inner test runs.
        private static IOperation PastRepeats(IConditionalOperation outer, IOperation arm)
        {
            // UGG override: UGG7001
            // Why: a block of one statement is that statement; with more, the arm does more than ask again.
            while ((arm is IBlockOperation { Operations.Length: 1 } block ? block.Operations[0] : arm) is IConditionalOperation { WhenFalse: null } inner
                && AsksTheSame(outer.Condition, inner.Condition))
            {
                arm = inner.WhenTrue;
            }

            return arm;
        }

        // The same expression, with nothing in it that can answer differently the second time.
        private static bool AsksTheSame(IOperation first, IOperation second) =>
            SyntaxFactory.AreEquivalent(first.Syntax, second.Syntax)
            && !first.DescendantsAndSelf().Any(node => node is IInvocationOperation or IAssignmentOperation or IIncrementOrDecrementOperation or IAwaitOperation);

        // Throws, logs, prints or counts: the trace column of a guard, with no untraced way out ahead of it.
        private bool Traces(ImmutableArray<IOperation> branch) =>
            !branch.IsEmpty
            && HasTrace(branch)
            && !branch.SelectMany(root => root.DescendantsAndSelf()).OfType<IConditionalOperation>().Any(LeavesUntraced);

        private bool HasTrace(ImmutableArray<IOperation> branch) =>
            TraceRule.IsTrace(SiteColumnRules.TraceOf(Compilation, GuardKind.Skip, branch, returnType: null, branchIsValue: false))
            || CountsOnEveryPath(branch);

        // As for a log: every path through the statements counts. A lambda, and a loop that may not run, count nothing.
        private bool CountsOnEveryPath(ImmutableArray<IOperation> statements)
        {
            foreach (var statement in statements)
            {
                if (Counts(statement))
                {
                    return true;
                }

                if (statement.DescendantsAndSelf().Any(node => node is IReturnOperation { Kind: OperationKind.Return } or IBranchOperation))
                {
                    return false;
                }
            }

            return false;
        }

        private bool Counts(IOperation statement) =>
            statement switch
            {
                IExpressionStatementOperation expression => CountsIntoARecordedLocal(expression.Operation),
                IBlockOperation block => CountsOnEveryPath(block.Operations),
                IConditionalOperation { WhenFalse: { } otherwise } conditional => Counts(conditional.WhenTrue) && Counts(otherwise),
                _ => CountsIntoARecordedLocal(statement),
            };

        // A count in a local is a record where the count is said on every path after it: the same answer a guard's count gets.
        private bool CountsIntoARecordedLocal(IOperation node)
        {
            var target = node switch
            {
                IIncrementOrDecrementOperation one => one.Target,
                ICompoundAssignmentOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } by => by.Target,
                _ => null,
            };
            return target is ILocalReferenceOperation local && RecordedCounter.Holds(Compilation, node, local.Local);
        }

        private bool LeavesUntraced(IConditionalOperation inner) =>
            new[] { inner.WhenTrue, inner.WhenFalse }.Any(arm =>
                arm is not null
                && arm.DescendantsAndSelf().Any(node => node is IReturnOperation { Kind: OperationKind.Return } or IBranchOperation)
                && !HasTrace(ImmutableArray.Create(arm)));

        // One read for all the limits of a branch.
        private bool TracesWithin(IOperation branch, ImmutableArray<IOperation> statements) =>
            _tracedBranches.TryGetValue(branch, out var known) ? known : _tracedBranches[branch] = Traces(statements);

        // A default handed out inside a branch or a catch: whether that same branch traces, or null outside any branch.
        private bool? InTracedBranch(IOperation value)
        {
            for (var current = value; current.Parent is { } parent; current = parent)
            {
                switch (parent)
                {
                    case IConditionalOperation conditional when !ReferenceEquals(conditional.Condition, current):
                        return TracesWithin(current, ImmutableArray.Create(current));
                    case ICatchClauseOperation caught:
                        return TracesWithin(caught, ImmutableArray.Create<IOperation>(caught.Handler));
                    case ISwitchCaseOperation section:
                        return TracesWithin(section, section.Body);
                    default:
                        break;
                }
            }

            return null;
        }

        // A limit handed to a call: a check that throws, a cap, a clamp, or a parameter that holds it.
        private LimitReach Passed(IArgumentOperation argument) =>
            argument.Parent switch
            {
                IInvocationOperation invoked => PassedTo(argument, invoked.TargetMethod),
                IObjectCreationOperation { Constructor: { } constructor } => PassedTo(argument, constructor),
                _ => LimitReach.NoMoment,
            };

        private LimitReach PassedTo(IArgumentOperation argument, IMethodSymbol method)
        {
            if (argument.Parent is IObjectCreationOperation && IsException(method.ContainingType))
            {
                return LimitReach.NotABound;
            }

            // A Take that loses nothing limits nothing: what its count is compared with is judged on its own.
            if (argument.Parent is IInvocationOperation taking && TakenCounts.LosesNothing(taking))
            {
                return LimitReach.NotABound;
            }

            if (!method.DeclarationsIn(_state.Compilation).IsEmpty)
            {
                return argument.Parameter is { } held ? OfBoundUses(held.OriginalDefinition) : LimitReach.NoMoment;
            }

            if (argument.Parameter is { } taken && ThrowingTimeouts.Takes(method, taken))
            {
                return LimitReach.Traced;
            }

            if (argument.Parent is IObjectCreationOperation window && BoundPositions.CutOfArray(window) is { } cut && ReferenceEquals(argument.Value, cut.Length))
            {
                return Reached(Capped(window, cut.Array, cut.Length, above: true));
            }

            // A TimeSpan made from the limit hands it on to whatever takes the TimeSpan.
            if (WellKnown.IsLibraryType(method.ContainingType, "System.TimeSpan") && argument.Parent is { } made)
            {
                return UseOf(made);
            }

            return argument.Parent is IInvocationOperation call ? PassedToLibrary(call, argument) : LimitReach.NoMoment;
        }

        private LimitReach PassedToLibrary(IInvocationOperation call, IArgumentOperation argument)
        {
            var type = call.TargetMethod.ContainingType;
            if (WellKnown.IsLibraryType(type, "System.ArgumentOutOfRangeException"))
            {
                return LimitReach.Traced;
            }

            if (CapSource(call, argument) is { } source)
            {
                return Reached(Capped(call, source, argument.Value, above: true));
            }

            if (WellKnown.IsLibraryType(type, "System.Math"))
            {
                return Clamped(call, argument);
            }

            // The default of a configuration read bounds what the read value bounds.
            if (WellKnown.IsLibraryType(type, "Microsoft.Extensions.Configuration.ConfigurationBinder"))
            {
                return UseOf(call);
            }

            if (argument.Parameter is { } wait && ThrowingTimeouts.AnswersFalse(call.TargetMethod, wait))
            {
                return Answered(call);
            }

            return SiteColumnRules.IsLogging(Compilation, call) ? LimitReach.NotABound : LimitReach.NoMoment;
        }

        // A wait that answers false is traced when the code under that answer throws, logs or prints.
        private LimitReach Answered(IOperation wait)
        {
            var negated = false;
            var current = wait;
            while (current.Parent is IParenthesizedOperation or IConversionOperation or IUnaryOperation { OperatorKind: UnaryOperatorKind.Not })
            {
                negated ^= current.Parent is IUnaryOperation;
                current = current.Parent;
            }

            return current.Parent is IConditionalOperation conditional && ReferenceEquals(conditional.Condition, current)
                && TracesBranch(conditional, conditionIs: negated)
                    ? LimitReach.Traced
                    : LimitReach.NoMoment;
        }

        // Math.Min, Max and Clamp hold a value to the bound: traced by a check of that value on every path to the call.
        private LimitReach Clamped(IInvocationOperation call, IArgumentOperation bound)
        {
            var clamp = ClampCalls.IsClamp(call);
            var value = clamp
                ? call.Arguments.FirstOrDefault(other => other.Parameter is { Name: "value" })
                : call.Arguments.FirstOrDefault(other => !ReferenceEquals(other, bound) && !other.Value.ConstantValue.HasValue);
            var above = clamp ? bound.Parameter is { Name: "max" } : string.Equals(call.TargetMethod.Name, nameof(Math.Min), StringComparison.Ordinal);
            var clamping = clamp || call.TargetMethod.Name is nameof(Math.Min) or nameof(Math.Max);
            return clamping && value is not null && !ReferenceEquals(value, bound)
                ? Reached(Capped(call, value.Value, bound.Value, above))
                : LimitReach.NoMoment;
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
            var takes = IsLinq(method) && method.Name is "Take" or "TakeLast" && !ReferenceEquals(argument.Value, source);
            var cuts = argument.Parameter is { Name: "length" }
                && (method.ContainingType.SpecialType == SpecialType.System_String
                    || WellKnown.IsLibraryType(method.ContainingType, "System.MemoryExtensions", "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1")
                    || (method.Name is "Copy" && WellKnown.IsLibraryType(method.ContainingType, "System.Array")));
            var ranges = argument.Parameter is { Name: "count" } && method.Name is "GetRange"
                && WellKnown.IsLibraryType(method.ContainingType, "System.Collections.Generic.List`1");
            return takes || cuts || ranges ? source : null;
        }

        private LimitReach Cut(IRangeOperation range)
        {
            (IOperation Access, IOperation? Source) cut = range.Parent switch
            {
                IArrayElementReferenceOperation element => (element, element.ArrayReference),
                IImplicitIndexerReferenceOperation indexer => (indexer, indexer.Instance),
                IArgumentOperation { Parent: { } access } => (access, access.ChildOperations.FirstOrDefault()),
                _ => (range, null),
            };

            // The end is converted to Index; the number under the conversion is what a check names.
            return ValidityTests.StripConversions(range.RightOperand) is { } end && cut.Source is { } source
                ? Reached(Capped(cut.Access, source, end, above: true))
                : LimitReach.NoMoment;
        }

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

            // A lambda or local function runs at another time than the code around it: a check outside holds only for a value never changed.
            var crossed = false;
            for (var current = cap; current.Parent is { } parent; current = parent)
            {
                // The answer is the same at every place further out, so it is asked once, where the first of them is passed.
                if (!crossed && current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    crossed = true;
                    if (!NeverChanged(sources, cap))
                    {
                        return false;
                    }
                }

                if (parent is IBlockOperation block)
                {
                    var earlier = block.Operations.TakeWhile(other => !ReferenceEquals(other, current));
                    if (earlier.Any(check => Checks(check, sources, limit, above) && Unchanged(sources, check, cap)))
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

        private bool NeverChanged(List<IOperation> sources, IOperation cap) =>
            sources.TrueForAll(source => ValidityTests.StripConversions(source) is not IMemberReferenceOperation)
            && !ChangersIn(RootOf(cap)).Nodes.Any(node => sources.Exists(source => Changes(node, source)));

        // Everything under the root that may change a value, read once for all the caps there.
        private (ImmutableArray<IOperation> Nodes, ImmutableArray<int> Starts) ChangersIn(IOperation root)
        {
            if (!_changers.TryGetValue(root, out var found))
            {
                var nodes = root.DescendantsAndSelf()
                    .Where(node =>
                    {
                        WalkMeter.Reading?.Invoke(node);
                        return MayChange(node);
                    })
                    .OrderBy(node => node.Syntax.SpanStart)
                    .ToImmutableArray();
                found = (nodes, nodes.Select(node => node.Syntax.SpanStart).ToImmutableArray());
                _changers[root] = found;
            }

            return found;
        }

        private bool MayChange(IOperation node) =>
            node switch
            {
                IAssignmentOperation or IIncrementOrDecrementOperation or IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } => true,
                IInvocationOperation call => !IsLinq(call.TargetMethod) && call.TargetMethod.ContainingType.SpecialType != SpecialType.System_String
                    && !SiteColumnRules.IsLogging(Compilation, call) && !_state.Facts.NeverChangesALength(call.TargetMethod),
                _ => false,
            };

        // Whether a node written from `from` up to `to`, and not inside the cap, changes a source.
        private bool ChangedBetween(List<IOperation> sources, IOperation cap, int from, int to)
        {
            var (nodes, starts) = ChangersIn(RootOf(cap));
            var first = starts.BinarySearch(from);
            if (first < 0)
            {
                first = ~first;
            }

            // The search may land on any of several that start at the same place.
            while (first > 0 && starts[first - 1] == from)
            {
                first--;
            }

            for (var index = first; index < nodes.Length && starts[index] < to; index++)
            {
                var node = nodes[index];
                if (!cap.Syntax.Span.Contains(node.Syntax.Span) && sources.Exists(source => Changes(node, source)))
                {
                    return true;
                }
            }

            return false;
        }

        // An earlier statement that records the size past the limit: a condition that does, or a throw helper for it.
        private bool Checks(IOperation statement, List<IOperation> sources, IOperation limit, bool above) =>
            statement is IConditionalOperation check
                ? Covers(check, sources, limit, above)
                : statement is IExpressionStatementOperation { Operation: IInvocationOperation call } && Throws(call, sources, limit, above);

        private static bool Throws(IInvocationOperation call, List<IOperation> sources, IOperation limit, bool above)
        {
            if (!WellKnown.IsLibraryType(call.TargetMethod.ContainingType, "System.ArgumentOutOfRangeException"))
            {
                return false;
            }

            BinaryOperatorKind? thrownWhen = call.TargetMethod.Name switch
            {
                "ThrowIfGreaterThan" => BinaryOperatorKind.GreaterThan,
                "ThrowIfGreaterThanOrEqual" => BinaryOperatorKind.GreaterThanOrEqual,
                "ThrowIfLessThan" => BinaryOperatorKind.LessThan,
                "ThrowIfLessThanOrEqual" => BinaryOperatorKind.LessThanOrEqual,
                _ => null,
            };
            var value = call.Arguments.FirstOrDefault(argument => argument.Parameter is { Name: "value" });
            var other = call.Arguments.FirstOrDefault(argument => argument.Parameter is { Name: "other" });
            return thrownWhen is { } kind && value is not null && other is not null
                && sources.Exists(source => IsSizeOf(value.Value, source))
                && PastLimit(kind, other.Value, limit, above) == true;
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
                case IBinaryOperation comparison when IsSizeOf(comparison.LeftOperand, source):
                    return PastLimit(comparison.OperatorKind, comparison.RightOperand, limit, above);
                case IBinaryOperation comparison when IsSizeOf(comparison.RightOperand, source):
                    return PastLimit(Turned(comparison.OperatorKind), comparison.LeftOperand, limit, above);
                case IIsPatternOperation test when IsSizeOf(test.Value, source):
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
            if (ConstantReads.DecimalOf(checkedAt) is not { } k || ConstantReads.DecimalOf(limit) is not { } n)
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
        private static bool IsSizeOf(IOperation operand, IOperation source)
        {
            var compilation = operand.SemanticModel?.Compilation;
            var stripped = ValidityTests.StripConversions(operand);
            return stripped switch
            {
                IPropertyReferenceOperation { Instance: { } counted } size
                    when compilation is not null && IdentityUse.PropertyFact(size.Property, counted.Type, compilation) is not null => IsSame(counted, source),
                IInvocationOperation call when IsLinq(call.TargetMethod) && call.TargetMethod.Name is "Count" or "LongCount" =>
                    call.Arguments.Length == call.TargetMethod.Parameters.Length && call.Arguments is [{ Value: var counted }] && IsSame(counted, source),
                _ => stripped is { } value && Literals.IsQuantityType(value.Type) && IsSame(value, source),
            };
        }

        // The same local, parameter, or member of the same instance; of an indexer also the same element, unless any element of
        // it counts.
        private static bool IsSame(IOperation left, IOperation right, bool anyElement = false) =>
            (ValidityTests.StripConversions(left), ValidityTests.StripConversions(right)) switch
            {
                (ILocalReferenceOperation a, ILocalReferenceOperation b) => SymbolEqualityComparer.Default.Equals(a.Local, b.Local),
                (IParameterReferenceOperation a, IParameterReferenceOperation b) => SymbolEqualityComparer.Default.Equals(a.Parameter, b.Parameter),
                (IInstanceReferenceOperation, IInstanceReferenceOperation) => true,
                (IMemberReferenceOperation a, IMemberReferenceOperation b) =>
                    a is IFieldReferenceOperation or IPropertyReferenceOperation
                    && SymbolEqualityComparer.Default.Equals(a.Member, b.Member)
                    && (anyElement || SameElement(a, b))
                    && (a.Instance, b.Instance) switch
                    {
                        (null, null) => true,
                        ({ } first, { } second) => IsSame(first, second, anyElement),
                        _ => false,
                    },
                _ => false,
            };

        // An indexer gives the same element only for the same arguments: equal constants, or the same local or parameter.
        private static bool SameElement(IMemberReferenceOperation left, IMemberReferenceOperation right) =>
            left is not IPropertyReferenceOperation a || right is not IPropertyReferenceOperation b
            || a.Arguments.All(argument => b.Arguments.Any(other =>
                SymbolEqualityComparer.Default.Equals(argument.Parameter, other.Parameter) && SameValue(argument.Value, other.Value)));

        private static bool SameValue(IOperation left, IOperation right) =>
            (ValidityTests.StripConversions(left), ValidityTests.StripConversions(right)) switch
            {
                ({ ConstantValue: { HasValue: true, Value: var first } }, { ConstantValue: { HasValue: true, Value: var second } }) => Equals(first, second),
                (ILocalReferenceOperation or IParameterReferenceOperation, ILocalReferenceOperation or IParameterReferenceOperation) => IsSame(left, right),
                _ => false,
            };

        // Nothing between the check and the cap writes a source, takes it by reference, or may change its length.
        private bool Unchanged(List<IOperation> sources, IOperation check, IOperation cap)
        {
            var from = check is IConditionalOperation around && cap.Syntax.Ancestors().Contains(check.Syntax)
                ? around.Condition.Syntax.Span.End
                : check.Syntax.Span.End;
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

            return !ChangedBetween(sources, cap, from, to);
        }

        // Asked only of what MayChange keeps.
        private static bool Changes(IOperation node, IOperation source)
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
                    // A member may be reached by any code; a local or a parameter only by a call that is given it.
                    return source is IMemberReferenceOperation
                        || (call.Instance is { } instance && Reaches(source, instance))
                        || call.Arguments.Any(argument => Reaches(source, argument.Value));
                default:
                    return false;
            }
        }

        // The written or passed expression is the source, something the source is reached through, or an index it is read at.
        // A write at another index of the same indexer may be a write of this element.
        private static bool Reaches(IOperation source, IOperation target)
        {
            for (IOperation? current = source; current is not null and not IInstanceReferenceOperation; current = (current as IMemberReferenceOperation)?.Instance)
            {
                if (IsSame(current, target, anyElement: true)
                    || (current is IPropertyReferenceOperation element && element.Arguments.Any(argument => IsSame(argument.Value, target))))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
