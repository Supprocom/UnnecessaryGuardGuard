using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.Engine;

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
                    seed = SeedOf(facts, list, index, loop, seed);
                }
            }

            return seed;
        }

        private static FactState SeedOf(MethodFacts facts, IBlockOperation list, int loopIndex, IForLoopOperation loop, FactState seed)
        {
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
            if (Paths(loop.Body, set) is not { } paths
                || paths.Any(path => path.Grown != 1)
                || !GrownOnlyIn(RootOf(list), loop.Body, set)
                || !LeavesTripCountAlone(loop, trips.Parameter))
            {
                return seed;
            }

            return Related(facts, counters, trips.Read, seed);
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
            if (loop is not { Condition: IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan, OperatorMethod: null } condition, AtLoopBottom.Length: sizeof(byte) }
                || condition.LeftOperand is not ILocalReferenceOperation { Local: { } index }
                || condition.RightOperand is not IPropertyReferenceOperation { Instance: IParameterReferenceOperation { Parameter: { RefKind: RefKind.None or RefKind.In } parameter } } read
                || !IsLibraryCount(read.Property)
                || loop.AtLoopBottom[0] is not IExpressionStatementOperation { Operation: IIncrementOrDecrementOperation { Kind: OperationKind.Increment, Target: ILocalReferenceOperation stepped } }
                || !SymbolEqualityComparer.Default.Equals(stepped.Local, index)
                || !loop.Before.SelectMany(before => before.DescendantsAndSelf()).OfType<IVariableDeclaratorOperation>()
                    .Any(declarator => SymbolEqualityComparer.Default.Equals(declarator.Symbol, index) && StartsAtZero(declarator))
                || loop.Body.DescendantsAndSelf().Any(node => SymbolEqualityComparer.Default.Equals(WrittenBy(node), index)))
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

        private static ISymbol? WrittenBy(IOperation node) =>
            node switch
            {
                IAssignmentOperation assignment => StatementSafety.SymbolOf(assignment.Target),
                IIncrementOrDecrementOperation increment => StatementSafety.SymbolOf(increment.Target),
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => StatementSafety.SymbolOf(CalleeEffects.Unwrap(argument.Value)),
                _ => null,
            };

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
                else if (WrittenBy(node) is ILocalSymbol written && counters.Contains(written)
                    && !(node.Parent is { } parent && GrownBy(parent) is not null && body.Syntax.Span.Contains(parent.Syntax.Span)))
                {
                    return false;
                }
            }

            return true;
        }

        // True when nothing in the loop can change the trip count: the parameter is written nowhere in the method, and the body calls
        // nothing but the counters' own Add and builds only values whose constructor keeps what it is given in itself.
        private static bool LeavesTripCountAlone(IForLoopOperation loop, IParameterSymbol parameter) =>
            !RootOf(loop).DescendantsAndSelf().Any(node => SymbolEqualityComparer.Default.Equals(WrittenBy(node), parameter))
            && loop.Body.DescendantsAndSelf().All(node => node switch
            {
                IInvocationOperation invocation => invocation.Parent is { } statement && GrownBy(statement) is not null,
                IObjectCreationOperation creation => KeepsToItself(creation),
                IAwaitOperation or IDynamicInvocationOperation => false,
                _ => true,
            });

        // A struct of the compilation given only values: a positional record struct, or a constructor that only assigns its own members.
        private static bool KeepsToItself(IObjectCreationOperation creation) =>
            creation is { Initializer: null, Constructor: { ContainingType.IsValueType: true } constructor }
            && constructor.Parameters.All(parameter => parameter.RefKind == RefKind.None && parameter.Type.IsValueType)
            && constructor.DeclaringSyntaxReferences.Length == sizeof(byte)
            && constructor.DeclaringSyntaxReferences[0].GetSyntax() switch
            {
                Microsoft.CodeAnalysis.CSharp.Syntax.RecordDeclarationSyntax => true,
                Microsoft.CodeAnalysis.CSharp.Syntax.ConstructorDeclarationSyntax { Initializer: null, Body: { } body } =>
                    body.Statements.All(statement => statement is Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionStatementSyntax
                    {
                        Expression: Microsoft.CodeAnalysis.CSharp.Syntax.AssignmentExpressionSyntax
                        {
                            Left: Microsoft.CodeAnalysis.CSharp.Syntax.IdentifierNameSyntax left,
                            Right: Microsoft.CodeAnalysis.CSharp.Syntax.IdentifierNameSyntax right,
                        },
                    }
                        && constructor.ContainingType.GetMembers(left.Identifier.ValueText).Any(member => member is IFieldSymbol { IsStatic: false } or IPropertySymbol { IsStatic: false, DeclaringSyntaxReferences.IsEmpty: false } && IsStored(member))
                        && constructor.Parameters.Any(parameter => string.Equals(parameter.Name, right.Identifier.ValueText, StringComparison.Ordinal))),
                _ => false,
            };

        // A field, or an auto-property: writing it runs no code.
        private static bool IsStored(ISymbol member) =>
            member is IFieldSymbol || (member is IPropertySymbol property && FactCalls.IsPlainAutoProperty(property));

        /// <summary>
        /// How each way through the statement ends: how many times it grew a counter (two stands for more than one), and whether it
        /// left the iteration by <c>continue</c>. Null when a way through cannot be followed. A way that leaves the method is not listed.
        /// </summary>
        private static HashSet<(int Grown, bool Left)>? Paths(IOperation? operation, HashSet<ILocalSymbol> counters)
        {
            var through = new HashSet<(int Grown, bool Left)> { (0, false) };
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
                    return new HashSet<(int Grown, bool Left)> { (0, true) };
                case IReturnOperation { Kind: OperationKind.Return } leaving when !Grows(leaving, counters):
                    return new HashSet<(int Grown, bool Left)>();
                default:
                    if (GrownBy(operation) is { } grown && counters.Contains(grown))
                    {
                        return new HashSet<(int Grown, bool Left)> { (1, false) };
                    }

                    return Grows(operation, counters) || operation.DescendantsAndSelf().Any(node => node is IBranchOperation or ILabeledOperation)
                        ? null
                        : through;
            }
        }

        private static bool Grows(IOperation operation, HashSet<ILocalSymbol> counters) =>
            operation.DescendantsAndSelf().Any(node => GrownBy(node) is { } grown && counters.Contains(grown));

        private static HashSet<(int Grown, bool Left)> Then(HashSet<(int Grown, bool Left)> first, HashSet<(int Grown, bool Left)> second)
        {
            var result = new HashSet<(int Grown, bool Left)>(first.Where(path => path.Left));
            foreach ((int Grown, bool Left) before in first.Where(path => !path.Left))
            {
                result.UnionWith(second.Select(after => (Math.Min(before.Grown + after.Grown, sizeof(short)), after.Left)));
            }

            return result;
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
