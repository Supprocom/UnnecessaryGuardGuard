using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// What a counted loop says about its counters, added to the state the exit-equivalence run starts in. In a loop
    /// <c>for (i = 0; i &lt; x.Count; i++)</c> over a parameter nothing writes, whose body on every path that goes on grows exactly one
    /// of a set of counters by one (an <c>int</c> local by <c>++</c>, a new list by <c>Add</c>), the counters add up to the trip
    /// count <c>x.Count</c> after the loop: every counter starts at zero and is grown nowhere else. So where the state knows all but
    /// one of them are zero, that one equals <c>x.Count</c>.
    /// </summary>
    internal static class CounterPartition
    {
        private enum Growth
        {
            None,
            One,
            Several,
        }

        /// <summary>The state with what the loops before the guard say about their counters.</summary>
        public static FactState Seed(MethodFacts facts, GuardScope scope, FactState seed)
        {
            if (seed.IsBottom || scope.List is not { } list)
            {
                return seed;
            }

            for (int index = 0; index < scope.Index; index++)
            {
                if (list.Operations[index] is IForLoopOperation loop)
                {
                    seed = SeedOf(facts, list, (index, scope.Index), loop, seed);
                }
            }

            return seed;
        }

        private static FactState SeedOf(MethodFacts facts, IBlockOperation list, (int Loop, int Guard) at, IForLoopOperation loop, FactState seed)
        {
            int loopIndex = at.Loop;
            if (TripCountOf(loop) is not { } trips)
            {
                return seed;
            }

            var counters = new List<ILocalSymbol>();
            for (int index = 0; index < loopIndex; index++)
            {
                counters.AddRange(list.Operations[index].DescendantsAndSelf().OfType<IVariableDeclaratorOperation>()
                    .Where(declarator => StartsAtZero(declarator) && IsGrownIn(declarator.Symbol, loop.Body))
                    .Select(declarator => declarator.Symbol));
            }

            if (counters.Count == 0)
            {
                return seed;
            }

            var set = new HashSet<ILocalSymbol>(counters, SymbolEqualityComparer.Default);
            // UGG override: UGG7001
            // Why: the 1s are index arithmetic: the statements after the loop and before the guard.
            if (Paths(loop.Body, set) is not { } paths
                || paths.Any(path => path.Grown != Growth.One)
                || !GrownOnlyIn(RootOf(list), loop.Body, set)
                || !LeavesTripCountAlone(facts, loop, trips.Parameter, set)
                || !list.Operations.Skip(loopIndex + 1).Take(at.Guard - loopIndex - 1).All(between => KeepsTripCount(facts, between, trips.Parameter, set)))
            {
                return seed;
            }

            FactState related = Related(facts, counters, trips.Read, seed);

            return ReferenceEquals(related, seed) ? seed : WithTheCountBefore(facts, loop, trips.Read, related);
        }

        // What is known of the trip count where the loop is first reached still holds at the guard: the loop and what stands between it
        // and the guard leave the count alone. The loop's own calls make the forward facts forget it.
        private static FactState WithTheCountBefore(MethodFacts facts, IForLoopOperation loop, IPropertyReferenceOperation trips, FactState seed)
        {
            if (loop.Condition is not { } condition
                // An `in` parameter is another name for the caller's variable, which a write of that variable moves to another collection.
                || trips.Instance is not IParameterReferenceOperation { Parameter.RefKind: RefKind.None } instance
                || facts.Context.TryGetKey(instance) is not { } owner
                || facts.PreHeaderFacts(condition) is not { IsBottom: false } before)
            {
                return seed;
            }

            ValueFact current = seed.Get(owner);

            return seed.With(owner, current.WithLength(current.Length.Meet(facts.Evaluate(before, trips).Range)));
        }

        // All counters but one are zero in the state: that one equals the trip count.
        private static FactState Related(MethodFacts facts, List<ILocalSymbol> counters, IPropertyReferenceOperation trips, FactState seed)
        {
            ILocalSymbol? open = null;
            foreach (ILocalSymbol counter in counters)
            {
                if (facts.Context.KeyOfLocal(counter) is not { } key)
                {
                    return seed;
                }

                // The Count of a list is the length the facts hold for it.
                ValueFact fact = seed.Get(key);
                Interval range = counter.Type.SpecialType == SpecialType.System_Int32 ? fact.Range : fact.Length;
                if (!range.IsPoint || range.Lo != 0)
                {
                    if (open is not null)
                    {
                        return seed;
                    }

                    open = counter;
                }
            }

            if (open is null
                || open.Type.SpecialType != SpecialType.System_Int32
                || facts.Context.KeyOfLocal(open) is not { } openKey
                || facts.Context.TryGetKey(trips.Instance) is not { } ownerKey)
            {
                return seed;
            }

            TrackedValue tripKey = facts.Context.TryGetKey(trips) ?? TrackedValue.ForMember(ownerKey, trips.Property);

            return seed.WithConstraint(openKey, tripKey, 0).WithConstraint(tripKey, openKey, 0);
        }

        // `for (var i = 0; i < p.Count; i++)` (or p.Length) over a parameter: the loop runs p.Count times when it ends by its condition.
        private static (IPropertyReferenceOperation Read, IParameterSymbol Parameter)? TripCountOf(IForLoopOperation loop)
        {
            if (loop is not { Condition: IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan, OperatorMethod: null } condition, AtLoopBottom: [IExpressionStatementOperation { Operation: IIncrementOrDecrementOperation { Kind: OperationKind.Increment, Target: ILocalReferenceOperation stepped } }] }
                || condition.LeftOperand is not ILocalReferenceOperation { Local: { } index }
                || condition.RightOperand is not IPropertyReferenceOperation { Instance: IParameterReferenceOperation { Parameter: { RefKind: RefKind.None or RefKind.In } parameter } } read
                || !IsLibraryCount(read.Property)
                || !SymbolEqualityComparer.Default.Equals(stepped.Local, index)
                || !loop.Before.SelectMany(before => before.DescendantsAndSelf()).OfType<IVariableDeclaratorOperation>()
                    .Any(declarator => SymbolEqualityComparer.Default.Equals(declarator.Symbol, index) && StartsAtZero(declarator))
                || loop.Body.DescendantsAndSelf().Any(node => WrittenBy(node).Contains(index, SymbolEqualityComparer.Default)))
            {
                return null;
            }

            return (read, parameter);
        }

        // The Count or Length of a .NET collection, array or span: never negative.
        private static bool IsLibraryCount(IPropertySymbol property) =>
            property.Type.SpecialType == SpecialType.System_Int32
            && property.Parameters.IsEmpty
            && FrameworkApi.IsAny(
                property,
                "System.Array.Length",
                "System.Span<T>.Length",
                "System.ReadOnlySpan<T>.Length",
                "System.Collections.Generic.List<T>.Count",
                "System.Collections.Generic.ICollection<T>.Count",
                "System.Collections.Generic.IReadOnlyCollection<T>.Count");

        private static bool StartsAtZero(IVariableDeclaratorOperation declarator)
        {
            IOperation? value = declarator.GetVariableInitializer()?.Value;
            if (declarator.Symbol.Type.SpecialType == SpecialType.System_Int32)
            {
                return value?.ConstantValue is { HasValue: true, Value: 0 };
            }

            // `new List<T>()` or `new List<T>(capacity)`: empty.
            return value is IObjectCreationOperation { Initializer: null, Constructor: { } constructor }
                && WellKnown.IsLibraryType(constructor.ContainingType, "System.Collections.Generic.List`1")
                && constructor.Parameters.All(parameter => parameter.Type.SpecialType == SpecialType.System_Int32);
        }

        private static IEnumerable<ISymbol?> WrittenBy(IOperation node) =>
            WriteTargets.TargetsOf(node).Select(static target => StatementSafety.SymbolOf(CalleeEffects.Unwrap(target)));

        // The counter the statement grows by one, or null.
        private static ILocalSymbol? GrownBy(IOperation node) =>
            node switch
            {
                IExpressionStatementOperation { Operation: IIncrementOrDecrementOperation { Kind: OperationKind.Increment, Target: ILocalReferenceOperation target } } => target.Local,
                IExpressionStatementOperation { Operation: IInvocationOperation { Instance: ILocalReferenceOperation list } add }
                    when FrameworkApi.Is(add.TargetMethod, "System.Collections.Generic.List<T>.Add(T)") => list.Local,
                _ => null,
            };

        private static bool IsGrownIn(ILocalSymbol counter, IOperation body) =>
            body.DescendantsAndSelf().Any(node => SymbolEqualityComparer.Default.Equals(GrownBy(node), counter));

        // True when the only writes of the counters in the method are their growing statements in the loop body, and a list counter is
        // used only to add there, to be counted and to be read by index: no other name for it, no other way to change its length.
        private static bool GrownOnlyIn(IOperation root, IOperation body, HashSet<ILocalSymbol> counters)
        {
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                if (node is ILocalReferenceOperation reference && counters.Contains(reference.Local))
                {
                    if (reference.Local.Type.SpecialType != SpecialType.System_Int32)
                    {
                        bool read = reference.Parent is IPropertyReferenceOperation property && ReferenceEquals(property.Instance, reference)
                            && (FrameworkApi.Is(property.Property, "System.Collections.Generic.List<T>.Count")
                                || FrameworkApi.Is(property.Property, "System.Collections.Generic.List<T>.this[int]"));
                        bool added = reference.Parent is IInvocationOperation { Parent: { } statement } && GrownBy(statement) is not null
                            && body.Syntax.Span.Contains(statement.Syntax.Span);
                        if (!read && !added)
                        {
                            return false;
                        }
                    }
                }
                else if (WrittenBy(node).Any(written => written is ILocalSymbol local && counters.Contains(local))
                    && !(node.Parent is { } parent && GrownBy(parent) is not null && body.Syntax.Span.Contains(parent.Syntax.Span)))
                {
                    return false;
                }
            }

            return true;
        }

        // True when nothing in the loop can change the trip count: the parameter is written nowhere in the method, and the body runs no
        // code of the analysed code but the constructors of values that keep what they are given in themselves. It calls only the
        // counters' own Add (no other local's), and reads only .NET properties and plain auto-properties.
        private static bool LeavesTripCountAlone(MethodFacts facts, IForLoopOperation loop, IParameterSymbol parameter, HashSet<ILocalSymbol> counters) =>
            !RootOf(loop).DescendantsAndSelf().Any(node => WrittenBy(node).Contains(parameter, SymbolEqualityComparer.Default))
            && KeepsTripCount(facts, loop.Body, parameter, counters);

        // True when the statement runs no code that could change a collection the method was given: see LeavesTripCountAlone.
        private static bool KeepsTripCount(MethodFacts facts, IOperation statement, IParameterSymbol parameter, HashSet<ILocalSymbol> counters) =>
            statement.DescendantsAndSelf().All(node => !WriteTargets.TargetsOf(node).Any(target => CanChangeTheCount(target, parameter, counters, facts.Context.Compilation)) && node switch
            {
                // Only a counter is known to be a new list with no other name: any other local may be the counted list itself.
                IInvocationOperation invocation => invocation.Parent is { } parent && GrownBy(parent) is { } grown && counters.Contains(grown),
                IObjectCreationOperation creation => KeepsToItself(facts, creation),
                IPropertyReferenceOperation read => FactCalls.IsLibraryProperty(read.Property, facts.Context.Compilation) || FactCalls.IsPlainAutoProperty(read.Property, facts.Context.Compilation),
                // `"" + value` and a positional pattern call ToString and Deconstruct with no invocation to show it.
                IBinaryOperation { Type.SpecialType: SpecialType.System_String } joined => IsReadAsText(joined.LeftOperand) && IsReadAsText(joined.RightOperand),
                IRecursivePatternOperation { DeconstructSymbol: { } deconstruct } => !WellKnown.HasSourceLocation(deconstruct, facts.Context.Compilation),
                IBinaryOperation { OperatorMethod: { } method } => !WellKnown.HasSourceLocation(method, facts.Context.Compilation),
                IUnaryOperation { OperatorMethod: { } method } => !WellKnown.HasSourceLocation(method, facts.Context.Compilation),
                IConversionOperation { OperatorMethod: { } method } => !WellKnown.HasSourceLocation(method, facts.Context.Compilation),
                ICompoundAssignmentOperation { OperatorMethod: { } method } => !WellKnown.HasSourceLocation(method, facts.Context.Compilation),
                IIncrementOrDecrementOperation { OperatorMethod: { } method } => !WellKnown.HasSourceLocation(method, facts.Context.Compilation),
                IAwaitOperation or IDynamicInvocationOperation or IForEachLoopOperation or IUsingOperation or IUsingDeclarationOperation
                    or IInterpolatedStringOperation or ISpreadOperation or IDeconstructionAssignmentOperation or IEventAssignmentOperation or IWithOperation => false,
                _ => true,
            });

        // A string, or a value whose text .NET writes itself.
        private static bool IsReadAsText(IOperation operand)
        {
            while (operand is IConversionOperation { OperatorMethod: null } conversion)
            {
                operand = conversion.Operand;
            }

            return operand.Type?.SpecialType is SpecialType.System_String or SpecialType.System_Char or SpecialType.System_Boolean
                or SpecialType.System_Byte or SpecialType.System_Int32 or SpecialType.System_Int64
                or SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal;
        }

        // A write through a `ref` local of the parameter's type may move the parameter to another collection, and a library property
        // that is set may add to one: a dictionary's indexer does. A list's indexer and a ref-returning one change no count.
        private static bool CanChangeTheCount(IOperation target, IParameterSymbol parameter, HashSet<ILocalSymbol> counters, Compilation compilation) =>
            CalleeEffects.Unwrap(target) switch
            {
                ILocalReferenceOperation { Local: { RefKind: not RefKind.None } local } => SymbolEqualityComparer.Default.Equals(local.Type, parameter.Type),
                IPropertyReferenceOperation { Instance: ILocalReferenceOperation list } when counters.Contains(list.Local) => false,
                IPropertyReferenceOperation { Property: { ReturnsByRef: false, ReturnsByRefReadonly: false } property } =>
                    !WellKnown.HasSourceLocation(property, compilation)
                    && !FrameworkApi.IsAny(property, "System.Collections.Generic.List<T>.this[int]", "System.Collections.Generic.IList<T>.this[int]"),
                _ => false,
            };

        // A struct of the compilation given only values, with no member initializer: a positional record struct, or a constructor
        // that only stores its parameters in its own fields and auto-properties.
        private static bool KeepsToItself(MethodFacts facts, IObjectCreationOperation creation)
        {
            // UGG override: UGG7001
            // Why: the 1 is the language: a constructor is declared in one place, and that declaration is the body read here.
            if (creation is not { Initializer: null, Constructor: { ContainingType.IsValueType: true } constructor }
                || constructor.DeclarationsIn(facts.Context.Compilation) is not [var declaration]
                || constructor.Parameters.Any(parameter => parameter.RefKind != RefKind.None || !parameter.Type.IsValueType)
                || constructor.ContainingType.DeclarationsIn(facts.Context.Compilation).Any(type => HasMemberInitializer(type.GetSyntax())))
            {
                return false;
            }

            if (declaration.GetSyntax() is RecordDeclarationSyntax)
            {
                return true;
            }

            return facts.Context.CompilationFacts?.BodyRootOf(constructor) is IConstructorBodyOperation { Initializer: null, BlockBody: { } body, ExpressionBody: null }
                && body.Operations.All(statement => statement is IExpressionStatementOperation
                {
                    Operation: ISimpleAssignmentOperation { IsRef: false, Value: IParameterReferenceOperation } assignment,
                }
                    && IsOwnStorage(assignment.Target, facts.Context.Compilation));
        }

        private static bool HasMemberInitializer(SyntaxNode type) =>
            type is TypeDeclarationSyntax declaration
            && declaration.Members.Any(member => member switch
            {
                BaseFieldDeclarationSyntax field => field.Declaration.Variables.Any(variable => variable.Initializer is not null),
                PropertyDeclarationSyntax property => property.Initializer is not null,
                _ => false,
            });

        // A field or an auto-property of the object being built: writing it runs no code.
        private static bool IsOwnStorage(IOperation target, Compilation compilation) =>
            target switch
            {
                IFieldReferenceOperation { Instance: IInstanceReferenceOperation } => true,
                IPropertyReferenceOperation { Instance: IInstanceReferenceOperation } write => FactCalls.IsPlainAutoProperty(write.Property, compilation),
                _ => false,
            };

        /// <summary>
        /// How each way through the statement ends: how often it grew a counter, and whether it left the iteration by
        /// <c>continue</c>. Null when a way through cannot be followed. A way that leaves the method is not listed.
        /// </summary>
        // Apart from Paths, so the closure is only allocated when the stack is low.
        private static HashSet<(Growth Grown, bool Left)>? PathsOnFreshStack(IOperation? operation, HashSet<ILocalSymbol> counters) =>
            DeepStack.RunOnSufficientStack(() => Paths(operation, counters));

        private static HashSet<(Growth Grown, bool Left)>? Paths(IOperation? operation, HashSet<ILocalSymbol> counters)
        {
            if (!DeepStack.HasSufficientExecutionStack())
            {
                return PathsOnFreshStack(operation, counters);
            }

            var through = new HashSet<(Growth Grown, bool Left)> { (Growth.None, false) };
            switch (operation)
            {
                case null:
                    return through;
                case IBlockOperation block:
                    foreach (IOperation child in block.Operations)
                    {
                        if (Paths(child, counters) is not { } next)
                        {
                            return null;
                        }

                        through = Then(through, next);
                    }

                    return through;
                case IConditionalOperation conditional when !Grows(conditional.Condition, counters):
                    if (Paths(conditional.WhenTrue, counters) is not { } whenTrue || Paths(conditional.WhenFalse, counters) is not { } whenFalse)
                    {
                        return null;
                    }

                    whenTrue.UnionWith(whenFalse);
                    return whenTrue;
                case IBranchOperation { BranchKind: BranchKind.Continue }:
                    return new HashSet<(Growth Grown, bool Left)> { (Growth.None, true) };
                case IReturnOperation { Kind: OperationKind.Return } leaving when !Grows(leaving, counters):
                    return new HashSet<(Growth Grown, bool Left)>();
                default:
                    if (GrownBy(operation) is { } grown && counters.Contains(grown))
                    {
                        return new HashSet<(Growth Grown, bool Left)> { (Growth.One, false) };
                    }

                    return Grows(operation, counters) || operation.DescendantsAndSelf().Any(node => node is IBranchOperation or ILabeledOperation)
                        ? null
                        : through;
            }
        }

        private static bool Grows(IOperation operation, HashSet<ILocalSymbol> counters) =>
            operation.DescendantsAndSelf().Any(node => GrownBy(node) is { } grown && counters.Contains(grown));

        private static HashSet<(Growth Grown, bool Left)> Then(HashSet<(Growth Grown, bool Left)> first, HashSet<(Growth Grown, bool Left)> second)
        {
            var result = new HashSet<(Growth Grown, bool Left)>(first.Where(path => path.Left));
            foreach ((Growth Grown, bool Left) before in first.Where(path => !path.Left))
            {
                result.UnionWith(second.Select(after => (Sum(before.Grown, after.Grown), after.Left)));
            }

            return result;
        }

        private static Growth Sum(Growth first, Growth second)
        {
            if (first == Growth.None)
            {
                return second;
            }

            return second == Growth.None ? first : Growth.Several;
        }

        private static IOperation RootOf(IOperation operation)
        {
            while (operation.Parent is { } parent)
            {
                operation = parent;
            }

            return operation;
        }
    }
}
