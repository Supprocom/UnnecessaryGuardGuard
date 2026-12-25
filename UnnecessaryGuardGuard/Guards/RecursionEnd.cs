using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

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
                        if (!bounds.Any(bound => steps.All(step => step.Step == bound.Towards && bound.Fixed.All(step.Keeps.Contains)
                            && (bound.Towards == Step.Into ? Covers(bound.Tested, step.Passed) : step.Alone))))
                        {
                            return false;
                        }

                        recursive = true;
                    }
                    else if (!call.Arguments.All(argument => argument.Value.ConstantValue.HasValue || Reads(argument.Value, parameter)))
                    {
                        // Handed something that is there whether or not the recursion goes on.
                        return false;
                    }
                }

                return recursive;
            });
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
        private static bool Covers(IOperation? tested, IOperation? value)
        {
            if (tested is null || value is null)
            {
                return false;
            }

            if (SameValue(tested, value))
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
        // the bound reads, which every call has to hand back unchanged.
        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, IOperation? Tested)> Bounds(IOperation condition, bool negated, IParameterSymbol parameter)
        {
            switch (ValidityTests.StripConversions(condition))
            {
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return Bounds(not.Operand, !negated, parameter);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } both when !negated:
                    return Bounds(both.LeftOperand, negated, parameter).Concat(Bounds(both.RightOperand, negated, parameter));
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } either when negated:
                    return Bounds(either.LeftOperand, negated, parameter).Concat(Bounds(either.RightOperand, negated, parameter));
                case IIsPatternOperation test:
                    var pattern = test.Pattern;
                    var present = !negated;
                    if (pattern is INegatedPatternOperation inverted)
                    {
                        pattern = inverted.Pattern;
                        present = negated;
                    }

                    var testsNull = pattern is IConstantPatternOperation { Value: { } constant } && ValidityTests.IsNullConstant(ValidityTests.StripConversions(constant));
                    var testsPresent = pattern is IRecursivePatternOperation or ITypePatternOperation or IDeclarationPatternOperation;
                    return (testsNull && !present) || (testsPresent && present) ? NotNull(test.Value, parameter) : Enumerable.Empty<(Step, List<IParameterSymbol>, IOperation?)>();
                case IBinaryOperation comparison:
                    return Comparison(comparison, negated, parameter);
                default:
                    return Enumerable.Empty<(Step, List<IParameterSymbol>, IOperation?)>();
            }
        }

        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, IOperation? Tested)> NotNull(IOperation? tested, IParameterSymbol parameter)
        {
            if (tested is not null && (IsItself(tested, parameter) || IsPartOf(tested, parameter)))
            {
                yield return (Step.Into, new List<IParameterSymbol>(), tested);
            }
        }

        // What a size read from the parameter is the size of, or null.
        private static IOperation? SizeOf(IOperation? value, IParameterSymbol parameter) =>
            ValidityTests.StripConversions(value) is IPropertyReferenceOperation { Property.Type.SpecialType: SpecialType.System_Int32, Instance: { } sized } && IsItself(sized, parameter)
                ? sized
                : null;

        private static IEnumerable<(Step Towards, List<IParameterSymbol> Fixed, IOperation? Tested)> Comparison(IBinaryOperation comparison, bool negated, IParameterSymbol parameter)
        {
            var kind = comparison.OperatorKind;
            if (kind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals)
            {
                if ((kind == BinaryOperatorKind.NotEquals) == negated)
                {
                    return Enumerable.Empty<(Step, List<IParameterSymbol>, IOperation?)>();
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
                    return new[] { (Step.Into, new List<IParameterSymbol>(), (IOperation?)counted) };
                }

                // `n != 0` on a number counted down to it.
                return IsItself(comparison.LeftOperand, parameter) && parameter.Type.SpecialType != SpecialType.None && zeroOnTheRight
                    ? new[] { (Step.Down, new List<IParameterSymbol>(), (IOperation?)null) }
                    : Enumerable.Empty<(Step, List<IParameterSymbol>, IOperation?)>();
            }

            var above = kind is BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual;
            if (!above && kind is not (BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual))
            {
                return Enumerable.Empty<(Step, List<IParameterSymbol>, IOperation?)>();
            }

            above = above != negated;
            var leftReads = Reads(comparison.LeftOperand, parameter);
            if (leftReads == Reads(comparison.RightOperand, parameter))
            {
                return Enumerable.Empty<(Step, List<IParameterSymbol>, IOperation?)>();
            }

            var measured = ValidityTests.StripConversions(leftReads ? comparison.LeftOperand : comparison.RightOperand);
            var limit = leftReads ? comparison.RightOperand : comparison.LeftOperand;
            var others = limit.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Select(read => (IParameterSymbol)read.Parameter.OriginalDefinition).ToList();
            var down = leftReads ? above : !above;
            if (measured is not null && IsItself(measured, parameter))
            {
                return new[] { (down ? Step.Down : Step.Up, others, (IOperation?)null) };
            }

            // The size of what is passed, with every call passing a part of it. Only "not empty" ends there: above any other limit, what lies
            // under it is cut off.
            var strict = (kind is BinaryOperatorKind.GreaterThan or BinaryOperatorKind.LessThan) != negated;
            return down && limit.ConstantValue is { HasValue: true, Value: int least } && least == (strict ? 0 : 1) && SizeOf(measured, parameter) is { } sized
                ? new[] { (Step.Into, others, (IOperation?)sized) }
                : Enumerable.Empty<(Step, List<IParameterSymbol>, IOperation?)>();
        }
    }
}
