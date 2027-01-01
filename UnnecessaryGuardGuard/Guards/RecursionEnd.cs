using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Limits;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The end of a recursion passes nothing over: everything the bypassed code does with an input is to call back into the same method, directly
    /// or through other methods, with an argument nearer the bound the condition tests. Read from what the calls pass, never from a shape or a name.
    /// </summary>
    internal static class RecursionEnd
    {
        /// <summary>How an argument stands to the parameter it is computed from.</summary>
        private enum Step
        {
            Same,
            Down,
            Up,
            Into,
            Other,
        }

        /// <summary>What a test says something about: an expression, and the members a pattern reads from it.</summary>
        private sealed class Place
        {
            public Place(IOperation root, ImmutableArray<ISymbol> path)
            {
                Root = root;
                Path = path;
            }

            public IOperation Root { get; }

            public ImmutableArray<ISymbol> Path { get; }
        }

        /// <summary>True when the condition stops a recursion that only passes its input over.</summary>
        /// <param name="method">The method that holds the condition.</param>
        /// <param name="condition">The condition.</param>
        /// <param name="goesOnWhenTrue">Whether <paramref name="region"/> runs when the condition holds.</param>
        /// <param name="region">What runs only while the recursion goes on.</param>
        /// <param name="bodyOf">The body of a method of the compilation, or null.</param>
        public static bool Is(IMethodSymbol method, IOperation condition, bool goesOnWhenTrue, IReadOnlyList<IOperation> region, System.Func<IMethodSymbol, IOperation?> bodyOf)
        {
            var calls = new List<IInvocationOperation>();
            if (!region.All(statement => OnlyCalls(statement, calls)))
            {
                return false;
            }

            return method.Parameters.Any(parameter =>
            {
                var bounds = Bounds(condition, !goesOnWhenTrue, parameter).ToList();
                if (bounds.Count == 0)
                {
                    return false;
                }

                var recursive = false;
                foreach (var call in calls)
                {
                    var steps = StepsBack(method, parameter, call, parameter, null, bodyOf, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default));
                    if (steps.Count > 0)
                    {
                        // A bound on a count cuts off whatever travels along with it, so under one nothing may.
                        if (!bounds.All(bound => steps.All(step => step.Step == bound.Towards && bound.Fixed.All(step.Keeps.Contains)
                            && (bound.Towards == Step.Into ? Covers(bound.Tested, step.Passed) : step.Alone))))
                        {
                            return false;
                        }

                        recursive = true;
                    }
                    else if (!WorksOnInputOnly(call, parameter))
                    {
                        // Works on something that is there whether or not the recursion goes on.
                        return false;
                    }
                }

                return recursive;
            });
        }

        // What the call is made on or handed includes the input, and it is handed nothing else but constants. `report.Publish()` has no
        // part of the input in it: what it does is lost where the recursion ends.
        private static bool WorksOnInputOnly(IInvocationOperation call, IParameterSymbol parameter) =>
            call.Arguments.All(argument => argument.Value.ConstantValue.HasValue || Reads(argument.Value, parameter))
            && (call.Arguments.Any(argument => Reads(argument.Value, parameter))
                || (ReceiverOf(call) is { } receiver && Reads(receiver, parameter)));

        // The object the call is made on; behind `?.` it is what stands before the `?`.
        private static IOperation? ReceiverOf(IInvocationOperation call)
        {
            if (call.Instance is not IConditionalAccessInstanceOperation)
            {
                return call.Instance;
            }

            for (var up = call.Parent; up is not null; up = up.Parent)
            {
                if (up is IConditionalAccessOperation access)
                {
                    return access.Operation;
                }
            }

            return null;
        }

        // Every statement only calls something or names a local on the way; the calls are collected.
        private static bool OnlyCalls(IOperation statement, List<IInvocationOperation> calls)
        {
            switch (statement)
            {
                case IBlockOperation block:
                    return block.Operations.All(inner => OnlyCalls(inner, calls));
                case IConditionalOperation conditional:
                    return OnlyCalls(conditional.WhenTrue, calls) && (conditional.WhenFalse is null || OnlyCalls(conditional.WhenFalse, calls));
                case IForEachLoopOperation loop:
                    return OnlyCalls(loop.Body, calls);
                case IVariableDeclarationGroupOperation:
                    return true;
                case IExpressionStatementOperation { Operation: var expression }:
                    expression = expression is IAwaitOperation awaited ? awaited.Operation : expression;
                    expression = expression is IConditionalAccessOperation access ? access.WhenNotNull : expression;
                    if (expression is not IInvocationOperation call)
                    {
                        return false;
                    }

                    calls.Add(call);
                    return true;
                default:
                    return false;
            }
        }

        // Nothing but the counted parameter changes from call to call: every other argument is a parameter handed on or a constant, and the call
        // is on no other object.
        private static bool NothingTravels(IInvocationOperation call, int? counted) =>
            call.Instance is null or IInstanceReferenceOperation
            && call.Arguments.All(passed => passed.Parameter?.Ordinal == counted
                || passed.Value.ConstantValue.HasValue
                || ValidityTests.StripConversions(passed.Value) is IParameterReferenceOperation handed
                    && (counted is null || handed.Parameter.Ordinal == passed.Parameter?.Ordinal));

        // Each way the call leads back to `method`, as how its argument for `target` stands to `from`, which parameters it hands back unchanged,
        // whether that argument is all that changes, and what the call in the region passes on that way (`inRegion` once below that call).
        private static List<(Step Step, HashSet<IParameterSymbol> Keeps, bool Alone, IOperation? Passed)> StepsBack(
            IMethodSymbol method, IParameterSymbol target, IInvocationOperation call, IParameterSymbol from, IOperation? inRegion,
            System.Func<IMethodSymbol, IOperation?> bodyOf, HashSet<IMethodSymbol> visited)
        {
            var found = new List<(Step, HashSet<IParameterSymbol>, bool, IOperation?)>();
            var callee = (call.TargetMethod.ReducedFrom ?? call.TargetMethod).OriginalDefinition;
            var caller = from.ContainingSymbol.OriginalDefinition;
            if (SymbolEqualityComparer.Default.Equals(callee, method.OriginalDefinition))
            {
                var argument = call.Arguments.FirstOrDefault(passed => passed.Parameter?.Ordinal == target.Ordinal)?.Value;
                var kept = new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default);
                foreach (var passed in call.Arguments)
                {
                    if (passed.Parameter is { } received && ValidityTests.StripConversions(passed.Value) is IParameterReferenceOperation same
                        && same.Parameter.Ordinal == received.Ordinal && SymbolEqualityComparer.Default.Equals(caller, method.OriginalDefinition))
                    {
                        kept.Add(received.OriginalDefinition);
                    }
                }

                var counted = SymbolEqualityComparer.Default.Equals(caller, method.OriginalDefinition) ? target.Ordinal : (int?)null;
                found.Add((argument is null ? Step.Other : StepOf(argument, from), kept, NothingTravels(call, counted ?? target.Ordinal), inRegion ?? argument));
                return found;
            }

            if (!visited.Add(callee) || bodyOf(callee) is not { } body)
            {
                return found;
            }

            foreach (var passed in call.Arguments)
            {
                if (passed.Parameter?.OriginalDefinition is not { } middle)
                {
                    continue;
                }

                var first = StepOf(passed.Value, from);
                if (first == Step.Other)
                {
                    continue;
                }

                foreach (var next in body.DescendantsAndSelf().OfType<IInvocationOperation>())
                {
                    foreach (var (second, keeps, alone, top) in StepsBack(method, target, next, middle, inRegion ?? passed.Value, bodyOf, visited))
                    {
                        found.Add((first == Step.Same ? second : second == Step.Same || second == first ? first : Step.Other, keeps, alone && NothingTravels(call, middle.Ordinal), top));
                    }
                }
            }

            return found;
        }

        private static Step StepOf(IOperation argument, IParameterSymbol from)
        {
            var value = ValidityTests.StripConversions(argument) ?? argument;
            if (IsItself(value, from))
            {
                return Step.Same;
            }

            if (value is IBinaryOperation binary && IsItself(binary.LeftOperand, from) && binary.RightOperand.ConstantValue is { HasValue: true, Value: int amount } && amount > 0)
            {
                return binary.OperatorKind switch
                {
                    BinaryOperatorKind.Subtract or BinaryOperatorKind.RightShift => Step.Down,
                    BinaryOperatorKind.Divide when amount > 1 => Step.Down,
                    BinaryOperatorKind.Add => Step.Up,
                    BinaryOperatorKind.Multiply when amount > 1 => Step.Up,
                    _ => Step.Other,
                };
            }

            return IsPartOf(value, from) ? Step.Into : Step.Other;
        }

        private static bool IsItself(IOperation value, IParameterSymbol parameter) =>
            ValidityTests.StripConversions(value) is IParameterReferenceOperation read && SymbolEqualityComparer.Default.Equals(read.Parameter.OriginalDefinition, parameter.OriginalDefinition);

        // A member or an element read from the parameter, or the element of a loop over one.
        private static bool IsPartOf(IOperation value, IParameterSymbol parameter)
        {
            switch (ValidityTests.StripConversions(value))
            {
                case IMemberReferenceOperation { Instance: { } instance }:
                    return IsItself(instance, parameter) || IsPartOf(instance, parameter);
                case IArrayElementReferenceOperation element:
                    return IsItself(element.ArrayReference, parameter) || IsPartOf(element.ArrayReference, parameter);
                case ILocalReferenceOperation local:
                    for (var parent = local.Parent; parent is not null; parent = parent.Parent)
                    {
                        if (parent is IForEachLoopOperation loop && loop.Locals.Contains(local.Local, SymbolEqualityComparer.Default))
                        {
                            return IsItself(loop.Collection, parameter) || IsPartOf(loop.Collection, parameter);
                        }
                    }

                    return false;
                default:
                    return false;
            }
        }

        // Whether `value` is the tested expression itself or a part of it: only then does the test say something about what is passed.
        private static bool Covers(Place? tested, IOperation? value)
        {
            if (tested is null || value is null)
            {
                return false;
            }

            if (IsAt(tested.Root, tested.Path, tested.Path.Length, value))
            {
                return true;
            }

            switch (ValidityTests.StripConversions(value))
            {
                case IMemberReferenceOperation { Instance: { } instance }:
                    return Covers(tested, instance);
                case IArrayElementReferenceOperation element:
                    return Covers(tested, element.ArrayReference);
                case ILocalReferenceOperation local:
                    for (var parent = local.Parent; parent is not null; parent = parent.Parent)
                    {
                        if (parent is IForEachLoopOperation loop && loop.Locals.Contains(local.Local, SymbolEqualityComparer.Default))
                        {
                            return Covers(tested, loop.Collection);
                        }
                    }

                    return false;
                default:
                    return false;
            }
        }

        // Whether `value` reads the first `length` members of `path` from `root`.
        private static bool IsAt(IOperation root, ImmutableArray<ISymbol> path, int length, IOperation value)
        {
            if (length == 0)
            {
                return SameValue(root, value);
            }

            return ValidityTests.StripConversions(value) is IMemberReferenceOperation { Instance: { } instance } member
                && member is not IPropertyReferenceOperation { Arguments.IsEmpty: false }
                && SymbolEqualityComparer.Default.Equals(member.Member, path[length - 1])
                && IsAt(root, path, length - 1, instance);
        }

        // The same place, by the symbols along the member path; an element only at the same constant, local or parameter.
        private static bool SameValue(IOperation? first, IOperation? second)
        {
            switch ((ValidityTests.StripConversions(first), ValidityTests.StripConversions(second)))
            {
                case (IParameterReferenceOperation a, IParameterReferenceOperation b):
                    return SymbolEqualityComparer.Default.Equals(a.Parameter.OriginalDefinition, b.Parameter.OriginalDefinition);
                case (ILocalReferenceOperation a, ILocalReferenceOperation b):
                    return SymbolEqualityComparer.Default.Equals(a.Local, b.Local);
                case (IInstanceReferenceOperation, IInstanceReferenceOperation):
                    return true;
                case (IPropertyReferenceOperation a, IPropertyReferenceOperation b):
                    return SameMember(a, b) && a.Arguments.Length == b.Arguments.Length
                        && a.Arguments.Zip(b.Arguments, (x, y) => SameIndex(x.Value, y.Value)).All(same => same);
                case (IMemberReferenceOperation a, IMemberReferenceOperation b):
                    return SameMember(a, b);
                case (IArrayElementReferenceOperation a, IArrayElementReferenceOperation b):
                    return SameValue(a.ArrayReference, b.ArrayReference) && a.Indices.Length == b.Indices.Length
                        && a.Indices.Zip(b.Indices, SameIndex).All(same => same);
                default:
                    return false;
            }
        }

        private static bool SameMember(IMemberReferenceOperation first, IMemberReferenceOperation second) =>
            SymbolEqualityComparer.Default.Equals(first.Member, second.Member)
            && (first.Instance is null ? second.Instance is null : SameValue(first.Instance, second.Instance));

        private static bool SameIndex(IOperation first, IOperation second) =>
            first.ConstantValue.HasValue
                ? second.ConstantValue.HasValue && Equals(first.ConstantValue.Value, second.ConstantValue.Value)
                : ValidityTests.StripConversions(first) is ILocalReferenceOperation or IParameterReferenceOperation && SameValue(first, second);

        private static bool Reads(IOperation value, IParameterSymbol parameter) =>
            IsPartOf(value, parameter)
            || value.DescendantsAndSelf().Any(node => node is IParameterReferenceOperation read && SymbolEqualityComparer.Default.Equals(read.Parameter.OriginalDefinition, parameter.OriginalDefinition));

        // The bounds on `parameter` that hold while the recursion goes on: which way a step must go to reach them, and the other parameters
        // the bound reads, which every call has to hand back unchanged. Every one of them can pass something over, so every call has to meet
        // all of them, and a part of the condition that is no bound leaves none.
        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, Place? Tested)> Bounds(IOperation condition, bool negated, IParameterSymbol parameter)
        {
            switch (ValidityTests.StripConversions(condition))
            {
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return Bounds(not.Operand, !negated, parameter);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } both when !negated:
                    return Every(Bounds(both.LeftOperand, negated, parameter), Bounds(both.RightOperand, negated, parameter));
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } either when negated:
                    return Every(Bounds(either.LeftOperand, negated, parameter), Bounds(either.RightOperand, negated, parameter));
                case IIsPatternOperation test:
                    if (SizeOf(test.Value, parameter) is { } counted)
                    {
                        return LeavesOnlyNonEmpty(test.Pattern, !negated) ? Ends(counted) : Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
                    }

                    return Tests(test.Value, ImmutableArray<ISymbol>.Empty, test.Pattern, !negated, parameter);
                case IIsTypeOperation test:
                    return test.IsNegated == negated && EveryValuePasses(test.SemanticModel?.Compilation, ValidityTests.StripConversions(test.ValueOperand)?.Type, test.TypeOperand)
                        ? NotNull(test.ValueOperand, parameter)
                        : Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
                case IBinaryOperation comparison:
                    return Comparison(comparison, negated, parameter);
                default:
                    return Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
            }
        }

        // The bounds of two parts that both hold.
        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, Place? Tested)> Every(
            IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, Place? Tested)> first, IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, Place? Tested)> second)
        {
            var left = first.ToList();
            var right = second.ToList();
            return left.Count == 0 || right.Count == 0 ? Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>() : left.Concat(right);
        }

        // What a pattern says while it holds (or while it doesn't), read as the tests it consists of: about the value, or about the member
        // `path` of it. A part of a pattern that says something else leaves no bound.
        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, Place? Tested)> Tests(
            IOperation value, ImmutableArray<ISymbol> path, IPatternOperation pattern, bool present, IParameterSymbol parameter)
        {
            while (pattern is INegatedPatternOperation inverted)
            {
                pattern = inverted.Pattern;
                present = !present;
            }

            var none = Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
            var compilation = pattern.SemanticModel?.Compilation;
            switch (pattern)
            {
                case IConstantPatternOperation { Value: { } constant } when ValidityTests.IsNullConstant(ValidityTests.StripConversions(constant)):
                    return present ? none : Present(value, path, parameter);
                case ITypePatternOperation type when present && EveryValuePasses(compilation, type.InputType, type.MatchedType):
                    return Present(value, path, parameter);
                case IDeclarationPatternOperation declared when present && !declared.MatchesNull && EveryValuePasses(compilation, declared.InputType, declared.MatchedType):
                    return Present(value, path, parameter);
                case IRecursivePatternOperation recursive when present && EveryValuePasses(compilation, recursive.InputType, recursive.MatchedType) && recursive.DeconstructionSubpatterns.IsEmpty:
                    if (recursive.PropertySubpatterns.IsEmpty)
                    {
                        return Present(value, path, parameter);
                    }

                    var found = new List<(Step, List<IParameterSymbol>, Place?)>();
                    foreach (var subpattern in recursive.PropertySubpatterns)
                    {
                        if (subpattern.Member is not IMemberReferenceOperation member)
                        {
                            return none;
                        }

                        var says = member is IPropertyReferenceOperation property && IsSize(property)
                            ? (LeavesOnlyNonEmpty(subpattern.Pattern, true) ? Present(value, path, parameter).ToList() : none.ToList())
                            : Tests(value, path.Add(member.Member), subpattern.Pattern, true, parameter).ToList();

                        if (says.Count == 0)
                        {
                            return none;
                        }

                        found.AddRange(says);
                    }

                    return found;
                default:
                    return none;
            }
        }

        // Whether what is left of a size by the pattern is every size but 0.
        private static bool LeavesOnlyNonEmpty(IPatternOperation pattern, bool present)
        {
            while (pattern is INegatedPatternOperation inverted)
            {
                pattern = inverted.Pattern;
                present = !present;
            }

            return pattern switch
            {
                IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: 0 } } => !present,
                IRelationalPatternOperation { Value.ConstantValue: { HasValue: true, Value: int limit } } relational => relational.OperatorKind switch
                {
                    BinaryOperatorKind.GreaterThan => present && limit == 0,
                    BinaryOperatorKind.GreaterThanOrEqual => present && limit == 1,
                    BinaryOperatorKind.LessThan => !present && limit == 1,
                    BinaryOperatorKind.LessThanOrEqual => !present && limit == 0,
                    _ => false,
                },
                _ => false,
            };
        }

        // A type test passes nothing over only where every value of the declared type, null aside, is of the tested one.
        private static bool EveryValuePasses(Compilation? compilation, ITypeSymbol? declared, ITypeSymbol? tested)
        {
            if (compilation is null || declared is null || tested is null)
            {
                return false;
            }

            if (declared is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
            {
                declared = nullable.TypeArguments[0];
            }

            var conversion = compilation.ClassifyCommonConversion(declared, tested);
            return conversion.IsIdentity || (conversion.IsImplicit && !conversion.IsNumeric && !conversion.IsUserDefined && !conversion.IsNullable);
        }

        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, Place? Tested)> NotNull(IOperation? tested, IParameterSymbol parameter)
        {
            // `value as T` is null for every value that is no T.
            for (var inner = tested; inner is IConversionOperation or IParenthesizedOperation; inner = inner is IConversionOperation around ? around.Operand : ((IParenthesizedOperation)inner).Operand)
            {
                if (inner is IConversionOperation { IsTryCast: true } tried && !EveryValuePasses(tried.SemanticModel?.Compilation, tried.Operand.Type, tried.Type))
                {
                    return Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
                }
            }

            return tested is null ? Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>() : Present(tested, ImmutableArray<ISymbol>.Empty, parameter);
        }

        // There is something at the tested place, so there may be a part of it to go into.
        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, Place? Tested)> Present(IOperation value, ImmutableArray<ISymbol> path, IParameterSymbol parameter) =>
            IsItself(value, parameter) || IsPartOf(value, parameter)
                ? new[] { (Step.Into, new List<IParameterSymbol>(), (Place?)new Place(value, path)) }
                : Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();

        private static (Step Towards, List<IParameterSymbol> Fixed, Place? Tested)[] Ends(IOperation sized) =>
            new[] { (Step.Into, new List<IParameterSymbol>(), (Place?)new Place(sized, ImmutableArray<ISymbol>.Empty)) };

        // The number of elements of an array, a string, a span or a collection, told by the member's symbol.
        private static bool IsSize(IPropertyReferenceOperation read) =>
            read.Property.Type.SpecialType == SpecialType.System_Int32
            && read.SemanticModel?.Compilation is { } compilation
            && (WellKnown.IsMeasure(read.Property, read.Instance?.Type, compilation)
                || IdentityUse.ImplementsCollectionCount(read.Property, read.Instance?.Type ?? read.Property.ContainingType, compilation));

        // What a size read from the parameter or a part of it is the size of, or null.
        private static IOperation? SizeOf(IOperation? value, IParameterSymbol parameter) =>
            ValidityTests.StripConversions(value) is IPropertyReferenceOperation { Instance: { } sized } read && IsSize(read) && (IsItself(sized, parameter) || IsPartOf(sized, parameter))
                ? sized
                : null;

        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, Place? Tested)> Comparison(IBinaryOperation comparison, bool negated, IParameterSymbol parameter)
        {
            var kind = comparison.OperatorKind;
            if (kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals)
            {
                if ((kind == BinaryOperatorKind.NotEquals) == negated)
                {
                    return Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
                }

                if (ValidityTests.IsNullConstant(ValidityTests.StripConversions(comparison.RightOperand)))
                {
                    return NotNull(comparison.LeftOperand, parameter);
                }

                // `size != 0`: there is something in it.
                var zeroOnTheRight = comparison.RightOperand.ConstantValue is { HasValue: true, Value: 0 };
                var other = zeroOnTheRight ? comparison.LeftOperand : comparison.RightOperand;
                if ((zeroOnTheRight || comparison.LeftOperand.ConstantValue is { HasValue: true, Value: 0 }) && SizeOf(other, parameter) is { } counted)
                {
                    return Ends(counted);
                }

                // `n != 0` on a number counted down to it.
                return IsItself(comparison.LeftOperand, parameter) && parameter.Type.SpecialType != SpecialType.None && zeroOnTheRight
                    ? new[] { (Step.Down, new List<IParameterSymbol>(), (Place?)null) }
                    : Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
            }

            var above = kind is BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;
            if (!above && kind is not (BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual))
            {
                return Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
            }

            above = above != negated;
            var leftReads = Reads(comparison.LeftOperand, parameter);
            if (leftReads == Reads(comparison.RightOperand, parameter))
            {
                return Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
            }

            var measured = ValidityTests.StripConversions(leftReads ? comparison.LeftOperand : comparison.RightOperand);
            var limit = leftReads ? comparison.RightOperand : comparison.LeftOperand;
            var others = limit.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Select(read => (IParameterSymbol)read.Parameter.OriginalDefinition).ToList();
            var down = leftReads ? above : !above;
            if (measured is not null && IsItself(measured, parameter))
            {
                return new[] { (down ? Step.Down : Step.Up, others, (Place?)null) };
            }

            // The size of what is walked, with every call passing a part of it. Only "not empty" ends there: above any other limit, what lies
            // under it is cut off.
            var strict = (kind is BinaryOperatorKind.GreaterThan or BinaryOperatorKind.LessThan) != negated;
            return down && limit.ConstantValue is { HasValue: true, Value: int least } && least == (strict ? 0 : 1) && SizeOf(measured, parameter) is { } sized
                ? new[] { (Step.Into, others, (Place?)new Place(sized, ImmutableArray<ISymbol>.Empty)) }
                : Enumerable.Empty<(Step, List<IParameterSymbol>, Place?)>();
        }
    }
}
