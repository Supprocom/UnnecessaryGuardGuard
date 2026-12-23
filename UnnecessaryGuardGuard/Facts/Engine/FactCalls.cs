using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>Which operations count as a call for the rule that calls remove facts about fields and elements.</summary>
    internal static class FactCalls
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<IMethodSymbol, bool>> NonKillingMethodCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<IPropertySymbol, bool>> NonKillingPropertyCache = new();

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<INamedTypeSymbol, IMethodSymbol[]?>> InitializerCodeCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<IPropertySymbol, IMethodSymbol[]>> GetterCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, INamedTypeSymbol[]> SourceTypeCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, SourceContracts> SourceContractCache = new();

        // The transfer asks at every pass over an operation, and IsKillingCall asks again.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IOperation, System.Runtime.CompilerServices.StrongBox<IReadOnlyList<IMethodSymbol>?>> CalleeCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, HashSet<ISymbol>> SourceBaseCache = new();

        /// <summary>
        /// True when the operation can run code of the program or change what other code sees: an invocation outside
        /// the operation table, a constructor, a property access, <c>await</c> and <c>lock</c>.
        /// </summary>
        public static bool IsKillingCall(IOperation operation, Compilation? compilation = null) =>
            IsKillingAsWritten(operation, compilation) || RunsHiddenCode(operation, compilation ?? WellKnown.CompilationOf(operation));

        /// <summary>
        /// The part of <see cref="IsKillingCall"/> the operation is written as. An operation can have this and hidden code too, and
        /// each has its own effect.
        /// </summary>
        public static bool IsKillingAsWritten(IOperation operation, Compilation? compilation = null) =>
            !IsLoweredForEachOfArray(operation, compilation)
            && operation switch
            {
                IInvocationOperation invocation => IsKillingInvocation(invocation, compilation ?? WellKnown.CompilationOf(invocation)),
                IObjectCreationOperation creation => creation.Constructor is { } constructor
                    && !IsOperationTable(constructor)
                    && !IsEmptyListCreation(creation)
                    && !IsSdkTextHandlerCreation(creation, compilation ?? WellKnown.CompilationOf(creation)),
                IPropertyReferenceOperation property => !IsNonKillingProperty(property.Property, compilation ?? WellKnown.CompilationOf(property)),
                IEventReferenceOperation => true,
                IAwaitOperation => true,
                ILockOperation => true,
                _ => false,
            };

        /// <summary>
        /// True when code of ours or of others can run although no call is written. An operation written as a call, a property, an
        /// event, an await or a lock is <see cref="IsKillingCall"/>'s own.
        /// </summary>
        public static bool RunsHiddenCode(IOperation operation, Compilation? compilation) =>
            HiddenCalleesOf(operation, compilation) is not { Count: 0 };

        /// <summary>
        /// The one place for code that runs although no call is written. The methods it runs, none when nothing of ours can, and null
        /// when what runs can't be named: what a known method can change is what a written call of it can.
        /// </summary>
        public static IReadOnlyList<IMethodSymbol>? HiddenCalleesOf(IOperation operation, Compilation? compilation)
        {
            if (!CanHide(operation))
            {
                return NoCallee;
            }

            if (compilation is not null && CalleeCache.TryGetValue(operation, out var known))
            {
                return known.Value;
            }

            IReadOnlyList<IMethodSymbol>? callees = Both(TypeInitializersAt(operation, compilation), RunsAt(operation, compilation));
            if (compilation is not null)
            {
                _ = CalleeCache.GetValue(operation, _ => new System.Runtime.CompilerServices.StrongBox<IReadOnlyList<IMethodSymbol>?>(callees));
            }

            return callees;
        }

        // The kinds TypeInitializersAt and RunsAt answer for: the many others cost neither a look nor a cache entry.
        private static bool CanHide(IOperation operation) =>
            operation switch
            {
                IFieldReferenceOperation field => field.Field.IsStatic && !field.Field.IsConst,
                IBinaryOperation binary => binary.OperatorMethod is not null || binary.Type?.SpecialType == SpecialType.System_String,
                IUnaryOperation unary => unary.OperatorMethod is not null,
                IConversionOperation conversion => conversion.OperatorMethod is not null || conversion.Operand.Type is { IsTupleType: true },
                ISimpleAssignmentOperation assignment => assignment.Target is IPropertyReferenceOperation,
                IAssignmentOperation or IIncrementOrDecrementOperation => true,
                IInvocationOperation invocation => invocation.TargetMethod.IsStatic,
                IObjectCreationOperation or IPropertyReferenceOperation or IReturnOperation or ICoalesceOperation or ITupleBinaryOperation => true,
                IInterpolationOperation or IRecursivePatternOperation or IListPatternOperation or ISlicePatternOperation => true,
                IImplicitIndexerReferenceOperation or IWithOperation or ICollectionExpressionOperation or IInterpolatedStringHandlerCreationOperation => true,
                IUsingOperation or IUsingDeclarationOperation or IForEachLoopOperation => true,
                ITypeParameterObjectCreationOperation or IFunctionPointerInvocationOperation => true,
                IDynamicInvocationOperation or IDynamicObjectCreationOperation or IDynamicMemberReferenceOperation or IDynamicIndexerAccessOperation => true,
                _ => false,
            };

        // The hidden code of the operation itself, type initializers aside.
        private static IReadOnlyList<IMethodSymbol>? RunsAt(IOperation operation, Compilation? compilation) =>
            operation switch
            {
                // A setter runs after the value was computed, and one of the SDK may change what it counts (BitArray.Length).
                // An indexer's write is judged where the write is.
                _ when SetterOf(operation) is { SetMethod: { } accessor } setter && !setter.IsIndexer && !(compilation is not null && IsPlainAutoProperty(setter, compilation)) =>
                    new[] { accessor },
                IPropertyReferenceOperation read => ProgramGettersOf(read, compilation),
                // The caller of an iterator runs between two of its values.
                IReturnOperation { Kind: OperationKind.YieldReturn } => null,
                IBinaryOperation { OperatorMethod: { } declared } => Run(declared, compilation),
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, Type.SpecialType: SpecialType.System_String } joined =>
                    Both(TextOf(joined.LeftOperand, compilation), TextOf(joined.RightOperand, compilation)),
                IUnaryOperation unary => Run(unary.OperatorMethod, compilation),
                IConversionOperation conversion => Both(
                    Run(conversion.OperatorMethod, compilation),
                    ElementConversionsOf(conversion.Operand.Type, conversion.Type, compilation)),
                ICoalesceOperation coalesce => Run(coalesce.ValueConversion.MethodSymbol, compilation),
                // `==` of two tuples calls each element's operator.
                ITupleBinaryOperation tuples => Both(
                    EqualityOf(tuples.LeftOperand.Type, tuples.OperatorKind, compilation),
                    EqualityOf(tuples.RightOperand.Type, tuples.OperatorKind, compilation)),
                IIncrementOrDecrementOperation increment => Run(increment.OperatorMethod, compilation),
                ICompoundAssignmentOperation compound => Both(
                    Both(Run(compound.OperatorMethod, compilation), Run(compound.InConversion.MethodSymbol, compilation)),
                    Both(
                        Run(compound.OutConversion.MethodSymbol, compilation),
                        compound.Type?.SpecialType == SpecialType.System_String ? TextOf(compound.Value, compilation) : NoCallee)),
                IInterpolationOperation part => FormattedOf(part.Expression, compilation),
                IDeconstructionAssignmentOperation deconstruction => DeconstructionOf(deconstruction, compilation),
                IRecursivePatternOperation { DeconstructSymbol: IMethodSymbol deconstruct } => Run(deconstruct, compilation),
                IListPatternOperation list => Both(Run(list.LengthSymbol, compilation), Run(list.IndexerSymbol, compilation)),
                ISlicePatternOperation slice => Run(slice.SliceSymbol, compilation),
                IImplicitIndexerReferenceOperation implied => Both(Run(implied.LengthSymbol, compilation), Run(implied.IndexerSymbol, compilation)),
                IWithOperation copied => Run(copied.CloneMethod, compilation),
                ICollectionExpressionOperation collection => collection.Elements.OfType<ISpreadOperation>().Any(spread => !EnumeratesOnlySdk(FactContext.Unwrap(spread.Operand).Type, compilation))
                    ? null
                    : Run(collection.ConstructMethod, compilation),
                // The SDK's own handler formats into its own text: only a value of ours runs anything.
                IInterpolatedStringHandlerCreationOperation handler => IsSdkTextHandler(handler.Type, compilation)
                    && handler.Content.DescendantsAndSelf().OfType<IInvocationOperation>().All(append => TakesOnlySdkValues(append.Arguments, compilation))
                        ? NoCallee
                        : null,
                // Dispose and MoveNext: the graph lowers these into calls; here as they stand.
                IUsingOperation or IUsingDeclarationOperation => null,
                IForEachLoopOperation loop => FactContext.Unwrap(loop.Collection).Type is IArrayTypeSymbol or { SpecialType: SpecialType.System_String }
                    || EnumeratesAsWrittenOnlySdk(loop, compilation)
                    ? NoCallee
                    : null,
                ITypeParameterObjectCreationOperation or IFunctionPointerInvocationOperation => null,
                IDynamicInvocationOperation or IDynamicObjectCreationOperation or IDynamicMemberReferenceOperation or IDynamicIndexerAccessOperation => null,
                _ => NoCallee,
            };

        // A collection of the SDK where nothing of the program can be enumerated, each element taken as it is: a user conversion or
        // a Deconstruct in the loop's head would be code of the program.
        private static bool EnumeratesAsWrittenOnlySdk(IForEachLoopOperation loop, Compilation? compilation) =>
            loop.LoopControlVariable is IVariableDeclaratorOperation
            && loop.Syntax is ForEachStatementSyntax statement
            && loop.SemanticModel is { } model
            && !model.GetForEachStatementInfo(statement).ElementConversion.IsUserDefined
            && EnumeratesOnlySdk(FactContext.Unwrap(loop.Collection).Type, compilation);

        private static IReadOnlyList<IMethodSymbol> NoCallee => System.Array.Empty<IMethodSymbol>();

        private static IReadOnlyList<IMethodSymbol>? Both(IReadOnlyList<IMethodSymbol>? one, IReadOnlyList<IMethodSymbol>? other) =>
            one is null || other is null ? null
            : one.Count == 0 ? other
            : other.Count == 0 ? one
            : one.Concat(other).ToArray();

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
        private static IReadOnlyList<IMethodSymbol>? Run(ISymbol? member, Compilation? compilation) =>
            member switch
            {
                IMethodSymbol method => IsOperationTable(method) || IsOfTheSdk(method.ContainingType, compilation) ? NoCallee : new[] { method },
                IPropertySymbol property => IsNonKillingProperty(property, compilation) || property.GetMethod is not { } get ? NoCallee : new[] { get },
                _ => NoCallee,
            };

        private static bool IsOfTheSdk(ITypeSymbol? type, Compilation? compilation) =>
            type is INamedTypeSymbol named && compilation is not null && DotNetAssemblies.ShipsWithSdk(compilation, named);

        // UGG override: UGG7001
        // Why: the 1 is the .NET declaration Nullable<T>: one type argument, the underlying type.
        private static ITypeSymbol? Underlying(ITypeSymbol? type) =>
            type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, TypeArguments: [var underlying] }
                ? underlying
                : type;

        // Text made of an object calls its ToString.
        private static IReadOnlyList<IMethodSymbol>? TextOf(IOperation operand, Compilation? compilation) =>
            Underlying(FactContext.AsWritten(operand).Type) is { } type ? ToStringOf(type, compilation) : NoCallee;

        private static IReadOnlyList<IMethodSymbol>? ToStringOf(ITypeSymbol type, Compilation? compilation)
        {
            if (RunsOnlySdkCode(type, compilation))
            {
                return NoCallee;
            }

            if (compilation is null || type is not INamedTypeSymbol { TypeKind: TypeKind.Class or TypeKind.Struct, SpecialType: SpecialType.None } named)
            {
                return null;
            }

            // A tuple and a pair format their parts.
            if (named.IsTupleType || WellKnown.IsLibraryType(named, "System.Collections.Generic.KeyValuePair`2"))
            {
                return named.TypeArguments.Aggregate(
                    (IReadOnlyList<IMethodSymbol>?)NoCallee,
                    (callees, argument) => Both(callees, ToStringOf(argument, compilation)));
            }

            for (INamedTypeSymbol? current = named; current is { SpecialType: SpecialType.None }; current = current.BaseType)
            {
                if (current.GetMembers("ToString").OfType<IMethodSymbol>().FirstOrDefault(static method => method.IsOverride && method.Parameters.IsEmpty) is { } declared)
                {
                    return declared.DeclarationsIn(compilation).IsEmpty && !(declared.IsImplicitlyDeclared && declared.IsDeclaredIn(compilation)) ? null : new[] { declared };
                }
            }

            // object's own names the type and runs nothing, unless a type of the program derives from this one and overrides it.
            return !named.IsSealed && !named.IsValueType && SourceBasesOf(compilation).Contains(named.OriginalDefinition) ? null : NoCallee;
        }

        // An interpolation calls IFormattable's method where the type has it, else ToString.
        private static IReadOnlyList<IMethodSymbol>? FormattedOf(IOperation operand, Compilation? compilation)
        {
            if (Underlying(FactContext.AsWritten(operand).Type) is not { } type)
            {
                return NoCallee;
            }

            if (RunsOnlySdkCode(type, compilation))
            {
                return NoCallee;
            }

            INamedTypeSymbol? formattable = type.AllInterfaces.FirstOrDefault(static contract => WellKnown.IsLibraryType(contract, "System.IFormattable"));
            if (formattable is null)
            {
                return ToStringOf(type, compilation);
            }

            return !type.AllInterfaces.Any(static contract => WellKnown.IsLibraryType(contract, "System.ISpanFormattable"))
                && formattable.GetMembers("ToString").FirstOrDefault() is { } slot
                && type.FindImplementationForInterfaceMember(slot) is IMethodSymbol implementation && compilation is not null && !implementation.DeclarationsIn(compilation).IsEmpty
                    ? new[] { implementation }
                    : null;
        }

        /// <summary>
        /// True when enumerating a value of this type runs no code of the program's: an array, a string, or a collection of the SDK
        /// where no type of the program can be enumerated, for one of the SDK may pass through to what it wraps. A parallel query
        /// runs what it was built from.
        /// </summary>
        public static bool EnumeratesOnlySdk(ITypeSymbol? type, Compilation? compilation) =>
            type is { TypeKind: TypeKind.Array } or { SpecialType: SpecialType.System_String }
            || (compilation is not null
                && type is INamedTypeSymbol { TypeKind: not TypeKind.Interface } named
                && IsOfTheSdk(named, compilation)
                && !IsParallelQuery(named)
                && !ContractsOfSource(compilation).Enumerable);

        /// <summary>
        /// True when disposing of a value of this type runs no code of the program's: a struct of the SDK, or a class of the SDK
        /// where no type of the program is disposable, for one of the SDK may dispose what it wraps.
        /// </summary>
        public static bool DisposesOnlySdk(ITypeSymbol? type, Compilation? compilation) =>
            compilation is not null
            && type is INamedTypeSymbol { TypeKind: not TypeKind.Interface } named
            && IsOfTheSdk(named, compilation)
            && (named.IsValueType || !ContractsOfSource(compilation).Disposable);

        // Whether any type of the program can be enumerated, and whether any can be disposed of.
        private static SourceContracts ContractsOfSource(Compilation compilation) =>
            SourceContractCache.GetValue(compilation, static built =>
            {
                INamedTypeSymbol[] implemented = SourceTypesOf(built).SelectMany(static type => type.AllInterfaces).ToArray();
                return new SourceContracts(
                    implemented.Any(static contract => contract.SpecialType == SpecialType.System_Collections_IEnumerable),
                    implemented.Any(static contract => contract.SpecialType == SpecialType.System_IDisposable
                        || WellKnown.IsLibraryType(contract, "System.IAsyncDisposable")));
            });

        private sealed class SourceContracts
        {
            public SourceContracts(bool enumerable, bool disposable)
            {
                Enumerable = enumerable;
                Disposable = disposable;
            }

            public bool Enumerable { get; }

            public bool Disposable { get; }
        }

        private static bool IsParallelQuery(INamedTypeSymbol type)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (WellKnown.IsLibraryType(current, "System.Linq.ParallelQuery", "System.Linq.ParallelQuery`1"))
                {
                    return true;
                }
            }

            return false;
        }

        // Formatting or enumerating a value of this type runs no code of ours: a primitive, a string, a decimal, a DateTime, an enum, an
        // array, and a type of the SDK that is made of such types, that no type of the program derives from and that formats nothing it
        // was handed as an object.
        private static bool RunsOnlySdkCode(ITypeSymbol? type, Compilation? compilation)
        {
            if (type is null)
            {
                return false;
            }

            if (type.TypeKind is TypeKind.Enum or TypeKind.Array || IsSelfContained(type.SpecialType))
            {
                return true;
            }

            return type is INamedTypeSymbol { TypeKind: not TypeKind.Interface, SpecialType: SpecialType.None or SpecialType.System_Nullable_T } named
                && compilation is not null
                && IsOfTheSdk(named, compilation)
                && !WellKnown.IsLibraryType(named, "System.Collections.DictionaryEntry")
                && named.TypeArguments.All(argument => RunsOnlySdkCode(argument, compilation))
                && (named.IsValueType || named.IsSealed || !SourceBasesOf(compilation).Contains(named.OriginalDefinition))
                && !FormatsOurException(named, compilation);
        }

        // Values that hold no object.
        private static bool IsSelfContained(SpecialType type) =>
            type is SpecialType.System_Boolean
                or SpecialType.System_Char
                or SpecialType.System_SByte
                or SpecialType.System_Byte
                or SpecialType.System_Int16
                or SpecialType.System_UInt16
                or SpecialType.System_Int32
                or SpecialType.System_UInt32
                or SpecialType.System_Int64
                or SpecialType.System_UInt64
                or SpecialType.System_Single
                or SpecialType.System_Double
                or SpecialType.System_Decimal
                or SpecialType.System_String
                or SpecialType.System_IntPtr
                or SpecialType.System_UIntPtr
                or SpecialType.System_DateTime;

        // An exception's text contains its inner exceptions', which can be ours.
        private static bool FormatsOurException(INamedTypeSymbol type, Compilation compilation)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (WellKnown.IsLibraryType(current, "System.Exception"))
                {
                    return SourceBasesOf(compilation).Contains(current.OriginalDefinition);
                }
            }

            return false;
        }

        private static bool IsSdkTextHandler(ITypeSymbol? type, Compilation? compilation) =>
            type is INamedTypeSymbol named
            && compilation is not null
            && WellKnown.IsSdkType(compilation, named, "System.Runtime.CompilerServices.DefaultInterpolatedStringHandler");

        private static bool TakesOnlySdkValues(System.Collections.Immutable.ImmutableArray<IArgumentOperation> arguments, Compilation? compilation) =>
            arguments.All(argument => FactContext.Unwrap(argument.Value).ConstantValue is { HasValue: true, Value: null }
                || RunsOnlySdkCode(Underlying(FactContext.AsWritten(argument.Value).Type), compilation));

        private static INamedTypeSymbol[] SourceTypesOf(Compilation compilation) =>
            SourceTypeCache.GetValue(compilation, static built =>
            {
                var found = new List<INamedTypeSymbol>();
                var pending = new Stack<INamespaceOrTypeSymbol>();
                pending.Push(built.Assembly.GlobalNamespace);
                while (pending.Count > 0)
                {
                    INamespaceOrTypeSymbol current = pending.Pop();
                    foreach (INamespaceOrTypeSymbol member in current.GetMembers().OfType<INamespaceOrTypeSymbol>())
                    {
                        pending.Push(member);
                    }

                    if (current is INamedTypeSymbol type)
                    {
                        found.Add(type);
                    }
                }

                return found.ToArray();
            });

        // Every class a type of the program derives from.
        private static HashSet<ISymbol> SourceBasesOf(Compilation compilation) =>
            SourceBaseCache.GetValue(compilation, static built =>
            {
                var bases = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
                foreach (INamedTypeSymbol source in SourceTypesOf(built))
                {
                    for (INamedTypeSymbol? type = source.BaseType; type is not null; type = type.BaseType)
                    {
                        _ = bases.Add(type.OriginalDefinition);
                    }
                }

                return bases;
            });

        // The getters of the program that a read of an SDK's property can reach, where they do more than hand out a field.
        private static IReadOnlyList<IMethodSymbol> ProgramGettersOf(IPropertyReferenceOperation read, Compilation? compilation)
        {
            IPropertySymbol property = read.Property.OriginalDefinition;
            if (compilation is null
                || property.IsStatic
                || !property.DeclarationsIn(compilation).IsEmpty
                || !(property.IsVirtual || property.IsAbstract || property.IsOverride || property.ContainingType.TypeKind == TypeKind.Interface)
                || (read.Parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Target, read))
                || !IsNonKillingProperty(property, compilation))
            {
                return NoCallee;
            }

            var cache = GetterCache.GetValue(
                compilation,
                static _ => new System.Collections.Concurrent.ConcurrentDictionary<IPropertySymbol, IMethodSymbol[]>(SymbolEqualityComparer.Default));
            return cache.GetOrAdd(property, slot => SourceTypesOf(compilation)
                .SelectMany(type => ImplementationsIn(type, slot))
                .Where(found => !found.DeclarationsIn(compilation).IsEmpty && !TrackedValue.HandsOutItsField(found, compilation))
                .Select(static found => found.GetMethod)
                .OfType<IMethodSymbol>()
                .ToArray());
        }

        private static IEnumerable<IPropertySymbol> ImplementationsIn(INamedTypeSymbol type, IPropertySymbol slot)
        {
            if (slot.ContainingType.TypeKind == TypeKind.Interface)
            {
                foreach (INamedTypeSymbol contract in type.AllInterfaces.Where(contract => SymbolEqualityComparer.Default.Equals(contract.OriginalDefinition, slot.ContainingType)))
                {
                    foreach (IPropertySymbol member in contract.GetMembers(slot.Name).OfType<IPropertySymbol>())
                    {
                        if (type.FindImplementationForInterfaceMember(member) is IPropertySymbol implementation)
                        {
                            yield return implementation;
                        }
                    }
                }

                yield break;
            }

            foreach (IPropertySymbol declared in type.GetMembers(slot.Name).OfType<IPropertySymbol>())
            {
                for (IPropertySymbol? overridden = declared.OverriddenProperty; overridden is not null; overridden = overridden.OverriddenProperty)
                {
                    if (SymbolEqualityComparer.Default.Equals(overridden.OriginalDefinition, slot))
                    {
                        yield return declared;
                        break;
                    }
                }
            }
        }

        private static IReadOnlyList<IMethodSymbol>? ElementConversionsOf(ITypeSymbol? from, ITypeSymbol? to, Compilation? compilation)
        {
            IReadOnlyList<IMethodSymbol>? callees = NoCallee;
            if (from is INamedTypeSymbol { IsTupleType: true } source
                && to is INamedTypeSymbol { IsTupleType: true } target
                && source.TupleElements.Length == target.TupleElements.Length
                && compilation is CSharpCompilation csharp)
            {
                foreach ((ITypeSymbol one, ITypeSymbol other) in source.TupleElements.Zip(target.TupleElements, static (first, second) => (first.Type, second.Type)))
                {
                    callees = Both(callees, Both(Run(csharp.ClassifyConversion(one, other).MethodSymbol, compilation), ElementConversionsOf(one, other, compilation)));
                }
            }

            return callees;
        }

        // The equality operator of the type, or of each element of the tuple.
        private static IReadOnlyList<IMethodSymbol>? EqualityOf(ITypeSymbol? type, BinaryOperatorKind kind, Compilation? compilation)
        {
            type = Underlying(type);
            if (type is INamedTypeSymbol { IsTupleType: true } tuple)
            {
                return tuple.TupleElements.Aggregate(
                    (IReadOnlyList<IMethodSymbol>?)NoCallee,
                    (callees, element) => Both(callees, EqualityOf(element.Type, kind, compilation)));
            }

            string name = kind == BinaryOperatorKind.NotEquals ? WellKnownMemberNames.InequalityOperatorName : WellKnownMemberNames.EqualityOperatorName;
            for (ITypeSymbol? current = type; current is INamedTypeSymbol { SpecialType: SpecialType.None }; current = current.BaseType)
            {
                // Which overload `==` picks isn't looked up: all of them count.
                IMethodSymbol[] declared = current.GetMembers(name).OfType<IMethodSymbol>().ToArray();
                if (declared.Length > 0)
                {
                    return declared.Aggregate(
                        (IReadOnlyList<IMethodSymbol>?)NoCallee,
                        (callees, one) => Both(callees, Run(one, compilation)));
                }
            }

            return NoCallee;
        }

        // The static constructor runs at the first use of the type: a static field, property or method, or a creation, which also
        // runs those of the base classes. None of it runs for a use inside a type with a static constructor.
        private static IReadOnlyList<IMethodSymbol>? TypeInitializersAt(IOperation operation, Compilation? compilation)
        {
            INamedTypeSymbol? used = TypeUsedBy(operation);
            if (used is null || compilation is null)
            {
                return NoCallee;
            }

            TypeDeclarationSyntax? within = operation.Syntax.FirstAncestorOrSelf<TypeDeclarationSyntax>();
            IReadOnlyList<IMethodSymbol>? callees = NoCallee;
            for (INamedTypeSymbol? type = used.OriginalDefinition;
                type is not null && !type.DeclarationsIn(compilation).IsEmpty;
                type = operation is IObjectCreationOperation ? type.BaseType?.OriginalDefinition : null)
            {
                // Without a static constructor the initializers may wait for the first static field access, in the type or out of it.
                if (!type.DeclarationsIn(compilation).Any(reference => reference.GetSyntax() == within)
                    || (operation is IFieldReferenceOperation && type.StaticConstructors.All(static made => made.IsImplicitlyDeclared)))
                {
                    callees = Both(callees, TypeInitializerOf(type, compilation));
                }
            }

            return callees;
        }

        private static INamedTypeSymbol? TypeUsedBy(IOperation operation) =>
            operation switch
            {
                IFieldReferenceOperation { Field: { IsStatic: true, IsConst: false } field } => field.ContainingType,
                IPropertyReferenceOperation { Property: { IsStatic: true } property } => property.ContainingType,
                IInvocationOperation { TargetMethod: { IsStatic: true, MethodKind: not MethodKind.LocalFunction } method } => method.ContainingType,
                IObjectCreationOperation { Constructor: { } constructor } => constructor.ContainingType,
                _ => null,
            };

        private static IMethodSymbol[]? TypeInitializerOf(INamedTypeSymbol type, Compilation compilation) =>
            InitializerCodeCache
                .GetValue(compilation, static _ => new System.Collections.Concurrent.ConcurrentDictionary<INamedTypeSymbol, IMethodSymbol[]?>(SymbolEqualityComparer.Default))
                .GetOrAdd(type, held => InitializerCodeOf(held, compilation, new HashSet<ISymbol>(SymbolEqualityComparer.Default)));

        // The static constructor and everything the static initializers run; null when that can't be named. The types they use
        // are initialized with them, each once.
        private static IMethodSymbol[]? InitializerCodeOf(INamedTypeSymbol type, Compilation compilation, HashSet<ISymbol> visited)
        {
            if (!visited.Add(type))
            {
                return System.Array.Empty<IMethodSymbol>();
            }

            var run = new List<IMethodSymbol>(type.StaticConstructors.Where(static constructor => !constructor.IsImplicitlyDeclared));
            IEnumerable<EqualsValueClauseSyntax> initializers = type.DeclarationsIn(compilation)
                .Select(static reference => reference.GetSyntax())
                .OfType<TypeDeclarationSyntax>()
                .SelectMany(static declaration => declaration.Members)
                .Where(static member => member.Modifiers.Any(SyntaxKind.StaticKeyword))
                .SelectMany(static member => member switch
                {
                    BaseFieldDeclarationSyntax field => field.Declaration.Variables.Select(static variable => variable.Initializer),
                    PropertyDeclarationSyntax property => new[] { property.Initializer },
                    _ => Enumerable.Empty<EqualsValueClauseSyntax?>(),
                })
                .OfType<EqualsValueClauseSyntax>();
            foreach (EqualsValueClauseSyntax initializer in initializers)
            {
                if (Analysis.CompilationModels.Of(compilation, initializer.SyntaxTree).GetOperation(initializer.Value) is not { } value)
                {
                    return null;
                }

                if (!AddWhatRuns(value, compilation, visited, run))
                {
                    return null;
                }
            }

            return run.ToArray();
        }

        // Adds what evaluating one initializer runs; false when that can't be named.
        private static bool AddWhatRuns(IOperation value, Compilation compilation, HashSet<ISymbol> visited, List<IMethodSymbol> run)
        {
            var pending = new Stack<IOperation>();
            pending.Push(value);
            while (pending.Count > 0)
            {
                IOperation node = pending.Pop();

                // A lambda the initializer only makes doesn't run there; one it hands on may.
                if (node is IAnonymousFunctionOperation && IsOnlyMade(node, value))
                {
                    continue;
                }

                // A field written here is in no method of the list: what runs can't be named then.
                if (WriteTargets.TargetsOf(node).Any(static target => target is IFieldReferenceOperation { Instance: not IInstanceReferenceOperation }))
                {
                    return false;
                }

                if (node is IMethodReferenceOperation { Method: { } handed } && !handed.DeclarationsIn(compilation).IsEmpty && !IsOnlyMade(node, value))
                {
                    run.Add(handed);
                }

                foreach (IOperation child in node.ChildOperations)
                {
                    pending.Push(child);
                }

                if (RunsAt(node, compilation) is not { } hidden)
                {
                    return false;
                }

                run.AddRange(hidden);
                run.AddRange(WrittenCalleesOf(node, compilation));
                if (TypeUsedBy(node) is { } used && !used.DeclarationsIn(compilation).IsEmpty)
                {
                    if (InitializerCodeOf(used.OriginalDefinition, compilation, visited) is not { } nested)
                    {
                        return false;
                    }

                    run.AddRange(nested);
                }
            }

            return true;
        }

        // True when the delegate is the initializer's value itself: kept, and handed to nothing that could run it there.
        private static bool IsOnlyMade(IOperation made, IOperation value)
        {
            IOperation held = made;
            while (!ReferenceEquals(held, value) && held.Parent is IDelegateCreationOperation or IConversionOperation)
            {
                held = held.Parent;
            }

            return ReferenceEquals(held, value);
        }

        // The methods of the program that a written call, creation or property use names.
        private static IEnumerable<IMethodSymbol> WrittenCalleesOf(IOperation operation, Compilation compilation) =>
            operation switch
            {
                IInvocationOperation { TargetMethod: { } called } when !called.DeclarationsIn(compilation).IsEmpty => new[] { called },
                IObjectCreationOperation { Constructor: { } made } when !made.ContainingType.DeclarationsIn(compilation).IsEmpty => new[] { made },
                IPropertyReferenceOperation { Property: { } property } when !property.DeclarationsIn(compilation).IsEmpty =>
                    new[] { property.GetMethod, property.SetMethod }.OfType<IMethodSymbol>(),
                _ => Enumerable.Empty<IMethodSymbol>(),
            };

        // What a deconstruction calls: its Deconstruct methods and the conversions of the parts, at every depth.
        private static IReadOnlyList<IMethodSymbol>? DeconstructionOf(IDeconstructionAssignmentOperation deconstruction, Compilation? compilation)
        {
            if (compilation is CSharpCompilation
                && deconstruction.Syntax is AssignmentExpressionSyntax syntax
                && compilation.ContainsSyntaxTree(syntax.SyntaxTree))
            {
                return CalledBy(Analysis.CompilationModels.Of(compilation, syntax.SyntaxTree).GetDeconstructionInfo(syntax), compilation);
            }

            ITypeSymbol? type = FactContext.Unwrap(deconstruction.Value).Type;
            return type is { IsTupleType: false } && !IsOfTheSdk(type, compilation) ? null : NoCallee;
        }

        private static IReadOnlyList<IMethodSymbol>? CalledBy(DeconstructionInfo info, Compilation compilation) =>
            info.Nested.Aggregate(
                Both(Run(info.Method, compilation), Run(info.Conversion?.MethodSymbol, compilation)),
                (callees, nested) => Both(callees, CalledBy(nested, compilation)));

        private static bool IsSdkTextHandlerCreation(IObjectCreationOperation creation, Compilation? compilation) =>
            IsSdkTextHandler(creation.Type, compilation) && TakesOnlySdkValues(creation.Arguments, compilation);

        // The graph lowers `foreach` into calls and a `Current` on an enumerator. Over an array or a string the enumerator is the
        // runtime's own.
        private static bool IsLoweredForEachOfArray(IOperation operation, Compilation? compilation) =>
            operation is IInvocationOperation or IPropertyReferenceOperation
            && operation.IsImplicit
            && (operation.Syntax as ForEachStatementSyntax ?? operation.Syntax.Parent as ForEachStatementSyntax) is { } loop
            && (operation.Syntax == loop || operation.Syntax == loop.Expression || operation.Syntax == loop.Type)
            && compilation is not null
            && Analysis.CompilationModels.Of(compilation, loop.SyntaxTree).GetTypeInfo(loop.Expression).Type is IArrayTypeSymbol or { SpecialType: SpecialType.System_String };

        /// <summary>
        /// <c>string.Create(null, $"...")</c>: it hands out what the handler holds, and each value was judged where it was appended. A
        /// format provider is code that may be the program's.
        /// </summary>
        // UGG override: UGG7001
        // Why: the 2 is the .NET signature recognised here, string.Create of a format provider and a handler.
        private static bool IsTextOfSdkHandler(IInvocationOperation invocation, Compilation? compilation) =>
            invocation.TargetMethod is { IsStatic: true, ContainingType.SpecialType: SpecialType.System_String, Parameters: [_, var handler] }
            && IsSdkTextHandler(handler.Type, compilation)
            && invocation.Arguments.Any(static argument => argument.Parameter?.Ordinal == 0
                && FactContext.Unwrap(argument.Value).ConstantValue is { HasValue: true, Value: null });

        private static bool IsKillingInvocation(IInvocationOperation invocation, Compilation? compilation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            if (IsOperationTable(method)
                || IsTextOfSdkHandler(invocation, compilation)
                || (IsSdkTextHandler(method.ContainingType, compilation) && TakesOnlySdkValues(invocation.Arguments, compilation)))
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
            // Without a compilation nothing is known to be declared here: only a library's property is known not to kill.
            if (compilation is null)
            {
                return IsLibraryProperty(property, compilation: null);
            }

            var cache = NonKillingPropertyCache.GetValue(
                compilation,
                static _ => new System.Collections.Concurrent.ConcurrentDictionary<IPropertySymbol, bool>(SymbolEqualityComparer.Default));
            IPropertySymbol original = property.OriginalDefinition;
            return cache.TryGetValue(original, out bool nonKilling)
                ? nonKilling
                : cache.GetOrAdd(original, target => IsLibraryProperty(target, compilation) || IsPlainAutoProperty(target, compilation));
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
            if (owner is null || !WellKnown.IsFromABinary(owner))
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
        public static bool IsPlainAutoProperty(IPropertySymbol property, Compilation compilation) =>
            !property.IsVirtual
            && !property.IsAbstract
            && !property.IsOverride
            && property.ExplicitInterfaceImplementations.IsEmpty
            && TrackedValue.HandsOutItsField(property, compilation)
            && TrackedValue.StoresInItsField(property, compilation);

        /// <summary>True for a stateless property of an SDK-shipped library type other than the few that read changing state, such as Lazy.Value, Task.Result or IEnumerator.Current.</summary>
        public static bool IsLibraryProperty(IPropertySymbol property, Compilation? compilation) =>
            !WellKnown.IsWrittenInSource(property)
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
