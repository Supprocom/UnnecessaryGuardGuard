using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// The effect summary of a callee whose body is in the analysed code (the 20 Dec ruling: a stub body is the code as it is).
    /// A callee is silent when every operation of its body, and of every body it calls, writes nothing outside its own locals and its
    /// <c>out</c> and <c>ref</c> parameters, calls only System.Math or other silent callees, and cannot throw whatever its arguments are.
    /// The body is read to its end; a cycle of calls is not silent.
    /// </summary>
    internal static class CalleeEffects
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<IMethodSymbol, bool>> SilentCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<CompilationFacts, System.Collections.Concurrent.ConcurrentDictionary<SilentInStateKey, bool>> SilentInStateCache = new();

        private readonly record struct SilentInStateKey(IMethodSymbol Method, ImmutableArray<ValueFact> Arguments, int Depth);

        private sealed class SilentInStateKeyComparer : IEqualityComparer<SilentInStateKey>
        {
            public static SilentInStateKeyComparer Instance { get; } = new();

            public bool Equals(SilentInStateKey x, SilentInStateKey y) =>
                x.Depth == y.Depth
                && SymbolEqualityComparer.Default.Equals(x.Method, y.Method)
                && x.Arguments.Length == y.Arguments.Length
                && x.Arguments.Zip(y.Arguments, static (a, b) => a.SameAs(b)).All(static same => same);

            public int GetHashCode(SilentInStateKey obj) =>
                obj.Arguments.Aggregate(
                    unchecked((SymbolEqualityComparer.Default.GetHashCode(obj.Method) * 397) ^ obj.Depth),
                    static (h, f) => unchecked((h * 31) + (f.Range.GetHashCode() * 7) + f.Length.GetHashCode() + (int)f.Nullness));
        }

        /// <summary>True when a call to the method is silent (see the type); false for a library, interface, abstract or virtual member.</summary>
        public static bool IsSilent(Compilation compilation, IMethodSymbol method) =>
            SilentCache.GetValue(compilation, static _ => new System.Collections.Concurrent.ConcurrentDictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default))
                .GetOrAdd(method.OriginalDefinition, target => IsSilent(compilation, target, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)));

        /// <summary>
        /// True when a call to the method is silent in <paramref name="callerState"/>: every basic block reachable under the
        /// arguments passed at this call executes only quiet local/out-parameter operations and cannot throw.
        /// </summary>
        public static bool IsSilentInState(IInvocationOperation invocation, MethodFacts callerFacts, FactState callerState) =>
            IsSilentInStateWithin(invocation, callerFacts, callerState, new SilentWalk());

        // The methods being read, and how often the walk was ended: by a call back into one of them, or by the cross-method depth setting,
        // which is as many of them as are followed. An answer under such an end depends on where the walk began.
        private sealed class SilentWalk
        {
            public HashSet<IMethodSymbol> Reading { get; } = new(SymbolEqualityComparer.Default);

            public int Ended { get; set; }
        }

        private static bool IsSilentInStateWithin(IInvocationOperation invocation, MethodFacts callerFacts, FactState callerState, SilentWalk walk)
        {
            if (invocation.Instance is not (null or IInstanceReferenceOperation)
                || callerFacts.Context.CompilationFacts is not { } compFacts)
            {
                return false;
            }

            IMethodSymbol definition = invocation.TargetMethod.OriginalDefinition;
            bool replaceable = definition.IsAbstract || definition.IsVirtual || (definition.IsOverride && !definition.IsSealed)
                || definition.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface;
            if (replaceable
                || definition.MethodKind != MethodKind.Ordinary
                || definition.IsAsync || definition.IsExtern
                || definition.Parameters.Any(static p => Contract.Of(p)?.HasClaim == true)
                || compFacts.BodyRootOf(definition) is not { } body)
            {
                return false;
            }

            ImmutableArray<ValueFact> passedArgs = EvaluatePassedArgs(invocation, definition, callerFacts, callerState);
            var key = new SilentInStateKey(definition, passedArgs, walk.Reading.Count);
            var cache = SilentInStateCache.GetValue(compFacts, static _ => new System.Collections.Concurrent.ConcurrentDictionary<SilentInStateKey, bool>(SilentInStateKeyComparer.Instance));
            if (cache.TryGetValue(key, out bool cached))
            {
                return cached;
            }

            if (walk.Reading.Count >= Analysis.AnalysisLimits.Current.CrossMethodDepth)
            {
                Analysis.DialHits.Note(Analysis.DialKind.CrossMethodDepth, invocation.Syntax);
                walk.Ended++;
                return false;
            }

            if (!walk.Reading.Add(definition))
            {
                walk.Ended++;
                return false;
            }

            int ended = walk.Ended;
            using var limitScope = compFacts.EnterLimitsOf(body);
            var openParams = new CompilationFacts.OpenParameterFacts(compFacts, definition, passedArgs);
            MethodFacts? calleeFacts = CalleeFactsOf(definition, body, openParams, compFacts, callerFacts.CallResults);
            bool result = calleeFacts is { Converged: true } && AllReachableBlocksAreSilent(calleeFacts, body, walk);
            walk.Reading.Remove(definition);
            if (walk.Ended == ended && !openParams.TouchedBacking && compFacts.RemovedConditionsIn(body) is null)
            {
                cache.TryAdd(key, result);
            }

            return result;
        }

        private static MethodFacts? CalleeFactsOf(
            IMethodSymbol definition, IOperation body, CompilationFacts.OpenParameterFacts openParams, CompilationFacts compFacts, CallResults? callResults)
        {
            MethodFacts? facts = MethodFacts.Create(definition, body, isPackable: false, openParams, stepLimit: null, compFacts.RemovedConditionsIn(body));
            return callResults is null ? facts : facts?.SolvedReading(callResults);
        }

        private static ImmutableArray<ValueFact> EvaluatePassedArgs(
            IInvocationOperation invocation,
            IMethodSymbol definition,
            MethodFacts callerFacts,
            FactState callerState)
        {
            var args = new ValueFact[definition.Parameters.Length];
            for (int i = 0; i < args.Length; i++)
            {
                args[i] = FactTypes.TopOf(definition.Parameters[i].Type);
            }

            foreach (IArgumentOperation arg in invocation.Arguments)
            {
                if (arg.Parameter is { RefKind: RefKind.None } p && p.Ordinal < args.Length)
                {
                    args[p.Ordinal] = callerFacts.Evaluate(callerState, arg.Value);
                }
            }

            return ImmutableArray.Create(args);
        }

        private static bool AllReachableBlocksAreSilent(MethodFacts calleeFacts, IOperation body, SilentWalk walk)
        {
            var localArrays = CollectLocalAllocations(body);
            foreach (IOperation op in body.Descendants())
            {
                if (IsInLambda(op, body))
                {
                    continue;
                }

                if (op is ILocalFunctionOperation)
                {
                    return false;
                }

                if (!IsTopLevelExecutableCheckTarget(op) && !IsPlainStructure(op, calleeFacts))
                {
                    return false;
                }

                if (IsTopLevelExecutableCheckTarget(op) && calleeFacts.FactsBefore(op) is { IsBottom: false } state)
                {
                    if (!NodeIsSilentInState(op, calleeFacts, state, localArrays, walk))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // What a lambda holds runs only when the lambda is called, and a call of a delegate has no body here, so no silent way reaches one.
        private static bool IsInLambda(IOperation operation, IOperation body)
        {
            for (IOperation? parent = operation.Parent; parent is not null && !ReferenceEquals(parent, body); parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }

        private static HashSet<ILocalSymbol> CollectLocalAllocations(IOperation body)
        {
            var set = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            foreach (IVariableDeclaratorOperation decl in body.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>())
            {
                if (decl.Initializer?.Value is { } init && FactContext.Unwrap(init) is IArrayCreationOperation or ICollectionExpressionOperation)
                {
                    set.Add(decl.Symbol);
                }
            }

            foreach (ISimpleAssignmentOperation assign in body.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>())
            {
                if (assign.Target is ILocalReferenceOperation lRef)
                {
                    set.Remove(lRef.Local);
                }
            }

            return set;
        }

        // Operations that run no code of their own (their children are visited on their own). Anything not listed here (a foreach over
        // a lazy sequence, using, lock, yield, a switch, a try, an interpolated string, ...) is not silent.
        private static bool IsPlainStructure(IOperation op, MethodFacts facts) =>
            op is IBlockOperation or IExpressionStatementOperation or IVariableDeclarationGroupOperation or IVariableDeclarationOperation
                or IVariableDeclaratorOperation or IVariableInitializerOperation or ILiteralOperation or ILocalReferenceOperation
                or IParameterReferenceOperation or IConditionalOperation or IBranchOperation or IForLoopOperation or IWhileLoopOperation
                or IParenthesizedOperation or IEmptyOperation or IArgumentOperation or IDeclarationExpressionOperation
                or IDefaultValueOperation or IMethodBodyOperation or IConstructorBodyOperation or IInstanceReferenceOperation
                or IIsPatternOperation or IConstantPatternOperation or IAnonymousFunctionOperation
            // Making a delegate runs nothing; only a method read off an object that may be null can throw.
            || (op is IDelegateCreationOperation)
            || (op is IMethodReferenceOperation { Instance: null or IInstanceReferenceOperation })
            || (op is IReturnOperation { Kind: OperationKind.Return })
            || (op is IForEachLoopOperation loop
                && (loop.Collection.Type is IArrayTypeSymbol
                    || loop.Collection.Type?.SpecialType == SpecialType.System_String
                    || FactContext.IsSpanType(loop.Collection.Type, facts.Context.Compilation)));

        private static bool IsTopLevelExecutableCheckTarget(IOperation op) =>
            op is IAssignmentOperation or IIncrementOrDecrementOperation or IInvocationOperation
                or IArrayElementReferenceOperation or IArrayCreationOperation or IObjectCreationOperation
                or IPropertyReferenceOperation or IFieldReferenceOperation or IBinaryOperation
                or IUnaryOperation or IConversionOperation or IThrowOperation or IAwaitOperation;

        private static bool NodeIsSilentInState(
            IOperation node,
            MethodFacts facts,
            FactState state,
            HashSet<ILocalSymbol> localArrays,
            SilentWalk walk)
        {
            switch (node)
            {
                case IThrowOperation or IAwaitOperation:
                    return false;
                case ISimpleAssignmentOperation assign:
                    return !assign.IsRef && IsSilentWriteTarget(assign.Target, facts, state, localArrays);
                case ICompoundAssignmentOperation compound:
                    return compound.OperatorMethod is null
                        && !compound.IsChecked
                        && IsSilentWriteTarget(compound.Target, facts, state, localArrays)
                        && (compound.OperatorKind is not (BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder) || IsFloat(compound.Type));
                case IIncrementOrDecrementOperation inc:
                    return !inc.IsChecked && IsSilentWriteTarget(inc.Target, facts, state, localArrays);
                case IArrayElementReferenceOperation el:
                    return IsSurelyInside(el, facts, state, localArrays);
                case IArrayCreationOperation arrCreate:
                    return arrCreate.Type is IArrayTypeSymbol { IsSZArray: true }
                        && facts.Evaluate(state, arrCreate.DimensionSizes[0]).Range.Lo is >= 0;
                case IObjectCreationOperation objCreate:
                    return WellKnown.IsLibraryType(objCreate.Type, "System.Collections.Generic.List`1")
                        && (objCreate.Arguments.IsEmpty
                            || (objCreate.Arguments.Length == 1 && facts.Evaluate(state, objCreate.Arguments[0].Value).Range.Lo is >= 0));
                case IPropertyReferenceOperation prop:
                    return (FactContext.IsSpanIndexer(prop) && StatementSafety.SpanIndexIsInRange(prop, facts, state))
                        || (prop.Arguments.IsEmpty
                            && (FactCalls.IsLibraryProperty(prop.Property, facts.Context.Compilation)
                                || FactCalls.IsPlainAutoProperty(prop.Property, facts.Context.Compilation))
                            && IsNonNullReceiver(prop.Instance, facts, state));
                case IFieldReferenceOperation field:
                    return IsNonNullReceiver(field.Instance, facts, state);
                case IBinaryOperation bin:
                    return (bin.OperatorMethod is null || FactCalls.IsOperationTable(bin.OperatorMethod))
                        && !StatementSafety.MayThrowInState(bin, facts, state);
                case IUnaryOperation un:
                    return un.OperatorMethod is null && !StatementSafety.MayThrowInState(un, facts, state);
                case IConversionOperation conv:
                    return (conv.OperatorMethod is null || StatementSafety.IsSpanImplicitConversion(conv))
                        && !StatementSafety.MayThrowInState(conv, facts, state);
                // A library method given a delegate may call it, and then what the delegate does happens here. A parameter typed
                // object or Delegate can hold one, unless the value's own type can hold no delegate and runs no code of the analysed assembly.
                case IInvocationOperation { TargetMethod: { } target } outside when target.OriginalDefinition.DeclarationsIn(facts.Context.Compilation).IsEmpty
                    && outside.Arguments.Any(CanHandOverADelegate):
                    return false;
                case IInvocationOperation inv:
                    return !StatementSafety.MayThrowInState(inv, facts, state)
                        || (facts.Context.Compilation is { } comp && IsSilent(comp, inv.TargetMethod))
                        || IsSilentInStateWithin(inv, facts, state, walk);
                default:
                    return false;
            }
        }

        private static bool CanHandOverADelegate(IArgumentOperation argument)
        {
            IOperation value = argument.Value;
            while (value is IConversionOperation { OperatorMethod: null } conversion)
            {
                value = conversion.Operand;
            }

            return value is IDelegateCreationOperation
                || value.Type?.TypeKind == TypeKind.Delegate
                || (argument.Parameter?.Type.SpecialType is SpecialType.System_Object or SpecialType.System_Delegate or SpecialType.System_MulticastDelegate
                    && !IsPlainData(value.Type));
        }

        // A number, bool, char, enum or string, or an array of those.
        private static bool IsPlainData(ITypeSymbol? type) =>
            type switch
            {
                null => false,
                IArrayTypeSymbol array => IsPlainData(array.ElementType),
                { TypeKind: TypeKind.Enum } => true,
                _ => type.SpecialType is SpecialType.System_Boolean or SpecialType.System_Char or SpecialType.System_String
                    or SpecialType.System_SByte or SpecialType.System_Byte or SpecialType.System_Int16 or SpecialType.System_UInt16
                    or SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Int64 or SpecialType.System_UInt64
                    or SpecialType.System_IntPtr or SpecialType.System_UIntPtr
                    or SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal,
            };

        private static bool IsNonNullReceiver(IOperation? instance, MethodFacts facts, FactState state) =>
            instance is null or IInstanceReferenceOperation
            || instance.Type is { IsValueType: true }
            || facts.Evaluate(state, instance).Nullness == NullState.NotNull;

        private static bool IsSilentWriteTarget(
            IOperation target,
            MethodFacts facts,
            FactState state,
            HashSet<ILocalSymbol> localArrays)
        {
            if (IsOwnTarget(target))
            {
                return true;
            }

            if (target is IArrayElementReferenceOperation arrEl
                && FactContext.Unwrap(arrEl.ArrayReference) is ILocalReferenceOperation arrLocal
                && localArrays.Contains(arrLocal.Local))
            {
                return IsSurelyInside(arrEl, facts, state, localArrays) && IsStillItsOwn(arrEl, arrLocal.Local, facts.Context.Root);
            }

            return false;
        }

        // The index is inside by what is known of its value, or by the loop around it that runs it up to the array's length.
        private static bool IsSurelyInside(IArrayElementReferenceOperation element, MethodFacts facts, FactState state, HashSet<ILocalSymbol> localArrays)
        {
            if (StatementSafety.IndexIsInRange(element, facts, state))
            {
                return true;
            }

            if (facts.Context.Root is not { } body
                || element.ArrayReference is not ILocalReferenceOperation { Local: var array }
                || !localArrays.Contains(array)
                || element.Indices is not [ILocalReferenceOperation { Local: { Type.SpecialType: SpecialType.System_Int32 } index }])
            {
                return false;
            }

            for (IOperation inner = element; inner.Parent is { } parent; inner = parent)
            {
                if (parent is IForLoopOperation loop && ReferenceEquals(inner, loop.Body) && CountsUpTo(loop, index, array, body))
                {
                    return true;
                }
            }

            return false;
        }

        // `for (var i = 0; i < bound; i++)`, i written nowhere else, and the bound the array's Length or what the array was made with.
        private static bool CountsUpTo(IForLoopOperation loop, ILocalSymbol index, ILocalSymbol array, IOperation body) =>
            loop.Before is [IVariableDeclarationGroupOperation { Declarations: [{ Declarators: [{ Initializer.Value.ConstantValue: { HasValue: true, Value: int and >= 0 } } counter] }] }]
            && SymbolEqualityComparer.Default.Equals(counter.Symbol, index)
            && loop.Condition is IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan, OperatorMethod: null, LeftOperand: ILocalReferenceOperation left } condition
            && SymbolEqualityComparer.Default.Equals(left.Local, index)
            && loop.AtLoopBottom is [IExpressionStatementOperation { Operation: IIncrementOrDecrementOperation { Kind: OperationKind.Increment, Target: ILocalReferenceOperation counted } step }]
            && SymbolEqualityComparer.Default.Equals(counted.Local, index)
            && body.Descendants().OfType<ILocalReferenceOperation>().All(use =>
                !SymbolEqualityComparer.Default.Equals(use.Local, index) || ReferenceEquals(use.Parent, step) || !IsWrittenThrough(use))
            && IsLengthOf(condition.RightOperand, array, body);

        private static bool IsLengthOf(IOperation bound, ILocalSymbol array, IOperation body)
        {
            if (bound is IPropertyReferenceOperation { Property.Name: nameof(System.Array.Length), Instance: ILocalReferenceOperation measured })
            {
                return SymbolEqualityComparer.Default.Equals(measured.Local, array);
            }

            ISymbol? held = HeldBy(bound);
            // UGG override: UGG7001
            // Why: the 1 is the rank of the array: the loop walks it with one counter, and a one-dimensional array creation has exactly one size.
            return held is not null
                && body.Descendants().OfType<IVariableDeclaratorOperation>().Any(declared =>
                    SymbolEqualityComparer.Default.Equals(declared.Symbol, array)
                    && declared.Initializer?.Value is IArrayCreationOperation { DimensionSizes: [var size] }
                    && SymbolEqualityComparer.Default.Equals(HeldBy(size), held))
                && body.Descendants().All(use => !SymbolEqualityComparer.Default.Equals(HeldBy(use), held) || !IsWrittenThrough(use));
        }

        private static ISymbol? HeldBy(IOperation operation) =>
            operation switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                _ => null,
            };

        private static bool IsWrittenThrough(IOperation use) =>
            use.Parent is IAssignmentOperation assignment && ReferenceEquals(assignment.Target, use)
            || use.Parent is IIncrementOrDecrementOperation or IAddressOfOperation
            || use.Parent is ITupleOperation
            || use.Parent is IArgumentOperation { Parameter.RefKind: not RefKind.None }
            || use.Parent is IVariableInitializerOperation { Parent: IVariableDeclaratorOperation { Symbol.IsRef: true } };

        // Nobody else can have the array when the write runs: until then the body only reads and writes its elements, measures it
        // or returns it. And its type is the one it was made with, so that no element of it refuses a value.
        private static bool IsStillItsOwn(IArrayElementReferenceOperation write, ILocalSymbol array, IOperation? body)
        {
            if (body is null
                || body.Descendants().OfType<IBranchOperation>().Any(static jump => jump.BranchKind == BranchKind.GoTo)
                || body.Descendants().OfType<IVariableDeclaratorOperation>().Any(declared =>
                    SymbolEqualityComparer.Default.Equals(declared.Symbol, array)
                    && declared.Initializer?.Value is IConversionOperation { Operand: IArrayCreationOperation made }
                    && !SymbolEqualityComparer.Default.Equals(made.Type, array.Type)))
            {
                return false;
            }

            return body.Descendants().OfType<ILocalReferenceOperation>()
                .Where(use => SymbolEqualityComparer.Default.Equals(use.Local, array))
                .All(use => !IsInLambda(use, body)
                    && !IsInLocalFunction(use)
                    && !IsWrittenThrough(use)
                    && (KeepsTheArray(use) || (use.Syntax.SpanStart > write.Syntax.Span.End && !SharesALoop(use, write))));
        }

        private static bool KeepsTheArray(IOperation use) =>
            use.Parent switch
            {
                IArrayElementReferenceOperation element => ReferenceEquals(element.ArrayReference, use) && !IsElementHandedOut(element),
                IPropertyReferenceOperation { Property.Name: nameof(System.Array.Length) } => true,
                IReturnOperation => true,
                _ => false,
            };

        private static bool IsElementHandedOut(IOperation element) =>
            element.Parent is IAddressOfOperation
            || element.Parent is IArgumentOperation { Parameter.RefKind: not RefKind.None }
            || element.Parent is IVariableInitializerOperation { Parent: IVariableDeclaratorOperation { Symbol.IsRef: true } };

        private static bool IsInLocalFunction(IOperation operation)
        {
            for (IOperation? parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool SharesALoop(IOperation use, IOperation write)
        {
            for (IOperation? parent = write.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is ILoopOperation && parent.Syntax.Span.Contains(use.Syntax.Span))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The operation of an <c>out var x</c> argument without its declaration wrapper.</summary>
        public static IOperation Unwrap(IOperation value) => value is IDeclarationExpressionOperation declaration ? declaration.Expression : value;

        private static bool IsSilent(Compilation compilation, IMethodSymbol method, HashSet<IMethodSymbol> inProgress)
        {
            IMethodSymbol definition = method.OriginalDefinition;
            if (method.MethodKind is not MethodKind.Ordinary
                || definition.Parameters.Any(static p => Contract.Of(p)?.HasClaim == true)
                || !SiteColumnRules.CanInspectHelperBody(compilation, definition, out IOperation? body)
                || body is null
                || !inProgress.Add(definition))
            {
                return false;
            }

            try
            {
                foreach (IOperation node in body.DescendantsAndSelf())
                {
                    if (!NodeIsSilent(compilation, node, inProgress))
                    {
                        return false;
                    }
                }

                return true;
            }
            finally
            {
                inProgress.Remove(definition);
            }
        }

        private static bool NodeIsSilent(Compilation compilation, IOperation node, HashSet<IMethodSymbol> inProgress)
        {
            switch (node)
            {
                case IMethodBodyOperation or IBlockOperation or IExpressionStatementOperation or IReturnOperation { Kind: OperationKind.Return }
                    or IEmptyOperation or ILiteralOperation or ILocalReferenceOperation or IParameterReferenceOperation
                    or IInstanceReferenceOperation or IDefaultValueOperation or IVariableDeclarationGroupOperation
                    or IVariableDeclarationOperation or IVariableDeclaratorOperation or ISymbolInitializerOperation
                    or IDeclarationExpressionOperation or IParenthesizedOperation:
                    return true;
                case IFieldReferenceOperation { Field.IsStatic: true }:
                    return true;
                case IConditionalOperation:
                    return true;
                // Reading an auto-property of the analysed code only reads its backing field.
                case IPropertyReferenceOperation read when FactCalls.IsPlainAutoProperty(read.Property, compilation):
                    return true;
                case IPropertyReferenceOperation { Instance: IParameterReferenceOperation or ILocalReferenceOperation } property:
                    return property.Arguments.IsEmpty && IsLengthOfSpanOrArray(property.Property, compilation);
                case IFieldReferenceOperation { Instance: IInstanceReferenceOperation }:
                    return true;
                case IConversionOperation conversion:
                    return conversion.OperatorMethod is null
                        && !conversion.IsChecked
                        && (conversion.Conversion.IsIdentity || conversion.Conversion.IsNumeric || (conversion.IsImplicit && conversion.Conversion.IsReference));
                case IBinaryOperation binary:
                    return binary.OperatorMethod is null
                        && !binary.IsChecked
                        && (binary.OperatorKind is not (BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder) || IsFloat(binary.Type));
                case IUnaryOperation unary:
                    return unary.OperatorMethod is null && !unary.IsChecked;
                case ISimpleAssignmentOperation assignment:
                    return !assignment.IsRef && IsOwnTarget(assignment.Target);
                case ICompoundAssignmentOperation compound:
                    return compound.OperatorMethod is null && !compound.IsChecked && IsOwnTarget(compound.Target)
                        && (compound.OperatorKind is not (BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder) || IsFloat(compound.Type));
                case IIncrementOrDecrementOperation increment:
                    return !increment.IsChecked && IsOwnTarget(increment.Target);
                case IArgumentOperation argument:
                    return argument.Parameter is not { RefKind: RefKind.Ref or RefKind.Out } || IsOwnTarget(Unwrap(argument.Value));
                case IInvocationOperation invocation:
                    return (invocation.TargetMethod.IsStatic && FactCalls.IsMathType(invocation.TargetMethod.ContainingType))
                        || ((invocation.Instance is null || invocation.Instance is IInstanceReferenceOperation)
                            && IsSilent(compilation, invocation.TargetMethod, inProgress));
                default:
                    return false;
            }
        }

        // Exactly System.Span<T>.Length, System.ReadOnlySpan<T>.Length or System.Array.Length, identified by the full symbol: it reads a field of the value and cannot throw.
        private static bool IsLengthOfSpanOrArray(IPropertySymbol property, Compilation compilation) =>
            string.Equals(property.Name, "Length", System.StringComparison.Ordinal)
            && WellKnown.IsType(property.ContainingType, compilation, "System.Span`1", "System.ReadOnlySpan`1", "System.Array");

        private static bool IsFloat(ITypeSymbol? type) => type?.SpecialType is SpecialType.System_Single or SpecialType.System_Double;

        // A local of the body, or a parameter that is passed out or by reference; the caller judges what it passed in.
        private static bool IsOwnTarget(IOperation target) =>
            target is ILocalReferenceOperation or IDiscardOperation
            || target is IParameterReferenceOperation { Parameter.RefKind: RefKind.Out or RefKind.Ref };
    }
}
