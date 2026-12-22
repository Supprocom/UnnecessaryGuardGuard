using System;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FlowAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>The key of a value the engine tracks.</summary>
    internal sealed class TrackedValue : IEquatable<TrackedValue>
    {
        private static readonly ConditionalWeakTable<IPropertySymbol, StrongBox<IFieldSymbol?>> BackingFields = new();
        private static readonly ConditionalWeakTable<IPropertySymbol, StrongBox<bool>> AutoPropertyFlags = new();

        private readonly int _hash;
        private object? _slotDomain;
        private int _slot;

        private TrackedValue(TrackedKind kind, ISymbol symbol, ITypeSymbol type)
        {
            Kind = kind;
            Symbol = symbol;
            Type = type;
            _hash = ComputeHash(kind, symbol, default, null, null, null);
        }

        private TrackedValue(TrackedValue array, TrackedValue index, ITypeSymbol? type)
        {
            Kind = TrackedKind.Element;
            Array = array;
            Index = index;
            Type = type;
            _hash = ComputeHash(TrackedKind.Element, null, default, array, null, index);
        }

        private TrackedValue(TrackedValue instance, IPropertySymbol property)
        {
            Kind = TrackedKind.Member;
            Symbol = property;
            Instance = instance;
            Type = property.Type;
            _hash = ComputeHash(TrackedKind.Member, property, default, null, instance, null);
        }

        private TrackedValue(TrackedValue instance, IFieldSymbol field)
        {
            Kind = TrackedKind.Member;
            Symbol = field;
            Instance = instance;
            Type = field.Type;
            _hash = ComputeHash(TrackedKind.Member, field, default, null, instance, null);
        }

        private TrackedValue(CaptureId capture, ITypeSymbol? type)
        {
            Kind = TrackedKind.Capture;
            Capture = capture;
            Type = type;
            _hash = ComputeHash(TrackedKind.Capture, null, capture, null, null, null);
        }

        /// <summary>What the key stands for.</summary>
        public TrackedKind Kind { get; }

        /// <summary>The local, parameter or field; null for elements and captures.</summary>
        public ISymbol? Symbol { get; }

        /// <summary>The array of an element key.</summary>
        public TrackedValue? Array { get; }

        /// <summary>The index of an element key.</summary>
        public TrackedValue? Index { get; }

        /// <summary>The local or parameter a member key reads the property of.</summary>
        public TrackedValue? Instance { get; }

        /// <summary>The capture ID of a capture key.</summary>
        public CaptureId Capture { get; }

        /// <summary>The declared type of the value.</summary>
        public ITypeSymbol? Type { get; }

        internal bool TryGetCachedSlot(object domain, out int slot)
        {
            if (ReferenceEquals(_slotDomain, domain))
            {
                slot = _slot;
                return true;
            }

            slot = 0;
            return false;
        }

        internal void CacheSlot(object domain, int slot)
        {
            _slotDomain = domain;
            _slot = slot;
        }

        /// <summary>True for values a call, <c>lock</c> or <c>await</c> can change: mutable fields and elements.</summary>
        public bool IsNonLocal =>
            Kind == TrackedKind.Element || (Kind == TrackedKind.Field && Symbol is IFieldSymbol { IsReadOnly: false } mutable && !IsBackingOfWriteOnceProperty(mutable));

        /// <summary>The compiler-generated backing field of a get-only or init-only auto-property, or null.</summary>
        public static IFieldSymbol? BackingFieldOf(IPropertySymbol property)
        {
            if (property.GetMethod is null || (property.SetMethod is { IsInitOnly: false }) || property.IsAbstract || property.IsVirtual || property.IsOverride)
            {
                return null;
            }

            return BackingFields.GetValue(property, static p => new StrongBox<IFieldSymbol?>(FindAssociatedField(p))).Value;
        }

        /// <summary>True when <paramref name="property"/> has a compiler-generated associated backing field on its containing type.</summary>
        public static bool HasAssociatedBackingField(IPropertySymbol property) =>
            AutoPropertyFlags.GetValue(property.OriginalDefinition, static p => new StrongBox<bool>(FindAssociatedField(p) is not null)).Value;

        private static IFieldSymbol? FindAssociatedField(IPropertySymbol property)
        {
            foreach (ISymbol member in property.ContainingType.GetMembers())
            {
                if (member is IFieldSymbol field && SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property))
                {
                    return field;
                }
            }

            return null;
        }

        private static bool IsBackingOfWriteOnceProperty(IFieldSymbol field) =>
            field.AssociatedSymbol is IPropertySymbol { SetMethod.IsInitOnly: true };

        /// <summary>A key for a local.</summary>
        public static TrackedValue ForLocal(ILocalSymbol local) => new(TrackedKind.Local, local, local.Type);

        /// <summary>A key for a parameter.</summary>
        public static TrackedValue ForParameter(IParameterSymbol parameter) => new(TrackedKind.Parameter, parameter, parameter.Type);

        /// <summary>A key for a field.</summary>
        public static TrackedValue ForField(IFieldSymbol field) => new(TrackedKind.Field, field, field.Type);

        /// <summary>A key for <c>array[index]</c>.</summary>
        public static TrackedValue ForElement(TrackedValue array, TrackedValue index, ITypeSymbol? elementType) => new(array, index, elementType);

        /// <summary>A key for the get-only or init-only auto-property of a local or parameter key.</summary>
        public static TrackedValue ForMember(TrackedValue instance, IPropertySymbol property) => new(instance, property.OriginalDefinition);

        /// <summary>A key for the readonly field of a struct a local holds.</summary>
        public static TrackedValue ForMember(TrackedValue instance, IFieldSymbol field) => new(instance, field.OriginalDefinition);

        /// <summary>A key for a flow capture.</summary>
        public static TrackedValue ForCapture(CaptureId id, ITypeSymbol? type) => new(id, type);

        /// <summary>True when this is an element key built on <paramref name="other"/>.</summary>
        public bool DependsOn(TrackedValue other) =>
            (Array is not null && Array.Equals(other)) || (Index is not null && Index.Equals(other)) || (Instance is not null && Instance.Equals(other));

        /// <inheritdoc />
        public bool Equals(TrackedValue? other)
        {
            if (other is null)
            {
                return false;
            }

            if (ReferenceEquals(this, other))
            {
                return true;
            }

            return _hash == other._hash
                && Kind == other.Kind
                && Capture.Equals(other.Capture)
                && SymbolEqualityComparer.Default.Equals(Symbol, other.Symbol)
                && Equals(Array, other.Array)
                && Equals(Index, other.Index)
                && Equals(Instance, other.Instance);
        }

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is TrackedValue other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode() => _hash;

        private static int ComputeHash(
            TrackedKind kind,
            ISymbol? symbol,
            CaptureId capture,
            TrackedValue? array,
            TrackedValue? instance,
            TrackedValue? index)
        {
            unchecked
            {
                int hash = (int)kind;
                hash = (hash * 31) + (symbol is null ? 0 : SymbolEqualityComparer.Default.GetHashCode(symbol));
                hash = (hash * 31) + capture.GetHashCode();
                hash = (hash * 31) + (array is null ? 0 : array._hash);
                hash = (hash * 31) + (instance is null ? 0 : instance._hash);
                return (hash * 31) + (index is null ? 0 : index._hash);
            }
        }

        /// <inheritdoc />
        public override string ToString() =>
            Kind switch
            {
                TrackedKind.Element => Array + "[" + Index + "]",
                TrackedKind.Capture => "capture",
                TrackedKind.Member => Instance + "." + Symbol?.Name,
                TrackedKind.Local or TrackedKind.Parameter or TrackedKind.Field => Symbol?.Name ?? "?",
                _ => throw new System.Diagnostics.UnreachableException("A TrackedKind member has no branch here."),
            };
    }
}
