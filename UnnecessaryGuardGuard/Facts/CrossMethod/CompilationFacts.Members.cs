using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        // Fact 6. A readonly field: what every constructor of its class leaves in it.
        private ValueFact FieldFact(Request request, IFieldSymbol field)
        {
            if (field.AssociatedSymbol is IPropertySymbol property)
            {
                return PropertyFact(request, property);
            }

            if (field.IsConst)
            {
                return ValueFact.Top;
            }

            return field.IsReadOnly ? JoinOverConstructors(request, field) : NeverSetFact(field, field);
        }

        // A get-only or init-only auto-property is its backing field. An init-only one can also be set by object
        // initializers and <c>with</c>, which are not constructors: with any such write, or in a packable project where
        // callers outside may write it, nothing is known.
        private ValueFact PropertyFact(Request request, IPropertySymbol property)
        {
            var backing = TrackedValue.BackingFieldOf(property);
            if (backing is null)
            {
                return property is { IsIndexer: false, IsAbstract: false, IsVirtual: false, IsOverride: false, SetMethod: { IsInitOnly: false } }
                    && property.ContainingType.GetMembers().OfType<IFieldSymbol>()
                        .FirstOrDefault(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property)) is { } settable
                    && IsAutoProperty(property)
                    && !InterfaceImplementations.Includes(_compilation, property.SetMethod)
                        ? NeverSetFact(property, settable)
                        : ValueFact.Top;
            }

            if (!property.Parameters.IsEmpty || property.IsIndexer || !IsWrittenOnlyByConstructors(property))
            {
                return ValueFact.Top;
            }

            return JoinOverConstructors(request, backing);
        }

        // An accessor with a body computes what it returns, `field` or not: only a property with none is its storage.
        private static bool IsAutoProperty(IPropertySymbol property) =>
            property is { IsPartialDefinition: false, PartialDefinitionPart: null }
            && property.DeclaringSyntaxReferences.All(static reference =>
                reference.GetSyntax() is PropertyDeclarationSyntax { ExpressionBody: null, AccessorList: { } list }
                && list.Accessors.All(static accessor => accessor.Body is null && accessor.ExpressionBody is null));

        // A field or auto-property of a class the compilation closes, that no code sets and no reflection or serialization route reaches,
        // holds what its declaration gives it. Structs are left out: memory read as a struct fills their fields with anything.
        private ValueFact NeverSetFact(ISymbol member, IFieldSymbol storage)
        {
            INamedTypeSymbol type = member.ContainingType;
            if (type.TypeKind != TypeKind.Class
                || IsOpenToOutside(member)
                || !member.GetAttributes().IsEmpty
                || !type.GetAttributes().IsEmpty
                || !storage.GetAttributes().IsEmpty
                || IsAttributeType(type)
                || storage.IsFixedSizeBuffer
                || !member.DeclaringSyntaxReferences.Any(static r => r.GetSyntax() is VariableDeclaratorSyntax or PropertyDeclarationSyntax)
                // A method of a mutable struct held in a field changes it without setting the field.
                || member is IFieldSymbol { Type: { IsValueType: true, IsReadOnly: false, SpecialType: SpecialType.None, TypeKind: not TypeKind.Enum } }
                || Index.IsSet(member)
                // An object of a derived type holds the member too: what fills the derived type, or is handed it, can fill it. What is
                // handed a base type or an interface of the type may be handed an object of it.
                || Routes.Uninvited.Keys.Any(uninvited => IsOrDerivesFrom(uninvited, type))
                || Index.HandedToLibraries.Any(handed => IsOrDerivesFrom(handed, type)
                    || IsOrDerivesFrom(type, handed)
                    || type.AllInterfaces.Any(contract => SymbolEqualityComparer.Default.Equals(contract.OriginalDefinition, handed)))
                || Routes.EdgesOf(member).Count != 0
                || Routes.EdgesOf(storage).Count != 0
                || HasUnresolvedRouteTo(member)
                || HasUnresolvedRouteTo(storage))
            {
                return ValueFact.Top;
            }

            ValueFact initial = InitialValue(storage);

            // A static initializer that runs earlier reads the default, not what this member's own initializer gives it later.
            return storage.IsStatic ? initial.Join(DefaultValue(storage.Type, FactTypes.TopOf(storage.Type))) : initial;
        }

        private static bool IsOrDerivesFrom(INamedTypeSymbol candidate, INamedTypeSymbol type)
        {
            for (INamedTypeSymbol? current = candidate; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, type.OriginalDefinition))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsAttributeType(INamedTypeSymbol type)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (WellKnown.IsLibraryType(current, "System.Attribute"))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsWrittenOnlyByConstructors(IPropertySymbol property)
        {
            if (property.SetMethod is null)
            {
                return true;
            }

            return !IsOpenToOutside(property.SetMethod) && !Index.HasForeignInitWrite(property);
        }

        private ValueFact JoinOverConstructors(Request request, IFieldSymbol field)
        {
            var type = field.ContainingType;
            if (type is not { TypeKind: TypeKind.Class, IsRecord: false } || !type.DeclaringSyntaxReferences.Any(r => _compilation.ContainsSyntaxTree(r.SyntaxTree)))
            {
                return ValueFact.Top;
            }

            var constructors = field.IsStatic ? type.StaticConstructors : type.InstanceConstructors;
            if (constructors.IsEmpty)
            {
                return InitialValue(field);
            }

            ValueFact? joined = null;
            var key = TrackedValue.ForField(field);
            foreach (var constructor in constructors)
            {
                var exit = ExitOf(request, constructor);
                if (exit.IsUnknown)
                {
                    return ValueFact.Top;
                }

                var fact = exit.Of(field, key, InitialValue);
                if (fact is not null)
                {
                    joined = joined is null ? fact : joined.Join(fact);
                    if (!_hasContractAttributes && IsSaturatedFactForType(joined, field.Type))
                    {
                        return joined;
                    }
                }
            }

            return joined ?? ValueFact.Top;
        }

        // What a constructor leaves in each field. Computed once per constructor, with the fields starting at their
        // initial value, or at what the constructor it chains to leaves.
        private ConstructorExit ExitOf(Request request, IMethodSymbol constructor) => ExitIn(request, constructor);

        private ConstructorExit ComputeExit(Request request, IMethodSymbol constructor)
        {
            if (constructor.DeclaringSyntaxReferences.IsEmpty)
            {
                return constructor.IsImplicitlyDeclared ? ConstructorExit.Initial : ConstructorExit.Unknown;
            }

            var body = _bodies.BodyOf(constructor);
            if (body is null || body.Declaration is not ConstructorDeclarationSyntax declaration)
            {
                return ConstructorExit.Unknown;
            }

            ConstructorExit chained = ConstructorExit.Initial;
            if (declaration.Initializer is { } initializer && initializer.ThisOrBaseKeyword.IsKind(SyntaxKind.ThisKeyword))
            {
                if (body.Model.GetSymbolInfo(initializer).Symbol is not IMethodSymbol target)
                {
                    return ConstructorExit.Unknown;
                }

                chained = ExitOf(request, target.OriginalDefinition);
                if (chained.IsUnknown)
                {
                    return ConstructorExit.Unknown;
                }
            }

            var seeds = new SeededFacts(this, constructor.ContainingType, constructor.IsStatic, field => chained.Of(field, TrackedValue.ForField(field), InitialValue));
            var facts = Charged(request, MethodFacts.Create(constructor, body.Root, _isPackable, seeds, stepLimit: null, RemovedConditionsIn(body.Root)));
            if (facts is null || !facts.TryGetExitState(out var state))
            {
                return ConstructorExit.Unknown;
            }

            return ConstructorExit.FromState(state);
        }

        // The value of a field before any constructor body runs: its initializer's constant, or the default of its type.
        private ValueFact InitialValue(IFieldSymbol field)
        {
            var declared = FactTypes.TopOf(field.Type);
            foreach (var reference in field.AssociatedSymbol?.DeclaringSyntaxReferences ?? field.DeclaringSyntaxReferences)
            {
                var syntax = reference.GetSyntax();
                var initializer = syntax switch
                {
                    VariableDeclaratorSyntax declarator => declarator.Initializer,
                    PropertyDeclarationSyntax property => property.Initializer,
                    _ => null,
                };
                if (initializer is null)
                {
                    continue;
                }

                var operation = _bodies.ModelOf(syntax.SyntaxTree).GetOperation(initializer.Value);
                if (operation is { ConstantValue.HasValue: true })
                {
                    return FactEvaluator.FromConstant(operation.Type, operation.ConstantValue.Value).Meet(declared);
                }

                if (field.Type is IArrayTypeSymbol { Rank: var rank }
                    && rank == sizeof(byte)
                    && TryFixedLengthArrayInitializer(operation) is { } fixedLength)
                {
                    return declared.WithNullness(NullState.NotNull).WithLength(Interval.Point(fixedLength)).Meet(declared);
                }

                return field.IsStatic && field.IsReadOnly && !field.Type.IsReferenceType && TryEvaluateStaticInitializerCall(operation) is { } callFact
                    ? callFact.Meet(declared)
                    : declared;
            }

            return DefaultValue(field.Type, declared);
        }

        private static int? TryFixedLengthArrayInitializer(IOperation? operation)
        {
            IOperation? core = Guards.ValidityTests.StripConversions(operation);
            if (core is IArrayCreationOperation { DimensionSizes: var dims }
                && dims.Length == sizeof(byte)
                && dims[0].ConstantValue is { HasValue: true } dimConstant
                && Analysis.ConstantReads.IntegerOfConstant(dimConstant.Value) is >= 0 and <= int.MaxValue and var dimLength)
            {
                return (int)dimLength;
            }

            if (core is ICollectionExpressionOperation collection && collection.Elements.All(static element => element is not ISpreadOperation))
            {
                return collection.Elements.Length;
            }

            return null;
        }

        private ValueFact? TryEvaluateStaticInitializerCall(IOperation? operation)
        {
            if (operation is null
                || FactContext.Unwrap(operation) is not IInvocationOperation { Instance: null } initCall
                || initCall.Arguments.Length != initCall.TargetMethod.Parameters.Length)
            {
                return null;
            }

            var args = new ValueFact[initCall.TargetMethod.Parameters.Length];
            foreach (IArgumentOperation arg in initCall.Arguments)
            {
                if (arg.Parameter is not { RefKind: RefKind.None } param
                    || param.Ordinal >= args.Length
                    || !arg.Value.ConstantValue.HasValue)
                {
                    return null;
                }

                args[param.Ordinal] = FactEvaluator.FromConstant(arg.Value.Type, arg.Value.ConstantValue.Value);
            }

            return EvaluateCallWithArguments(initCall.TargetMethod, System.Collections.Immutable.ImmutableArray.Create(args), NoSymbolFacts.Instance);
        }

        private static ValueFact DefaultValue(ITypeSymbol type, ValueFact declared)
        {
            if (type.IsReferenceType)
            {
                return declared.WithNullness(NullState.Null);
            }

            if (FactTypes.IsNullableValue(type))
            {
                return declared.WithNullness(NullState.Null);
            }

            return FactTypes.FamilyOf(type) switch
            {
                FactFamily.Integer => declared.WithRange(Interval.Point(0)).WithSet(SmallSet.Of(0)),
                FactFamily.Float => declared.WithFloats(FloatClass.Zero),
                FactFamily.Other => declared,
                _ => throw new System.Diagnostics.UnreachableException("A FactFamily member has no branch here."),
            };
        }

        /// <summary>What one constructor leaves in the fields: the state at its normal exits.</summary>
        private sealed class ConstructorExit
        {
            private readonly FactState? _state;

            private ConstructorExit(FactState? state, bool isUnknown, bool isInitial)
            {
                _state = state;
                IsUnknown = isUnknown;
                IsInitial = isInitial;
            }

            /// <summary>The constructor could not be analysed.</summary>
            public static ConstructorExit Unknown { get; } = new(null, isUnknown: true, isInitial: false);

            /// <summary>An implicit constructor: the fields keep their initial value.</summary>
            public static ConstructorExit Initial { get; } = new(null, isUnknown: false, isInitial: true);

            public bool IsUnknown { get; }

            public bool IsInitial { get; }

            public static ConstructorExit FromState(FactState? state) => new(state, isUnknown: false, isInitial: false);

            /// <summary>The fact of a field at the exit; null when the constructor never returns normally.</summary>
            public ValueFact? Of(IFieldSymbol field, TrackedValue key, System.Func<IFieldSymbol, ValueFact> initial)
            {
                if (IsInitial)
                {
                    return initial(field);
                }

                return _state?.Get(key);
            }
        }

        /// <summary>The outside facts of a method body read for what it returns: nothing is known about its own parameters, everything else comes from the compilation.</summary>
        internal sealed class OpenParameterFacts : ISymbolFacts
        {
            private readonly ISymbolFacts _inner;
            private readonly IMethodSymbol _method;
            private readonly System.Collections.Immutable.ImmutableArray<ValueFact> _arguments;
            private readonly PureCallReceipt.Builder? _receipt;

            public OpenParameterFacts(
                ISymbolFacts inner,
                IMethodSymbol method,
                System.Collections.Immutable.ImmutableArray<ValueFact> arguments = default,
                PureCallReceipt.Builder? receipt = null)
            {
                _inner = inner;
                _method = method;
                _arguments = arguments;
                _receipt = receipt;
            }

            public System.Action<ClassOne.ProofReason>? ProofObserver => _inner.ProofObserver;

            public CompilationFacts? UnderlyingCompilationFacts => _inner.UnderlyingCompilationFacts;

            public bool SeedsFields => false;

            public ISymbolFacts InnerFacts => _inner;

            public bool TouchedBacking { get; private set; }

            public bool IsOwnParameterSymbol(IParameterSymbol parameter) => IsOwnParameter(parameter);

            public bool TryPeekOwnParameter(ISymbol symbol, out ValueFact fact)
            {
                if (IsOwnParameter(symbol))
                {
                    fact = ArgumentFact(symbol);
                    return true;
                }

                fact = ValueFact.Top;
                return false;
            }

            public ValueFact FactOf(ISymbol symbol)
            {
                if (IsOwnParameter(symbol))
                {
                    return ArgumentFact(symbol);
                }

                if (_inner.UnderlyingCompilationFacts?.IsProvablyTopSymbolFact(symbol) != true)
                {
                    TouchedBacking = true;
                }

                ValueFact fact = _inner.FactOf(symbol);
                _receipt?.RecordFact(symbol, fact, _inner.CutsOfFact(symbol));
                return fact;
            }

            public UnnecessaryGuardGuard.Analysis.DialCuts CutsOfFact(ISymbol symbol) =>
                IsOwnParameter(symbol) ? UnnecessaryGuardGuard.Analysis.DialCuts.None : _inner.CutsOfFact(symbol);

            public bool IsPure(IMethodSymbol method)
            {
                TouchedBacking = true;
                bool pure = _inner.IsPure(method);
                _receipt?.RecordPure(method, pure, _inner.CutsOfPure(method));
                return pure;
            }

            public UnnecessaryGuardGuard.Analysis.DialCuts CutsOfPure(IMethodSymbol method) => _inner.CutsOfPure(method);

            public ValueFact ElementFactOf(ISymbol symbol)
            {
                if (IsOwnParameter(symbol))
                {
                    return ValueFact.Top;
                }

                TouchedBacking = true;
                if (_receipt is not null)
                {
                    _receipt.Uncacheable = true;
                }

                return _inner.ElementFactOf(symbol);
            }

            public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member)
            {
                if (IsOwnParameter(parameter))
                {
                    return ValueFact.Top;
                }

                TouchedBacking = true;
                ValueFact fact = _inner.MemberFactOf(parameter, member);
                _receipt?.RecordMemberFact(parameter, member, fact);
                return fact;
            }

            public ValueFact? ReturnFactOfCall(IMethodSymbol method, System.Collections.Immutable.ImmutableArray<ValueFact> arguments)
            {
                TouchedBacking = true;
                if (_receipt is not null)
                {
                    _receipt.Uncacheable = true;
                }

                return _inner.ReturnFactOfCall(method, arguments);
            }

            public bool IsShared(IFieldSymbol field)
            {
                TouchedBacking = true;
                bool shared = _inner.IsShared(field);
                _receipt?.RecordShared(field, shared);
                return shared;
            }

            public bool PropagatesNonFinite(IParameterSymbol parameter) => _inner.PropagatesNonFinite(parameter);

            public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => _inner.ThrowHelperOf(method);

            public IOperation? ForwardedReturnOf(IMethodSymbol method) => _inner.ForwardedReturnOf(method);

            // What the call passes for the parameter, when the body is read for one call; nothing is known otherwise.
            private ValueFact ArgumentFact(ISymbol symbol) =>
                !_arguments.IsDefault && symbol.OriginalDefinition is IParameterSymbol parameter && parameter.Ordinal < _arguments.Length
                    ? _arguments[parameter.Ordinal]
                    : ValueFact.Top;

            private bool IsOwnParameter(ISymbol symbol) =>
                symbol.OriginalDefinition is IParameterSymbol { ContainingSymbol: IMethodSymbol owner }
                && SymbolEqualityComparer.Default.Equals(owner.OriginalDefinition, _method.OriginalDefinition);
        }

        /// <summary>
        /// The outside facts of a constructor body: its own readonly fields start at the seed (their initial value, or what
        /// the chained constructor left), everything else comes from the compilation.
        /// </summary>
        private sealed class SeededFacts : ISymbolFacts
        {
            private readonly CompilationFacts _inner;
            private readonly INamedTypeSymbol _type;
            private readonly bool _isStatic;
            private readonly System.Func<IFieldSymbol, ValueFact?> _seed;

            public System.Action<ClassOne.ProofReason>? ProofObserver => _inner.ProofObserver;

            public CompilationFacts? UnderlyingCompilationFacts => _inner;

            public bool SeedsFields => true;

            public bool TryPeekSeeded(ISymbol symbol, out ValueFact fact)
            {
                if (symbol is IFieldSymbol field
                    && field.IsStatic == _isStatic
                    && SymbolEqualityComparer.Default.Equals(field.ContainingType, _type)
                    && IsWriteOnce(field))
                {
                    fact = _seed(field) ?? ValueFact.Top;
                    return true;
                }

                fact = ValueFact.Top;
                return false;
            }

            public SeededFacts(CompilationFacts inner, INamedTypeSymbol type, bool isStatic, System.Func<IFieldSymbol, ValueFact?> seed)
            {
                _inner = inner;
                _type = type;
                _isStatic = isStatic;
                _seed = seed;
            }

            public ValueFact FactOf(ISymbol symbol)
            {
                if (symbol is IFieldSymbol field
                    && field.IsStatic == _isStatic
                    && SymbolEqualityComparer.Default.Equals(field.ContainingType, _type)
                    && IsWriteOnce(field))
                {
                    return _seed(field) ?? ValueFact.Top;
                }

                return _inner.FactOf(symbol);
            }

            public UnnecessaryGuardGuard.Analysis.DialCuts CutsOfFact(ISymbol symbol)
            {
                if (symbol is IFieldSymbol field
                    && field.IsStatic == _isStatic
                    && SymbolEqualityComparer.Default.Equals(field.ContainingType, _type)
                    && IsWriteOnce(field))
                {
                    return UnnecessaryGuardGuard.Analysis.DialCuts.None;
                }

                return _inner.CutsOfFact(symbol);
            }

            public bool IsPure(IMethodSymbol method) => _inner.IsPure(method);

            public UnnecessaryGuardGuard.Analysis.DialCuts CutsOfPure(IMethodSymbol method) => _inner.CutsOfPure(method);

            public ValueFact ElementFactOf(ISymbol symbol) => _inner.ElementFactOf(symbol);

            public ValueFact MemberFactOf(IParameterSymbol parameter, IPropertySymbol member) => _inner.MemberFactOf(parameter, member);

            public ValueFact? ReturnFactOfCall(IMethodSymbol method, System.Collections.Immutable.ImmutableArray<ValueFact> arguments) => _inner.ReturnFactOfCall(method, arguments);

            public bool IsShared(IFieldSymbol field) => _inner.IsShared(field);

            public bool PropagatesNonFinite(IParameterSymbol parameter) => _inner.PropagatesNonFinite(parameter);

            public ThrowHelperSummary? ThrowHelperOf(IMethodSymbol method) => _inner.ThrowHelperOf(method);

            public IOperation? ForwardedReturnOf(IMethodSymbol method) => _inner.ForwardedReturnOf(method);

            private static bool IsWriteOnce(IFieldSymbol field) =>
                (field.IsReadOnly && !field.IsConst) || field.AssociatedSymbol is IPropertySymbol { SetMethod: null or { IsInitOnly: true } };
        }
    }
}
