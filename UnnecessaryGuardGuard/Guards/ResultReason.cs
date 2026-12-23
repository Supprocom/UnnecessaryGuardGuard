using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The result-reason trace (spec 2.2, with the 15 Dec loud-sink condition): the value a replace site puts in place carries the
    /// reason it was put there, and the code then logs, prints or throws on that reason.
    /// </summary>
    internal static class ResultReason
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<IParameterSymbol, StoredMembers>> StoredCache = new();

        /// <summary>True when one of the replacement <paramref name="values"/> leaves a reason that reaches a loud sink.</summary>
        public static bool Holds(Compilation compilation, IEnumerable<IOperation> values) =>
            Evaluate(compilation, values) == LoudSinkOutcome.ProvenLoud;

        /// <summary>Evaluates whether one of the replacement <paramref name="values"/> carries a reason to a loud sink.</summary>
        public static LoudSinkOutcome Evaluate(Compilation compilation, IEnumerable<IOperation> values)
        {
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var value in values)
            {
                best = SymbolReads.Max(best, SymbolReads.Max(EvaluateRecording(compilation, value), EvaluateCarriedReason(compilation, value)));
                if (best == LoudSinkOutcome.ProvenLoud)
                {
                    return LoudSinkOutcome.ProvenLoud;
                }
            }

            return best;
        }

        /// <summary>The fields and properties a parameter ends up stored in, and whether some use of it is not followed.</summary>
        internal static StoredMembers StoredMembersOfParameter(Compilation compilation, IParameterSymbol parameter)
        {
            var map = StoredCache.GetValue(compilation, _ => new System.Collections.Concurrent.ConcurrentDictionary<IParameterSymbol, StoredMembers>(SymbolEqualityComparer.Default));
            return map.GetOrAdd(
                parameter.OriginalDefinition,
                key =>
                {
                    var into = new Stores();
                    CollectStored(compilation, key, new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default) { key }, returnedTo: null, into);
                    return new StoredMembers(into.Members.Distinct(SymbolEqualityComparer.Default).ToImmutableArray(), into.Unknown);
                });
        }

        /// <summary>The members a parameter is stored in; <c>Unknown</c> when it is used in a way that is not followed (so more members may hold it).</summary>
        internal readonly record struct StoredMembers(ImmutableArray<ISymbol> Members, bool Unknown)
        {
            public bool IsEmpty => Members.IsEmpty;
        }

        private sealed class Stores
        {
            public List<ISymbol> Members { get; } = new();

            public bool Unknown { get; set; }
        }

        // A text, or any other value of type string: what is handed on is followed to where it is printed, logged or thrown on.
        private static bool IsTextValue(IOperation? operation) =>
            IsText(operation) || ValidityTests.StripConversions(operation)?.Type?.SpecialType == SpecialType.System_String;

        // A non-empty string constant or literal, an interpolated string, a concatenation holding one, or <exception>.Message.
        private static bool IsText(IOperation? operation)
        {
            var stripped = ValidityTests.StripConversions(operation);
            return stripped switch
            {
                null => false,
                IInterpolatedStringOperation => true,
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } sum => IsText(sum.LeftOperand) || IsText(sum.RightOperand),
                IPropertyReferenceOperation { Instance: not null } message when IsExceptionMessage(message) => true,
                _ => StringConstantOf(stripped) is { Length: > 0 },
            };
        }

        // The property is System.Exception.Message (the referenced type) or overrides it.
        private static bool IsExceptionMessage(IPropertyReferenceOperation read)
        {
            for (var current = read.Property; current is not null; current = current.OverriddenProperty)
            {
                if (string.Equals(current.Name, "Message", StringComparison.Ordinal) && WellKnown.IsSdkType(read, current.ContainingType, "System.Exception"))
                {
                    return true;
                }
            }

            return false;
        }

        // The constant of a string-typed operation as a typed value: the one place an untyped constant is read.
        // The compiler gives the value as an untyped object (IOperation.ConstantValue).
        [GuardBoundary]
        private static string? StringConstantOf(IOperation operation)
        {
            if (operation.Type?.SpecialType != SpecialType.System_String || !operation.ConstantValue.HasValue)
            {
                return null;
            }

            return operation.ConstantValue.Value switch
            {
                null => null,
                string text => text,
                _ => throw new UnreachableException("A constant of type string holds a string or null."),
            };
        }

        private static SyntaxNode WritingStatement(IOperation node) =>
            node.Syntax.FirstAncestorOrSelf<StatementSyntax>() ?? node.Syntax;

        // R1: a tuple, an object, a with or a factory call carrying a reason that reaches a loud sink.
        private static LoudSinkOutcome EvaluateCarriedReason(Compilation compilation, IOperation raw)
        {
            var statement = WritingStatement(raw);
            var value = ValidityTests.StripConversions(raw) ?? raw;

            // A value that holds a reason is followed; a constant holds none; any other value (a local, a parameter, a field, a conditional) may carry one that is not followed here, so it is unproven.
            return value switch
            {
                ITupleOperation tuple => TupleReasonOutcome(compilation, raw, tuple),
                IObjectCreationOperation creation => SymbolReads.Max(ArgumentsOutcome(compilation, creation.Arguments, statement), InitializersOutcome(compilation, creation.Initializer, statement)),
                IWithOperation with => InitializersOutcome(compilation, with.Initializer, statement),
                IInvocationOperation call => ArgumentsOutcome(compilation, call.Arguments, statement),
                _ when IsConstantValue(compilation, value) => LoudSinkOutcome.ProvenSilent,
                _ => ElementRead.Opaque.Outcome,
            };
        }

        // A literal, a default, an empty collection expression, or anything the compiler folds to a constant (a const, an enum member): it holds no reason.
        // A read of a static readonly field or get-only property that nothing changes after its initialiser is one too (FixedMembers).
        private static bool IsConstantValue(Compilation compilation, IOperation value) =>
            value is ILiteralOperation or IDefaultValueOperation or ICollectionExpressionOperation { Elements.IsEmpty: true }
            || value.ConstantValue.HasValue
            || value is IFieldReferenceOperation { Field: var field } && FixedMembers.IsFixed(compilation, field)
            || value is IPropertyReferenceOperation { Property: var property } && FixedMembers.IsFixed(compilation, property);

        private static LoudSinkOutcome InitializersOutcome(Compilation compilation, IObjectOrCollectionInitializerOperation? initializer, SyntaxNode statement)
        {
            if (initializer is null)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var assignment in initializer.Initializers.OfType<ISimpleAssignmentOperation>())
            {
                if (assignment.Target is IMemberReferenceOperation { Member: IFieldSymbol or IPropertySymbol } target
                    && IsTextValue(assignment.Value))
                {
                    best = SymbolReads.Max(best, SymbolReads.EvaluateLoudSink(compilation, target.Member, statement));
                }
            }

            return best;
        }

        private static LoudSinkOutcome ArgumentsOutcome(Compilation compilation, ImmutableArray<IArgumentOperation> arguments, SyntaxNode statement)
        {
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var argument in arguments)
            {
                if (argument.ArgumentKind != ArgumentKind.Explicit
                    || argument.Parameter is not { } parameter
                    || !IsTextValue(argument.Value))
                {
                    continue;
                }

                if (IsDeclaredInAnotherCompilation(compilation, parameter))
                {
                    // What the foreign type does with the reason is judged in its own compilation, so here it is not proven.
                    best = SymbolReads.Max(best, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, parameter.ContainingSymbol as IMethodSymbol, UnprovenKind.Reason));
                    continue;
                }

                var stored = StoredMembersOfParameter(compilation, parameter);
                foreach (var member in stored.Members)
                {
                    best = SymbolReads.Max(best, SymbolReads.EvaluateLoudSink(compilation, member, statement));
                }

                if (stored.Unknown)
                {
                    best = SymbolReads.Max(best, ElementRead.Opaque.Outcome);
                }
            }

            return best;
        }

        // The method of the parameter has source, and none of it is in this compilation (a project reference loaded as source).
        private static bool IsDeclaredInAnotherCompilation(Compilation compilation, IParameterSymbol parameter)
        {
            var references = parameter.ContainingSymbol.DeclarationsIn(compilation);
            return !references.IsEmpty && !references.Any(reference => compilation.ContainsSyntaxTree(reference.SyntaxTree));
        }

        // The fields and properties a parameter ends up in: assigned, initialized, kept in a local that is stored, passed to a parameter that is, or returned by a call whose result is.
        private static void CollectStored(Compilation compilation, IParameterSymbol parameter, HashSet<IParameterSymbol> visited, IOperation? returnedTo, Stores into)
        {
            if (parameter.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType.IsRecord: true } constructor
                && parameter.DeclarationsIn(compilation).Any(reference => reference.GetSyntax().Parent?.Parent is RecordDeclarationSyntax))
            {
                into.Members.AddRange(constructor.ContainingType.GetMembers(parameter.Name).OfType<IPropertySymbol>());
            }

            var roots = ScanRoots(compilation, parameter).ToList();
            if (roots.Count == 0)
            {
                // No source of the method in this compilation (a framework or foreign method): what it does with the argument is not known.
                into.Unknown = true;
                return;
            }

            var locals = new HashSet<ILocalSymbol>(SymbolEqualityComparer.Default);
            foreach (var use in roots.SelectMany(root => root.DescendantsAndSelf()).OfType<IParameterReferenceOperation>().Where(use => SymbolEqualityComparer.Default.Equals(use.Parameter.OriginalDefinition, parameter)))
            {
                CollectStoresOf(compilation, use, visited, locals, returnedTo, into);
            }
        }

        private static void CollectStoresOf(Compilation compilation, IOperation use, HashSet<IParameterSymbol> visited, HashSet<ILocalSymbol> locals, IOperation? returnedTo, Stores into)
        {
            var current = use;
            while (current.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            switch (current.Parent)
            {
                case ISimpleAssignmentOperation assignment:
                    CollectFromAssignment(compilation, use, assignment, current, visited, locals, returnedTo, into);
                    break;
                case IVariableInitializerOperation { Parent: IVariableDeclaratorOperation { Symbol: { } declared } }:
                    FollowLocal(compilation, use, declared, visited, locals, returnedTo, into);
                    break;
                case IFieldInitializerOperation field:
                    into.Members.AddRange(field.InitializedFields);
                    break;
                case IPropertyInitializerOperation property:
                    into.Members.AddRange(property.InitializedProperties);
                    break;
                case IArgumentOperation { Parameter: { } passed } argument:
                    if (visited.Add(passed.OriginalDefinition))
                    {
                        // What the callee stores, and what it returns to this call.
                        CollectStored(compilation, passed.OriginalDefinition, visited, argument.Parent, into);
                    }

                    break;
                case IArgumentOperation:
                    into.Unknown = true;
                    break;
                case IReturnOperation when returnedTo is not null:
                    CollectStoresOf(compilation, returnedTo, visited, locals, returnedTo: null, into);
                    break;
                case IInvocationOperation call when ReferenceEquals(call.Instance, current):
                    // A member called on the parameter: its result is derived from it, and the parameter itself is not stored by the call.
                    if (!call.TargetMethod.ReturnsVoid)
                    {
                        CollectStoresOf(compilation, call, visited, locals, returnedTo, into);
                    }

                    break;
                case { } parent when IsOneOfTheValues(parent, current):
                    // The parameter is one of the values the whole expression can take.
                    CollectStoresOf(compilation, parent, visited, locals, returnedTo, into);
                    break;
                case { } parent when IsReadOnlyUse(parent):
                    // Read, compared, tested, thrown or returned out of this method: not stored here.
                    break;
                default:
                    into.Unknown = true;
                    break;
            }
        }

        private static void CollectFromAssignment(Compilation compilation, IOperation use, ISimpleAssignmentOperation assignment, IOperation current, HashSet<IParameterSymbol> visited, HashSet<ILocalSymbol> locals, IOperation? returnedTo, Stores into)
        {
            if (!ReferenceEquals(assignment.Value, current))
            {
                // The parameter itself is overwritten.
                return;
            }

            switch (assignment.Target)
            {
                case IMemberReferenceOperation { Member: IFieldSymbol or IPropertySymbol } target:
                    into.Members.Add(target.Member);
                    break;
                case ILocalReferenceOperation kept:
                    FollowLocal(compilation, use, kept.Local, visited, locals, returnedTo, into);
                    break;
                default:
                    // An array element, a ref or another target the parameter is written to.
                    into.Unknown = true;
                    break;
            }
        }

        private static bool IsOneOfTheValues(IOperation parent, IOperation current) =>
            parent is ICoalesceOperation or ISwitchExpressionArmOperation or ITupleOperation
            || parent is IConditionalOperation conditional && !ReferenceEquals(conditional.Condition, current);

        private static bool IsReadOnlyUse(IOperation parent) =>
            parent is IReturnOperation or IMemberReferenceOperation or IArrayElementReferenceOperation or IBinaryOperation or IUnaryOperation
                or IIsPatternOperation or IIsTypeOperation or IConditionalOperation or ISwitchExpressionOperation or IExpressionStatementOperation
                or IThrowOperation or IInterpolationOperation;

        private static void FollowLocal(Compilation compilation, IOperation use, ILocalSymbol local, HashSet<IParameterSymbol> visited, HashSet<ILocalSymbol> locals, IOperation? returnedTo, Stores into)
        {
            if (!locals.Add(local))
            {
                return;
            }

            var root = use;
            while (root.Parent is not null)
            {
                root = root.Parent;
            }

            foreach (var reference in root.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Where(reference => SymbolEqualityComparer.Default.Equals(reference.Local, local)))
            {
                CollectStoresOf(compilation, reference, visited, locals, returnedTo, into);
            }
        }

        private static IEnumerable<IOperation> ScanRoots(Compilation compilation, IParameterSymbol parameter) =>
            parameter.ContainingSymbol.DeclarationsIn(compilation)
            .Where(reference => compilation.ContainsSyntaxTree(reference.SyntaxTree))
            .SelectMany(reference =>
            {
                var syntax = reference.GetSyntax();
                var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, syntax.SyntaxTree);
                var initializers = syntax is TypeDeclarationSyntax type
                    ? type.Members.SelectMany(member => member.ChildNodes().OfType<EqualsValueClauseSyntax>().Concat(member.DescendantNodes().OfType<EqualsValueClauseSyntax>())).Select(clause => clause.Value)
                    : Enumerable.Empty<SyntaxNode>();
                return initializers.Append(syntax).Select(node => model.GetOperation(node)).OfType<IOperation>();
            });

        // R1 for a tuple returned from a method: an element that holds a reason, followed through every caller to a loud sink.
        private static LoudSinkOutcome TupleReasonOutcome(Compilation compilation, IOperation raw, ITupleOperation tuple)
        {
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, raw.Syntax.SyntaxTree);
            if (!FlowsOut(raw.Syntax) || model.GetEnclosingSymbol(raw.Syntax.SpanStart) is not IMethodSymbol method)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var callers = SymbolReads.CallSitesOf(compilation, method);
            if (callers.Count == 0)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var bestElement = LoudSinkOutcome.ProvenSilent;
            for (var index = 0; index < tuple.Elements.Length; index++)
            {
                var own = IsTextValue(tuple.Elements[index]);
                bestElement = SymbolReads.Max(bestElement, ElementOutcomeAcrossCallers(compilation, callers, index, own));
            }

            return bestElement;
        }

        private static LoudSinkOutcome ElementOutcomeAcrossCallers(
            Compilation compilation,
            List<InvocationExpressionSyntax> callers,
            int index,
            bool ownReason)
        {
            var acrossCallers = LoudSinkOutcome.ProvenLoud;
            foreach (var call in callers)
            {
                var inCaller = LoudSinkOutcome.ProvenSilent;
                foreach (var read in ElementReadsOf(compilation, call, index))
                {
                    if (ownReason || !read.NameKnown)
                    {
                        inCaller = SymbolReads.Max(inCaller, read.Outcome);
                    }
                }

                acrossCallers = SymbolReads.Min(acrossCallers, inCaller);
                if (acrossCallers == LoudSinkOutcome.ProvenSilent)
                {
                    return LoudSinkOutcome.ProvenSilent;
                }
            }

            return acrossCallers;
        }

        // Whether the value leaves its method: a return, an expression body, or an arm or branch of either.
        private static bool FlowsOut(SyntaxNode syntax)
        {
            var current = syntax.Parent;
            while (current is ParenthesizedExpressionSyntax or SwitchExpressionArmSyntax or SwitchExpressionSyntax or ConditionalExpressionSyntax)
            {
                current = current.Parent;
            }

            return current is ReturnStatementSyntax or ArrowExpressionClauseSyntax;
        }

        private static SyntaxNode Consumed(Compilation compilation, SyntaxNode call)
        {
            var current = call;
            while (true)
            {
                if (current.Parent is AwaitExpressionSyntax or ParenthesizedExpressionSyntax)
                {
                    current = current.Parent;
                }
                else if (current.Parent is MemberAccessExpressionSyntax configure && configure.Parent is InvocationExpressionSyntax configured && IsConfigureAwait(compilation, configured))
                {
                    current = configured;
                }
                else
                {
                    return current;
                }
            }
        }

        // The call is ConfigureAwait of Task, Task<T>, ValueTask or ValueTask<T>.
        private static bool IsConfigureAwait(Compilation compilation, InvocationExpressionSyntax invocation) =>
            UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, invocation.SyntaxTree).GetSymbolInfo(invocation).Symbol is IMethodSymbol { Name: "ConfigureAwait" } method
            && (WellKnown.IsSdkType(compilation, method.ContainingType, "System.Threading.Tasks.Task")
                || WellKnown.IsSdkType(compilation, method.ContainingType, "System.Threading.Tasks.Task`1")
                || WellKnown.IsSdkType(compilation, method.ContainingType, "System.Threading.Tasks.ValueTask")
                || WellKnown.IsSdkType(compilation, method.ContainingType, "System.Threading.Tasks.ValueTask`1"));

        private readonly record struct ElementRead(string Name, LoudSinkOutcome Outcome, bool NameKnown = true)
        {
            // An element read that is not followed (the tuple is handed on, the target is no variable): nothing is known of it, so it is unproven whatever it is called.
            public static ElementRead Opaque => new(string.Empty, new LoudSinkOutcome(LoudLevel.Unproven, UnprovenReason.UnresolvedCall, Kind: UnprovenKind.Reason), NameKnown: false);
        }

        // How a caller reads element index of the call's tuple: by deconstruction, by member access, or through a local it keeps.
        private static IEnumerable<ElementRead> ElementReadsOf(Compilation compilation, SyntaxNode call, int index)
        {
            var consumed = Consumed(compilation, call);
            var model = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, consumed.SyntaxTree);

            switch (consumed.Parent)
            {
                case AssignmentExpressionSyntax assignment when assignment.Right == consumed && model.GetOperation(assignment) is IDeconstructionAssignmentOperation deconstruction:
                    return DeconstructedRead(compilation, deconstruction, index);
                case MemberAccessExpressionSyntax access when access.Expression == consumed:
                    return IsTupleElement(model, access.Name, index)
                        ? new[] { new ElementRead(access.Name.Identifier.ValueText, SymbolReads.EvaluateExpressionLoudSink(compilation, access)) }
                        : Array.Empty<ElementRead>();
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator } when model.GetDeclaredSymbol(declarator) is ILocalSymbol local:
                    return SymbolReads.ReferencesTo(compilation, local)
                        .Select(reference => reference.Parent as MemberAccessExpressionSyntax)
                        .OfType<MemberAccessExpressionSyntax>()
                        .Where(access => access.Expression is IdentifierNameSyntax && IsTupleElement(UnnecessaryGuardGuard.Analysis.CompilationModels.Of(compilation, access.SyntaxTree), access.Name, index))
                        .Select(access => new ElementRead(access.Name.Identifier.ValueText, SymbolReads.EvaluateExpressionLoudSink(compilation, access)));
                case ExpressionStatementSyntax:
                    // The tuple is discarded: nothing reads it.
                    return Array.Empty<ElementRead>();
                default:
                    // Handed on (an argument, a return, a conditional): the elements are read where it goes, and that is not followed.
                    return new[] { ElementRead.Opaque };
            }
        }

        private static bool IsTupleElement(SemanticModel model, SimpleNameSyntax name, int index) =>
            model.GetSymbolInfo(name).Symbol is IFieldSymbol field
            && field.ContainingType is { IsTupleType: true } owner
            && index < owner.TupleElements.Length
            && (SymbolEqualityComparer.Default.Equals(owner.TupleElements[index], field) || SymbolEqualityComparer.Default.Equals(owner.TupleElements[index], field.CorrespondingTupleField));

        // The target of element index in (a, b) = call or var (a, b) = call, followed afterwards unless it is a discard.
        private static ElementRead[] DeconstructedRead(Compilation compilation, IDeconstructionAssignmentOperation deconstruction, int index)
        {
            var targets = TargetsOf(deconstruction.Target);
            var symbol = SymbolOfTarget(targets[index]);

            if (symbol is null)
            {
                // A discard has no variable to read; a nested tuple, an array element or an indexer is read somewhere that is not followed.
                return targets[index] is IDiscardOperation or IDeclarationExpressionOperation { Expression: IDiscardOperation }
                    ? Array.Empty<ElementRead>()
                    : new[] { ElementRead.Opaque };
            }

            var statement = WritingStatement(deconstruction);
            var outcome = SymbolReads.EvaluateLoudSink(compilation, symbol, statement);
            return outcome == LoudSinkOutcome.ProvenSilent
                ? Array.Empty<ElementRead>()
                : new[] { new ElementRead(symbol.Name, outcome) };
        }

        // The targets of a deconstruction, in tuple order: var (a, b) is a declaration of a tuple, (a, b) is a tuple.
        private static ImmutableArray<IOperation> TargetsOf(IOperation target) => target switch
        {
            IDeclarationExpressionOperation { Expression: ITupleOperation declared } => declared.Elements,
            ITupleOperation tuple => tuple.Elements,
            _ => throw new UnreachableException("A deconstruction target is a declaration or a tuple."),
        };

        private static ISymbol? SymbolOfTarget(IOperation element)
        {
            var inner = element is IDeclarationExpressionOperation declaration ? declaration.Expression : element;
            return inner is ILocalReferenceOperation local ? local.Local
                : inner is IMemberReferenceOperation { Member: IFieldSymbol or IPropertySymbol } member ? member.Member
                : null;
        }

        // R2: a recording call, or a call holding one as an argument, given reason text, on a receiver that reaches a loud sink.
        private static LoudSinkOutcome EvaluateRecording(Compilation compilation, IOperation raw)
        {
            var value = ValidityTests.StripConversions(raw) ?? raw;
            var calls = value is IInvocationOperation call
                ? new[] { call }.Concat(call.Arguments.Select(argument => ValidityTests.StripConversions(argument.Value)).OfType<IInvocationOperation>())
                : Enumerable.Empty<IInvocationOperation>();
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var candidate in calls)
            {
                best = SymbolReads.Max(best, EvaluateRecordingCall(compilation, candidate));
            }

            return best;
        }

        private static LoudSinkOutcome EvaluateRecordingCall(Compilation compilation, IInvocationOperation call)
        {
            // A call that is handed a text on a receiver the code keeps: whether it records it is decided by what is then done with the receiver
            // (printed, logged or thrown on), which is followed below.
            if (!call.Arguments.Any(argument => IsText(argument.Value))
                || ReceiverSymbols(call.Instance) is not { Count: > 0 } receivers)
            {
                return LoudSinkOutcome.ProvenSilent;
            }

            var statement = WritingStatement(call);
            var best = LoudSinkOutcome.ProvenSilent;
            foreach (var receiver in receivers)
            {
                best = SymbolReads.Max(best, SymbolReads.EvaluateLoudSink(compilation, receiver, statement));
            }

            return best;
        }

        // The fields, properties and parameters the receiver is reached through; null when it starts at a local or is not a plain member path.
        private static List<ISymbol>? ReceiverSymbols(IOperation? receiver)
        {
            var stripped = ValidityTests.StripConversions(receiver);
            return stripped switch
            {
                IParameterReferenceOperation parameter => new List<ISymbol> { parameter.Parameter },
                IInstanceReferenceOperation => new List<ISymbol>(),
                IFieldReferenceOperation field => Prepend(field.Field, field.Instance),
                IPropertyReferenceOperation property => Prepend(property.Property, property.Instance),
                _ => null,
            };
        }

        private static List<ISymbol>? Prepend(ISymbol member, IOperation? owner) =>
            owner is null ? new List<ISymbol> { member } : ReceiverSymbols(owner) is { } rest ? rest.Prepend(member).ToList() : null;
    }
}
