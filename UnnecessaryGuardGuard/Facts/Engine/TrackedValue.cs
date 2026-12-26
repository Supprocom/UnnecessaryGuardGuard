using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Analysis;
using Microsoft.CodeAnalysis.FlowAnalysis;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>The key of a value the engine tracks.</summary>
    internal sealed class TrackedValue : IEquatable<TrackedValue>
    {
        private static readonly ConditionalWeakTable<IPropertySymbol, Held> BackingFields = new();

        private readonly int _hash;
        // A kept key is read by every thread that reads the states that hold it, and more than one context may number it. The domain
        // and its slot are one object, so that a reader never gets one domain's answer with another's number.
        private volatile CachedNumber? _cached;

        private TrackedValue(TrackedKind kind, ISymbol symbol, ITypeSymbol type)
        {
            Kind = kind;
            Symbol = symbol;
            Type = type;
            IsWriteOncePropertyOrBacking = kind == TrackedKind.Field
                && symbol is IFieldSymbol { AssociatedSymbol: IPropertySymbol } backing
                && (backing.IsReadOnly || IsBackingOfWriteOnceProperty(backing));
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
            IsWriteOncePropertyOrBacking = true;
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
            var cached = _cached;
            if (cached is not null && ReferenceEquals(cached.Domain, domain))
            {
                slot = cached.Slot;
                return true;
            }

            slot = 0;
            return false;
        }

        internal void CacheSlot(object domain, int slot) => _cached = new CachedNumber(domain, slot);

        private sealed class CachedNumber
        {
            public CachedNumber(object domain, int slot)
            {
                Domain = domain;
                Slot = slot;
            }

            public object Domain { get; }

            public int Slot { get; }
        }

        /// <summary>True for values a call, <c>lock</c> or <c>await</c> can change: mutable fields and elements.</summary>
        public bool IsNonLocal =>
            Kind == TrackedKind.Element || (Kind == TrackedKind.Field && Symbol is IFieldSymbol { IsReadOnly: false } mutable && !IsBackingOfWriteOnceProperty(mutable));

        /// <summary>True for a property member key or the backing field of a get-only or init-only property.</summary>
        public bool IsWriteOncePropertyOrBacking { get; }

        /// <summary>
        /// The backing field a get-only or init-only property's value is: null when an accessor does more than hand the field out
        /// or store into it.
        /// </summary>
        public static IFieldSymbol? BackingFieldOf(IPropertySymbol property, Compilation compilation)
        {
            if (property.GetMethod is null || (property.SetMethod is { IsInitOnly: false }) || property.IsAbstract || property.IsVirtual || property.IsOverride)
            {
                return null;
            }

            Held held = HeldBy(property, compilation);
            return held.HandsOut && held.Stores ? held.Field : null;
        }

        /// <summary>The backing field a write of the property may write, whatever its accessors do with it.</summary>
        public static IFieldSymbol? WrittenFieldOf(IPropertySymbol property, Compilation compilation) => HeldBy(property, compilation).Field;

        /// <summary>True when the getter only returns the backing field.</summary>
        public static bool HandsOutItsField(IPropertySymbol property, Compilation compilation) => HeldBy(property.OriginalDefinition, compilation).HandsOut;

        /// <summary>True when a write through the setter, if there is one, stores the value in the backing field and does nothing else.</summary>
        public static bool StoresInItsField(IPropertySymbol property, Compilation compilation) => HeldBy(property.OriginalDefinition, compilation).Stores;

        private static Held HeldBy(IPropertySymbol property, Compilation compilation) =>
            property.IsDeclaredIn(compilation) ? BackingFields.GetValue(property, static p => Read(p)) : Unread;

        private static readonly Held Unread = new(null, handsOut: false, stores: false);

        private static Held Read(IPropertySymbol property)
        {
            IFieldSymbol? field = FindAssociatedField(property);
            if (field is null)
            {
                return new Held(null, handsOut: false, stores: false);
            }

            // Anything but a property declaration (a record's positional parameter) has generated accessors only.
            PropertyDeclarationSyntax? declaration = (property.OriginalDefinition.PartialImplementationPart ?? property.OriginalDefinition)
                .DeclaringSyntaxReferences.Select(static reference => reference.GetSyntax()).OfType<PropertyDeclarationSyntax>().FirstOrDefault();
            if (declaration is null)
            {
                return new Held(field, handsOut: true, stores: true);
            }

            if (declaration.ExpressionBody is { } arrow)
            {
                return new Held(field, IsFieldKeyword(arrow.Expression), stores: true);
            }

            bool handsOut = true;
            bool stores = true;
            foreach (AccessorDeclarationSyntax accessor in declaration.AccessorList?.Accessors ?? default)
            {
                bool generated = accessor.Body is null && accessor.ExpressionBody is null;
                if (accessor.IsKind(SyntaxKind.GetAccessorDeclaration))
                {
                    handsOut = generated || IsFieldKeyword(accessor.ExpressionBody?.Expression) || EndsByHandingOutTheField(accessor.Body);
                }
                else
                {
                    stores = generated;
                }
            }

            return new Held(field, handsOut, stores);
        }

        // The block's one return is its last statement and hands out the field, and nothing before it can write the field: no call, no
        // assignment or step, no member of another object. Creating what is thrown is no write.
        private static bool EndsByHandingOutTheField(BlockSyntax? body) =>
            body?.Statements.LastOrDefault() is ReturnStatementSyntax last
            && IsFieldKeyword(last.Expression)
            && body.Statements.TakeWhile(statement => statement != last).All(static statement => !statement.DescendantNodesAndSelf().Any(static node =>
                node is ReturnStatementSyntax or AssignmentExpressionSyntax or InvocationExpressionSyntax or MemberAccessExpressionSyntax or RefExpressionSyntax
                || (node is BaseObjectCreationExpressionSyntax && node.Parent is not ThrowStatementSyntax)
                || node.IsKind(SyntaxKind.PreIncrementExpression) || node.IsKind(SyntaxKind.PostIncrementExpression)
                || node.IsKind(SyntaxKind.PreDecrementExpression) || node.IsKind(SyntaxKind.PostDecrementExpression)));

        private static bool IsFieldKeyword(ExpressionSyntax? expression)
        {
            while (expression is ParenthesizedExpressionSyntax or PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression })
            {
                expression = expression is ParenthesizedExpressionSyntax wrapped ? wrapped.Expression : ((PostfixUnaryExpressionSyntax)expression).Operand;
            }

            return expression is FieldExpressionSyntax;
        }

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

        private sealed class Held
        {
            public Held(IFieldSymbol? field, bool handsOut, bool stores)
            {
                Field = field;
                HandsOut = handsOut;
                Stores = stores;
            }

            public IFieldSymbol? Field { get; }

            public bool HandsOut { get; }

            public bool Stores { get; }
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
