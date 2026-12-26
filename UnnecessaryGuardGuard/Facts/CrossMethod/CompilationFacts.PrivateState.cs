using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private readonly ConcurrentDictionary<INamedTypeSymbol, Lazy<List<IOperation>>> _typeBodies = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<IMethodSymbol, bool> _pureOwnCtors = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<IFieldSymbol, bool> _thisOnlyFields = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<(ISymbol Field, ISymbol Callee), bool> _fieldNeverWrittenByCallee = new(new MemberFactKeyComparer());
        private readonly ConcurrentDictionary<IMethodSymbol, ImmutableArray<IFieldSymbol>> _readableInstanceFields = new(SymbolEqualityComparer.Default);
        internal sealed record PureOutCallEntry(ImmutableDictionary<int, ValueFact>? Facts, int RefHits, int NonConvHits, PureCallReceipt Receipt);

        private readonly ConcurrentDictionary<CallKey, Tracked<PureCallEntry>> _pureInstanceFieldReturns = new(new CallKeyComparer());
        private readonly ConcurrentDictionary<CallKey, Lazy<Tracked<ValueFact?>>> _instanceFieldReturns = new(new CallKeyComparer());
        private readonly ConcurrentDictionary<CallKey, Tracked<PureOutCallEntry>> _pureOutCallFacts = new(new CallKeyComparer());
        private readonly ConcurrentDictionary<CallKey, Lazy<Tracked<ImmutableDictionary<int, ValueFact>?>>> _outCallFacts = new(new CallKeyComparer());
        private readonly ConcurrentDictionary<(ISymbol Method, ISymbol Field), Lazy<Tracked<ValueFact>>> _receiverFieldFacts = new(new MemberFactKeyComparer());
        private readonly ConcurrentDictionary<IMethodSymbol, Lazy<Tracked<ImmutableArray<(IPropertySymbol Property, ValueFact Fact)>>>> _validatorFacts = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<IMethodSymbol, Lazy<Tracked<ImmutableArray<(int First, int Second)>>>> _equalLengthParams = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<IMethodSymbol, Lazy<Tracked<ImmutableArray<(int ArrayOrdinal, int IndexOrdinal, int Offset)>>>> _arrayIndexPostFacts = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<IMethodSymbol, Lazy<Tracked<ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)>?>>> _reachableMutatorCalls = new(SymbolEqualityComparer.Default);
        private readonly ConcurrentDictionary<ConditionalCtorKey, Lazy<Tracked<FactState?>>> _conditionalCtorExits = new(new ConditionalCtorKeyComparer());

        private readonly record struct ConditionalCtorKey(
            IMethodSymbol Ctor,
            IFieldSymbol ConstrainedBacking,
            ValueFact ConstrainedFact,
            SyntaxNode Creation,
            int Depth);

        private sealed class ConditionalCtorKeyComparer : IEqualityComparer<ConditionalCtorKey>
        {
            public bool Equals(ConditionalCtorKey x, ConditionalCtorKey y) =>
                x.Depth == y.Depth
                && SymbolEqualityComparer.Default.Equals(x.Ctor, y.Ctor)
                && SymbolEqualityComparer.Default.Equals(x.ConstrainedBacking, y.ConstrainedBacking)
                && x.ConstrainedFact.SameAs(y.ConstrainedFact)
                && x.Creation == y.Creation;

            public int GetHashCode(ConditionalCtorKey obj) =>
                unchecked((((SymbolEqualityComparer.Default.GetHashCode(obj.Ctor) * 397)
                    ^ SymbolEqualityComparer.Default.GetHashCode(obj.ConstrainedBacking)) * 31)
                    ^ obj.ConstrainedFact.Range.GetHashCode()
                    ^ obj.Creation.GetHashCode()
                    ^ obj.Depth);
        }

        [ThreadStatic]
        private static HashSet<(ISymbol Method, ISymbol Field)>? _activeReceiverFieldQueries;

        [ThreadStatic]
        private static HashSet<IMethodSymbol>? _activeValidatorQueries;

        [ThreadStatic]
        private static HashSet<IMethodSymbol>? _activeEqualLengthQueries;

        [ThreadStatic]
        private static int _helperEvalDepth;

        [ThreadStatic]
        private static int _untrackedCompFactsTouches;

        internal IOperation? BodyRootOf(IMethodSymbol method) => _bodies.BodyOf(method.OriginalDefinition)?.Root;

        internal bool IsPureOwnInstanceConstructor(IMethodSymbol constructor)
        {
            IMethodSymbol original = constructor.OriginalDefinition;
            if (original.MethodKind != MethodKind.Constructor || original.IsStatic)
            {
                return false;
            }

            if (original.IsImplicitlyDeclared && original.IsDeclaredIn(_compilation))
            {
                return true;
            }

            return _pureOwnCtors.GetOrAdd(original, ctor => BodyRootOf(ctor) is { } root && ConstructorOnlyWritesOwnMembers(root));
        }

        private bool ConstructorOnlyWritesOwnMembers(IOperation root)
        {
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                if (FactCalls.IsKillingCall(node, _compilation))
                {
                    return false;
                }

                if (WrittenConstructorTargetOf(node) is { } target && !IsOwnConstructorTarget(FactContext.Unwrap(target)))
                {
                    return false;
                }
            }

            return true;
        }

        private static IOperation? WrittenConstructorTargetOf(IOperation node) =>
            node switch
            {
                IAssignmentOperation assign => assign.Target,
                IIncrementOrDecrementOperation inc => inc.Target,
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } byRef => byRef.Value,
                _ => null,
            };

        private bool IsOwnConstructorTarget(IOperation target) =>
            target is ILocalReferenceOperation or IDiscardOperation
            || (target is IFieldReferenceOperation { Field.IsStatic: false, Instance: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } })
            || (target is IPropertyReferenceOperation { Property: { IsStatic: false } prop, Instance: IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } }
                && FactCalls.IsPlainAutoProperty(prop, _compilation));

        internal List<IOperation> BodiesOfType(INamedTypeSymbol type)
        {
            INamedTypeSymbol original = type.OriginalDefinition;
            if (_typeBodies.TryGetValue(original, out Lazy<List<IOperation>>? existing) && existing.IsValueCreated)
            {
                return existing.Value;
            }

            return _typeBodies.GetOrAdd(
                original,
                t => new Lazy<List<IOperation>>(() => CollectBodiesOfType(t), System.Threading.LazyThreadSafetyMode.ExecutionAndPublication)).Value;
        }

        private List<IOperation> CollectBodiesOfType(INamedTypeSymbol type)
        {
            var list = new List<IOperation>();
            foreach (ISymbol member in type.GetMembers())
            {
                if (member is IMethodSymbol method && _bodies.BodyOf(method)?.Root is { } root)
                {
                    list.Add(root);
                }
            }

            return list;
        }

        internal ValueFact ReceiverScopedPrivateFieldFact(IMethodSymbol readerMethod, IFieldSymbol field)
        {
            if (CurrentRequest is not null
                || !WellKnown.HasSourceLocation(field, _compilation)
                || field.IsStatic || field.IsConst || field.IsVolatile || field.IsReadOnly
                || field.DeclaredAccessibility != Accessibility.Private
                || FactTypes.FamilyOf(field.Type) != FactFamily.Integer
                || field.ContainingType is not { TypeKind: TypeKind.Class, IsSealed: true } ownerType
                || !SymbolEqualityComparer.Default.Equals(readerMethod.ContainingType?.OriginalDefinition, ownerType.OriginalDefinition)
                || IsShared(field)
                || Routes.EdgesOf(field).Count > 0
                || Routes.UnresolvedSitesOf(field).Count > 0)
            {
                return ValueFact.Top;
            }

            var key = ((ISymbol)readerMethod.OriginalDefinition, (ISymbol)field.OriginalDefinition);
            SolveReceipt.NoteUncacheable();
            HashSet<(ISymbol, ISymbol)> active = _activeReceiverFieldQueries ??= new HashSet<(ISymbol, ISymbol)>(new MemberFactKeyComparer());
            if (!active.Add(key))
            {
                return ValueFact.Top;
            }

            try
            {
                ValueFact narrowed = Remembered(
                    _receiverFieldFacts,
                    _across.ReceiverFieldFacts,
                    key,
                    k => ComputeReceiverScopedPrivateFieldFact((IMethodSymbol)k.Item1, (IFieldSymbol)k.Item2, ownerType));
                if (!narrowed.SameAs(ValueFact.Top))
                {
                    _untrackedCompFactsTouches++;
                }

                return narrowed;
            }
            finally
            {
                active.Remove(key);
            }
        }

        private ValueFact ComputeReceiverScopedPrivateFieldFact(IMethodSymbol readerMethod, IFieldSymbol field, INamedTypeSymbol ownerType)
        {
            if (!AllFieldReferencesAreThisOnly(ownerType, field))
            {
                return ValueFact.Top;
            }

            ValueFact init = InitialFieldFactInSealedClass(ownerType, field);
            if (init.SameAs(ValueFact.Top))
            {
                return ValueFact.Top;
            }

            if (ReachableMutatorCallsOf(readerMethod, ownerType) is not { } mutatorCalls
                || !TryCollectFieldWriters(mutatorCalls, field, out List<(IMethodSymbol Method, ImmutableArray<ValueFact> Args, IOperation Body, List<IOperation> WriteOps)> writers))
            {
                return ValueFact.Top;
            }

            if (writers.Count == 0)
            {
                return init;
            }

            // The rounds end when one changes nothing, or when the fact already holds everything the writers write (it is then a sound answer,
            // and the narrower fact those writes give is used when it holds by itself). Each other round joins what they write into the fact and
            // widens it: an end of a range that moved goes to its limit at once, so every end moves at most once, and the rest of a fact can
            // grow only in the finitely many steps of its null state and float classes. So the rounds end on any field.
            ValueFact current = init;
            bool first = true;
            while (true)
            {
                ValueFact next = JoinMutatorWritesToField(field, writers, current, init);
                if (next.SameAs(current))
                {
                    return current;
                }

                ValueFact joined = current.Join(next);
                if (!first && joined.SameAs(current))
                {
                    return JoinMutatorWritesToField(field, writers, next, init).SameAs(next) ? next : current;
                }

                current = first ? next : WidenPrivateFieldFact(current, joined, field.Type);
                first = false;
            }
        }

        private ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)>? ReachableMutatorCallsOf(IMethodSymbol readerMethod, INamedTypeSymbol ownerType) =>
            Remembered(
                _reachableMutatorCalls,
                _across.ReachableMutators,
                readerMethod.OriginalDefinition,
                target => TryCollectReachableMutatorCalls(target, ownerType, out List<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)> calls)
                    ? calls.ToImmutableArray()
                    : (ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)>?)null);

        private bool TryCollectFieldWriters(
            ImmutableArray<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)> mutatorCalls,
            IFieldSymbol field,
            out List<(IMethodSymbol Method, ImmutableArray<ValueFact> Args, IOperation Body, List<IOperation> WriteOps)> writers)
        {
            writers = new List<(IMethodSymbol, ImmutableArray<ValueFact>, IOperation, List<IOperation>)>();
            for (int i = 0; i < mutatorCalls.Length; i++)
            {
                (IMethodSymbol method, ImmutableArray<ValueFact> args) = mutatorCalls[i];
                if (_bodies.BodyOf(method)?.Root is not { } body)
                {
                    return false;
                }

                List<IOperation> writeOps = FieldWriteOperationsInBody(body, field);
                if (writeOps.Count > 0)
                {
                    writers.Add((method, args, body, writeOps));
                }
            }

            return true;
        }

        private static ValueFact WidenPrivateFieldFact(ValueFact previous, ValueFact next, ITypeSymbol fieldType)
        {
            FactTypes.TryGetRange(fieldType, out Interval bounds);
            long? floor = previous.Range.Hi is < 0
                ? next.NonNegativeFloor
                : (next.NonNegativeFloor == previous.NonNegativeFloor ? next.NonNegativeFloor : null);
            double floatLo = next.FloatRange.Lo.Equals(previous.FloatRange.Lo) ? next.FloatRange.Lo : double.NegativeInfinity;
            double floatHi = next.FloatRange.Hi.Equals(previous.FloatRange.Hi) ? next.FloatRange.Hi : double.PositiveInfinity;
            FloatInterval floatRange = next.FloatRange.IsEmpty ? next.FloatRange : FloatInterval.Range(floatLo, floatHi);
            return new ValueFact(next.Nullness, WidenEnds(previous.Range, next.Range, bounds), next.Floats, floatRange, SmallSet.Top, WidenEnds(previous.Length, next.Length, Interval.Top), floor);
        }

        // An end that did not move stays; an end that moved goes to the end of "bounds".
        private static Interval WidenEnds(Interval previous, Interval next, Interval bounds)
        {
            long? lo = next.Lo == previous.Lo ? next.Lo : bounds.Lo;
            long? hi = next.Hi == previous.Hi ? next.Hi : bounds.Hi;
            Interval widened = Interval.Top;
            if (lo is { } l)
            {
                widened = widened.Meet(Interval.AtLeast(l));
            }

            if (hi is { } h)
            {
                widened = widened.Meet(Interval.AtMost(h));
            }

            return widened;
        }

        private bool AllFieldReferencesAreThisOnly(INamedTypeSymbol ownerType, IFieldSymbol field) =>
            _thisOnlyFields.GetOrAdd(field.OriginalDefinition, targetField => ComputeAllFieldReferencesAreThisOnly(ownerType, targetField));

        private bool ComputeAllFieldReferencesAreThisOnly(INamedTypeSymbol ownerType, IFieldSymbol field)
        {
            foreach (IOperation body in BodiesOfType(ownerType))
            {
                foreach (IFieldReferenceOperation fRef in body.DescendantsAndSelf().OfType<IFieldReferenceOperation>())
                {
                    if (SymbolEqualityComparer.Default.Equals(fRef.Field.OriginalDefinition, field))
                    {
                        if (fRef.Instance is not IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance }
                            || fRef.Parent is IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out }
                            || fRef.Parent is IAddressOfOperation)
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private ValueFact InitialFieldFactInSealedClass(INamedTypeSymbol ownerType, IFieldSymbol field)
        {
            ValueFact initial = InitialValue(field);
            foreach (IMethodSymbol ctor in ownerType.InstanceConstructors)
            {
                if (!ctor.IsImplicitlyDeclared && _bodies.BodyOf(ctor)?.Root is { } root)
                {
                    foreach (IOperation op in root.DescendantsAndSelf())
                    {
                        if (IsWriteToField(op, field, out IOperation? rhs))
                        {
                            if (rhs is not { ConstantValue.HasValue: true })
                            {
                                return ValueFact.Top;
                            }

                            initial = initial.Join(FactEvaluator.FromConstant(rhs.Type, rhs.ConstantValue.Value));
                        }
                    }
                }
            }

            return initial;
        }

        private bool TryCollectReachableMutatorCalls(
            IMethodSymbol readerMethod,
            INamedTypeSymbol ownerType,
            out List<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)> calls)
        {
            calls = new List<(IMethodSymbol, ImmutableArray<ValueFact>)>();
            if (!HasNoUnknownCallers(readerMethod))
            {
                return false;
            }

            IReadOnlyList<CallSite> readerSites = Index.SitesOf(readerMethod);
            if (readerSites.Count == 0)
            {
                return false;
            }

            var worklist = new Queue<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)>();
            var seen = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            foreach (CallSite site in readerSites)
            {
                if (!TryCollectLocalInstanceCalls(site, ownerType, worklist))
                {
                    return false;
                }
            }

            while (worklist.Count > 0)
            {
                var item = worklist.Dequeue();
                calls.Add(item);
                if (seen.Add(item.Method))
                {
                    if (!EnqueueInternalThisCalls(item.Method, item.Args, ownerType, worklist))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private bool TryCollectLocalInstanceCalls(
            CallSite readerSite,
            INamedTypeSymbol ownerType,
            Queue<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)> queue)
        {
            if (readerSite.FunctionRoot is not { } callerRoot
                || readerSite.Function is not { } callerMethod
                || FindInvocationReceiverLocal(callerRoot, readerSite) is not { } instanceLocal
                || !IsNonEscapingNewLocal(callerRoot, instanceLocal, ownerType))
            {
                return false;
            }

            List<IInvocationOperation> matchingCalls = callerRoot.DescendantsAndSelf()
                .OfType<IInvocationOperation>()
                .Where(inv => inv.Instance is ILocalReferenceOperation lRef && SymbolEqualityComparer.Default.Equals(lRef.Local, instanceLocal))
                .ToList();
            if (matchingCalls.Count == 0)
            {
                return true;
            }

            using var scope = EnterLimitsOf(callerRoot);
            MethodFacts? callerFacts = MethodFacts.Create(callerMethod, callerRoot, _isPackable, this, stepLimit: null, RemovedConditionsIn(callerRoot), matchingCalls);
            if (callerFacts is not { Converged: true })
            {
                return false;
            }

            foreach (IInvocationOperation inv in matchingCalls)
            {
                FactState? before = callerFacts.FactsBefore(inv);
                if (before is null)
                {
                    return false;
                }

                if (!before.IsBottom)
                {
                    queue.Enqueue((inv.TargetMethod.OriginalDefinition, EvaluateCallArgs(callerFacts, before, inv)));
                }
            }

            return true;
        }

        private static ILocalSymbol? FindInvocationReceiverLocal(IOperation callerRoot, CallSite site)
        {
            if (site.Call is IInvocationOperation direct)
            {
                return direct.Instance is ILocalReferenceOperation directLocal ? directLocal.Local : null;
            }

            foreach (IInvocationOperation inv in callerRoot.DescendantsAndSelf().OfType<IInvocationOperation>())
            {
                if (inv.Syntax == site.Call.Syntax && inv.Instance is ILocalReferenceOperation lRef)
                {
                    return lRef.Local;
                }
            }

            return null;
        }

        private static bool IsInsideNestedFunction(IOperation operation, IOperation root)
        {
            for (IOperation? current = operation.Parent; current is not null && !ReferenceEquals(current, root); current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsNonEscapingNewLocal(IOperation callerRoot, ILocalSymbol local, INamedTypeSymbol ownerType)
        {
            bool sawNewInit = false;
            foreach (IOperation node in callerRoot.DescendantsAndSelf())
            {
                if (node is IVariableDeclaratorOperation decl && SymbolEqualityComparer.Default.Equals(decl.Symbol, local))
                {
                    sawNewInit = decl.Initializer?.Value is IObjectCreationOperation creation
                        && SymbolEqualityComparer.Default.Equals(creation.Type?.OriginalDefinition, ownerType.OriginalDefinition);
                }
                else if (node is ILocalReferenceOperation lRef && SymbolEqualityComparer.Default.Equals(lRef.Local, local))
                {
                    if (lRef.Parent is not IInvocationOperation inv || !ReferenceEquals(inv.Instance, lRef) || IsInsideNestedFunction(lRef, callerRoot))
                    {
                        return false;
                    }
                }
            }

            return sawNewInit;
        }

        private bool EnqueueInternalThisCalls(
            IMethodSymbol method,
            ImmutableArray<ValueFact> args,
            INamedTypeSymbol ownerType,
            Queue<(IMethodSymbol Method, ImmutableArray<ValueFact> Args)> queue)
        {
            if (_bodies.BodyOf(method)?.Root is not { } body)
            {
                return false;
            }

            List<IInvocationOperation> thisCalls = body.DescendantsAndSelf()
                .OfType<IInvocationOperation>()
                .Where(inv => inv.Instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance }
                    && SymbolEqualityComparer.Default.Equals(inv.TargetMethod.ContainingType?.OriginalDefinition, ownerType.OriginalDefinition))
                .ToList();
            if (thisCalls.Count == 0)
            {
                return true;
            }

            using var scope = EnterLimitsOf(body);
            var seeded = new OpenParameterFacts(this, method, args);
            MethodFacts? facts = MethodFacts.Create(method, body, _isPackable, seeded, stepLimit: null, RemovedConditionsIn(body), thisCalls);
            if (facts is not { Converged: true })
            {
                return false;
            }

            foreach (IInvocationOperation inv in thisCalls)
            {
                FactState? before = facts.FactsBefore(inv);
                if (before is null)
                {
                    return false;
                }

                if (!before.IsBottom)
                {
                    queue.Enqueue((inv.TargetMethod.OriginalDefinition, EvaluateCallArgs(facts, before, inv)));
                }
            }

            return true;
        }

        private static ImmutableArray<ValueFact> EvaluateCallArgs(MethodFacts facts, FactState state, IInvocationOperation inv)
        {
            IMethodSymbol target = inv.TargetMethod.OriginalDefinition;
            var result = new ValueFact[target.Parameters.Length];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = FactTypes.TopOf(target.Parameters[i].Type);
            }

            foreach (IArgumentOperation arg in inv.Arguments)
            {
                if (arg.Parameter is { RefKind: RefKind.None } p && p.Ordinal < result.Length)
                {
                    result[p.Ordinal] = facts.Evaluate(state, arg.Value);
                }
            }

            return ImmutableArray.Create(result);
        }

        private ValueFact JoinMutatorWritesToField(
            IFieldSymbol field,
            List<(IMethodSymbol Method, ImmutableArray<ValueFact> Args, IOperation Body, List<IOperation> WriteOps)> writers,
            ValueFact currentFieldFact,
            ValueFact initialFact)
        {
            ValueFact joined = initialFact;
            for (int i = 0; i < writers.Count; i++)
            {
                (IMethodSymbol method, ImmutableArray<ValueFact> args, IOperation body, List<IOperation> writeOps) = writers[i];
                using var scope = EnterLimitsOf(body);
                var seeded = new FieldAndParameterSeededFacts(this, method, args, field, currentFieldFact);
                MethodFacts? facts = MethodFacts.Create(method, body, _isPackable, seeded, stepLimit: null, RemovedConditionsIn(body), writeOps);
                if (facts is not { Converged: true })
                {
                    return ValueFact.Top;
                }

                joined = CollectFieldWrites(facts, writeOps, field, joined);
                if (joined.SameAs(ValueFact.Top))
                {
                    return ValueFact.Top;
                }
            }

            return joined;
        }

        private static bool BodyTouchesField(IOperation body, IFieldSymbol field) =>
            body.DescendantsAndSelf().OfType<IFieldReferenceOperation>().Any(
                r => SymbolEqualityComparer.Default.Equals(r.Field.OriginalDefinition, field.OriginalDefinition) && IsWriteToField(r.Parent, field, out _));

        private static List<IOperation> FieldWriteOperationsInBody(IOperation body, IFieldSymbol field)
        {
            var writes = new List<IOperation>();
            foreach (IFieldReferenceOperation fRef in body.DescendantsAndSelf().OfType<IFieldReferenceOperation>())
            {
                if (SymbolEqualityComparer.Default.Equals(fRef.Field.OriginalDefinition, field.OriginalDefinition)
                    && fRef.Parent is { } parent
                    && IsWriteToField(parent, field, out _))
                {
                    writes.Add(parent);
                }
            }

            return writes;
        }

        private static ValueFact CollectFieldWrites(MethodFacts facts, List<IOperation> writeOps, IFieldSymbol field, ValueFact joined)
        {
            ValueFact acc = joined;
            foreach (IOperation parent in writeOps)
            {
                if (IsWriteToField(parent, field, out IOperation? rhs))
                {
                    FactState? before = facts.FactsBefore(parent);
                    if (before is { IsBottom: false })
                    {
                        ValueFact? written = EvaluateFieldWrite(facts, before, parent, field, rhs);
                        if (written is null)
                        {
                            return ValueFact.Top;
                        }

                        acc = acc.Join(written);
                    }
                }
            }

            return acc;
        }

        private static ValueFact? EvaluateFieldWrite(MethodFacts facts, FactState before, IOperation writeOp, IFieldSymbol field, IOperation? rhs)
        {
            TrackedValue key = TrackedValue.ForField(field);
            if (writeOp is ISimpleAssignmentOperation { IsRef: false } && rhs is not null)
            {
                return facts.Evaluate(before, rhs);
            }

            // `??=` leaves the old value, already joined, or writes the new one.
            if (writeOp is ICoalesceAssignmentOperation && rhs is not null)
            {
                return facts.Evaluate(before, rhs);
            }

            if (writeOp is ICompoundAssignmentOperation { OperatorMethod: null } compound && rhs is not null)
            {
                return FactArithmetic.Binary(compound.OperatorKind, before.Get(key), facts.Evaluate(before, rhs), field.Type, compound.IsChecked);
            }

            if (writeOp is IIncrementOrDecrementOperation { OperatorMethod: null } inc)
            {
                ValueFact one = FactTypes.TopOf(field.Type).WithRange(Interval.Point(1));
                BinaryOperatorKind op = inc.Kind == OperationKind.Increment ? BinaryOperatorKind.Add : BinaryOperatorKind.Subtract;
                return FactArithmetic.Binary(op, before.Get(key), one, field.Type, inc.IsChecked);
            }

            return null;
        }

        private static bool IsWriteToField(IOperation? op, IFieldSymbol field, out IOperation? rhs)
        {
            rhs = null;
            if (op is ISimpleAssignmentOperation { Target: IFieldReferenceOperation f1 } s && SymbolEqualityComparer.Default.Equals(f1.Field.OriginalDefinition, field.OriginalDefinition))
            {
                rhs = s.Value;
                return true;
            }

            if (op is ICompoundAssignmentOperation { Target: IFieldReferenceOperation f2 } c && SymbolEqualityComparer.Default.Equals(f2.Field.OriginalDefinition, field.OriginalDefinition))
            {
                rhs = c.Value;
                return true;
            }

            if (op is ICoalesceAssignmentOperation { Target: IFieldReferenceOperation f4 } n && SymbolEqualityComparer.Default.Equals(f4.Field.OriginalDefinition, field.OriginalDefinition))
            {
                rhs = n.Value;
                return true;
            }

            // A deconstruction writes the field a value nothing here follows.
            if (op is ITupleOperation tuple
                && tuple.Elements.Any(element => element is IFieldReferenceOperation written
                    && SymbolEqualityComparer.Default.Equals(written.Field.OriginalDefinition, field.OriginalDefinition)
                    && WriteTargets.IsTarget(written)))
            {
                return true;
            }

            return op is IIncrementOrDecrementOperation { Target: IFieldReferenceOperation f3 }
                && SymbolEqualityComparer.Default.Equals(f3.Field.OriginalDefinition, field.OriginalDefinition);
        }

        internal bool CanPreservePrivateFieldAcrossCall(IFieldSymbol field, IMethodSymbol callee) =>
            field is { DeclaredAccessibility: Accessibility.Private, IsStatic: false, IsConst: false, IsVolatile: false, IsReadOnly: false }
            && field.ContainingType is { TypeKind: TypeKind.Class, IsSealed: true } ownerType
            && !IsShared(field)
            && Routes.EdgesOf(field).Count == 0
            && Routes.UnresolvedSitesOf(field).Count == 0
            && AllFieldReferencesAreThisOnly(ownerType, field)
            && MethodNeverWritesPrivateField(callee, field);

        // An SDK call can reach analysed code only through a delegate, an interface or an object it is handed. Only a call whose receiver and
        // arguments are SDK value types, strings or arrays of them is taken to run no code of the analysed assembly.
        private bool IsInertSdkCall(IInvocationOperation call) =>
            call.TargetMethod.MethodKind != MethodKind.DelegateInvoke
            && (call.Instance is null || IsInertSdkType(call.Instance.Type))
            && call.Arguments.All(IsInertArgument);

        // The value as it is written: passing an int[] as an IEnumerable<int> hands over the array, not whatever implements the interface.
        private bool IsInertArgument(IArgumentOperation argument) => IsInertSdkType(FactContext.AsWritten(argument.Value).Type);

        private bool IsInertSdkType(ITypeSymbol? type)
        {
            if (type is IArrayTypeSymbol array)
            {
                return IsInertSdkType(array.ElementType);
            }

            // An SDK struct over a type of ours, such as ArraySegment<Key>, holds our objects.
            for (var holder = type as INamedTypeSymbol; holder is not null; holder = holder.ContainingType)
            {
                if (!holder.TypeArguments.All(IsInertSdkType))
                {
                    return false;
                }
            }

            return type is not null
                && (type.SpecialType == SpecialType.System_String
                    || (type.IsValueType && type is not ITypeParameterSymbol && DotNetAssemblies.ShipsWithSdk(_compilation, type.ContainingAssembly)));
        }

        internal bool MethodNeverWritesPrivateField(IMethodSymbol method, IFieldSymbol field) =>
            _fieldNeverWrittenByCallee.GetOrAdd(
                (field.OriginalDefinition, method.OriginalDefinition),
                pair => MethodNeverWritesPrivateField((IMethodSymbol)pair.Callee, (IFieldSymbol)pair.Field, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)));

        internal ValueFact? InstanceFieldBasedReturnFact(IMethodSymbol method, FactState callerState)
        {
            IMethodSymbol def = method.OriginalDefinition;
            bool replaceable = IsReplaceable(def);
            if (replaceable
                || def.ReturnsVoid
                || _bodies.BodyOf(def)?.Root is not { } body
                || DepthReached(def))
            {
                return null;
            }

            BodyReturnInfo returnInfo = GetReturnInfo(body);
            if (returnInfo.Returns.Count == 0)
            {
                return null;
            }

            ImmutableArray<IFieldSymbol> fields = ReadableInstanceFieldsOf(def, body);
            if (IsReturnFactAlreadyComplete(def) && !HasNarrowedCallerFields(fields, callerState))
            {
                return null;
            }

            SolveReceipt.NoteUncacheable();
            ImmutableArray<ValueFact> fieldFacts = ReadCallerFieldFacts(fields, callerState);
            var key = new CallKey(def, fieldFacts, Backing: null, _helperEvalDepth);
            if (TryFindPureInstanceFieldReturn(key, out ValueFact? pureFact))
            {
                return pureFact;
            }

            if (CurrentRequest is not null || DialHits.Current is null || IsAnswering)
            {
                return ComputeInstanceFieldBasedReturnFact(def, body, fields, fieldFacts, returnInfo, key);
            }

            return Remembered(
                _instanceFieldReturns,
                _across.InstanceFieldReturns,
                key,
                asked => ComputeInstanceFieldBasedReturnFact(asked.Method, body, fields, asked.Arguments, returnInfo, asked));
        }

        private bool HasNarrowedCallerFields(ImmutableArray<IFieldSymbol> fields, FactState callerState)
        {
            if (fields.IsEmpty)
            {
                return false;
            }

            if (callerState.Context.SymbolFacts.SeedsFields)
            {
                return true;
            }

            bool mayHaveReceiverScoped = CurrentRequest is null;
            for (int i = 0; i < fields.Length; i++)
            {
                IFieldSymbol field = fields[i];
                if (callerState.NarrowedFact(TrackedValue.ForField(field)) is not null)
                {
                    return true;
                }

                if (mayHaveReceiverScoped
                    && !field.IsReadOnly
                    && !field.IsConst
                    && !field.IsVolatile
                    && field.DeclaredAccessibility == Accessibility.Private
                    && FactTypes.FamilyOf(field.Type) == FactFamily.Integer
                    && field.ContainingType is { TypeKind: TypeKind.Class, IsSealed: true })
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryFindPureInstanceFieldReturn(CallKey key, out ValueFact? fact)
        {
            if (!_pureInstanceFieldReturns.TryGetValue(key, out Tracked<PureCallEntry>? hit))
            {
                hit = _across.PureInstanceFieldReturns.Find(key, _mode, _removedByTree) is { } acrossHit
                    ? _pureInstanceFieldReturns.GetOrAdd(key, acrossHit)
                    : null;
            }

            if (hit is null || !TryReplayPureReceipt(this, hit.Value.Receipt))
            {
                fact = null;
                return false;
            }

            Footprint.Use(hit.Reads);
            DialHits.Current?.AddEngineHits(hit.Value.RefHits, hit.Value.NonConvHits);
            fact = hit.Value.Fact;
            return true;
        }

        private static ImmutableArray<ValueFact> ReadCallerFieldFacts(ImmutableArray<IFieldSymbol> fields, FactState callerState)
        {
            if (fields.IsEmpty)
            {
                return ImmutableArray<ValueFact>.Empty;
            }

            var values = new ValueFact[fields.Length];
            for (int i = 0; i < fields.Length; i++)
            {
                values[i] = callerState.Get(TrackedValue.ForField(fields[i]));
            }

            return ImmutableArray.Create(values);
        }

        private ImmutableArray<IFieldSymbol> ReadableInstanceFieldsOf(IMethodSymbol def, IOperation body) =>
            _readableInstanceFields.TryGetValue(def, out ImmutableArray<IFieldSymbol> cached)
                ? cached
                : _readableInstanceFields.GetOrAdd(def, target => ComputeReadableInstanceFields(target, body));

        private ImmutableArray<IFieldSymbol> ComputeReadableInstanceFields(IMethodSymbol def, IOperation body)
        {
            INamedTypeSymbol? owner = def.ContainingType?.OriginalDefinition;
            if (owner is null)
            {
                return ImmutableArray<IFieldSymbol>.Empty;
            }

            HashSet<IFieldSymbol>? seen = null;
            ImmutableArray<IFieldSymbol>.Builder? builder = null;
            foreach (IOperation op in OwnAndCalledOnThis(def, body))
            {
                IFieldSymbol? candidate = op switch
                {
                    IFieldReferenceOperation { Field: { IsStatic: false } f } => f.OriginalDefinition,
                    IPropertyReferenceOperation { Property: { IsStatic: false } p } => TrackedValue.BackingFieldOf(p, _compilation)?.OriginalDefinition,
                    _ => null,
                };
                if (candidate is not null
                    && SymbolEqualityComparer.Default.Equals(candidate.ContainingType?.OriginalDefinition, owner)
                    && !Routes.IsSharedResolved(candidate, RouteMode.Strict)
                    && Routes.SharedUnresolvedSitesOf(candidate).Count == 0
                    && (seen ??= new HashSet<IFieldSymbol>(SymbolEqualityComparer.Default)).Add(candidate)
                    && MethodNeverWritesPrivateField(def, candidate))
                {
                    (builder ??= ImmutableArray.CreateBuilder<IFieldSymbol>()).Add(candidate);
                }
            }

            return builder is null ? ImmutableArray<IFieldSymbol>.Empty : builder.ToImmutable();
        }

        // What the body does, and what the helpers it calls on this object do: a field one of them reads is read for the body's caller.
        private IEnumerable<IOperation> OwnAndCalledOnThis(IMethodSymbol def, IOperation body)
        {
            var seen = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default) { def };
            var pending = new Queue<(IOperation Body, int Depth)>();
            pending.Enqueue((body, 0));
            while (pending.Count > 0)
            {
                var (next, depth) = pending.Dequeue();
                foreach (IOperation op in OwnOperations(next))
                {
                    yield return op;
                    if (depth < _limits.CrossMethodDepth
                        && op is IInvocationOperation { Instance: IInstanceReferenceOperation } call
                        && !IsReplaceable(call.TargetMethod.OriginalDefinition)
                        && seen.Add(call.TargetMethod.OriginalDefinition)
                        && _bodies.BodyOf(call.TargetMethod.OriginalDefinition)?.Root is { } called)
                    {
                        pending.Enqueue((called, depth + 1));
                    }
                }
            }
        }

        private ValueFact? ComputeInstanceFieldBasedReturnFact(
            IMethodSymbol def,
            IOperation body,
            ImmutableArray<IFieldSymbol> fields,
            ImmutableArray<ValueFact> fieldFacts,
            BodyReturnInfo returnInfo,
            CallKey key)
        {
            _helperEvalDepth++;
            int touchesBefore = _untrackedCompFactsTouches;
            PureCallReceipt.Builder? outerReceipt = _activeReceipt;
            var receiptBuilder = new PureCallReceipt.Builder();
            _activeReceipt = receiptBuilder;
            DialHits? outerDials = DialHits.Current;
            var callDials = new DialHits(outerDials);
            using DialHits.Scope dialScope = callDials.Enter();
            try
            {
                using var scope = EnterLimitsOf(body);
                var seeded = new SnapshotThisFieldSeededFacts(this, def, fields, fieldFacts, receiptBuilder);
                IReadOnlyList<IOperation>? asked = returnInfo.ValueOperations.Count > 0 ? returnInfo.ValueOperations : null;
                Footprint reads;
                ValueFact? joined = null;
                using (Footprint.Record(out reads))
                {
                    MethodFacts? facts = MethodFacts.Create(def, body, _isPackable, seeded, stepLimit: null, RemovedConditionsIn(body), asked);
                    joined = facts is { Converged: true } ? JoinReturnedFacts(facts, returnInfo.Returns) : null;
                }

                outerDials?.AddEngineHits(callDials.RefinementDepth, callDials.NonConvergence);
                if (!receiptBuilder.Uncacheable && _untrackedCompFactsTouches == touchesBefore)
                {
                    PureCallReceipt builtReceipt = receiptBuilder.Build();
                    outerReceipt?.Merge(builtReceipt);
                    var tracked = new Tracked<PureCallEntry>(new PureCallEntry(joined, callDials.RefinementDepth, callDials.NonConvergence, builtReceipt), reads);
                    _pureInstanceFieldReturns.TryAdd(key, tracked);
                    if (outerDials is not null)
                    {
                        _across.PureInstanceFieldReturns.Add(key, _mode, tracked, reads);
                    }
                }
                else
                {
                    if (outerReceipt is not null)
                    {
                        outerReceipt.Uncacheable = true;
                    }

                    _untrackedCompFactsTouches++;
                }

                return joined;
            }
            finally
            {
                _activeReceipt = outerReceipt;
                _helperEvalDepth--;
            }
        }

        internal ImmutableArray<(IPropertySymbol Property, ValueFact Fact)> ValidatorPostFactsOf(IMethodSymbol method)
        {
            IMethodSymbol key = method.OriginalDefinition;
            bool replaceable = key.IsAbstract || key.IsVirtual || (key.IsOverride && !key.IsSealed);
            if (replaceable
                || !key.ReturnsVoid
                || !key.Parameters.IsEmpty
                || key.IsStatic
                || key.ContainingType is not { TypeKind: TypeKind.Class, IsSealed: true })
            {
                return ImmutableArray<(IPropertySymbol, ValueFact)>.Empty;
            }

            HashSet<IMethodSymbol> active = _activeValidatorQueries ??= new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            if (!active.Add(key))
            {
                SolveReceipt.Current?.RecordNoValidatorFacts(key);
                return ImmutableArray<(IPropertySymbol, ValueFact)>.Empty;
            }

            try
            {
                ImmutableArray<(IPropertySymbol Property, ValueFact Fact)> result = Remembered(_validatorFacts, _across.ValidatorFacts, key, ComputeValidatorPostFacts);
                if (!result.IsDefaultOrEmpty)
                {
                    _untrackedCompFactsTouches++;
                    SolveReceipt.NoteUncacheable();
                }
                else
                {
                    SolveReceipt.Current?.RecordNoValidatorFacts(key);
                }

                return result;
            }
            finally
            {
                active.Remove(key);
            }
        }

        private ImmutableArray<(IPropertySymbol Property, ValueFact Fact)> ComputeValidatorPostFacts(IMethodSymbol method)
        {
            bool replaceable = method.IsAbstract || method.IsVirtual || (method.IsOverride && !method.IsSealed);
            if (replaceable
                || !method.ReturnsVoid
                || !method.Parameters.IsEmpty
                || method.IsStatic
                || method.ContainingType is not { TypeKind: TypeKind.Class, IsSealed: true } ownerType
                || _bodies.BodyOf(method)?.Root is not { } body
                || !IsPureValidatorBody(body))
            {
                return ImmutableArray<(IPropertySymbol, ValueFact)>.Empty;
            }

            using var scope = EnterLimitsOf(body);
            var openFields = new SeededFacts(this, ownerType, isStatic: false, f => FactTypes.TopOf(f.Type));
            MethodFacts? facts = MethodFacts.Create(method, body, _isPackable, openFields, stepLimit: null, RemovedConditionsIn(body));
            if (facts is not { Converged: true } || !facts.TryGetExitState(out FactState? exit) || exit is null || exit.IsBottom)
            {
                return ImmutableArray<(IPropertySymbol, ValueFact)>.Empty;
            }

            var builder = ImmutableArray.CreateBuilder<(IPropertySymbol, ValueFact)>();
            foreach (IPropertySymbol prop in ownerType.GetMembers().OfType<IPropertySymbol>())
            {
                if (TrackedValue.BackingFieldOf(prop, _compilation) is { } backing)
                {
                    ValueFact narrowed = exit.Get(TrackedValue.ForField(backing));
                    if (!narrowed.SameAs(FactTypes.TopOf(backing.Type)))
                    {
                        builder.Add((prop, narrowed));
                    }
                }
            }

            return builder.ToImmutable();
        }

        private bool IsPureValidatorBody(IOperation body)
        {
            foreach (IOperation node in body.DescendantsAndSelf())
            {
                if (node is IAssignmentOperation or IIncrementOrDecrementOperation or IDeconstructionAssignmentOperation or IAwaitOperation)
                {
                    return false;
                }

                if (node is IInvocationOperation inv && ThrowHelperOf(inv.TargetMethod) is null && !FactCalls.IsOperationTable(inv.TargetMethod))
                {
                    return false;
                }
            }

            return true;
        }

        // Two get-only instance properties of a sealed class whose constructors each set them themselves: a constructor that
        // hands over to another one is not judged by its own body. A struct counts as sealed, but default(T) and an array element
        // are instances no constructor made.
        private bool AreSetOnlyByTheConstructors(INamedTypeSymbol type, IPropertySymbol first, IPropertySymbol second) =>
            type is { TypeKind: TypeKind.Class, IsSealed: true }
            && first is { SetMethod: null, IsStatic: false }
            && second is { SetMethod: null, IsStatic: false }
            && !type.InstanceConstructors.Any(constructor => constructor.DeclarationsIn(_compilation).Any(static reference =>
                reference.GetSyntax() is ConstructorDeclarationSyntax { Initializer.ThisOrBaseKeyword.RawKind: (int)SyntaxKind.ThisKeyword }));

        internal ValueFact ConditionalPropertyFactOf(
            INamedTypeSymbol closedType,
            IPropertySymbol constrainedProp,
            ValueFact constrainedFact,
            IPropertySymbol queriedProp)
        {
            if (CurrentRequest is not null
                || !AreSetOnlyByTheConstructors(closedType, constrainedProp, queriedProp)
                || Routes.Uninvited.ContainsKey(closedType.OriginalDefinition)
                || TrackedValue.BackingFieldOf(constrainedProp, _compilation) is not { } constrainedBacking
                || TrackedValue.BackingFieldOf(queriedProp, _compilation) is not { } queriedBacking)
            {
                return ValueFact.Top;
            }

            // The queried value is what any of the creations can leave: every one has to be read.
            ValueFact? joined = null;
            foreach (IMethodSymbol ctor in closedType.InstanceConstructors)
            {
                // Reflection that writes what the constructor is given, or what it leaves.
                if (DepthReached(ctor)
                    || !HasNoUnknownCallers(ctor)
                    || ctor.Parameters.Cast<ISymbol>().Append(constrainedProp).Append(queriedProp).Append(constrainedBacking).Append(queriedBacking)
                        .Any(key => Routes.EdgesOf(key.OriginalDefinition).Count > 0 || HasUnresolvedRouteTo(key.OriginalDefinition)))
                {
                    return ValueFact.Top;
                }

                foreach (CallSite site in Index.SitesOf(ctor))
                {
                    ValueFact left = QueriedAfter(ctor, site, constrainedBacking, queriedBacking, constrainedFact);
                    joined = joined is { } before ? before.Join(left) : left;
                }
            }

            ValueFact narrowed = joined ?? ValueFact.Top;
            if (!narrowed.SameAs(ValueFact.Top))
            {
                _untrackedCompFactsTouches++;
                SolveReceipt.NoteUncacheable();
            }

            return narrowed;
        }

        // What one creation leaves in the queried field when the constrained property holds the constrained fact.
        private ValueFact QueriedAfter(
            IMethodSymbol ctor,
            CallSite site,
            IFieldSymbol constrainedBacking,
            IFieldSymbol queriedBacking,
            ValueFact constrainedFact)
        {
            if (_bodies.BodyOf(ctor)?.Root is not { } ctorBody
                || site.Function is not { } callerMethod
                || site.FunctionRoot is not { } callerRoot
                || FindAssignedCtorParameter(ctorBody, constrainedBacking) is not { } constrainedCtorParam
                || site.Arguments.FirstOrDefault(a => SymbolEqualityComparer.Default.Equals(a.Parameter?.OriginalDefinition, constrainedCtorParam.OriginalDefinition)) is not { } callerArg
                || FactContext.Unwrap(callerArg.Value) is not IPropertyReferenceOperation { Instance: IParameterReferenceOperation { Parameter: var callerOwnerParam }, Property: var callerOwnerProp })
            {
                return ValueFact.Top;
            }

            var ctorKey = new ConditionalCtorKey(ctor.OriginalDefinition, constrainedBacking.OriginalDefinition, constrainedFact, site.Call.Syntax, _helperEvalDepth);
            FactState? ctorExit = DialHits.Current is not null && !IsAnswering
                ? Remembered(
                    _conditionalCtorExits,
                    _across.ConditionalCtorExits,
                    ctorKey,
                    _ => EvaluateConditionalConstructorExit(ctor, ctorBody, site, callerMethod, callerRoot, callerOwnerParam, callerOwnerProp, constrainedFact))
                : EvaluateConditionalConstructorExit(ctor, ctorBody, site, callerMethod, callerRoot, callerOwnerParam, callerOwnerProp, constrainedFact);
            return ctorExit is { IsBottom: false }
                ? ctorExit.Get(TrackedValue.ForField(queriedBacking))
                : ValueFact.Top;
        }

        private FactState? EvaluateConditionalConstructorExit(
            IMethodSymbol ctor,
            IOperation ctorBody,
            CallSite site,
            IMethodSymbol callerMethod,
            IOperation callerRoot,
            IParameterSymbol callerOwnerParam,
            IPropertySymbol callerOwnerProp,
            ValueFact constrainedFact)
        {
            _helperEvalDepth++;
            try
            {
                if (FindCreationOperation(callerRoot, site) is not { } creationOp)
                {
                    return null;
                }

                using var scope = EnterLimitsOf(callerRoot);
                var seededCaller = new MemberSeededFacts(this, callerOwnerParam, callerOwnerProp, constrainedFact);
                MethodFacts? callerFacts = MethodFacts.Create(callerMethod, callerRoot, _isPackable, seededCaller, stepLimit: null, RemovedConditionsIn(callerRoot), new IOperation[] { creationOp });
                if (callerFacts is not { Converged: true }
                    || callerFacts.FactsBefore(creationOp) is not { IsBottom: false } atCreation)
                {
                    return null;
                }

                var ctorArgs = new ValueFact[ctor.Parameters.Length];
                for (int i = 0; i < ctorArgs.Length; i++)
                {
                    ctorArgs[i] = FactTypes.TopOf(ctor.Parameters[i].Type);
                }

                foreach (IArgumentOperation arg in creationOp.Arguments)
                {
                    if (arg.Parameter is { RefKind: RefKind.None } p && p.Ordinal < ctorArgs.Length)
                    {
                        ctorArgs[p.Ordinal] = callerFacts.Evaluate(atCreation, arg.Value);
                    }
                }

                using var ctorScope = EnterLimitsOf(ctorBody);
                MethodFacts? ctorFacts = MethodFacts.Create(ctor, ctorBody, _isPackable, new OpenParameterFacts(this, ctor, ImmutableArray.Create(ctorArgs)), stepLimit: null, RemovedConditionsIn(ctorBody));
                return ctorFacts is { Converged: true } && ctorFacts.TryGetExitState(out FactState? ctorExit) && ctorExit is { IsBottom: false }
                    ? ctorExit
                    : null;
            }
            finally
            {
                _helperEvalDepth--;
            }
        }

        private IParameterSymbol? FindAssignedCtorParameter(IOperation ctorBody, IFieldSymbol backingField)
        {
            foreach (ISimpleAssignmentOperation assign in ctorBody.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>())
            {
                bool matchesTarget = (assign.Target is IFieldReferenceOperation f && SymbolEqualityComparer.Default.Equals(f.Field, backingField))
                    || (assign.Target is IPropertyReferenceOperation propRef && SymbolEqualityComparer.Default.Equals(TrackedValue.BackingFieldOf(propRef.Property, _compilation), backingField));
                if (matchesTarget && FactContext.Unwrap(assign.Value) is IParameterReferenceOperation p)
                {
                    return p.Parameter;
                }
            }

            return null;
        }

        private static IObjectCreationOperation? FindCreationOperation(IOperation callerRoot, CallSite site) =>
            site.Call as IObjectCreationOperation
            ?? callerRoot.DescendantsAndSelf().OfType<IObjectCreationOperation>().FirstOrDefault(c => c.Syntax == site.Call.Syntax);

        internal ImmutableDictionary<int, ValueFact>? OutFactsOfCall(IMethodSymbol method, ImmutableArray<ValueFact> inArguments)
        {
            IMethodSymbol def = method.OriginalDefinition;
            bool replaceable = def.IsAbstract || def.IsVirtual || (def.IsOverride && !def.IsSealed);
            if (replaceable
                || def.DeclaredAccessibility != Accessibility.Private
                || !def.ReturnsVoid
                || def.MethodKind != MethodKind.Ordinary
                || def.IsAsync || def.IsExtern
                || !def.Parameters.Any(static p => p.RefKind == RefKind.None)
                || !def.Parameters.Any(static p => p.RefKind == RefKind.Out)
                || _bodies.BodyOf(def)?.Root is not { } body
                || DepthReached(def))
            {
                return null;
            }

            SolveReceipt.Builder? outerSolveReceipt = SolveReceipt.Current;
            using SolveReceipt.Scope suspendedSolve = SolveReceipt.Suspend();
            ImmutableDictionary<int, ValueFact>? result = EvaluateEligibleOutCall(def, body, inArguments);
            outerSolveReceipt?.RecordOutCall(def, inArguments, result);
            return result;
        }

        private ImmutableDictionary<int, ValueFact>? EvaluateEligibleOutCall(
            IMethodSymbol def,
            IOperation body,
            ImmutableArray<ValueFact> inArguments)
        {
            var key = new CallKey(def, inArguments, null, _helperEvalDepth);
            if (TryFindPureOutCallFacts(key, out ImmutableDictionary<int, ValueFact>? pureFacts))
            {
                return pureFacts;
            }

            if (CurrentRequest is not null || DialHits.Current is null || IsAnswering)
            {
                return ComputeOutFactsOfCall(def, body, inArguments, key);
            }

            return Remembered(
                _outCallFacts,
                _across.OutCallFacts,
                key,
                asked => ComputeOutFactsOfCall(asked.Method, body, asked.Arguments, asked));
        }

        private bool TryFindPureOutCallFacts(CallKey key, out ImmutableDictionary<int, ValueFact>? outFacts)
        {
            if (!_pureOutCallFacts.TryGetValue(key, out Tracked<PureOutCallEntry>? hit))
            {
                hit = _across.PureOutCallFacts.Find(key, _mode, _removedByTree) is { } acrossHit
                    ? _pureOutCallFacts.GetOrAdd(key, acrossHit)
                    : null;
            }

            if (hit is null || !TryReplayPureReceipt(this, hit.Value.Receipt))
            {
                outFacts = null;
                return false;
            }

            Footprint.Use(hit.Reads);
            DialHits.Current?.AddEngineHits(hit.Value.RefHits, hit.Value.NonConvHits);
            outFacts = hit.Value.Facts;
            return true;
        }

        private ImmutableDictionary<int, ValueFact>? ComputeOutFactsOfCall(
            IMethodSymbol def,
            IOperation body,
            ImmutableArray<ValueFact> inArguments,
            CallKey pureKey)
        {
            _helperEvalDepth++;
            int touchesBefore = _untrackedCompFactsTouches;
            PureCallReceipt.Builder? outerReceipt = _activeReceipt;
            var receiptBuilder = new PureCallReceipt.Builder();
            _activeReceipt = receiptBuilder;
            DialHits? outerDials = DialHits.Current;
            var callDials = new DialHits(outerDials);
            using DialHits.Scope dialScope = callDials.Enter();
            try
            {
                using var scope = EnterLimitsOf(body);
                Footprint reads;
                ImmutableDictionary<int, ValueFact>? computed;
                using (Footprint.Record(out reads))
                {
                    computed = SolveOutFactsBody(def, body, inArguments, receiptBuilder);
                }

                outerDials?.AddEngineHits(callDials.RefinementDepth, callDials.NonConvergence);
                PublishPureOutCallResult(pureKey, computed, callDials, receiptBuilder, outerReceipt, touchesBefore, outerDials, reads);
                return computed;
            }
            finally
            {
                _activeReceipt = outerReceipt;
                _helperEvalDepth--;
            }
        }

        private ImmutableDictionary<int, ValueFact>? SolveOutFactsBody(
            IMethodSymbol def,
            IOperation body,
            ImmutableArray<ValueFact> inArguments,
            PureCallReceipt.Builder receiptBuilder)
        {
            MethodFacts? facts = MethodFacts.Create(def, body, _isPackable, new OpenParameterFacts(this, def, inArguments, receiptBuilder), stepLimit: null, RemovedConditionsIn(body));
            if (facts is not { Converged: true } || !facts.TryGetExitState(out FactState? exit) || exit is not { IsBottom: false })
            {
                return null;
            }

            var builder = ImmutableDictionary.CreateBuilder<int, ValueFact>();
            foreach (IParameterSymbol param in def.Parameters)
            {
                if (param.RefKind == RefKind.Out)
                {
                    builder[param.Ordinal] = exit.Get(TrackedValue.ForParameter(param));
                }
            }

            return builder.ToImmutable();
        }

        private void PublishPureOutCallResult(
            CallKey pureKey,
            ImmutableDictionary<int, ValueFact>? computed,
            DialHits callDials,
            PureCallReceipt.Builder receiptBuilder,
            PureCallReceipt.Builder? outerReceipt,
            int touchesBefore,
            DialHits? outerDials,
            Footprint reads)
        {
            if (!receiptBuilder.Uncacheable && _untrackedCompFactsTouches == touchesBefore)
            {
                PureCallReceipt builtReceipt = receiptBuilder.Build();
                outerReceipt?.Merge(builtReceipt);
                var tracked = new Tracked<PureOutCallEntry>(new PureOutCallEntry(computed, callDials.RefinementDepth, callDials.NonConvergence, builtReceipt), reads);
                _pureOutCallFacts.TryAdd(pureKey, tracked);
                if (outerDials is not null)
                {
                    _across.PureOutCallFacts.Add(pureKey, _mode, tracked, reads);
                }
            }
            else
            {
                if (outerReceipt is not null)
                {
                    outerReceipt.Uncacheable = true;
                }

                _untrackedCompFactsTouches++;
            }
        }

        internal ImmutableArray<(int First, int Second)> EqualLengthParameterPairsOf(IMethodSymbol method)
        {
            IMethodSymbol key = method.OriginalDefinition;
            HashSet<IMethodSymbol> active = _activeEqualLengthQueries ??= new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            if (!active.Add(key))
            {
                return ImmutableArray<(int, int)>.Empty;
            }

            try
            {
                return Remembered(_equalLengthParams, _across.EqualLengthParams, key, ComputeEqualLengthParameterPairs);
            }
            finally
            {
                active.Remove(key);
            }
        }

        private ImmutableArray<(int First, int Second)> ComputeEqualLengthParameterPairs(IMethodSymbol method)
        {
            // UGG override: UGG7001
            // Why: the 1 follows from the question: a pair of parameters of equal length needs two, so one or none has no pair.
            if (method.Parameters is [] or [_])
            {
                return ImmutableArray<(int, int)>.Empty;
            }

            // A call that names any slot the method overrides may run it, so every slot's callers count, and every slot must be one
            // that nothing but the calls the index holds can reach.
            var allSites = new List<CallSite>();
            for (IMethodSymbol? slot = method; slot is not null; slot = slot.OverriddenMethod?.OriginalDefinition)
            {
                if (!HasNoUnshownRoute(slot))
                {
                    return ImmutableArray<(int, int)>.Empty;
                }

                allSites.AddRange(Index.SitesOf(slot));
            }

            if (allSites.Count == 0)
            {
                return ImmutableArray<(int, int)>.Empty;
            }

            var builder = ImmutableArray.CreateBuilder<(int, int)>();
            for (int i = 0; i < method.Parameters.Length; i++)
            {
                for (int j = i + 1; j < method.Parameters.Length; j++)
                {
                    if (FactContext.IsSpanType(method.Parameters[i].Type, _compilation)
                        && FactContext.IsSpanType(method.Parameters[j].Type, _compilation)
                        && allSites.All(site => ArgumentsHaveIdenticalSliceLength(site, i, j)))
                    {
                        builder.Add((i, j));
                    }
                }
            }

            return builder.ToImmutable();
        }

        private static bool ArgumentsHaveIdenticalSliceLength(CallSite site, int firstOrdinal, int secondOrdinal)
        {
            IArgumentOperation? a1 = site.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == firstOrdinal);
            IArgumentOperation? a2 = site.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == secondOrdinal);
            if (a1 is null || a2 is null)
            {
                return false;
            }

            return TryExtractSpanSliceLength(a1.Value) is { } len1
                && TryExtractSpanSliceLength(a2.Value) is { } len2
                && StatementSafetySymbolEquals(len1, len2)
                && StaysAcrossArguments(site, len1);
        }

        // The two cuts read the length at different times: nothing among the arguments may write it, nor may another name for it
        // or a lambda or local function, which an argument could run.
        private static bool StaysAcrossArguments(CallSite site, IOperation length)
        {
            return PlainVariableReadBy(length) is { } held
                && site.FunctionRoot is { } root
                && !Outermost(root).Descendants().Any(use =>
                    SymbolEqualityComparer.Default.Equals(
                        use switch
                        {
                            ILocalReferenceOperation local => local.Local,
                            IParameterReferenceOperation parameter => parameter.Parameter,
                            _ => null,
                        },
                        held)
                    && IsWriteOrAlias(use.Syntax)
                    && (use.Syntax.Parent is RefExpressionSyntax
                        || IsAddressOrRefArgument(use.Syntax)
                        || IsInNestedFunction(use)
                        || site.Arguments.Any(argument => argument.Syntax.Span.Contains(use.Syntax.Span))));
        }

        // The local or parameter the expression reads; null for a ref local, a ref parameter and any other expression.
        private static ISymbol? PlainVariableReadBy(IOperation value) =>
            value switch
            {
                ILocalReferenceOperation { Local: { RefKind: RefKind.None } local } => local,
                IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } parameter } => parameter,
                _ => null,
            };

        // `&n` and `ref n` handed to a call can leave another name for n behind: a pointer, a returned ref or a ref field.
        private static bool IsAddressOrRefArgument(SyntaxNode use) =>
            use.Parent is ArgumentSyntax { RefKindKeyword.RawKind: (int)SyntaxKind.RefKeyword }
            || use.Parent is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression };

        private static bool IsInNestedFunction(IOperation operation) => EnclosingFunctionOf(operation) is not null;

        private static IOperation? EnclosingFunctionOf(IOperation operation)
        {
            for (IOperation? parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return parent;
                }
            }

            return null;
        }

        // UGG override: UGG7001
        // Why: the source of the 2 is the .NET signature: Span<T>.Slice(start, length) takes two arguments, and the length is the second.
        private static IOperation? TryExtractSpanSliceLength(IOperation expr) =>
            FactContext.Unwrap(expr) is IInvocationOperation sliceCall
            && string.Equals(sliceCall.TargetMethod.Name, "Slice", StringComparison.Ordinal)
            && sliceCall.Arguments.Length == 2
            && WellKnown.IsLibraryType(sliceCall.TargetMethod.ContainingType, "System.Span`1", "System.ReadOnlySpan`1")
                ? FactContext.Unwrap(sliceCall.Arguments[1].Value)
                : null;

        private static bool StatementSafetySymbolEquals(IOperation first, IOperation second) =>
            (first, second) switch
            {
                (ILocalReferenceOperation l1, ILocalReferenceOperation l2) => SymbolEqualityComparer.Default.Equals(l1.Local, l2.Local),
                (IParameterReferenceOperation p1, IParameterReferenceOperation p2) => SymbolEqualityComparer.Default.Equals(p1.Parameter, p2.Parameter),
                _ => false,
            };

        internal ImmutableArray<(int ArrayOrdinal, int IndexOrdinal, int Offset)> ArrayIndexPostFactsOf(IMethodSymbol method) =>
            Remembered(_arrayIndexPostFacts, _across.ArrayIndexPostFacts, method.OriginalDefinition, ComputeArrayIndexPostFacts);

        private ImmutableArray<(int ArrayOrdinal, int IndexOrdinal, int Offset)> ComputeArrayIndexPostFacts(IMethodSymbol method)
        {
            bool replaceable = method.IsAbstract || method.IsVirtual || (method.IsOverride && !method.IsSealed);
            // UGG override: UGG7001
            // Why: the source of the 2 is the fact computed here: it relates an array parameter to an index parameter, so there are at least two.
            if (replaceable
                || method.MethodKind != MethodKind.Ordinary
                || method.IsAsync
                || method.IsExtern
                || method.Parameters.Length < 2
                || !method.Parameters.Any(static p => p.RefKind == RefKind.None && p.Type is IArrayTypeSymbol { IsSZArray: true })
                || _bodies.BodyOf(method)?.Root is not IMethodBodyOperation { BlockBody: { } block, ExpressionBody: null }
                || block.DescendantsAndSelf().Any(static n => n.Kind is OperationKind.Try or OperationKind.YieldReturn or OperationKind.YieldBreak or OperationKind.Labeled))
            {
                return ImmutableArray<(int, int, int)>.Empty;
            }

            var builder = ImmutableArray.CreateBuilder<(int, int, int)>();
            foreach (IOperation statement in block.Operations)
            {
                if (TryExtractUnconditionalArrayAccess(statement, block) is { } access)
                {
                    builder.Add(access);
                }

                if (statement.DescendantsAndSelf().Any(static n => n is IReturnOperation))
                {
                    break;
                }
            }

            return builder.ToImmutable();
        }

        private static (int ArrayOrdinal, int IndexOrdinal, int Offset)? TryExtractUnconditionalArrayAccess(IOperation statement, IOperation body)
        {
            IArrayElementReferenceOperation? elem = statement switch
            {
                IExpressionStatementOperation { Operation: IAssignmentOperation { Target: IArrayElementReferenceOperation targetElem } } => targetElem,
                IReturnOperation { ReturnedValue: { } ret } => FactContext.Unwrap(ret) as IArrayElementReferenceOperation,
                _ => null,
            };
            if (elem is null
                || FactContext.Unwrap(elem.ArrayReference) is not IParameterReferenceOperation { Parameter: { RefKind: RefKind.None, Type: IArrayTypeSymbol { IsSZArray: true } } arrParam }
                || IsParameterWrittenInBody(body, arrParam)
                || TryExtractParameterPlusNonNegativeOffset(elem.Indices[0]) is not { } indexAndOffset
                || IsParameterWrittenInBody(body, indexAndOffset.Param))
            {
                return null;
            }

            return (arrParam.Ordinal, indexAndOffset.Param.Ordinal, indexAndOffset.Offset);
        }

        private static (IParameterSymbol Param, int Offset)? TryExtractParameterPlusNonNegativeOffset(IOperation indexExpr)
        {
            IOperation core = FactContext.Unwrap(indexExpr);
            if (core is IParameterReferenceOperation { Parameter: { RefKind: RefKind.None, Type.SpecialType: SpecialType.System_Int32 } directParam })
            {
                return (directParam, 0);
            }

            if (core is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, IsChecked: false, OperatorMethod: null } add)
            {
                return null;
            }

            if (FactContext.Unwrap(add.LeftOperand) is IParameterReferenceOperation { Parameter: { RefKind: RefKind.None, Type.SpecialType: SpecialType.System_Int32 } leftParam }
                && add.RightOperand.ConstantValue is { HasValue: true } rightCv
                && ConstantReads.IntegerOfConstant(rightCv.Value) is >= 0 and <= int.MaxValue and var rightOff)
            {
                return (leftParam, (int)rightOff);
            }

            return FactContext.Unwrap(add.RightOperand) is IParameterReferenceOperation { Parameter: { RefKind: RefKind.None, Type.SpecialType: SpecialType.System_Int32 } rightParam }
                && add.LeftOperand.ConstantValue is { HasValue: true } leftCv
                && ConstantReads.IntegerOfConstant(leftCv.Value) is >= 0 and <= int.MaxValue and var leftOff
                    ? (rightParam, (int)leftOff)
                    : null;
        }

        private static bool IsParameterWrittenInBody(IOperation body, IParameterSymbol parameter)
        {
            IParameterSymbol target = parameter.OriginalDefinition;
            foreach (IOperation node in body.DescendantsAndSelf())
            {
                IEnumerable<IOperation> writtenOrAddressed = node is IAddressOfOperation address
                    ? new[] { address.Reference }
                    : WriteTargets.TargetsOf(node);
                if (writtenOrAddressed.Any(written => FactContext.Unwrap(written) is IParameterReferenceOperation pRef
                    && SymbolEqualityComparer.Default.Equals(pRef.Parameter.OriginalDefinition, target)))
                {
                    return true;
                }
            }

            return false;
        }

        private sealed class FieldAndParameterSeededFacts : ISymbolFacts
        {
            private readonly CompilationFacts _inner;
            private readonly IMethodSymbol _method;
            private readonly ImmutableArray<ValueFact> _args;
            private readonly IFieldSymbol _field;
            private readonly ValueFact _fieldFact;

            public FieldAndParameterSeededFacts(CompilationFacts inner, IMethodSymbol method, ImmutableArray<ValueFact> args, IFieldSymbol field, ValueFact fieldFact)
            {
                _inner = inner;
                _method = method;
                _args = args;
                _field = field;
                _fieldFact = fieldFact;
            }

            public Action<ClassOne.ProofReason>? ProofObserver => _inner.ProofObserver;

            public CompilationFacts? UnderlyingCompilationFacts => _inner;

            public bool SeedsFields => true;

            public ValueFact FactOf(ISymbol symbol)
            {
                if (symbol is IFieldSymbol f && SymbolEqualityComparer.Default.Equals(f.OriginalDefinition, _field.OriginalDefinition))
                {
                    return _fieldFact;
                }

                if (symbol.OriginalDefinition is IParameterSymbol { ContainingSymbol: IMethodSymbol m } p
                    && SymbolEqualityComparer.Default.Equals(m.OriginalDefinition, _method.OriginalDefinition))
                {
                    return p.Ordinal < _args.Length ? _args[p.Ordinal] : ValueFact.Top;
                }

                return _inner.FactOf(symbol);
            }

            public DialCuts CutsOfFact(ISymbol symbol) => DialCuts.None;

            public bool IsPure(IMethodSymbol method) => _inner.IsPure(method);

            public DialCuts CutsOfPure(IMethodSymbol method) => _inner.CutsOfPure(method);

            public ValueFact ElementFactOf(ISymbol symbol) => _inner.ElementFactOf(symbol);

            public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member) => ValueFact.Top;

            public ValueFact? ReturnFactOfCall(IMethodSymbol method, ImmutableArray<ValueFact> arguments) => _inner.ReturnFactOfCall(method, arguments);

            public bool IsShared(IFieldSymbol field) => _inner.IsShared(field);

            public bool PropagatesNonFinite(IParameterSymbol parameter) => _inner.PropagatesNonFinite(parameter);

            public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => _inner.ThrowHelperOf(method);

            public IOperation? ForwardedReturnOf(IMethodSymbol method) => _inner.ForwardedReturnOf(method);
        }

        private sealed class SnapshotThisFieldSeededFacts : ISymbolFacts
        {
            private readonly CompilationFacts _inner;
            private readonly IMethodSymbol _method;
            private readonly ImmutableArray<IFieldSymbol> _fields;
            private readonly ImmutableArray<ValueFact> _fieldFacts;
            private readonly PureCallReceipt.Builder? _receipt;

            public SnapshotThisFieldSeededFacts(
                CompilationFacts inner,
                IMethodSymbol method,
                ImmutableArray<IFieldSymbol> fields,
                ImmutableArray<ValueFact> fieldFacts,
                PureCallReceipt.Builder? receipt = null)
            {
                _inner = inner;
                _method = method;
                _fields = fields;
                _fieldFacts = fieldFacts;
                _receipt = receipt;
            }

            public Action<ClassOne.ProofReason>? ProofObserver => _inner.ProofObserver;

            public CompilationFacts? UnderlyingCompilationFacts => _inner;

            public bool SeedsFields => true;

            public bool IsSeededField(IFieldSymbol field)
            {
                IFieldSymbol original = field.OriginalDefinition;
                for (int i = 0; i < _fields.Length; i++)
                {
                    if (SymbolEqualityComparer.Default.Equals(_fields[i], original))
                    {
                        return true;
                    }
                }

                return false;
            }

            public bool TryPeekSeeded(ISymbol symbol, out ValueFact fact)
            {
                if (symbol is IFieldSymbol f && !f.IsStatic)
                {
                    IFieldSymbol original = f.OriginalDefinition;
                    for (int i = 0; i < _fields.Length; i++)
                    {
                        if (SymbolEqualityComparer.Default.Equals(_fields[i], original))
                        {
                            fact = _fieldFacts[i];
                            return true;
                        }
                    }
                }

                if (symbol.OriginalDefinition is IParameterSymbol { ContainingSymbol: IMethodSymbol m }
                    && SymbolEqualityComparer.Default.Equals(m.OriginalDefinition, _method.OriginalDefinition))
                {
                    fact = ValueFact.Top;
                    return true;
                }

                fact = ValueFact.Top;
                return false;
            }

            public ValueFact FactOf(ISymbol symbol)
            {
                if (symbol is IFieldSymbol f && !f.IsStatic)
                {
                    IFieldSymbol original = f.OriginalDefinition;
                    for (int i = 0; i < _fields.Length; i++)
                    {
                        if (SymbolEqualityComparer.Default.Equals(_fields[i], original))
                        {
                            return _fieldFacts[i];
                        }
                    }
                }

                if (symbol.OriginalDefinition is IParameterSymbol { ContainingSymbol: IMethodSymbol m }
                    && SymbolEqualityComparer.Default.Equals(m.OriginalDefinition, _method.OriginalDefinition))
                {
                    return ValueFact.Top;
                }

                ValueFact fact = _inner.FactOf(symbol);
                _receipt?.RecordFact(symbol, fact, _inner.CutsOfFact(symbol));
                return fact;
            }

            public DialCuts CutsOfFact(ISymbol symbol)
            {
                if (symbol is IFieldSymbol f && !f.IsStatic)
                {
                    IFieldSymbol original = f.OriginalDefinition;
                    for (int i = 0; i < _fields.Length; i++)
                    {
                        if (SymbolEqualityComparer.Default.Equals(_fields[i], original))
                        {
                            return DialCuts.None;
                        }
                    }
                }

                if (symbol.OriginalDefinition is IParameterSymbol { ContainingSymbol: IMethodSymbol m }
                    && SymbolEqualityComparer.Default.Equals(m.OriginalDefinition, _method.OriginalDefinition))
                {
                    return DialCuts.None;
                }

                return _inner.CutsOfFact(symbol);
            }

            public bool IsPure(IMethodSymbol method)
            {
                bool pure = _inner.IsPure(method);
                _receipt?.RecordPure(method, pure, _inner.CutsOfPure(method));
                return pure;
            }

            public DialCuts CutsOfPure(IMethodSymbol method) => _inner.CutsOfPure(method);

            public ValueFact ElementFactOf(ISymbol symbol)
            {
                if (_receipt is not null)
                {
                    _receipt.Uncacheable = true;
                }

                return _inner.ElementFactOf(symbol);
            }

            public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member) => ValueFact.Top;

            public ValueFact? ReturnFactOfCall(IMethodSymbol method, ImmutableArray<ValueFact> arguments)
            {
                if (_receipt is not null)
                {
                    _receipt.Uncacheable = true;
                }

                return _inner.ReturnFactOfCall(method, arguments);
            }

            public bool IsShared(IFieldSymbol field)
            {
                for (int i = 0; i < _fields.Length; i++)
                {
                    if (SymbolEqualityComparer.Default.Equals(_fields[i], field.OriginalDefinition))
                    {
                        return false;
                    }
                }

                bool shared = _inner.IsShared(field);
                _receipt?.RecordShared(field, shared);
                return shared;
            }

            public bool PropagatesNonFinite(IParameterSymbol parameter) => _inner.PropagatesNonFinite(parameter);

            public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => _inner.ThrowHelperOf(method);

            public IOperation? ForwardedReturnOf(IMethodSymbol method) => _inner.ForwardedReturnOf(method);
        }

        private sealed class MemberSeededFacts : ISymbolFacts
        {
            private readonly CompilationFacts _inner;
            private readonly IParameterSymbol _param;
            private readonly IPropertySymbol _prop;
            private readonly ValueFact _fact;

            public MemberSeededFacts(CompilationFacts inner, IParameterSymbol param, IPropertySymbol prop, ValueFact fact)
            {
                _inner = inner;
                _param = param;
                _prop = prop;
                _fact = fact;
            }

            public Action<ClassOne.ProofReason>? ProofObserver => _inner.ProofObserver;

            public CompilationFacts? UnderlyingCompilationFacts => _inner;

            public bool SeedsFields => false;

            public ValueFact FactOf(ISymbol symbol) => _inner.FactOf(symbol);

            public DialCuts CutsOfFact(ISymbol symbol) => _inner.CutsOfFact(symbol);

            public bool IsPure(IMethodSymbol method) => _inner.IsPure(method);

            public DialCuts CutsOfPure(IMethodSymbol method) => _inner.CutsOfPure(method);

            public ValueFact ElementFactOf(ISymbol symbol) => _inner.ElementFactOf(symbol);

            public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member) =>
                SymbolEqualityComparer.Default.Equals(parameter.OriginalDefinition, _param.OriginalDefinition)
                && SymbolEqualityComparer.Default.Equals(member.OriginalDefinition, _prop.OriginalDefinition)
                    ? _fact
                    : _inner.MemberFactOf(parameter, member);

            public ValueFact? ReturnFactOfCall(IMethodSymbol method, ImmutableArray<ValueFact> arguments) => _inner.ReturnFactOfCall(method, arguments);

            public bool IsShared(IFieldSymbol field) => _inner.IsShared(field);

            public bool PropagatesNonFinite(IParameterSymbol parameter) => _inner.PropagatesNonFinite(parameter);

            public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => _inner.ThrowHelperOf(method);

            public IOperation? ForwardedReturnOf(IMethodSymbol method) => _inner.ForwardedReturnOf(method);
        }
    }
}
