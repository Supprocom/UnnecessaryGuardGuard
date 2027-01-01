using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    // Numbers that code keeps, returns or hands on.
    internal sealed partial class LimitsCollector
    {
        // A number written in code that is kept or returned is used where what keeps it is read.
        private void KeptNumber(IOperation operation, ValueFlow flow, ISymbol owner)
        {
            if (operation is IDeconstructionAssignmentOperation parts)
            {
                TakenApart(parts.Target, parts.Value, flow);
                return;
            }

            (ISymbol? holder, IOperation? value) = operation switch
            {
                ISimpleAssignmentOperation assignment => (KeptIn(assignment.Target), assignment.Value),
                IFieldInitializerOperation { InitializedFields: { Length: 1 } fields } field when !fields[0].IsStatic => (fields[0], field.Value),
                IPropertyInitializerOperation { InitializedProperties: { Length: 1 } properties } property
                    when !properties[0].IsStatic && properties[0].SetMethod is null => (properties[0], property.Value),
                IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } returned } => (ReturnedBy(operation, owner), returned),
                _ => (default(ISymbol), default(IOperation)),
            };
            if (holder is not null && value is not null)
            {
                RecordKeptNumber(holder, value, isOneOfSeveral: operation is IReturnOperation && !IsOnlyAnswer(operation, value));
            }

            if (operation is ISimpleAssignmentOperation stored)
            {
                KeptParameter(PrivatelyKeptIn(stored.Target), stored.Value, flow);
            }
            else if (operation is IFieldInitializerOperation or IPropertyInitializerOperation)
            {
                KeptParameter(holder, value, flow);
            }
        }

        // A deconstruction keeps each part of the right side in the part of the left side at the same place.
        private void TakenApart(IOperation target, IOperation value, ValueFlow flow)
        {
            var into = target is IDeclarationExpressionOperation declared ? declared.Expression : target;
            if (into is ITupleOperation targets && ValidityTests.StripConversions(value) is ITupleOperation values
                && targets.Elements.Length == values.Elements.Length)
            {
                for (var place = 0; place < targets.Elements.Length; place++)
                {
                    TakenApart(targets.Elements[place], values.Elements[place], flow);
                }
            }
            else if (KeptIn(into) is { } holder)
            {
                RecordKeptNumber(holder, value, isOneOfSeveral: false);
                KeptParameter(holder, value, flow);
            }
        }

        // A constructor's parameter that a member takes as it is: what is handed to the parameter is kept there.
        private void KeptParameter(ISymbol? holder, IOperation? value, ValueFlow flow)
        {
            if (holder is not null && ConstructorParameter(value) is { } parameter && !flow.IsParameterWritten(parameter))
            {
                _store.ParametersKeptIn.Add((holder.OriginalDefinition, parameter.OriginalDefinition));
            }
        }

        private static IParameterSymbol? ConstructorParameter(IOperation? value) =>
            ValidityTests.StripConversions(value) is IParameterReferenceOperation { Parameter: { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor } } parameter }
                ? parameter
                : null;

        // A member that only its own type's code writes.
        private static ISymbol? PrivatelyKeptIn(IOperation target) =>
            target is IPropertyReferenceOperation { Property: { IsIndexer: false, SetMethod.DeclaredAccessibility: Accessibility.Private } property }
                ? property
                : KeptIn(target);

        // A method that returns this number whatever happens gives a fixed number. One that returns several tells its caller which of
        // them holds (an order, a rank, a place or none, a status).
        private static bool IsOnlyAnswer(IOperation returned, IOperation value)
        {
            var body = returned;
            while (body.Parent is { } parent && body is not ILocalFunctionOperation)
            {
                body = parent;
            }

            return value.ConstantValue is { HasValue: true, Value: { } number }
                && ReturnsOf(body).All(other => other.ReturnedValue?.ConstantValue is { HasValue: true, Value: { } also } && number.Equals(also));
        }

        // The returns of a body itself, without those of the functions inside it.
        private static IEnumerable<IReturnOperation> ReturnsOf(IOperation body)
        {
            var pending = new Stack<IOperation>(body.ChildOperations);
            while (pending.Count > 0)
            {
                var node = pending.Pop();
                if (node is IReturnOperation { Kind: OperationKind.Return } exit)
                {
                    yield return exit;
                }

                if (node is not (IAnonymousFunctionOperation or ILocalFunctionOperation))
                {
                    foreach (var child in node.ChildOperations)
                    {
                        pending.Push(child);
                    }
                }
            }
        }

        // What a constructor hands on by ": this(..)" or ": base(..)" is kept where that constructor keeps its parameter.
        private void HandedOnNumbers(IInvocationOperation invocation)
        {
            if (invocation.TargetMethod.MethodKind != MethodKind.Constructor)
            {
                return;
            }

            foreach (var argument in invocation.Arguments)
            {
                if (argument.Parameter is not { } parameter || argument.ArgumentKind == ArgumentKind.DefaultValue)
                {
                    continue;
                }

                if (ConstructorParameter(argument.Value) is { } handedOn)
                {
                    _store.ForwardedParameters.Add((handedOn.OriginalDefinition, parameter.OriginalDefinition));
                }
                else
                {
                    RecordKeptNumber(parameter, argument.Value, isOneOfSeveral: false);
                }
            }
        }

        // A size about bytes or bits is the source of the value; any other number is one somebody chose, as a constant's is.
        private void RecordKeptNumber(ISymbol holder, IOperation value, bool isOneOfSeveral)
        {
            var number = ValidityTests.StripConversions(value) ?? value;
            var isSize = SizeofBound.IsFixed(value)
                && SizeofBound.FixedSizes(value).Any()
                && !Literals.ContainsNamedSource(value, _state.Compilation);
            if (!IsNumberLike(number)
                || (!isSize && (isOneOfSeveral || Literals.IsZero(number) || !ContainsLiteralOrBareSize(number) || !IsLiteralInitializer(number))))
            {
                return;
            }

            if (holder is IMethodSymbol method
                && Literals.IntegerValue(number) is { } returned
                && DotNetMeaning.DefinesReturnLiteral(method, returned, _state.Compilation))
            {
                _store.DotNetValues.Add(value);
                return;
            }

            var text = ConstantReads.DisplayOfOperationConstant(value) ?? value.Syntax.ToString();
            _store.KeptNumbers.Add((holder.OriginalDefinition, value.Syntax.GetLocation(), text, value));
        }

        // A field, or a property only its constructor sets.
        private static ISymbol? KeptIn(IOperation target) =>
            target switch
            {
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation { Property: { IsIndexer: false, SetMethod: null } property } => property,
                _ => null,
            };

        // The method, local function or property whose value a return gives; a lambda's is not followed.
        private static ISymbol? ReturnedBy(IOperation returned, ISymbol owner)
        {
            for (var parent = returned.Parent; parent is not null; parent = parent.Parent)
            {
                switch (parent)
                {
                    case IAnonymousFunctionOperation:
                        return null;
                    case ILocalFunctionOperation local:
                        return local.Symbol;
                }
            }

            return owner switch
            {
                IMethodSymbol { MethodKind: MethodKind.PropertyGet, AssociatedSymbol: { } property } => property,
                IMethodSymbol { MethodKind: MethodKind.Ordinary } method => method,
                IPropertySymbol property => property,
                _ => null,
            };
        }
    }
}
