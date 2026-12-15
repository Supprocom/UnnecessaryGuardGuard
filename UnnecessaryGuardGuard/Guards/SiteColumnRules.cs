using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Reads the trace and value columns of a site off its diverting branch (spec 2.2).</summary>
    internal static class SiteColumnRules
    {
        private static readonly string[] FailurePrefixes = { "Fail", "Fault", "Error", "Invalid", "Refus", "Reject", "Unsupported", "NotFound" };

        private static readonly char[] Space = { ' ' };

        private static readonly string[] ValidityWords = { "valid" };

        private static readonly HashSet<string> LoggingWords = new(StringComparer.Ordinal) { "Log", "Logger", "Trace", "Warn", "Warning", "Debug", "Print" };

        private static readonly string[] ReasonWords = { "Reason", "Error", "Failure", "Problem", "Warning", "Message", "Diagnostic", "Rejected", "Skipped", "Dropped" };

        /// <summary>The columns of a site whose diverting branch is <paramref name="branch"/> and whose substitute value is <paramref name="value"/>.</summary>
        /// <param name="compilation">The compilation the site is in: what a branch writes counts only when it is read in it.</param>
        /// <param name="failing">The failing column.</param>
        /// <param name="kind">The guard's kind.</param>
        /// <param name="branch">The statements of the diverting branch.</param>
        /// <param name="returnType">The containing method's return type.</param>
        /// <param name="value">The value the branch returns or writes in place of the tested one, when it has one.</param>
        public static SiteColumns Of(Compilation compilation, string failing, GuardKind kind, ImmutableArray<IOperation> branch, ITypeSymbol? returnType, IOperation? value) =>
            new(failing, TraceOf(compilation, kind, branch, returnType, branchIsValue: false, value), ValueOf(kind, value));

        /// <summary>The branch as a list of statements: none for a branch the site does not have.</summary>
        public static ImmutableArray<IOperation> Branch(IOperation? branch) =>
            branch is null ? ImmutableArray<IOperation>.Empty : ImmutableArray.Create(branch);

        /// <summary>The value the branch returns when its last statement is a <c>return</c>.</summary>
        public static IOperation? ReturnedValueOf(IOperation? branch) =>
            branch is IBlockOperation block ? ReturnedValueOf(block.Operations.LastOrDefault())
            : branch is IReturnOperation { Kind: OperationKind.Return } returned ? returned.ReturnedValue
            : null;

        /// <summary>The value column: only a reject or replace puts a value in place of the tested one.</summary>
        public static string ValueOf(GuardKind kind, IOperation? value) =>
            kind is GuardKind.Reject or GuardKind.Replace ? (value is null ? "computed" : Classify(value)) : "none";

        /// <summary>constant (null included), default, empty or computed.</summary>
        public static string Classify(IOperation value)
        {
            var stripped = ValidityTests.StripConversions(value) ?? value;
            return stripped switch
            {
                IDefaultValueOperation => "default",
                _ when IsEmptyValue(stripped) => "empty",
                _ => stripped.ConstantValue.HasValue ? "constant" : "computed",
            };
        }

        /// <summary>The value column of a clamp call: the bounds it puts in place are constants unless a <c>Clamp</c> takes computed ones.</summary>
        public static string ClampValue(IInvocationOperation invocation) =>
            string.Equals(invocation.TargetMethod.Name, "Clamp", StringComparison.Ordinal)
            && !invocation.Arguments.Where(argument => argument.Parameter is { Name: "min" or "max" }).All(argument => argument.Value.ConstantValue.HasValue)
                ? "computed"
                : "constant";

        /// <summary>The trace column of a branch (the first that holds): throws, returns-failure, logs, counts, reason, result-reason, none.</summary>
        public static string TraceOf(Compilation compilation, GuardKind kind, ImmutableArray<IOperation> branch, ITypeSymbol? returnType, bool branchIsValue, IOperation? value = null)
        {
            var nodes = branch.SelectMany(Nodes).ToList();
            var calls = nodes.OfType<IInvocationOperation>().ToList();
            var returned = nodes.OfType<IReturnOperation>().Where(statement => statement.Kind == OperationKind.Return).Select(statement => statement.ReturnedValue).ToList();
            var failureValues = branchIsValue ? returned.Concat(branch).ToList() : returned;
            var replacements = kind == GuardKind.Replace ? returned.Concat(branchIsValue ? branch : Enumerable.Empty<IOperation>()).Append(value).OfType<IOperation>().Distinct().ToList() : new List<IOperation>();
            return kind == GuardKind.Refuse || nodes.Any(node => IsThrowing(compilation, node)) ? "throws"
                : kind == GuardKind.Reject || failureValues.Any(value => IsFailureValue(value, returnType)) ? "returns-failure"
                : calls.Any(IsLogging) ? "logs"
                : nodes.Any(node => IsCount(compilation, node)) || calls.Any(call => IsInterlockedObserved(compilation, call)) ? "counts"
                : calls.Any(call => IsDiagnosticReport(compilation, call)) || nodes.Any(IsValidityFlagWrite) || nodes.Any(node => IsReasonWrite(compilation, node)) || calls.Any(call => IsReasonAdd(compilation, call)) ? "reason"
                : ResultReason.Holds(compilation, replacements) ? "result-reason"
                : "none";
        }

        private static IEnumerable<IOperation> Nodes(IOperation root)
        {
            yield return root;
            foreach (var child in root.ChildOperations.Where(child => child is not (IAnonymousFunctionOperation or ILocalFunctionOperation)))
            {
                foreach (var node in Nodes(child))
                {
                    yield return node;
                }
            }
        }

        private static bool IsThrowing(Compilation compilation, IOperation node, int depth = 0)
        {
            if (node is IThrowOperation)
            {
                return true;
            }

            if (node is not IInvocationOperation call)
            {
                return false;
            }

            if (GuardWalker.IsThrowHelper(call.TargetMethod) || GuardWalker.IsDoesNotReturn(call.TargetMethod))
            {
                return true;
            }

            if (depth >= 2 || !CanInspectHelperBody(compilation, call.TargetMethod, out var helperOp))
            {
                return false;
            }

            return !Nodes(helperOp!).OfType<IReturnOperation>().Any(ret => ret.Kind == OperationKind.Return)
                && Nodes(helperOp!).Any(inner => !ReferenceEquals(inner, helperOp) && IsThrowing(compilation, inner, depth + 1));
        }

        private static bool CanInspectHelperBody(Compilation compilation, IMethodSymbol method, out IOperation? bodyOperation)
        {
            bodyOperation = null;
            var definition = method.OriginalDefinition;
            if (definition.IsAbstract
                || definition.IsVirtual
                || (definition.IsOverride && !definition.IsSealed)
                || definition.ContainingType?.TypeKind == TypeKind.Interface
                || !SymbolEqualityComparer.Default.Equals(definition.ContainingAssembly, compilation.Assembly)
                || definition.DeclaringSyntaxReferences.IsEmpty)
            {
                return false;
            }

            var syntax = definition.DeclaringSyntaxReferences[0].GetSyntax();
            if (!compilation.ContainsSyntaxTree(syntax.SyntaxTree))
            {
                return false;
            }

            bodyOperation = compilation.GetSemanticModel(syntax.SyntaxTree).GetOperation(syntax);
            return bodyOperation is not null;
        }

        private static ISymbol? StaticMemberOf(IOperation? value) =>
            value is IFieldReferenceOperation field ? field.Field
            : value is IPropertyReferenceOperation property ? property.Property
            : value is IInvocationOperation invocation ? invocation.TargetMethod
            : null;

        private static ITypeSymbol? Unwrapped(ITypeSymbol? type)
        {
            var unwrapped = GuardWalker.EffectiveReturnType(type);
            return unwrapped is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : unwrapped;
        }

        // A returned static member, or call, of the method's return type whose name says it failed.
        private static bool IsFailureValue(IOperation? value, ITypeSymbol? returnType) =>
            StaticMemberOf(ValidityTests.StripConversions(value)) is { IsStatic: true } member
            && FailurePrefixes.Any(prefix => member.Name.StartsWith(prefix, StringComparison.Ordinal))
            && Unwrapped(returnType) is { } expected
            && SymbolEqualityComparer.Default.Equals(member.ContainingType?.OriginalDefinition, expected.OriginalDefinition);

        private static SyntaxNode WritingStatement(IOperation node) =>
            node.Syntax.FirstAncestorOrSelf<Microsoft.CodeAnalysis.CSharp.Syntax.StatementSyntax>() ?? node.Syntax;

        private static ISymbol? SymbolOfTarget(IOperation? target) =>
            target is IFieldReferenceOperation field ? field.Field
            : target is IPropertyReferenceOperation property ? property.Property
            : target is IParameterReferenceOperation { Parameter.RefKind: RefKind.Out or RefKind.Ref } parameter ? parameter.Parameter
            : null;

        private static ISymbol? SymbolOfCollection(IOperation? collection) =>
            collection is ILocalReferenceOperation local ? local.Local
            : collection is IParameterReferenceOperation parameter ? parameter.Parameter
            : SymbolOfTarget(collection);

        // A count counts only when the field or property it moves is read elsewhere or visible outside the assembly.
        private static bool IsCount(Compilation compilation, IOperation node)
        {
            var target = node is IIncrementOrDecrementOperation increment ? increment.Target
                : node is ICompoundAssignmentOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract } compound ? compound.Target
                : null;
            return target is IFieldReferenceOperation or IPropertyReferenceOperation
                && SymbolOfTarget(target) is { } symbol
                && SymbolReads.IsObserved(compilation, symbol, WritingStatement(node));
        }

        private static bool IsInterlockedObserved(Compilation compilation, IInvocationOperation call) =>
            string.Equals(call.TargetMethod.ContainingType?.ToDisplayString(), "System.Threading.Interlocked", StringComparison.Ordinal)
            && (call.Arguments.IsEmpty || SymbolOfTarget(ValidityTests.StripConversions(call.Arguments[0].Value)) is not { } symbol || SymbolReads.IsObserved(compilation, symbol, WritingStatement(call)));

        private static bool IsDiagnosticReport(Compilation compilation, IInvocationOperation call, int depth = 0)
        {
            if (string.Equals(call.TargetMethod.Name, "ReportDiagnostic", StringComparison.Ordinal))
            {
                return true;
            }

            return depth < 2
                && CanInspectHelperBody(compilation, call.TargetMethod, out var helperOp)
                && Nodes(helperOp!).OfType<IInvocationOperation>().Any(inner => IsDiagnosticReport(compilation, inner, depth + 1));
        }

        private static bool HasWord(string? name, string[] words) =>
            name is not null && words.Any(word => name.Contains(word, StringComparison.OrdinalIgnoreCase));

        private static bool IsReasonWrite(Compilation compilation, IOperation node) =>
            node is IAssignmentOperation assignment
            && SymbolOfTarget(assignment.Target) is { } symbol
            && HasWord(symbol.Name, ReasonWords)
            && SymbolReads.IsObserved(compilation, symbol, WritingStatement(node));

        private static bool IsReasonAdd(Compilation compilation, IInvocationOperation call) =>
            call.TargetMethod.Name is "Add" or "TryAdd" or "Insert" or "Enqueue" or "Push"
            && SymbolOfCollection(call.Instance) is { } symbol
            && HasWord(symbol.Name, ReasonWords)
            && SymbolReads.IsObserved(compilation, symbol, WritingStatement(call));

        // Device code: a write of a validity flag, through a pointer or to a field, property or element named for it.
        private static bool IsValidityFlagWrite(IOperation node) =>
            node is IAssignmentOperation assignment
            && assignment.Target.DescendantsAndSelf().Any(part => HasWord(
                part is IFieldReferenceOperation field ? field.Field.Name
                : part is IPropertyReferenceOperation property ? property.Property.Name
                : part is IArrayElementReferenceOperation { ArrayReference: ILocalReferenceOperation local } ? local.Local.Name
                : part is IArrayElementReferenceOperation { ArrayReference: IParameterReferenceOperation parameter } ? parameter.Parameter.Name
                : null,
                ValidityWords));

        // Whole words only (Math.Log, Catalog and Dialog are not logging); a call below Information level, or conditional, is not.
        private static bool IsLogging(IInvocationOperation call)
        {
            var method = call.TargetMethod;
            var words = WordsOf(method.Name);
            var owner = WordsOf(method.ContainingType?.Name ?? string.Empty);
            var named = words.Concat(owner).Any(word => LoggingWords.Contains(word))
                || string.Join(" ", words).Contains("Write Line", StringComparison.Ordinal)
                || string.Equals(method.ContainingType?.ToDisplayString(), "System.Console", StringComparison.Ordinal)
                || HasAttribute(method, "Microsoft.Extensions.Logging.LoggerMessageAttribute");
            return named && !IsMath(method.ContainingType) && !HasAttribute(method, "System.Diagnostics.ConditionalAttribute") && !IsBelowInformation(call);
        }

        // Math.Log and the numbers' own Log are logarithms.
        private static bool IsMath(INamedTypeSymbol? owner) =>
            owner is not null
            && (string.Equals(owner.ToDisplayString(), "System.Math", StringComparison.Ordinal)
                || string.Equals(owner.ToDisplayString(), "System.MathF", StringComparison.Ordinal)
                || ValidityTests.IsNumeric(owner)
                || ValidityTests.IsNumberInterface(owner));

        internal static List<string> WordsOf(string name) =>
            new string(name.SelectMany((letter, index) => IsWordStart(name, index) ? new[] { ' ', letter } : new[] { letter == '_' ? ' ' : letter }).ToArray())
                .Split(Space, StringSplitOptions.RemoveEmptyEntries)
                .ToList();

        // A capital that follows a lower-case letter, or that ends a run of capitals before a lower-case one (ILogger: I, Logger).
        private static bool IsWordStart(string name, int index) =>
            char.IsUpper(name[index]) && index > 0 && (char.IsLower(name[index - 1]) || (index + 1 < name.Length && char.IsLower(name[index + 1])));

        private static bool HasAttribute(ISymbol symbol, string fullName) =>
            symbol.GetAttributes().Any(attribute => string.Equals(attribute.AttributeClass?.ToDisplayString(), fullName, StringComparison.Ordinal));

        [GuardBoundary]
        private static bool IsLevelBelowInformation(string? typeName, object? value) =>
            string.Equals(typeName, "LogLevel", StringComparison.Ordinal) && value is int level && level < 2;

        // LogTrace, LogDebug, Log(LogLevel.Trace, ...) and a [LoggerMessage] method whose level is Trace or Debug.
        private static bool IsBelowInformation(IInvocationOperation call) =>
            call.TargetMethod.Name is "LogTrace" or "LogDebug"
            || call.Arguments.Any(argument => IsLevelBelowInformation(argument.Value.Type?.Name, argument.Value.ConstantValue.Value))
            || call.TargetMethod.GetAttributes()
                .Where(attribute => string.Equals(attribute.AttributeClass?.ToDisplayString(), "Microsoft.Extensions.Logging.LoggerMessageAttribute", StringComparison.Ordinal))
                .SelectMany(attribute => attribute.ConstructorArguments.Concat(attribute.NamedArguments.Select(named => named.Value)))
                .Any(argument => IsLevelBelowInformation(argument.Type?.Name, argument.Value));

        private static bool IsEmptyValue(IOperation? value) =>
            value is ICollectionExpressionOperation { Elements.IsEmpty: true }
            || (value is IInvocationOperation call && IsEmptyFactory(call.TargetMethod))
            || (value is IFieldReferenceOperation field && IsEmptyField(field.Field))
            || (value is IObjectCreationOperation creation && IsEmptyCollection(creation));

        private static bool IsEmptyFactory(IMethodSymbol method) =>
            string.Equals(method.Name, "Empty", StringComparison.Ordinal)
            && (string.Equals(method.ContainingType?.ToDisplayString(), "System.Array", StringComparison.Ordinal)
                || string.Equals(method.ContainingType?.ToDisplayString(), "System.Linq.Enumerable", StringComparison.Ordinal));

        private static bool IsEmptyField(IFieldSymbol field) =>
            string.Equals(field.Name, "Empty", StringComparison.Ordinal)
            && (field.ContainingType?.SpecialType == SpecialType.System_String
                || string.Equals(field.ContainingType?.OriginalDefinition.ToDisplayString(), "System.Collections.Immutable.ImmutableArray<T>", StringComparison.Ordinal)
                || string.Equals(field.ContainingType?.OriginalDefinition.ToDisplayString(), "System.Collections.Immutable.ImmutableList<T>", StringComparison.Ordinal));

        // new T() of a collection, with no arguments and no initializer.
        private static bool IsEmptyCollection(IObjectCreationOperation creation) =>
            creation.Arguments.IsEmpty
            && (creation.Initializer?.Initializers.IsEmpty ?? true)
            && creation.Type is { } type
            && type.SpecialType != SpecialType.System_String
            && type.AllInterfaces.Any(contract => contract.SpecialType == SpecialType.System_Collections_IEnumerable);
    }
}
