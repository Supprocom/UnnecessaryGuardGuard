using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.CrossMethod;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// How long the array or list is that a call of a static method of the compilation returns, read from the method's body with its
    /// parameters at what the call passes. Two bodies give a length: one whose every return is an array (an array keeps its length),
    /// and one whose every return is a list it made empty, never handed out, and only adds to in blocks no run with these arguments
    /// reaches. The calls inside the body are read the same way; a cycle of calls gives nothing.
    /// </summary>
    internal sealed class CallResults
    {
        private readonly CompilationFacts _compilation;
        private readonly HashSet<IMethodSymbol> _reading = new(SymbolEqualityComparer.Default);
        private readonly Dictionary<IMethodSymbol, List<(ImmutableArray<ValueFact> Arguments, Interval? Length)>> _read = new(SymbolEqualityComparer.Default);

        public CallResults(CompilationFacts compilation) => _compilation = compilation;

        /// <summary>The length of what the call returns in the state, never null then; null when the body gives no length.</summary>
        public Interval? LengthOf(FactEvaluator caller, FactState state, IInvocationOperation invocation)
        {
            IMethodSymbol method = invocation.TargetMethod.OriginalDefinition;
            if (!IsReadable(method) || _compilation.BodyRootOf(method) is not { } body)
            {
                return null;
            }

            ImmutableArray<ValueFact> arguments = Passed(caller, state, invocation, method);
            if (!_read.TryGetValue(method, out List<(ImmutableArray<ValueFact> Arguments, Interval? Length)>? known))
            {
                known = new();
                _read.Add(method, known);
            }

            foreach ((ImmutableArray<ValueFact> held, Interval? length) in known)
            {
                if (held.Zip(arguments, static (first, second) => first.SameAs(second)).All(static same => same))
                {
                    return length;
                }
            }

            if (!_reading.Add(method))
            {
                return null;
            }

            Interval? read = Read(method, body, arguments);
            _reading.Remove(method);
            known.Add((arguments, read));
            return read;
        }

        private static bool IsReadable(IMethodSymbol method) =>
            method is { IsStatic: true, MethodKind: MethodKind.Ordinary, IsAsync: false, IsExtern: false, RefKind: RefKind.None }
            && (method.ReturnType is IArrayTypeSymbol { IsSZArray: true } || IsList(method.ReturnType))
            && method.Parameters.All(static parameter => parameter.RefKind == RefKind.None);

        private static bool IsList(ITypeSymbol? type) => WellKnown.IsLibraryType(type, "System.Collections.Generic.List`1");

        private ImmutableArray<ValueFact> Passed(FactEvaluator caller, FactState state, IInvocationOperation invocation, IMethodSymbol method)
        {
            ValueFact[] passed = method.Parameters.Select(static parameter => FactTypes.TopOf(parameter.Type)).ToArray();
            foreach (IArgumentOperation argument in invocation.Arguments)
            {
                if (argument.Parameter is { } parameter && parameter.Ordinal < passed.Length)
                {
                    ValueFact fact = caller.Evaluate(state, argument.Value);
                    IParameterSymbol own = method.Parameters[parameter.Ordinal];
                    passed[parameter.Ordinal] = own.Type is IArrayTypeSymbol || own.Type.SpecialType == SpecialType.System_String
                        || KeepsLength(method, own, new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default))
                            ? fact
                            : fact.WithLength(Interval.Top);
                }
            }

            return ImmutableArray.Create(passed);
        }

        // A collection the method is handed keeps the length it came with when every use of it in the body only reads it, or passes it
        // to a static method of the compilation that does the same.
        private bool KeepsLength(IMethodSymbol method, IParameterSymbol parameter, HashSet<IParameterSymbol> visited)
        {
            if (!visited.Add(parameter))
            {
                return true;
            }

            return _compilation.BodyRootOf(method) is { } body
                && body.DescendantsAndSelf().OfType<IParameterReferenceOperation>()
                    .Where(use => SymbolEqualityComparer.Default.Equals(use.Parameter, parameter))
                    .All(use => OnlyReads(use, visited));
        }

        private bool OnlyReads(IOperation use, HashSet<IParameterSymbol> visited)
        {
            while (use.Parent is IConversionOperation { IsImplicit: true } conversion)
            {
                use = conversion;
            }

            return use.Parent switch
            {
                IPropertyReferenceOperation property when ReferenceEquals(property.Instance, use) =>
                    WellKnown.IsMeasure(property.Property, use.Type, WellKnown.CompilationOf(property))
                    || (property.Property.IsIndexer && WellKnown.IsDeclaredInMetadata(property.Property.ContainingType, _compilation.Compilation) && !WriteTargets.IsTarget(property)),
                IArgumentOperation { Parameter: { RefKind: RefKind.None, ContainingSymbol: IMethodSymbol { IsStatic: true } callee } next } =>
                    KeepsLength(callee.OriginalDefinition, next.OriginalDefinition, visited),
                _ => false,
            };
        }

        private Interval? Read(IMethodSymbol method, IOperation body, ImmutableArray<ValueFact> arguments)
        {
            CompilationFacts.BodyReturnInfo returns = CompilationFacts.GetReturnInfo(body);
            if (!returns.IsEligibleForPlainReturn || returns.Returns.Count == 0)
            {
                return null;
            }

            using var scope = _compilation.EnterLimitsOf(body);
            var open = new CompilationFacts.OpenParameterFacts(_compilation, method, arguments);
            MethodFacts? solved = MethodFacts.Create(method, body, isPackable: false, open, stepLimit: null, _compilation.RemovedConditionsIn(body));
            if (solved?.SolvedReading(this) is not { Converged: true } facts)
            {
                return null;
            }

            if (!IsList(method.ReturnType))
            {
                return ArrayLength(facts, returns.ValueOperations);
            }

            return NothingAdded(facts, body, returns.ValueOperations) ? Interval.Point(0) : null;
        }

        private static Interval? ArrayLength(MethodFacts facts, List<IOperation> returned)
        {
            ValueFact? joined = null;
            foreach (IOperation value in returned)
            {
                if (facts.FactsBefore(value) is not { } state)
                {
                    return null;
                }

                if (!state.IsBottom)
                {
                    ValueFact fact = facts.Evaluate(state, value);
                    joined = joined is null ? fact : joined.Join(fact);
                }
            }

            return joined is { Nullness: NullState.NotNull } ? joined.Length : null;
        }

        // Every return hands back one local, made as an empty list, and the body only measures it, returns it, or adds to it where
        // no run goes.
        private static bool NothingAdded(MethodFacts facts, IOperation body, List<IOperation> returned)
        {
            if (returned is not [ILocalReferenceOperation { Local: var list }, ..]
                || !returned.All(value => IsReferenceTo(value, list))
                || !body.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>()
                    .Any(declared => SymbolEqualityComparer.Default.Equals(declared.Symbol, list) && IsEmptyList(declared.Initializer?.Value)))
            {
                return false;
            }

            return body.DescendantsAndSelf().Where(use => IsReferenceTo(use, list)).All(use => !IsInNestedFunction(use, body) && LeavesEmpty(facts, use));
        }

        private static bool IsReferenceTo(IOperation operation, ILocalSymbol local) =>
            operation is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, local);

        private static bool IsEmptyList(IOperation? value) =>
            value is IObjectCreationOperation creation
            && IsList(creation.Type)
            && (creation.Initializer is null || creation.Initializer.Initializers.IsEmpty)
            && creation.Arguments.All(static argument => argument.Parameter?.Type.SpecialType == SpecialType.System_Int32);

        private static bool IsInNestedFunction(IOperation operation, IOperation body)
        {
            for (IOperation? parent = operation.Parent; parent is not null && !ReferenceEquals(parent, body); parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool LeavesEmpty(MethodFacts facts, IOperation use) =>
            use.Parent switch
            {
                IReturnOperation => true,
                IPropertyReferenceOperation property => ReferenceEquals(property.Instance, use)
                    && WellKnown.IsMeasure(property.Property, use.Type, facts.Context.Compilation),
                IInvocationOperation add => ReferenceEquals(add.Instance, use)
                    && FrameworkApi.Is(add.TargetMethod, "System.Collections.Generic.List<T>.Add(T)")
                    && facts.FactsBefore(add) is { IsBottom: true },
                _ => false,
            };
    }
}
