using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>What the use of a size shows about the bound.</summary>
    internal enum SizeofVerdict
    {
        /// <summary>The bound is about the bytes or bits of the type: the size is its source.</summary>
        Connected,

        /// <summary>The use doesn't show what the bound counts.</summary>
        Unshown,

        /// <summary>The bound counts something else.</summary>
        Other,
    }

    /// <summary>
    /// A size (<c>sizeof</c>, <c>Unsafe.SizeOf</c>, <c>Marshal.SizeOf</c>) is the source of a bound about bytes or bits, not of a count of
    /// elements or of events. What the bound counts is read from where the value is used, by symbol and type.
    /// </summary>
    internal static class SizeofBound
    {
        private const int BitsPerByte = 8;

        public static bool IsSize(IOperation node) =>
            node is ISizeOfOperation
            || (node is IInvocationOperation call && Literals.IsSizeOfCall(call.TargetMethod, call.SemanticModel?.Compilation));

        /// <summary>True when the value is nothing but constants and sizes.</summary>
        public static bool IsFixed(IOperation? value) =>
            value switch
            {
                null => false,
                { ConstantValue.HasValue: true } => true,
                IConversionOperation conversion => IsFixed(conversion.Operand),
                IParenthesizedOperation parenthesized => IsFixed(parenthesized.Operand),
                IUnaryOperation unary => IsFixed(unary.Operand),
                IBinaryOperation binary => IsFixed(binary.LeftOperand) && IsFixed(binary.RightOperand),
                IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true } } => true,
                _ => IsSize(value),
            };

        /// <summary>A string's length written from a constant string: a number of characters.</summary>
        public static bool IsTextLength(IOperation? value) =>
            ValidityTests.StripConversions(value) is IPropertyReferenceOperation
            {
                Property: { Name: "Length", ContainingType.SpecialType: SpecialType.System_String },
                Instance.ConstantValue.HasValue: true,
            };

        /// <summary>The enum when the value is one of its members cast to a number, else null.</summary>
        public static ITypeSymbol? CastEnum(IOperation? value)
        {
            var current = value;
            while (current is IParenthesizedOperation parenthesized)
            {
                current = parenthesized.Operand;
            }

            return current is IConversionOperation { ConstantValue.HasValue: true, Type.TypeKind: not TypeKind.Enum } conversion
                && conversion.Operand.Type is { TypeKind: TypeKind.Enum } written
                    ? written
                    : null;
        }

        public static SizeofVerdict Of(IOperation value, Compilation compilation) =>
            new Reading(compilation, CastEnum(value) is { } written ? Unit.Members : IsTextLength(value) ? Unit.Characters : Unit.Bytes, CastEnum(value))
                .Use(value);

        // What the written number is a number of.
        private enum Unit
        {
            Bytes,
            Characters,
            Members,
        }

        private sealed class Reading
        {
            private readonly Compilation _compilation;
            private readonly HashSet<ISymbol> _followed = new HashSet<ISymbol>(SymbolEqualityComparer.Default);

            private readonly Unit _unit;
            private readonly ITypeSymbol? _enum;

            public Reading(Compilation compilation, Unit unit, ITypeSymbol? written)
            {
                _compilation = compilation;
                _unit = unit;
                _enum = written;
            }

            public SizeofVerdict Use(IOperation value)
            {
                bool scaled = value.DescendantsAndSelf().Any(IsScaling);
                var current = value;
                while (current.Parent is { } parent
                    && (parent is IConversionOperation or IParenthesizedOperation or IUnaryOperation or IRangeOperation
                        || (parent is IBinaryOperation arithmetic && IsFixed(arithmetic))))
                {
                    scaled |= IsScaling(parent);
                    current = parent;
                }

                var verdict = At(current, scaled);

                // A size times eight is a bit width: its source, unless what it bounds is shown to count something else.
                bool bits = _unit == Unit.Bytes
                    && current.DescendantsAndSelf().OfType<IBinaryOperation>().Any(product =>
                        product.OperatorKind == BinaryOperatorKind.Multiply
                        && (IsEight(product.LeftOperand) || IsEight(product.RightOperand)));
                return bits && verdict == SizeofVerdict.Unshown ? SizeofVerdict.Connected : verdict;
            }

            private static bool IsEight(IOperation operand) => operand.ConstantValue is { HasValue: true, Value: BitsPerByte };

            private static bool IsScaling(IOperation operation) =>
                operation is IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift,
                };

            private static bool IsComparison(BinaryOperatorKind kind) =>
                kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan
                    or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;

            private static bool IsBitOperation(BinaryOperatorKind kind) =>
                kind is BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr
                    or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift;

            // A scaled size may be the same quantity in another unit (two hex characters to a byte): that shows nothing.
            private static SizeofVerdict Unscaled(SizeofVerdict verdict, bool scaled) =>
                scaled && verdict == SizeofVerdict.Other ? SizeofVerdict.Unshown : verdict;

            private SizeofVerdict At(IOperation current, bool scaled)
            {
                switch (current.Parent)
                {
                    case IBinaryOperation binary:
                        var other = ReferenceEquals(binary.LeftOperand, current) ? binary.RightOperand : binary.LeftOperand;
                        if (IsComparison(binary.OperatorKind))
                        {
                            return Unscaled(Measure(other), scaled);
                        }

                        if (IsBitOperation(binary.OperatorKind) || IsScaling(binary))
                        {
                            return SizeofVerdict.Connected;
                        }

                        var term = Measure(other);
                        return term == SizeofVerdict.Connected ? term : At(binary, scaled);
                    case IRelationalPatternOperation or IConstantPatternOperation or INegatedPatternOperation or IBinaryPatternOperation:
                        return At(current.Parent, scaled);
                    case IIsPatternOperation test:
                        return Unscaled(Measure(test.Value), scaled);
                    case IArgumentOperation argument:
                        return Unscaled(Passed(argument, scaled), scaled);
                    // One slot for each member of the enum.
                    case IArrayCreationOperation when _unit == Unit.Members:
                        return SizeofVerdict.Unshown;
                    case IArrayCreationOperation { Type: IArrayTypeSymbol array }:
                        return Unscaled(OfElement(array.ElementType), scaled);
                    case IArrayElementReferenceOperation element:
                        return Unscaled(OfSequence(element.ArrayReference.Type), scaled);
                    case IPropertyReferenceOperation { Property.IsIndexer: true } indexer:
                        return Unscaled(OfSequence(indexer.Instance?.Type), scaled);
                    case IFieldInitializerOperation initializer:
                        return Uses(initializer.InitializedFields[0]);
                    case IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator }:
                        return Uses(declarator.Symbol);
                    default:
                        // stackalloc has no operation of its own: the element type is written beside the size.
                        return current.Syntax.Parent is ArrayRankSpecifierSyntax { Parent: ArrayTypeSyntax { Parent: StackAllocArrayCreationExpressionSyntax } written }
                            && current.SemanticModel?.GetTypeInfo(written.ElementType).Type is { } stackElement
                                ? Unscaled(OfElement(stackElement), scaled)
                                : SizeofVerdict.Unshown;
                }
            }

            private SizeofVerdict OfElement(ITypeSymbol element) =>
                _unit == Unit.Bytes && element.SpecialType is SpecialType.System_Byte or SpecialType.System_SByte or SpecialType.System_Boolean
                    || _unit == Unit.Characters && element.SpecialType == SpecialType.System_Char
                    ? SizeofVerdict.Connected
                    : element is ITypeParameterSymbol ? SizeofVerdict.Unshown : SizeofVerdict.Other;

            // What a length or a position in the value counts.
            private SizeofVerdict OfSequence(ITypeSymbol? type)
            {
                if (type is null)
                {
                    return SizeofVerdict.Unshown;
                }

                if (type.SpecialType == SpecialType.System_String)
                {
                    return _unit == Unit.Characters ? SizeofVerdict.Connected : SizeofVerdict.Other;
                }

                if (_unit == Unit.Characters && WellKnown.IsType(type, _compilation, "System.Text.StringBuilder"))
                {
                    return SizeofVerdict.Connected;
                }

                if (type is IArrayTypeSymbol array)
                {
                    return OfElement(array.ElementType);
                }

                for (var current = type; current is not null; current = current.BaseType)
                {
                    if (WellKnown.IsType(current, _compilation, "System.IO.Stream"))
                    {
                        return SizeofVerdict.Connected;
                    }
                }

                if (type is INamedTypeSymbol { TypeArguments.Length: 1 } span
                    && WellKnown.IsType(span, _compilation, "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1"))
                {
                    return OfElement(span.TypeArguments[0]);
                }

                var sequence = type.AllInterfaces.Concat(new[] { type }.OfType<INamedTypeSymbol>())
                    .FirstOrDefault(candidate => candidate.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T);
                return sequence is null ? SizeofVerdict.Unshown : OfElement(sequence.TypeArguments[0]);
            }

            private SizeofVerdict Passed(IArgumentOperation argument, bool scaled)
            {
                var (method, instance, arguments) = argument.Parent switch
                {
                    IInvocationOperation call => (call.TargetMethod, call.Instance, call.Arguments),
                    IObjectCreationOperation creation => (creation.Constructor, null, creation.Arguments),
                    _ => (null, null, default),
                };
                if (method is null)
                {
                    return SizeofVerdict.Unshown;
                }

                if (WellKnown.IsType(method.ContainingType, _compilation, "System.Linq.Enumerable", "System.Linq.Queryable")
                    && method.Name is "Take" or "Skip" or "TakeLast" or "SkipLast" or "Chunk")
                {
                    return OfSequence(arguments[0].Value is IConversionOperation source ? source.Operand.Type : arguments[0].Value.Type);
                }

                var others = arguments.Where(one => !ReferenceEquals(one, argument)).Select(one => one.Value).ToList();
                if (WellKnown.IsType(method.ContainingType, _compilation, "System.Math") && method.Name is "Min" or "Max" or "Clamp")
                {
                    return others.Any(one => !IsFixed(one) && Measure(one) == SizeofVerdict.Connected) ? SizeofVerdict.Connected
                        : others.Any(one => !IsFixed(one) && Measure(one) == SizeofVerdict.Other) ? SizeofVerdict.Other
                        : SizeofVerdict.Unshown;
                }

                var receiver = instance ?? (method.IsExtensionMethod ? others.FirstOrDefault() : null);
                if (_unit == Unit.Bytes
                    && WellKnown.IsType(method.ContainingType, _compilation, "System.Runtime.InteropServices.Marshal", "System.Runtime.InteropServices.NativeMemory")
                    && method.Name.StartsWith("Alloc", StringComparison.Ordinal))
                {
                    return SizeofVerdict.Connected;
                }

                if (method.Name is "Slice" or "AsSpan" or "AsMemory" or "Substring" or "Remove")
                {
                    return OfSequence(receiver?.Type);
                }

                if (method.DeclaringSyntaxReferences.Length > 0 && argument.Parameter is { } parameter)
                {
                    return Uses(parameter.OriginalDefinition);
                }

                return others.Append(receiver).Any(one => one is not null && OfSequence(one is IConversionOperation converted ? converted.Operand.Type : one.Type) == SizeofVerdict.Connected)
                    ? SizeofVerdict.Connected
                    : SizeofVerdict.Unshown;
            }

            // What the value on the other side of the bound counts.
            private SizeofVerdict Measure(IOperation value)
            {
                var operand = ValidityTests.StripConversions(value);
                if (operand is null)
                {
                    return SizeofVerdict.Unshown;
                }

                if (_unit == Unit.Bytes && operand.DescendantsAndSelf().Any(IsSize))
                {
                    return SizeofVerdict.Connected;
                }

                // The same enum as a number on the other side: a position among its members.
                if (_enum is not null && value is IConversionOperation cast && SymbolEqualityComparer.Default.Equals(cast.Operand.Type, _enum))
                {
                    return SizeofVerdict.Connected;
                }

                switch (operand)
                {
                    case IParenthesizedOperation parenthesized:
                        return Measure(parenthesized.Operand);
                    case IPropertyReferenceOperation { Instance: { } instance, Property.Name: "Length" or "LongLength" or "Count" or "Position" }:
                        return OfSequence(instance.Type);
                    case IInvocationOperation { TargetMethod: { Name: "Count" or "LongCount" } method, Arguments: { Length: > 0 } arguments }
                        when WellKnown.IsType(method.ContainingType, _compilation, "System.Linq.Enumerable", "System.Linq.Queryable"):
                        return OfSequence(ValidityTests.StripConversions(arguments[0].Value)?.Type);
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum:
                        if (IsFixed(sum.RightOperand))
                        {
                            return Measure(sum.LeftOperand);
                        }

                        if (IsFixed(sum.LeftOperand))
                        {
                            return Measure(sum.RightOperand);
                        }

                        return Measure(sum.LeftOperand) == SizeofVerdict.Connected || Measure(sum.RightOperand) == SizeofVerdict.Connected
                            ? SizeofVerdict.Connected
                            : SizeofVerdict.Unshown;
                    case ILocalReferenceOperation local:
                        return Counted(local.Local);
                    case IParameterReferenceOperation parameter:
                        return Counted(parameter.Parameter.OriginalDefinition);
                    case IFieldReferenceOperation field:
                        return Counted(field.Field.OriginalDefinition);
                    default:
                        return SizeofVerdict.Unshown;
                }
            }

            // Connected when the value shifts, masks or indexes bytes; Other when it only steps and is compared, a count of events.
            private SizeofVerdict Counted(ISymbol symbol)
            {
                if (!_followed.Add(symbol))
                {
                    return SizeofVerdict.Unshown;
                }

                bool stepped = false;
                bool otherwiseUsed = false;
                bool positions = false;
                SizeofVerdict? assigned = null;
                foreach (var reference in References(symbol))
                {
                    var current = reference;
                    bool offset = false;
                    while (current.Parent is IConversionOperation or IParenthesizedOperation
                        || (current.Parent is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum
                            && IsFixed(ReferenceEquals(sum.LeftOperand, current) ? sum.RightOperand : sum.LeftOperand)))
                    {
                        offset |= current.Parent is IBinaryOperation;
                        current = current.Parent!;
                    }

                    switch (current.Parent)
                    {
                        case IBinaryOperation binary when IsBitOperation(binary.OperatorKind)
                            || (IsScaling(binary) && binary.Parent is IBinaryOperation outer && IsBitOperation(outer.OperatorKind)):
                        case IArrayElementReferenceOperation element when OfSequence(element.ArrayReference.Type) == SizeofVerdict.Connected:
                        case IPropertyReferenceOperation { Property.IsIndexer: true } indexer when OfSequence(indexer.Instance?.Type) == SizeofVerdict.Connected:
                        case ICompoundAssignmentOperation step when step.Value.DescendantsAndSelf().Any(IsSize):
                            _followed.Remove(symbol);
                            return SizeofVerdict.Connected;
                        case IArrayElementReferenceOperation position when OfSequence(position.ArrayReference.Type) == SizeofVerdict.Other:
                        case IPropertyReferenceOperation { Property.IsIndexer: true } at when OfSequence(at.Instance?.Type) == SizeofVerdict.Other
                            && SymbolEqualityComparer.Default.Equals(ElementOf(at.Instance?.Type), at.Type):
                            positions = true;
                            break;
                        case IReturnOperation:
                            break;
                        case IArgumentOperation { Parameter: { } given } argument when !SymbolEqualityComparer.Default.Equals(given.OriginalDefinition, symbol):
                            if (Passed(argument, false) == SizeofVerdict.Connected)
                            {
                                _followed.Remove(symbol);
                                return SizeofVerdict.Connected;
                            }

                            otherwiseUsed = true;
                            break;
                        case IBinaryOperation comparison when IsComparison(comparison.OperatorKind):
                        case IRelationalPatternOperation or IIsPatternOperation:
                            break;
                        case IIncrementOrDecrementOperation:
                            stepped = true;
                            break;
                        case ICompoundAssignmentOperation { Value.ConstantValue.HasValue: true } compound when ReferenceEquals(compound.Target, current):
                            stepped = true;
                            break;
                        case IArgumentOperation { Parameter: { } passed } when offset && SymbolEqualityComparer.Default.Equals(passed.OriginalDefinition, symbol):
                            stepped = true;
                            break;
                        case ISimpleAssignmentOperation assignment when ReferenceEquals(assignment.Target, current):
                            if (!IsFixed(assignment.Value))
                            {
                                assigned = Measure(assignment.Value);
                            }

                            break;
                        default:
                            otherwiseUsed = true;
                            break;
                    }
                }

                if (symbol is ILocalSymbol && symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax()
                        is VariableDeclaratorSyntax { Initializer.Value: { } initial }
                    && CompilationModels.Of(_compilation, initial.SyntaxTree).GetOperation(initial) is { } start && !IsFixed(start))
                {
                    assigned = Measure(start);
                }

                _followed.Remove(symbol);
                return assigned ?? (positions || (stepped && !otherwiseUsed) ? SizeofVerdict.Other : SizeofVerdict.Unshown);
            }

            private static ITypeSymbol? ElementOf(ITypeSymbol? type) =>
                type?.AllInterfaces.Concat(new[] { type }.OfType<INamedTypeSymbol>())
                    .FirstOrDefault(candidate => candidate.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T)
                    ?.TypeArguments[0];

            // Every use of a constant, local or parameter holding the size: one that counts something else decides.
            private SizeofVerdict Uses(ISymbol symbol)
            {
                if (!_followed.Add(symbol))
                {
                    return SizeofVerdict.Unshown;
                }

                var verdicts = References(symbol)
                    .Where(reference => reference.Parent is not ISimpleAssignmentOperation assignment || !ReferenceEquals(assignment.Target, reference))
                    .Select(Use)
                    .ToList();
                _followed.Remove(symbol);
                return verdicts.Contains(SizeofVerdict.Other) ? SizeofVerdict.Other
                    : verdicts.Count > 0 && verdicts.All(verdict => verdict == SizeofVerdict.Connected) ? SizeofVerdict.Connected
                    : SizeofVerdict.Unshown;
            }

            private IEnumerable<IOperation> References(ISymbol symbol)
            {
                // A local or a parameter is used within its type; a field or a constant wherever the compilation names it.
                var trees = symbol is ILocalSymbol or IParameterSymbol || symbol.DeclaredAccessibility == Accessibility.Private
                    ? (symbol.ContainingType?.DeclaringSyntaxReferences.Select(reference => reference.GetSyntax()) ?? Enumerable.Empty<SyntaxNode>())
                    : _compilation.SyntaxTrees.Select(tree => tree.GetRoot());
                foreach (var root in trees)
                {
                    var names = root.DescendantNodes().OfType<IdentifierNameSyntax>()
                        .Where(name => string.Equals(name.Identifier.ValueText, symbol.Name, StringComparison.Ordinal));
                    foreach (var name in names)
                    {
                        var model = CompilationModels.Of(_compilation, name.SyntaxTree);
                        SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
                        if (model.GetOperation(node) is { } operation
                            && SymbolEqualityComparer.Default.Equals(Referenced(operation)?.OriginalDefinition, symbol.OriginalDefinition))
                        {
                            yield return operation;
                        }
                    }
                }
            }

            private static ISymbol? Referenced(IOperation operation) =>
                operation switch
                {
                    ILocalReferenceOperation local => local.Local,
                    IParameterReferenceOperation parameter => parameter.Parameter,
                    IFieldReferenceOperation field => field.Field,
                    _ => null,
                };
        }
    }
}
