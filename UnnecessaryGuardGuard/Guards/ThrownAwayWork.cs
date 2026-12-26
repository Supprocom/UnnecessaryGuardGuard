using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// UGG8001, a main path that throws away all its work. All of this is proven, or nothing is reported: (1) the method goes through a
    /// collection it was given; (2) the exit is taken when elements of it differ; (3) no path to the exit has an effect, and the method
    /// has one that they all bypass; (4) a parameter is read only in the bypassed code; (5) nothing records the exit.
    /// </summary>
    internal sealed class ThrownAwayWork
    {
        private readonly Compilation _compilation;
        private readonly IMethodSymbol _method;
        private readonly IOperation _body;
        private readonly IOperation[] _nodes;

        private ThrownAwayWork(Compilation compilation, IMethodSymbol method, IOperation body)
        {
            _compilation = compilation;
            _method = method;
            _body = body;
            _nodes = Walk(body, intoFunctions: true).ToArray();
        }

        // A loop over a parameter: its current element is a foreach variable, or the collection at the for loop's counter.
        private sealed record Loop(ILoopOperation Operation, IParameterSymbol Collection, ILocalSymbol? Item, ILocalSymbol? Counter);

        public static IEnumerable<ThrownAwayExit> In(Compilation compilation, IMethodSymbol method, IOperation body)
        {
            // A collection and something it was given to use: fewer parameters can't make both.
            if (body is not (IMethodBodyOperation or IBlockOperation { Parent: null }) || method.Parameters is not [_, _, ..])
            {
                return Enumerable.Empty<ThrownAwayExit>();
            }

            return new ThrownAwayWork(compilation, method, body).Find();
        }

        private List<ThrownAwayExit> Find()
        {
            var found = new List<ThrownAwayExit>();
            List<Loop> loops = _nodes.OfType<ILoopOperation>().Select(LoopOver).OfType<Loop>().ToList();
            if (loops.Count == 0)
            {
                return found;
            }

            ControlFlowGraph? graph = null;
            foreach (IReturnOperation exit in Walk(_body, intoFunctions: false).OfType<IReturnOperation>())
            {
                if (exit.Kind != OperationKind.Return || exit.IsImplicit || CheckOf(exit) is not { } check
                    || !SaysNothing(exit.ReturnedValue) || LoopThatDiffers(exit, check, loops) is not { } loop)
                {
                    continue;
                }

                if (IsGated(check, loop))
                {
                    continue;
                }

                graph ??= GraphOf(_body);
                if (graph is null || PathTo(graph, check) is not { } path)
                {
                    continue;
                }

                if (IsTraced(check) || !HasNoEffectOnThePath(path) || !HasABypassedEffect(graph, check, path, loop.Collection) || !HasAnUnusedParameter(path, loop.Collection))
                {
                    continue;
                }

                found.Add(new ThrownAwayExit(exit.Syntax, TextSpan.FromBounds(check.Syntax.SpanStart, check.WhenTrue.Syntax.Span.End), loop.Collection));
            }

            return found;
        }

        // Nothing, a constant or something empty. Any other value may be the method's answer: the element that differs, or where it is.
        private bool SaysNothing(IOperation? returned)
        {
            if (returned is null)
            {
                return true;
            }

            IOperation value = FactContext.Unwrap(returned);
            // FactContext.Unwrap only peels conversions PreservesValue accepts (identity, reference, nullable,
            // implicit numeric). A conversion of a collection expression into a typed array is a cast, which it
            // rejects, so the empty collection would otherwise fall through to the default case. Peel it here so
            // an empty collection expression still counts as "says nothing".
            while (value is IConversionOperation conversion)
            {
                value = conversion.Operand;
            }

            return value.ConstantValue.HasValue
                || value switch
                {
                    IDefaultValueOperation => true,
                    IArrayCreationOperation array => array.DimensionSizes.All(static size => size.ConstantValue is { HasValue: true, Value: 0 }),
                    ICollectionExpressionOperation collection => collection.Elements.IsEmpty,
                    IObjectCreationOperation { Arguments.IsEmpty: true, Initializer: null } creation => WellKnown.IsLibraryType(creation.Type, "System.Collections.Generic.List`1"),
                    IInvocationOperation { Arguments.IsEmpty: true, TargetMethod: { Name: "Empty" } empty } =>
                        WellKnown.IsSdkType(_compilation, empty.ContainingType, "System.Array") || WellKnown.IsSdkType(_compilation, empty.ContainingType, "System.Linq.Enumerable"),
                    IFieldReferenceOperation { Field: { Name: "Empty", ContainingType.SpecialType: SpecialType.System_String } } => true,
                    IPropertyReferenceOperation { Property.Name: "CompletedTask" } task => WellKnown.IsSdkType(_compilation, task.Property.ContainingType, "System.Threading.Tasks.Task"),
                    _ => false,
                };
        }

        // The if whose then-branch the return ends, with only blocks between.
        private static IConditionalOperation? CheckOf(IOperation exit)
        {
            IOperation child = exit;
            IOperation? parent = exit.Parent;
            while (parent is IBlockOperation)
            {
                child = parent;
                parent = parent.Parent;
            }

            return parent is IConditionalOperation check && ReferenceEquals(check.WhenTrue, child) ? check : null;
        }

        private static Loop? LoopOver(ILoopOperation loop)
        {
            switch (loop)
            {
                case IForEachLoopOperation { LoopControlVariable: IVariableDeclaratorOperation item } each
                    when FactContext.Unwrap(each.Collection) is IParameterReferenceOperation collection:
                    return new Loop(loop, collection.Parameter, item.Symbol, Counter: null);
                case IForLoopOperation { Condition: IBinaryOperation condition }:
                    foreach ((IOperation measured, IOperation counter) in new[] { (condition.LeftOperand, condition.RightOperand), (condition.RightOperand, condition.LeftOperand) })
                    {
                        if (FactContext.Unwrap(measured) is IPropertyReferenceOperation { Instance: { } instance } count
                            && FactContext.Unwrap(instance) is IParameterReferenceOperation given
                            && WellKnown.IsMeasure(count.Property, instance.Type, WellKnown.CompilationOf(count))
                            && FactContext.Unwrap(counter) is ILocalReferenceOperation index)
                        {
                            return new Loop(loop, given.Parameter, Item: null, index.Local);
                        }
                    }

                    return null;
                default:
                    return null;
            }
        }

        // Point 2: the loop whose elements differ when the check is true, directly or through a flag the loop sets.
        private Loop? LoopThatDiffers(IReturnOperation exit, IConditionalOperation check, List<Loop> loops)
        {
            Loop? direct = loops.FirstOrDefault(loop => Contains(loop.Operation, exit) && Differs(check.Condition, loop));
            if (direct is not null)
            {
                return direct;
            }

            foreach (ILocalReferenceOperation flag in Alternatives(check.Condition).Select(FactContext.Unwrap).OfType<ILocalReferenceOperation>())
            {
                if (loops.FirstOrDefault(loop => IsSetOnlyWhereElementsDiffer(flag.Local, loop)) is { } set)
                {
                    return set;
                }
            }

            return null;
        }

        private static IEnumerable<IOperation> Alternatives(IOperation condition) =>
            FactContext.Unwrap(condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } either
                ? Alternatives(either.LeftOperand).Concat(Alternatives(either.RightOperand))
                : new[] { condition };

        // True when the flag is false before the loop, the loop sets it where elements differ, and nothing else ever sets it.
        private bool IsSetOnlyWhereElementsDiffer(ILocalSymbol flag, Loop loop)
        {
            if (flag.Type.SpecialType != SpecialType.System_Boolean || WritesOf(flag) is not { } writes)
            {
                return false;
            }

            bool set = false;
            foreach ((IOperation write, IOperation value) in writes)
            {
                if (value.ConstantValue is { HasValue: true, Value: false } && write.Syntax.SpanStart < loop.Operation.Syntax.SpanStart)
                {
                    continue;
                }

                if (value.ConstantValue is not { HasValue: true, Value: true }
                    || !Contains(loop.Operation, write)
                    || EnclosingCheck(write, loop) is not { } check
                    || !Differs(check.Condition, loop)
                    || IsGated(check, loop))
                {
                    return false;
                }

                set = true;
            }

            return set;
        }

        private static IConditionalOperation? EnclosingCheck(IOperation write, Loop loop)
        {
            IOperation child = write;
            while (child.Parent is not (null or IConditionalOperation) && !ReferenceEquals(child, loop.Operation))
            {
                child = child.Parent;
            }

            return !ReferenceEquals(child, loop.Operation) && child.Parent is IConditionalOperation check && ReferenceEquals(check.WhenTrue, child)
                ? check
                : null;
        }

        // Point 2: a parameter or a field that says whether elements are compared at all lets differing collections through,
        // whether it stands around the comparison or passes an element by ahead of it.
        private bool IsGated(IOperation comparison, Loop loop)
        {
            for (IOperation child = comparison; child.Parent is { } parent; child = parent)
            {
                IOperation? gate = parent switch
                {
                    IConditionalOperation around when !ReferenceEquals(around.Condition, child) => around.Condition,
                    ISwitchOperation around when !ReferenceEquals(around.Value, child) => around.Value,
                    _ => null,
                };
                if (gate is not null && ReadsOutside(gate, loop, throughLocals: true))
                {
                    return true;
                }
            }

            return Walk(loop.Operation, intoFunctions: false).OfType<IConditionalOperation>().Any(skip =>
                skip.Syntax.SpanStart < comparison.Syntax.SpanStart
                && Walk(skip, intoFunctions: false).Any(static node => node is IBranchOperation)
                && ReadsOutside(skip.Condition, loop, throughLocals: true));
        }

        private bool ReadsOutside(IOperation condition, Loop loop, bool throughLocals) =>
            Walk(condition, intoFunctions: false).Any(node => node switch
            {
                IParameterReferenceOperation read => !SymbolEqualityComparer.Default.Equals(read.Parameter, loop.Collection),
                IFieldReferenceOperation { Instance: null or IInstanceReferenceOperation, Field.IsConst: false } => true,
                IPropertyReferenceOperation { Instance: null or IInstanceReferenceOperation } => true,
                ILocalReferenceOperation local when throughLocals => !SymbolEqualityComparer.Default.Equals(local.Local, loop.Item)
                    && !SymbolEqualityComparer.Default.Equals(local.Local, loop.Counter)
                    && WritesOf(local.Local) is { } writes
                    && writes.Any(write => ReadsOutside(write.Value, loop, throughLocals: false)),
                _ => false,
            });

        // The declaration's value and every assigned one, or null when the local is written any other way.
        private List<(IOperation Write, IOperation Value)>? WritesOf(ILocalSymbol local)
        {
            var writes = new List<(IOperation, IOperation)>();
            bool declared = false;
            foreach (IOperation node in _nodes)
            {
                switch (node)
                {
                    case IVariableDeclaratorOperation declarator when SymbolEqualityComparer.Default.Equals(declarator.Symbol, local):
                        declared = true;
                        if (declarator.GetVariableInitializer() is { } initializer)
                        {
                            writes.Add((declarator, initializer.Value));
                        }

                        break;
                    case ISimpleAssignmentOperation assignment when IsReferenceTo(assignment.Target, local):
                        writes.Add((assignment, assignment.Value));
                        break;
                    case ICoalesceAssignmentOperation coalesce when IsReferenceTo(coalesce.Target, local):
                        writes.Add((coalesce, coalesce.Value));
                        break;
                    case ISimpleAssignmentOperation or ICoalesceAssignmentOperation:
                        break;
                    default:
                        if (WriteTargets.TargetsOf(node).Any(target => IsReferenceTo(target, local)))
                        {
                            return null;
                        }

                        break;
                }
            }

            return declared && !local.IsRef ? writes : null;
        }

        private static bool IsReferenceTo(IOperation operation, ILocalSymbol local) =>
            operation is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, local);

        // "a != b": a is a chain of reads off the current element, b a local that only ever holds the same chain off an element.
        private bool Differs(IOperation condition, Loop loop) =>
            FactContext.Unwrap(condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.NotEquals } differ
            && (IsKeptFromAnElement(differ.LeftOperand, differ.RightOperand, differ, loop) || IsKeptFromAnElement(differ.RightOperand, differ.LeftOperand, differ, loop));

        private bool IsKeptFromAnElement(IOperation read, IOperation kept, IOperation comparison, Loop loop)
        {
            (IOperation root, List<ISymbol> chain) = ChainOf(read, _compilation);
            // A local of the loop holds the current element, not another one.
            if (!IsCurrent(root, loop) || FactContext.Unwrap(kept) is not ILocalReferenceOperation local || WritesOf(local.Local) is not { } writes
                || local.Local.DeclaringSyntaxReferences.Any(declared => loop.Operation.Syntax.Span.Contains(declared.Span)))
            {
                return false;
            }

            bool taken = false;
            bool startsNull = false;
            bool startsAsAnElement = false;
            foreach ((IOperation write, IOperation value) in writes)
            {
                bool before = write.Syntax.SpanStart < loop.Operation.Syntax.SpanStart;
                if (before && value.ConstantValue is { HasValue: true, Value: null })
                {
                    startsNull = true;
                    continue;
                }

                (IOperation from, List<ISymbol> readThere) = ChainOf(value, _compilation);
                bool element = IsCurrent(from, loop) ? Contains(loop.Operation, write) : IsElement(from, loop.Collection);
                if (!element || !chain.SequenceEqual(readThere, SymbolEqualityComparer.Default))
                {
                    return false;
                }

                taken = true;
                startsAsAnElement |= before && write is IVariableDeclaratorOperation;
            }

            // Compared while still null, an element differs from nothing at all.
            return taken && (!startsNull || startsAsAnElement || IsTakenBefore(local.Local, comparison, loop));
        }

        // A test for null that assigns the local stands ahead of the comparison, or the local is filled with "??=" ahead of it.
        private static bool IsTakenBefore(ILocalSymbol local, IOperation comparison, Loop loop)
        {
            for (IOperation child = comparison; !ReferenceEquals(child, loop.Operation) && child.Parent is { } parent; child = parent)
            {
                if (parent is IConditionalOperation check && ReferenceEquals(check.WhenFalse, child) && AssignsWhereNull(check, local))
                {
                    return true;
                }

                if (parent is IBlockOperation block
                    && block.Operations.TakeWhile(statement => !ReferenceEquals(statement, child)).Any(statement =>
                        (statement is IConditionalOperation earlier && AssignsWhereNull(earlier, local))
                        || (statement is IExpressionStatementOperation { Operation: ICoalesceAssignmentOperation fill } && IsReferenceTo(fill.Target, local))))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool AssignsWhereNull(IConditionalOperation check, ILocalSymbol local)
        {
            bool testsNull = FactContext.Unwrap(check.Condition) switch
            {
                IIsPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } test =>
                    IsReferenceTo(FactContext.Unwrap(test.Value), local),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } equal =>
                    (equal.RightOperand.ConstantValue is { HasValue: true, Value: null } && IsReferenceTo(FactContext.Unwrap(equal.LeftOperand), local))
                    || (equal.LeftOperand.ConstantValue is { HasValue: true, Value: null } && IsReferenceTo(FactContext.Unwrap(equal.RightOperand), local)),
                IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: IPropertyReferenceOperation { Property.Name: "HasValue", Instance: { } held } } =>
                    IsReferenceTo(held, local),
                _ => false,
            };
            IEnumerable<IOperation> statements = check.WhenTrue is IBlockOperation block ? block.Operations : new[] { check.WhenTrue };
            return testsNull && statements.Any(statement =>
                statement is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment } && IsReferenceTo(assignment.Target, local));
        }

        // The field and plain property reads of an expression, and what they start from.
        private static (IOperation Root, List<ISymbol> Chain) ChainOf(IOperation operation, Compilation compilation)
        {
            var chain = new List<ISymbol>();
            IOperation current = FactContext.Unwrap(operation);
            while (true)
            {
                if (current is IFieldReferenceOperation { Instance: { } holder } field)
                {
                    chain.Add(field.Field);
                    current = FactContext.Unwrap(holder);
                }
                else if (current is IPropertyReferenceOperation { Instance: { } owner, Arguments.IsEmpty: true } property
                    && (!WellKnown.HasSourceLocation(property.Property, compilation) || FactCalls.IsPlainAutoProperty(property.Property, compilation)))
                {
                    chain.Add(property.Property);
                    current = FactContext.Unwrap(owner);
                }
                else
                {
                    return (current, chain);
                }
            }
        }

        private bool IsCurrent(IOperation operation, Loop loop) =>
            operation switch
            {
                ILocalReferenceOperation local => SymbolEqualityComparer.Default.Equals(local.Local, loop.Item)
                    || (AliasOf(local.Local) is { } held && Contains(loop.Operation, held) && IsCurrent(held, loop)),
                _ => loop.Counter is { } counter
                    && IndexOf(operation, loop.Collection) is ILocalReferenceOperation index
                    && SymbolEqualityComparer.Default.Equals(index.Local, counter),
            };

        private bool IsElement(IOperation operation, IParameterSymbol collection) =>
            IndexOf(operation, collection) is not null
            || (operation is ILocalReferenceOperation local && AliasOf(local.Local) is { } held && IsElement(held, collection));

        // What a local declared once and never assigned again holds.
        private IOperation? AliasOf(ILocalSymbol local) =>
            WritesOf(local) is [(IVariableDeclaratorOperation, var value)] ? FactContext.Unwrap(value) : null;

        // The index of "collection[index]".
        private static IOperation? IndexOf(IOperation operation, IParameterSymbol collection)
        {
            (IOperation? instance, IOperation? index) = operation switch
            {
                IArrayElementReferenceOperation { Indices: [var only] } element => (element.ArrayReference, only),
                IPropertyReferenceOperation { Property.IsIndexer: true, Arguments: [var argument] } element => (element.Instance, argument.Value),
                _ => (null, null),
            };
            return instance is not null
                && index is not null
                && FactContext.Unwrap(instance) is IParameterReferenceOperation given
                && SymbolEqualityComparer.Default.Equals(given.Parameter, collection)
                    ? FactContext.Unwrap(index)
                    : null;
        }

        private static ControlFlowGraph? GraphOf(IOperation body) =>
            body switch
            {
                IMethodBodyOperation method => ControlFlowGraph.Create(method),
                IBlockOperation block => ControlFlowGraph.Create(block),
                _ => null,
            };

        // The source spans that can run before the exit is taken: every block that reaches the check, the exit's own branch, and
        // every catch and finally, which the graph's predecessors do not list.
        private List<TextSpan>? PathTo(ControlFlowGraph graph, IConditionalOperation check)
        {
            TextSpan condition = check.Condition.Syntax.Span;
            var pending = new Stack<BasicBlock>(graph.Blocks.Where(block => block.BranchValue is { } value && condition.Contains(value.Syntax.Span)));
            if (pending.Count == 0)
            {
                return null;
            }

            var path = new List<TextSpan> { condition, check.WhenTrue.Syntax.Span };
            var seen = new HashSet<BasicBlock>(pending);
            while (pending.Count > 0)
            {
                BasicBlock block = pending.Pop();
                path.AddRange(SpansOf(block));
                foreach (BasicBlock source in block.Predecessors.Select(edge => edge.Source).Where(seen.Add))
                {
                    pending.Push(source);
                }
            }

            foreach (ITryOperation guarded in _nodes.OfType<ITryOperation>())
            {
                // A catch or finally that holds the check is reached from anywhere in the try.
                if (guarded.Catches.Any(clause => clause.Syntax.Span.Contains(condition)) || guarded.Finally?.Syntax.Span.Contains(condition) == true)
                {
                    path.Add(guarded.Body.Syntax.Span);
                }

                path.AddRange(guarded.Catches.Select(clause => clause.Syntax.Span));
                if (guarded.Finally is { } cleanup)
                {
                    path.Add(cleanup.Syntax.Span);
                }
            }

            return path;
        }

        private static bool OnPath(IOperation node, List<TextSpan> path) => path.Exists(span => span.Contains(node.Syntax.Span));

        // Point 5: the exit's own branch neither throws, logs, nor counts or stores a reason that is printed.
        private bool IsTraced(IConditionalOperation check) =>
            !string.Equals(
                SiteColumnRules.TraceOf(_compilation, GuardKind.Skip, ImmutableArray.Create(check.WhenTrue), _method.ReturnType, branchIsValue: false),
                "none",
                System.StringComparison.Ordinal);

        // Point 3.
        private bool HasNoEffectOnThePath(List<TextSpan> path) =>
            !Walk(_body, intoFunctions: false).Any(node => OnPath(node, path) && IsEffect(node));

        // Work the exit leaves undone: it could still have run from the check on, it is more than a log line, and it is more than
        // rewriting the collection itself, which a simplification does only when the elements agree.
        private bool HasABypassedEffect(ControlFlowGraph graph, IConditionalOperation check, List<TextSpan> path, IParameterSymbol collection)
        {
            List<TextSpan> ahead = AheadOf(graph, check);
            return Walk(_body, intoFunctions: false).Any(node =>
                OnPath(node, ahead) && !OnPath(node, path) && !IsUnderAThrow(node) && IsEffect(node) && !IsPartOfALogOrARewrite(node, collection));
        }

        private static List<TextSpan> AheadOf(ControlFlowGraph graph, IConditionalOperation check)
        {
            TextSpan condition = check.Condition.Syntax.Span;
            var pending = new Stack<BasicBlock>(graph.Blocks.Where(block => block.BranchValue is { } value && condition.Contains(value.Syntax.Span)));
            var seen = new HashSet<BasicBlock>(pending);
            var ahead = new List<TextSpan>();
            while (pending.Count > 0)
            {
                BasicBlock block = pending.Pop();
                ahead.AddRange(SpansOf(block));
                foreach (ControlFlowBranch? branch in new[] { block.ConditionalSuccessor, block.FallThroughSuccessor })
                {
                    if (branch?.Destination is { } next && seen.Add(next))
                    {
                        pending.Push(next);
                    }
                }
            }

            return ahead;
        }

        private static IEnumerable<TextSpan> SpansOf(BasicBlock block) =>
            (block.BranchValue is { } branch ? block.Operations.Append(branch) : block.Operations)
                .Select(operation => operation.Syntax)
                .Where(syntax => syntax is (not StatementSyntax) or ExpressionStatementSyntax or LocalDeclarationStatementSyntax or ReturnStatementSyntax)
                .Select(syntax => syntax.Span);

        private bool IsPartOfALogOrARewrite(IOperation node, IParameterSymbol collection)
        {
            for (IOperation? current = node; current is not null; current = current.Parent)
            {
                if (current is IInvocationOperation call
                    && (IsOn(call.Instance, collection)
                        || string.Equals(
                            SiteColumnRules.TraceOf(_compilation, GuardKind.Skip, ImmutableArray.Create<IOperation>(call), _method.ReturnType, branchIsValue: false),
                            "logs",
                            System.StringComparison.Ordinal)))
                {
                    return true;
                }

                if (current is ISimpleAssignmentOperation assignment && IndexOf(assignment.Target, collection) is not null)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsOn(IOperation? instance, IParameterSymbol parameter) =>
            instance is not null
            && FactContext.Unwrap(instance) is IParameterReferenceOperation read
            && SymbolEqualityComparer.Default.Equals(read.Parameter, parameter);

        private static bool IsUnderAThrow(IOperation node)
        {
            for (IOperation? current = node; current is not null; current = current.Parent)
            {
                if (current is IThrowOperation)
                {
                    return true;
                }
            }

            return false;
        }

        // A write outside the method's own locals, or a call not known to be free of effects.
        private bool IsEffect(IOperation node) =>
            node switch
            {
                IAssignmentOperation or IIncrementOrDecrementOperation => !IsUnreadCounter(node)
                    && (WriteTargets.AssignedBy(node).Any(static target => !IsOwnLocal(target)) || CallsOwnOperator(node, _compilation)),
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => !IsOwnLocal(argument.Value),
                IInvocationOperation call => !call.IsImplicit
                    && FactCalls.IsKillingAsWritten(call, _compilation)
                    && !CalleeEffects.IsSilent(_compilation, call.TargetMethod),
                IBinaryOperation { OperatorMethod: { } method } => WellKnown.HasSourceLocation(method, _compilation),
                IUnaryOperation { OperatorMethod: { } method } => WellKnown.HasSourceLocation(method, _compilation),
                IConversionOperation { OperatorMethod: { } method } => WellKnown.HasSourceLocation(method, _compilation),
                IDynamicInvocationOperation or IDynamicMemberReferenceOperation or IDynamicObjectCreationOperation or IDynamicIndexerAccessOperation => true,
                // Only what is written: code that runs unwritten ends facts, and is no work an exit leaves undone.
                _ => FactCalls.IsKillingAsWritten(node, _compilation),
            };

        private static bool CallsOwnOperator(IOperation node, Compilation compilation) =>
            node is ICompoundAssignmentOperation { OperatorMethod: { } method } && WellKnown.HasSourceLocation(method, compilation);

        private static bool IsOwnLocal(IOperation target) =>
            target is IDiscardOperation
            || (target is IDeclarationExpressionOperation declaration && IsOwnLocal(declaration.Expression))
            || target is ILocalReferenceOperation { Local.RefKind: RefKind.None };

        // A count that nothing reads for a print, a log or a throw records nothing and changes nothing anyone is told.
        private bool IsUnreadCounter(IOperation node) =>
            node is IIncrementOrDecrementOperation { Target: IFieldReferenceOperation, OperatorMethod: null }
                or ICompoundAssignmentOperation { Target: IFieldReferenceOperation, OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract, OperatorMethod: null }
            && SiteColumnRules.CountNodeOutcome(_compilation, node).Level == LoudLevel.ProvenSilent;

        // Point 4: a parameter other than the collection that the bypassed code reads and no path to the exit does.
        private bool HasAnUnusedParameter(List<TextSpan> path, IParameterSymbol collection)
        {
            List<IParameterReferenceOperation> reads = _nodes.OfType<IParameterReferenceOperation>().ToList();
            return _method.Parameters.Any(parameter =>
                parameter.RefKind != RefKind.Out
                && !SymbolEqualityComparer.Default.Equals(parameter, collection)
                && reads.Exists(read => SymbolEqualityComparer.Default.Equals(read.Parameter, parameter)
                    && !(read.Parent is ISimpleAssignmentOperation or ITupleOperation && WriteTargets.IsTarget(read)))
                && !reads.Exists(read => SymbolEqualityComparer.Default.Equals(read.Parameter, parameter) && OnPath(read, path)));
        }

        private static bool Contains(IOperation outer, IOperation inner) => outer.Syntax.Span.Contains(inner.Syntax.Span);

        // Every operation of the body but what stands under a nameof, which reads nothing.
        private static IEnumerable<IOperation> Walk(IOperation root, bool intoFunctions)
        {
            var pending = new Stack<IOperation>();
            pending.Push(root);
            while (pending.Count > 0)
            {
                IOperation current = pending.Pop();
                yield return current;
                foreach (IOperation child in current.ChildOperations.Reverse())
                {
                    if (child is not INameOfOperation && (intoFunctions || child is not (IAnonymousFunctionOperation or ILocalFunctionOperation)))
                    {
                        pending.Push(child);
                    }
                }
            }
        }
    }
}
