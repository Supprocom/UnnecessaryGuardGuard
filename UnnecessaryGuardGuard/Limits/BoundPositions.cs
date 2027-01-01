using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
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

        private static bool IsOwner(ITypeSymbol? type, params string[] metadataNames) => WellKnown.IsLibraryType(type, metadataNames);

        private static readonly string[] IndexedPredicates = { "Where", "TakeWhile", "SkipWhile", "Select" };

        // Owners (metadata names, resolved from the compilation's references), method, parameter. B3: truncation. Each one is a member of the exact .NET type
        // the documentation names; a method of another type that happens to share the name is not a truncation.
        private static readonly (string[] Owners, string Method, string Parameter)[] Truncations =
        {
            (new[] { "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1" }, "Slice", "length"),
            (new[] { "System.String" }, "Substring", "length"),
            (new[] { "System.String" }, "Remove", "startIndex"),
            (new[] { "System.MemoryExtensions" }, "AsSpan", "length"),
            (new[] { "System.MemoryExtensions" }, "AsMemory", "length"),
            (new[] { "System.Array" }, "Copy", "length"),
            (new[] { "System.String", "System.Collections.Generic.List`1", "System.Text.StringBuilder" }, "CopyTo", "count"),
            (new[] { "System.Buffer" }, "BlockCopy", "count"),
            (new[] { "System.Buffer" }, "MemoryCopy", "sourceBytesToCopy"),
            (new[] { "System.Text.Encoding" }, "GetString", "count"),
            (new[] { "System.Array" }, "Resize", "newSize"),
        };

        private static readonly string[] SpanLikeTypes =
        {
            "System.Span`1",
            "System.ReadOnlySpan`1",
            "System.Memory`1",
            "System.ReadOnlyMemory`1",
            "System.ArraySegment`1",
        };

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
                    OfCreation(creation, flow.Compilation, found);
                    break;
                case ILoopOperation loop:
                    OfLoop(loop, flow, found);
                    break;
                case IRangeOperation { RightOperand: { } end } when !IsFromEnd(end):
                    found.Add(new BoundCandidate(end, "range end", null));
                    break;
                case ISimpleAssignmentOperation assignment:
                    OfAssignment(assignment, flow.Compilation, found);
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

        private static void Add(List<BoundCandidate> found, IOperation? value, string position)
        {
            if (value is not null && !found.Any(candidate => ReferenceEquals(candidate.Value, value)))
            {
                found.Add(new BoundCandidate(value, position, null));
            }
        }

        // A P/Invoke (DllImport) or a LibraryImport method. The attribute is the type the compilation's references define (resolved by its metadata name and compared as a symbol); a type of the same full name declared in source is not it.
        private static bool IsNativeImport(IMethodSymbol method, Compilation? compilation)
        {
            if (method.GetDllImportData() is not null)
            {
                return true;
            }

            if (compilation is null
                || UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(compilation, "System.Runtime.InteropServices.LibraryImportAttribute") is not { } libraryImport
                || SymbolEqualityComparer.Default.Equals(libraryImport.ContainingAssembly, compilation.Assembly))
            {
                return false;
            }

            return method.GetAttributes().Any(attribute => SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, libraryImport));
        }

        private static bool IsTimeSpanType(ITypeSymbol? type) =>
            IsOwner(type, "System.TimeSpan");

        // A timeout is a TimeSpan by its type, or a parameter or property of an SDK member that SdkTimeouts lists by documentation ID (and, for a
        // parameter, its name within that member), because the member's documentation says it is one. A listed parameter counts only when
        // its type can hold a duration.
        internal static bool IsTimeoutParameter(IParameterSymbol parameter, Compilation? compilation) =>
            IsTimeSpanType(parameter.Type)
            || (compilation is not null && CanHoldADuration(parameter.Type) && DotNetAssemblies.ShipsWithSdk(compilation, parameter.ContainingSymbol)
                && SdkTimeouts.Members.Contains(parameter.ContainingSymbol.OriginalDefinition.GetDocumentationCommentId() + "#" + parameter.Name));

        private static bool CanHoldADuration(ITypeSymbol type)
        {
            var value = type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : type;
            return IsTimeSpanType(value) || value.SpecialType is SpecialType.System_Int16 or SpecialType.System_Int32 or SpecialType.System_Int64
                or SpecialType.System_UInt16 or SpecialType.System_UInt32 or SpecialType.System_UInt64
                or SpecialType.System_Single or SpecialType.System_Double or SpecialType.System_Decimal;
        }

        // A zero handed to the analysed code's own `TimeSpan?` parameter is a chosen limit where it reaches a wait, as into a `TimeSpan` one.

        // UGG override: UGG7001
        // Why: the 1 is the .NET declaration Nullable<T>: its one type argument is what is asked to be a time span.
        private static bool IsTimeoutArgument(IArgumentOperation argument, Compilation? compilation) =>
            argument.Parameter is { } parameter
            && (IsTimeoutParameter(parameter, compilation)
                || (parameter.Type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T, TypeArguments: [var underlying] }
                    && IsTimeSpanType(underlying)
                    && compilation is not null
                    && TimeLimitFlow.IsOwn(parameter, compilation)
                    && ValidityTests.StripConversions(argument.Value) is { } value
                    && Literals.IsZeroTimeSpanValue(value)));

        internal static bool IsTimeoutProperty(IPropertySymbol property, Compilation? compilation) =>
            IsTimeSpanType(property.Type)
            || (compilation is not null && DotNetAssemblies.ShipsWithSdk(compilation, property)
                && SdkTimeouts.Members.Contains(property.OriginalDefinition.GetDocumentationCommentId() ?? string.Empty));

        private static void OfInvocation(IInvocationOperation invocation, IOperation root, ValueFlow flow, List<BoundCandidate> found)
        {
            var method = invocation.TargetMethod;
            var owner = method.ContainingType;
            var name = method.Name;
            var walked = invocation.Instance ?? invocation.Arguments.FirstOrDefault()?.Value;

            if (IsNativeImport(method, flow.Compilation))
            {
                // A literal passed to a native function: its meaning (a device ordinal, an attribute id, a flag) comes from a library outside the code, so the developer writes its source, configures it, or overrides it.
                foreach (var argument in invocation.Arguments)
                {
                    Add(found, argument.Value, "extern argument");
                }

                return;
            }

            // A Take whose kept items are only asked what the whole would answer alike bounds nothing.
            if (IsOwner(owner, LinqOwners) && !TakenCounts.LosesNothing(invocation))
            {
                if (name is "Take" or "TakeLast" or "Skip" or "SkipLast")
                {
                    Add(found, ArgumentNamed(invocation, "count"), name);
                }
                else if (string.Equals(name, "Chunk", StringComparison.Ordinal))
                {
                    Add(found, ArgumentNamed(invocation, "size"), name);
                }
                else if (IndexedPredicates.Contains(name, StringComparer.Ordinal))
                {
                    OfIndexedPredicate(invocation, found);
                }
                else if (string.Equals(name, "Range", StringComparison.Ordinal) && !IsDirectParallelOrForeachRange(invocation))
                {
                    Add(found, ArgumentNamed(invocation, "count"), "Enumerable.Range");
                }
            }
            else if (IsOwner(owner, "System.Collections.Generic.List`1") && name is "GetRange" or "RemoveRange")
            {
                Add(found, ArgumentNamed(invocation, "count"), name);
            }
            else if (IsOwner(owner, "System.Runtime.InteropServices.CollectionsMarshal") && string.Equals(name, "SetCount", StringComparison.Ordinal))
            {
                Add(found, ArgumentNamed(invocation, "count"), name);
            }

            OfTruncation(invocation, flow.Compilation, found);
            OfTimeLimit(invocation, owner, root, flow.Compilation, found);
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
                // Why: the source of the 2 is the delegate shape the call takes: a predicate or comparer lambda (Func<T, T, bool>-like, Comparison<T>) has exactly two parameters.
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
                        Add(found, comparison.RightOperand, "indexed " + invocation.TargetMethod.Name);
                    }
                    else if (right is IParameterReferenceOperation r && SymbolEqualityComparer.Default.Equals(r.Parameter, index))
                    {
                        Add(found, comparison.LeftOperand, "indexed " + invocation.TargetMethod.Name);
                    }
                }
            }
        }

        private static bool IsComparison(IBinaryOperation binary) =>
            binary.OperatorKind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan
                or BinaryOperatorKind.GreaterThanOrEqual or BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals;

        private static void OfTruncation(IInvocationOperation invocation, Compilation? compilation, List<BoundCandidate> found)
        {
            var method = invocation.TargetMethod;
            foreach (var (ruleOwners, ruleMethod, parameter) in Truncations)
            {
                if (!string.Equals(method.Name, ruleMethod, StringComparison.Ordinal)
                    || !WellKnown.IsType(method.ContainingType, compilation, ruleOwners))
                {
                    continue;
                }

                // UGG override: UGG7001
                // Why: the source of the 1 is the .NET signature the rule matches: Remove(item) of List<T> and ICollection<T> takes exactly one parameter; the count is method.Parameters of the candidate.
                if (string.Equals(ruleMethod, "Remove", StringComparison.Ordinal) && method.Parameters is not [_])
                {
                    continue;
                }

                Add(found, ArgumentNamed(invocation, parameter), method.Name);
            }

            if (string.Equals(method.Name, "SetLength", StringComparison.Ordinal) && LimitNames.IsOrDerivesFrom(method.ContainingType, "System.IO.Stream"))
            {
                Add(found, ArgumentNamed(invocation, "value"), "SetLength");
            }
        }

        private static void OfTimeLimit(IInvocationOperation invocation, ITypeSymbol? owner, IOperation root, Compilation? compilation, List<BoundCandidate> found)
        {
            var method = invocation.TargetMethod;
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET signature of `System.Diagnostics.Process.WaitForExit(int milliseconds)`, which takes one timeout argument (distinct from parameterless `WaitForExit()`).
            if (IsOwner(owner, "System.Diagnostics.Process") && string.Equals(method.Name, "WaitForExit", StringComparison.Ordinal) && invocation.Arguments is [var waitArgument])
            {
                Add(found, waitArgument.Value, "WaitForExit");
            }
            else if (IsOwner(owner, "System.Threading.CancellationTokenSource") && string.Equals(method.Name, "CancelAfter", StringComparison.Ordinal))
            {
                Add(found, invocation.Arguments.FirstOrDefault()?.Value, "CancelAfter");
            }
            else if (IsOwner(owner, "System.Threading.Tasks.Task") && string.Equals(method.Name, "Delay", StringComparison.Ordinal))
            {
                var delayPosition = IsOperandOfWhenAny(invocation, root) ? "Task.Delay in WhenAny" : "Task.Delay";
                Add(found, invocation.Arguments.FirstOrDefault()?.Value, delayPosition);
            }
            else if (IsOwner(owner, "System.Threading.Timer") && string.Equals(method.Name, "Change", StringComparison.Ordinal))
            {
                OfTimer(invocation.Arguments, found);
            }

            foreach (var argument in invocation.Arguments)
            {
                if (IsTimeoutArgument(argument, compilation))
                {
                    Add(found, argument.Value, "timeout");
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
            && IsOwner(call.TargetMethod.ContainingType, "System.Threading.Tasks.Task");

        private static void OfParallelAndRange(IInvocationOperation invocation, ITypeSymbol? owner, List<BoundCandidate> found)
        {
            var method = invocation.TargetMethod;
            if (IsOwner(owner, "System.Threading.Tasks.Parallel"))
            {
                if (string.Equals(method.Name, "For", StringComparison.Ordinal))
                {
                    Add(found, ArgumentNamed(invocation, "toExclusive"), "Parallel.For");
                }
                else if (string.Equals(method.Name, "ForEach", StringComparison.Ordinal)
                    && invocation.Arguments.Length > 0
                    && ValidityTests.StripConversions(invocation.Arguments[0].Value) is IInvocationOperation range
                    && IsEnumerableRange(range))
                {
                    Add(found, ArgumentNamed(range, "count"), "Parallel.ForEach over Range");
                }
            }
        }

        private static bool IsEnumerableRange(IInvocationOperation invocation) =>
            string.Equals(invocation.TargetMethod.Name, "Range", StringComparison.Ordinal)
            && IsOwner(invocation.TargetMethod.ContainingType, "System.Linq.Enumerable");

        private static void OfCreation(IObjectCreationOperation creation, Compilation? compilation, List<BoundCandidate> found)
        {
            var type = creation.Type;
            // UGG override: UGG7001
            // Why: the source of the 1 is the .NET single-parameter timeout constructors `CancellationTokenSource(int millisecondsDelay)` and `CancellationTokenSource(TimeSpan delay)`.
            if (IsOwner(type, "System.Threading.CancellationTokenSource") && creation.Arguments is [var millisecondsArgument])
            {
                Add(found, millisecondsArgument.Value, "new CancellationTokenSource");
            }
            else if (CutOfArray(creation) is { } cut)
            {
                Add(found, cut.Length, "new " + creation.Type?.Name);
            }
            else if (IsOwner(type, "System.Threading.Timer"))
            {
                OfTimer(creation.Arguments, found);
            }

            foreach (var argument in creation.Arguments)
            {
                if (IsTimeoutArgument(argument, compilation))
                {
                    Add(found, argument.Value, "timeout");
                }
                else if (creation.Constructor is { } constructor && compilation is not null && DotNetAssemblies.ShipsWithSdk(compilation, constructor)
                    && argument.Parameter is { Type.SpecialType: SpecialType.System_Int32 } size
                    && SdkSizes.Members.Contains(constructor.OriginalDefinition.GetDocumentationCommentId() + "#" + size.Name))
                {
                    Add(found, argument.Value, "new " + creation.Type?.Name);
                }
            }
        }

        // The array and the length of a span, memory or segment made over a part of an array.
        internal static (IOperation Array, IOperation Length)? CutOfArray(IObjectCreationOperation creation)
        {
            var type = creation.Type;
            if (!IsOwner(type, SpanLikeTypes) || creation.Constructor?.Parameters.FirstOrDefault()?.Type is not IArrayTypeSymbol)
            {
                return null;
            }

            var parameter = IsOwner(type, "System.ArraySegment`1") ? "count" : "length";
            var length = creation.Arguments.FirstOrDefault(argument => string.Equals(argument.Parameter?.Name, parameter, StringComparison.Ordinal))?.Value;
            var array = creation.Arguments.FirstOrDefault(argument => argument.Parameter is { Ordinal: 0 })?.Value;
            return array is not null && length is not null ? (array, length) : null;
        }

        // The interval of a Timer, as a constructor argument or as Timer.Change: a limit of the caller's own unless the documentation gives the value a meaning.
        private static void OfTimer(ImmutableArray<IArgumentOperation> arguments, List<BoundCandidate> found)
        {
            foreach (var argument in arguments)
            {
                if (argument.Parameter is { Name: "dueTime" or "period" } parameter)
                {
                    Add(found, argument.Value, "Timer " + parameter.Name);
                }
            }
        }

        private static void OfArrayCreation(IArrayCreationOperation array, List<BoundCandidate> found)
        {
            foreach (var dimension in array.DimensionSizes)
            {
                if (!dimension.IsImplicit && !Literals.IsZero(dimension))
                {
                    Add(found, dimension, "array size");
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
                    Add(found, sizeOp, "stackalloc size");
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
                && IsOwner(call.TargetMethod.ContainingType, "System.Threading.Tasks.Parallel");
        }

        private static void OfAssignment(ISimpleAssignmentOperation assignment, Compilation? compilation, List<BoundCandidate> found)
        {
            if (ValidityTests.StripConversions(assignment.Target) is not IPropertyReferenceOperation { Property.IsIndexer: false } target)
            {
                return;
            }

            var property = target.Property;
            if (string.Equals(property.Name, "Length", StringComparison.Ordinal)
                && IsOwner(property.ContainingType, "System.Text.StringBuilder"))
            {
                Add(found, assignment.Value, "StringBuilder.Length");
            }
            else if (IsTimeoutProperty(property, compilation) && !found.Any(candidate => ReferenceEquals(candidate.Value, assignment.Value)))
            {
                found.Add(new BoundCandidate(assignment.Value, "timeout", property.OriginalDefinition));
            }
        }

        private static void OfLoop(ILoopOperation loop, ValueFlow flow, List<BoundCandidate> found)
        {
            if (loop is IForEachLoopOperation forEach)
            {
                if (ValidityTests.StripConversions(forEach.Collection) is IInvocationOperation range && IsEnumerableRange(range))
                {
                    Add(found, ArgumentNamed(range, "count"), "foreach over Range");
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
            CollectLoopStepBounds(loop, condition, found);
            var retry = loop.Body.DescendantsAndSelf().OfType<ITryOperation>().Any(tryOperation => !tryOperation.Catches.IsEmpty);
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
                        Add(found, bound, "retry loop");
                    }
                    else
                    {
                        Add(found, bound, "loop");
                    }
                }
                else if (TryQuantityLoopBound(comparison, out var qtyBound) && !Literals.IsZero(qtyBound))
                {
                    Add(found, qtyBound, "loop");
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
            operation is IPropertyReferenceOperation property
            && property.SemanticModel?.Compilation is { } compilation
            && IdentityUse.PropertyFact(property.Property, property.Instance?.Type, compilation) is not null;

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
                if (readsCounter && !IsOnlyAnOperand(remainder))
                {
                    Add(found, remainder.RightOperand, "loop modulus");
                }
            }
        }

        private static void CollectLoopStepBounds(ILoopOperation loop, IOperation condition, List<BoundCandidate> found)
        {
            var testedSymbols = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var node in condition.DescendantsAndSelf())
            {
                switch (node)
                {
                    case ILocalReferenceOperation local:
                        testedSymbols.Add(local.Local);
                        break;
                    case IFieldReferenceOperation field:
                        testedSymbols.Add(field.Field.OriginalDefinition);
                        break;
                    case IPropertyReferenceOperation { Property.IsIndexer: false } property:
                        testedSymbols.Add(property.Property.OriginalDefinition);
                        break;
                    default:
                        break;
                }
            }

            if (loop is IForLoopOperation forLoop)
            {
                foreach (var step in forLoop.AtLoopBottom.SelectMany(op => op.DescendantsAndSelf()).OfType<ICompoundAssignmentOperation>())
                {
                    if (IsStepOperator(step.OperatorKind) && !Literals.IsZero(step.Value))
                    {
                        Add(found, step.Value, "loop step");
                    }
                }
            }

            foreach (var step in loop.Body.DescendantsAndSelf().OfType<ICompoundAssignmentOperation>())
            {
                if (!IsStepOperator(step.OperatorKind) || Literals.IsZero(step.Value) || EnclosingLoop(step) != loop)
                {
                    continue;
                }

                var targetSym = ValidityTests.StripConversions(step.Target) switch
                {
                    ILocalReferenceOperation local => (ISymbol?)local.Local,
                    IFieldReferenceOperation field => field.Field.OriginalDefinition,
                    IPropertyReferenceOperation { Property.IsIndexer: false } property => property.Property.OriginalDefinition,
                    _ => null,
                };
                if (targetSym is not null && testedSymbols.Contains(targetSym))
                {
                    Add(found, step.Value, "loop step");
                }
            }
        }

        private static bool IsStepOperator(BinaryOperatorKind kind) =>
            kind is BinaryOperatorKind.Add or BinaryOperatorKind.Subtract
                or BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide
                or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift;

        private static ILoopOperation? EnclosingLoop(IOperation operation)
        {
            for (var current = operation.Parent; current is not null; current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return null;
                }

                if (current is ILoopOperation loop)
                {
                    return loop;
                }
            }

            return null;
        }
    }
}
