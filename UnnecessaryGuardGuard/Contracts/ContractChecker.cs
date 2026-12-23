using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Contracts
{
    /// <summary>
    /// Checks one operation block against the contract attributes it meets: arguments (UGG6001), returns and writes (UGG6002).
    /// A value is proven by the facts the engine has at the place; an array or span is proven element by element (spec 18).
    /// </summary>
    internal sealed class ContractChecker
    {
        private readonly UggCompilationState _state;
        private readonly ISymbol _owner;
        private readonly IOperation _block;
        private readonly Action<Diagnostic> _report;
        private readonly Dictionary<IOperation, MethodFacts?> _nested = new();
        private readonly IOperation _root;
        private bool _rootResolved;
        private MethodFacts? _facts;

        public ContractChecker(UggCompilationState state, ISymbol owner, IOperation block, Action<Diagnostic> report)
        {
            _state = state;
            _owner = owner;
            _block = block;
            _report = report;
            _root = block;
            while (_root.Parent is { } parent)
            {
                _root = parent;
            }
        }

        // The block of an expression-bodied property belongs to the property, and it is the getter's.
        public void Run() => Visit(_block, _owner as IMethodSymbol ?? (_owner as IPropertySymbol)?.GetMethod, _root);

        private MethodFacts? ResolveFacts(IMethodSymbol? function, IOperation functionRoot)
        {
            if (function is null)
            {
                return null;
            }

            if (ReferenceEquals(functionRoot, _root))
            {
                if (!_rootResolved)
                {
                    _facts = _state.GetOrCreateCurrentStrictMethodFacts(function, _root);
                    _rootResolved = true;
                }

                return _facts;
            }

            if (!_nested.TryGetValue(functionRoot, out MethodFacts? nested))
            {
                nested = _state.GetOrCreateCurrentStrictMethodFacts(function, functionRoot);
                _nested[functionRoot] = nested;
            }

            return nested;
        }

        private void Visit(IOperation operation, IMethodSymbol? function, IOperation functionRoot)
        {
            switch (operation)
            {
                case IAnonymousFunctionOperation lambda:
                    VisitNested(lambda, lambda.Symbol);
                    return;
                case ILocalFunctionOperation local:
                    VisitNested(local, local.Symbol);
                    return;
                case IInvocationOperation invocation:
                    CheckArguments(invocation.Arguments, invocation.TargetMethod, function, functionRoot);
                    break;
                case IObjectCreationOperation creation:
                    CheckArguments(creation.Arguments, creation.Constructor, function, functionRoot);
                    break;
                // A collection built by a constructor is filled through Add, a call the tree does not show.
                case ICollectionExpressionOperation { ConstructMethod.MethodKind: MethodKind.Constructor } collection:
                    CheckElements(collection, function, functionRoot);
                    break;
                case IReturnOperation { Kind: OperationKind.Return } returned when function is not null && SymbolEqualityComparer.Default.Equals(function, _owner is IPropertySymbol owned ? owned.GetMethod : _owner):
                    CheckReturn(returned, function, functionRoot);
                    break;
                case ISimpleAssignmentOperation assignment when !assignment.IsRef:
                    CheckWrite(assignment.Target, assignment.Value, assignment, function, functionRoot);
                    break;
                case ICompoundAssignmentOperation compound:
                    CheckWrite(compound.Target, null, compound, function, functionRoot);
                    break;
                case IIncrementOrDecrementOperation increment:
                    CheckWrite(increment.Target, null, increment, function, functionRoot);
                    break;
                case ICoalesceAssignmentOperation coalesce:
                    CheckWrite(coalesce.Target, coalesce.Value, coalesce, function, functionRoot);
                    break;
                case IDeconstructionAssignmentOperation deconstruction:
                    CheckDeconstruction(deconstruction, function, functionRoot);
                    break;
                case IFieldInitializerOperation fieldInitializer:
                    foreach (var field in fieldInitializer.InitializedFields)
                    {
                        CheckMember(field.AssociatedSymbol ?? field, field.Type, fieldInitializer.Value, fieldInitializer.Value, function, functionRoot);
                    }

                    break;
                case IPropertyInitializerOperation propertyInitializer:
                    foreach (var property in propertyInitializer.InitializedProperties)
                    {
                        CheckMember(property, property.Type, propertyInitializer.Value, propertyInitializer.Value, function, functionRoot);
                    }

                    break;
                default:
                    break;
            }

            foreach (var child in operation.ChildOperations)
            {
                Visit(child, function, functionRoot);
            }
        }

        private void VisitNested(IOperation function, IMethodSymbol symbol)
        {
            foreach (var child in function.ChildOperations)
            {
                Visit(child, symbol, function);
            }
        }

        private void CheckArguments(ImmutableArray<IArgumentOperation> arguments, IMethodSymbol? callee, IMethodSymbol? function, IOperation functionRoot)
        {
            foreach (var argument in arguments)
            {
                if (argument.Parameter is not { RefKind: RefKind.None or RefKind.In } parameter)
                {
                    continue;
                }

                var original = parameter.OriginalDefinition;
                if (Contract.Of(original) is not { HasClaim: true } contract || !_state.Facts.ContractVisible(original))
                {
                    continue;
                }

                MethodFacts? facts = ResolveFacts(function, functionRoot);
                if (!Proven(contract, original.Type, argument.Value, facts, functionRoot)
                    && !CalleeRefusal.Refuses(_state, callee, original, contract))
                {
                    ReportContractFinding(
                        DiagnosticIds.ArgumentContractUnproven,
                        UggDescriptors.ArgumentContractUnproven,
                        argument.Value.Syntax.GetLocation(),
                        facts,
                        argument.Value,
                        functionRoot,
                        provenUnprovenMessage: $"The argument for '{original.Name}' of '{original.ContainingSymbol.Name}' must meet {Describe(contract)}, and nothing here proves it. Make the value meet it where it comes from.",
                        cutMessage: $"The argument for '{original.Name}' of '{original.ContainingSymbol.Name}' has contract {Describe(contract)} and UGG stopped at its analysis budget{CutReasonSuffix(facts, argument.Value, functionRoot)}; consider verifying that the value meets {Describe(contract)} where it comes from.");
                }
            }
        }

        private void CheckElements(ICollectionExpressionOperation collection, IMethodSymbol? function, IOperation functionRoot)
        {
            if (collection.Type is not { } type || collection.SemanticModel is not { } model)
            {
                return;
            }

            IMethodSymbol[] adds = model.LookupSymbols(collection.Syntax.SpanStart, type, WellKnownMemberNames.CollectionInitializerAddMethodName, includeReducedExtensionMethods: true)
                .OfType<IMethodSymbol>()
                .Where(static add => !add.Parameters.IsEmpty)
                .ToArray();
            foreach (IOperation element in collection.Elements)
            {
                // What a spread puts in is not written out, so nothing proves it.
                IOperation? value = element switch
                {
                    ISpreadOperation => null,
                    IConversionOperation { IsImplicit: true, Type.SpecialType: SpecialType.System_Object } boxed => boxed.Operand,
                    _ => element,
                };
                CheckElement(element, value, TakenBy(adds, value?.Type), function, functionRoot);
            }
        }

        private void CheckElement(IOperation element, IOperation? value, IEnumerable<IMethodSymbol> adds, IMethodSymbol? function, IOperation functionRoot)
        {
            foreach (IMethodSymbol add in adds)
            {
                // An extension method's receiver is its own first parameter.
                IParameterSymbol parameter = (add.ReducedFrom is { } whole ? whole.Parameters[1] : add.Parameters[0]).OriginalDefinition;
                if (Contract.Of(parameter) is not { HasClaim: true } contract || !_state.Facts.ContractVisible(parameter))
                {
                    continue;
                }

                MethodFacts? facts = ResolveFacts(function, functionRoot);
                if (value is null || (!Proven(contract, parameter.Type, value, facts, functionRoot) && !CalleeRefusal.Refuses(_state, add, parameter, contract)))
                {
                    ReportContractFinding(
                        DiagnosticIds.ArgumentContractUnproven,
                        UggDescriptors.ArgumentContractUnproven,
                        element.Syntax.GetLocation(),
                        facts,
                        value,
                        functionRoot,
                        provenUnprovenMessage: $"The argument for '{parameter.Name}' of '{parameter.ContainingSymbol.Name}' must meet {Describe(contract)}, and nothing here proves it. Make the value meet it where it comes from.",
                        cutMessage: $"The argument for '{parameter.Name}' of '{parameter.ContainingSymbol.Name}' has contract {Describe(contract)} and UGG stopped at its analysis budget{CutReasonSuffix(facts, value, functionRoot)}; consider verifying that the value meets {Describe(contract)} where it comes from.");
                    return;
                }
            }
        }

        // The overloads an element can bind to: the one of its own type, or else every one it converts to.
        private IEnumerable<IMethodSymbol> TakenBy(IMethodSymbol[] adds, ITypeSymbol? type)
        {
            if (type is null)
            {
                return adds;
            }

            IMethodSymbol[] own = adds.Where(add => SymbolEqualityComparer.Default.Equals(add.Parameters[0].Type, type)).ToArray();
            return own.Length > 0
                ? own
                : adds.Where(add => _state.Compilation.ClassifyCommonConversion(type, add.Parameters[0].Type).IsImplicit);
        }

        private void CheckReturn(IReturnOperation returned, IMethodSymbol method, IOperation functionRoot)
        {
            if (returned.ReturnedValue is not { } value || method.IsAsync || method.RefKind != RefKind.None)
            {
                return;
            }

            MethodFacts? facts = null;
            bool resolved = false;
            MethodFacts? LazyFacts()
            {
                if (!resolved)
                {
                    facts = ResolveFacts(method, functionRoot);
                    resolved = true;
                }

                return facts;
            }

            var unproven = ReturnContracts(method).FirstOrDefault(contract => !Proven(contract, method.ReturnType, value, LazyFacts(), functionRoot)
                && !(value is IFieldReferenceOperation read
                    && SymbolEqualityComparer.Default.Equals(read.Field.Type, method.ReturnType)
                    && HeldMembers.FieldHolds(_state, read.Field, contract)));
            if (unproven is not null)
            {
                ReportContractFinding(
                    DiagnosticIds.MemberContractUnproven,
                    UggDescriptors.MemberContractUnproven,
                    returned.Syntax.GetLocation(),
                    LazyFacts(),
                    value,
                    functionRoot,
                    provenUnprovenMessage: $"This return of '{method.Name}' must meet {Describe(unproven)}, and nothing here proves it.",
                    cutMessage: $"This return of '{method.Name}' has contract {Describe(unproven)} and UGG stopped at its analysis budget{CutReasonSuffix(LazyFacts(), value, functionRoot)}; consider verifying that the returned value meets {Describe(unproven)}.");
            }
        }

        // Each target gets the value in the same place of the tuple written out; where the values aren't written out, nothing proves them.
        private void CheckDeconstruction(IDeconstructionAssignmentOperation deconstruction, IMethodSymbol? function, IOperation functionRoot)
        {
            IOperation[] targets = WriteTargets.AssignedBy(deconstruction).ToArray();
            IOperation[] values = WriteTargets.Parts(deconstruction.Value).ToArray();
            for (int i = 0; i < targets.Length; i++)
            {
                CheckWrite(targets[i], values.Length == targets.Length ? values[i] : null, deconstruction, function, functionRoot);
            }
        }

        private void CheckWrite(IOperation target, IOperation? value, IOperation site, IMethodSymbol? function, IOperation functionRoot)
        {
            switch (target)
            {
                case IFieldReferenceOperation field:
                    CheckMember(field.Field, TypeOf(field.Field), value, site, function, functionRoot);
                    break;
                case IPropertyReferenceOperation { Property.IsIndexer: false } property:
                    CheckMember(property.Property, TypeOf(property.Property), value, site, function, functionRoot);
                    break;
                default:
                    break;
            }
        }

        // The write is of a value the engine can't see (an operator on the member): unproven when the member has a claim.
        private void CheckMember(ISymbol member, ITypeSymbol? type, IOperation? value, IOperation site, IMethodSymbol? function, IOperation functionRoot)
        {
            var symbol = (member is IFieldSymbol { AssociatedSymbol: { } associated } ? associated : member).OriginalDefinition;
            if (type is null)
            {
                return;
            }

            Contract[] claims = HeldMembers.WriteContracts(_state, symbol).ToArray();
            // UGG override: UGG3105
            // Why: a member with no claim has nothing to prove about the write.
            if (claims.Length == 0)
            {
                return;
            }

            MethodFacts? facts = ResolveFacts(function, functionRoot);
            if (claims.FirstOrDefault(claim => value is null
                    || (!IsCheckedSettersValue(value, claim) && !Proven(claim, type, value, facts, functionRoot))) is { } contract)
            {
                ReportContractFinding(
                    DiagnosticIds.MemberContractUnproven,
                    UggDescriptors.MemberContractUnproven,
                    site.Syntax.GetLocation(),
                    facts,
                    value,
                    functionRoot,
                    provenUnprovenMessage: $"This write into '{symbol.Name}' must meet {Describe(contract)}, and nothing here proves it.",
                    cutMessage: $"This write into '{symbol.Name}' has contract {Describe(contract)} and UGG stopped at its analysis budget{CutReasonSuffix(facts, value, functionRoot)}; consider verifying that the written value meets {Describe(contract)}.");
            }
        }

        private void ReportContractFinding(
            string id,
            DiagnosticDescriptor defaultDescriptor,
            Location location,
            MethodFacts? facts,
            IOperation? value,
            IOperation functionRoot,
            string provenUnprovenMessage,
            string cutMessage)
        {
            bool pastDepth = value is not null && _state.Facts.HelperChainPassesDepth(value, functionRoot);
            if (pastDepth)
            {
                DialHits.Note(DialKind.CrossMethodDepth, functionRoot.Syntax);
            }

            bool stoppedAtLimit = pastDepth || facts is null || !facts.Converged || facts.Cuts != DialCuts.None;
            if (stoppedAtLimit)
            {
                var props = ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.UnprovenMaybe, "true");
                _state.Sink.Report(
                    Diagnostic.Create(UggDescriptors.For(id, DiagnosticSeverity.Info), location, props, cutMessage),
                    _report);
                return;
            }

            _state.Sink.Report(Diagnostic.Create(defaultDescriptor, location, provenUnprovenMessage), _report);
        }

        private string CutReasonSuffix(MethodFacts? facts, IOperation? value, IOperation functionRoot) =>
            (facts is { Cuts: not DialCuts.None } ? " (" + DialCutNames.Describe(facts.Cuts) + ")" : string.Empty)
            + (value is not null && _state.Facts.HelperChainPassesDepth(value, functionRoot) ? "; " + NonFiniteProof.HelperDepthReason(_state.Facts) : string.Empty);

        private static ITypeSymbol? TypeOf(ISymbol member) =>
            member switch
            {
                IFieldSymbol field => field.Type,
                IPropertySymbol property => property.Type,
                _ => null,
            };

        // A setter that passes its `value` on: it was checked where the property was written.
        private bool IsCheckedSettersValue(IOperation value, Contract contract) =>
            value is IParameterReferenceOperation { Syntax: ExpressionSyntax expression, SemanticModel: { } model }
            && HeldMembers.IsCheckedSettersValue(_state, model, expression, contract);

        // The method's own contract on its return value, and that of every member it overrides or implements.
        private IEnumerable<Contract> ReturnContracts(IMethodSymbol method)
        {
            IMethodSymbol[] members = InterfaceImplementations.CalledThrough(_state.Compilation, method).ToArray();

            // A getter also returns the value of its property and of those it overrides or implements.
            IEnumerable<ISymbol> properties = method.MethodKind == MethodKind.PropertyGet
                ? members.Select(static member => (ISymbol?)member.AssociatedSymbol).OfType<ISymbol>().Where(_state.Facts.ContractVisible)
                : Enumerable.Empty<ISymbol>();
            return members.Concat(properties).Select(static member => Contract.Of(member)).OfType<Contract>().Where(static contract => contract.HasClaim);
        }

        private static string Describe(Contract contract)
        {
            var parts = new List<string>();
            if (contract.Finite)
            {
                parts.Add("[Finite]");
            }

            if (contract.HasRange)
            {
                parts.Add(string.Format(CultureInfo.InvariantCulture, "[InRange({0}, {1})]", contract.Minimum, contract.Maximum));
            }

            if (contract.NotEmpty)
            {
                parts.Add("[NotEmpty]");
            }

            return string.Join(" and ", parts);
        }

        private bool Proven(Contract contract, ITypeSymbol type, IOperation value, MethodFacts? facts, IOperation functionRoot)
        {
            if ((contract.NotEmpty || contract.ClaimsValue(type)) && !ValueProven(contract, type, value, facts))
            {
                return false;
            }

            return !contract.ClaimsElements(type)
                || (Contract.ElementTypeOf(type) is { } element && new ElementProof(_state, contract, element, facts, functionRoot).Proven(value));
        }

        internal static bool ValueProven(Contract contract, ITypeSymbol type, IOperation value, MethodFacts? facts)
        {
            var fact = FactAt(value, facts, out var unreachable);
            return unreachable || (fact is not null && contract.ValueProven(type, fact));
        }

        /// <summary>The fact of a value at its place; null when unknown. Constants are known without a method.</summary>
        internal static ValueFact? FactAt(IOperation value, MethodFacts? facts, out bool unreachable)
        {
            unreachable = false;
            if (facts is null)
            {
                return value.ConstantValue.HasValue ? FactEvaluator.FromConstant(value.Type, value.ConstantValue.Value) : null;
            }

            var state = facts.FactsBefore(value);
            if (state is null)
            {
                return null;
            }

            unreachable = state.IsBottom;
            return unreachable ? null : facts.Evaluate(state, value);
        }
    }
}
