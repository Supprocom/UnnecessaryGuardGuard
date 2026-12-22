using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Which operations count as a call for the rule that calls remove facts about fields and elements.</summary>
    internal static class FactCalls
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<IMethodSymbol, bool>> NonKillingMethodCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<IPropertySymbol, bool>> NonKillingPropertyCache = new();

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<INamedTypeSymbol, bool>> InitializerCodeCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, HashSet<ISymbol>> SourceBaseCache = new();

        /// <summary>
        /// True when the operation can run code of the program or change what other code sees: an invocation outside
        /// the operation table, a constructor, a property access, <c>await</c> and <c>lock</c>.
        /// </summary>
        public static bool IsKillingCall(IOperation operation, Compilation? compilation = null) =>
            operation switch
            {
                IInvocationOperation invocation => IsKillingInvocation(invocation, compilation ?? WellKnown.CompilationOf(invocation)),
                IObjectCreationOperation creation => creation.Constructor is { } constructor
                    && !IsOperationTable(constructor)
                    && !IsEmptyListCreation(creation),
                IPropertyReferenceOperation property => !IsNonKillingProperty(property.Property, compilation ?? WellKnown.CompilationOf(property)),
                IEventReferenceOperation => true,
                IAwaitOperation => true,
                ILockOperation => true,
                _ => RunsHiddenCode(operation, compilation ?? WellKnown.CompilationOf(operation)),
            };

        /// <summary>
        /// The one place for code of ours or of others that runs although no call is written: what it can change is what a call
        /// can. An operation written as a call, a property, an event, an await or a lock is <see cref="IsKillingCall"/>'s own.
        /// </summary>
        public static bool RunsHiddenCode(IOperation operation, Compilation? compilation) =>
            operation switch
            {
                // A setter runs after the value was computed, and one of the SDK may change what it counts (BitArray.Length).
                // An indexer's write is judged where the write is.
                _ when SetterOf(operation) is { } setter && !setter.IsIndexer && !IsPlainAutoProperty(setter) => true,
                // The first access to a static field of another type can run its static constructor.
                IFieldReferenceOperation { Field: { IsStatic: true, IsConst: false } } used => RunsTypeInitializer(used, compilation),
                // The caller of an iterator runs between two of its values.
                IReturnOperation { Kind: OperationKind.YieldReturn } => true,
                IBinaryOperation { OperatorMethod: { } declared } => MayRunCode(declared, compilation),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, Type.SpecialType: SpecialType.System_String } joined =>
                    IsFormatted(joined.LeftOperand, compilation) || IsFormatted(joined.RightOperand, compilation),
                IUnaryOperation unary => MayRunCode(unary.OperatorMethod, compilation),
                IConversionOperation conversion => MayRunCode(conversion.OperatorMethod, compilation)
                    || ConvertsElementsByCode(conversion.Operand.Type, conversion.Type, compilation),
                ICoalesceOperation coalesce => MayRunCode(coalesce.ValueConversion.MethodSymbol, compilation),
                // `==` of two tuples calls each element's operator.
                ITupleBinaryOperation tuples => ComparesByCode(tuples.LeftOperand.Type, compilation) || ComparesByCode(tuples.RightOperand.Type, compilation),
                IIncrementOrDecrementOperation increment => MayRunCode(increment.OperatorMethod, compilation),
                ICompoundAssignmentOperation compound => MayRunCode(compound.OperatorMethod, compilation)
                    || MayRunCode(compound.InConversion.MethodSymbol, compilation)
                    || MayRunCode(compound.OutConversion.MethodSymbol, compilation)
                    || (compound.Type?.SpecialType == SpecialType.System_String && IsFormatted(compound.Value, compilation)),
                IInterpolationOperation part => IsFormatted(part.Expression, compilation),
                IDeconstructionAssignmentOperation deconstruction => IsDeconstructedByAMethod(deconstruction.Value, compilation),
                IRecursivePatternOperation { DeconstructSymbol: IMethodSymbol deconstruct } => MayRunCode(deconstruct, compilation),
                IListPatternOperation list => MayRunCode(list.LengthSymbol, compilation) || MayRunCode(list.IndexerSymbol, compilation),
                ISlicePatternOperation slice => MayRunCode(slice.SliceSymbol, compilation),
                IImplicitIndexerReferenceOperation implied => MayRunCode(implied.LengthSymbol, compilation) || MayRunCode(implied.IndexerSymbol, compilation),
                IWithOperation copied => MayRunCode(copied.CloneMethod, compilation),
                ICollectionExpressionOperation collection => MayRunCode(collection.ConstructMethod, compilation)
                    || collection.Elements.OfType<ISpreadOperation>().Any(spread => !RunsOnlySdkCode(spread.Operand.Type, compilation)),
                // Dispose, MoveNext and the handler's appends: the graph lowers these into calls; here as they stand.
                IUsingOperation or IUsingDeclarationOperation or IInterpolatedStringHandlerCreationOperation => true,
                IForEachLoopOperation loop => FactContext.Unwrap(loop.Collection).Type is not (IArrayTypeSymbol or { SpecialType: SpecialType.System_String }),
                ITypeParameterObjectCreationOperation or IFunctionPointerInvocationOperation => true,
                IDynamicInvocationOperation or IDynamicObjectCreationOperation or IDynamicMemberReferenceOperation or IDynamicIndexerAccessOperation => true,
                _ => false,
            };

        // The property the operation writes after its object exists, or null.
        private static IPropertySymbol? SetterOf(IOperation operation)
        {
            IOperation? target = operation switch
            {
                IAssignmentOperation assignment => assignment.Target,
                IIncrementOrDecrementOperation increment => increment.Target,
                _ => null,
            };
            return target is IPropertyReferenceOperation { Property: { SetMethod: not null } property } ? property : null;
        }

        // An operator or accessor of the SDK runs none of our code.
        private static bool MayRunCode(ISymbol? member, Compilation? compilation) =>
            member switch
            {
                IMethodSymbol method => !IsOperationTable(method) && !IsOfTheSdk(method.ContainingType, compilation),
                IPropertySymbol property => !IsNonKillingProperty(property, compilation),
                _ => false,
            };

        private static bool IsOfTheSdk(ITypeSymbol? type, Compilation? compilation) =>
            type is INamedTypeSymbol named && compilation is not null && DotNetAssemblies.ShipsWithSdk(compilation, named);

        // Text made of an object calls its ToString.
        private static bool IsFormatted(IOperation operand, Compilation? compilation)
        {
            ITypeSymbol? type = FactContext.Unwrap(operand).Type;
            if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, TypeArguments: [var underlying] })
            {
                type = underlying;
            }

            return type is not null && !RunsOnlySdkCode(type, compilation);
        }

        // Formatting or enumerating a value of this type runs no code of ours: a primitive, a string, an enum, an array, and a type of
        // the SDK that is made of such types and that no type of the program derives from.
        private static bool RunsOnlySdkCode(ITypeSymbol? type, Compilation? compilation)
        {
            if (type is null)
            {
                return false;
            }

            if (type.SpecialType is not (SpecialType.None or SpecialType.System_Object) || type.TypeKind is TypeKind.Enum or TypeKind.Array)
            {
                return true;
            }

            return type is INamedTypeSymbol { TypeKind: not TypeKind.Interface, SpecialType: SpecialType.None } named
                && compilation is not null
                && IsOfTheSdk(named, compilation)
                && named.TypeArguments.All(argument => RunsOnlySdkCode(argument, compilation))
                && (named.IsValueType || named.IsSealed || !SourceBasesOf(compilation).Contains(named.OriginalDefinition));
        }

        // Every class a type of the program derives from.
        private static HashSet<ISymbol> SourceBasesOf(Compilation compilation) =>
            SourceBaseCache.GetValue(compilation, static built =>
            {
                var bases = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
                var pending = new Stack<INamespaceOrTypeSymbol>();
                pending.Push(built.Assembly.GlobalNamespace);
                while (pending.Count > 0)
                {
                    INamespaceOrTypeSymbol current = pending.Pop();
                    foreach (INamespaceOrTypeSymbol member in current.GetMembers().OfType<INamespaceOrTypeSymbol>())
                    {
                        pending.Push(member);
                    }

                    for (INamedTypeSymbol? type = (current as INamedTypeSymbol)?.BaseType; type is not null; type = type.BaseType)
                    {
                        _ = bases.Add(type.OriginalDefinition);
                    }
                }

                return bases;
            });

        private static bool ConvertsElementsByCode(ITypeSymbol? from, ITypeSymbol? to, Compilation? compilation) =>
            from is INamedTypeSymbol { IsTupleType: true } source
            && to is INamedTypeSymbol { IsTupleType: true } target
            && source.TupleElements.Length == target.TupleElements.Length
            && compilation is CSharpCompilation csharp
            && source.TupleElements.Zip(target.TupleElements, (one, other) => (From: one.Type, To: other.Type))
                .Any(pair => MayRunCode(csharp.ClassifyConversion(pair.From, pair.To).MethodSymbol, compilation)
                    || ConvertsElementsByCode(pair.From, pair.To, compilation));

        // The type, or an element of the tuple, declares an equality operator of its own.
        private static bool ComparesByCode(ITypeSymbol? type, Compilation? compilation)
        {
            if (type is INamedTypeSymbol { IsTupleType: true } tuple)
            {
                return tuple.TupleElements.Any(element => ComparesByCode(element.Type, compilation));
            }

            for (ITypeSymbol? current = type; current is INamedTypeSymbol { SpecialType: SpecialType.None }; current = current.BaseType)
            {
                if (current.GetMembers("op_Equality").OfType<IMethodSymbol>().Any(declared => MayRunCode(declared, compilation)))
                {
                    return true;
                }
            }

            return false;
        }

        // The type has a static constructor, or a static initializer that calls code of ours, and the access stands outside the type.
        private static bool RunsTypeInitializer(IFieldReferenceOperation used, Compilation? compilation)
        {
            INamedTypeSymbol type = used.Field.ContainingType.OriginalDefinition;
            if (compilation is null || type.DeclaringSyntaxReferences.IsEmpty)
            {
                return false;
            }

            TypeDeclarationSyntax? within = used.Syntax.FirstAncestorOrSelf<TypeDeclarationSyntax>();
            if (type.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax() == within))
            {
                return false;
            }

            var cache = InitializerCodeCache.GetValue(
                compilation,
                static _ => new System.Collections.Concurrent.ConcurrentDictionary<INamedTypeSymbol, bool>(SymbolEqualityComparer.Default));
            return cache.GetOrAdd(type, held => HasInitializerCode(held, compilation));
        }

        private static bool HasInitializerCode(INamedTypeSymbol type, Compilation compilation) =>
            type.StaticConstructors.Any(static constructor => !constructor.IsImplicitlyDeclared)
            || type.DeclaringSyntaxReferences
                .Select(static reference => reference.GetSyntax())
                .OfType<TypeDeclarationSyntax>()
                .SelectMany(static declaration => declaration.Members)
                .Where(static member => member.Modifiers.Any(SyntaxKind.StaticKeyword))
                .SelectMany(static member => member.DescendantNodes().OfType<EqualsValueClauseSyntax>())
                .SelectMany(static initializer => initializer.DescendantNodes())
                .Where(static node => node is InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax)
                .Any(node => Analysis.CompilationModels.Of(compilation, node.SyntaxTree).GetSymbolInfo(node).Symbol is IMethodSymbol called
                    && !called.DeclaringSyntaxReferences.IsEmpty);

        private static bool IsDeconstructedByAMethod(IOperation value, Compilation? compilation)
        {
            ITypeSymbol? type = FactContext.Unwrap(value).Type;
            return type is { IsTupleType: false } && !IsOfTheSdk(type, compilation);
        }

        private static bool IsKillingInvocation(IInvocationOperation invocation, Compilation? compilation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (IsOperationTable(method))
            {
                return false;
            }

            if (compilation is not null && WellKnown.IsSdkType(compilation, method.ContainingType, "System.Linq.Enumerable"))
            {
                return !IsPureEnumerableQuery(invocation, compilation);
            }

            if (compilation is null)
            {
                return !IsReadOnlySdkOrThrowHelperCall(invocation, compilation: null);
            }

            var cache = NonKillingMethodCache.GetValue(
                compilation,
                static _ => new System.Collections.Concurrent.ConcurrentDictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default));
            IMethodSymbol original = method.OriginalDefinition;
            if (!cache.TryGetValue(original, out bool nonKilling))
            {
                nonKilling = cache.GetOrAdd(original, _ => IsReadOnlySdkOrThrowHelperCall(invocation, compilation));
            }

            return !nonKilling;
        }

        private static bool IsNonKillingProperty(IPropertySymbol property, Compilation? compilation)
        {
            if (compilation is null)
            {
                return IsLibraryProperty(property, compilation: null) || IsPlainAutoProperty(property);
            }

            var cache = NonKillingPropertyCache.GetValue(
                compilation,
                static _ => new System.Collections.Concurrent.ConcurrentDictionary<IPropertySymbol, bool>(SymbolEqualityComparer.Default));
            IPropertySymbol original = property.OriginalDefinition;
            return cache.TryGetValue(original, out bool nonKilling)
                ? nonKilling
                : cache.GetOrAdd(original, target => IsLibraryProperty(target, compilation) || IsPlainAutoProperty(target));
        }

        private static bool IsEmptyListCreation(IObjectCreationOperation creation) =>
            (creation.Initializer is null || creation.Initializer.Initializers.IsEmpty)
            && WellKnown.IsLibraryType(creation.Type, "System.Collections.Generic.List`1")
            && (creation.Arguments.IsEmpty
                || (creation.Arguments.Length == sizeof(byte) && creation.Arguments[0].Parameter?.Type.SpecialType == SpecialType.System_Int32));

        private static bool IsReadOnlySdkOrThrowHelperCall(IInvocationOperation invocation, Compilation? compilation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            INamedTypeSymbol? owner = method.ContainingType;
            if (owner is null || !WellKnown.IsDeclaredInMetadata(owner))
            {
                return false;
            }

            if (compilation is not null && Guards.GuardWalker.IsThrowHelper(compilation, invocation))
            {
                return true;
            }

            if (WellKnown.IsLibraryType(owner, "System.BitConverter", "System.Numerics.BitOperations"))
            {
                return !method.ReturnsVoid && method.Parameters.All(static p => p.RefKind == RefKind.None);
            }

            if (WellKnown.IsLibraryType(owner, "System.MemoryExtensions") && NameIs(method.Name, "AsSpan"))
            {
                return true;
            }

            if (WellKnown.IsLibraryType(owner, "System.Runtime.Intrinsics.Vector128"))
            {
                return !method.ReturnsVoid
                    && (NameIs(method.Name, "LoadUnsafe") || method.Parameters.All(static p => p.RefKind != RefKind.Out));
            }

            if (WellKnown.IsLibraryType(owner, "System.Runtime.CompilerServices.Unsafe"))
            {
                return method.Name is "ReadUnaligned" or "Read" or "Add" or "AddByteOffset" or "As" or "AsRef" or "SizeOf" or "AreSame" or "IsNullRef";
            }

            if (WellKnown.IsLibraryType(owner, "System.Collections.Generic.Dictionary`2", "System.Collections.Generic.IDictionary`2", "System.Collections.Generic.IReadOnlyDictionary`2"))
            {
                return method.Name is "TryGetValue" or "ContainsKey";
            }

            if (WellKnown.IsLibraryType(owner, "System.Collections.Generic.HashSet`1") && NameIs(method.Name, "Contains"))
            {
                return true;
            }

            if (WellKnown.IsLibraryType(owner, "Microsoft.CodeAnalysis.SymbolEqualityComparer")
                && method.Name is "Equals" or "GetHashCode")
            {
                return true;
            }

            return WellKnown.IsLibraryType(owner, "System.Collections.Generic.IEqualityComparer`1") && NameIs(method.Name, "Equals");
        }

        private static bool IsPureEnumerableQuery(IInvocationOperation invocation, Compilation? compilation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (compilation is null || !WellKnown.IsSdkType(compilation, method.ContainingType, "System.Linq.Enumerable"))
            {
                return false;
            }

            if (method.Name is "Select" or "Where" or "OfType" or "Cast")
            {
                // Deferred iterators execute no user code until enumerated.
                return true;
            }

            if (method.Name is not ("Average" or "Sum" or "Any" or "All" or "Count" or "LongCount" or "ToArray" or "ToList"))
            {
                return false;
            }

            foreach (IArgumentOperation argument in invocation.Arguments)
            {
                if (argument.Parameter?.Type is INamedTypeSymbol { TypeKind: TypeKind.Delegate })
                {
                    IOperation unwrapped = FactContext.Unwrap(argument.Value);
                    if (unwrapped is IDelegateCreationOperation creation)
                    {
                        unwrapped = FactContext.Unwrap(creation.Target);
                    }

                    IAnonymousFunctionOperation? lambda = unwrapped as IAnonymousFunctionOperation
                        ?? (unwrapped.Syntax.SyntaxTree is { } tree && compilation.ContainsSyntaxTree(tree)
                            ? Analysis.CompilationModels.Of(compilation, tree).GetOperation(unwrapped.Syntax) as IAnonymousFunctionOperation
                            : null);
                    if (lambda is null || lambda.Body.DescendantsAndSelf().Any(node => IsKillingCall(node, compilation)))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>True for the methods of System.Math, System.MathF, and of the built-in value and string types.</summary>
        public static bool IsOperationTable(IMethodSymbol method)
        {
            INamedTypeSymbol type = method.ContainingType;
            if (type.SpecialType != SpecialType.None)
            {
                return type.SpecialType is SpecialType.System_Boolean
                    or SpecialType.System_Char
                    or SpecialType.System_SByte
                    or SpecialType.System_Byte
                    or SpecialType.System_Int16
                    or SpecialType.System_UInt16
                    or SpecialType.System_Int32
                    or SpecialType.System_UInt32
                    or SpecialType.System_Int64
                    or SpecialType.System_UInt64
                    or SpecialType.System_Decimal
                    or SpecialType.System_Single
                    or SpecialType.System_Double
                    or SpecialType.System_String
                    or SpecialType.System_IntPtr
                    or SpecialType.System_UIntPtr
                    or SpecialType.System_DateTime
                    or SpecialType.System_Enum
                    or SpecialType.System_ValueType;
            }

            return IsMathType(type);
        }

        /// <summary>
        /// The bit width of the argument when the call is System.Numerics.BitOperations.Log2 of an unsigned 32 or 64 bit value (the API
        /// resolved from the compilation's references, not by name), else null.
        /// </summary>
        public static int? Log2Width(IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod;

            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET signature of System.Numerics.BitOperations.Log2: it takes exactly one argument (the value whose bit width is read); the count is of the method's parameters.
            if (!NameIs(method.Name, "Log2")
                || method.Parameters.Length != 1
                || !WellKnown.IsType(method.ContainingType, invocation.SemanticModel?.Compilation, "System.Numerics.BitOperations"))
            {
                return null;
            }

            return method.Parameters[0].Type.SpecialType switch
            {
                SpecialType.System_UInt32 => sizeof(uint) * Limits.LimitsCollector.BitsPerByte,
                SpecialType.System_UInt64 => sizeof(ulong) * Limits.LimitsCollector.BitsPerByte,
                _ => null,
            };
        }

        /// <summary>Ordinal equality of two names.</summary>
        public static bool NameIs(string actual, string expected) => string.Equals(actual, expected, System.StringComparison.Ordinal);

        /// <summary>
        /// True when the method is one of the named members of System.Math or System.MathF: the same symbol as the member the resolved type declares
        /// (an overload of it, constructed or not), never a method of that name on another type.
        /// </summary>
        public static bool IsMathMember(IMethodSymbol method, params string[] names) =>
            method.ContainingType is { } owner
            && IsMathType(owner)
            && names.Any(name => owner.OriginalDefinition.GetMembers(name).OfType<IMethodSymbol>().Any(member => SymbolEqualityComparer.Default.Equals(member, method.OriginalDefinition)));

        /// <summary>True for System.Math and System.MathF.</summary>
        public static bool IsMathType(INamedTypeSymbol type) =>
            WellKnown.IsLibraryType(type, "System.Math", "System.MathF");

        /// <summary>
        /// True for an auto-property that no subclass can replace: its accessors are generated and only read or write
        /// the backing field.
        /// </summary>
        public static bool IsPlainAutoProperty(IPropertySymbol property) =>
            !property.IsVirtual
            && !property.IsAbstract
            && !property.IsOverride
            && property.ExplicitInterfaceImplementations.IsEmpty
            && TrackedValue.HandsOutItsField(property)
            && TrackedValue.StoresInItsField(property);

        /// <summary>True for a stateless property of an SDK-shipped library type other than the few that read changing state, such as Lazy.Value, Task.Result or IEnumerator.Current.</summary>
        public static bool IsLibraryProperty(IPropertySymbol property, Compilation? compilation) =>
            !WellKnown.HasSourceLocation(property)
            && !IsImpureLibraryProperty(property)
            && ((compilation is not null && DotNetAssemblies.ShipsWithSdk(compilation, property.ContainingType))
                || (property.SetMethod is null && IsReadOnlyRoslynMetadataOwner(property.ContainingType)));

        internal static bool IsReadOnlyRoslynMetadataOwner(INamedTypeSymbol? owner) =>
            WellKnown.IsLibraryType(
                owner,
                "Microsoft.CodeAnalysis.IOperation",
                "Microsoft.CodeAnalysis.Operations.IAnonymousFunctionOperation",
                "Microsoft.CodeAnalysis.Operations.ILocalFunctionOperation",
                "Microsoft.CodeAnalysis.Diagnostics.OperationAnalysisContext",
                "Microsoft.CodeAnalysis.Diagnostics.OperationBlockAnalysisContext",
                "Microsoft.CodeAnalysis.ISymbol",
                "Microsoft.CodeAnalysis.SymbolEqualityComparer",
                "Microsoft.CodeAnalysis.SyntaxNode");

        private static bool IsImpureLibraryProperty(IPropertySymbol property) =>
            (NameIs(property.Name, "Value") && WellKnown.IsLibraryType(property.ContainingType, "System.Lazy`1"))
            || (NameIs(property.Name, "Result") && WellKnown.IsLibraryType(property.ContainingType, "System.Threading.Tasks.Task`1", "System.Threading.Tasks.ValueTask`1"))
            || IsEnumeratorCurrent(property);

        // The property is, or implements, the Current of IEnumerator, IEnumerator<T> or IAsyncEnumerator<T>.
        private static bool IsEnumeratorCurrent(IPropertySymbol property)
        {
            if (!NameIs(property.Name, "Current") || property.ContainingType is not { } owner)
            {
                return false;
            }

            foreach (INamedTypeSymbol contract in owner.TypeKind == TypeKind.Interface ? owner.AllInterfaces.Add(owner) : owner.AllInterfaces)
            {
                if (contract.SpecialType is not (SpecialType.System_Collections_IEnumerator or SpecialType.System_Collections_Generic_IEnumerator_T)
                    && !WellKnown.IsLibraryType(contract, "System.Collections.Generic.IAsyncEnumerator`1"))
                {
                    continue;
                }

                foreach (IPropertySymbol member in contract.GetMembers("Current").OfType<IPropertySymbol>())
                {
                    ISymbol? implementation = owner.TypeKind == TypeKind.Interface ? member : owner.FindImplementationForInterfaceMember(member);
                    if (SymbolEqualityComparer.Default.Equals(implementation?.OriginalDefinition, property.OriginalDefinition))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
