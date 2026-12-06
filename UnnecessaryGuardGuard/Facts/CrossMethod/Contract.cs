using System;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Facts.Engine;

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

        private static readonly string[] SequenceTypes =
        {
            "Span", "ReadOnlySpan", "Memory", "ReadOnlyMemory", "IReadOnlyList", "IList", "List", "IEnumerable", "ICollection", "IReadOnlyCollection", "ImmutableArray",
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

        /// <summary>True when the member has a claim about its value or its elements (not <c>PropagatesNonFinite</c>).</summary>
        public bool HasClaim => Finite || HasRange || NotEmpty;

        /// <summary>The contract on a parameter, a return value (the method), a field or a property; null when there is none.</summary>
        public static Contract? Of(ISymbol? target)
        {
            if (target is null)
            {
                return null;
            }

            var attributes = target is IMethodSymbol method ? method.GetReturnTypeAttributes() : target.GetAttributes();
            var finite = false;
            var notEmpty = false;
            var propagates = false;
            double? minimum = null;
            double? maximum = null;
            foreach (var attribute in attributes)
            {
                var name = attribute.AttributeClass?.ToDisplayString();
                if (name is null || !name.StartsWith(Namespace, StringComparison.Ordinal))
                {
                    continue;
                }

                switch (name.Substring(Namespace.Length))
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
                    case "InRangeAttribute" when attribute.ConstructorArguments.Length == 2:
                        minimum = AsDouble(attribute.ConstructorArguments[0]);
                        maximum = AsDouble(attribute.ConstructorArguments[1]);
                        break;
                    default:
                        break;
                }
            }

            return finite || notEmpty || propagates || minimum is not null || maximum is not null
                ? new Contract(finite, minimum, maximum, notEmpty, propagates)
                : null;
        }

        /// <summary>The element type of an array, span or list of numbers; null for any other type.</summary>
        public static ITypeSymbol? ElementTypeOf(ITypeSymbol? type)
        {
            switch (type)
            {
                case IArrayTypeSymbol { Rank: 1 } array:
                    return array.ElementType;
                case INamedTypeSymbol { TypeArguments.Length: 1 } named when SequenceTypes.Contains(named.Name, StringComparer.Ordinal) && FactTypes.IsInSystemNamespace(named):
                    return named.TypeArguments[0];
                case INamedTypeSymbol { Name: "ImmutableArray", TypeArguments.Length: 1 } immutable:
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
            if (NotEmpty && !(fact.Length.Lo is >= 1))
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
                ? typed.WithFloats(FloatClass.Zero).WithRange(Interval.Point(0))
                : typed.WithRange(Interval.Point(0)).WithSet(SmallSet.Of(0));
        }

        private ValueFact NumberFact(ITypeSymbol type)
        {
            var typed = FactTypes.TopOfExpression(type);
            if (FactTypes.FamilyOf(type) == FactFamily.Float)
            {
                var fact = typed.WithFloats(Finite || HasRange ? FloatClass.Finite.Intersect(ImpliedClasses()) : FloatClass.All);
                return HasRange ? fact.WithRange(Enclosure()) : fact;
            }

            return HasRange && IntegerRange() is { } range ? typed.WithRange(typed.Range.Meet(range)) : typed;
        }

        private bool NumberProven(ITypeSymbol type, ValueFact fact)
        {
            if (FactTypes.FamilyOf(type) == FactFamily.Float)
            {
                if (!fact.Floats.Intersect(FloatClass.NonFinite).IsEmpty)
                {
                    return false;
                }

                return !HasRange || (ImpliedClasses().Contains(fact.Floats) && WithinEnclosure(fact.Range));
            }

            if (!HasRange)
            {
                return true;
            }

            return IntegerRange() is { } range && fact.Range.Meet(range) == fact.Range;
        }

        // The classes a value in [minimum, maximum] can be in.
        private FloatClass ImpliedClasses()
        {
            if (!HasRange)
            {
                return FloatClass.All;
            }

            var classes = FloatClass.Finite;
            if (Minimum > 0)
            {
                classes = classes.Intersect(FloatClass.Positive);
            }
            else if (Minimum >= 0)
            {
                classes = classes.Intersect(FloatClass.Positive.Union(FloatClass.Zero));
            }

            if (Maximum < 0)
            {
                classes = classes.Intersect(FloatClass.Negative);
            }
            else if (Maximum <= 0)
            {
                classes = classes.Intersect(FloatClass.Negative.Union(FloatClass.Zero));
            }

            return classes;
        }

        // The integers around the range, rounded outward: a real value in the range is inside, and rounding to a
        // narrower float type cannot leave it, because integers are exact in every float type.
        private Interval Enclosure()
        {
            var low = Math.Floor(Minimum ?? double.NegativeInfinity);
            var high = Math.Ceiling(Maximum ?? double.PositiveInfinity);
            var result = Interval.Top;
            if (low > -9.0e18)
            {
                result = result.Meet(Interval.AtLeast((long)low));
            }

            if (high < 9.0e18)
            {
                result = result.Meet(Interval.AtMost((long)high));
            }

            return result;
        }

        private bool WithinEnclosure(Interval range) =>
            Minimum is { } min && Maximum is { } max && range.Lo is { } lo && range.Hi is { } hi && lo >= min && hi <= max;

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
            if (low > -9.0e18)
            {
                result = result.Meet(Interval.AtLeast((long)low));
            }

            if (high < 9.0e18)
            {
                result = result.Meet(Interval.AtMost((long)high));
            }

            return result;
        }

        private static double? AsDouble(TypedConstant constant)
        {
            try
            {
                return constant.Value is null ? null : Convert.ToDouble(constant.Value, CultureInfo.InvariantCulture);
            }
            catch (Exception ex) when (ex is InvalidCastException or FormatException or OverflowException)
            {
                return null;
            }
        }
    }
}
