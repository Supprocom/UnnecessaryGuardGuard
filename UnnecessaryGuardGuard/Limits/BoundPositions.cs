using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// Bound positions B1 to B4 (spec 20.2), found by method symbol and parameter name. B5, the bound of an existing guard, comes
    /// from <see cref="GuardFinder"/> and is handled where the guards are.
    /// </summary>
    internal static class BoundPositions
    {
        private static readonly string[] LinqOwners = { "System.Linq.Enumerable", "System.Linq.Queryable", "System.Linq.AsyncEnumerable" };

        private static readonly string[] IndexedPredicates = { "Where", "TakeWhile", "SkipWhile", "Select" };

        // Owner (null: any), method, parameter, position name. B3: truncation.
        private static readonly (string? Owner, string Method, string Parameter)[] Truncations =
        {
            (null, "Slice", "length"),
            ("System.String", "Substring", "length"),
            ("System.String", "Remove", "startIndex"),
            (null, "AsSpan", "length"),
            (null, "AsMemory", "length"),
            ("System.Array", "Copy", "length"),
            (null, "CopyTo", "count"),
            (null, "CopyTo", "length"),
            ("System.Buffer", "BlockCopy", "count"),
            ("System.Buffer", "MemoryCopy", "sourceBytesToCopy"),
            ("System.Text.Encoding", "GetString", "count"),
            ("System.Array", "Resize", "newSize"),
        };

        private static readonly string[] SpanLikeTypes =
        {
            "System.Span",
            "System.ReadOnlySpan",
            "System.Memory",
            "System.ReadOnlyMemory",
            "System.ArraySegment",
        };

        private static readonly string[] RetryMethods = { "Retry", "RetryAsync", "WaitAndRetry", "WaitAndRetryAsync" };

        /// <summary>The values in bound positions B1 to B4 that this one operation is or holds directly.</summary>
        public static IReadOnlyList<BoundCandidate> Of(IOperation operation, IOperation root, ValueFlow flow)
        {
            var found = new List<BoundCandidate>();
            switch (operation)
            {
                case IInvocationOperation invocation:
                    OfInvocation(invocation, root, flow, found);
                    break;
                case IObjectCreationOperation creation:
                    OfCreation(creation, found);
                    break;
                case ILoopOperation loop:
                    OfLoop(loop, flow, found);
                    break;
                case IRangeOperation { RightOperand: { } end } when !IsFromEnd(end):
                    found.Add(new BoundCandidate(end, "range end", ImmutableArray<long>.Empty, null));
                    break;
                case ISimpleAssignmentOperation assignment:
                    OfAssignment(assignment, found);
                    break;
                case IArrayCreationOperation { Initializer: null } array:
                    OfArrayCreation(array, found);
                    break;
                case { Syntax: StackAllocArrayCreationExpressionSyntax { Initializer: null, Type: ArrayTypeSyntax arrayType } } stackAlloc:
                    OfStackAlloc(stackAlloc, arrayType, found);
                    break;
                default:
                    break;
            }

            return found;
        }

        private static bool IsFromEnd(IOperation end) =>
            ValidityTests.StripConversions(end) is IUnaryOperation { OperatorKind: UnaryOperatorKind.Hat };

        private static IOperation? ArgumentNamed(IInvocationOperation invocation, string parameter) =>
            invocation.Arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, parameter, StringComparison.Ordinal))?.Value;

        private static void Add(List<BoundCandidate> found, IOperation? value, string position, ImmutableArray<long> sizes, bool isNameAssumption = false)
        {
            if (value is not null && !found.Any(candidate => ReferenceEquals(candidate.Value, value)))
            {
                found.Add(new BoundCandidate(value, position, sizes, null, isNameAssumption));
            }
        }

        private static bool IsSystemOwner(string owner) =>
            string.Equals(owner, "System", StringComparison.Ordinal) || owner.StartsWith("System.", StringComparison.Ordinal);

        private static bool IsTimeSpanType(ITypeSymbol? type) =>
            type is not null && string.Equals(LimitNames.QualifiedName(type), "System.TimeSpan", StringComparison.Ordinal);

        private static void OfInvocation(IInvocationOperation invocation, IOperation root, ValueFlow flow, List<BoundCandidate> found)
        {
            var method = invocation.TargetMethod;
            var owner = LimitNames.QualifiedName(method.ContainingType);
            var name = method.Name;
            var walked = invocation.Instance ?? invocation.Arguments.FirstOrDefault()?.Value;
            var sizes = FixedShape.SizesOf(walked, flow);

            if (LinqOwners.Contains(owner, StringComparer.Ordinal))
            {
                if (name is "Take" or "TakeLast" or "Skip" or "SkipLast")
                {
                    Add(found, ArgumentNamed(invocation, "count"), name, sizes);
                }
                else if (string.Equals(name, "Chunk", StringComparison.Ordinal))
                {
                    Add(found, ArgumentNamed(invocation, "size"), name, sizes);
                }
                else if (IndexedPredicates.Contains(name, StringComparer.Ordinal))
                {
                    OfIndexedPredicate(invocation, found);
                }
                else if (string.Equals(name, "Range", StringComparison.Ordinal) && !IsDirectParallelOrForeachRange(invocation))
                {
                    Add(found, ArgumentNamed(invocation, "count"), "Enumerable.Range", ImmutableArray<long>.Empty);
                }
            }
            else if (string.Equals(owner, "System.Collections.Generic.List", StringComparison.Ordinal) && name is "GetRange" or "RemoveRange")
            {
                Add(found, ArgumentNamed(invocation, "count"), name, sizes);
            }
            else if (string.Equals(owner, "System.Runtime.InteropServices.CollectionsMarshal", StringComparison.Ordinal) && string.Equals(name, "SetCount", StringComparison.Ordinal))
            {
                Add(found, ArgumentNamed(invocation, "count"), name, ImmutableArray<long>.Empty);
            }

            OfTruncation(invocation, owner, sizes, found);
            OfTimeLimit(invocation, owner, root, found);
            OfParallelAndRange(invocation, owner, found);
        }

        private static void OfIndexedPredicate(IInvocationOperation invocation, List<BoundCandidate> found)
        {
            foreach (var argument in invocation.Arguments)
            {
                var function = ValidityTests.StripConversions(argument.Value);
                if (function is IDelegateCreationOperation { Target: { } target })
                {
                    function = target;
                }

                // UGG override: UGG7001
                // Why: a predicate or comparer lambda of the call has exactly two parameters: a fixed shape.
                if (function is not IAnonymousFunctionOperation lambda || lambda.Symbol.Parameters.Length != 2)
                {
                    continue;
                }

                var index = lambda.Symbol.Parameters[1];
                foreach (var comparison in lambda.Body.DescendantsAndSelf().OfType<IBinaryOperation>().Where(IsComparison))
                {
                    var left = ValidityTests.StripConversions(comparison.LeftOperand);
                    var right = ValidityTests.StripConversions(comparison.RightOperand);
                    if (left is IParameterReferenceOperation l && SymbolEqualityComparer.Default.Equals(l.Parameter, index))
                    {
                        Add(found, comparison.RightOperand, "indexed " + invocation.TargetMethod.Name, ImmutableArray<long>.Empty);
                    }
                    else if (right is IParameterReferenceOperation r && SymbolEqualityComparer.Default.Equals(r.Parameter, index))
                    {
                        Add(found, comparison.LeftOperand, "indexed " + invocation.TargetMethod.Name, ImmutableArray<long>.Empty);
                    }
                }
            }
        }

        private static bool IsComparison(IBinaryOperation binary) =>
            binary.OperatorKind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan
                or BinaryOperatorKind.GreaterThanOrEqual or BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals;

        private static void OfTruncation(IInvocationOperation invocation, string owner, ImmutableArray<long> sizes, List<BoundCandidate> found)
        {
            var method = invocation.TargetMethod;
            foreach (var (ruleOwner, ruleMethod, parameter) in Truncations)
            {
                if (!string.Equals(method.Name, ruleMethod, StringComparison.Ordinal)
                    || (ruleOwner is not null && !string.Equals(owner, ruleOwner, StringComparison.Ordinal)))
                {
                    continue;
                }

                // UGG override: UGG7001
                // Why: Remove has exactly one parameter in the shape this rule describes: a fixed shape.
                if (string.Equals(ruleMethod, "Remove", StringComparison.Ordinal) && method.Parameters.Length != 1)
                {
                    continue;
                }

                var walkedType = (invocation.Instance ?? invocation.Arguments.FirstOrDefault()?.Value)?.Type;
                var isBclTruncation = ruleOwner is not null
                    || IsSystemOwner(owner)
                    || walkedType is IArrayTypeSymbol or { SpecialType: SpecialType.System_String };
                Add(found, ArgumentNamed(invocation, parameter), method.Name, sizes, isNameAssumption: !isBclTruncation);
            }

            if (string.Equals(method.Name, "SetLength", StringComparison.Ordinal) && LimitNames.IsOrDerivesFrom(method.ContainingType, "System.IO.Stream"))
            {
                Add(found, ArgumentNamed(invocation, "value"), "SetLength", ImmutableArray<long>.Empty);
            }
        }

        private static void OfTimeLimit(IInvocationOperation invocation, string owner, IOperation root, List<BoundCandidate> found)
        {
            var method = invocation.TargetMethod;
            var none = ImmutableArray<long>.Empty;
            if (string.Equals(owner, "System.Threading.CancellationTokenSource", StringComparison.Ordinal) && string.Equals(method.Name, "CancelAfter", StringComparison.Ordinal))
            {
                Add(found, invocation.Arguments.FirstOrDefault()?.Value, "CancelAfter", none);
            }
            else if (string.Equals(owner, "System.Diagnostics.Process", StringComparison.Ordinal) && string.Equals(method.Name, "WaitForExit", StringComparison.Ordinal) && invocation.Arguments is [var waitArgument])
            {
                Add(found, waitArgument.Value, "WaitForExit", none);
            }
            else if (string.Equals(owner, "System.Threading.Tasks.Task", StringComparison.Ordinal) && string.Equals(method.Name, "Delay", StringComparison.Ordinal))
            {
                var delayPosition = IsOperandOfWhenAny(invocation, root) ? "Task.Delay in WhenAny" : "Task.Delay";
                Add(found, invocation.Arguments.FirstOrDefault()?.Value, delayPosition, none);
            }
            else if (method.ContainingNamespace?.ToDisplayString().StartsWith("Polly", StringComparison.Ordinal) == true && RetryMethods.Contains(method.Name, StringComparer.Ordinal))
            {
                Add(found, ArgumentNamed(invocation, "retryCount"), "retry count", none);
            }

            foreach (var argument in invocation.Arguments)
            {
                if (argument.Parameter is { } parameter && LimitNames.HasWordPart(parameter.Name, "timeout"))
                {
                    var isProvenTimeout = IsSystemOwner(owner) || IsTimeSpanType(parameter.Type);
                    Add(found, argument.Value, "timeout", none, isNameAssumption: !isProvenTimeout);
                }
            }
        }

        private static bool IsOperandOfWhenAny(IInvocationOperation delay, IOperation root)
        {
            for (var current = delay.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case IInvocationOperation call:
                        return IsWhenAny(call);
                    case IVariableDeclaratorOperation declarator:
                        return root.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call => IsWhenAny(call)
                            && call.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(local => SymbolEqualityComparer.Default.Equals(local.Local, declarator.Symbol)));
                    case IArgumentOperation or IConversionOperation or IArrayCreationOperation or IArrayInitializerOperation or IParenthesizedOperation or IAwaitOperation or ICollectionExpressionOperation or IVariableInitializerOperation:
                        continue;
                    default:
                        return false;
                }
            }

            return false;
        }

        private static bool IsWhenAny(IInvocationOperation call) =>
            string.Equals(call.TargetMethod.Name, "WhenAny", StringComparison.Ordinal)
            && string.Equals(LimitNames.QualifiedName(call.TargetMethod.ContainingType), "System.Threading.Tasks.Task", StringComparison.Ordinal);

        private static void OfParallelAndRange(IInvocationOperation invocation, string owner, List<BoundCandidate> found)
        {
            var method = invocation.TargetMethod;
            if (string.Equals(owner, "System.Threading.Tasks.Parallel", StringComparison.Ordinal))
            {
                if (string.Equals(method.Name, "For", StringComparison.Ordinal))
                {
                    Add(found, ArgumentNamed(invocation, "toExclusive"), "Parallel.For", ImmutableArray<long>.Empty);
                }
                else if (string.Equals(method.Name, "ForEach", StringComparison.Ordinal)
                    && invocation.Arguments.Length > 0
                    && ValidityTests.StripConversions(invocation.Arguments[0].Value) is IInvocationOperation range
                    && IsEnumerableRange(range))
                {
                    Add(found, ArgumentNamed(range, "count"), "Parallel.ForEach over Range", ImmutableArray<long>.Empty);
                }
            }
        }

        private static bool IsEnumerableRange(IInvocationOperation invocation) =>
            string.Equals(invocation.TargetMethod.Name, "Range", StringComparison.Ordinal)
            && string.Equals(LimitNames.QualifiedName(invocation.TargetMethod.ContainingType), "System.Linq.Enumerable", StringComparison.Ordinal);

        private static void OfCreation(IObjectCreationOperation creation, List<BoundCandidate> found)
        {
            var type = LimitNames.QualifiedName(creation.Type);
            if (SpanLikeTypes.Contains(type, StringComparer.Ordinal) && creation.Constructor?.Parameters.FirstOrDefault()?.Type is IArrayTypeSymbol)
            {
                var parameter = string.Equals(type, "System.ArraySegment", StringComparison.Ordinal) ? "count" : "length";
                var value = creation.Arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, parameter, StringComparison.Ordinal))?.Value;
                Add(found, value, "new " + creation.Type?.Name, ImmutableArray<long>.Empty);
            }
            else if (string.Equals(type, "System.Threading.CancellationTokenSource", StringComparison.Ordinal) && creation.Arguments is [var millisecondsArgument])
            {
                Add(found, millisecondsArgument.Value, "new CancellationTokenSource", ImmutableArray<long>.Empty);
            }

            foreach (var argument in creation.Arguments)
            {
                if (argument.Parameter is { } parameter && LimitNames.HasWordPart(parameter.Name, "timeout"))
                {
                    var isProvenTimeout = IsSystemOwner(type) || IsTimeSpanType(parameter.Type);
                    Add(found, argument.Value, "timeout", ImmutableArray<long>.Empty, isNameAssumption: !isProvenTimeout);
                }
                else if (IsSystemOwner(type)
                    && argument.Parameter is { Type.SpecialType: SpecialType.System_Int32, Name: "capacity" or "initialCapacity" or "bufferSize" })
                {
                    Add(found, argument.Value, "new " + creation.Type?.Name, ImmutableArray<long>.Empty);
                }
            }
        }

        private static void OfArrayCreation(IArrayCreationOperation array, List<BoundCandidate> found)
        {
            foreach (var dimension in array.DimensionSizes)
            {
                if (!dimension.IsImplicit && !Literals.IsZero(dimension))
                {
                    Add(found, dimension, "array size", ImmutableArray<long>.Empty);
                }
            }
        }

        private static void OfStackAlloc(IOperation stackAlloc, ArrayTypeSyntax arrayType, List<BoundCandidate> found)
        {
            foreach (var sizeSyntax in arrayType.RankSpecifiers.SelectMany(rank => rank.Sizes))
            {
                if (sizeSyntax is OmittedArraySizeExpressionSyntax)
                {
                    continue;
                }

                var sizeOp = stackAlloc.ChildOperations.FirstOrDefault(child => child.Syntax == sizeSyntax)
                    ?? stackAlloc.SemanticModel?.GetOperation(sizeSyntax);
                if (sizeOp is not null && !Literals.IsZero(sizeOp))
                {
                    Add(found, sizeOp, "stackalloc size", ImmutableArray<long>.Empty);
                }
            }
        }

        private static bool IsDirectParallelOrForeachRange(IInvocationOperation range)
        {
            var current = (IOperation)range;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            if (current.Parent is IForEachLoopOperation forEach && ReferenceEquals(ValidityTests.StripConversions(forEach.Collection), range))
            {
                return true;
            }

            return current.Parent is IArgumentOperation { Parent: IInvocationOperation call }
                && string.Equals(call.TargetMethod.Name, "ForEach", StringComparison.Ordinal)
                && string.Equals(LimitNames.QualifiedName(call.TargetMethod.ContainingType), "System.Threading.Tasks.Parallel", StringComparison.Ordinal);
        }

        private static void OfAssignment(ISimpleAssignmentOperation assignment, List<BoundCandidate> found)
        {
            if (ValidityTests.StripConversions(assignment.Target) is not IPropertyReferenceOperation { Property.IsIndexer: false } target)
            {
                return;
            }

            var property = target.Property;
            if (string.Equals(property.Name, "Length", StringComparison.Ordinal)
                && string.Equals(LimitNames.QualifiedName(property.ContainingType), "System.Text.StringBuilder", StringComparison.Ordinal))
            {
                Add(found, assignment.Value, "StringBuilder.Length", ImmutableArray<long>.Empty);
            }
            else if (LimitNames.HasWordPart(property.Name, "timeout") && !found.Any(candidate => ReferenceEquals(candidate.Value, assignment.Value)))
            {
                var ownerName = LimitNames.QualifiedName(property.ContainingType);
                var isProvenTimeout = IsSystemOwner(ownerName) || IsTimeSpanType(property.Type);
                found.Add(new BoundCandidate(assignment.Value, "timeout", ImmutableArray<long>.Empty, property.OriginalDefinition, IsNameAssumption: !isProvenTimeout));
            }
        }

        private static void OfLoop(ILoopOperation loop, ValueFlow flow, List<BoundCandidate> found)
        {
            if (loop is IForEachLoopOperation forEach)
            {
                if (ValidityTests.StripConversions(forEach.Collection) is IInvocationOperation range && IsEnumerableRange(range))
                {
                    Add(found, ArgumentNamed(range, "count"), "foreach over Range", ImmutableArray<long>.Empty);
                }

                return;
            }

            var condition = loop switch
            {
                IForLoopOperation forLoop => forLoop.Condition,
                IWhileLoopOperation whileLoop => whileLoop.Condition,
                _ => null,
            };
            if (condition is null)
            {
                return;
            }

            var counters = CountersOf(loop);
            var memberCounters = MemberCountersOf(loop);
            CollectLoopModulusBounds(loop, counters, found);
            var retry = loop.Body.DescendantsAndSelf().OfType<ITryOperation>().Any(tryOperation => !tryOperation.Catches.IsEmpty);
            var usage = BodyUsage(loop, counters, flow);
            foreach (var part in LogicalParts(condition))
            {
                if (part is not IBinaryOperation comparison || !IsComparison(comparison))
                {
                    continue;
                }

                if (TryCounterAndBound(comparison, counters, out var bound)
                    || TryMemberCounterAndBound(comparison, memberCounters, out bound))
                {
                    if (Literals.IsZero(bound))
                    {
                        continue;
                    }

                    if (retry)
                    {
                        Add(found, bound, "retry loop", ImmutableArray<long>.Empty);
                    }
                    else
                    {
                        Add(found, bound, "loop", usage.FixedSizes);
                    }
                }
                else if (TryQuantityLoopBound(comparison, out var qtyBound) && !Literals.IsZero(qtyBound))
                {
                    Add(found, qtyBound, "loop", ImmutableArray<long>.Empty);
                }
            }
        }

        private static bool TryQuantityLoopBound(IBinaryOperation comparison, out IOperation bound)
        {
            var left = ValidityTests.StripConversions(comparison.LeftOperand);
            var right = ValidityTests.StripConversions(comparison.RightOperand);
            if (IsCollectionSizeRead(left) && !IsCollectionSizeRead(right))
            {
                bound = comparison.RightOperand;
                return true;
            }

            if (IsCollectionSizeRead(right) && !IsCollectionSizeRead(left))
            {
                bound = comparison.LeftOperand;
                return true;
            }

            bound = comparison;
            return false;
        }

        private static HashSet<ISymbol> MemberCountersOf(ILoopOperation loop)
        {
            var members = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var operation in loop.DescendantsAndSelf())
            {
                var target = operation switch
                {
                    IIncrementOrDecrementOperation increment => increment.Target,
                    ICompoundAssignmentOperation compound => compound.Target,
                    _ => null,
                };
                switch (ValidityTests.StripConversions(target))
                {
                    case IFieldReferenceOperation field:
                        members.Add(field.Field.OriginalDefinition);
                        break;
                    case IPropertyReferenceOperation { Property.IsIndexer: false } property:
                        members.Add(property.Property.OriginalDefinition);
                        break;
                    default:
                        break;
                }
            }

            return members;
        }

        private static bool TryMemberCounterAndBound(IBinaryOperation comparison, HashSet<ISymbol> memberCounters, out IOperation bound)
        {
            bound = comparison;
            if (memberCounters.Count == 0)
            {
                return false;
            }

            var leftSym = MemberSymbolOf(comparison.LeftOperand);
            var rightSym = MemberSymbolOf(comparison.RightOperand);
            if (leftSym is not null && memberCounters.Contains(leftSym))
            {
                bound = comparison.RightOperand;
                return true;
            }

            if (rightSym is not null && memberCounters.Contains(rightSym))
            {
                bound = comparison.LeftOperand;
                return true;
            }

            return false;
        }

        private static ISymbol? MemberSymbolOf(IOperation? operation) =>
            ValidityTests.StripConversions(operation) switch
            {
                IFieldReferenceOperation field => field.Field.OriginalDefinition,
                IPropertyReferenceOperation { Property.IsIndexer: false } property => property.Property.OriginalDefinition,
                _ => null,
            };

        private static bool IsCollectionSizeRead(IOperation? operation) =>
            operation is IPropertyReferenceOperation { Property.Name: "Count" or "Length" or "LongLength" };

        private static IEnumerable<IOperation> LogicalParts(IOperation condition)
        {
            var stripped = ValidityTests.StripConversions(condition);
            if (stripped is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr } logical)
            {
                foreach (var part in LogicalParts(logical.LeftOperand).Concat(LogicalParts(logical.RightOperand)))
                {
                    yield return part;
                }
            }
            else if (stripped is not null)
            {
                yield return stripped;
            }
        }

        // The loop's own variables and every local incremented anywhere in the loop.
        private static HashSet<ILocalSymbol> CountersOf(ILoopOperation loop)
        {
            var counters = new HashSet<ILocalSymbol>(loop.Locals, SymbolEqualityComparer.Default);
            foreach (var operation in loop.DescendantsAndSelf())
            {
                var target = operation switch
                {
                    IIncrementOrDecrementOperation increment => increment.Target,
                    ICompoundAssignmentOperation compound => compound.Target,
                    _ => null,
                };
                if (ValidityTests.StripConversions(target) is ILocalReferenceOperation local)
                {
                    counters.Add(local.Local);
                }
            }

            return counters;
        }

        private static bool TryCounterAndBound(IBinaryOperation comparison, HashSet<ILocalSymbol> counters, out IOperation bound)
        {
            var left = ValidityTests.StripConversions(comparison.LeftOperand);
            var right = ValidityTests.StripConversions(comparison.RightOperand);
            if (left is ILocalReferenceOperation l && counters.Contains(l.Local))
            {
                bound = comparison.RightOperand;
                return true;
            }

            if (right is ILocalReferenceOperation r && counters.Contains(r.Local))
            {
                bound = comparison.LeftOperand;
                return true;
            }

            bound = comparison;
            return false;
        }

        private static (bool UsesCounter, ImmutableArray<long> FixedSizes) BodyUsage(ILoopOperation loop, HashSet<ILocalSymbol> counters, ValueFlow flow)
        {
            var uses = false;
            var sizes = ImmutableArray.CreateBuilder<long>();
            bool IsCounter(IOperation operation) => ValidityTests.StripConversions(operation) is ILocalReferenceOperation local && counters.Contains(local.Local);
            bool ReadsCounter(IOperation operation) => operation.DescendantsAndSelf().Any(IsCounter);

            foreach (var operation in loop.Body.DescendantsAndSelf())
            {
                switch (operation)
                {
                    case IArrayElementReferenceOperation element when element.Indices.Any(ReadsCounter):
                        uses = true;
                        sizes.AddRange(FixedShape.SizesOf(element.ArrayReference, flow));
                        break;
                    case IPropertyReferenceOperation { Property.IsIndexer: true } indexer when indexer.Arguments.Any(argument => ReadsCounter(argument.Value)):
                        uses = true;
                        sizes.AddRange(FixedShape.SizesOf(indexer.Instance, flow));
                        break;
                    case IInvocationOperation call when IsAddition(call.TargetMethod.Name):
                        uses = true;
                        break;
                    case IInlineArrayAccessOperation inlineArray when ReadsCounter(inlineArray.Argument):
                        uses = true;
                        sizes.AddRange(FixedShape.SizesOf(inlineArray.Instance, flow));
                        break;
                    case IRangeOperation rangeOp when (rangeOp.LeftOperand is not null && ReadsCounter(rangeOp.LeftOperand))
                        || (rangeOp.RightOperand is not null && ReadsCounter(rangeOp.RightOperand)):
                        uses = true;
                        break;
                    case IReturnOperation { Kind: OperationKind.YieldReturn }:
                        uses = true;
                        break;
                    default:
                        break;
                }
            }

            sizes.AddRange(FixedShape.ShiftedWidths(loop.Body, IsCounter));
            return (uses, sizes.ToImmutable());
        }

        private static bool IsAddition(string name) =>
            name is "Add" or "AddRange" or "AddFirst" or "AddLast" or "Enqueue" or "Push" or "Append" or "AppendLine" or "Insert" or "TryAdd" or "TryEnqueue"
            || name.StartsWith("Write", StringComparison.Ordinal);

        // A remainder that feeds floating-point arithmetic is an operand of that arithmetic: it cannot be an index, a size or a bound.
        private static bool IsOnlyAnOperand(IOperation remainder)
        {
            for (var current = remainder.Parent; current is IParenthesizedOperation or IConversionOperation or IBinaryOperation; current = current.Parent)
            {
                if (current is IBinaryOperation { OperatorKind: not (BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide) })
                {
                    return false;
                }

                if (current.Type?.SpecialType is SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal)
                {
                    return true;
                }
            }

            return false;
        }

        private static void CollectLoopModulusBounds(ILoopOperation loop, HashSet<ILocalSymbol> counters, List<BoundCandidate> found)
        {
            if (counters.Count == 0)
            {
                return;
            }

            foreach (var remainder in loop.Body.DescendantsAndSelf().OfType<IBinaryOperation>())
            {
                if (remainder.OperatorKind != BinaryOperatorKind.Remainder)
                {
                    continue;
                }

                bool readsCounter = remainder.LeftOperand.DescendantsAndSelf()
                    .OfType<ILocalReferenceOperation>()
                    .Any(local => counters.Contains(local.Local));
                if (readsCounter && !IsOnlyAnOperand(remainder) && Literals.IntegerValue(remainder.RightOperand) is not (0 or 1 or 2 or -1 or -2))
                {
                    Add(found, remainder.RightOperand, "loop modulus", ImmutableArray<long>.Empty);
                }
            }
        }
    }
}
