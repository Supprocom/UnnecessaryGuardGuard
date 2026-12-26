using System;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>
    /// The contract attributes on one member (spec section 18), matched by full name: <c>Finite</c>, <c>InRange</c>,
    /// <c>NotEmpty</c> and <c>PropagatesNonFinite</c>. On a float or a number a claim is about the value; on an array,
    /// span or list of numbers, <c>Finite</c> and <c>InRange</c> are about every element.
    /// </summary>
    internal sealed class Contract
    {
        private const string Namespace = "UnnecessaryGuardGuard.";

        // The sequence types of the core library that hold elements of their one type argument, by metadata name.
        private static readonly string[] SequenceTypes =
        {
            "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1",
            "System.Collections.Generic.IReadOnlyList`1", "System.Collections.Generic.IList`1", "System.Collections.Generic.List`1",
            "System.Collections.Generic.IEnumerable`1", "System.Collections.Generic.ICollection`1", "System.Collections.Generic.IReadOnlyCollection`1",
        };

        private Contract(bool finite, double? minimum, double? maximum, bool notEmpty, bool propagatesNonFinite)
        {
            Finite = finite;
            Minimum = minimum;
            Maximum = maximum;
            NotEmpty = notEmpty;
            PropagatesNonFinite = propagatesNonFinite;
        }

        public bool Finite { get; }

        /// <summary>The lower end of an <c>InRange</c>, or null when there is none.</summary>
        public double? Minimum { get; }

        public double? Maximum { get; }

        public bool NotEmpty { get; }

        public bool PropagatesNonFinite { get; }

        public bool HasRange => Minimum is not null && Maximum is not null;

        /// <summary>True when a value that meets this contract meets <paramref name="other"/>.</summary>
        public bool IsAtLeastAsTightAs(Contract other) =>
            (!other.NotEmpty || NotEmpty)
            && (!other.Finite || Finite || HasRange)
            && (!other.HasRange || (HasRange && Minimum >= other.Minimum && Maximum <= other.Maximum));

        /// <summary>True when the member has a claim about its value or its elements (not <c>PropagatesNonFinite</c>).</summary>
        public bool HasClaim => Finite || HasRange || NotEmpty;

        /// <summary>
        /// True when any of the four contract attributes exists in <paramref name="compilation"/> or its referenced assemblies.
        /// </summary>
        public static bool ExistsIn(Compilation compilation) =>
            Searched.GetValue(compilation, static key => new System.Runtime.CompilerServices.StrongBox<bool>(Search(key))).Value;

        // Asked for by more than one holder of the compilation; each lookup goes through every reference.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Runtime.CompilerServices.StrongBox<bool>> Searched = new();

        private static bool Search(Compilation compilation) =>
            !compilation.GetTypesByMetadataName(Namespace + "FiniteAttribute").IsEmpty
            || !compilation.GetTypesByMetadataName(Namespace + "InRangeAttribute").IsEmpty
            || !compilation.GetTypesByMetadataName(Namespace + "NotEmptyAttribute").IsEmpty
            || !compilation.GetTypesByMetadataName(Namespace + "PropagatesNonFiniteAttribute").IsEmpty;

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ISymbol, System.Runtime.CompilerServices.StrongBox<Contract?>> CachedContracts = new();

        /// <summary>The contract on a parameter, a return value (the method), a field or a property; null when there is none.</summary>
        public static Contract? Of(ISymbol? target) =>
            target is null
                ? null
                : CachedContracts.GetValue(target, static s => new System.Runtime.CompilerServices.StrongBox<Contract?>(ReadContract(s))).Value;

        private static Contract? ReadContract(ISymbol target)
        {
            var attributes = target is IMethodSymbol method ? method.GetReturnTypeAttributes() : target.GetAttributes();
            if (attributes.IsEmpty)
            {
                return null;
            }

            var finite = false;
            var notEmpty = false;
            var propagates = false;
            double? minimum = null;
            double? maximum = null;
            foreach (var attribute in attributes)
            {
                if (attribute.AttributeClass is { ContainingNamespace: { Name: "UnnecessaryGuardGuard", ContainingNamespace.IsGlobalNamespace: true }, Name: var attrName })
                {
                    // UGG override: UGG7001
                    // Why: the source of the 2 is the signature of `UnnecessaryGuardGuard.InRangeAttribute(double minimum, double maximum)`, which takes the lower and upper bounds as its two constructor arguments.
                    switch (attrName)
                    {
                        case "FiniteAttribute":
                            finite = true;
                            break;
                        case "NotEmptyAttribute":
                            notEmpty = true;
                            break;
                        case "PropagatesNonFiniteAttribute":
                            propagates = true;
                            break;
                        case "InRangeAttribute" when attribute.ConstructorArguments is [var lowArgument, var highArgument]:
                            minimum = ConstantReads.DoubleOf(lowArgument);
                            maximum = ConstantReads.DoubleOf(highArgument);
                            break;
                        default:
                            break;
                    }
                }
            }

            return finite || notEmpty || propagates || minimum is not null || maximum is not null
                ? new Contract(finite, minimum, maximum, notEmpty, propagates)
                : null;
        }

        /// <summary>The element type of an array, span or list of numbers; null for any other type.</summary>
        public static ITypeSymbol? ElementTypeOf(ITypeSymbol? type)
        {
            // UGG override: UGG7001
            // Why: the source of the 1 is the generic arity of the sequence types (List<T>, IEnumerable<T>, ImmutableArray<T>): one type argument, the element type; the count is TypeArguments of the type.
            switch (type)
            {
                case IArrayTypeSymbol { IsSZArray: true } array:
                    return array.ElementType;
                case INamedTypeSymbol { TypeArguments: [_] } named when WellKnown.IsLibraryType(named, SequenceTypes):
                    return named.TypeArguments[0];
                case INamedTypeSymbol { TypeArguments: [_] } immutable when WellKnown.IsLibraryType(immutable, "System.Collections.Immutable.ImmutableArray`1"):
                    return immutable.TypeArguments[0];
                default:
                    return null;
            }
        }

        /// <summary>True when <c>Finite</c> or <c>InRange</c> speaks about the elements of a value of this type.</summary>
        public bool ClaimsElements(ITypeSymbol type) => (Finite || HasRange) && ElementTypeOf(type) is { } element && FactTypes.FamilyOf(element) != FactFamily.Other;

        /// <summary>True when <c>Finite</c> or <c>InRange</c> speaks about the value itself.</summary>
        public bool ClaimsValue(ITypeSymbol type) => (Finite || HasRange) && ElementTypeOf(type) is null && FactTypes.FamilyOf(type) != FactFamily.Other;

        /// <summary>What the contract says about the value: the facts it gives a reader.</summary>
        public ValueFact FactOfValue(ITypeSymbol type)
        {
            var fact = ValueFact.Top;
            if (NotEmpty)
            {
                fact = fact.WithLength(Interval.AtLeast(1));
            }

            return ClaimsValue(type) ? fact.Meet(NumberFact(type)) : fact;
        }

        /// <summary>What the contract says about every element; null when it says nothing about elements.</summary>
        public ValueFact? ElementFact(ITypeSymbol type) =>
            ClaimsElements(type) && ElementTypeOf(type) is { } element ? NumberFact(element) : null;

        /// <summary>True when the fact of the value proves the contract's claim about the value (<c>NotEmpty</c>, or a number's range).</summary>
        public bool ValueProven(ITypeSymbol type, ValueFact fact)
        {
            if (NotEmpty && !(fact.Length.Lo is > 0))
            {
                return false;
            }

            return !ClaimsValue(type) || NumberProven(type, fact);
        }

        /// <summary>True when the fact of an element proves the contract's claim about elements.</summary>
        public bool ElementProven(ITypeSymbol elementType, ValueFact element) => NumberProven(elementType, element);

        /// <summary>The fact of the zero every new element holds.</summary>
        public static ValueFact ZeroOf(ITypeSymbol elementType)
        {
            var typed = FactTypes.TopOf(elementType);
            return FactTypes.FamilyOf(elementType) == FactFamily.Float
                ? typed.WithFloats(FloatClass.Zero).WithFloatRange(FloatInterval.Point(0))
                : typed.WithRange(Interval.Point(0)).WithSet(SmallSet.Of(0));
        }

        private ValueFact NumberFact(ITypeSymbol type)
        {
            var typed = FactTypes.TopOfExpression(type);
            if (FactTypes.FamilyOf(type) == FactFamily.Float)
            {
                var finite = typed.WithFloats(FloatClass.Finite);
                return HasRange && Minimum is { } low && Maximum is { } high ? finite.WithFloatRange(FloatInterval.Range(low, high)) : finite;
            }

            return HasRange && IntegerRange() is { } range ? typed.WithRange(typed.Range.Meet(range)) : typed;
        }

        private bool NumberProven(ITypeSymbol type, ValueFact fact)
        {
            if (FactTypes.FamilyOf(type) == FactFamily.Float)
            {
                return fact.Floats.Intersect(FloatClass.NonFinite).IsEmpty
                    && (!HasRange || (Minimum is { } low && Maximum is { } high && fact.FloatRange.IsWithin(low, high)));
            }

            if (!HasRange)
            {
                return true;
            }

            return IntegerRange() is { } range && fact.Range.Meet(range) == fact.Range;
        }

        // The integers inside the range, rounded inward.
        private Interval? IntegerRange()
        {
            if (Minimum is not { } min || Maximum is not { } max || min > max)
            {
                return null;
            }

            var low = Math.Ceiling(min);
            var high = Math.Floor(max);
            if (low > high)
            {
                return null;
            }

            var result = Interval.Top;
            if (low > (double)long.MinValue)
            {
                result = result.Meet(Interval.AtLeast((long)low));
            }

            if (high < (double)long.MaxValue)
            {
                result = result.Meet(Interval.AtMost((long)high));
            }

            return result;
        }
    }
}
