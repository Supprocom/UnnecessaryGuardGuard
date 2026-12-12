using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// The result-reason trace (spec 2.2): the value a replace site puts in place carries the reason it was put there, and
    /// somebody can read that reason. Two shapes. A value that holds a reason: a tuple, an object, a <c>with</c> or a factory
    /// call with an element, argument or member named for a reason (reason, error, message, failure, why, detail, details,
    /// problem) or holding reason text, where the tuple element, property or field that receives it is read elsewhere or visible
    /// outside the assembly. A recording call (Add, Record, Fail, Report, Mark, Note) given reason text on a field, a parameter
    /// or a member of one, whose receiver is read elsewhere or visible outside the assembly. A value that is only a distinct
    /// constant (a bool, null, an enum member) is no trace, and a reason that cannot be followed to a reader is none.
    /// </summary>
    internal static class ResultReason
    {
        private static readonly HashSet<string> ReasonWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "reason", "error", "message", "failure", "why", "detail", "details", "problem",
        };

        private static readonly HashSet<string> RecordingNames = new(StringComparer.Ordinal) { "Add", "Record", "Fail", "Report", "Mark", "Note" };

        /// <summary>True when one of the replacement <paramref name="values"/> leaves a readable reason.</summary>
        public static bool Holds(Compilation compilation, IEnumerable<IOperation> values) =>
            values.Any(value => IsRecording(compilation, value) || CarriesReason(compilation, value));

        private static bool HasReasonName(string? name) =>
            name is not null && SiteColumnRules.WordsOf(name).Any(word => ReasonWords.Contains(word));

        private static bool IsException(ITypeSymbol? type)
        {
            for (var current = type; current is not null; current = current.BaseType)
            {
                if (string.Equals(current.ToDisplayString(), "System.Exception", StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }

        // A non-empty string constant or literal, an interpolated string, a concatenation holding one, or <exception>.Message.
        private static bool IsText(IOperation? operation)
        {
            var stripped = ValidityTests.StripConversions(operation);
            return stripped switch
            {
                null => false,
                IInterpolatedStringOperation => true,
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Add } sum => IsText(sum.LeftOperand) || IsText(sum.RightOperand),
                IPropertyReferenceOperation { Property.Name: "Message", Instance: { } owner } => IsException(owner.Type),
                _ => StringConstantOf(stripped) is { Length: > 0 },
            };
        }

        // The constant of a string-typed operation as a typed value: the one place an untyped constant is read.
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

        // R1: a tuple, an object, a with or a factory call carrying a reason that is stored where it can be read.
        private static bool CarriesReason(Compilation compilation, IOperation raw)
        {
            var statement = WritingStatement(raw);
            var value = ValidityTests.StripConversions(raw) ?? raw;

            // UGG override: UGG3103
            // Guard: answers "no reason carried" for any other value shape.
            // From: the replacement values of a guard site.
            // Not fixed there: every value shape not listed is a value without a reason.
            // Proof: ResultReasonTests.ABoolSentinelCarriesNoReasonAsync
            // Trace: none: the default keeps the site reported (the safe side).
            return value switch
            {
                ITupleOperation tuple => TupleReasonRead(compilation, raw, tuple),
                IObjectCreationOperation creation => ArgumentsStoreReason(compilation, creation.Arguments, statement) || InitializersStoreReason(compilation, creation.Initializer, statement),
                IWithOperation with => InitializersStoreReason(compilation, with.Initializer, statement),
                IInvocationOperation call => ArgumentsStoreReason(compilation, call.Arguments, statement),
                _ => false,
            };
        }

        private static bool InitializersStoreReason(Compilation compilation, IObjectOrCollectionInitializerOperation? initializer, SyntaxNode statement) =>
            initializer is not null
            && initializer.Initializers.OfType<ISimpleAssignmentOperation>().Any(assignment =>
                assignment.Target is IMemberReferenceOperation { Member: IFieldSymbol or IPropertySymbol } target
                && (HasReasonName(target.Member.Name) || IsText(assignment.Value))
                && SymbolReads.IsObserved(compilation, target.Member, statement));

        private static bool ArgumentsStoreReason(Compilation compilation, ImmutableArray<IArgumentOperation> arguments, SyntaxNode statement) =>
            arguments.Any(argument =>
                argument.ArgumentKind == ArgumentKind.Explicit
                && argument.Parameter is { } parameter
                && (HasReasonName(parameter.Name) || HasReasonName((argument.Syntax as ArgumentSyntax)?.NameColon?.Name.Identifier.ValueText) || IsText(argument.Value))
                && StoredMembers(compilation, parameter.OriginalDefinition, new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default) { parameter.OriginalDefinition }).Any(member => SymbolReads.IsObserved(compilation, member, statement)));

        // The fields and properties a parameter ends up in: assigned, initialized, or passed on to a parameter that is. The
        // visited parameters stop a cycle of calls; they are no limit on how far a reason is followed.
        private static IEnumerable<ISymbol> StoredMembers(Compilation compilation, IParameterSymbol parameter, HashSet<IParameterSymbol> visited)
        {
            var positional = parameter.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType.IsRecord: true } constructor
                && parameter.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax().Parent?.Parent is RecordDeclarationSyntax)
                    ? constructor.ContainingType.GetMembers(parameter.Name).OfType<IPropertySymbol>().Cast<ISymbol>()
                    : Enumerable.Empty<ISymbol>();
            var uses = ScanRoots(compilation, parameter)
                .SelectMany(root => root.DescendantsAndSelf())
                .OfType<IParameterReferenceOperation>()
                .Where(use => SymbolEqualityComparer.Default.Equals(use.Parameter.OriginalDefinition, parameter));
            return positional.Concat(uses.SelectMany(use => StoresOf(compilation, use, visited)));
        }

        private static IEnumerable<IOperation> ScanRoots(Compilation compilation, IParameterSymbol parameter) =>
            (parameter.ContainingSymbol?.DeclaringSyntaxReferences ?? ImmutableArray<SyntaxReference>.Empty).SelectMany(reference =>
            {
                var syntax = reference.GetSyntax();
                var model = compilation.GetSemanticModel(syntax.SyntaxTree);
                var initializers = syntax is TypeDeclarationSyntax type
                    ? type.Members.SelectMany(member => member.ChildNodes().OfType<EqualsValueClauseSyntax>().Concat(member.DescendantNodes().OfType<EqualsValueClauseSyntax>())).Select(clause => clause.Value)
                    : Enumerable.Empty<SyntaxNode>();
                return initializers.Append(syntax).Select(node => model.GetOperation(node)).OfType<IOperation>();
            });

        private static IEnumerable<ISymbol> StoresOf(Compilation compilation, IOperation use, HashSet<IParameterSymbol> visited)
        {
            var current = use;
            while (current.Parent is IConversionOperation conversion)
            {
                current = conversion;
            }


            // UGG override: UGG3103
            // Guard: answers "not stored" for a use of the parameter that is not an assignment, an initializer or a pass-on argument.
            // From: the uses of a parameter in its method.
            // Not fixed there: any other use (a read of a property, a concatenation) stores nothing.
            // Proof: ResultReasonTests.AParameterUsedOnlyForItsLengthStoresNoReasonAsync
            // Trace: none: the default keeps the site reported (the safe side).
            return current.Parent switch
            {
                ISimpleAssignmentOperation { Target: IMemberReferenceOperation { Member: IFieldSymbol or IPropertySymbol } target } assignment when assignment.Value == current => new[] { target.Member },
                IFieldInitializerOperation field => field.InitializedFields.Cast<ISymbol>(),
                IPropertyInitializerOperation property => property.InitializedProperties.Cast<ISymbol>(),
                IArgumentOperation { Parameter: { } passed } when visited.Add(passed.OriginalDefinition) => StoredMembers(compilation, passed.OriginalDefinition, visited),
                _ => Enumerable.Empty<ISymbol>(),
            };
        }

        // R1 for a tuple returned from a method: an element that holds a reason, read by a caller that deconstructs it or reads a member.
        private static bool TupleReasonRead(Compilation compilation, IOperation raw, ITupleOperation tuple)
        {
            var model = compilation.GetSemanticModel(raw.Syntax.SyntaxTree);
            if (!FlowsOut(raw.Syntax) || model.GetEnclosingSymbol(raw.Syntax.SpanStart) is not IMethodSymbol method)
            {
                return false;
            }

            var callers = SymbolReads.ReferencesTo(compilation, method).Select(CallOf).OfType<InvocationExpressionSyntax>().ToList();
            return tuple.Elements.Select((element, index) => (element, index)).Any(pair =>
            {
                var own = TupleNames(raw, tuple, pair.index).Any(HasReasonName) || IsText(pair.element);
                return callers.Any(call => ElementReadsOf(compilation, call, pair.index).Any(read => read.Observed && (own || HasReasonName(read.Name))));
            });
        }

        private static IEnumerable<string> TupleNames(IOperation raw, ITupleOperation tuple, int index)
        {
            var written = (tuple.Syntax as TupleExpressionSyntax)?.Arguments[index].NameColon?.Name.Identifier.ValueText;
            var natural = tuple.NaturalType is INamedTypeSymbol { IsTupleType: true } natureType && index < natureType.TupleElements.Length ? natureType.TupleElements[index].Name : null;
            var converted = raw.Type is INamedTypeSymbol { IsTupleType: true } convertedType && index < convertedType.TupleElements.Length ? convertedType.TupleElements[index].Name : null;
            return new[] { written, natural, converted }.OfType<string>();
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

        // The call a reference to a method is the callee of, climbing past an await and ConfigureAwait.
        private static SyntaxNode? CallOf(IdentifierNameSyntax name)
        {
            SyntaxNode callee = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
            return callee.Parent is InvocationExpressionSyntax call && call.Expression == callee ? call : null;
        }

        private static SyntaxNode Consumed(SyntaxNode call)
        {
            var current = call;
            while (true)
            {
                if (current.Parent is AwaitExpressionSyntax or ParenthesizedExpressionSyntax)
                {
                    current = current.Parent;
                }
                else if (current.Parent is MemberAccessExpressionSyntax { Name.Identifier.ValueText: "ConfigureAwait" } configure && configure.Parent is InvocationExpressionSyntax configured)
                {
                    current = configured;
                }
                else
                {
                    return current;
                }
            }
        }

        private readonly record struct ElementRead(string Name, bool Observed);

        // How a caller reads element index of the call's tuple: by deconstruction, by member access, or through a local it keeps.
        private static IEnumerable<ElementRead> ElementReadsOf(Compilation compilation, SyntaxNode call, int index)
        {
            var consumed = Consumed(call);
            var model = compilation.GetSemanticModel(consumed.SyntaxTree);

            // UGG override: UGG3103
            // Guard: reads no element of a call that is used in any way other than deconstructed, read through a member or kept in a local.
            // From: the calls of a tuple-returning method.
            // Not fixed there: passing the tuple on (an argument, a return) leaves no element this rule can follow to a reader.
            // Proof: ResultReasonTests.ATupleHandedToAnotherCallIsNotFollowedAsync
            // Trace: none: the default keeps the site reported (the safe side).
            switch (consumed.Parent)
            {
                case AssignmentExpressionSyntax assignment when assignment.Right == consumed && model.GetOperation(assignment) is IDeconstructionAssignmentOperation deconstruction:
                    return DeconstructedRead(compilation, deconstruction, index);
                case MemberAccessExpressionSyntax access when access.Expression == consumed:
                    return IsTupleElement(model, access.Name, index) ? new[] { new ElementRead(access.Name.Identifier.ValueText, true) } : Array.Empty<ElementRead>();
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator } when model.GetDeclaredSymbol(declarator) is ILocalSymbol local:
                    return SymbolReads.ReferencesTo(compilation, local)
                        .Select(reference => reference.Parent as MemberAccessExpressionSyntax)
                        .OfType<MemberAccessExpressionSyntax>()
                        .Where(access => access.Expression is IdentifierNameSyntax && IsTupleElement(compilation.GetSemanticModel(access.SyntaxTree), access.Name, index))
                        .Select(access => new ElementRead(access.Name.Identifier.ValueText, true));
                default:
                    return Array.Empty<ElementRead>();
            }
        }

        private static bool IsTupleElement(SemanticModel model, SimpleNameSyntax name, int index) =>
            model.GetSymbolInfo(name).Symbol is IFieldSymbol field
            && field.ContainingType is { IsTupleType: true } owner
            && index < owner.TupleElements.Length
            && (SymbolEqualityComparer.Default.Equals(owner.TupleElements[index], field) || SymbolEqualityComparer.Default.Equals(owner.TupleElements[index], field.CorrespondingTupleField));

        // The target of element index in (a, b) = call or var (a, b) = call, read afterwards unless it is a discard.
        private static ElementRead[] DeconstructedRead(Compilation compilation, IDeconstructionAssignmentOperation deconstruction, int index)
        {
            var targets = TargetsOf(deconstruction.Target);
            var symbol = SymbolOfTarget(targets[index]);

            // UGG override: UGG3103
            // Guard: a discarded element, or a target that is no variable, has nothing that can be read.
            // From: the targets of a deconstruction.
            // Not fixed there: a discard has no variable to read.
            // Proof: ResultReasonTests.ADiscardedTupleElementIsNotReadAsync
            // Trace: none: the exit keeps the site reported (the safe side).
            if (symbol is null)
            {
                return Array.Empty<ElementRead>();
            }

            var statement = WritingStatement(deconstruction);
            return SymbolReads.IsObserved(compilation, symbol, statement)
                ? new[] { new ElementRead(symbol.Name, true) }
                : Array.Empty<ElementRead>();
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

        // R2: a recording call, or a call holding one as an argument, given reason text, on a receiver that is not a local.
        private static bool IsRecording(Compilation compilation, IOperation raw)
        {
            var value = ValidityTests.StripConversions(raw) ?? raw;
            var calls = value is IInvocationOperation call
                ? new[] { call }.Concat(call.Arguments.Select(argument => ValidityTests.StripConversions(argument.Value)).OfType<IInvocationOperation>())
                : Enumerable.Empty<IInvocationOperation>();
            return calls.Any(candidate => IsRecordingCall(compilation, candidate));
        }

        private static bool IsRecordingCall(Compilation compilation, IInvocationOperation call) =>
            RecordingNames.Contains(call.TargetMethod.Name)
            && call.Arguments.Any(argument => IsText(argument.Value))
            && ReceiverSymbols(call.Instance) is { Count: > 0 } receivers
            && receivers.Any(receiver => IsReceiverObserved(compilation, receiver, WritingStatement(call)));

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

        private static bool IsReceiverObserved(Compilation compilation, ISymbol receiver, SyntaxNode statement) =>
            receiver is IParameterSymbol parameter
                ? parameter.RefKind != RefKind.None || (parameter.ContainingSymbol is IMethodSymbol method && SymbolReads.IsExposed(method))
                : SymbolReads.IsObserved(compilation, receiver, statement);
    }
}
