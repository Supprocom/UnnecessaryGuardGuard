using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Provenance of values inside one member (spec 20.4): a value is a literal when it is one or comes from a local whose every
    /// assignment in the member is one; it is from limit property P when it is read from P or from a local whose every assignment
    /// is from P. Arithmetic on a value from P is still from P.
    /// </summary>
    internal sealed class ValueFlow
    {
        private readonly Dictionary<ILocalSymbol, List<IOperation?>> _assignments = new(SymbolEqualityComparer.Default);
        private readonly HashSet<IParameterSymbol> _writtenParameters = new(SymbolEqualityComparer.Default);
        private readonly HashSet<ILocalSymbol> _resolving = new(SymbolEqualityComparer.Default);
        private readonly Compilation? _compilation;

        /// <summary>The compilation the flow was made for, when it was given one.</summary>
        internal Compilation? Compilation => _compilation;

        public ValueFlow(IEnumerable<IOperation> roots, Compilation? compilation = null)
        {
            _compilation = compilation;
            foreach (var root in roots)
            {
                foreach (var operation in root.DescendantsAndSelf())
                {
                    Record(operation);
                }
            }
        }

        /// <summary>The assignments of a local; a null entry stands for an assignment that is not a plain value (increment, <c>out</c>, deconstruction).</summary>
        public IReadOnlyList<IOperation?> AssignmentsOf(ILocalSymbol local) =>
            _assignments.TryGetValue(local, out var list) ? list : new List<IOperation?>();

        /// <summary>True when the parameter is assigned anywhere in the member.</summary>
        public bool IsParameterWritten(IParameterSymbol parameter) => _writtenParameters.Contains(parameter);

        /// <summary>
        /// Where a value comes from when a .NET-named field written in it is not taken as its source: the value of a fallback for a
        /// configuration read, where a .NET-named default is still a hardcoded default.
        /// </summary>
        public Provenance ClassifyKeepingDotNetNamedValues(IOperation? value)
        {
            var operation = ValidityTests.StripConversions(value);
            if (operation is null || Literals.ContainsNamedSource(operation, _compilation, modelProvider: null, dotNetNamedClears: false))
            {
                return Provenance.Unknown;
            }

            return Literals.IsConstant(operation) ? Provenance.Literal(operation, ImmutableArray<IFieldSymbol>.Empty) : Classify(operation);
        }

        /// <summary>Where a value comes from.</summary>
        public Provenance Classify(IOperation? value)
        {
            var operation = ValidityTests.StripConversions(value);
            if (operation is null)
            {
                return Provenance.Unknown;
            }

            if (value is not null && (SizeofBound.CastEnum(value) is not null || SizeofBound.IsTextLength(value)))
            {
                return Literals.ContainsNamedSource(value, _compilation)
                    ? Provenance.Unknown
                    : Provenance.Literal(value, ImmutableArray<IFieldSymbol>.Empty);
            }

            if (Literals.ContainsNamedSource(operation, _compilation))
            {
                return Provenance.Unknown;
            }

            if (Literals.IsConstant(operation) || Literals.IsCountListPattern(operation) || SizeofBound.IsSize(operation))
            {
                return Provenance.Literal(operation, ImmutableArray<IFieldSymbol>.Empty);
            }

            switch (operation)
            {
                case IFieldReferenceOperation field when Literals.IsStaticReadonly(field.Field):
                    return Provenance.Literal(operation, ImmutableArray.Create(field.Field));
                case IPropertyReferenceOperation { Property.IsIndexer: false } property:
                    return Provenance.FromProperties(Provenance.Union(ImmutableArray.Create(property.Property.OriginalDefinition), Classify(property.Instance).Properties));
                case IBinaryOperation binary when IsArithmetic(binary.OperatorKind):
                    return Combine(operation, new[] { Classify(binary.LeftOperand), Classify(binary.RightOperand) });
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Minus or UnaryOperatorKind.Plus } unary:
                    var operand = Classify(unary.Operand);
                    return operand.IsLiteral ? Provenance.Literal(operation, operand.PendingFields) : operand;
                case IInvocationOperation invocation when Literals.IsTimeSpanFactory(invocation.TargetMethod):
                    return Combine(operation, invocation.Arguments.Select(argument => Classify(argument.Value)).ToArray());
                case IObjectCreationOperation creation when creation.Constructor is not null && Literals.IsTimeSpanConstructor(creation.Constructor):
                    return Combine(operation, creation.Arguments.Select(argument => Classify(argument.Value)).ToArray());
                case ICoalesceOperation coalesce:
                    return Both(Classify(coalesce.Value), Classify(coalesce.WhenNull));
                case ILocalReferenceOperation local:
                    return ClassifyLocal(local.Local);
                case IParameterReferenceOperation parameter:
                    return ClassifyParameter(parameter.Parameter);
                default:
                    return Provenance.Unknown;
            }
        }

        /// <summary>
        /// The value of a parameter nothing assigns inside the member: the parameter itself, which the end of the compilation
        /// resolves through the call index (what every analyzed caller passes), and its literal default, if any.
        /// </summary>
        private Provenance ClassifyParameter(IParameterSymbol parameter) =>
            IsParameterWritten(parameter) || parameter.RefKind != RefKind.None
                ? Provenance.Unknown
                : Provenance.OfParameter(parameter, parameter.HasExplicitDefaultValue);

        // A value that is either of two: from the sources of both.
        private static Provenance Both(Provenance first, Provenance second)
        {
            var properties = Provenance.Union(first.Properties, second.Properties);
            var parameters = Provenance.Union(first.Parameters, second.Parameters);
            return properties.IsEmpty && parameters.IsEmpty ? Provenance.Unknown : Provenance.FromSources(properties, parameters);
        }

        private static bool IsArithmetic(BinaryOperatorKind kind) =>
            kind is BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide
                or BinaryOperatorKind.Remainder or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift;

        // All parts literal: a literal. Any part from a property: from those properties. Otherwise nothing is known.
        private static Provenance Combine(IOperation origin, Provenance[] parts)
        {
            if (parts.Length > 0 && parts.All(part => part.IsLiteral))
            {
                return Provenance.Literal(origin, parts.Aggregate(ImmutableArray<IFieldSymbol>.Empty, (all, part) => Provenance.Union(all, part.PendingFields)));
            }

            var properties = parts.Aggregate(ImmutableArray<IPropertySymbol>.Empty, (all, part) => Provenance.Union(all, part.Properties));
            return properties.IsEmpty ? Provenance.Unknown : Provenance.FromProperties(properties);
        }

        private Provenance ClassifyLocal(ILocalSymbol local)
        {
            if (!_assignments.TryGetValue(local, out var values) || values.Count == 0 || !_resolving.Add(local))
            {
                return Provenance.Unknown;
            }

            try
            {
                var ordered = values.OfType<IOperation>().OrderBy(value => value.Syntax.SpanStart).ToList();
                if (ordered.Count != values.Count)
                {
                    return Provenance.Unknown;
                }

                var parts = ordered.Select(value => Classify(value)).ToArray();
                if (parts.All(part => part.IsLiteral))
                {
                    return Provenance.Literal(parts[0].Origin ?? ordered[0], parts.Aggregate(ImmutableArray<IFieldSymbol>.Empty, (all, part) => Provenance.Union(all, part.PendingFields)));
                }

                if (parts.All(part => part.IsFromProperty))
                {
                    return Provenance.FromSources(
                        parts.Aggregate(ImmutableArray<IPropertySymbol>.Empty, (all, part) => Provenance.Union(all, part.Properties)),
                        parts.Aggregate(ImmutableArray<IParameterSymbol>.Empty, (all, part) => Provenance.Union(all, part.Parameters)));
                }

                return Provenance.Unknown;
            }
            finally
            {
                _resolving.Remove(local);
            }
        }

        private void Record(IOperation operation)
        {
            switch (operation)
            {
                case IVariableDeclaratorOperation { Initializer: { } initializer } declarator:
                    Add(declarator.Symbol, initializer.Value);
                    break;
                case ISimpleAssignmentOperation simple:
                    RecordTarget(simple.Target, simple.Value);
                    break;
                case IAssignmentOperation assignment:
                    RecordTarget(assignment.Target, null);
                    break;
                case IIncrementOrDecrementOperation increment:
                    RecordTarget(increment.Target, null);
                    break;
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                    RecordTarget(argument.Value, null);
                    break;
                case IAddressOfOperation addressOf:
                    RecordTarget(addressOf.Reference, null);
                    break;
                case IDeclarationPatternOperation { DeclaredSymbol: ILocalSymbol declared }:
                    Add(declared, null);
                    break;
                default:
                    break;
            }
        }

        private void RecordTarget(IOperation? target, IOperation? value)
        {
            switch (ValidityTests.StripConversions(target))
            {
                case ILocalReferenceOperation local:
                    Add(local.Local, value);
                    break;
                case IParameterReferenceOperation parameter:
                    _writtenParameters.Add(parameter.Parameter);
                    break;
                case ITupleOperation tuple:
                    foreach (var element in tuple.Elements)
                    {
                        RecordTarget(element, null);
                    }

                    break;
                case IDeclarationExpressionOperation declaration:
                    RecordTarget(declaration.Expression, null);
                    break;
                default:
                    break;
            }
        }

        private void Add(ILocalSymbol local, IOperation? value)
        {
            if (!_assignments.TryGetValue(local, out var list))
            {
                list = new List<IOperation?>();
                _assignments.Add(local, list);
            }

            list.Add(value);
        }
    }
}
