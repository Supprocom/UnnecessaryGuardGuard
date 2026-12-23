using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Whether a <c>??</c> whose left operand is a parameter or a local always has its default recorded before the value is used: on every
    /// path of the method where that variable may be null at the <c>??</c>, a log, a call that throws, or a count that is said, has already run (a <c>throw</c>
    /// ends the path, so it never reaches the use). A log on a path where the variable is not null, or after the first use, records
    /// nothing about the default. The use is the <c>??</c> itself, or, when its value is stored in a local, each later read of that local.
    /// Decided on the method's control flow graph and the null tests it makes of the variable; anything not understood is "not recorded".
    /// </summary>
    internal static class RecordedNullPath
    {
        private static readonly ConditionalWeakTable<IOperation, ControlFlowGraph?> Graphs = new();

        private enum Null : byte
        {
            Maybe,
            Null,
            NotNull,
        }

        /// <summary>True when every path on which <paramref name="coalesce"/> may take its default has recorded it before the value is used.</summary>
        public static bool Holds(Compilation compilation, ICoalesceOperation coalesce) => Holds(compilation, coalesce, coalesce.Value);

        /// <summary>The same for <c>x.GetValueOrDefault()</c> (<paramref name="node"/> is the call, <paramref name="value"/> is x): it is <c>x ?? 0</c>.</summary>
        public static bool Holds(Compilation compilation, IOperation node, IOperation value, bool onTheNullSide = false)
        {
            if (RootVariable(value) is not { } variable)
            {
                return false;
            }

            IOperation root = node;
            while (root.Parent is { } up)
            {
                root = up;
            }

            var graph = Graphs.GetValue(root, GraphOf);
            return graph is not null
                && Propagate(compilation, graph, variable, ResultLocal(node), (ValidityTests.StripConversions(value) ?? value).Syntax, onTheNullSide);
        }

        // Every path from the entry, with the null state of the variable and whether a record has run: false when one reaches a use unrecorded.
        private static bool Propagate(Compilation compilation, ControlFlowGraph graph, ISymbol variable, ILocalSymbol? result, SyntaxNode leftSyntax, bool onTheNullSide)
        {
            var states = new Dictionary<int, HashSet<(Null Null, bool Recorded)>>();
            var work = new Queue<int>();
            states[graph.Blocks[0].Ordinal] = new HashSet<(Null, bool)> { (Null.Maybe, false) };
            work.Enqueue(graph.Blocks[0].Ordinal);
            var seenUse = false;
            var nullAtCoalesce = false;
            // A log in a block that a path without a null also runs says nothing about the default being taken.
            var either = onTheNullSide ? ReachedWithoutNull(graph, variable) : new HashSet<int>();
            // Bounded by the graph: a (block, null state, recorded) triple is queued only when it is new, and there are at most six of them per block.
            while (work.Count > 0)
            {
                var block = graph.Blocks[work.Dequeue()];
                foreach (var state in states[block.Ordinal].ToList())
                {
                    var current = state;
                    foreach (var operation in block.Operations.Concat(block.BranchValue is { } branch ? new[] { branch } : System.Array.Empty<IOperation>()))
                    {
                        var (afterNull, afterRecorded, atUse, fails, atCoalesce) = Step(compilation, operation, variable, result, leftSyntax, current, !either.Contains(block.Ordinal));
                        seenUse |= atUse;
                        nullAtCoalesce |= atCoalesce;
                        if (fails)
                        {
                            return false;
                        }

                        current = (afterNull, afterRecorded);
                    }

                    foreach (var (destination, edgeNull) in Successors(block, variable, current.Null))
                    {
                        var next = (edgeNull, current.Recorded);
                        if (!states.TryGetValue(destination.Ordinal, out var known))
                        {
                            known = new HashSet<(Null, bool)>();
                            states[destination.Ordinal] = known;
                        }

                        if (known.Add(next))
                        {
                            work.Enqueue(destination.Ordinal);
                        }
                    }
                }
            }

            // Only a coalesce whose default can be taken is judged: where every null path already ended before it, the fallback is dead code.
            return seenUse && nullAtCoalesce;
        }

        // The blocks that run while the variable is not known to be null.
        private static HashSet<int> ReachedWithoutNull(ControlFlowGraph graph, ISymbol variable)
        {
            var reached = new HashSet<int>();
            var seen = new HashSet<(int Block, Null Null)> { (graph.Blocks[0].Ordinal, Null.Maybe) };
            var work = new Queue<(int Block, Null Null)>(seen);
            // Bounded by the graph: each (block, null state) pair is queued once.
            while (work.Count > 0)
            {
                var (ordinal, state) = work.Dequeue();
                if (state != Null.Null)
                {
                    reached.Add(ordinal);
                }

                foreach (var (destination, edge) in Successors(graph.Blocks[ordinal], variable, state))
                {
                    if (seen.Add((destination.Ordinal, edge)))
                    {
                        work.Enqueue((destination.Ordinal, edge));
                    }
                }
            }

            return reached;
        }

        private static ControlFlowGraph? GraphOf(IOperation root) =>
            root switch
            {
                IMethodBodyOperation method => ControlFlowGraph.Create(method),
                IBlockOperation block => ControlFlowGraph.Create(block),
                IConstructorBodyOperation constructor => ControlFlowGraph.Create(constructor),
                _ => null,
            };

        // The parameter or local the left operand starts from, through "?." and parentheses.
        private static ISymbol? RootVariable(IOperation value)
        {
            var root = ValidityTests.StripConversions(value);
            while (root is not null)
            {
                switch (root)
                {
                    case IConditionalAccessOperation access:
                        root = ValidityTests.StripConversions(access.Operation);
                        continue;
                    case IParenthesizedOperation parenthesized:
                        root = ValidityTests.StripConversions(parenthesized.Operand);
                        continue;
                    case IParameterReferenceOperation { Parameter.RefKind: RefKind.None } parameter:
                        return parameter.Parameter;
                    case ILocalReferenceOperation { Local.IsRef: false } local:
                        return local.Local;
                    default:
                        return null;
                }
            }

            return null;
        }

        // The local that receives the value of the coalesce (var v = p ?? 0; v = p ?? 0;), or null when it is used where it is produced.
        private static ILocalSymbol? ResultLocal(IOperation node)
        {
            IOperation current = node;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current.Parent switch
            {
                IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => declarator.Symbol,
                ISimpleAssignmentOperation { Target: ILocalReferenceOperation local } assignment when ReferenceEquals(assignment.Value, current) => local.Local,
                _ => null,
            };
        }

        // One operation of a block: the state after it, whether it uses the value of the coalesce, and whether that use is unrecorded.
        private static (Null Null, bool Recorded, bool AtUse, bool Fails, bool AtCoalesce) Step(
            Compilation compilation,
            IOperation operation,
            ISymbol variable,
            ILocalSymbol? result,
            SyntaxNode leftSyntax,
            (Null Null, bool Recorded) state,
            bool logCounts)
        {
            var nullState = state.Null;
            var recorded = state.Recorded;
            var atUse = false;
            var atCoalesce = operation.DescendantsAndSelf().Any(node => node.Syntax == leftSyntax) && nullState != Null.NotNull;
            if (result is null)
            {
                // Used where it is produced: the operation that evaluates the left operand is the use.
                if (operation.DescendantsAndSelf().Any(node => node.Syntax == leftSyntax))
                {
                    atUse = true;
                    if (nullState != Null.NotNull && !recorded)
                    {
                        return (nullState, recorded, true, true, atCoalesce);
                    }
                }
            }
            else if (operation.DescendantsAndSelf().Any(node => node is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, result) && IsRead(reference)))
            {
                atUse = true;
                if (nullState != Null.NotNull && !recorded)
                {
                    return (nullState, recorded, true, true, atCoalesce);
                }
            }

            foreach (var node in operation.DescendantsAndSelf())
            {
                if (node is IInvocationOperation call && nullState != Null.NotNull && (SiteColumnRules.IsThrowing(compilation, call) || (logCounts && SiteColumnRules.IsLogging(compilation, call, 0))))
                {
                    recorded = true;
                }
                else if (logCounts && nullState == Null.Null && SiteColumnRules.CountNodeOutcome(compilation, node).Level == LoudLevel.ProvenLoud)
                {
                    // Counted where the default is known to be taken, and the count is said: the default is on record.
                    recorded = true;
                }
                else if (node is IAssignmentOperation assignment && IsVariable(assignment.Target, variable))
                {
                    nullState = Null.Maybe;
                }
                else if (node is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument && IsVariable(argument.Value, variable))
                {
                    nullState = Null.Maybe;
                }
            }

            return (nullState, recorded, atUse, false, atCoalesce);
        }

        private static bool IsRead(ILocalReferenceOperation reference) =>
            !(reference.Parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Target, reference));

        private static bool IsVariable(IOperation? operation, ISymbol variable) =>
            ValidityTests.StripConversions(operation) switch
            {
                IParameterReferenceOperation parameter => SymbolEqualityComparer.Default.Equals(parameter.Parameter, variable),
                ILocalReferenceOperation local => SymbolEqualityComparer.Default.Equals(local.Local, variable),
                _ => false,
            };

        // The successors of a block with what each edge says about the variable: the branch condition is a null test of it, or it is not.
        private static IEnumerable<(BasicBlock Destination, Null Null)> Successors(BasicBlock block, ISymbol variable, Null current)
        {
            var (whenTrue, whenFalse) = block.BranchValue is { } condition ? Implied(condition, variable) : (Null.Maybe, Null.Maybe);
            if (block.ConditionalSuccessor is { Destination: { } taken })
            {
                var takenWhenTrue = block.ConditionKind != ControlFlowConditionKind.WhenFalse;
                if (Edge(current, takenWhenTrue ? whenTrue : whenFalse) is { } edge)
                {
                    yield return (taken, edge);
                }

                if (block.FallThroughSuccessor is { Destination: { } fall } && Edge(current, takenWhenTrue ? whenFalse : whenTrue) is { } fallEdge)
                {
                    yield return (fall, fallEdge);
                }

                yield break;
            }

            if (block.FallThroughSuccessor is { Destination: { } only })
            {
                yield return (only, current);
            }
        }

        // The state on an edge that implies "implied" when the state before it is "current"; null when the edge cannot be taken.
        private static Null? Edge(Null current, Null implied)
        {
            if (implied == Null.Maybe)
            {
                return current;
            }

            return current == Null.Maybe || current == implied ? implied : null;
        }

        // What a condition says about the variable when it is true, and when it is false.
        private static (Null WhenTrue, Null WhenFalse) Implied(IOperation condition, ISymbol variable)
        {
            switch (ValidityTests.StripConversions(condition))
            {
                case IIsPatternOperation { Pattern: var pattern } isPattern when IsVariable(isPattern.Value, variable):
                    return pattern switch
                    {
                        IConstantPatternOperation constant when IsNullLiteral(constant.Value) => (Null.Null, Null.NotNull),
                        INegatedPatternOperation { Pattern: IConstantPatternOperation negated } when IsNullLiteral(negated.Value) => (Null.NotNull, Null.Null),
                        IRecursivePatternOperation { DeconstructionSubpatterns.IsEmpty: true, PropertySubpatterns.IsEmpty: true } => (Null.NotNull, Null.Null),
                        _ => (Null.Maybe, Null.Maybe),
                    };
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } equals when IsNullTest(equals, variable):
                    return (Null.Null, Null.NotNull);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals } notEquals when IsNullTest(notEquals, variable):
                    return (Null.NotNull, Null.Null);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return Answering(not.Operand, variable, expected: false);
                // Nullable<T>.HasValue: true with a value, false without.
                case IPropertyReferenceOperation { Property: { Name: "HasValue", ContainingType.OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } } has
                    when IsVariable(has.Instance, variable):
                    return (Null.NotNull, Null.Null);
                case IIsPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue.Value: bool expected } } matched:
                    return Answering(matched.Value, variable, expected);
                case IIsPatternOperation { Pattern: INegatedPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue.Value: bool excluded } } } unmatched:
                    return Answering(unmatched.Value, variable, !excluded);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals, RightOperand.ConstantValue.Value: bool right } compared:
                    return Answering(compared.LeftOperand, variable, right == (compared.OperatorKind == BinaryOperatorKind.Equals));
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals, LeftOperand.ConstantValue.Value: bool left } turned:
                    return Answering(turned.RightOperand, variable, left == (turned.OperatorKind == BinaryOperatorKind.Equals));
                default:
                    return (Null.Maybe, Null.Maybe);
            }
        }

        // What a test of "condition is expected" says: the same as the condition, or the two answers the other way round.
        private static (Null WhenTrue, Null WhenFalse) Answering(IOperation condition, ISymbol variable, bool expected)
        {
            var (whenTrue, whenFalse) = Implied(condition, variable);
            return expected ? (whenTrue, whenFalse) : (whenFalse, whenTrue);
        }

        private static bool IsNullTest(IBinaryOperation binary, ISymbol variable) =>
            (IsVariable(binary.LeftOperand, variable) && IsNullLiteral(binary.RightOperand))
            || (IsVariable(binary.RightOperand, variable) && IsNullLiteral(binary.LeftOperand));

        private static bool IsNullLiteral(IOperation? operation) =>
            ValidityTests.StripConversions(operation) is { ConstantValue: { HasValue: true, Value: null } };
    }
}
