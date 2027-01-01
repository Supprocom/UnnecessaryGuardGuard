using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// A size (<c>sizeof</c>, <c>Unsafe.SizeOf</c>, <c>Marshal.SizeOf</c>) is the source of a bound about bytes or bits, not of a count of
    /// elements or of events. What the bound counts is read from where the value is used, by symbol and type.
    /// </summary>
    internal static class SizeofBound
    {
        public static bool IsSize(IOperation node) =>
            node is ISizeOfOperation
            || (node is IInvocationOperation call && Literals.IsSizeOfCall(call.TargetMethod, call.SemanticModel?.Compilation));

        // The size of a type parameter isn't known where it is written, so it stands in for no chosen number.
        private static bool IsOpenSize(IOperation node)
        {
            var measured = node switch
            {
                ISizeOfOperation written => written.TypeOperand,
                IInvocationOperation { TargetMethod.TypeArguments: { Length: 1 } types } when IsSize(node) => types[0],
                IInvocationOperation { Arguments: { Length: 1 } arguments } when IsSize(node) => MeasuredBy(arguments[0].Value),
                _ => null,
            };
            return measured is not null && IsOpen(measured);
        }

        // Marshal.SizeOf also takes typeof(T) or a value of the type.
        private static ITypeSymbol? MeasuredBy(IOperation argument) =>
            argument switch
            {
                ITypeOfOperation named => named.TypeOperand,
                IConversionOperation converted => converted.Operand.Type,
                _ => argument.Type,
            };

        private static bool IsOpen(ITypeSymbol type) =>
            type switch
            {
                ITypeParameterSymbol => true,
                IArrayTypeSymbol array => IsOpen(array.ElementType),
                IPointerTypeSymbol pointer => IsOpen(pointer.PointedAtType),
                INamedTypeSymbol named => named.TypeArguments.Any(IsOpen) || (named.ContainingType is { } outer && IsOpen(outer)),
                _ => false,
            };

        private const byte FixedFlag = 1;
        private const byte HasSizeFlag = 2;

        private static bool HoldsOpenSize(IOperation value)
        {
            bool found = false;
            OperationWalk.Visit(value, ref found, VisitOpenSize);
            return found;
        }

        private static bool ContainsSize(IOperation value)
        {
            bool found = false;
            OperationWalk.Visit(value, ref found, VisitSize);
            return found;
        }

        private static bool HoldsScaling(IOperation value)
        {
            bool found = false;
            OperationWalk.Visit(value, ref found, VisitScaling);
            return found;
        }

        private static bool VisitOpenSize(IOperation node, ref bool found)
        {
            if (IsOpenSize(node))
            {
                found = true;
                return false;
            }

            return true;
        }

        private static bool VisitSize(IOperation node, ref bool found)
        {
            if (IsSize(node))
            {
                found = true;
                return false;
            }

            return true;
        }

        private static bool VisitScaling(IOperation node, ref bool found)
        {
            if (IsScalingNode(node))
            {
                found = true;
                return false;
            }

            return true;
        }

        private static bool IsScalingNode(IOperation operation) =>
            operation is IBinaryOperation
            {
                OperatorKind: BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift,
            };

        /// <summary>True when the value is nothing but constants and sizes.</summary>
        public static bool IsFixed(IOperation? value)
        {
            if (value is null)
            {
                return false;
            }

            IOperation current = value;
            List<IOperation>? pending = null;
            while (true)
            {
                if (IsFixedLeaf(current))
                {
                    if (!TryPop(pending, out IOperation? popped))
                    {
                        return true;
                    }

                    current = popped;
                    continue;
                }

                if (TryStepFixed(current, ref pending, out IOperation? next))
                {
                    current = next;
                    continue;
                }

                if (!IsSize(current))
                {
                    return false;
                }

                if (!TryPop(pending, out IOperation? remaining))
                {
                    return true;
                }

                current = remaining;
            }
        }

        private static bool IsFixedLeaf(IOperation node) =>
            node.ConstantValue.HasValue || node is IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true } };

        private static bool TryStepFixed(
            IOperation node,
            ref List<IOperation>? pending,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IOperation? next)
        {
            switch (node)
            {
                case IConversionOperation conversion:
                    next = conversion.Operand;
                    return true;
                case IParenthesizedOperation parenthesized:
                    next = parenthesized.Operand;
                    return true;
                case IUnaryOperation unary:
                    next = unary.Operand;
                    return true;
                case IBinaryOperation binary:
                    (pending ??= new List<IOperation>()).Add(binary.RightOperand);
                    next = binary.LeftOperand;
                    return true;
                default:
                    next = null;
                    return false;
            }
        }

        private static bool TryPop(
            List<IOperation>? pending,
            [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out IOperation? next)
        {
            if (pending is null || pending.Count == 0)
            {
                next = null;
                return false;
            }

            int last = pending.Count - 1;
            next = pending[last];
            pending.RemoveAt(last);
            return true;
        }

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

        public static SizeofVerdict Of(IOperation value, Compilation compilation) => Trace(value, compilation).Verdict;

        /// <summary>The verdict, and how many symbols and uses the question looked at.</summary>
        internal static (SizeofVerdict Verdict, int Steps) Trace(IOperation value, Compilation compilation)
        {
            var written = CastEnum(value);
            var reading = new Reading(compilation, written is not null ? Unit.Members : IsTextLength(value) ? Unit.Characters : Unit.Bytes, written, IsBitsPerByteMultiplication(value));
            return (reading.Answer(value), reading.Steps);
        }

        internal static bool IsBitsPerByteMultiplication(IOperation value)
        {
            var stripped = ValidityTests.StripConversions(value);
            return stripped is IBinaryOperation { OperatorKind: BinaryOperatorKind.Multiply } mul
                && ((IsBitsPerByteOperand(mul.RightOperand) && ContainsSize(mul.LeftOperand))
                    || (IsBitsPerByteOperand(mul.LeftOperand) && ContainsSize(mul.RightOperand)));
        }

        private static bool IsBitsPerByteOperand(IOperation operand) =>
            ValidityTests.StripConversions(operand) is ILiteralOperation lit
            && Literals.IntegerValue(lit) == LimitsCollector.BitsPerByte;

        /// <summary>The largest parts of a value that are nothing but constants and sizes and hold a size.</summary>
        public static IEnumerable<IOperation> FixedSizes(IOperation value)
        {
            bool rootParentFixed = value.Parent is not null && IsFixed(value.Parent);
            if (value.ChildOperations.Count == 0)
            {
                return !rootParentFixed && IsFixed(value) && IsSize(value)
                    ? new[] { value }
                    : Array.Empty<IOperation>();
            }

            var nodes = new List<IOperation>();
            OperationWalk.Visit(value, ref nodes, CollectNode);
            Dictionary<IOperation, byte> flags = ComputeFixedSizeFlags(nodes);
            return CollectTopFixedSizes(nodes, flags, rootParentFixed);
        }

        private static bool CollectNode(IOperation node, ref List<IOperation> nodes)
        {
            nodes.Add(node);
            return true;
        }

        private static Dictionary<IOperation, byte> ComputeFixedSizeFlags(List<IOperation> nodes)
        {
            var flags = new Dictionary<IOperation, byte>(nodes.Count, OperationReferenceComparer.Instance);
            for (int i = nodes.Count - 1; i >= 0; i--)
            {
                IOperation node = nodes[i];
                bool hasSize = IsSize(node);
                if (!hasSize)
                {
                    foreach (IOperation child in node.ChildOperations)
                    {
                        if (flags.TryGetValue(child, out byte childFlags) && (childFlags & HasSizeFlag) != 0)
                        {
                            hasSize = true;
                            break;
                        }
                    }
                }

                bool isFixed = IsFixedWithFlags(node, flags);
                flags[node] = (byte)((isFixed ? FixedFlag : 0) | (hasSize ? HasSizeFlag : 0));
            }

            return flags;
        }

        private static bool IsFixedWithFlags(IOperation node, Dictionary<IOperation, byte> flags) =>
            node switch
            {
                { ConstantValue.HasValue: true } => true,
                IConversionOperation conversion => LookupFixed(conversion.Operand, flags),
                IParenthesizedOperation parenthesized => LookupFixed(parenthesized.Operand, flags),
                IUnaryOperation unary => LookupFixed(unary.Operand, flags),
                IBinaryOperation binary => LookupFixed(binary.LeftOperand, flags) && LookupFixed(binary.RightOperand, flags),
                IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true } } => true,
                _ => IsSize(node),
            };

        private static bool LookupFixed(IOperation node, Dictionary<IOperation, byte> flags) =>
            flags.TryGetValue(node, out byte nodeFlags) ? (nodeFlags & FixedFlag) != 0 : IsFixed(node);

        private static List<IOperation> CollectTopFixedSizes(List<IOperation> nodes, Dictionary<IOperation, byte> flags, bool rootParentFixed)
        {
            const byte Wanted = FixedFlag | HasSizeFlag;
            var result = new List<IOperation>();
            for (int i = 0; i < nodes.Count; i++)
            {
                IOperation node = nodes[i];
                if ((flags[node] & Wanted) != Wanted)
                {
                    continue;
                }

                bool parentFixed = i == 0
                    ? rootParentFixed
                    : node.Parent is not null && LookupFixed(node.Parent, flags);
                if (!parentFixed)
                {
                    result.Add(node);
                }
            }

            return result;
        }

        private sealed class OperationReferenceComparer : IEqualityComparer<IOperation>
        {
            public static OperationReferenceComparer Instance { get; } = new();

            public bool Equals(IOperation? x, IOperation? y) => ReferenceEquals(x, y);

            public int GetHashCode(IOperation obj) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
        }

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
            private readonly Unit _unit;
            private readonly ITypeSymbol? _enum;
            private readonly bool _bitWidth;
            private readonly Queue<ISymbol> _holders = new Queue<ISymbol>();
            private readonly HashSet<ISymbol> _held = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            private readonly Dictionary<IOperation, SizeofVerdict> _measured = new Dictionary<IOperation, SizeofVerdict>(OperationReferenceComparer.Instance);
            private readonly Dictionary<ITypeSymbol, SizeofVerdict> _sequenceVerdicts = new Dictionary<ITypeSymbol, SizeofVerdict>(SymbolEqualityComparer.Default);
            private readonly Dictionary<ITypeSymbol, ITypeSymbol?> _elementTypes = new Dictionary<ITypeSymbol, ITypeSymbol?>(SymbolEqualityComparer.Default);

            public Reading(Compilation compilation, Unit unit, ITypeSymbol? written, bool bitWidth)
            {
                _compilation = compilation;
                _unit = unit;
                _enum = written;
                _bitWidth = bitWidth;
            }

            public int Steps { get; private set; }

            // Every end use of the size, through each constant, local and parameter that holds it, each entered once: one that counts
            // something else decides; all of them about the unit make it the source. A cycle of holders adds no use of its own.
            public SizeofVerdict Answer(IOperation value)
            {
                var ends = new List<SizeofVerdict>();
                Add(ends, Use(value));
                while (_holders.Count > 0)
                {
                    var holder = _holders.Dequeue();
                    Steps++;
                    foreach (var reference in References(holder))
                    {
                        Steps++;
                        if (reference.Parent is not ISimpleAssignmentOperation assignment || !ReferenceEquals(assignment.Target, reference))
                        {
                            Add(ends, Use(reference));
                        }
                    }
                }

                return ends.Contains(SizeofVerdict.Other) ? SizeofVerdict.Other
                    : ends.Count > 0 && ends.All(end => end == SizeofVerdict.Connected) ? SizeofVerdict.Connected
                    : SizeofVerdict.Unshown;
            }

            private static void Add(List<SizeofVerdict> ends, SizeofVerdict? end)
            {
                if (end is { } shown)
                {
                    ends.Add(shown);
                }
            }

            // Null when the use only hands the size to a holder, whose own uses answer.
            private SizeofVerdict? Hand(ISymbol holder)
            {
                if (_held.Add(holder.OriginalDefinition))
                {
                    _holders.Enqueue(holder.OriginalDefinition);
                }

                return null;
            }

            private SizeofVerdict? Use(IOperation value)
            {
                if (HoldsOpenSize(value))
                {
                    return SizeofVerdict.Connected;
                }

                bool scaled = HoldsScaling(value);
                var current = value;
                while (current.Parent is { } parent
                    && (parent is IConversionOperation or IParenthesizedOperation or IUnaryOperation or IRangeOperation
                        || (parent is IBinaryOperation arithmetic && IsFixed(arithmetic))))
                {
                    scaled |= IsScaling(parent);
                    current = parent;
                }

                return At(current, scaled, term: null);
            }

            private static bool IsScaling(IOperation operation) => IsScalingNode(operation);

            private static bool IsComparison(BinaryOperatorKind kind) =>
                kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan
                    or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;

            private static bool IsBitOperation(BinaryOperatorKind kind) =>
                kind is BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr
                    or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift;

            // A scaled size against a string's length may be the same quantity in another unit (two hex characters to a byte).
            private static SizeofVerdict Unscaled(SizeofVerdict verdict, bool scaled, IOperation other) =>
                scaled && verdict == SizeofVerdict.Other
                && ValidityTests.StripConversions(other) is IPropertyReferenceOperation { Instance.Type.SpecialType: SpecialType.System_String }
                    ? SizeofVerdict.Unshown
                    : verdict;

            // What the expression the size stands in shows; term is what a variable added to the size was found to count.
            private SizeofVerdict? At(IOperation current, bool scaled, SizeofVerdict? term)
            {
                switch (current.Parent)
                {
                    case IBinaryOperation binary:
                        var other = ReferenceEquals(binary.LeftOperand, current) ? binary.RightOperand : binary.LeftOperand;
                        if (IsComparison(binary.OperatorKind))
                        {
                            // One size compared with another is about sizes.
                            if (IsFixed(current) && IsFixed(other) && ContainsSize(other))
                            {
                                return SizeofVerdict.Connected;
                            }

                            var compared = term is { } counted && IsFixed(other) ? counted : Unscaled(Measure(other), scaled, other);
                            return compared == SizeofVerdict.Unshown && _bitWidth ? SizeofVerdict.Connected : compared;
                        }

                        if (IsBitOperation(binary.OperatorKind))
                        {
                            return SizeofVerdict.Connected;
                        }

                        if (IsScaling(binary))
                        {
                            // A number of elements times the size of one is a number of bytes.
                            return IsLengthOfThoseElements(other, current) || Measure(other) == SizeofVerdict.Connected
                                ? SizeofVerdict.Connected
                                : At(binary, scaled: true, term);
                        }

                        var beside = Measure(other);
                        return beside == SizeofVerdict.Connected ? beside : At(binary, scaled, beside);
                    case IRelationalPatternOperation or IConstantPatternOperation or INegatedPatternOperation or IBinaryPatternOperation:
                    // The size is one of the values the expression chooses among, or the same value as another type.
                    case IConditionalOperation choice when !ReferenceEquals(choice.Condition, current):
                    case ISwitchExpressionArmOperation arm when ReferenceEquals(arm.Value, current):
                    case ICoalesceOperation or IConversionOperation or IParenthesizedOperation:
                    case ISwitchExpressionOperation when current is ISwitchExpressionArmOperation:
                        return At(current.Parent, scaled, term);
                    case IIsPatternOperation test:
                        return Unscaled(Measure(test.Value), scaled, test.Value);
                    case IArgumentOperation argument:
                        return Passed(argument, scaled);
                    default:
                        return Into(current, term);
                }
            }

            // Where the value goes: what it makes or indexes, or the symbol or method it is kept in, whose own uses answer.
            private SizeofVerdict? Into(IOperation current, SizeofVerdict? term)
            {
                // What a variable added to the size counts already answers for the sum that is kept.
                bool open = term is null or SizeofVerdict.Unshown;
                switch (current.Parent)
                {
                    // One slot for each member of the enum.
                    case IArrayCreationOperation when _unit == Unit.Members:
                        return SizeofVerdict.Unshown;
                    case IArrayCreationOperation { Type: IArrayTypeSymbol array }:
                        return OfElement(array.ElementType);
                    case IArrayElementReferenceOperation element:
                        return OfSequence(element.ArrayReference.Type);
                    case IPropertyReferenceOperation { Property.IsIndexer: true } indexer:
                        return OfSequence(indexer.Instance?.Type);
                    case IFieldInitializerOperation initializer:
                        return Hand(initializer.InitializedFields[0]);
                    case IPropertyInitializerOperation initializer:
                        return Stored(initializer.InitializedProperties[0]);
                    case IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator }:
                        return Hand(declarator.Symbol);
                    case ISimpleAssignmentOperation assignment when open && ReferenceEquals(assignment.Value, current):
                        return Stored(Written(assignment.Target));
                    case IReturnOperation { Kind: OperationKind.Return } when open:
                        return Returned(current);
                    default:
                        // stackalloc has no operation of its own: the element type is written beside the size.
                        return current.Syntax.Parent is ArrayRankSpecifierSyntax { Parent: ArrayTypeSyntax { Parent: StackAllocArrayCreationExpressionSyntax } written }
                            && current.SemanticModel?.GetTypeInfo(written.ElementType).Type is { } stackElement
                                ? OfElement(stackElement)
                                : term ?? SizeofVerdict.Unshown;
                }
            }

            private static ISymbol? Written(IOperation target) =>
                target switch
                {
                    ILocalReferenceOperation local => local.Local,
                    IParameterReferenceOperation parameter => parameter.Parameter,
                    IFieldReferenceOperation field => field.Field,
                    IPropertyReferenceOperation property => property.Property,
                    _ => null,
                };

            // A member declared elsewhere, or one that another may stand in for, has uses this code doesn't show.
            private SizeofVerdict? Stored(ISymbol? holder) =>
                holder is ILocalSymbol or IParameterSymbol
                || (holder is IFieldSymbol or IPropertySymbol { IsVirtual: false, IsOverride: false, IsAbstract: false }
                    && holder.IsDeclaredIn(_compilation))
                    ? Hand(holder)
                    : SizeofVerdict.Unshown;

            // A returned size is used where the method is called, or where the property is read.
            private SizeofVerdict? Returned(IOperation value) =>
                value.SemanticModel?.GetEnclosingSymbol(value.Syntax.SpanStart) switch
                {
                    IMethodSymbol { MethodKind: MethodKind.PropertyGet, AssociatedSymbol: IPropertySymbol property } => Stored(property),
                    IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.LocalFunction, IsVirtual: false, IsOverride: false, IsAbstract: false } method
                        => Hand(method),
                    _ => SizeofVerdict.Unshown,
                };

            private bool IsLengthOfThoseElements(IOperation length, IOperation size)
            {
                var measured = ValidityTests.StripConversions(size) switch
                {
                    ISizeOfOperation written => written.TypeOperand,
                    IInvocationOperation { TargetMethod.TypeArguments: { Length: 1 } types } => types[0],
                    _ => null,
                };
                return measured is not null
                    && ValidityTests.StripConversions(length) is IPropertyReferenceOperation { Instance.Type: { } holder, Property: { Name: "Length" or "LongLength" or "Count" } property }
                    && IsDotNet(Declared(property).ContainingType)
                    && SymbolEqualityComparer.Default.Equals(holder is IArrayTypeSymbol array ? array.ElementType : ElementOf(holder), measured);
            }

            // The property an override stands for, so a .NET length is known by the symbol that declares it.
            private static IPropertySymbol Declared(IPropertySymbol property)
            {
                var declared = property;
                while (declared.OverriddenProperty is { } overridden)
                {
                    declared = overridden;
                }

                return declared;
            }

            private bool IsDotNet(INamedTypeSymbol owner) =>
                owner.SpecialType is SpecialType.System_Array or SpecialType.System_String || DotNetAssemblies.ShipsWithSdk(_compilation, owner);

            private SizeofVerdict OfElement(ITypeSymbol element) =>
                _unit == Unit.Bytes && element.SpecialType is SpecialType.System_Byte or SpecialType.System_SByte or SpecialType.System_Boolean
                    || (_unit == Unit.Characters && element.SpecialType == SpecialType.System_Char)
                    ? SizeofVerdict.Connected
                    : element is ITypeParameterSymbol ? SizeofVerdict.Unshown : SizeofVerdict.Other;

            private bool IsStream(ITypeSymbol? type)
            {
                for (var current = type; current is not null; current = current.BaseType)
                {
                    if (WellKnown.IsType(current, _compilation, "System.IO.Stream"))
                    {
                        return true;
                    }
                }

                return false;
            }

            // What a length or a position in the value counts.
            private SizeofVerdict OfSequence(ITypeSymbol? type)
            {
                if (type is null)
                {
                    return SizeofVerdict.Unshown;
                }

                if (_sequenceVerdicts.TryGetValue(type, out var cached))
                {
                    return cached;
                }

                var verdict = ComputeOfSequence(type);
                _sequenceVerdicts[type] = verdict;
                return verdict;
            }

            private SizeofVerdict ComputeOfSequence(ITypeSymbol type)
            {
                if (type.SpecialType == SpecialType.System_String || WellKnown.IsType(type, _compilation, "System.Text.StringBuilder"))
                {
                    return _unit == Unit.Characters ? SizeofVerdict.Connected : SizeofVerdict.Other;
                }

                if (type is IArrayTypeSymbol array)
                {
                    return OfElement(array.ElementType);
                }

                if (IsStream(type))
                {
                    return _unit == Unit.Bytes ? SizeofVerdict.Connected : SizeofVerdict.Other;
                }

                if (type is INamedTypeSymbol { TypeArguments.Length: 1 } span
                    && WellKnown.IsType(span, _compilation, "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1"))
                {
                    return OfElement(span.TypeArguments[0]);
                }

                return ElementOf(type) is { } element ? OfElement(element) : SizeofVerdict.Unshown;
            }

            private ITypeSymbol? ElementOf(ITypeSymbol? type)
            {
                if (type is null)
                {
                    return null;
                }

                if (_elementTypes.TryGetValue(type, out var cached))
                {
                    return cached;
                }

                var element = FindEnumerableElement(type);
                _elementTypes[type] = element;
                return element;
            }

            private static ITypeSymbol? FindEnumerableElement(ITypeSymbol type)
            {
                foreach (var iface in type.AllInterfaces)
                {
                    if (iface.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T)
                    {
                        return iface.TypeArguments[0];
                    }
                }

                return type is INamedTypeSymbol named
                    && named.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T
                        ? named.TypeArguments[0]
                        : null;
            }

            private static (IMethodSymbol? Method, IOperation? Receiver, List<IOperation> Others) CallOf(IArgumentOperation argument)
            {
                var (method, instance, arguments) = argument.Parent switch
                {
                    IInvocationOperation call => (call.TargetMethod, call.Instance, call.Arguments),
                    IObjectCreationOperation creation => (creation.Constructor, null, creation.Arguments),
                    _ => (null, null, ImmutableArray<IArgumentOperation>.Empty),
                };
                var others = arguments.Where(one => !ReferenceEquals(one, argument)).Select(one => one.Value).ToList();
                return (method, instance ?? (method is { IsExtensionMethod: true } ? arguments[0].Value : null), others);
            }

            private static ITypeSymbol? Unconverted(IOperation? value) =>
                value is IConversionOperation converted ? converted.Operand.Type : value?.Type;

            // A .NET method that takes a number of bytes, or a position among them; null when this is none.
            private SizeofVerdict? ByteApi(IArgumentOperation argument)
            {
                var (method, receiver, others) = CallOf(argument);
                if (method is null || method.IsDeclaredIn(_compilation))
                {
                    return null;
                }

                if (_unit == Unit.Bytes
                    && ((WellKnown.IsType(method.ContainingType, _compilation, "System.Runtime.InteropServices.Marshal")
                            && method.Name is "AllocHGlobal" or "AllocCoTaskMem" or "ReAllocHGlobal" or "ReAllocCoTaskMem")
                        || (WellKnown.IsType(method.ContainingType, _compilation, "System.Runtime.InteropServices.NativeMemory")
                            && method.Name is "Alloc" or "AllocZeroed" or "AlignedAlloc" or "Realloc" or "AlignedRealloc")))
                {
                    return SizeofVerdict.Connected;
                }

                if (_unit == Unit.Bytes && IsByteOffset(method, argument))
                {
                    return SizeofVerdict.Connected;
                }

                if (WellKnown.IsType(method.ContainingType, _compilation, "System.String", "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1",
                        "System.ReadOnlyMemory`1", "System.MemoryExtensions", "System.ArraySegment`1", "System.Text.StringBuilder")
                    && method.Name is "Slice" or "AsSpan" or "AsMemory" or "Substring" or "Remove")
                {
                    return OfSequence(Unconverted(receiver));
                }

                return others.Append(receiver).Any(one => one is not null && OfSequence(Unconverted(one)) == SizeofVerdict.Connected)
                    ? SizeofVerdict.Connected
                    : null;
            }

            // The position given to a .NET method that reads, writes or steps memory by bytes: its second parameter.
            private bool IsByteOffset(IMethodSymbol method, IArgumentOperation argument) =>
                argument.Parameter is { Ordinal: 1 }
                && ((WellKnown.IsType(method.ContainingType, _compilation, "System.Runtime.InteropServices.Marshal")
                        && method.Name is "ReadByte" or "ReadInt16" or "ReadInt32" or "ReadInt64" or "ReadIntPtr"
                            or "WriteByte" or "WriteInt16" or "WriteInt32" or "WriteInt64" or "WriteIntPtr")
                    || (WellKnown.IsType(method.ContainingType, _compilation, "System.Runtime.CompilerServices.Unsafe")
                        && (method.Name is "AddByteOffset"
                            || (method.Name is "Add" && method.TypeArguments.All(one => one.SpecialType == SpecialType.System_Byte)))));

            private SizeofVerdict? Passed(IArgumentOperation argument, bool scaled)
            {
                if (argument.Parent is IPropertyReferenceOperation { Property.IsIndexer: true } indexer)
                {
                    return OfSequence(indexer.Instance?.Type);
                }

                var (method, _, others) = CallOf(argument);
                if (method is null)
                {
                    return SizeofVerdict.Unshown;
                }

                if (WellKnown.IsType(method.ContainingType, _compilation, "System.Linq.Enumerable", "System.Linq.Queryable")
                    && method.Name is "Take" or "Skip" or "TakeLast" or "SkipLast" or "Chunk")
                {
                    return argument.Parent is IInvocationOperation { Arguments: { Length: > 0 } arguments }
                        ? OfSequence(Unconverted(arguments[0].Value))
                        : SizeofVerdict.Unshown;
                }

                if (WellKnown.IsType(method.ContainingType, _compilation, "System.Math") && method.Name is "Min" or "Max" or "Clamp")
                {
                    var measured = others.Where(one => !IsFixed(one)).Select(Measure).ToList();
                    if (measured.Contains(SizeofVerdict.Connected))
                    {
                        return SizeofVerdict.Connected;
                    }

                    if (measured.Contains(SizeofVerdict.Other))
                    {
                        return SizeofVerdict.Other;
                    }

                    // Nothing beside the size says what is clamped: what is done with the result does.
                    return argument.Parent is IInvocationOperation clamped ? At(clamped, scaled, term: null) : SizeofVerdict.Unshown;
                }

                if (!method.DeclarationsIn(_compilation).IsEmpty && argument.Parameter is { } parameter)
                {
                    return Hand(parameter);
                }

                return ByteApi(argument) ?? SizeofVerdict.Unshown;
            }

            // What the value on the other side of the bound counts. Everything it is made of and stored in is looked at once.
            private SizeofVerdict Measure(IOperation value)
            {
                if (_measured.TryGetValue(value, out var cached))
                {
                    return cached;
                }

                var verdict = ComputeMeasure(value);
                _measured[value] = verdict;
                return verdict;
            }

            private SizeofVerdict ComputeMeasure(IOperation value)
            {
                var found = new Count();
                found.Values.Enqueue(value);
                while (found.Values.Count > 0 || found.Symbols.Count > 0)
                {
                    Steps++;
                    if (found.Values.Count > 0)
                    {
                        Read(found.Values.Dequeue(), found);
                        continue;
                    }

                    var symbol = found.Symbols.Dequeue();
                    foreach (var reference in References(symbol))
                    {
                        Steps++;
                        ReadUse(symbol, reference, found);
                    }

                    if (symbol is ILocalSymbol && symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax()
                            is VariableDeclaratorSyntax { Initializer.Value: { } initial }
                        && CompilationModels.Of(_compilation, initial.SyntaxTree).GetOperation(initial) is { } start && !IsFixed(start))
                    {
                        found.Values.Enqueue(start);
                    }
                }

                return found.Unit ? SizeofVerdict.Connected
                    : found.Elements || (found.Stepped && (_unit == Unit.Members || !found.Unknown)) ? SizeofVerdict.Other
                    : SizeofVerdict.Unshown;
            }

            // What one value says it counts; a size in it says nothing by itself.
            private void Read(IOperation value, Count found)
            {
                switch (ValidityTests.StripConversions(value))
                {
                    case IParenthesizedOperation parenthesized:
                        found.Values.Enqueue(parenthesized.Operand);
                        break;
                    case IPropertyReferenceOperation { Instance: { } instance, Property: { Name: "Length" or "LongLength" or "Count" or "Position" } property }:
                        var owner = Declared(property).ContainingType;
                        if (!IsDotNet(owner))
                        {
                            found.Unknown = true;
                        }
                        else if (WellKnown.IsType(owner, _compilation, "System.IO.FileInfo") || IsStream(owner))
                        {
                            found.Take(_unit == Unit.Bytes ? SizeofVerdict.Connected : SizeofVerdict.Other);
                        }
                        else
                        {
                            found.Take(string.Equals(property.Name, "Position", StringComparison.Ordinal) ? SizeofVerdict.Unshown : OfSequence(instance.Type));
                        }

                        break;
                    case IInvocationOperation { TargetMethod: { Name: "Count" or "LongCount" } method, Arguments: { Length: > 0 } arguments }
                        when WellKnown.IsType(method.ContainingType, _compilation, "System.Linq.Enumerable", "System.Linq.Queryable"):
                        found.Take(OfSequence(Unconverted(arguments[0].Value)));
                        break;
                    case IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum:
                        if (IsFixed(sum.RightOperand))
                        {
                            found.Values.Enqueue(sum.LeftOperand);
                        }
                        else if (IsFixed(sum.LeftOperand))
                        {
                            found.Values.Enqueue(sum.RightOperand);
                        }
                        else
                        {
                            found.Unknown = true;
                        }

                        break;
                    case IConversionOperation or ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation when
                        _enum is not null && value is IConversionOperation cast && SymbolEqualityComparer.Default.Equals(cast.Operand.Type, _enum):
                        // The same enum as a number on the other side: a position among its members.
                        found.Unit = true;
                        break;
                    case ILocalReferenceOperation local:
                        found.Follow(local.Local);
                        break;
                    case IParameterReferenceOperation parameter:
                        found.Follow(parameter.Parameter);
                        break;
                    case IFieldReferenceOperation field:
                        found.Follow(field.Field);
                        break;
                    default:
                        found.Unknown = true;
                        break;
                }
            }

            // One use of a value that is compared with the size: it shows bytes (a shift, a mask, an index among bytes), a number of
            // elements, a step of a counter, or nothing.
            private void ReadUse(ISymbol symbol, IOperation reference, Count found)
            {
                var current = reference;
                bool offset = false;
                while (current.Parent is { } parent
                    && (parent is IConversionOperation or IParenthesizedOperation
                        || (parent is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } sum
                            && IsFixed(ReferenceEquals(sum.LeftOperand, current) ? sum.RightOperand : sum.LeftOperand))))
                {
                    offset |= parent is IBinaryOperation;
                    current = parent;
                }

                ReadUseParent(current, offset, found);
            }

            private void ReadUseParent(IOperation current, bool offset, Count found)
            {
                switch (current.Parent)
                {
                    case IBinaryOperation binary when IsBitOperation(binary.OperatorKind)
                        || (IsScaling(binary) && binary.Parent is IBinaryOperation outer && IsBitOperation(outer.OperatorKind)):
                        found.Unit = true;
                        break;
                    case IArrayElementReferenceOperation element:
                        found.Take(OfSequence(element.ArrayReference.Type));
                        break;
                    case IPropertyReferenceOperation { Property.IsIndexer: true } indexer
                        when SymbolEqualityComparer.Default.Equals(ElementOf(indexer.Instance?.Type), indexer.Type) || OfSequence(indexer.Instance?.Type) == SizeofVerdict.Connected:
                        found.Take(OfSequence(indexer.Instance?.Type));
                        break;
                    case IBinaryOperation comparison when IsComparison(comparison.OperatorKind):
                        // Compared with the size of a type parameter, the value counts bytes or bits.
                        found.Unit |= HoldsOpenSize(ReferenceEquals(comparison.LeftOperand, current) ? comparison.RightOperand : comparison.LeftOperand);
                        break;
                    case IRelationalPatternOperation or IIsPatternOperation or IReturnOperation:
                        break;
                    case IIncrementOrDecrementOperation:
                        found.Stepped = true;
                        break;
                    case ICompoundAssignmentOperation compound when ReferenceEquals(compound.Target, current) && IsFixed(compound.Value):
                        found.Stepped = true;
                        break;
                    case IArgumentOperation argument:
                        ReadArgumentUse(argument, offset, found);
                        break;
                    case ISimpleAssignmentOperation assignment when ReferenceEquals(assignment.Target, current):
                        if (!IsFixed(assignment.Value))
                        {
                            found.Values.Enqueue(assignment.Value);
                        }

                        break;
                    default:
                        found.Unknown = true;
                        break;
                }
            }

            private void ReadArgumentUse(IArgumentOperation argument, bool offset, Count found)
            {
                if (argument.Parent is IPropertyReferenceOperation { Property.IsIndexer: true } indexer)
                {
                    if (SymbolEqualityComparer.Default.Equals(ElementOf(indexer.Instance?.Type), indexer.Type)
                        || OfSequence(indexer.Instance?.Type) == SizeofVerdict.Connected)
                    {
                        found.Take(OfSequence(indexer.Instance?.Type));
                    }
                    else
                    {
                        found.Unknown = true;
                    }

                    return;
                }

                if (ByteApi(argument) == SizeofVerdict.Connected)
                {
                    found.Unit = true;
                }
                else if (argument.Parameter is { } passed && !passed.DeclarationsIn(_compilation).IsEmpty)
                {
                    found.Stepped |= offset;
                    found.Follow(passed);
                }

                // A call whose code isn't here shows nothing: handing a value on doesn't make it a count of bytes.
            }

            private IEnumerable<IOperation> References(ISymbol symbol)
            {
                foreach (var name in SymbolReads.ReferencesTo(_compilation, symbol))
                {
                    SyntaxNode node = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access
                        : name.Parent is MemberBindingExpressionSyntax binding ? binding
                        : name;
                    if (symbol is IMethodSymbol && node.Parent is InvocationExpressionSyntax called && called.Expression == node)
                    {
                        node = called;
                    }

                    var operation = CompilationModels.Of(_compilation, name.SyntaxTree).GetOperation(node);
                    if (operation is ILocalReferenceOperation or IParameterReferenceOperation or IFieldReferenceOperation
                        or IPropertyReferenceOperation or IMethodReferenceOperation or IInvocationOperation)
                    {
                        yield return operation;
                    }
                }
            }

            private sealed class Count
            {
                private readonly HashSet<ISymbol> _entered = new HashSet<ISymbol>(SymbolEqualityComparer.Default);

                public Queue<IOperation> Values { get; } = new Queue<IOperation>();

                public Queue<ISymbol> Symbols { get; } = new Queue<ISymbol>();

                public bool Unit { get; set; }

                public bool Elements { get; set; }

                public bool Stepped { get; set; }

                public bool Unknown { get; set; }

                public void Follow(ISymbol symbol)
                {
                    if (_entered.Add(symbol.OriginalDefinition))
                    {
                        Symbols.Enqueue(symbol.OriginalDefinition);
                    }
                }

                public void Take(SizeofVerdict verdict)
                {
                    Unit |= verdict == SizeofVerdict.Connected;
                    Elements |= verdict == SizeofVerdict.Other;
                    Unknown |= verdict == SizeofVerdict.Unshown;
                }
            }
        }
    }
}
