using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>
    /// UGG4004: a whole number read from bytes is used as an index, offset, count or length, and nothing on the way checks it.
    /// The number is followed through locals, arithmetic and the return values of methods of the source. It is checked where a test of
    /// it has a side that throws, logs or prints, here or in a method of the source it is handed to; a test that only returns is no
    /// check. Where it is written again, handed to code UGG has no source of or was already used as an index, nothing is said.
    /// </summary>
    internal sealed class ByteNumberRules
    {
        private const string AllocationText = "This count comes straight from bytes, and nothing checks its range before it sizes an allocation: a damaged or hostile input makes this allocate whatever it says. Check it where it is read, and throw or log when it is outside the range. Only if neither is possible, explain it with '// UGG override: UGG4004' and Why:.";

        private const string IndexText = "This index comes straight from bytes with no range check. An index outside the data throws here, but a wrong one inside it reads other data without a sign. Consider checking it where it is read, and on a value outside the range throw or log it.";

        private readonly UggCompilationState _state;
        private readonly TypingSymbols _symbols;
        private readonly HashSet<ISymbol> _cuts = new(SymbolEqualityComparer.Default);
        private readonly HashSet<INamedTypeSymbol> _indexed = new(SymbolEqualityComparer.Default);
        private readonly HashSet<INamedTypeSymbol> _sized = new(SymbolEqualityComparer.Default);

        public ByteNumberRules(UggCompilationState state, TypingSymbols symbols)
        {
            _state = state;
            _symbols = symbols;
            Compilation compilation = state.Compilation;
            AddMembers(compilation, "System.Span`1", "Slice");
            AddMembers(compilation, "System.ReadOnlySpan`1", "Slice");
            AddMembers(compilation, "System.Memory`1", "Slice");
            AddMembers(compilation, "System.ReadOnlyMemory`1", "Slice");
            AddMembers(compilation, "System.MemoryExtensions", "AsSpan");
            AddMembers(compilation, "System.MemoryExtensions", "AsMemory");
            AddMembers(compilation, "System.String", "Substring");
            AddType(compilation, _indexed, "System.Span`1");
            AddType(compilation, _indexed, "System.ReadOnlySpan`1");
            AddType(compilation, _indexed, "System.Collections.Generic.List`1");
            AddType(compilation, _sized, "System.Collections.Generic.List`1");
            AddType(compilation, _sized, "System.Collections.Generic.Dictionary`2");
            AddType(compilation, _sized, "System.Collections.Generic.HashSet`1");
            AddType(compilation, _sized, "System.Collections.Generic.Queue`1");
            AddType(compilation, _sized, "System.Collections.Generic.Stack`1");
        }

        public void Register(CompilationStartAnalysisContext context) =>
            context.RegisterOperationAction(Analyze, OperationKind.ArrayElementReference, OperationKind.ArrayCreation, OperationKind.ObjectCreation, OperationKind.PropertyReference, OperationKind.Invocation);

        private void AddMembers(Compilation compilation, string type, string name)
        {
            foreach (ISymbol member in compilation.GetTypeByMetadataName(type)?.GetMembers(name) ?? ImmutableArray<ISymbol>.Empty)
            {
                _cuts.Add(member);
            }
        }

        private static void AddType(Compilation compilation, HashSet<INamedTypeSymbol> into, string name)
        {
            if (compilation.GetTypeByMetadataName(name) is { } type)
            {
                into.Add(type);
            }
        }

        private void Analyze(OperationAnalysisContext context)
        {
            IOperation operation = context.Operation;
            if (!_state.IsAnalyzed(operation.Syntax.SyntaxTree) || Boundaries.IsInsideBoundary(context.ContainingSymbol))
            {
                return;
            }

            switch (operation)
            {
                case IArrayElementReferenceOperation element:
                    foreach (IOperation index in element.Indices)
                    {
                        Judge(context, index, allocation: false);
                    }

                    break;
                case IArrayCreationOperation array:
                    foreach (IOperation size in array.DimensionSizes)
                    {
                        Judge(context, size, allocation: true);
                    }

                    break;
                case IObjectCreationOperation { Arguments: [var first, ..], Type: INamedTypeSymbol made }
                    when _sized.Contains(made.OriginalDefinition) && first.Value.Type?.SpecialType == SpecialType.System_Int32:
                    Judge(context, first.Value, allocation: true);
                    break;
                case IPropertyReferenceOperation { Property: { IsIndexer: true, ContainingType: var owner }, Arguments: [var at] }
                    when _indexed.Contains(owner.OriginalDefinition):
                    Judge(context, at.Value, allocation: false);
                    break;
                case IInvocationOperation call when _cuts.Contains((call.TargetMethod.ReducedFrom ?? call.TargetMethod).OriginalDefinition):
                    foreach (IArgumentOperation argument in call.Arguments.Where(argument => argument.Value.Type?.SpecialType == SpecialType.System_Int32))
                    {
                        Judge(context, argument.Value, allocation: false);
                    }

                    break;
                default:
                    break;
            }
        }

        private void Judge(OperationAnalysisContext context, IOperation value, bool allocation)
        {
            if (value is IRangeOperation range)
            {
                foreach (IOperation? end in new[] { range.LeftOperand, range.RightOperand })
                {
                    if (end is not null)
                    {
                        Judge(context, end, allocation);
                    }
                }

                return;
            }

            if (!FromBytes(value, value.Syntax, new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)))
            {
                return;
            }

            ImmutableDictionary<string, string?> properties = allocation
                ? ImmutableDictionary<string, string?>.Empty
                : ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.UnprovenMaybe, "true");
            DiagnosticSeverity severity = allocation ? DiagnosticSeverity.Warning : DiagnosticSeverity.Info;
            _state.Sink.Report(
                Diagnostic.Create(UggDescriptors.For(DiagnosticIds.NumberFromBytesUnchecked, severity), value.Syntax.GetLocation(), properties, allocation ? AllocationText : IndexText),
                context.ReportDiagnostic);
        }

        // Whether the value is a whole number read from bytes that nothing has checked before it gets to `use`.
        private bool FromBytes(IOperation value, SyntaxNode use, HashSet<IMethodSymbol> entered)
        {
            switch (value)
            {
                case IConversionOperation conversion:
                    return FromBytes(conversion.Operand, use, entered);
                case IParenthesizedOperation parenthesized:
                    return FromBytes(parenthesized.Operand, use, entered);
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Hat } fromEnd:
                    return FromBytes(fromEnd.Operand, use, entered);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply } sum:
                    return FromBytes(sum.LeftOperand, use, entered) || FromBytes(sum.RightOperand, use, entered);
                case IInvocationOperation call when _symbols.IsByteRead(call.TargetMethod):
                    return IsWholeNumber(call.Type) && !_symbols.IsRereadOfOwnBytes(call);
                case IInvocationOperation call:
                    return ReturnsFromBytes(call.TargetMethod.OriginalDefinition, entered);
                case ILocalReferenceOperation { Local: var local, SemanticModel: { } model }:
                    return local.DeclaringSyntaxReferences is [var declared]
                        && declared.GetSyntax() is VariableDeclaratorSyntax { Initializer.Value: var written } declarator
                        && declarator.FirstAncestorOrSelf<MemberDeclarationSyntax>() is { } member
                        && !IsSettled(local, member, declarator.Span.End, use.SpanStart, model, new HashSet<IParameterSymbol>(SymbolEqualityComparer.Default))
                        && model.GetOperation(written) is { } source
                        && FromBytes(source, declarator, entered);
                default:
                    return false;
            }
        }

        private static bool IsWholeNumber(ITypeSymbol? type) =>
            type?.SpecialType is SpecialType.System_Int16 or SpecialType.System_UInt16 or SpecialType.System_Int32 or SpecialType.System_UInt32
                or SpecialType.System_Int64 or SpecialType.System_UInt64;

        // True when, between the two places, the number is checked, or something happens to it that is not judged.
        private bool IsSettled(ISymbol number, SyntaxNode member, int from, int to, SemanticModel model, HashSet<IParameterSymbol> followed) =>
            member.DescendantNodes().OfType<IdentifierNameSyntax>().Any(name =>
                name.SpanStart >= from
                && name.SpanStart < to
                && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, number)
                && name.Ancestors().TakeWhile(ancestor => ancestor != member).Any(ancestor => ancestor switch
                {
                    // Written again, or already used as an index: the first use is the one that is reported.
                    AssignmentExpressionSyntax assignment => assignment.Left.Span.Contains(name.Span),
                    PrefixUnaryExpressionSyntax step => step.IsKind(SyntaxKind.PreIncrementExpression) || step.IsKind(SyntaxKind.PreDecrementExpression),
                    PostfixUnaryExpressionSyntax step => step.IsKind(SyntaxKind.PostIncrementExpression) || step.IsKind(SyntaxKind.PostDecrementExpression),
                    BracketedArgumentListSyntax => true,
                    IfStatementSyntax branch => branch.Condition.Span.Contains(name.Span) && HasFailingSide(branch, to, model),
                    ConditionalExpressionSyntax choice => choice.Condition.Span.Contains(name.Span) && (Speaks(choice.WhenTrue, model) || Speaks(choice.WhenFalse, model)),
                    SwitchStatementSyntax choice => choice.Expression.Span.Contains(name.Span) && Speaks(choice, model),
                    SwitchExpressionSyntax choice => choice.GoverningExpression.Span.Contains(name.Span) && Speaks(choice, model),
                    ArgumentSyntax { Parent: ArgumentListSyntax } argument => IsCheckedByTheCallee(argument, model, followed),
                    _ => false,
                }));

        // A branch of the test that throws, logs or prints: either of its own, or, where the use stands inside it, what follows it.
        private bool HasFailingSide(IfStatementSyntax branch, int use, SemanticModel model)
        {
            if (Speaks(branch.Statement, model) || (branch.Else is { } other && Speaks(other, model)))
            {
                return true;
            }

            return branch.Else is null
                && branch.Statement.Span.Contains(use)
                && branch.Parent is BlockSyntax block
                && block.Statements.Where(statement => statement.SpanStart > branch.Span.End - 1).Any(statement => Speaks(statement, model));
        }

        private static bool Speaks(SyntaxNode node, SemanticModel model) =>
            node.DescendantNodesAndSelf().Any(part => part is ThrowStatementSyntax or ThrowExpressionSyntax
                || (part is InvocationExpressionSyntax written
                    && model.GetOperation(written) is IInvocationOperation call
                    && (SiteColumnRules.IsLogging(model.Compilation, call) || SiteColumnRules.IsDiagnosticReport(model.Compilation, call))));

        // Handed to a method of the source, the number is checked where that method checks its parameter. A method UGG has no source
        // of is not judged.
        private bool IsCheckedByTheCallee(ArgumentSyntax argument, SemanticModel model, HashSet<IParameterSymbol> followed)
        {
            if (model.GetOperation(argument) is not IArgumentOperation { Parameter: { } parameter })
            {
                return true;
            }

            if (parameter.OriginalDefinition.DeclaringSyntaxReferences is not [var declared]
                || declared.GetSyntax().FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } member)
            {
                return true;
            }

            return followed.Add(parameter.OriginalDefinition)
                && IsSettled(parameter.OriginalDefinition, member, member.SpanStart, member.Span.End, _state.GetSemanticModel(member.SyntaxTree), followed);
        }

        // A method of the source that returns such a number. Each method is entered once on one way.
        private bool ReturnsFromBytes(IMethodSymbol method, HashSet<IMethodSymbol> entered)
        {
            if (!IsWholeNumber(method.ReturnType) || method.DeclaringSyntaxReferences is not [var declared] || !entered.Add(method))
            {
                return false;
            }

            SyntaxNode body = declared.GetSyntax();
            IEnumerable<ExpressionSyntax> returned = body switch
            {
                BaseMethodDeclarationSyntax { ExpressionBody.Expression: var only } => new[] { only },
                LocalFunctionStatementSyntax { ExpressionBody.Expression: var only } => new[] { only },
                _ => body.DescendantNodes(node => node == body || node is not (LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax))
                    .OfType<ReturnStatementSyntax>().Select(statement => statement.Expression).OfType<ExpressionSyntax>(),
            };
            SemanticModel model = _state.GetSemanticModel(body.SyntaxTree);
            bool found = returned.Any(expression => model.GetOperation(expression) is { } operation && FromBytes(operation, expression, entered));
            entered.Remove(method);
            return found;
        }
    }
}
