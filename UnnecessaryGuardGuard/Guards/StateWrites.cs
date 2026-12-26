using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The writes of a scope, and the helpers the "other code handles it" facts share.</summary>
    internal static class StateWrites
    {
        // Known API symbols that change the receiver they are called on: members of the mutable collection types of the base class
        // library, identified by the type symbol (SymbolEqualityComparer against the compilation's own type) and the member. A member of a
        // type of the code base is read through its body instead (callee writes).
        private static readonly string[] MutableCollectionTypes =
        {
            "System.Collections.Generic.List`1", "System.Collections.Generic.HashSet`1", "System.Collections.Generic.SortedSet`1",
            "System.Collections.Generic.Dictionary`2", "System.Collections.Generic.SortedDictionary`2", "System.Collections.Generic.SortedList`2",
            "System.Collections.Generic.Queue`1", "System.Collections.Generic.Stack`1", "System.Collections.Generic.LinkedList`1",
            "System.Collections.Generic.ICollection`1", "System.Collections.Generic.IList`1", "System.Collections.Generic.ISet`1",
            "System.Collections.Generic.IDictionary`2", "System.Collections.Concurrent.ConcurrentDictionary`2",
            "System.Collections.Concurrent.ConcurrentQueue`1", "System.Collections.Concurrent.ConcurrentStack`1",
            "System.Collections.Concurrent.ConcurrentBag`1", "System.Text.StringBuilder", "System.Collections.Generic.PriorityQueue`2",
        };

        private static readonly string[] ChangingMembers =
        {
            "Add", "TryAdd", "AddRange", "Insert", "InsertRange", "Enqueue", "Push", "Remove", "RemoveAt", "RemoveAll", "Clear", "Append", "UnionWith", "ExceptWith", "TryDequeue", "Dequeue", "Pop", "AddFirst", "AddLast",
        };

        private static readonly string[] AddingMembers = { "Add", "TryAdd" };

        /// <summary>True when the call is a known base-library member that changes its receiver (by the type symbol, not a name pattern).</summary>
        public static bool ChangesItsReceiver(IInvocationOperation call) =>
            call.SemanticModel?.Compilation is { } compilation && KnownOf(compilation).Changing.Contains(call.TargetMethod.OriginalDefinition);

        /// <summary>True when the call is a known set or map member that adds and says whether it did (<c>HashSet.Add</c>, <c>TryAdd</c>).</summary>
        public static bool AddsAndSaysSo(IInvocationOperation call) =>
            call.TargetMethod.ReturnType.SpecialType == SpecialType.System_Boolean
            && call.SemanticModel?.Compilation is { } compilation
            && KnownOf(compilation).Adding.Contains(call.TargetMethod.OriginalDefinition);

        private static readonly ConditionalWeakTable<Compilation, KnownMembers> Known = new();

        private static KnownMembers KnownOf(Compilation compilation) =>
            Known.GetValue(compilation, static key => new KnownMembers(Resolve(key, ChangingMembers), Resolve(key, AddingMembers)));

        // The API members are resolved once per compilation from its own references and compared as symbols; no name of a call is compared.
        private static HashSet<ISymbol> Resolve(Compilation compilation, string[] members) =>
            new(
                MutableCollectionTypes
                    .Select(metadataName => UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, metadataName))
                    .OfType<INamedTypeSymbol>()
                    .SelectMany(type => members.SelectMany(member => type.GetMembers(member))),
                SymbolEqualityComparer.Default);

        private sealed record KnownMembers(HashSet<ISymbol> Changing, HashSet<ISymbol> Adding);

        private static readonly ConditionalWeakTable<IOperation, StateWrite[]> ScopeWrites = new();

        /// <summary>Every write in <paramref name="scope"/> except those inside <paramref name="excluded"/>: assignments, increments, mutating calls on a receiver, ref and out arguments.</summary>
        public static List<StateWrite> Of(IOperation scope, IOperation? excluded)
        {
            StateWrite[] all = ScopeWrites.GetValue(scope, static key => CollectAllWrites(key));
            if (excluded is null)
            {
                return new List<StateWrite>(all);
            }

            Microsoft.CodeAnalysis.Text.TextSpan excludedSpan = excluded.Syntax.Span;
            var filtered = new List<StateWrite>(all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                StateWrite write = all[i];
                if (!excludedSpan.Contains(write.Node.Syntax.Span) || !IsInside(write.Node, excluded))
                {
                    filtered.Add(write);
                }
            }

            return filtered;
        }

        private static StateWrite[] CollectAllWrites(IOperation scope)
        {
            var result = new List<StateWrite>();
            foreach (var node in scope.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IAssignmentOperation or IIncrementOrDecrementOperation:
                        foreach (var target in WriteTargets.AssignedBy(node))
                        {
                            AddTarget(result, target, node, content: false);
                        }

                        break;
                    case IInvocationOperation call:
                        if (call.Instance is { } instance && ChangesItsReceiver(call))
                        {
                            AddTarget(result, instance, node, content: true);
                        }

                        foreach (var argument in call.Arguments)
                        {
                            if (argument.Parameter?.RefKind is RefKind.Ref or RefKind.Out)
                            {
                                AddTarget(result, argument.Value, node, content: false);
                            }
                        }

                        break;
                    default:
                        break;
                }
            }

            return result.ToArray();
        }

        /// <summary>True when <paramref name="node"/> is <paramref name="ancestor"/> or lies under it.</summary>
        public static bool IsInside(IOperation node, IOperation ancestor)
        {
            for (var current = node; current is not null; current = current.Parent)
            {
                if (ReferenceEquals(current, ancestor))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The loops around <paramref name="operation"/> inside <paramref name="scope"/>, nearest first.</summary>
        public static List<ILoopOperation> EnclosingLoops(IOperation operation, IOperation scope)
        {
            var loops = new List<ILoopOperation>();
            for (var current = operation.Parent; current is not null && !ReferenceEquals(current, scope); current = current.Parent)
            {
                if (current is ILoopOperation loop)
                {
                    loops.Add(loop);
                }
            }

            return loops;
        }

        /// <summary>The operation that owns <paramref name="operation"/>: the body of its method, or of the lambda or local function it sits in.</summary>
        public static IOperation ScopeOf(IOperation operation)
        {
            var top = operation;
            for (var current = operation.Parent; current is not null; current = current.Parent)
            {
                top = current;
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    break;
                }
            }

            return top;
        }

        /// <summary>The fields, properties, locals and parameters <paramref name="root"/> reads or names.</summary>
        public static IEnumerable<ISymbol> Referenced(IOperation root)
        {
            foreach (var node in root.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IFieldReferenceOperation field:
                        yield return field.Field;
                        break;
                    case IPropertyReferenceOperation property:
                        yield return property.Property;
                        break;
                    case ILocalReferenceOperation local:
                        yield return local.Local;
                        break;
                    case IParameterReferenceOperation parameter:
                        yield return parameter.Parameter;
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>The root symbols (fields, properties, locals, parameters) of an access chain.</summary>
        public static IEnumerable<ISymbol> RootsOf(IOperation? operation)
        {
            if (operation is null)
            {
                yield break;
            }

            var pending = new List<IOperation> { operation };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                var stripped = Strip(pending[last]);
                pending.RemoveAt(last);
                switch (stripped)
                {
                    case IFieldReferenceOperation field:
                        yield return field.Field;
                        if (field.Instance is { } fieldInstance)
                        {
                            pending.Add(fieldInstance);
                        }

                        break;
                    case IPropertyReferenceOperation property:
                        yield return property.Property;
                        if (property.Instance is { } propertyInstance)
                        {
                            pending.Add(propertyInstance);
                        }

                        break;
                    case ILocalReferenceOperation local:
                        yield return local.Local;
                        break;
                    case IParameterReferenceOperation parameter:
                        yield return parameter.Parameter;
                        break;
                    case IArrayElementReferenceOperation element:
                        pending.Add(element.ArrayReference);
                        break;
                    case IBinaryOperation binary:
                        pending.Add(binary.RightOperand);
                        pending.Add(binary.LeftOperand);
                        break;
                    case IInvocationOperation call:
                        PushInvocationSourcesReversed(pending, call);
                        break;
                    case { Kind: OperationKind.None }:
                        if (stripped.ChildOperations.Count > 0)
                        {
                            OperationWalk.PushChildrenReversed(pending, stripped);
                        }

                        break;
                    default:
                        break;
                }
            }
        }

        private static void PushInvocationSourcesReversed(List<IOperation> pending, IInvocationOperation call)
        {
            for (int i = call.Arguments.Length - 1; i >= 0; i--)
            {
                pending.Add(call.Arguments[i].Value);
            }

            if (call.Instance is { } instance)
            {
                pending.Add(instance);
            }
        }

        public static IOperation? Strip(IOperation? operation)
        {
            while (true)
            {
                switch (operation)
                {
                    case IConversionOperation conversion:
                        operation = conversion.Operand;
                        break;
                    case IParenthesizedOperation parenthesized:
                        operation = parenthesized.Operand;
                        break;
                    default:
                        return operation;
                }
            }
        }

        private static void AddTarget(List<StateWrite> result, IOperation target, IOperation node, bool content)
        {
            IOperation? current = target;
            bool isContent = content;
            while (current is not null)
            {
                var stripped = Strip(current);
                switch (stripped)
                {
                    case IArrayElementReferenceOperation element:
                        current = element.ArrayReference;
                        isContent = true;
                        break;
                    case IPropertyReferenceOperation { Property.IsIndexer: true, Instance: { } indexed }:
                        current = indexed;
                        isContent = true;
                        break;
                    case IFieldReferenceOperation field:
                        result.Add(new StateWrite(field.Field, node, isContent));
                        current = field.Instance;
                        isContent = true;
                        break;
                    case IPropertyReferenceOperation property:
                        result.Add(new StateWrite(property.Property, node, isContent));
                        current = property.Instance;
                        isContent = true;
                        break;
                    case ILocalReferenceOperation local:
                        result.Add(new StateWrite(local.Local, node, isContent));
                        return;
                    case IParameterReferenceOperation parameter:
                        result.Add(new StateWrite(parameter.Parameter, node, isContent));
                        return;
                    case { Kind: OperationKind.None }:
                        // A pointer dereference or pointer element access: Roslyn gives it no operation of its own; its children are the pointer and the offset.
                        foreach (var root in stripped.ChildOperations.SelectMany(static child => RootsOf(child)))
                        {
                            result.Add(new StateWrite(root, node, true));
                        }

                        return;
                    default:
                        return;
                }
            }
        }
    }
}
