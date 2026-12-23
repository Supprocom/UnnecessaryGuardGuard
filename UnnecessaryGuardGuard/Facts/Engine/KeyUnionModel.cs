using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// The model of exactly these .NET methods, one rule each (owner via Overwatch, R4, 20 Dec): <c>HashSet&lt;T&gt;.UnionWith</c> over the
    /// <c>Keys</c> of dictionaries, <c>Dictionary.TryGetValue</c> over those same dictionaries, <c>Enumerable.Select</c>,
    /// <c>Enumerable.OfType</c> and <c>Enumerable.ToArray</c>. Together they say that
    /// <code>
    /// foreach (K k in Union(sel))            // Union builds a HashSet by set.UnionWith(sel(e).Keys) for every e of S
    ///     V[] a = S.Select(e => sel'(e).TryGetValue(k, out V v) ? v : null).OfType&lt;V&gt;().ToArray();
    /// </code>
    /// gives <c>a.Length &gt;= 1</c> when <c>sel</c> and <c>sel'</c> read the same get-only auto-property of the elements of the same S: every
    /// member of the set is a key of the dictionary of some element (UnionWith), that element's TryGetValue finds the key and gives its
    /// value (TryGetValue), Select keeps one result for each element (Select), and OfType drops exactly the nulls, of which a value of a
    /// dictionary whose value type is not annotated nullable is not one (OfType). No other LINQ operator is modelled.
    /// </summary>
    internal static class KeyUnionModel
    {
        /// <summary>1 when the invocation is a <c>ToArray()</c> of the chain above, so that it holds at least one element; null otherwise.</summary>
        public static long? MinimumLength(IInvocationOperation invocation, IOperation? root, ISymbolFacts symbolFacts, Compilation? compilation)
        {
            if (!string.Equals(invocation.TargetMethod.Name, "ToArray", System.StringComparison.Ordinal)
                || !FrameworkApi.Is(invocation.TargetMethod, "System.Linq.Enumerable.ToArray<TSource>(System.Collections.Generic.IEnumerable<TSource>)")
                || root is null
                || OriginalOf(invocation, root) is not { } toArray
                || toArray.Arguments is not [{ Value: var ofTypeValue }]
                || Strip(ofTypeValue) is not IInvocationOperation ofType
                || !OfTypeKeepsNonNull(ofType, out IInvocationOperation? select, out ITypeSymbol? kept)
                || !SelectKeepsCount(select, out IOperation? source, out IAnonymousFunctionOperation? lambda)
                || !LambdaYieldsFoundValueOrNull(lambda, out IParameterSymbol? element, out IPropertySymbol? map, out ILocalSymbol? key, out ITypeSymbol? valueType)
                || !SymbolEqualityComparer.Default.Equals(valueType, kept)
                || valueType.IsValueType
                || valueType.NullableAnnotation != NullableAnnotation.NotAnnotated)
            {
                return null;
            }

            return KeyIsMemberOfUnion(toArray, key, source, element, map, symbolFacts, compilation, new[] { toArray.Syntax, ofType.Syntax, select.Syntax }) ? 1 : null;
        }

        /// <summary>
        /// For <c>Enumerable.ToArray(Enumerable.Select(source, f))</c> (or <c>Enumerable.ToArray(source)</c>), returns <c>source</c>:
        /// <c>Select</c> yields one result per element of <c>source</c> and <c>ToArray</c> copies them into an array of that same length (R4).
        /// </summary>
        public static IOperation? CountPreservingSource(IInvocationOperation invocation, IOperation? root, Compilation? compilation)
        {
            if (!string.Equals(invocation.TargetMethod.Name, "ToArray", System.StringComparison.Ordinal)
                || !FrameworkApi.Is(invocation.TargetMethod, "System.Linq.Enumerable.ToArray<TSource>(System.Collections.Generic.IEnumerable<TSource>)")
                || root is null
                || OriginalOf(invocation, root) is not { } toArray
                || toArray.Arguments.Length != toArray.TargetMethod.Parameters.Length)
            {
                return null;
            }

            IOperation current = Strip(toArray.Arguments[0].Value);
            while (current is IInvocationOperation select
                && SelectKeepsCount(select, out IOperation? next, out IAnonymousFunctionOperation? lambda)
                && !lambda.Body.DescendantsAndSelf().Any(node => FactCalls.IsKillingCall(node, compilation)))
            {
                current = Strip(next);
            }

            return current;
        }

        // The control flow graph holds copies of the operations without their parents: the same call in the body's own tree, where its loop and function are.
        private static IInvocationOperation? OriginalOf(IInvocationOperation copy, IOperation root) =>
            root.DescendantsAndSelf().OfType<IInvocationOperation>().FirstOrDefault(original => ReferenceEquals(original.Syntax, copy.Syntax));

        // Rule OfType: Enumerable.OfType<T>(Select(...)) keeps the non-null elements that are a T (the others, and the nulls, are dropped); the
        // elements of Select are the values of the map, of type T.
        private static bool OfTypeKeepsNonNull(IInvocationOperation ofType, out IInvocationOperation select, [NotNullWhen(true)] out ITypeSymbol? kept)
        {
            select = ofType;
            kept = null;
            if (!FrameworkApi.Is(ofType.TargetMethod, "System.Linq.Enumerable.OfType<TResult>(System.Collections.IEnumerable)")
                || ofType.TargetMethod.TypeArguments.IsEmpty
                || ofType.Arguments is not [{ Value: var selectValue }]
                || Strip(selectValue) is not IInvocationOperation selectCall)
            {
                return false;
            }

            ITypeSymbol typeArgument = ofType.TargetMethod.TypeArguments[0];

            select = selectCall;
            kept = typeArgument;
            return true;
        }

        // Rule Select: Enumerable.Select<S,R>(source, Func<S,R>) gives one result for each element of the source, in order.
        private static bool SelectKeepsCount(IInvocationOperation select, out IOperation source, [NotNullWhen(true)] out IAnonymousFunctionOperation? lambda)
        {
            source = select;
            lambda = null;
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET signature: the selector of Enumerable.Select is a Func<TSource, TResult>, which takes one parameter; the count is of the lambda's parameters.
            if (!FrameworkApi.Is(select.TargetMethod, "System.Linq.Enumerable.Select<TSource, TResult>(System.Collections.Generic.IEnumerable<TSource>, System.Func<TSource, TResult>)")
                || select.Arguments is not [{ Value: var sourceValue }, { Value: var selectorValue }]
                || Strip(selectorValue) is not IDelegateCreationOperation { Target: IAnonymousFunctionOperation anonymous }
                || anonymous.Symbol.Parameters.Length != 1)
            {
                return false;
            }

            source = Strip(sourceValue);
            lambda = anonymous;
            return true;
        }

        // Rule TryGetValue: Dictionary.TryGetValue(k, out v) is true exactly when k is a key of the dictionary, and v is then its value. The lambda
        // is `e => e.Map.TryGetValue(k, out var v) ? v : null`, with Map a get-only auto-property (the same dictionary at every read).
        private static bool LambdaYieldsFoundValueOrNull(
            IAnonymousFunctionOperation lambda,
            out IParameterSymbol element,
            [NotNullWhen(true)] out IPropertySymbol? map,
            [NotNullWhen(true)] out ILocalSymbol? key,
            [NotNullWhen(true)] out ITypeSymbol? valueType)
        {
            element = lambda.Symbol.Parameters[0];
            map = null;
            key = null;
            valueType = null;
            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signature: Dictionary<TKey, TValue> has two type arguments; the count is of the property type's arguments.
            if (lambda.Body.Operations is not [IReturnOperation { ReturnedValue: { } returned }]
                || Strip(returned) is not IConditionalOperation { Condition: IInvocationOperation tryGet } conditional
                || !FrameworkApi.Is(tryGet.TargetMethod, "System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)")
                || tryGet.Arguments is not [{ Value: var keyValue }, { Value: IDeclarationExpressionOperation { Expression: ILocalReferenceOperation outLocal } }]
                || Strip(keyValue) is not ILocalReferenceOperation keyLocal
                || Strip(conditional.WhenTrue) is not ILocalReferenceOperation foundLocal
                || !SymbolEqualityComparer.Default.Equals(foundLocal.Local, outLocal.Local)
                || conditional.WhenFalse is not { } whenFalse
                || !IsNull(whenFalse)
                || tryGet.Instance is not IPropertyReferenceOperation { Instance: IParameterReferenceOperation receiver } mapReference
                || !SymbolEqualityComparer.Default.Equals(receiver.Parameter, element)
                || !IsGetOnlyAutoProperty(mapReference.Property, WellKnown.CompilationOf(mapReference))
                || mapReference.Property.Type is not INamedTypeSymbol { TypeArguments.Length: 2 } dictionary)
            {
                return false;
            }

            map = mapReference.Property;
            key = keyLocal.Local;
            valueType = dictionary.TypeArguments[1];
            return true;
        }

        // Rule UnionWith: set.UnionWith(sel(e).Keys) for every e of S, on a set made empty and given nothing else, adds every key of sel(e) to
        // the set, and nothing but those keys. The loop variable `key` runs over that set, and the map of `sel` is the map of the lambda.
        private static bool KeyIsMemberOfUnion(IInvocationOperation toArray, ILocalSymbol key, IOperation select, IParameterSymbol element, IPropertySymbol map, ISymbolFacts symbolFacts, Compilation? compilation, SyntaxNode[] chain)
        {
            for (IOperation? parent = toArray.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is not IForEachLoopOperation loop
                    || loop.LoopControlVariable is not IVariableDeclaratorOperation declarator
                    || !SymbolEqualityComparer.Default.Equals(declarator.Symbol, key)
                    || !Contains(loop.Body, toArray)
                    || Strip(loop.Collection) is not IInvocationOperation union)
                {
                    continue;
                }

                return UnionBuiltFromMap(union, select, element, map)
                    && NoDictionaryIsChangedElsewhere(toArray, map)
                    && NoCallOfUnprovenEffect(loop, symbolFacts, compilation, new[] { element.Type, map.Type }, chain);
            }

            return false;
        }

        private static bool UnionBuiltFromMap(IInvocationOperation union, IOperation selectSource, IParameterSymbol element, IPropertySymbol map)
        {
            // UGG override: UGG7001
            // Why: the source of the 1 is the shape the model recognises: the selector lambda and the local function each take the one element or selector parameter of the union (Union(e => e.Map) over Func<Element, Dictionary<K,V>>); the count is of the symbol's parameters.
            if (union.TargetMethod.MethodKind != MethodKind.LocalFunction
                || union.Arguments is not [{ Value: var selectorValue }]
                || Strip(selectorValue) is not IDelegateCreationOperation { Target: IAnonymousFunctionOperation selector }
                || selector.Symbol.Parameters.Length != 1
                || selector.Body.Operations is not [IReturnOperation { ReturnedValue: { } mapValue }]
                || Strip(mapValue) is not IPropertyReferenceOperation { Instance: IParameterReferenceOperation selectorElement } selected
                || !SymbolEqualityComparer.Default.Equals(selectorElement.Parameter, selector.Symbol.Parameters[0])
                || !SymbolEqualityComparer.Default.Equals(selected.Property, map)
                || !SymbolEqualityComparer.Default.Equals(selector.Symbol.Parameters[0].Type, element.Type)
                || FindLocalFunction(union) is not { Body: { } body } function
                || function.Symbol.Parameters.Length != 1)
            {
                return false;
            }

            return LocalFunctionBuildsUnion(body, function.Symbol.Parameters[0], selectSource);
        }

        // The local function the call invokes, declared in the same body as the call.
        private static ILocalFunctionOperation? FindLocalFunction(IInvocationOperation call)
        {
            IOperation root = call;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return root.DescendantsAndSelf().OfType<ILocalFunctionOperation>()
                .FirstOrDefault(function => SymbolEqualityComparer.Default.Equals(function.Symbol, call.TargetMethod.OriginalDefinition));
        }

        // The body is exactly `HashSet<K> set = new(...); foreach (E e in S) set.UnionWith(selector(e).Keys); return set;` with S the source of the Select.
        private static bool LocalFunctionBuildsUnion(IBlockOperation body, IParameterSymbol selector, IOperation selectSource)
        {
            // UGG override: UGG7001
            // Why: the source of the 1 is the AST shape of the union builder local function: one declarator for the HashSet<K> local and one statement in the loop body (`set.UnionWith(...)`); no .NET symbol or configuration setting defines this AST shape.
            if (body.Operations is not [IVariableDeclarationGroupOperation { Declarations: [{ Declarators: [var declarator] }] }, IForEachLoopOperation loop, IReturnOperation { ReturnedValue: { } returned }]
                || declarator.Initializer is not { Value: var created }
                || Strip(created) is not IObjectCreationOperation { Constructor.ContainingType.OriginalDefinition: var setType, Initializer: null }
                || !FrameworkApi.Is(setType, FrameworkApi.HashSet)
                || Strip(returned) is not ILocalReferenceOperation returnedSet
                || !SymbolEqualityComparer.Default.Equals(returnedSet.Local, declarator.Symbol)
                || loop.LoopControlVariable is not IVariableDeclaratorOperation loopVariable
                || !SameSource(Strip(loop.Collection), selectSource)
                || Strip(loop.Body) is not { } loopBody
                || (loopBody is IBlockOperation { Operations: [var only] } ? only : loopBody) is not IExpressionStatementOperation { Operation: IInvocationOperation unionWith }
                || !FrameworkApi.Is(unionWith.TargetMethod, "System.Collections.Generic.HashSet<T>.UnionWith(System.Collections.Generic.IEnumerable<T>)")
                || unionWith.Instance is not ILocalReferenceOperation target
                || !SymbolEqualityComparer.Default.Equals(target.Local, declarator.Symbol)
                || unionWith.Arguments is not [{ Value: var keysValue }]
                || Strip(keysValue) is not IPropertyReferenceOperation { Instance: IInvocationOperation { TargetMethod.MethodKind: MethodKind.DelegateInvoke } selected } keys
                || !FrameworkApi.Is(keys.Property, "System.Collections.Generic.Dictionary<TKey, TValue>.Keys")
                || selected.Instance is not IParameterReferenceOperation selectorReference
                || !SymbolEqualityComparer.Default.Equals(selectorReference.Parameter, selector)
                || selected.Arguments is not [{ Value: var elementValue }]
                || Strip(elementValue) is not ILocalReferenceOperation elementReference
                || !SymbolEqualityComparer.Default.Equals(elementReference.Local, loopVariable.Symbol))
            {
                return false;
            }

            // The set is touched nowhere else in the function: its references are the declaration, the UnionWith receiver and the return.

            // UGG override: UGG7001
            // Why: the source of the 2 and the 1 is the shape the model recognises: the set local is read twice in the union function (the UnionWith receiver and the returned value) and the selector parameter once (the call selector(e)); the counts are of the references in the function body.
            return body.Descendants().OfType<ILocalReferenceOperation>().Count(reference => SymbolEqualityComparer.Default.Equals(reference.Local, declarator.Symbol)) == 2
                && body.Descendants().OfType<IParameterReferenceOperation>().Count(reference => SymbolEqualityComparer.Default.Equals(reference.Parameter, selector)) == 1;
        }

        // The same collection: the same parameter, local or readonly field, never assigned in its method.
        private static bool SameSource(IOperation a, IOperation b)
        {
            ISymbol? left = SymbolOfSource(a);
            ISymbol? right = SymbolOfSource(b);
            if (left is null || right is null || !SymbolEqualityComparer.Default.Equals(left, right))
            {
                return false;
            }

            IOperation root = b;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            return !root.Descendants().SelectMany(WriteTargets.AssignedBy).Any(target => SymbolOfSource(Strip(target)) is { } written && SymbolEqualityComparer.Default.Equals(written, left))
                && !root.Descendants().OfType<IArgumentOperation>().Any(argument => argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out } && SymbolOfSource(Strip(argument.Value)) is { } passed && SymbolEqualityComparer.Default.Equals(passed, left));
        }

        private static ISymbol? SymbolOfSource(IOperation operation) =>
            operation switch
            {
                IParameterReferenceOperation parameter => parameter.Parameter,
                ILocalReferenceOperation local => local.Local,
                IFieldReferenceOperation { Instance: null or IInstanceReferenceOperation } field => field.Field,
                _ => null,
            };

        // Nothing in the loop (every pass of it runs between the union and a use of it) may run code of the program whose effects are not
        // proven: such a call could clear or fill a map, or change the sequence, and then "at least one element" would be false. A call is
        // proven when it is of the operation table; of a method the pure-method fact proves; of an assembly that ships with the SDK
        // (DotNetAssemblies.ShipsWithSdk, never a package) none of whose receiver and arguments can hold the box or the map (their types are, or
        // reach, those types), except the read-only members of the map's type and the calls of the chain itself; a property is proven when it
        // is a library property or a plain auto-property (the facts of FactCalls).
        private static bool NoCallOfUnprovenEffect(IForEachLoopOperation loop, ISymbolFacts symbolFacts, Compilation? compilation, ITypeSymbol[] reached, SyntaxNode[] chain)
        {
            IOperation root = loop;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            foreach (IOperation node in loop.Body.DescendantsAndSelf())
            {
                bool proven = node switch
                {
                    IInvocationOperation call => chain.Any(link => ReferenceEquals(link, call.Syntax))
                        || FrameworkApi.IsAny(call.TargetMethod, ReadOnlyDictionaryApis)
                        || (CallIsProven(call.TargetMethod, symbolFacts, compilation) && NoReachingOperand(call, reached, root)),
                    IMethodReferenceOperation reference => CallIsProven(reference.Method, symbolFacts, compilation),
                    IObjectCreationOperation creation => creation.Constructor is null || FactCalls.IsOperationTable(creation.Constructor)
                        || (WellKnown.HasSourceLocation(creation.Constructor, compilation.Required()) ? symbolFacts.IsPure(creation.Constructor) : CallIsProven(creation.Constructor, symbolFacts, compilation) && creation.Arguments.All(argument => !Reaches(argument.Value.Type, reached))),
                    _ => !FactCalls.IsKillingCall(node, compilation),
                };
                if (!proven)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool CallIsProven(IMethodSymbol method, ISymbolFacts symbolFacts, Compilation? compilation)
        {
            if (method.MethodKind == MethodKind.DelegateInvoke)
            {
                return false;
            }

            if (FactCalls.IsOperationTable(method))
            {
                return true;
            }

            return WellKnown.HasSourceLocation(method, compilation.Required())
                ? symbolFacts.IsPure(method.OriginalDefinition)
                : compilation is not null && DotNetAssemblies.ShipsWithSdk(compilation, method);
        }

        // A framework call cannot change the map or the box unless one of them, or a value that reaches one, is its receiver or an argument. A
        // call of the program's own pure method needs no such check (it writes nothing).
        private static bool NoReachingOperand(IInvocationOperation call, ITypeSymbol[] reached, IOperation root)
        {
            if (FactCalls.IsOperationTable(call.TargetMethod) || WellKnown.HasSourceLocation(call.TargetMethod, WellKnown.CompilationOf(call)))
            {
                return true;
            }

            if (call.Instance is { } instance && !IsFreshLocal(Strip(instance), root) && Reaches(instance.Type, reached))
            {
                return false;
            }

            return call.Arguments.All(argument => IsFreshLocal(Strip(argument.Value), root) || !Reaches(argument.Value.Type, reached));
        }

        // True when a value of the type can hold one of the types (it is one, a base or interface of one, or holds one in an array or a type argument).
        private static bool Reaches(ITypeSymbol? type, ITypeSymbol[] targets)
        {
            if (type is null || type is ITypeParameterSymbol or IDynamicTypeSymbol)
            {
                return true;
            }

            foreach (ITypeSymbol target in targets)
            {
                if (SymbolEqualityComparer.Default.Equals(type, target)
                    || target.AllInterfaces.Any(candidate => SymbolEqualityComparer.Default.Equals(type, candidate))
                    || BaseTypesOf(target).Any(candidate => SymbolEqualityComparer.Default.Equals(type, candidate)))
                {
                    return true;
                }
            }

            return type switch
            {
                IArrayTypeSymbol array => Reaches(array.ElementType, targets),
                INamedTypeSymbol named => named.TypeArguments.Any(argument => Reaches(argument, targets)),
                _ => false,
            };
        }

        private static IEnumerable<ITypeSymbol> BaseTypesOf(ITypeSymbol type)
        {
            for (ITypeSymbol? current = type.BaseType; current is not null; current = current.BaseType)
            {
                yield return current;
            }
        }

        // No dictionary of the map's type is added to, removed from or cleared in the method, but a local made by `new` in it: that one is no
        // element's map.
        private static bool NoDictionaryIsChangedElsewhere(IOperation site, IPropertySymbol map)
        {
            IOperation root = site;
            while (root.Parent is { } parent)
            {
                root = parent;
            }

            foreach (IOperation node in root.Descendants())
            {
                switch (node)
                {
                    case IInvocationOperation { Instance: { } receiver } call
                        when FrameworkApi.Is(call.TargetMethod.ContainingType, FrameworkApi.Dictionary)
                            && !FrameworkApi.IsAny(call.TargetMethod, ReadOnlyDictionaryApis):
                        if (!IsFreshLocal(Strip(receiver), root))
                        {
                            return false;
                        }

                        break;
                    case IAssignmentOperation { Target: IPropertyReferenceOperation { Property.IsIndexer: true, Instance: { } indexed } indexer } when FrameworkApi.Is(indexer.Property.ContainingType, FrameworkApi.Dictionary):
                        if (!IsFreshLocal(Strip(indexed), root))
                        {
                            return false;
                        }

                        break;
                    default:
                        break;
                }
            }

            return map.SetMethod is null;
        }

        private static bool IsFreshLocal(IOperation receiver, IOperation root)
        {
            if (receiver is not ILocalReferenceOperation reference)
            {
                return false;
            }

            ILocalSymbol local = reference.Local;
            int declarations = 0;
            foreach (IOperation node in root.Descendants())
            {
                if (node is IVariableDeclaratorOperation declarator && SymbolEqualityComparer.Default.Equals(declarator.Symbol, local))
                {
                    declarations++;
                    if (declarator.Initializer is not { Value: var value } || Strip(value) is not (IObjectCreationOperation or IInvalidOperation))
                    {
                        return false;
                    }
                }
                else if (WriteTargets.AssignedBy(node).Any(target => target is ILocalReferenceOperation written && SymbolEqualityComparer.Default.Equals(written.Local, local)))
                {
                    return false;
                }
                else if (node is IArgumentOperation { Value: var passed } && Strip(passed) is ILocalReferenceOperation argumentLocal && SymbolEqualityComparer.Default.Equals(argumentLocal.Local, local))
                {
                    // Passed to a call (the constructor of the result): it is then the result's, not an element's map, as it was made here.
                    continue;
                }
            }

            // UGG override: UGG7001
            // Why: the source of the 1 is the meaning of fresh: the local has exactly one declaration, the one with the creation initializer; the count is of the declarators of that local.
            return declarations == 1;
        }

        private static bool Contains(IOperation outer, IOperation inner)
        {
            for (IOperation? current = inner; current is not null; current = current.Parent)
            {
                if (ReferenceEquals(current, outer))
                {
                    return true;
                }
            }

            return false;
        }

        private static IOperation Strip(IOperation operation)
        {
            IOperation current = operation;
            while (true)
            {
                switch (current)
                {
                    case IConversionOperation { IsTryCast: false } conversion when conversion.Conversion.IsImplicit || conversion.Conversion.IsIdentity:
                        current = conversion.Operand;
                        continue;
                    case IParenthesizedOperation parenthesized:
                        current = parenthesized.Operand;
                        continue;
                    default:
                        return current;
                }
            }
        }

        private static bool IsNull(IOperation operation) =>
            Strip(operation) is { ConstantValue: { HasValue: true, Value: null } } or IDefaultValueOperation;

        private static bool IsGetOnlyAutoProperty(IPropertySymbol property, Compilation compilation) =>
            property is { IsStatic: false, IsIndexer: false, IsVirtual: false, IsAbstract: false, IsOverride: false, SetMethod: null }
            && property.ExplicitInterfaceImplementations.IsEmpty
            && TrackedValue.HandsOutItsField(property, compilation);

        // The calls of a dictionary that change nothing; every other call of a dictionary is taken to change it.
        private static readonly string[] ReadOnlyDictionaryApis =
        {
            "System.Collections.Generic.Dictionary<TKey, TValue>.TryGetValue(TKey, out TValue)",
            "System.Collections.Generic.Dictionary<TKey, TValue>.ContainsKey(TKey)",
            "System.Collections.Generic.Dictionary<TKey, TValue>.ContainsValue(TValue)",
            "System.Collections.Generic.Dictionary<TKey, TValue>.GetEnumerator()",
        };
    }
}
