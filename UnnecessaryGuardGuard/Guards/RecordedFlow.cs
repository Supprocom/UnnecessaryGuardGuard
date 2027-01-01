using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// Follows the value itself (not what is derived from it) from where it is produced to where it ends. Only the language's own
    /// operations carry a value on: conversion, parentheses, <c>??</c>, the arms of <c>?:</c>, <c>await</c>, interpolation, <c>+</c> concatenation,
    /// assignment and initialization (the target's reads are followed), a source method's parameter (its reads are followed), a
    /// creation's stored members and a return (every caller is followed). A print or log call is a sink only when the fallback is a non-empty text. An argument of a call without a body, that is no sink,
    /// is unfollowable: a call may change or lose the value. A language operation that only uses the value (comparison, arithmetic,
    /// a condition, a member read) ends the path silently.
    /// </summary>
    internal static class RecordedFlow
    {
        /// <summary>Follows the value of <paramref name="coalesce"/> from where it is produced to where it ends.</summary>
        public static Flow Of(Compilation compilation, ICoalesceOperation coalesce) => Of(compilation, coalesce, coalesce.Value, ConstantFold.Folded.OfConstant(coalesce.WhenNull.Type, coalesce.WhenNull.ConstantValue));

        /// <summary>The same for <c>x.GetValueOrDefault()</c> (<paramref name="node"/> is the call, <paramref name="value"/> is x): it is <c>x ?? 0</c>, whose fallback is <paramref name="fallback"/>.</summary>
        public static Flow Of(Compilation compilation, IOperation node, IOperation value, ConstantFold.Folded fallback) => new Walk(compilation, LeftOf(value), fallback).Value(node, depth: 0);

        private static SyntaxNode LeftOf(IOperation value) => (ValidityTests.StripConversions(value) ?? value).Syntax;

        /// <summary>
        /// The left operand of a coalesce read again and carried, as it is, into a call or creation argument (or thrown): each such passing on
        /// is followed. Null when the operand is not passed on. Silent when one passing on is a proven drop, Loud when every one reaches a
        /// sink, otherwise unfollowable.
        /// </summary>
        public static Flow? PassedOn(Compilation compilation, ICoalesceOperation coalesce) =>
            PassedOn(compilation, coalesce, coalesce.Value, ConstantFold.Folded.OfConstant(coalesce.WhenNull.Type, coalesce.WhenNull.ConstantValue));

        /// <summary>The same for <c>x.GetValueOrDefault()</c>: x read again and carried on, as it is.</summary>
        public static Flow? PassedOn(Compilation compilation, IOperation node, IOperation value, ConstantFold.Folded fallback)
        {
            var left = ValidityTests.StripConversions(value) ?? value;
            IOperation root = node;
            while (root.Parent is { } up)
            {
                root = up;
            }

            var flows = new List<Flow>();
            foreach (var other in root.DescendantsAndSelf())
            {
                if (ReferenceEquals(other, left) || other.Kind != left.Kind || !other.Syntax.IsEquivalentTo(left.Syntax, topLevel: false) || IsInside(other, node))
                {
                    continue;
                }

                var top = other;
                while (top.Parent is { } parent && parent is not ICoalesceOperation && Walk.Carries(top, parent))
                {
                    top = parent;
                }

                if (top.Parent is IArgumentOperation or IThrowOperation)
                {
                    flows.Add(new Walk(compilation, LeftOf(value), fallback, isPassedOn: true).Value(other, depth: 0));
                }
            }

            if (flows.Count == 0)
            {
                return null;
            }

            return flows.Any(flow => flow.End == FlowEnd.Silent) ? new Flow(FlowEnd.Silent) : EveryPath(flows);
        }

        private static bool IsInside(IOperation node, IOperation ancestor)
        {
            for (var current = node; current is not null; current = current.Parent)
            {
                if (ReferenceEquals(current, ancestor))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The ends of several paths taken together: all loud is loud, all silent is silent, anything else is unfollowable: a drop on one path proves nothing while another path ends where the follower cannot see.</summary>
        public static Flow EveryPath(IReadOnlyList<Flow> flows)
        {
            if (flows.Count == 0)
            {
                return new Flow(FlowEnd.Silent);
            }

            if (flows.All(flow => flow.End == FlowEnd.Loud))
            {
                return flows[0];
            }

            return flows.All(flow => flow.End == FlowEnd.Silent) ? new Flow(FlowEnd.Silent) : new Flow(FlowEnd.Unfollowable, flows.Select(flow => flow.End == FlowEnd.Unfollowable ? flow.Via : null).FirstOrDefault(via => via is not null) ?? "the paths end differently: " + flows.Count(flow => flow.End == FlowEnd.Loud).ToString(CultureInfo.InvariantCulture) + " reach a sink, " + flows.Count(flow => flow.End == FlowEnd.Silent).ToString(CultureInfo.InvariantCulture) + " end without one", flows.Any(flow => flow.ThroughCall));
        }

        private sealed class Walk
        {
            private enum SlotKind : byte
            {
                Element,
                TupleElement,
                Return,
            }

            private sealed record SlotFrame(SlotKind Kind, int TupleIndex, SlotFrame? Next, int Depth)
            {
                public static SlotFrame ForElement(SlotFrame? next) => new(SlotKind.Element, -1, next, next is null ? 1 : next.Depth + 1);

                public static SlotFrame ForTupleElement(int index, SlotFrame? next) => new(SlotKind.TupleElement, index, next, next is null ? 1 : next.Depth + 1);

                public static SlotFrame ForReturn(SlotFrame? next) => new(SlotKind.Return, -1, next, next is null ? 1 : next.Depth + 1);
            }

            private readonly struct ActiveKey
            {
                public ActiveKey(ISymbol symbol, SlotFrame? slot)
                {
                    Symbol = symbol;
                    Slot = slot;
                }

                public ISymbol Symbol { get; }

                public SlotFrame? Slot { get; }
            }

            private sealed class ActiveKeyComparer : IEqualityComparer<ActiveKey>
            {
                public static readonly ActiveKeyComparer Instance = new();

                public bool Equals(ActiveKey x, ActiveKey y) =>
                    SymbolEqualityComparer.Default.Equals(x.Symbol, y.Symbol)
                    && (x.Slot is null ? y.Slot is null : x.Slot.Equals(y.Slot));

                public int GetHashCode(ActiveKey obj) =>
                    unchecked((SymbolEqualityComparer.Default.GetHashCode(obj.Symbol) * 397) ^ (obj.Slot?.GetHashCode() ?? 0));
            }

            private readonly struct MemoKey
            {
                public MemoKey(ActiveKey target, SyntaxTree tree, Microsoft.CodeAnalysis.Text.TextSpan span)
                {
                    Target = target;
                    Tree = tree;
                    Span = span;
                }

                public ActiveKey Target { get; }

                public SyntaxTree Tree { get; }

                public Microsoft.CodeAnalysis.Text.TextSpan Span { get; }
            }

            private sealed class MemoKeyComparer : IEqualityComparer<MemoKey>
            {
                public static readonly MemoKeyComparer Instance = new();

                public bool Equals(MemoKey x, MemoKey y) =>
                    ActiveKeyComparer.Instance.Equals(x.Target, y.Target)
                    && ReferenceEquals(x.Tree, y.Tree)
                    && x.Span == y.Span;

                public int GetHashCode(MemoKey obj) =>
                    (ActiveKeyComparer.Instance.GetHashCode(obj.Target), System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj.Tree), obj.Span.GetHashCode()).GetHashCode();
            }

            private readonly struct DepthMemoKey
            {
                public DepthMemoKey(MemoKey memo, int depth)
                {
                    Memo = memo;
                    Depth = depth;
                }

                public MemoKey Memo { get; }

                public int Depth { get; }
            }

            private sealed class DepthMemoKeyComparer : IEqualityComparer<DepthMemoKey>
            {
                public static readonly DepthMemoKeyComparer Instance = new();

                public bool Equals(DepthMemoKey x, DepthMemoKey y) =>
                    x.Depth == y.Depth && MemoKeyComparer.Instance.Equals(x.Memo, y.Memo);

                public int GetHashCode(DepthMemoKey obj) =>
                    (MemoKeyComparer.Instance.GetHashCode(obj.Memo), obj.Depth).GetHashCode();
            }

            private readonly struct MemoEntry
            {
                public MemoEntry(Flow result, int usedDepth, HashSet<ActiveKey>? entered)
                {
                    Result = result;
                    UsedDepth = usedDepth;
                    Entered = entered;
                }

                public Flow Result { get; }

                public int UsedDepth { get; }

                public HashSet<ActiveKey>? Entered { get; }
            }

            private readonly Compilation _compilation;
            private readonly HashSet<ActiveKey> _active = new(ActiveKeyComparer.Instance);
            private readonly Dictionary<MemoKey, MemoEntry> _symbolMemo = new(MemoKeyComparer.Instance);
            private readonly Dictionary<DepthMemoKey, MemoEntry> _depthTruncatedMemo = new(DepthMemoKeyComparer.Instance);

            private readonly SyntaxNode _left;
            private readonly ConstantFold.Folded _default;
            private readonly bool _isPassedOn;
            private ISymbol? _holder;
            private bool _hitCycle;
            private bool _hitDepthCap;
            private int _maxDepthReached;
            private HashSet<ActiveKey>? _entered;

            public Walk(Compilation compilation, SyntaxNode left, ConstantFold.Folded defaultValue, bool isPassedOn = false)
            {
                _compilation = compilation;
                _left = left;
                _default = defaultValue;
                _isPassedOn = isPassedOn;
            }

            public Flow Value(IOperation start, int depth) =>
                ValueOrSkip(start, depth, slot: null) ?? new Flow(FlowEnd.Silent);

            private Flow? ValueOrSkip(IOperation start, int depth, SlotFrame? slot)
            {
                var maxDepth = AnalysisLimits.Current.CrossMethodDepth;
                if (IsPastDepthCap(depth, slot, maxDepth))
                {
                    return DepthCapReached(maxDepth);
                }

                var top = start;
                while (top.Parent is { } parent && Carries(top, parent, slot))
                {
                    top = parent;
                }

                return top.Parent switch
                {
                    IThrowOperation thrown => slot is null ? Loud("throw", thrown.Syntax) : new Flow(FlowEnd.Silent),
                    IArgumentOperation argument => Argument(argument, depth, slot),
                    IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => Symbol(declarator.Symbol, declarator.Syntax, depth + 1, slot),
                    IVariableDeclaratorOperation declarator => Symbol(declarator.Symbol, declarator.Syntax, depth + 1, slot),
                    IAssignmentOperation assignment when ReferenceEquals(assignment.Value, top) => TargetOrSkip(assignment, depth, slot),
                    IFieldInitializerOperation initializer => EveryPath(initializer.InitializedFields.Select(field => Symbol(field, initializer.Syntax, depth + 1, slot)).ToList()),
                    IPropertyInitializerOperation initializer => EveryPath(initializer.InitializedProperties.Select(property => Symbol(property, initializer.Syntax, depth + 1, slot)).ToList()),
                    IArrayInitializerOperation initializer => ArrayInitializer(initializer, depth, slot),
                    ICollectionExpressionOperation collection => ValueOrSkip(collection, depth, SlotFrame.ForElement(slot)),
                    ISpreadOperation { Parent: ICollectionExpressionOperation spreadCollection } when slot?.Kind == SlotKind.Element => ValueOrSkip(spreadCollection, depth, slot),
                    ITupleOperation tuple when !IsDeconstructionTarget(tuple) => TupleElement(tuple, top, depth, slot),
                    IReturnOperation { Kind: OperationKind.Return } => Returned(top, depth, slot),
                    IBlockOperation or IMethodBodyBaseOperation => Returned(top, depth, slot),
                    IExpressionStatementOperation => new Flow(FlowEnd.Silent),
                    IForEachLoopOperation loop when ReferenceEquals(loop.Collection, top) =>
                        slot?.Kind == SlotKind.Element ? ForEachElement(loop, depth, slot.Next) : new Flow(FlowEnd.Silent),
                    INameOfOperation => slot is null ? new Flow(FlowEnd.Silent) : null,
                    IArrayElementReferenceOperation element when slot?.Kind == SlotKind.Element && ReferenceEquals(element.ArrayReference, top) =>
                        IsAssignmentTarget(element) ? null : ValueOrSkip(element, depth, slot.Next),
                    IArrayElementReferenceOperation element when !ReferenceEquals(element.ArrayReference, top) =>
                        slot is null ? new Flow(FlowEnd.Silent) : null,
                    IPropertyReferenceOperation property when slot?.Kind == SlotKind.Element && property.Property.IsIndexer && ReferenceEquals(property.Instance, top) =>
                        IsAssignmentTarget(property) ? null : ValueOrSkip(property, depth, slot.Next),
                    IFieldReferenceOperation field when slot?.Kind == SlotKind.TupleElement && ReferenceEquals(field.Instance, top) && field.Field.ContainingType is { IsTupleType: true } tupleType =>
                        MatchesTupleElement(tupleType, field.Field, slot.TupleIndex) ? ValueOrSkip(field, depth, slot.Next) : null,
                    IInvocationOperation call when ReferenceEquals(call.Instance, top) => InstanceCall(call, slot, depth),
                    IBinaryOperation or IUnaryOperation or IIsPatternOperation or ISwitchOperation => slot is null ? new Flow(FlowEnd.Silent) : null,
                    IConditionalOperation conditional when ReferenceEquals(conditional.Condition, top) => slot is null ? new Flow(FlowEnd.Silent) : null,
                    IMemberReferenceOperation member when ReferenceEquals(member.Instance, top) && member is IPropertyReferenceOperation or IFieldReferenceOperation => slot is null ? new Flow(FlowEnd.Silent) : null,
                    _ => Unnamed("the value goes to a consumer of kind " + ConsumerKind(top) + " that is not followed", top.Syntax),
                };
            }

            internal static bool Carries(IOperation current, IOperation parent) =>
                parent switch
                {
                    IConversionOperation or IParenthesizedOperation or ICoalesceOperation or IAwaitOperation => true,
                    IInterpolatedStringContentOperation or IInterpolationOperation or IInterpolatedStringOperation => true,
                    IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } sum => sum.Type?.SpecialType == SpecialType.System_String,
                    IArrayInitializerOperation { Parent: IArrayCreationOperation arrayCreation } => IsImplicitParamsArray(arrayCreation),
                    IArrayCreationOperation arrayCreation => IsImplicitParamsArray(arrayCreation),
                    IConditionalOperation conditional => !ReferenceEquals(conditional.Condition, current),
                    ISwitchExpressionArmOperation arm => ReferenceEquals(arm.Value, current),
                    IConditionalAccessOperation access => ReferenceEquals(access.WhenNotNull, current),
                    ISwitchExpressionOperation => true,
                    _ => false,
                };

            private static bool Carries(IOperation current, IOperation parent, SlotFrame? slot) =>
                slot is null
                    ? Carries(current, parent)
                    : parent switch
                    {
                        IConversionOperation or IParenthesizedOperation or ICoalesceOperation or IAwaitOperation => true,
                        IConditionalOperation conditional => !ReferenceEquals(conditional.Condition, current),
                        ISwitchExpressionArmOperation arm => ReferenceEquals(arm.Value, current),
                        IConditionalAccessOperation access => ReferenceEquals(access.WhenNotNull, current),
                        ISwitchExpressionOperation => true,
                        _ => false,
                    };

            private static bool IsImplicitParamsArray(IOperation operation)
            {
                if (operation is not IArrayCreationOperation { IsImplicit: true })
                {
                    return false;
                }

                var current = operation.Parent;
                while (current is IConversionOperation or IParenthesizedOperation)
                {
                    current = current.Parent;
                }

                return current is IArgumentOperation;
            }

            private Flow? InstanceCall(IInvocationOperation call, SlotFrame? slot, int depth)
            {
                if (slot?.Kind == SlotKind.Return
                    && call.TargetMethod.MethodKind == MethodKind.DelegateInvoke)
                {
                    return ValueOrSkip(call, depth, slot.Next);
                }

                if (slot is null && DefiniteNarrowingRules.IsCompareOrHashOnlyCall(_compilation, call))
                {
                    return Loud("compare or hash", call.Syntax);
                }

                return Stopped(call.TargetMethod, call.Syntax);
            }

            private Flow? ArrayInitializer(IArrayInitializerOperation initializer, int depth, SlotFrame? slot)
            {
                IOperation current = initializer;
                while (current.Parent is IArrayInitializerOperation outer)
                {
                    current = outer;
                }

                return current.Parent is IArrayCreationOperation creation
                    ? ValueOrSkip(creation, depth, SlotFrame.ForElement(slot))
                    : Unnamed("the value goes to a consumer of kind " + ConsumerKind(initializer) + " that is not followed", initializer.Syntax);
            }

            private Flow? TupleElement(ITupleOperation tuple, IOperation element, int depth, SlotFrame? slot)
            {
                for (var i = 0; i < tuple.Elements.Length; i++)
                {
                    if (ReferenceEquals(tuple.Elements[i], element))
                    {
                        return ValueOrSkip(tuple, depth, SlotFrame.ForTupleElement(i, slot));
                    }
                }

                return Unnamed("a tuple element whose index was not found", tuple.Syntax);
            }

            private Flow ForEachElement(IForEachLoopOperation loop, int depth, SlotFrame? slot)
            {
                var target = loop.LoopControlVariable;
                var excluded = target.Syntax;
                return target switch
                {
                    IVariableDeclaratorOperation declarator => Symbol(declarator.Symbol, excluded, depth + 1, slot),
                    ILocalReferenceOperation local => Symbol(local.Local, excluded, depth + 1, slot),
                    IDeclarationExpressionOperation { Expression: ITupleOperation tuple } => DeconstructAllTupleElements(tuple, excluded, depth, slot),
                    ITupleOperation tuple => DeconstructAllTupleElements(tuple, excluded, depth, slot),
                    _ => Unnamed("a foreach iteration variable that is not followed", excluded),
                };
            }

            private Flow DeconstructAllTupleElements(ITupleOperation tuple, SyntaxNode writing, int depth, SlotFrame? slot) =>
                EveryPath(tuple.Elements.Select(element => DeconstructElement(element, writing, depth, slot)).ToList());

            private static bool IsDeconstructionTarget(ITupleOperation tuple)
            {
                IOperation current = tuple;
                while (current.Parent is IDeclarationExpressionOperation or ITupleOperation)
                {
                    current = current.Parent;
                }

                return current.Parent is IAssignmentOperation assignment && ReferenceEquals(assignment.Target, current);
            }

            private static bool IsAssignmentTarget(IOperation node) =>
                node.Parent is IAssignmentOperation assignment && ReferenceEquals(assignment.Target, node);

            private static bool MatchesTupleElement(INamedTypeSymbol tupleType, IFieldSymbol field, int index) =>
                index >= 0
                && index < tupleType.TupleElements.Length
                && (SymbolEqualityComparer.Default.Equals(tupleType.TupleElements[index], field)
                    || SymbolEqualityComparer.Default.Equals(tupleType.TupleElements[index], field.CorrespondingTupleField));

            private static IAnonymousFunctionOperation? EnclosingAnonymousFunction(IOperation start)
            {
                for (var current = start.Parent; current is not null; current = current.Parent)
                {
                    if (current is IAnonymousFunctionOperation lambda)
                    {
                        return lambda;
                    }

                    if (current is ILocalFunctionOperation or IMethodBodyBaseOperation)
                    {
                        return null;
                    }
                }

                return null;
            }

            private static Flow Loud(string kind, SyntaxNode at)
            {
                var line = at.GetLocation().GetLineSpan();
                return new Flow(FlowEnd.Loud, "reaches " + kind + " at " + System.IO.Path.GetFileName(line.Path) + ":" + (line.StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture));
            }

            private Flow Stopped(IMethodSymbol method, SyntaxNode at)
            {
                var line = at.GetLocation().GetLineSpan();
                var why = !method.Locations.Any(static location => location.IsInSource) && !method.IsImplicitlyDeclared ? "no source"
                    : !SymbolEqualityComparer.Default.Equals(method.OriginalDefinition.ContainingAssembly, _compilation.Assembly) ? "no source: declared in another assembly (" + method.ContainingAssembly?.Name + "), which this compilation sees as metadata"
                    : method.IsAbstract || method.IsVirtual || method.ContainingType?.TypeKind == TypeKind.Interface ? "interface or virtual, implementations are not followed"
                    : "its body can't be inspected: " + (SiteColumnRules.WhyNotInspectable(_compilation, method) ?? "unknown");
                return new Flow(FlowEnd.Unfollowable, "stopped at " + method.ContainingType?.Name + "." + method.Name + " (" + why + ") at " + System.IO.Path.GetFileName(line.Path) + ":" + (line.StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture), ThroughCall: true);
            }

            private static string Where(SyntaxNode at)
            {
                var line = at.GetLocation().GetLineSpan();
                return System.IO.Path.GetFileName(line.Path) + ":" + (line.StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture);
            }

            // The kind of the operation that takes the value, as the compiler's operation tree names it; "none" at the root.
            private static string ConsumerKind(IOperation top)
            {
                var consumer = top.Parent;
                return consumer is null ? "none" : consumer.Kind.ToString();
            }

            // An end the follower can't see past. Only the ends Overwatch ruled on (a call with no body, an interface member, a member visible outside the
            // assembly, another assembly, the depth cap) are an Info (info: true); the others keep the verdict the code has without the follower.
            private static Flow Unnamed(string why, SyntaxNode? at = null, bool info = false)
            {
                if (at is null)
                {
                    return new Flow(FlowEnd.Unfollowable, why, ThroughCall: info);
                }

                var line = at.GetLocation().GetLineSpan();
                return new Flow(FlowEnd.Unfollowable, why + " at " + System.IO.Path.GetFileName(line.Path) + ":" + (line.StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture), ThroughCall: info);
            }

            private static Flow Through(Flow flow, string step) =>
                flow.Via is not null && flow.End != FlowEnd.Silent ? flow with { Via = flow.Via + (flow.Via.Contains(" via ", StringComparison.Ordinal) ? " < " : " via ") + step } : flow;

            // An argument of something other than a call: a creation, an array index, an indexer.
            private Flow NonCallArgument(IArgumentOperation argument, int depth, SlotFrame? slot)
            {
                if (argument.Parent is IObjectCreationOperation creation)
                {
                    return Creation(argument, creation, depth, slot);
                }

                if (argument.Parent is IArrayElementReferenceOperation)
                {
                    // The value is used as an index: it is read, nothing keeps it.
                    return new Flow(FlowEnd.Silent);
                }

                if (argument.Parent is IPropertyReferenceOperation indexer)
                {
                    return new Flow(FlowEnd.Unfollowable, "stopped at the indexer " + indexer.Property.ContainingType?.Name + ".this[] (" + (indexer.Property.DeclarationsIn(_compilation).IsEmpty ? "no source" : "source indexer, not followed") + ") at " + Where(argument.Syntax), ThroughCall: true);
                }

                return Unnamed("an argument of a " + ConsumerKind(argument) + " that is not followed", argument.Syntax);
            }

            private Flow? Argument(IArgumentOperation argument, int depth, SlotFrame? slot)
            {
                if (argument.Parent is not IInvocationOperation call)
                {
                    return NonCallArgument(argument, depth, slot);
                }

                if (argument.Parameter is not { } parameter)
                {
                    return Unnamed("an argument of " + argument.Parent.Syntax.ToString().Split('(')[0] + " with no parameter (dynamic, params or arglist)", argument.Syntax);
                }

                var method = call.TargetMethod;
                return slot is not null
                    ? SlottedArgument(call, argument, method, parameter, depth, slot)
                    : UnslottedArgument(call, argument, method, parameter, depth);
            }

            private Flow? SlottedArgument(IInvocationOperation call, IArgumentOperation argument, IMethodSymbol method, IParameterSymbol parameter, int depth, SlotFrame slot)
            {
                if (SiteColumnRules.IsCompiledOut(_compilation, call))
                {
                    return new Flow(FlowEnd.Silent);
                }

                if (SiteColumnRules.HasInspectableBody(_compilation, method))
                {
                    return Through(Symbol(parameter.OriginalDefinition, call.Syntax, depth + 1, slot), method.Name + "(" + parameter.Name + ")");
                }

                if (CollectionStores.IsStore(_compilation, method) && SiteColumnRules.SymbolOfCollection(call.Instance) is { } storedInto)
                {
                    var nextSlot = slot.Kind == SlotKind.Element && string.Equals(method.Name, "AddRange", StringComparison.Ordinal)
                        ? slot
                        : SlotFrame.ForElement(slot);
                    return Through(Symbol(storedInto, call.Syntax, depth + 1, nextSlot), storedInto.Name);
                }

                if (slot.Kind == SlotKind.Element
                    && IsSameElementsConversion(method)
                    && ReferenceEquals(method.IsExtensionMethod ? call.Arguments.FirstOrDefault() : null, argument))
                {
                    return Through(ValueOrSkip(call, depth + 1, slot) ?? new Flow(FlowEnd.Silent), method.Name + "(" + parameter.Name + ")");
                }

                if (slot.Kind == SlotKind.Element
                    && method.ContainingType?.SpecialType == SpecialType.System_String
                    && string.Equals(method.Name, "Join", StringComparison.Ordinal))
                {
                    return TextCall(call, method, depth);
                }

                if (slot.Kind is SlotKind.Element or SlotKind.Return && SiteColumnRules.IsKnownLoggingApi(_compilation, call))
                {
                    return null;
                }

                return Stopped(method, call.Syntax);
            }

            private Flow? UnslottedArgument(IInvocationOperation call, IArgumentOperation argument, IMethodSymbol method, IParameterSymbol parameter, int depth)
            {
                if (SiteColumnRules.IsLogging(_compilation, call) && PrintEnd(call) is { } printed)
                {
                    return printed;
                }

                if (SiteColumnRules.IsDiagnosticReport(_compilation, call))
                {
                    return Loud("reported diagnostic", call.Syntax);
                }

                if (SiteColumnRules.ReportsHidden(_compilation, call))
                {
                    return new Flow(FlowEnd.Silent);
                }

                if (WellKnown.IsType(method.ReturnType, _compilation, "Microsoft.CodeAnalysis.Diagnostic"))
                {
                    // The arguments of a diagnostic are its message: what reports the diagnostic reports them.
                    return Value(call, depth + 1);
                }

                // A call removed from this build (Debug.WriteLine without DEBUG) never runs: the value is dropped there, a proven drop.
                if (SiteColumnRules.IsCompiledOut(_compilation, call))
                {
                    return new Flow(FlowEnd.Silent);
                }

                if (SiteColumnRules.HasInspectableBody(_compilation, method))
                {
                    return Through(Symbol(parameter.OriginalDefinition, call.Syntax, depth + 1, slot: null), method.Name + "(" + parameter.Name + ")");
                }

                if (SiteColumnRules.IsThrowing(_compilation, call))
                {
                    return IsOnlyTested(parameter) ? new Flow(FlowEnd.Silent) : parameter.Type.SpecialType == SpecialType.System_String ? Loud("throw", call.Syntax) : new Flow(FlowEnd.Silent);
                }

                if (CollectionStores.IsStore(_compilation, method) && SiteColumnRules.SymbolOfCollection(call.Instance) is { } collection)
                {
                    return Through(Symbol(collection, call.Syntax, depth + 1, slot: null), collection.Name);
                }

                // A framework conversion that keeps the same elements in a new collection (ToHashSet, ToList, ToArray ...): the value goes on in
                // the result, which is followed to where it ends.
                if (IsSameElementsConversion(method) && ReferenceEquals(method.IsExtensionMethod ? call.Arguments.FirstOrDefault() : null, argument))
                {
                    return Through(Value(call, depth + 1), method.Name + "(" + parameter.Name + ")");
                }

                if (DefiniteNarrowingRules.IsCompareOrHashOnlyCall(_compilation, call))
                {
                    return Loud("compare or hash", call.Syntax);
                }

                return method.ContainingType?.SpecialType == SpecialType.System_String && method.Name is "Format" or "Concat" or "Join" ? TextCall(call, method, depth) : Stopped(method, call.Syntax);
            }

            // Printing or logging the replaced value records nothing: a printed 0 looks like a real 0. Only a text of the branch's own
            // travels as the reason. Null for a source helper that logs: what it does with the value is followed.
            private Flow? PrintEnd(IInvocationOperation call)
            {
                if (_isPassedOn || _default is { IsText: true, Text.Length: > 0 })
                {
                    return Loud("print or log", call.Syntax);
                }

                return SiteColumnRules.IsKnownLoggingApi(_compilation, call) ? new Flow(FlowEnd.Silent) : null;
            }

            // The text may hold the value or may not: it counts only when its own path is seen to end in a sink.
            private Flow TextCall(IInvocationOperation call, IMethodSymbol method, int depth)
            {
                var text = Value(call, depth + 1);
                return text.End == FlowEnd.Loud ? text : Stopped(method, call.Syntax);
            }

            private static bool IsSameElementsConversion(IMethodSymbol method) =>
                method.Name is "ToHashSet" or "ToList" or "ToArray" or "ToImmutableArray" or "ToImmutableList" or "ToImmutableHashSet"
                && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(
                    method.ContainingType,
                    "System.Linq.Enumerable",
                    "System.Collections.Immutable.ImmutableArray",
                    "System.Collections.Immutable.ImmutableList",
                    "System.Collections.Immutable.ImmutableHashSet",
                    "System.Collections.Immutable.ImmutableHashSetExtensions",
                    "System.Collections.Immutable.ImmutableArrayExtensions",
                    "System.Collections.Immutable.ImmutableListExtensions");

            // A parameter that another parameter takes the expression text of ([CallerArgumentExpression]) is only tested: the message carries the text, not the value.
            private bool IsOnlyTested(IParameterSymbol parameter) =>
                parameter.ContainingSymbol is IMethodSymbol method
                && method.Parameters.Any(other => other.GetAttributes().Any(attribute =>
                    WellKnown.IsSdkType(_compilation, attribute.AttributeClass, "System.Runtime.CompilerServices.CallerArgumentExpressionAttribute")
                    && attribute.ConstructorArguments.Any(argument => string.Equals(Convert.ToString(argument.Value, CultureInfo.InvariantCulture), parameter.Name, StringComparison.Ordinal))));

            private Flow Creation(IArgumentOperation argument, IObjectCreationOperation creation, int depth, SlotFrame? slot)
            {
                if (argument.Parameter is not { } parameter)
                {
                    return Unnamed("a constructor argument with no parameter", argument.Syntax);
                }

                if (slot is null && creation.Parent is IThrowOperation or IConversionOperation { Parent: IThrowOperation } && IsException(creation.Type))
                {
                    return Loud("throw", creation.Syntax);
                }

                if (creation.Constructor is { } constructor && SiteColumnRules.HasInspectableBody(_compilation, constructor))
                {
                    return Through(Symbol(parameter.OriginalDefinition, creation.Syntax, depth + 1, slot), constructor.ContainingType.Name + "(" + parameter.Name + ")");
                }

                // A source type that keeps the argument (a positional record's primary constructor, a constructor that assigns it): its members' reads are followed.
                var stored = ResultReason.StoredMembersOfParameter(_compilation, parameter.OriginalDefinition);
                if (!stored.IsEmpty)
                {
                    return Through(EveryPath(stored.Members.Select(member => Symbol(member, creation.Syntax, depth + 1, slot)).ToList()), creation.Type?.Name + "(" + parameter.Name + ")");
                }

                return creation.Constructor is { } external ? Stopped(external, creation.Syntax) : Unnamed("a creation with no constructor", creation.Syntax);
            }

            private bool IsException(ITypeSymbol? type)
            {
                for (var current = type; current is not null; current = current.BaseType)
                {
                    if (WellKnown.IsSdkType(_compilation, current, "System.Exception"))
                    {
                        return true;
                    }
                }

                return false;
            }

            private Flow TargetOrSkip(IAssignmentOperation assignment, int depth, SlotFrame? slot)
            {
                if (assignment is IDeconstructionAssignmentOperation deconstruction && slot?.Kind == SlotKind.TupleElement)
                {
                    var unwrapped = ValidityTests.StripConversions(deconstruction.Target) ?? deconstruction.Target;
                    if (unwrapped is IDeclarationExpressionOperation declaration)
                    {
                        unwrapped = ValidityTests.StripConversions(declaration.Expression) ?? declaration.Expression;
                    }

                    if (unwrapped is ITupleOperation targetTuple && slot.TupleIndex >= 0 && slot.TupleIndex < targetTuple.Elements.Length)
                    {
                        return DeconstructElement(targetTuple.Elements[slot.TupleIndex], assignment.Syntax, depth, slot.Next);
                    }

                    return Unnamed("a deconstruction assignment whose target was not followed", assignment.Syntax);
                }

                if (slot is null && assignment.Target is IArrayElementReferenceOperation elementTarget)
                {
                    return ValidityTests.StripConversions(elementTarget.ArrayReference) switch
                    {
                        ILocalReferenceOperation local => Symbol(local.Local, assignment.Syntax, depth + 1, SlotFrame.ForElement(null)),
                        IFieldReferenceOperation field when !SymbolReads.IsVisibleOutside(field.Field) => Symbol(field.Field, assignment.Syntax, depth + 1, SlotFrame.ForElement(null)),
                        IPropertyReferenceOperation property when !SymbolReads.IsVisibleOutside(property.Property) => Symbol(property.Property, assignment.Syntax, depth + 1, SlotFrame.ForElement(null)),
                        _ => Unnamed("assigned to an array element that is not followed", assignment.Syntax),
                    };
                }

                return assignment.Target switch
                {
                    ILocalReferenceOperation local => Symbol(local.Local, assignment.Syntax, depth + 1, slot),
                    IFieldReferenceOperation field => Symbol(field.Field, assignment.Syntax, depth + 1, slot),
                    IPropertyReferenceOperation property => Symbol(property.Property, assignment.Syntax, depth + 1, slot),
                    IParameterReferenceOperation { Parameter.RefKind: RefKind.None } parameter => Symbol(parameter.Parameter, assignment.Syntax, depth + 1, slot),
                    IParameterReferenceOperation parameter => OutParameter(parameter.Parameter, assignment.Syntax, depth, slot),
                    _ => Unnamed("assigned to a " + assignment.Target.Kind + " that is not followed", assignment.Syntax),
                };
            }

            private Flow DeconstructElement(IOperation target, SyntaxNode writing, int depth, SlotFrame? slot)
            {
                var unwrapped = ValidityTests.StripConversions(target) ?? target;
                if (unwrapped is IDeclarationExpressionOperation declaration)
                {
                    unwrapped = ValidityTests.StripConversions(declaration.Expression) ?? declaration.Expression;
                }

                return unwrapped switch
                {
                    IDiscardOperation => new Flow(FlowEnd.Silent),
                    ILocalReferenceOperation local => Symbol(local.Local, writing, depth + 1, slot),
                    IFieldReferenceOperation field => Symbol(field.Field, writing, depth + 1, slot),
                    IPropertyReferenceOperation property => Symbol(property.Property, writing, depth + 1, slot),
                    IParameterReferenceOperation { Parameter.RefKind: RefKind.None } parameter => Symbol(parameter.Parameter, writing, depth + 1, slot),
                    _ => Unnamed("assigned to a deconstruction target that is not followed", writing),
                };
            }

            // An out or ref parameter hands the value to the variable each caller passes: those are followed, unless the member is visible outside the assembly.
            private Flow OutParameter(IParameterSymbol parameter, SyntaxNode writing, int depth, SlotFrame? slot)
            {
                if (parameter.ContainingSymbol is not IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.LocalFunction } method)
                {
                    return Unnamed("assigned to an out or ref parameter of a member that is not followed", writing);
                }

                var definition = method.OriginalDefinition;
                if (SymbolReads.IsExposed(definition))
                {
                    return Unnamed("assigned to an out or ref parameter of a member visible outside the assembly (" + definition.Name + ")", writing);
                }

                var flows = new List<Flow>();
                foreach (var call in SymbolReads.CallSitesOf(_compilation, definition))
                {
                    if (UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, call.SyntaxTree).GetOperation(call) is not IInvocationOperation invocation)
                    {
                        flows.Add(Unnamed("a call with no operation", call));
                        continue;
                    }

                    var argument = invocation.Arguments.FirstOrDefault(candidate => SymbolEqualityComparer.Default.Equals(candidate.Parameter?.OriginalDefinition, parameter.OriginalDefinition));
                    var carried = argument is null ? null : ValidityTests.StripConversions(argument.Value) ?? argument.Value;
                    if (carried is IDeclarationExpressionOperation declaration)
                    {
                        carried = ValidityTests.StripConversions(declaration.Expression) ?? declaration.Expression;
                    }

                    ISymbol? receiver = carried switch
                    {
                        ILocalReferenceOperation local => local.Local,
                        IFieldReferenceOperation field => field.Field,
                        IParameterReferenceOperation { Parameter.RefKind: RefKind.None } byValue => byValue.Parameter,
                        _ => null,
                    };
                    flows.Add(receiver is null ? Unnamed("an out argument that is not a variable", call) : Symbol(receiver, call, depth + 1, slot));
                }

                return Through(EveryPath(flows), "out " + parameter.Name);
            }

            private static Flow DepthCapReached(int maxDepth) =>
                Unnamed("the cross-method depth cap was reached (setting ugg_limit_cross_method_depth = " + maxDepth.ToString(CultureInfo.InvariantCulture) + ")", info: true);

            private bool IsPastDepthCap(int depth, SlotFrame? slot, int maxDepth)
            {
                if (depth > maxDepth || (slot is not null && slot.Depth > maxDepth))
                {
                    _hitDepthCap = true;
                    return true;
                }

                if (depth > _maxDepthReached)
                {
                    _maxDepthReached = depth;
                }

                return false;
            }

            private Flow CycleHit()
            {
                _hitCycle = true;
                return new Flow(FlowEnd.Silent);
            }

            private void RecordEntered(ActiveKey key)
            {
                _entered ??= new HashSet<ActiveKey>(ActiveKeyComparer.Instance);
                _entered.Add(key);
            }

            private static HashSet<ActiveKey> MergeEntered(HashSet<ActiveKey>? outerEntered, ActiveKey key, HashSet<ActiveKey>? innerEntered)
            {
                outerEntered ??= new HashSet<ActiveKey>(ActiveKeyComparer.Instance);
                outerEntered.Add(key);
                if (innerEntered is not null)
                {
                    outerEntered.UnionWith(innerEntered);
                }

                return outerEntered;
            }

            private bool AnyActiveIn(HashSet<ActiveKey>? entered, ActiveKey currentKey)
            {
                if (entered is null)
                {
                    return false;
                }

                foreach (var activeKey in _active)
                {
                    if (!ActiveKeyComparer.Instance.Equals(activeKey, currentKey) && entered.Contains(activeKey))
                    {
                        return true;
                    }
                }

                return false;
            }

            // The reads of a symbol outside the statement that writes it, each followed: every one must end in a sink for the value to be traced.
            private Flow Symbol(ISymbol symbol, SyntaxNode writing, int depth, SlotFrame? slot)
            {
                var maxDepth = AnalysisLimits.Current.CrossMethodDepth;
                if (IsPastDepthCap(depth, slot, maxDepth))
                {
                    return DepthCapReached(maxDepth);
                }

                var definition = symbol.OriginalDefinition;
                var key = new ActiveKey(definition, slot);
                if (!_active.Add(key))
                {
                    return CycleHit();
                }

                var outerHitCycle = _hitCycle;
                var outerHitDepthCap = _hitDepthCap;
                var outerMaxDepthReached = _maxDepthReached;
                var outerEntered = _entered;
                _hitCycle = false;
                _hitDepthCap = false;
                _maxDepthReached = depth;
                _entered = null;
                try
                {
                    return ComputeMemoizedSymbol(definition, key, writing, depth, slot, maxDepth);
                }
                finally
                {
                    _active.Remove(key);
                    _hitCycle = outerHitCycle || _hitCycle;
                    _hitDepthCap = outerHitDepthCap || _hitDepthCap;
                    if (outerMaxDepthReached > _maxDepthReached)
                    {
                        _maxDepthReached = outerMaxDepthReached;
                    }

                    _entered = _hitCycle ? outerEntered : MergeEntered(outerEntered, key, _entered);
                }
            }

            private Flow ComputeMemoizedSymbol(ISymbol definition, ActiveKey key, SyntaxNode writing, int depth, SlotFrame? slot, int maxDepth)
            {
                var memoKey = new MemoKey(key, writing.SyntaxTree, writing.Span);
                if (_symbolMemo.TryGetValue(memoKey, out var cached)
                    && cached.UsedDepth <= maxDepth - depth
                    && !AnyActiveIn(cached.Entered, key))
                {
                    var reached = depth + cached.UsedDepth;
                    if (reached > _maxDepthReached)
                    {
                        _maxDepthReached = reached;
                    }

                    _entered = cached.Entered;
                    return cached.Result;
                }

                var depthMemoKey = new DepthMemoKey(memoKey, depth);
                if (_depthTruncatedMemo.TryGetValue(depthMemoKey, out var truncated)
                    && !AnyActiveIn(truncated.Entered, key))
                {
                    _hitDepthCap = true;
                    _entered = truncated.Entered;
                    return truncated.Result;
                }

                var result = ComputeSymbol(definition, writing, depth, slot);
                if (!_hitCycle)
                {
                    var entry = new MemoEntry(result, _maxDepthReached - depth, _entered);
                    if (!_hitDepthCap)
                    {
                        _symbolMemo[memoKey] = entry;
                    }
                    else
                    {
                        _depthTruncatedMemo[depthMemoKey] = entry;
                    }
                }

                return result;
            }

            private Flow ComputeSymbol(ISymbol definition, SyntaxNode writing, int depth, SlotFrame? slot)
            {
                if (SymbolReads.IsVisibleOutside(definition))
                {
                    return Unnamed("member visible outside the assembly (" + definition.Name + ")", info: true);
                }

                var scope = ScopeOf(definition);
                var reads = new List<(SyntaxNode Node, Flow Flow)>();
                foreach (var read in SymbolReads.ReadsOutside(_compilation, definition, writing))
                {
                    var node = read.Parent is MemberAccessExpressionSyntax access && access.Name == read ? access : read.Parent is MemberBindingExpressionSyntax binding && binding.Name == read ? binding : read;
                    Flow? followed = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, node.SyntaxTree).GetOperation(node) is { } operation
                        ? ValueOrSkip(operation, depth, slot)
                        : Unnamed("a read with no operation (" + Microsoft.CodeAnalysis.CSharp.CSharpExtensions.Kind(node) + " inside " + node.Parent?.GetType().Name + ")", node);
                    if (followed is { } flow)
                    {
                        reads.Add((node, flow));
                    }
                }

                // A sink that is reached only when a condition holds is not reached on every path, unless the other branch reaches one too,
                // the condition is the code base's own configuration switch, or it holds wherever the default is taken. A branch that can
                // never run (a condition fixed in code) reaches nothing.
                var loud = reads.Where(read => read.Flow.End == FlowEnd.Loud).Select(read => read.Node).ToList();
                _holder = definition;
                var judged = reads.Select(read => (read.Node, Flow: Judge(read.Node, read.Flow, scope, loud))).ToList();

                // The test in an if whose arm records the value (and runs wherever the default is taken) is the check, not a path of its own.
                var recording = judged.Where(read => read.Flow.End == FlowEnd.Loud).Select(read => read.Node).ToList();
                var flows = judged.Where(read => !(read.Flow.End == FlowEnd.Silent && IsTheCheckOfARecordingArm(read.Node, recording))).Select(read => read.Flow).ToList();

                return Through(EveryPath(flows), definition.Name);
            }

            // The block a local lives in, or the body of the method a parameter belongs to; null for a member, whose reads are all in other methods.
            private SyntaxNode? ScopeOf(ISymbol symbol) =>
                symbol switch
                {
                    ILocalSymbol local when !local.DeclaringSyntaxReferences.IsEmpty => local.DeclaringSyntaxReferences[0].GetSyntax().FirstAncestorOrSelf<BlockSyntax>(),
                    IParameterSymbol parameter when !parameter.DeclarationsIn(_compilation).IsEmpty => parameter.DeclarationsIn(_compilation)[0].GetSyntax().FirstAncestorOrSelf<BaseMethodDeclarationSyntax>() is { } method
                        ? (SyntaxNode?)method.Body ?? method.ExpressionBody
                        : null,
                    _ => null,
                };

            private enum Reach
            {
                Always,
                Never,
                Conditional,
            }

            private Flow Judge(SyntaxNode node, Flow flow, SyntaxNode? scope, IReadOnlyList<SyntaxNode> loud)
            {
                if (flow.End != FlowEnd.Loud)
                {
                    return flow;
                }

                var (reach, text) = ReachOf(node, scope, loud);
                return reach switch
                {
                    Reach.Never => new Flow(FlowEnd.Silent),
                    Reach.Conditional => new Flow(FlowEnd.Unfollowable, "reached only under a condition [" + text + "] (" + flow.Via + ")", ThroughCall: true),
                    _ => flow,
                };
            }

            // Between the read and the scope there may be a construct that runs it only when something holds: a branch, a loop body, a catch, a short circuit, a lambda.
            private (Reach Reach, string Text) ReachOf(SyntaxNode read, SyntaxNode? scope, IReadOnlyList<SyntaxNode> loudReads)
            {
                for (SyntaxNode? child = read, current = read.Parent; current is not null && !ReferenceEquals(current, scope); child = current, current = current.Parent)
                {
                    switch (current)
                    {
                        case IfStatementSyntax conditional when !ReferenceEquals(child, conditional.Condition):
                            if (ArmReach(read, loudReads, conditional.Condition, conditional.Else is not null && ReferenceEquals(child, conditional.Else), conditional.Else is null ? null : (ReferenceEquals(child, conditional.Else) ? conditional.Statement : conditional.Else)) is { } blockedByIf)
                            {
                                return blockedByIf;
                            }

                            break;
                        case ConditionalExpressionSyntax arms when !ReferenceEquals(child, arms.Condition):
                            if (ArmReach(read, loudReads, arms.Condition, ReferenceEquals(child, arms.WhenFalse), ReferenceEquals(child, arms.WhenFalse) ? arms.WhenTrue : arms.WhenFalse) is { } blockedByArms)
                            {
                                return blockedByArms;
                            }

                            break;

                        case SwitchSectionSyntax:
                        case SwitchExpressionArmSyntax:
                        case ForStatementSyntax:
                        case ForEachStatementSyntax:
                        case WhileStatementSyntax:
                        case DoStatementSyntax:
                        case CatchClauseSyntax:
                        case FinallyClauseSyntax:
                        case AnonymousFunctionExpressionSyntax:
                        case LocalFunctionStatementSyntax:
                            return (Reach.Conditional, Microsoft.CodeAnalysis.CSharp.CSharpExtensions.Kind(current).ToString());
                        case BinaryExpressionSyntax logical when logical.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.LogicalAndExpression) || logical.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.LogicalOrExpression) || logical.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.CoalesceExpression):
                            if (ReferenceEquals(child, logical.Right))
                            {
                                return (Reach.Conditional, logical.OperatorToken.Text + " " + logical.Right);
                            }

                            break;
                        case ConditionalAccessExpressionSyntax access when ReferenceEquals(child, access.WhenNotNull):
                            return (Reach.Conditional, access.Expression + "?. ...");
                        default:
                            break;
                    }
                }

                return (Reach.Always, string.Empty);
            }

            // The arm of an if or ?: the read sits in: null when it runs on every path that matters, otherwise why it does not.
            private (Reach Reach, string Text)? ArmReach(SyntaxNode read, IReadOnlyList<SyntaxNode> loudReads, ExpressionSyntax condition, bool elseArm, SyntaxNode? otherBranch)
            {
                var verdict = ConditionVerdict(condition, elseArm);
                if (verdict == Reach.Never)
                {
                    return (Reach.Never, (elseArm ? "else of " : string.Empty) + "if (" + condition + ")");
                }

                return verdict != Reach.Always && !(otherBranch is not null && OtherBranchSinks(read, loudReads, otherBranch))
                    ? (Reach.Conditional, (elseArm ? "else of " : string.Empty) + "if (" + condition + ")")
                    : null;
            }

            // The arm of an if or ?: runs whenever the default is taken (the condition is implied by the null), whenever the code base's own configuration says so,
            // always (a condition fixed true), or never (fixed false); otherwise it depends on something else.
            private Reach ConditionVerdict(ExpressionSyntax condition, bool elseArm)
            {
                if (UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, condition.SyntaxTree).GetOperation(condition) is { } operation)
                {
                    if (SiteColumnRules.KeptTruth(operation) is not null)
                    {
                        // A condition fixed in code (a literal, a const) is no switch: whichever way it is fixed, the branch is not a trace.
                        return Reach.Never;
                    }

                    if (SiteColumnRules.IsConfigurationSwitch(_compilation, operation))
                    {
                        return Reach.Always;
                    }

                    // The default is a constant: evaluate the condition with it (Roslyn's constants, nothing guessed). It holds wherever the default is taken
                    // when it is true; when it is false the default passes the check and the arm is left to the condition.
                    if (_default.IsKnown && _holder is not null && ConstantFold.Of(operation, _holder, _default) is { IsBoolean: true } atTheDefault && atTheDefault.Truth != elseArm)
                    {
                        return Reach.Always;
                    }
                }

                return HoldsWhereTheDefaultIsTaken(condition, elseArm) ? Reach.Always : Reach.Conditional;
            }

            private enum HoldFrameKind : byte
            {
                Eval,
                And,
                Or,
            }

            // The condition (or its negation, for an else arm) is true whenever the left operand of the coalesce is null.
            private bool HoldsWhereTheDefaultIsTaken(ExpressionSyntax initialCondition, bool initialNegate)
            {
                var frames = new List<(HoldFrameKind Kind, ExpressionSyntax? Condition, bool Negate)>
                {
                    (HoldFrameKind.Eval, initialCondition, initialNegate),
                };
                var values = new List<bool>();
                while (frames.Count > 0)
                {
                    int last = frames.Count - 1;
                    var (kind, condition, negate) = frames[last];
                    frames.RemoveAt(last);
                    if (kind == HoldFrameKind.Eval)
                    {
                        ExpandHoldNode(condition ?? throw new System.Diagnostics.UnreachableException("An Eval frame always carries a condition."), negate, frames, values);
                        continue;
                    }

                    int valueLast = values.Count - 1;
                    bool right = values[valueLast];
                    values.RemoveAt(valueLast);
                    valueLast = values.Count - 1;
                    bool left = values[valueLast];
                    values.RemoveAt(valueLast);
                    values.Add(kind == HoldFrameKind.And ? left && right : left || right);
                }

                return values.Count > 0 && values[0];
            }

            private void ExpandHoldNode(
                ExpressionSyntax condition,
                bool negate,
                List<(HoldFrameKind Kind, ExpressionSyntax? Condition, bool Negate)> frames,
                List<bool> values)
            {
                switch (condition)
                {
                    case ParenthesizedExpressionSyntax parenthesized:
                        frames.Add((HoldFrameKind.Eval, parenthesized.Expression, negate));
                        break;
                    case PrefixUnaryExpressionSyntax negation when negation.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.LogicalNotExpression):
                        frames.Add((HoldFrameKind.Eval, negation.Operand, !negate));
                        break;
                    case BinaryExpressionSyntax either when either.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.LogicalOrExpression):
                        frames.Add((negate ? HoldFrameKind.And : HoldFrameKind.Or, null, false));
                        frames.Add((HoldFrameKind.Eval, either.Right, negate));
                        frames.Add((HoldFrameKind.Eval, either.Left, negate));
                        break;
                    case BinaryExpressionSyntax both when both.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.LogicalAndExpression):
                        frames.Add((negate ? HoldFrameKind.Or : HoldFrameKind.And, null, false));
                        frames.Add((HoldFrameKind.Eval, both.Right, negate));
                        frames.Add((HoldFrameKind.Eval, both.Left, negate));
                        break;
                    case IsPatternExpressionSyntax isPattern when IsTheLeftOperand(isPattern.Expression):
                        values.Add(isPattern.Pattern switch
                        {
                            ConstantPatternSyntax { Expression: LiteralExpressionSyntax nullLiteral } when nullLiteral.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.NullLiteralExpression) => !negate,
                            UnaryPatternSyntax { Pattern: ConstantPatternSyntax { Expression: LiteralExpressionSyntax notNull } } when notNull.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.NullLiteralExpression) => negate,
                            _ => false,
                        });
                        break;
                    case BinaryExpressionSyntax equality when equality.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.EqualsExpression) || equality.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.NotEqualsExpression):
                        var againstNull = equality.Right.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.NullLiteralExpression) ? equality.Left
                            : equality.Left.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.NullLiteralExpression) ? equality.Right : null;
                        values.Add(againstNull is not null && IsTheLeftOperand(againstNull)
                            && equality.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.EqualsExpression) != negate);
                        break;
                    default:
                        values.Add(false);
                        break;
                }
            }

            private bool IsTheLeftOperand(ExpressionSyntax expression) =>
                expression.IsEquivalentTo(_left, topLevel: false);

            // The read sits in the condition of an if whose then-arm holds a read that reaches a sink, and the condition holds wherever the default is taken.
            private bool IsTheCheckOfARecordingArm(SyntaxNode read, IReadOnlyList<SyntaxNode> recordingReads)
            {
                var conditional = read.FirstAncestorOrSelf<IfStatementSyntax>();
                while (conditional is not null && !conditional.Condition.Span.Contains(read.Span))
                {
                    conditional = conditional.Parent?.FirstAncestorOrSelf<IfStatementSyntax>();
                }

                return conditional is not null
                    && ConditionVerdict(conditional.Condition, elseArm: false) == Reach.Always
                    && recordingReads.Any(other => conditional.Statement.Span.Contains(other.Span) && other.SyntaxTree == conditional.SyntaxTree);
            }

            // Another read of the same symbol that reaches a sink lies in the other branch of the same if/else or ?:.
            private static bool OtherBranchSinks(SyntaxNode read, IReadOnlyList<SyntaxNode> loudReads, SyntaxNode otherBranch) =>
                loudReads.Any(other => !ReferenceEquals(other, read) && other.SyntaxTree == otherBranch.SyntaxTree && otherBranch.Span.Contains(other.Span));

            private Flow? Returned(IOperation top, int depth, SlotFrame? slot)
            {
                var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, top.Syntax.SyntaxTree);
                var enclosing = model.GetEnclosingSymbol(top.Syntax.SpanStart);
                if (enclosing is IPropertySymbol ownProperty)
                {
                    return Symbol(ownProperty, top.Syntax, depth + 1, slot);
                }

                if (enclosing is IMethodSymbol { AssociatedSymbol: IPropertySymbol accessorProperty })
                {
                    return Symbol(accessorProperty, top.Syntax, depth + 1, slot);
                }

                if (enclosing is IMethodSymbol { MethodKind: MethodKind.AnonymousFunction }
                    && EnclosingAnonymousFunction(top) is { } lambda)
                {
                    IOperation delegateNode = lambda.Parent is IDelegateCreationOperation created ? created : lambda;
                    return ValueOrSkip(delegateNode, depth, SlotFrame.ForReturn(slot));
                }

                if (enclosing is not IMethodSymbol { MethodKind: MethodKind.Ordinary or MethodKind.LocalFunction } method)
                {
                    return Unnamed("returned from a member that is not followed (" + enclosing?.Kind + (enclosing is IMethodSymbol kindOfMethod ? " " + kindOfMethod.MethodKind : string.Empty) + ")", top.Syntax);
                }

                return ReturnedFromMethod(method, depth, slot);
            }

            private Flow ReturnedFromMethod(IMethodSymbol method, int depth, SlotFrame? slot)
            {
                var definition = method.OriginalDefinition;
                var key = new ActiveKey(definition, slot);
                if (!_active.Add(key))
                {
                    return CycleHit();
                }

                RecordEntered(key);
                try
                {
                    var calls = SymbolReads.CallSitesOf(_compilation, definition);
                    if (calls.Count == 0)
                    {
                        return SymbolReads.IsExposed(definition) ? Unnamed("returned from a member visible outside the assembly (" + definition.Name + ")") : new Flow(FlowEnd.Silent);
                    }

                    var flows = calls
                        .Select(call => UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_compilation, call.SyntaxTree).GetOperation(call) is { } operation
                            ? ValueOrSkip(operation, depth + 1, slot) ?? new Flow(FlowEnd.Silent)
                            : Unnamed("a call with no operation", call))
                        .ToList();

                    // A caller that drops the value is a proven drop, whatever the others do.
                    if (flows.Any(flow => flow.End == FlowEnd.Silent))
                    {
                        return new Flow(FlowEnd.Silent);
                    }

                    return Through(EveryPath(flows), "return of " + definition.Name);
                }
                finally
                {
                    _active.Remove(key);
                }
            }
        }
    }
}
