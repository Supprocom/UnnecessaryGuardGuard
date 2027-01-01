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
    /// A comparison with a limit whose result travels before it is tested: handed to a call, returned, kept in a variable, or turned
    /// into an entry of a list or a returned value that is there only when the limit was passed. It is followed to where it is tested,
    /// and the question there is the one every limit gets: does that side throw, log or print.
    /// </summary>
    internal sealed partial class TracedLimits
    {
        private enum Sign
        {
            // A true or false that answers the comparison.
            Answer,

            // A value that is there, and not null, only when the limit was passed.
            Present,

            // A collection that holds something only when the limit was passed.
            Filled,

            // A collection that is filled for whoever handed it in.
            Given,
        }

        // Past: for an answer, its value when the limit was passed; null where one comparison alone doesn't say which that is.
        // Kept: the answer is about a list or a returned value that stays behind when it is not thrown, logged or printed.
        private readonly record struct Signal(Sign Sign, bool? Past = null, BinaryOperatorKind Kind = BinaryOperatorKind.Equals, bool Kept = false);

        // One answer for each method, parameter or variable and signal. No answer while it is being worked out, and then Depth is its
        // place among the questions being asked; a "no" that rests on such a question keeps that question's depth until it is settled.
        private readonly Dictionary<(ISymbol Symbol, Signal Signal), (bool? Answer, int Depth)> _told = new();

        // The "no" answers that rest on a question still being asked, in the order they were reached.
        private readonly List<(ISymbol Symbol, Signal Signal)> _resting = new();

        // A test sets this to count the questions that are worked out.
        internal static System.Action<ISymbol>? Asking;

        // The calls of each method, or null when it is also used in another way.
        private readonly Dictionary<ISymbol, List<IInvocationOperation>?> _calls = new(SymbolEqualityComparer.Default);

        private const int Settled = int.MaxValue;
        private int _depth;
        private int _restsOn = Settled;

        // Worked out once for the compilation, also where questions go round: a "no" found inside a cycle stands as long as the
        // question that closes the cycle is answered "no" too, and is asked again only when that one turns out "yes".
        private bool Once(ISymbol symbol, Signal signal, System.Func<bool> ask)
        {
            var key = (symbol, signal);
            if (_told.TryGetValue(key, out var known))
            {
                _restsOn = System.Math.Min(_restsOn, known.Depth);
                return known.Answer ?? false;
            }

            Asking?.Invoke(symbol);
            var around = _restsOn;
            var mine = _depth++;
            var before = _resting.Count;
            _restsOn = Settled;
            _told[key] = (null, mine);
            var answer = ask();
            _depth--;
            var rests = answer || _restsOn >= mine ? Settled : _restsOn;
            for (var index = _resting.Count - 1; index >= before; index--)
            {
                if (answer)
                {
                    _told.Remove(_resting[index]);
                }
                else
                {
                    _told[_resting[index]] = (false, rests);
                }
            }

            if (answer || rests == Settled)
            {
                _resting.RemoveRange(before, _resting.Count - before);
            }
            else
            {
                _resting.Add(key);
            }

            _told[key] = (answer, rests);
            _restsOn = System.Math.Min(around, rests);
            return answer;
        }

        // The value of a test made of an upper and a lower bound, past them: false for "and" (inside), true for "or" (outside).
        private static bool? PastOf(IOperation limit, IOperation test)
        {
            bool? past = null;
            for (var node = limit; node.Parent is { } parent && !ReferenceEquals(node, test); node = parent)
            {
                past = parent switch
                {
                    IBinaryPatternOperation both => both.OperatorKind != BinaryOperatorKind.And,
                    INegatedPatternOperation => !past,
                    _ => past,
                };
            }

            return past;
        }

        // Follows a value that says the limit was passed, to a throw, a log or a print.
        private bool Tells(IOperation value, Signal signal)
        {
            var current = value;
            while (current.Parent is { } parent)
            {
                // `.Any(x => ..)`: the answer of the predicate is the answer of the call that asks it.
                if (signal.Sign == Sign.Answer && QuantifierOver(current) is { } asked)
                {
                    current = asked;
                    continue;
                }

                var step = StepParent(current, ref parent, ref signal);
                if (step is { } decided)
                {
                    return decided;
                }

                current = parent;
            }

            return false;
        }

        private bool? StepParent(IOperation current, ref IOperation parent, ref Signal signal)
        {
            switch (parent)
            {
                case ISwitchExpressionArmOperation arm when ReferenceEquals(arm.Guard, current):
                    return signal.Sign == Sign.Answer && GuardTells(arm, signal.Past);
                case IConversionOperation or IParenthesizedOperation or ISwitchExpressionArmOperation or ISwitchExpressionOperation
                    or IInterpolationOperation or IInterpolatedStringOperation:
                    return null;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } when signal.Sign == Sign.Answer:
                    signal = signal with { Past = !signal.Past, Kind = Negated(signal.Kind) };
                    return null;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } logical
                    when signal.Sign == Sign.Answer:
                    // `strict && violations.Count > 0`: where the other side says no, what was kept is lost, unless it records that itself.
                    if (signal.Kept && signal.Past == (logical.OperatorKind == BinaryOperatorKind.ConditionalAnd)
                        && !Traces(ImmutableArray.Create(ReferenceEquals(logical.LeftOperand, current) ? logical.RightOperand : logical.LeftOperand)))
                    {
                        return false;
                    }

                    if (signal.Past is null && logical.LeftOperand is IBinaryOperation left && logical.RightOperand is IBinaryOperation right
                        && IsComparison(left.OperatorKind) && IsComparison(right.OperatorKind))
                    {
                        signal = signal with { Past = logical.OperatorKind == BinaryOperatorKind.ConditionalOr };
                    }

                    return null;
                case IBinaryOperation comparison when signal.Sign == Sign.Present && IsComparison(comparison.OperatorKind)
                    && (ConstantReads.IsNull(ValidityTests.StripConversions(comparison.LeftOperand) ?? comparison.LeftOperand)
                        || ConstantReads.IsNull(ValidityTests.StripConversions(comparison.RightOperand) ?? comparison.RightOperand)):
                    signal = new Signal(Sign.Answer, comparison.OperatorKind == BinaryOperatorKind.NotEquals, Kept: true);
                    return null;
                case IBinaryOperation text when signal.Sign != Sign.Answer && text.Type?.SpecialType == SpecialType.System_String:
                    return null;
                // How many it holds, compared with a number: what the comparison says of a filled collection and not of an empty one.
                case IPropertyReferenceOperation { Parent: IBinaryOperation counted } count when signal.Sign == Sign.Filled && IsCount(count.Property):
                    if (WhenFilled(counted, ReferenceEquals(counted.LeftOperand, count)) is not { } filled)
                    {
                        return false;
                    }

                    signal = new Signal(Sign.Answer, filled, Kept: true);
                    parent = counted;
                    return null;
                default:
                    return StepTerminalParent(current, parent, ref signal);
            }
        }

        private bool? StepTerminalParent(IOperation current, IOperation parent, ref Signal signal)
        {
            switch (parent)
            {
                case IIsPatternOperation test when signal.Sign != Sign.Answer:
                    signal = new Signal(Sign.Answer, !IsNullPattern(test.Pattern), Kept: true);
                    return null;
                // `x?.Ask()`: what the call answers is what the whole expression answers.
                case IConditionalAccessOperation access when ReferenceEquals(access.WhenNotNull, current):
                    return null;
                case IConditionalOperation conditional when ReferenceEquals(conditional.Condition, current):
                    return signal.Sign == Sign.Answer && ArmTells(conditional, signal);
                case IConditionalOperation:
                    return null;
                case IThrowOperation:
                    return true;
                case IForEachLoopOperation each when signal.Sign == Sign.Filled && ReferenceEquals(each.Collection, current):
                    return Traces(ImmutableArray.Create(each.Body));
                case IReturnOperation { Kind: OperationKind.Return }:
                    return CallersTell(current, signal);
                case IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator }:
                    return ReadsTell(declarator.Symbol, signal);
                case ISimpleAssignmentOperation write when ReferenceEquals(write.Value, current):
                    return write.Target switch
                    {
                        ILocalReferenceOperation local => ReadsTell(local.Local, signal),
                        IFieldReferenceOperation field => ReadsTell(field.Field, signal),
                        _ => false,
                    };
                case IArgumentOperation argument:
                    return ArgumentTells(argument, signal);
                case IObjectCreationOperation when signal.Sign != Sign.Answer:
                    return null;
                default:
                    return false;
            }
        }

        private bool IsCount(IPropertySymbol property) =>
            property.GetMethod is { } read
            && WellKnown.ImplementsSdkInterface(Compilation, read, "System.Collections.Generic.ICollection`1", "System.Collections.Generic.IReadOnlyCollection`1");

        private static bool? WhenFilled(IBinaryOperation comparison, bool countOnTheLeft)
        {
            var other = countOnTheLeft ? comparison.RightOperand : comparison.LeftOperand;
            if (other.ConstantValue is not { HasValue: true, Value: int number } || !IsComparison(comparison.OperatorKind))
            {
                return null;
            }

            // Only the comparisons that part an empty collection from every filled one.
            return (countOnTheLeft ? comparison.OperatorKind : Turned(comparison.OperatorKind), number) switch
            {
                (BinaryOperatorKind.NotEquals or BinaryOperatorKind.GreaterThan, 0) => true,
                (BinaryOperatorKind.Equals or BinaryOperatorKind.LessThanOrEqual, 0) => false,
                (BinaryOperatorKind.GreaterThanOrEqual, 1) => true,
                (BinaryOperatorKind.LessThan, 1) => false,
                _ => null,
            };
        }

        private static bool IsNullPattern(IPatternOperation pattern) => pattern switch
        {
            IConstantPatternOperation constant => ConstantReads.IsNull(ValidityTests.StripConversions(constant.Value) ?? constant.Value),
            INegatedPatternOperation negated => !IsNullPattern(negated.Pattern),
            _ => false,
        };

        private bool ArgumentTells(IArgumentOperation argument, Signal signal)
        {
            var (call, method) = argument.Parent switch
            {
                IInvocationOperation invoked => ((IOperation)invoked, invoked.TargetMethod),
                IObjectCreationOperation { Constructor: { } constructor } made => (made, constructor),
                _ => (null, null),
            };
            if (call is null || method is null)
            {
                return false;
            }

            if (signal.Sign != Sign.Answer && call is IInvocationOperation sink
                && (SiteColumnRules.IsLogging(Compilation, sink) || SiteColumnRules.IsThrowing(Compilation, sink)
                    || Traces(ImmutableArray.Create<IOperation>(sink))))
            {
                return true;
            }

            if (!method.DeclarationsIn(Compilation).IsEmpty)
            {
                return argument.Parameter is { } held && ReadsTell(held.OriginalDefinition, signal);
            }

            // A library call or an exception that takes the value in hands it on in what it makes.
            return signal.Sign != Sign.Answer && Tells(call, signal);
        }

        private bool ReadsTell(ISymbol symbol, Signal signal) =>
            Once(symbol, signal, () => UsesOf(symbol.OriginalDefinition).Any(use => Tells(use.Use, signal)));

        // The method hands the value to whoever calls it: each caller has to test it, and there has to be one.
        private bool CallersTell(IOperation returned, Signal signal)
        {
            for (var up = returned.Parent; up is not null; up = up.Parent)
            {
                if (up is IAnonymousFunctionOperation)
                {
                    return false;
                }
            }

            return MethodOf(returned) is { } method
                && Once(method, signal, () => OutsideCallsTell(method, signal));
        }

        // A method that only returns the answer as it got it, to itself or around a ring, adds no caller: its own callers are the ones
        // that have to tell. There has to be one caller that does more than hand the answer on.
        private bool OutsideCallsTell(IMethodSymbol method, Signal signal)
        {
            var seen = new HashSet<ISymbol>(SymbolEqualityComparer.Default) { method.OriginalDefinition };
            var members = new List<IMethodSymbol> { method };
            var told = false;
            for (var index = 0; index < members.Count; index++)
            {
                if (CallsOf(members[index]) is not { } calls || (calls.Count == 0 && !LeftToUnseenCallers(members[index], signal)))
                {
                    return false;
                }

                told |= calls.Count == 0;
                foreach (var call in calls)
                {
                    if (PassedOnBy(call) is { } next)
                    {
                        if (seen.Add(next.OriginalDefinition))
                        {
                            members.Add(next);
                        }
                    }
                    else if (Tells(call, signal))
                    {
                        told = true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }

            return told;
        }

        // A message a packable library hands to callers this build doesn't have: what they do with it is unknown.
        private bool LeftToUnseenCallers(IMethodSymbol method, Signal signal) =>
            signal.Sign == Sign.Present
            && method.ReturnType.SpecialType == SpecialType.System_String
            && _state.Build.IsPackable
            && FactContext.IsExternallyVisible(method);

        // The method that returns this call's answer unchanged, at once or through a local that is returned by the next statement and
        // used nowhere else; null when the answer is used in another way.
        private IMethodSymbol? PassedOnBy(IInvocationOperation call)
        {
            var current = Unwrapped(call);
            if (current.Parent is IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator })
            {
                var uses = UsesOf(declarator.Symbol).ToList();
                if (uses.Count != 1 || !IsReturnedNext(declarator, Unwrapped(uses[0].Use)))
                {
                    return null;
                }

                current = Unwrapped(uses[0].Use);
            }

            if (current.Parent is not IReturnOperation { Kind: OperationKind.Return } returned)
            {
                return null;
            }

            for (var up = returned.Parent; up is not null; up = up.Parent)
            {
                if (up is IAnonymousFunctionOperation)
                {
                    return null;
                }
            }

            return MethodOf(returned);
        }

        private static IOperation Unwrapped(IOperation value)
        {
            while (value.Parent is IParenthesizedOperation or IConversionOperation)
            {
                value = value.Parent;
            }

            return value;
        }

        // `var r = Ask(); return r;`: nothing stands between the two that could decide against handing it on.
        private static bool IsReturnedNext(IVariableDeclaratorOperation declarator, IOperation use) =>
            declarator.Syntax.Parent?.Parent is LocalDeclarationStatementSyntax { Parent: BlockSyntax block } declaration
            && use.Parent?.Syntax is ReturnStatementSyntax returned
            && block.Statements.IndexOf(returned) == block.Statements.IndexOf(declaration) + 1;

        private IMethodSymbol? MethodOf(IOperation operation) =>
            _state.GetSemanticModel(operation.Syntax.SyntaxTree).GetEnclosingSymbol(operation.Syntax.SpanStart) as IMethodSymbol;

        // Every use has to be a call: a method handed on as a value is asked by code that can't be followed. `nameof` asks nothing.
        private List<IInvocationOperation>? CallsOf(IMethodSymbol method)
        {
            if (_calls.TryGetValue(method.OriginalDefinition, out var known))
            {
                return known;
            }

            List<IInvocationOperation>? calls = new();
            IEnumerable<SimpleNameSyntax> names = ProgramIndex.Of(Compilation).Names.TryGetValue(method.Name, out var found) ? found : Enumerable.Empty<SimpleNameSyntax>();
            foreach (var name in names.Where(name => _state.IsAnalyzed(name.SyntaxTree) && !name.IsPartOfStructuredTrivia()))
            {
                var model = _state.GetSemanticModel(name.SyntaxTree);
                var info = model.GetSymbolInfo(name);
                var named = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();
                if (!SymbolEqualityComparer.Default.Equals(named?.OriginalDefinition, method.OriginalDefinition))
                {
                    continue;
                }

                SyntaxNode node = name.Parent switch
                {
                    MemberAccessExpressionSyntax access when ReferenceEquals(access.Name, name) => access,
                    MemberBindingExpressionSyntax binding when ReferenceEquals(binding.Name, name) => binding,
                    _ => name,
                };
                if (node.Parent is InvocationExpressionSyntax invocation && ReferenceEquals(invocation.Expression, node)
                    && model.GetOperation(invocation) is IInvocationOperation call)
                {
                    calls.Add(call);
                }
                else if (!node.Ancestors().OfType<InvocationExpressionSyntax>().Any(outer => model.GetOperation(outer) is INameOfOperation))
                {
                    calls = null;
                    break;
                }
            }

            return _calls[method.OriginalDefinition] = calls;
        }

        // The tested side: it throws, logs or prints, or it leaves an entry or a value that says so to whoever reads it.
        private bool ArmTells(IConditionalOperation conditional, Signal signal)
        {
            var arm = ArmOf(conditional, signal.Past, signal.Kind);
            return (TracesBranch(conditional, arm) && !WorksBelow(conditional, signal)) || Carries(conditional, arm);
        }

        private static bool IsBelow(BinaryOperatorKind kind) => kind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual;

        // A lone arm under "below" that stays and does more than record or put a value right is the side within the limit: what it
        // prints says nothing of what was left out.
        private bool WorksBelow(IConditionalOperation conditional, Signal signal) =>
            signal.Past is null && IsBelow(signal.Kind) && conditional.WhenFalse is null && !Diverts(conditional.WhenTrue)
            && !(conditional.WhenTrue is IBlockOperation block ? block.Operations : ImmutableArray.Create(conditional.WhenTrue))
                .All(statement => statement is IExpressionStatementOperation { Operation: IAssignmentOperation }
                    || (!IsLibraryWork(statement) && Traces(ImmutableArray.Create(statement))));

        // A library call that neither logs nor throws does the work the room is for, whatever it keeps of what it was given.
        private bool IsLibraryWork(IOperation statement) =>
            statement is IExpressionStatementOperation { Operation: IInvocationOperation call }
            && call.TargetMethod.DeclarationsIn(Compilation).IsEmpty
            && !SiteColumnRules.IsLogging(Compilation, call)
            && !SiteColumnRules.IsThrowing(Compilation, call);

        // The arm adds to the collection that was counted, counts the compared value on, or reads at the compared place.
        private bool UsesTheRoom(IOperation arm, IOperation compared)
        {
            var value = ValidityTests.StripConversions(compared) ?? compared;
            var counted = value is IPropertyReferenceOperation { Instance: { } held } size && IsCount(size.Property) ? held : null;
            return arm.DescendantsAndSelf().Any(node => node switch
            {
                IInvocationOperation { Instance: { } filled } call => counted is not null && call.TargetMethod.ReturnsVoid
                    && IsSame(filled, counted) && !_state.Facts.NeverChangesALength(call.TargetMethod),
                IIncrementOrDecrementOperation { Kind: OperationKind.Increment } step => IsSame(step.Target, value),
                IArrayElementReferenceOperation element => element.Indices.Any(index => IsSame(index, value)),
                IPropertyReferenceOperation element => element.Arguments.Any(argument => IsSame(argument.Value, value)),
                _ => false,
            });
        }

        // `x when bound => ..`: the arm traces, or the bound is what keeps the value in the arm and the arm for all else traces.
        private bool GuardTells(ISwitchExpressionArmOperation arm, bool? past) =>
            (past != false && Traces(ImmutableArray.Create(arm.Value)))
            || (past != true && arm.Parent is ISwitchExpressionOperation choice
                && choice.Arms.Any(other => other is { Guard: null, Pattern: IDiscardPatternOperation } && Traces(ImmutableArray.Create(other.Value))));

        // The side past the limit; where the comparison doesn't say, the one that leaves, or the only one there is. With one arm that
        // only leaves and a throw after it, the throw is that side. With two alike, the one past "below" is the false one.
        private static bool ArmOf(IConditionalOperation conditional, bool? past, BinaryOperatorKind kind = BinaryOperatorKind.Equals)
        {
            if (past is { } known)
            {
                return known;
            }

            if (conditional.WhenFalse is not { } otherwise)
            {
                return !LeavesForAThrow(conditional);
            }

            var leaves = Diverts(conditional.WhenTrue);
            return leaves == Diverts(otherwise) ? !IsBelow(kind) : leaves;
        }

        // `if (ok) return; throw ..;`
        private static bool LeavesForAThrow(IConditionalOperation conditional)
        {
            var arm = BlockShapes.LoneStatementOf(conditional.WhenTrue) ?? conditional.WhenTrue;
            var statement = conditional.Parent is IExpressionStatementOperation expression ? expression : (IOperation)conditional;
            return arm is IBranchOperation or IReturnOperation { ReturnedValue: null }
                && statement.Parent is IBlockOperation block
                && EndsInThrow(block.Operations[^1]);
        }

        // Kept only when no question is open: an answer given inside a circle of questions may rest on one not yet settled.
        private bool Carries(IConditionalOperation conditional, bool arm)
        {
            if (_carriedSides.TryGetValue((conditional, arm), out var known))
            {
                return known;
            }

            var carries = ReadsCarried(conditional, arm);
            if (_depth == 0)
            {
                _carriedSides[(conditional, arm)] = carries;
            }

            return carries;
        }

        private bool ReadsCarried(IConditionalOperation conditional, bool arm)
        {
            WalkMeter.Reading?.Invoke(conditional);
            if ((arm ? conditional.WhenTrue : conditional.WhenFalse) is not { } branch)
            {
                return false;
            }

            // `passed ? violation : null`: the value is there only past the limit.
            if (conditional.Syntax is ConditionalExpressionSyntax)
            {
                var other = arm ? conditional.WhenFalse : conditional.WhenTrue;
                return other is not null && ConstantReads.IsNull(ValidityTests.StripConversions(other) ?? other)
                    && Tells(conditional, new Signal(Sign.Present));
            }

            foreach (var node in branch.DescendantsAndSelf())
            {
                if (node is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } value }
                    && !ConstantReads.IsNull(ValidityTests.StripConversions(value) ?? value)
                    && ReturnsNullElsewhere(node)
                    && CallersTell(node, new Signal(Sign.Present)))
                {
                    return true;
                }

                if (node is IInvocationOperation call && (AddedTo(call) is { } list ? Holds(list) : AddsThrough(call)))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool ReturnsNullElsewhere(IOperation returned)
        {
            var root = returned;
            while (root.Parent is { } parent and not ILocalFunctionOperation)
            {
                root = parent;
            }

            return root.DescendantsAndSelf().Any(node =>
                node is IReturnOperation { ReturnedValue: { } value } && ConstantReads.IsNull(ValidityTests.StripConversions(value) ?? value));
        }

        // The collection a call adds one item to: its Add, by the interface it implements.
        private IOperation? AddedTo(IInvocationOperation call) =>
            call.TargetMethod is { ReturnsVoid: true, Parameters.Length: 1 } method && call.Instance is { } list
                && WellKnown.ImplementsSdkInterface(Compilation, method, "System.Collections.Generic.ICollection`1")
                ? list
                : null;

        private bool Holds(IOperation list)
        {
            switch (list)
            {
                // A list handed in: every caller has to tell of what it holds.
                case IParameterReferenceOperation { Parameter: { ContainingSymbol: IMethodSymbol owner } parameter }:
                    return Once(parameter, new Signal(Sign.Given), () => CallsOf(owner) is { Count: > 0 } calls
                        && calls.TrueForAll(call => call.Arguments.FirstOrDefault(argument => argument.Parameter?.Ordinal == parameter.Ordinal) is { } given
                            && Holds(given.Value)));
                case ILocalReferenceOperation local:
                    return ReadsTell(local.Local, new Signal(Sign.Filled));
                case IFieldReferenceOperation field:
                    return ReadsTell(field.Field, new Signal(Sign.Filled));
                default:
                    return false;
            }
        }

        // A helper of this source that adds to a list: its own, one it captured, or one it was given here.
        private bool AddsThrough(IInvocationOperation call)
        {
            var method = call.TargetMethod.OriginalDefinition;
            if (!SiteColumnRules.CanInspectHelperBody(Compilation, method, out var body) || body is null)
            {
                return false;
            }

            foreach (var added in SiteColumnRules.Nodes(body).OfType<IInvocationOperation>())
            {
                if (AddedTo(added) is not { } list)
                {
                    continue;
                }

                var target = list is IParameterReferenceOperation { Parameter: { } parameter }
                    && SymbolEqualityComparer.Default.Equals(parameter.ContainingSymbol.OriginalDefinition, method)
                        ? call.Arguments.FirstOrDefault(argument => argument.Parameter?.Ordinal == parameter.Ordinal)?.Value
                        : list;
                if (target is not null && Holds(target))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
