using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Limits;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Narrower checks that turn unproven Informations into definite answers (a Warning or nothing) where the fact is provable
    /// from exact symbols, local control flow, and intra-compilation writes without raising default analysis limits.
    /// </summary>
    internal static class DefiniteNarrowingRules
    {
        private static readonly string[] BuiltInStringComparerProperties =
        {
            "Ordinal",
            "OrdinalIgnoreCase",
            "InvariantCulture",
            "InvariantCultureIgnoreCase",
            "CurrentCulture",
            "CurrentCultureIgnoreCase",
        };

        private static readonly string[] SealedCompareValueTypes =
        {
            "System.Guid",
            "System.DateTime",
            "System.DateTimeOffset",
            "System.TimeSpan",
            "System.Decimal",
            "System.Int32",
            "System.Int64",
            "System.Double",
            "System.Single",
            "System.Boolean",
            "System.Char",
            "System.Byte",
            "System.SByte",
            "System.Int16",
            "System.UInt16",
            "System.UInt32",
            "System.UInt64",
            "System.IntPtr",
            "System.UIntPtr",
        };

        private static readonly ConditionalWeakTable<Compilation, Lazy<Dictionary<INamedTypeSymbol, List<ImplicitObjectCreationExpressionSyntax>>>> ImplicitCreations = new();

        private static readonly ConditionalWeakTable<IOperation, ImmutableDictionary<ILocalSymbol, ImmutableArray<IOperation>>> LocalWritesByBody = new();

        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<ISymbol, bool>> FieldsWrittenLater = new();

        private static readonly ImmutableDictionary<ILocalSymbol, ImmutableArray<IOperation>> EmptyLocalWrites =
            ImmutableDictionary.Create<ILocalSymbol, ImmutableArray<IOperation>>(SymbolEqualityComparer.Default);

        private enum ProducerOrigin : byte
        {
            Unknown,
            NonNull,
            TypeTestNull,
        }

        private readonly struct ProducerKey : IEquatable<ProducerKey>
        {
            private readonly ISymbol _symbol;
            private readonly int _depth;

            public ProducerKey(ISymbol symbol, int depth)
            {
                _symbol = symbol;
                _depth = depth;
            }

            public bool Equals(ProducerKey other) =>
                _depth == other._depth && SymbolEqualityComparer.Default.Equals(_symbol, other._symbol);

            public override bool Equals(object? obj) => obj is ProducerKey other && Equals(other);

            public override int GetHashCode() =>
                unchecked((SymbolEqualityComparer.Default.GetHashCode(_symbol) * 397) ^ _depth);
        }

        private sealed class ProducerState
        {
            public HashSet<ISymbol> Visited { get; } = new(SymbolEqualityComparer.Default);

            public Dictionary<ProducerKey, ProducerOrigin> Memo { get; } = new();

            public bool HitCycle { get; set; }
        }

        /// <summary>
        /// True when an early-return refusal or replacement guards a non-pointer parameter with a null or empty check and returns a
        /// failure sentinel (<c>0</c>, <c>-1</c>, <c>""</c>, or an empty collection) while the skipped code is a single return of a
        /// call that consumes the tested parameter.
        /// </summary>
        internal static bool IsIndistinguishableFailureReturn(
            GuardKind kind,
            IOperation operation,
            bool firesWhenConditionFalse,
            IReadOnlyList<IOperation>? bypassedRegion,
            ISymbol? containing)
        {
            if (kind is not (GuardKind.Reject or GuardKind.Replace)
                || firesWhenConditionFalse
                || bypassedRegion is not [var onlyStatement]
                || operation is not IConditionalOperation { Syntax: IfStatementSyntax, WhenFalse: null } conditional
                || containing is not IMethodSymbol { ReturnsVoid: false, IsAsync: false } method
                || method.Parameters.Any(static parameter => parameter.RefKind is RefKind.Out or RefKind.Ref))
            {
                return false;
            }

            var failureValue = BareReturnedValue(conditional.WhenTrue);
            if (failureValue is null || !IsFailureSentinel(failureValue, method.ReturnType))
            {
                return false;
            }

            if (BareReturnedValue(onlyStatement) is not IInvocationOperation call)
            {
                return false;
            }

            var root = BodyRootOf(conditional);
            var localInits = CollectSingleInitializerLocals(root);
            var testedParameters = new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default);
            if (!CollectNullOrEmptyTestedParameters(conditional.Condition, localInits, testedParameters)
                || testedParameters.Count == 0)
            {
                return false;
            }

            return ReadsAnyParameter(call, localInits, testedParameters);
        }

        /// <summary>
        /// True when <paramref name="call"/> is an exact SDK .NET comparison or hashing operation that only inspects its receiver
        /// and arguments without retaining, mutating, or substituting them.
        /// </summary>
        internal static bool IsCompareOrHashOnlyCall(Compilation compilation, IInvocationOperation call)
        {
            var method = call.TargetMethod;
            if (method.ContainingType is not { } owner
                || method.Parameters.Any(static parameter => parameter.RefKind is RefKind.Ref or RefKind.Out))
            {
                return false;
            }

            if (owner.SpecialType == SpecialType.System_String && WellKnown.IsSdkType(compilation, owner, "System.String"))
            {
                return method.Name is "Equals" or "Compare" or "CompareOrdinal" or "CompareTo" or "GetHashCode";
            }

            if (owner.SpecialType == SpecialType.System_Object && WellKnown.IsSdkType(compilation, owner, "System.Object"))
            {
                return method.IsStatic && string.Equals(method.Name, "ReferenceEquals", StringComparison.Ordinal);
            }

            if (WellKnown.IsSdkType(compilation, owner, "System.StringComparer"))
            {
                return !method.IsStatic
                    && method.Name is "Equals" or "Compare" or "GetHashCode"
                    && IsBuiltInStringComparerInstance(compilation, call.Instance);
            }

            if (WellKnown.IsSdkType(compilation, owner, "System.HashCode"))
            {
                return method.IsStatic && string.Equals(method.Name, "Combine", StringComparison.Ordinal);
            }

            if (IsSealedCompareValueType(compilation, owner))
            {
                return method.Name is "Equals" or "Compare" or "CompareTo" or "GetHashCode";
            }

            return !method.IsStatic
                && method.Name is "Equals" or "GetHashCode"
                && IsDefaultBuiltInEqualityComparer(compilation, call.Instance);
        }

        /// <summary>
        /// True when the null side of <paramref name="value"/> (a property, a call, or a conditional access rooted at one) comes only
        /// from an explicit <c>return null</c> behind a type test, with every write of the property known inside <paramref name="compilation"/>.
        /// When <paramref name="isPackable"/> is <c>true</c>, members whose setters or constructors are exposed outside the assembly stay unproven.
        /// </summary>
        internal static bool IsNullOnlyFromTypeTestReturn(Compilation compilation, IOperation value, bool isPackable)
        {
            var state = new ProducerState();
            var unwrapped = ValidityTests.StripConversions(value);
            if (unwrapped is IConditionalAccessOperation access)
            {
                var left = ClassifyProducer(compilation, access.Operation, isPackable, state, depth: 0);
                var right = ClassifyConditionalAccessMember(compilation, access.WhenNotNull, isPackable, state, depth: 0);
                return left != ProducerOrigin.Unknown
                    && right != ProducerOrigin.Unknown
                    && (left == ProducerOrigin.TypeTestNull || right == ProducerOrigin.TypeTestNull);
            }

            return ClassifyProducer(compilation, unwrapped, isPackable, state, depth: 0) == ProducerOrigin.TypeTestNull;
        }

        /// <summary>
        /// Reads whether a skip's tested value or bypassed region reaches an input (a parameter or an enclosing loop element) through
        /// any chain of locals inside <paramref name="body"/>, using iterative linear graph traversal without a depth cap. For the
        /// tested value, a field written outside constructors and the result of a call that isn't pure are inputs too.
        /// </summary>
        internal static bool ReadsInputPastCap(
            IOperation body,
            IOperation operation,
            IReadOnlyList<IOperation>? bypassedRegion,
            ImmutableArray<LoopContext> loops,
            Compilation compilation,
            ISymbolFacts? symbolFacts)
        {
            var writes = LocalWritesByBody.GetValue(body, static key => CollectAllLocalWrites(key));
            var queue = new Queue<ILocalSymbol>();
            var visited = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);

            var tested = operation switch
            {
                IConditionalOperation conditional => conditional.Condition,
                ISwitchOperation switchStatement => switchStatement.Value,
                ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation switchExpr } => switchExpr.Value,
                _ => null,
            };
            Func<IOperation, bool> changes = node => CanChangeBetweenCalls(node, compilation, symbolFacts);
            if (tested is not null && (ScanForInput(tested, loops, queue, visited, changes) || DrainForInput(writes, loops, queue, visited, changes)))
            {
                return true;
            }

            if (bypassedRegion is not null)
            {
                for (var i = 0; i < bypassedRegion.Count; i++)
                {
                    if (ScanForInput(bypassedRegion[i], loops, queue, visited, static _ => false))
                    {
                        return true;
                    }
                }
            }

            return DrainForInput(writes, loops, queue, visited, static _ => false);
        }

        private static bool DrainForInput(
            ImmutableDictionary<ILocalSymbol, ImmutableArray<IOperation>> writes,
            ImmutableArray<LoopContext> loops,
            Queue<ILocalSymbol> queue,
            HashSet<ILocalSymbol> visited,
            Func<IOperation, bool> alsoInput)
        {
            while (queue.Count > 0)
            {
                var local = queue.Dequeue();
                if (!writes.TryGetValue(local, out var values))
                {
                    continue;
                }

                for (var i = 0; i < values.Length; i++)
                {
                    if (ScanForInput(values[i], loops, queue, visited, alsoInput))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // A field some code outside a constructor writes, or what a call that isn't pure answers.
        private static bool CanChangeBetweenCalls(IOperation node, Compilation compilation, ISymbolFacts? symbolFacts) => node switch
        {
            IFieldReferenceOperation field => IsWrittenLater(compilation, field.Field),
            IInvocationOperation { TargetMethod: { ReturnsVoid: false } target } =>
                !FactCalls.IsOperationTable(target.OriginalDefinition) && symbolFacts?.IsPure(target.OriginalDefinition) != true,
            _ => false,
        };

        // A write in a constructor of the field's own type sets up the object; any other write changes it later.
        private static bool IsWrittenLater(Compilation compilation, IFieldSymbol field) =>
            FieldsWrittenLater.GetValue(compilation, static _ => new ConcurrentDictionary<ISymbol, bool>(SymbolEqualityComparer.Default))
                .GetOrAdd(field.OriginalDefinition, key => SymbolReads.ReferencesTo(compilation, key)
                    .Any(name => FixedMembers.IsWritten(compilation, name) && !IsInOwnConstructor(compilation, name, key.ContainingType)));

        private static bool IsInOwnConstructor(Compilation compilation, SimpleNameSyntax name, INamedTypeSymbol owner) =>
            name.Ancestors().OfType<ConstructorDeclarationSyntax>().FirstOrDefault() is { } constructor
            && CompilationModels.Of(compilation, constructor.SyntaxTree).GetDeclaredSymbol(constructor) is { } declared
            && SymbolEqualityComparer.Default.Equals(declared.ContainingType.OriginalDefinition, owner.OriginalDefinition);

        private static IOperation? BareReturnedValue(IOperation branch) =>
            branch switch
            {
                IBlockOperation when BlockShapes.LoneStatementOf(branch) is { } only => BareReturnedValue(only),
                IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } value } => ValidityTests.StripConversions(value),
                _ => null,
            };

        private static bool IsFailureSentinel(IOperation value, ITypeSymbol returnType)
        {
            if (value.Type?.SpecialType == SpecialType.System_Boolean || ValidityTests.IsNullConstant(value))
            {
                return false;
            }

            if (LimitsCollector.IsIntegerType(returnType)
                && LimitsCollector.IsIntegerType(value.Type)
                && ConstantReads.BigIntegerOfOperation(value) is { } integer)
            {
                return integer.IsZero || integer == BigInteger.MinusOne;
            }

            return (returnType.SpecialType == SpecialType.System_String && IsEmptyStringConstant(value))
                || SiteColumnRules.IsEmptyValue(value);
        }

        // IOperation.ConstantValue.Value is an untyped object; empty string constants are checked directly here.
        [GuardBoundary]
        private static bool IsEmptyStringConstant(IOperation value) =>
            value.Type?.SpecialType == SpecialType.System_String
            && value.ConstantValue.HasValue
            && value.ConstantValue.Value is string text
            && text.Length == 0;

        private static IOperation BodyRootOf(IOperation start)
        {
            var current = start;
            while (current.Parent is { } parent && parent is not (IAnonymousFunctionOperation or ILocalFunctionOperation))
            {
                current = parent;
            }

            return current;
        }

        private static Dictionary<ILocalSymbol, IOperation> CollectSingleInitializerLocals(IOperation root)
        {
            var candidates = new Dictionary<ILocalSymbol, IOperation>(SymbolEqualityComparer.Default);
            var multiple = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            foreach (var node in NodesWithoutNestedFunctions(root))
            {
                switch (node)
                {
                    case IVariableDeclaratorOperation { Initializer.Value: { } init } declarator:
                        RecordSingleWrite(declarator.Symbol, init, candidates, multiple);
                        break;
                    case IAssignmentOperation assignment:
                        foreach (var target in assignment.Target.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                        {
                            multiple.Add(target.Local);
                            candidates.Remove(target.Local);
                        }

                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument:
                        foreach (var target in argument.Value.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                        {
                            multiple.Add(target.Local);
                            candidates.Remove(target.Local);
                        }

                        break;
                    default:
                        break;
                }
            }

            return candidates;
        }

        private static void RecordSingleWrite(
            ILocalSymbol local,
            IOperation value,
            Dictionary<ILocalSymbol, IOperation> candidates,
            HashSet<ILocalSymbol> multiple)
        {
            if (multiple.Contains(local))
            {
                return;
            }

            if (candidates.ContainsKey(local))
            {
                multiple.Add(local);
                candidates.Remove(local);
                return;
            }

            candidates[local] = value;
        }

        private static bool CollectNullOrEmptyTestedParameters(
            IOperation condition,
            Dictionary<ILocalSymbol, IOperation> localInits,
            HashSet<IParameterSymbol> testedParameters)
        {
            switch (ValidityTests.StripConversions(condition))
            {
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } orOp:
                    return CollectNullOrEmptyTestedParameters(orOp.LeftOperand, localInits, testedParameters)
                        && CollectNullOrEmptyTestedParameters(orOp.RightOperand, localInits, testedParameters);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } equals:
                    return RecordNullComparedParameter(equals.LeftOperand, equals.RightOperand, localInits, testedParameters)
                        || RecordNullComparedParameter(equals.RightOperand, equals.LeftOperand, localInits, testedParameters);
                case IIsPatternOperation { Pattern: IConstantPatternOperation constant } isPattern
                    when ValidityTests.IsNullConstant(ValidityTests.StripConversions(constant.Value)):
                    return RecordNullableParameter(isPattern.Value, localInits, testedParameters);
                case IInvocationOperation call when NullOrEmptyParameterOperand(call) is { } operand:
                    return RecordNullableParameter(operand, localInits, testedParameters);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } notOp
                    when ValidityTests.StripConversions(notOp.Operand) is IPropertyReferenceOperation { Instance: { } instance } propertyRef
                        && WellKnown.IsNullableProperty(propertyRef.Property, "HasValue"):
                    return RecordNullableParameter(instance, localInits, testedParameters);
                default:
                    return false;
            }
        }

        private static bool RecordNullComparedParameter(
            IOperation nullCandidate,
            IOperation parameterCandidate,
            Dictionary<ILocalSymbol, IOperation> localInits,
            HashSet<IParameterSymbol> testedParameters) =>
            ValidityTests.IsNullConstant(ValidityTests.StripConversions(nullCandidate))
            && RecordNullableParameter(parameterCandidate, localInits, testedParameters);

        private static IOperation? NullOrEmptyParameterOperand(IInvocationOperation call)
        {
            var method = call.TargetMethod;
            if (!method.IsStatic || method.ContainingType is not { } owner)
            {
                return null;
            }

            if (owner.SpecialType == SpecialType.System_String
                && method.Name is nameof(string.IsNullOrEmpty) or nameof(string.IsNullOrWhiteSpace)
                && call.Arguments is [var only])
            {
                return only.Value;
            }

            if (owner.SpecialType == SpecialType.System_Object
                && string.Equals(method.Name, "ReferenceEquals", StringComparison.Ordinal)
                && call.Arguments is [var first, var second])
            {
                if (ValidityTests.IsNullConstant(ValidityTests.StripConversions(first.Value)))
                {
                    return second.Value;
                }

                if (ValidityTests.IsNullConstant(ValidityTests.StripConversions(second.Value)))
                {
                    return first.Value;
                }
            }

            return null;
        }

        private static bool RecordNullableParameter(
            IOperation operand,
            Dictionary<ILocalSymbol, IOperation> localInits,
            HashSet<IParameterSymbol> testedParameters)
        {
            if (ResolveDirectParameter(operand, localInits) is not { } parameter
                || !IsNullableNonPointerParameter(parameter))
            {
                return false;
            }

            testedParameters.Add(parameter);
            return true;
        }

        private static IParameterSymbol? ResolveDirectParameter(
            IOperation operand,
            Dictionary<ILocalSymbol, IOperation> localInits)
        {
            var seen = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            var current = ValidityTests.StripConversions(operand);
            while (current is ILocalReferenceOperation local
                && seen.Add(local.Local)
                && localInits.TryGetValue(local.Local, out var init))
            {
                current = ValidityTests.StripConversions(init);
            }

            return current is IParameterReferenceOperation parameter ? parameter.Parameter : null;
        }

        private static bool IsNullableNonPointerParameter(IParameterSymbol parameter)
        {
            var type = parameter.Type;
            return type.TypeKind is not (TypeKind.Pointer or TypeKind.FunctionPointer)
                && (type.IsReferenceType
                    || type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T
                    || (type.TypeKind == TypeKind.TypeParameter && !type.IsValueType));
        }

        private static bool ReadsAnyParameter(
            IOperation root,
            Dictionary<ILocalSymbol, IOperation> localInits,
            HashSet<IParameterSymbol> testedParameters)
        {
            var seen = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            var queue = new Queue<IOperation>();
            queue.Enqueue(root);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var node in NodesWithoutNestedFunctions(current))
                {
                    if (node is IParameterReferenceOperation parameter && testedParameters.Contains(parameter.Parameter))
                    {
                        return true;
                    }

                    if (node is ILocalReferenceOperation local
                        && seen.Add(local.Local)
                        && localInits.TryGetValue(local.Local, out var init))
                    {
                        queue.Enqueue(init);
                    }
                }
            }

            return false;
        }

        private static IEnumerable<IOperation> NodesWithoutNestedFunctions(IOperation root)
        {
            var pending = new List<IOperation> { root };
            while (pending.Count > 0)
            {
                int last = pending.Count - 1;
                var current = pending[last];
                pending.RemoveAt(last);
                yield return current;
                if (current.ChildOperations.Count == 0)
                {
                    continue;
                }

                int start = pending.Count;
                foreach (var child in current.ChildOperations)
                {
                    if (child is not (IAnonymousFunctionOperation or ILocalFunctionOperation))
                    {
                        pending.Add(child);
                    }
                }

                for (int lo = start, hi = pending.Count - 1; lo < hi; lo++, hi--)
                {
                    var temp = pending[lo];
                    pending[lo] = pending[hi];
                    pending[hi] = temp;
                }
            }
        }

        private static bool IsBuiltInStringComparerInstance(Compilation compilation, IOperation? instance) =>
            ValidityTests.StripConversions(instance) is IPropertyReferenceOperation { Property: { IsStatic: true } property }
            && WellKnown.IsSdkType(compilation, property.ContainingType, "System.StringComparer")
            && BuiltInStringComparerProperties.Contains(property.Name, StringComparer.Ordinal);

        private static bool IsDefaultBuiltInEqualityComparer(Compilation compilation, IOperation? instance) =>
            ValidityTests.StripConversions(instance) is IPropertyReferenceOperation { Property: { IsStatic: true, Name: "Default", ContainingType: { } owner } }
            && WellKnown.IsSdkType(compilation, owner, "System.Collections.Generic.EqualityComparer`1")
            && owner.TypeArguments.Length == 1
            && IsSealedCompareValueTypeOrString(compilation, owner.TypeArguments[0]);

        private static bool IsSealedCompareValueTypeOrString(Compilation compilation, ITypeSymbol type) =>
            (type.SpecialType == SpecialType.System_String && WellKnown.IsSdkType(compilation, type, "System.String"))
            || IsSealedCompareValueType(compilation, type);

        private static bool IsSealedCompareValueType(Compilation compilation, ITypeSymbol type)
        {
            for (var i = 0; i < SealedCompareValueTypes.Length; i++)
            {
                if (WellKnown.IsSdkType(compilation, type, SealedCompareValueTypes[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private static ProducerOrigin ClassifyMemoized(
            ProducerState state,
            ISymbol symbol,
            int depth,
            Func<ProducerOrigin> compute)
        {
            var key = new ProducerKey(symbol, depth);
            if (state.Memo.TryGetValue(key, out var cached))
            {
                return cached;
            }

            if (!state.Visited.Add(symbol))
            {
                state.HitCycle = true;
                return ProducerOrigin.Unknown;
            }

            var outerCycle = state.HitCycle;
            state.HitCycle = false;
            try
            {
                var result = compute();
                if (!state.HitCycle)
                {
                    state.Memo[key] = result;
                }

                return result;
            }
            finally
            {
                state.HitCycle = outerCycle || state.HitCycle;
                state.Visited.Remove(symbol);
            }
        }

        private static ProducerOrigin ClassifyConditionalAccessMember(
            Compilation compilation,
            IOperation member,
            bool isPackable,
            ProducerState state,
            int depth) =>
            ValidityTests.StripConversions(member) switch
            {
                IInvocationOperation call => ClassifyMethodReturns(compilation, call.TargetMethod, isPackable, state, depth + 1),
                IPropertyReferenceOperation property => ClassifyProperty(compilation, property.Property, isPackable, state, depth + 1),
                _ => ProducerOrigin.Unknown,
            };

        private static ProducerOrigin ClassifyProducer(
            Compilation compilation,
            IOperation? operation,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            if (depth > AnalysisLimits.Current.CrossMethodDepth)
            {
                return ProducerOrigin.Unknown;
            }

            var stripped = ValidityTests.StripConversions(operation);
            if (stripped is null)
            {
                return ProducerOrigin.Unknown;
            }

            if (IsDefinitelyNonNullExpression(compilation, stripped))
            {
                return ProducerOrigin.NonNull;
            }

            return stripped switch
            {
                IInvocationOperation call => ClassifyMethodReturns(compilation, call.TargetMethod, isPackable, state, depth + 1),
                IPropertyReferenceOperation property => ClassifyProperty(compilation, property.Property, isPackable, state, depth + 1),
                ILocalReferenceOperation local => ClassifyLocal(compilation, local.Local, isPackable, state, depth + 1),
                IConditionalOperation conditional => ClassifyConditional(compilation, conditional, isPackable, state, depth + 1),
                ISwitchExpressionOperation switchExpr => ClassifySwitchExpression(compilation, switchExpr, isPackable, state, depth + 1),
                _ => ProducerOrigin.Unknown,
            };
        }

        private static bool IsDefinitelyNonNullExpression(Compilation compilation, IOperation expr)
        {
            switch (expr)
            {
                case IObjectCreationOperation:
                case IArrayCreationOperation:
                case ICollectionExpressionOperation:
                case ITypeOfOperation:
                case INameOfOperation:
                case IDelegateCreationOperation:
                case IAnonymousFunctionOperation:
                case IInterpolatedStringOperation:
                case IAnonymousObjectCreationOperation:
                case ITupleOperation:
                    return true;
                case ILiteralOperation:
                    return !ValidityTests.IsNullConstant(expr);
                case IDefaultValueOperation defaultOp:
                    return defaultOp.Type is { IsValueType: true } vt
                        && vt.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T;
                case IInvocationOperation call when WellKnown.IsSdkType(compilation, call.TargetMethod.ContainingType, "System.Array")
                    && string.Equals(call.TargetMethod.Name, "Empty", StringComparison.Ordinal):
                    return true;
                default:
                    return expr.Type is { IsValueType: true } type
                        && type.OriginalDefinition.SpecialType != SpecialType.System_Nullable_T
                        && expr is not IConditionalOperation
                        && expr is not ISwitchExpressionOperation;
            }
        }

        private static ProducerOrigin ClassifyConditional(
            Compilation compilation,
            IConditionalOperation conditional,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            if (conditional.WhenFalse is not { } whenFalse)
            {
                return ProducerOrigin.Unknown;
            }

            var whenTrue = ClassifyConditionalArm(compilation, conditional.Condition, conditional.WhenTrue, armIsTrue: true, isPackable, state, depth);
            if (whenTrue == ProducerOrigin.Unknown)
            {
                return ProducerOrigin.Unknown;
            }

            var other = ClassifyConditionalArm(compilation, conditional.Condition, whenFalse, armIsTrue: false, isPackable, state, depth);
            return JoinOrigins(whenTrue, other);
        }

        private static ProducerOrigin ClassifyConditionalArm(
            Compilation compilation,
            IOperation condition,
            IOperation arm,
            bool armIsTrue,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            var stripped = ValidityTests.StripConversions(arm);
            if (ValidityTests.IsNullConstant(stripped))
            {
                return ConditionImpliesTypeTest(condition, armIsTrue) ? ProducerOrigin.TypeTestNull : ProducerOrigin.Unknown;
            }

            return ClassifyProducer(compilation, stripped, isPackable, state, depth);
        }

        private static ProducerOrigin ClassifySwitchExpression(
            Compilation compilation,
            ISwitchExpressionOperation switchExpr,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            if (switchExpr.Arms.IsEmpty)
            {
                return ProducerOrigin.Unknown;
            }

            var hasTypePatternArm = switchExpr.Arms.Any(static arm => arm.Guard is null && IsTypePattern(arm.Pattern));
            var result = ProducerOrigin.NonNull;
            var allNonNullAreTypePatterns = true;
            foreach (var arm in switchExpr.Arms)
            {
                var value = ValidityTests.StripConversions(arm.Value);
                if (ValidityTests.IsNullConstant(value))
                {
                    if (!(arm.Guard is null && IsTypePattern(arm.Pattern)) && !IsDiscardOrVarPattern(arm.Pattern))
                    {
                        return ProducerOrigin.Unknown;
                    }

                    if (IsDiscardOrVarPattern(arm.Pattern) && (!hasTypePatternArm || !allNonNullAreTypePatterns))
                    {
                        return ProducerOrigin.Unknown;
                    }

                    result = JoinOrigins(result, ProducerOrigin.TypeTestNull);
                    continue;
                }

                if (arm.Guard is not null || !IsTypePattern(arm.Pattern))
                {
                    allNonNullAreTypePatterns = false;
                }

                result = JoinOrigins(result, ClassifyProducer(compilation, value, isPackable, state, depth));
                if (result == ProducerOrigin.Unknown)
                {
                    return ProducerOrigin.Unknown;
                }
            }

            return result;
        }

        private static ProducerOrigin ClassifyLocal(
            Compilation compilation,
            ILocalSymbol local,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            if (local.IsRef || local.DeclaringSyntaxReferences.IsEmpty)
            {
                return ProducerOrigin.Unknown;
            }

            var declaration = local.DeclaringSyntaxReferences[0].GetSyntax();
            if (!compilation.ContainsSyntaxTree(declaration.SyntaxTree))
            {
                return ProducerOrigin.Unknown;
            }

            var scopeSyntax = declaration.FirstAncestorOrSelf<BaseMethodDeclarationSyntax>() is { } method
                ? (SyntaxNode?)method.Body ?? method.ExpressionBody
                : declaration.FirstAncestorOrSelf<LocalFunctionStatementSyntax>() is { } localFn
                    ? (SyntaxNode?)localFn.Body ?? localFn.ExpressionBody
                    : null;
            if (scopeSyntax is null || CompilationModels.Of(compilation, scopeSyntax.SyntaxTree).GetOperation(scopeSyntax) is not { } scope)
            {
                return ProducerOrigin.Unknown;
            }

            return ClassifyMemoized(
                state,
                local,
                depth,
                () =>
                {
                    var writes = new List<IOperation>();
                    if (!CollectDirectLocalWrites(scope, local, writes) || HasNestedLocalWrite(scope, local) || writes.Count == 0)
                    {
                        return ProducerOrigin.Unknown;
                    }

                    var joined = ProducerOrigin.NonNull;
                    for (var i = 0; i < writes.Count; i++)
                    {
                        joined = JoinOrigins(joined, ClassifyProducer(compilation, writes[i], isPackable, state, depth));
                        if (joined == ProducerOrigin.Unknown)
                        {
                            return ProducerOrigin.Unknown;
                        }
                    }

                    return joined;
                });
        }

        private static bool CollectDirectLocalWrites(IOperation scope, ILocalSymbol local, List<IOperation> writes)
        {
            foreach (var node in NodesWithoutNestedFunctions(scope))
            {
                switch (node)
                {
                    case IVariableDeclaratorOperation { Initializer.Value: { } init } declarator
                        when SymbolEqualityComparer.Default.Equals(declarator.Symbol, local):
                        writes.Add(init);
                        break;
                    case ISimpleAssignmentOperation assignment
                        when ValidityTests.StripConversions(assignment.Target) is ILocalReferenceOperation target
                            && SymbolEqualityComparer.Default.Equals(target.Local, local):
                        writes.Add(assignment.Value);
                        break;
                    case IAssignmentOperation other
                        when other.Target.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(t => SymbolEqualityComparer.Default.Equals(t.Local, local)):
                        return false;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } arg
                        when arg.Value.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(t => SymbolEqualityComparer.Default.Equals(t.Local, local)):
                        return false;
                    default:
                        break;
                }
            }

            return true;
        }

        private static bool HasNestedLocalWrite(IOperation scope, ILocalSymbol local)
        {
            var pending = new Stack<(IOperation Node, bool InNested)>();
            pending.Push((scope, false));
            while (pending.Count > 0)
            {
                var (current, inNested) = pending.Pop();
                if (inNested && IsLocalWriteTo(current, local))
                {
                    return true;
                }

                var childInNested = inNested || current is IAnonymousFunctionOperation or ILocalFunctionOperation;
                foreach (var child in current.ChildOperations)
                {
                    pending.Push((child, childInNested));
                }
            }

            return false;
        }

        private static bool IsLocalWriteTo(IOperation operation, ILocalSymbol local) =>
            operation switch
            {
                IAssignmentOperation assignment => ContainsLocalReference(assignment.Target, local),
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument => ContainsLocalReference(argument.Value, local),
                _ => false,
            };

        private static bool ContainsLocalReference(IOperation root, ILocalSymbol local)
        {
            var pending = new Stack<IOperation>();
            pending.Push(root);
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                if (current is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, local))
                {
                    return true;
                }

                foreach (var child in current.ChildOperations)
                {
                    pending.Push(child);
                }
            }

            return false;
        }

        private static ProducerOrigin ClassifyMethodReturns(
            Compilation compilation,
            IMethodSymbol method,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            var definition = method.OriginalDefinition;
            if (depth > AnalysisLimits.Current.CrossMethodDepth
                || definition.ContainingType is not { } owner
                || definition.IsAbstract
                || definition.IsVirtual
                || (definition.IsOverride && !definition.IsSealed && !owner.IsSealed && !owner.IsValueType)
                || owner.TypeKind == TypeKind.Interface
                || definition.IsExtern
                || definition.IsAsync
                || definition.ReturnsVoid
                || !SymbolEqualityComparer.Default.Equals(definition.ContainingAssembly, compilation.Assembly)
                || definition.DeclarationsIn(compilation).IsEmpty)
            {
                return ProducerOrigin.Unknown;
            }

            return ClassifyMemoized(
                state,
                definition,
                depth,
                () =>
                {
                    var syntax = definition.DeclarationsIn(compilation)[0].GetSyntax();
                    var model = CompilationModels.Of(compilation, syntax.SyntaxTree);
                    if (ExpressionBodyOf(syntax) is { } arrowExpr)
                    {
                        var exprOp = model.GetOperation(arrowExpr);
                        return ClassifyProducer(compilation, exprOp, isPackable, state, depth);
                    }

                    if (BlockBodyOf(syntax) is not { } blockSyntax || model.GetOperation(blockSyntax) is not { } body)
                    {
                        return ProducerOrigin.Unknown;
                    }

                    return ClassifyBodyReturns(compilation, body, isPackable, state, depth);
                });
        }

        private static ProducerOrigin ClassifyBodyReturns(
            Compilation compilation,
            IOperation body,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            var returns = new List<IReturnOperation>();
            foreach (var node in NodesWithoutNestedFunctions(body))
            {
                if (node is IReturnOperation ret)
                {
                    returns.Add(ret);
                }
            }

            if (returns.Count == 0)
            {
                return ProducerOrigin.Unknown;
            }

            var joined = ProducerOrigin.NonNull;
            for (var i = 0; i < returns.Count; i++)
            {
                var ret = returns[i];
                if (ret.Kind != OperationKind.Return || ret.ReturnedValue is not { } returned)
                {
                    return ProducerOrigin.Unknown;
                }

                var stripped = ValidityTests.StripConversions(returned);
                if (ValidityTests.IsNullConstant(stripped))
                {
                    if (!IsReturnNullBehindTypeTest(ret, body))
                    {
                        return ProducerOrigin.Unknown;
                    }

                    joined = JoinOrigins(joined, ProducerOrigin.TypeTestNull);
                }
                else
                {
                    joined = JoinOrigins(joined, ClassifyProducer(compilation, stripped, isPackable, state, depth));
                }

                if (joined == ProducerOrigin.Unknown)
                {
                    return ProducerOrigin.Unknown;
                }
            }

            return joined;
        }

        private static ProducerOrigin ClassifyProperty(
            Compilation compilation,
            IPropertySymbol property,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            var definition = property.OriginalDefinition;
            if (depth > AnalysisLimits.Current.CrossMethodDepth
                || definition.IsIndexer
                || definition.ContainingType is not { } owner
                || definition.IsAbstract
                || definition.IsVirtual
                || (definition.IsOverride && !definition.IsSealed && !owner.IsSealed && !owner.IsValueType)
                || owner.TypeKind == TypeKind.Interface
                || !owner.IsDeclaredIn(compilation)
                || definition.DeclarationsIn(compilation).IsEmpty)
            {
                return ProducerOrigin.Unknown;
            }

            return ClassifyMemoized(
                state,
                definition,
                depth,
                () =>
                {
                    var declaration = definition.DeclarationsIn(compilation)[0].GetSyntax();
                    if (declaration is PropertyDeclarationSyntax propSyntax && !IsAutoPropertyDeclaration(propSyntax))
                    {
                        return definition.GetMethod is { } getter
                            ? ClassifyMethodReturns(compilation, getter, isPackable, state, depth)
                            : ProducerOrigin.Unknown;
                    }

                    if (isPackable && definition.SetMethod is { } setter && SymbolReads.IsExposed(setter))
                    {
                        return ProducerOrigin.Unknown;
                    }

                    return ClassifyAutoPropertyWrites(compilation, definition, owner, declaration, isPackable, state, depth);
                });
        }

        private static ProducerOrigin ClassifyAutoPropertyWrites(
            Compilation compilation,
            IPropertySymbol property,
            INamedTypeSymbol owner,
            SyntaxNode declaration,
            bool isPackable,
            ProducerState state,
            int depth)
        {
            var sawWrite = false;
            var result = ProducerOrigin.NonNull;

            if (declaration is PropertyDeclarationSyntax { Initializer.Value: { } initExpr })
            {
                var initOp = CompilationModels.Of(compilation, initExpr.SyntaxTree).GetOperation(initExpr);
                result = JoinOrigins(result, ClassifyProducer(compilation, initOp, isPackable, state, depth));
                if (result == ProducerOrigin.Unknown)
                {
                    return ProducerOrigin.Unknown;
                }

                sawWrite = true;
            }

            if (declaration is ParameterSyntax parameterSyntax)
            {
                var ctorParam = CompilationModels.Of(compilation, parameterSyntax.SyntaxTree).GetDeclaredSymbol(parameterSyntax) as IParameterSymbol;
                if (ctorParam is null)
                {
                    return ProducerOrigin.Unknown;
                }

                var ctorWrites = ClassifyRecordParameterWrites(compilation, owner, ctorParam, isPackable, state, depth, ref sawWrite);
                result = JoinOrigins(result, ctorWrites);
                if (result == ProducerOrigin.Unknown)
                {
                    return ProducerOrigin.Unknown;
                }
            }
            else if (!sawWrite)
            {
                return ProducerOrigin.Unknown;
            }

            var refWrites = ClassifyExplicitPropertyWrites(compilation, property, isPackable, state, depth, ref sawWrite);
            result = JoinOrigins(result, refWrites);
            return sawWrite ? result : ProducerOrigin.Unknown;
        }

        private static ProducerOrigin ClassifyRecordParameterWrites(
            Compilation compilation,
            INamedTypeSymbol owner,
            IParameterSymbol primaryParameter,
            bool isPackable,
            ProducerState state,
            int depth,
            ref bool sawWrite)
        {
            if (primaryParameter.ContainingSymbol is not IMethodSymbol primaryCtor)
            {
                return ProducerOrigin.Unknown;
            }

            if (isPackable && owner.InstanceConstructors.Any(ctor => !IsRecordCopyConstructor(ctor, owner) && SymbolReads.IsExposed(ctor)))
            {
                return ProducerOrigin.Unknown;
            }

            if (!owner.IsSealed && !owner.IsValueType && HasSubtypeInCompilation(compilation, owner))
            {
                return ProducerOrigin.Unknown;
            }

            var result = ProducerOrigin.NonNull;
            var creations = CollectCreationsOf(compilation, owner);
            for (var i = 0; i < creations.Count; i++)
            {
                var creation = creations[i];
                if (creation.Constructor is null || !SymbolEqualityComparer.Default.Equals(creation.Constructor.OriginalDefinition, primaryCtor.OriginalDefinition))
                {
                    return ProducerOrigin.Unknown;
                }

                var argument = creation.Arguments.FirstOrDefault(arg =>
                    SymbolEqualityComparer.Default.Equals(arg.Parameter?.OriginalDefinition, primaryParameter.OriginalDefinition));
                if (argument is null)
                {
                    return ProducerOrigin.Unknown;
                }

                result = JoinOrigins(result, ClassifyProducer(compilation, argument.Value, isPackable, state, depth));
                if (result == ProducerOrigin.Unknown)
                {
                    return ProducerOrigin.Unknown;
                }

                sawWrite = true;
            }

            foreach (var ctor in owner.InstanceConstructors)
            {
                if (IsRecordCopyConstructor(ctor, owner) || SymbolEqualityComparer.Default.Equals(ctor.OriginalDefinition, primaryCtor.OriginalDefinition))
                {
                    continue;
                }

                var ctorDecls = ctor.DeclarationsIn(compilation);
                if (ctorDecls.IsEmpty
                    || ctorDecls[0].GetSyntax() is not ConstructorDeclarationSyntax { Initializer: { } initializer }
                    || !initializer.ThisOrBaseKeyword.IsKind(SyntaxKind.ThisKeyword))
                {
                    return ProducerOrigin.Unknown;
                }
            }

            return result;
        }

        private static ProducerOrigin ClassifyExplicitPropertyWrites(
            Compilation compilation,
            IPropertySymbol property,
            bool isPackable,
            ProducerState state,
            int depth,
            ref bool sawWrite)
        {
            var result = ProducerOrigin.NonNull;
            foreach (var reference in SymbolReads.ReferencesTo(compilation, property))
            {
                SyntaxNode node = reference.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, reference)
                    ? access
                    : reference;
                if (node.Parent is AssignmentExpressionSyntax assignment && ReferenceEquals(assignment.Left, node))
                {
                    if (CompilationModels.Of(compilation, assignment.SyntaxTree).GetOperation(assignment) is not ISimpleAssignmentOperation simple)
                    {
                        return ProducerOrigin.Unknown;
                    }

                    result = JoinOrigins(result, ClassifyProducer(compilation, simple.Value, isPackable, state, depth));
                    if (result == ProducerOrigin.Unknown)
                    {
                        return ProducerOrigin.Unknown;
                    }

                    sawWrite = true;
                }
                else if (Facts.CrossMethod.CompilationFacts.IsWriteOrAlias(reference))
                {
                    // Every other way the property gets a value (a deconstruction, say) gives one that is not followed.
                    return ProducerOrigin.Unknown;
                }
            }

            return result;
        }

        private static List<IObjectCreationOperation> CollectCreationsOf(Compilation compilation, INamedTypeSymbol owner)
        {
            var ownerDef = owner.OriginalDefinition;
            var results = new List<IObjectCreationOperation>();
            var seen = new HashSet<SyntaxNode>();

            foreach (var reference in SymbolReads.ReferencesTo(compilation, ownerDef))
            {
                SyntaxNode node = reference;
                while (node.Parent is QualifiedNameSyntax qualified && ReferenceEquals(qualified.Right, node))
                {
                    node = qualified;
                }

                if (node.Parent is ObjectCreationExpressionSyntax creation && ReferenceEquals(creation.Type, node) && seen.Add(creation))
                {
                    if (CompilationModels.Of(compilation, creation.SyntaxTree).GetOperation(creation) is IObjectCreationOperation op
                        && SymbolEqualityComparer.Default.Equals(op.Type?.OriginalDefinition, ownerDef))
                    {
                        results.Add(op);
                    }
                }
            }

            var implicitMap = ImplicitCreations.GetValue(
                compilation,
                static key => new Lazy<Dictionary<INamedTypeSymbol, List<ImplicitObjectCreationExpressionSyntax>>>(() => BuildImplicitCreationMap(key))).Value;
            if (implicitMap.TryGetValue(ownerDef, out var implicits))
            {
                for (var i = 0; i < implicits.Count; i++)
                {
                    var syntax = implicits[i];
                    if (seen.Add(syntax) && CompilationModels.Of(compilation, syntax.SyntaxTree).GetOperation(syntax) is IObjectCreationOperation op)
                    {
                        results.Add(op);
                    }
                }
            }

            return results;
        }

        private static Dictionary<INamedTypeSymbol, List<ImplicitObjectCreationExpressionSyntax>> BuildImplicitCreationMap(Compilation compilation)
        {
            var map = new Dictionary<INamedTypeSymbol, List<ImplicitObjectCreationExpressionSyntax>>(SymbolEqualityComparer.Default);
            foreach (var tree in ProgramIndex.Of(compilation).Trees)
            {
                var root = tree.Tree.GetRoot();
                var model = CompilationModels.Of(compilation, tree.Tree);
                foreach (var creation in root.DescendantNodes().OfType<ImplicitObjectCreationExpressionSyntax>())
                {
                    if (model.GetOperation(creation) is IObjectCreationOperation { Type: INamedTypeSymbol created })
                    {
                        var key = created.OriginalDefinition;
                        if (!map.TryGetValue(key, out var list))
                        {
                            list = new List<ImplicitObjectCreationExpressionSyntax>();
                            map[key] = list;
                        }

                        list.Add(creation);
                    }
                }
            }

            return map;
        }

        private static bool HasSubtypeInCompilation(Compilation compilation, INamedTypeSymbol owner)
        {
            foreach (var reference in SymbolReads.ReferencesTo(compilation, owner.OriginalDefinition))
            {
                SyntaxNode node = reference;
                while (node.Parent is QualifiedNameSyntax qualified && ReferenceEquals(qualified.Right, node))
                {
                    node = qualified;
                }

                if (node.Parent is BaseTypeSyntax)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsRecordCopyConstructor(IMethodSymbol constructor, INamedTypeSymbol owner) =>
            constructor.IsImplicitlyDeclared
            && owner.IsRecord
            && constructor.Parameters.Length == 1
            && SymbolEqualityComparer.Default.Equals(constructor.Parameters[0].Type.OriginalDefinition, owner.OriginalDefinition);

        private static bool IsAutoPropertyDeclaration(PropertyDeclarationSyntax declaration) =>
            declaration.ExpressionBody is null
            && declaration.AccessorList is { } list
            && list.Accessors.All(static accessor => accessor.Body is null && accessor.ExpressionBody is null);

        private static ExpressionSyntax? ExpressionBodyOf(SyntaxNode syntax) =>
            syntax switch
            {
                BaseMethodDeclarationSyntax method => method.ExpressionBody?.Expression,
                LocalFunctionStatementSyntax local => local.ExpressionBody?.Expression,
                AccessorDeclarationSyntax accessor => accessor.ExpressionBody?.Expression,
                ArrowExpressionClauseSyntax arrow => arrow.Expression,
                _ => null,
            };

        private static BlockSyntax? BlockBodyOf(SyntaxNode syntax) =>
            syntax switch
            {
                BaseMethodDeclarationSyntax method => method.Body,
                LocalFunctionStatementSyntax local => local.Body,
                AccessorDeclarationSyntax accessor => accessor.Body,
                _ => null,
            };

        private static bool IsReturnNullBehindTypeTest(IReturnOperation returned, IOperation methodBody)
        {
            if (returned.Parent is not { } parent)
            {
                return false;
            }

            IOperation child = returned;
            var current = parent;
            while (true)
            {
                if (current is IConditionalOperation conditional)
                {
                    if (ReferenceEquals(child, conditional.WhenTrue) && ConditionImpliesTypeTest(conditional.Condition, whenTrue: true))
                    {
                        return true;
                    }

                    if (ReferenceEquals(child, conditional.WhenFalse) && ConditionImpliesTypeTest(conditional.Condition, whenTrue: false))
                    {
                        return true;
                    }
                }
                else if (current is IBlockOperation block && child is IReturnOperation)
                {
                    var index = IndexOfOperation(block.Operations, child);
                    if (index > 0 && PrecedingExitingTypeTestGuard(block.Operations, index))
                    {
                        return true;
                    }
                }
                else if (current is ISwitchCaseOperation switchCase)
                {
                    if (switchCase.Clauses.Any(static clause => clause is IPatternCaseClauseOperation { Guard: null } patternClause && IsTypePattern(patternClause.Pattern)))
                    {
                        return true;
                    }

                    if (switchCase.Clauses.Any(static clause => clause is IDefaultCaseClauseOperation)
                        && switchCase.Parent is ISwitchOperation switchOp
                        && SwitchCasesAreAllTypePatterns(switchOp, switchCase))
                    {
                        return true;
                    }
                }

                if (ReferenceEquals(current, methodBody) || current.Parent is not { } next)
                {
                    break;
                }

                child = current;
                current = next;
            }

            return false;
        }

        private static int IndexOfOperation(ImmutableArray<IOperation> operations, IOperation target)
        {
            for (var i = 0; i < operations.Length; i++)
            {
                if (ReferenceEquals(operations[i], target))
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool PrecedingExitingTypeTestGuard(ImmutableArray<IOperation> statements, int returnIndex)
        {
            for (var i = returnIndex - 1; i >= 0; i--)
            {
                if (statements[i] is IConditionalOperation guard)
                {
                    if (guard.WhenFalse is null
                        && AlwaysExits(guard.WhenTrue)
                        && ConditionImpliesTypeTest(guard.Condition, whenTrue: false))
                    {
                        return true;
                    }

                    return false;
                }

                // A statement that can return, a search say, decides too: what follows it answers for what it did not find.
                if (NodesWithoutNestedFunctions(statements[i]).Any(node => node is IReturnOperation))
                {
                    return false;
                }
            }

            return false;
        }

        private static bool SwitchCasesAreAllTypePatterns(ISwitchOperation switchOp, ISwitchCaseOperation defaultCase)
        {
            var sawTypePattern = false;
            foreach (var section in switchOp.Cases)
            {
                if (ReferenceEquals(section, defaultCase))
                {
                    continue;
                }

                if (!section.Clauses.All(static clause => clause is IPatternCaseClauseOperation { Guard: null } pattern && IsTypePattern(pattern.Pattern)))
                {
                    return false;
                }

                sawTypePattern = true;
            }

            return sawTypePattern;
        }

        private static bool AlwaysExits(IOperation operation) =>
            operation switch
            {
                IReturnOperation or IThrowOperation => true,
                IBlockOperation block => block.Operations.Any(AlwaysExits),
                IConditionalOperation { WhenFalse: { } whenFalse } conditional => AlwaysExits(conditional.WhenTrue) && AlwaysExits(whenFalse),
                _ => false,
            };

        private static bool ConditionImpliesTypeTest(IOperation condition, bool whenTrue)
        {
            switch (ValidityTests.StripConversions(condition))
            {
                case IParenthesizedOperation parenthesized:
                    return ConditionImpliesTypeTest(parenthesized.Operand, whenTrue);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not:
                    return ConditionImpliesTypeTest(not.Operand, !whenTrue);
                case IIsTypeOperation:
                    return true;
                case IIsPatternOperation isPattern:
                    return IsTypePattern(isPattern.Pattern is INegatedPatternOperation negated ? negated.Pattern : isPattern.Pattern);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } and:
                    return whenTrue
                        ? ConditionImpliesTypeTest(and.LeftOperand, whenTrue: true) || ConditionImpliesTypeTest(and.RightOperand, whenTrue: true)
                        : ConditionImpliesTypeTest(and.LeftOperand, whenTrue: false) && ConditionImpliesTypeTest(and.RightOperand, whenTrue: false);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } or:
                    return whenTrue
                        ? ConditionImpliesTypeTest(or.LeftOperand, whenTrue: true) && ConditionImpliesTypeTest(or.RightOperand, whenTrue: true)
                        : ConditionImpliesTypeTest(or.LeftOperand, whenTrue: false) || ConditionImpliesTypeTest(or.RightOperand, whenTrue: false);
                default:
                    return false;
            }
        }

        private static bool IsTypePattern(IPatternOperation pattern) =>
            pattern switch
            {
                ITypePatternOperation => true,
                IDeclarationPatternOperation { MatchedType: not null, Syntax: DeclarationPatternSyntax } => true,
                IRecursivePatternOperation { MatchedType: not null, Syntax: RecursivePatternSyntax { Type: not null } } => true,
                _ => false,
            };

        private static bool IsDiscardOrVarPattern(IPatternOperation pattern) =>
            pattern is IDiscardPatternOperation or IDeclarationPatternOperation { Syntax: VarPatternSyntax };

        private static ProducerOrigin JoinOrigins(ProducerOrigin left, ProducerOrigin right)
        {
            if (left == ProducerOrigin.Unknown || right == ProducerOrigin.Unknown)
            {
                return ProducerOrigin.Unknown;
            }

            return left == ProducerOrigin.TypeTestNull || right == ProducerOrigin.TypeTestNull
                ? ProducerOrigin.TypeTestNull
                : ProducerOrigin.NonNull;
        }

        private static ImmutableDictionary<ILocalSymbol, ImmutableArray<IOperation>> CollectAllLocalWrites(IOperation body)
        {
            var writes = new Dictionary<ILocalSymbol, List<IOperation>>(SymbolEqualityComparer.Default);
            foreach (var operation in body.DescendantsAndSelf())
            {
                switch (operation)
                {
                    case IVariableDeclaratorOperation { Initializer: { } initializer } declarator:
                        AddLocalWrite(writes, declarator.Symbol, initializer.Value);
                        break;
                    case ISimpleAssignmentOperation or ICompoundAssignmentOperation or ICoalesceAssignmentOperation or IDeconstructionAssignmentOperation:
                        var assignment = (IAssignmentOperation)operation;
                        foreach (var target in assignment.Target.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                        {
                            AddLocalWrite(writes, target.Local, assignment.Value);
                        }

                        break;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument when argument.Parent is { } call:
                        foreach (var target in argument.Value.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                        {
                            AddLocalWrite(writes, target.Local, call);
                        }

                        break;
                    case IDeclarationPatternOperation { DeclaredSymbol: ILocalSymbol declared } when PatternSource(operation) is { } source:
                        AddLocalWrite(writes, declared, source);
                        break;
                    case IRecursivePatternOperation { DeclaredSymbol: ILocalSymbol recursive } when PatternSource(operation) is { } source:
                        AddLocalWrite(writes, recursive, source);
                        break;
                    case IListPatternOperation { DeclaredSymbol: ILocalSymbol listed } when PatternSource(operation) is { } source:
                        AddLocalWrite(writes, listed, source);
                        break;
                    case IForEachLoopOperation forEach:
                        foreach (var element in forEach.Locals)
                        {
                            AddLocalWrite(writes, element, forEach.Collection);
                        }

                        break;
                    default:
                        break;
                }
            }

            return FreezeLocalWrites(writes);
        }

        private static ImmutableDictionary<ILocalSymbol, ImmutableArray<IOperation>> FreezeLocalWrites(Dictionary<ILocalSymbol, List<IOperation>> writes)
        {
            if (writes.Count == 0)
            {
                return EmptyLocalWrites;
            }

            var builder = ImmutableDictionary.CreateBuilder<ILocalSymbol, ImmutableArray<IOperation>>(SymbolEqualityComparer.Default);
            foreach (var entry in writes)
            {
                builder.Add(entry.Key, entry.Value.ToImmutableArray());
            }

            return builder.ToImmutable();
        }

        private static void AddLocalWrite(Dictionary<ILocalSymbol, List<IOperation>> writes, ILocalSymbol local, IOperation value)
        {
            if (!writes.TryGetValue(local, out var list))
            {
                list = new List<IOperation>();
                writes[local] = list;
            }

            list.Add(value);
        }

        private static IOperation? PatternSource(IOperation pattern)
        {
            for (var parent = pattern.Parent; parent is not null; parent = parent.Parent)
            {
                switch (parent)
                {
                    case IIsPatternOperation isPattern:
                        return isPattern.Value;
                    case ISwitchOperation switchStatement:
                        return switchStatement.Value;
                    case ISwitchExpressionOperation switchExpression:
                        return switchExpression.Value;
                    default:
                        break;
                }
            }

            return null;
        }

        private static bool ScanForInput(
            IOperation root,
            ImmutableArray<LoopContext> loops,
            Queue<ILocalSymbol> queue,
            HashSet<ILocalSymbol> visited,
            Func<IOperation, bool> alsoInput)
        {
            foreach (var node in root.DescendantsAndSelf())
            {
                if (node is IParameterReferenceOperation || alsoInput(node))
                {
                    return true;
                }

                for (var i = 0; i < loops.Length; i++)
                {
                    if (ReadsElementOf(node, loops[i]))
                    {
                        return true;
                    }
                }

                if (node is ILocalReferenceOperation local)
                {
                    for (var i = 0; i < loops.Length; i++)
                    {
                        if (loops[i].Declares(local.Local))
                        {
                            return true;
                        }
                    }

                    if (visited.Add(local.Local))
                    {
                        queue.Enqueue(local.Local);
                    }
                }
            }

            return false;
        }

        private static bool ReadsElementOf(IOperation operation, LoopContext loop)
        {
            if (loop.IsForEach)
            {
                return operation is ILocalReferenceOperation reference && loop.Declares(reference.Local);
            }

            return operation switch
            {
                IArrayElementReferenceOperation element => element.Indices.Any(index => ReferencesAny(index, loop)),
                IPropertyReferenceOperation { Property.IsIndexer: true } indexer => indexer.Arguments.Any(argument => ReferencesAny(argument.Value, loop)),
                _ => false,
            };
        }

        private static bool ReferencesAny(IOperation operation, LoopContext loop) =>
            operation.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(reference => loop.Declares(reference.Local));
    }
}
