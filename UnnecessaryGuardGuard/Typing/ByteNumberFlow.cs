using System;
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
    /// UGG4002 for a read that .NET refuses when bytes are missing: every such number is valid, so the read is reported only where the
    /// number goes on, unchecked, into the size of an allocation or into an index, offset, count or loop bound. It is followed through
    /// locals, arithmetic, return values and the methods of the source it is handed to. It is checked where a test of it has a side
    /// that throws, logs or prints; a test that only returns is no check. Where it goes anywhere else, nothing is said.
    /// </summary>
    internal sealed class ByteNumberFlow
    {
        private const string AllocationText = "This count comes straight from bytes, and nothing checks its range before it sizes an allocation: a damaged or hostile input makes this allocate whatever it says. Check it where it is read, and throw or log when it is outside the range. Only if neither is possible, explain it with '// UGG override: UGG4002' and Why:.";

        private const string IndexText = "This number comes straight from bytes with no range check, and is then used as an index, a length or a loop bound. Far outside the range it may throw, but a wrong value inside it goes unnoticed. Consider checking it where it is read, and on a value outside the range throw or log it.";

        private readonly UggCompilationState _state;
        private readonly TypingSymbols _symbols;
        private readonly HashSet<ISymbol> _cuts = new(SymbolEqualityComparer.Default);
        private readonly HashSet<INamedTypeSymbol> _sized = new(SymbolEqualityComparer.Default);
        private readonly HashSet<INamedTypeSymbol> _spans = new(SymbolEqualityComparer.Default);
        private readonly HashSet<INamedTypeSymbol> _lists = new(SymbolEqualityComparer.Default);

        public ByteNumberFlow(UggCompilationState state, TypingSymbols symbols)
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
            AddType(compilation, _spans, "System.Span`1");
            AddType(compilation, _spans, "System.ReadOnlySpan`1");
            AddType(compilation, _spans, "System.Memory`1");
            AddType(compilation, _spans, "System.ReadOnlyMemory`1");
            AddType(compilation, _lists, "System.Collections.Generic.IList`1");
            AddType(compilation, _lists, "System.Collections.Generic.IReadOnlyList`1");
            AddSized(compilation, "System.Collections.Generic.List`1");
            AddSized(compilation, "System.Collections.Generic.Dictionary`2");
            AddSized(compilation, "System.Collections.Generic.HashSet`1");
            AddSized(compilation, "System.Collections.Generic.Queue`1");
            AddSized(compilation, "System.Collections.Generic.Stack`1");
        }

        // What happens to the number at one place, and on from there.
        private enum Fate
        {
            /// <summary>Nothing that matters: the next place that reads it decides.</summary>
            Passes,

            /// <summary>Checked, written again, or gone where it is not followed: nothing is said.</summary>
            Settled,

            /// <summary>Used as an index, offset, count or loop bound.</summary>
            Indexes,

            /// <summary>Sizes an allocation.</summary>
            Sizes,
        }

        /// <summary>
        /// Reports the call when <paramref name="read"/>, the read it is or passes on, is such a read and the number goes on unchecked.
        /// </summary>
        public void Judge(OperationAnalysisContext context, IOperation call, IMethodSymbol read)
        {
            if (!_symbols.ThrowsWhenBytesAreMissing(read)
                || !_symbols.IsByteRead(read)
                || call is not IInvocationOperation
                || call.Syntax is not ExpressionSyntax written
                || call.SemanticModel is not { } model)
            {
                return;
            }

            Fate fate = Follow(written, model, new HashSet<ISymbol>(SymbolEqualityComparer.Default));
            if (fate is Fate.Sizes)
            {
                _state.Sink.Report(
                    Diagnostic.Create(UggDescriptors.UntypedRead, written.GetLocation(), AllocationText),
                    context.ReportDiagnostic);
            }
            else if (fate is Fate.Indexes)
            {
                ImmutableDictionary<string, string?> properties = ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.UnprovenMaybe, "true");
                _state.Sink.Report(
                    Diagnostic.Create(UggDescriptors.For(DiagnosticIds.UntypedRead, DiagnosticSeverity.Info), written.GetLocation(), properties, IndexText),
                    context.ReportDiagnostic);
            }
        }

        private void AddMembers(Compilation compilation, string type, string name)
        {
            foreach (ISymbol member in compilation.GetTypeByMetadataName(type)?.GetMembers(name) ?? ImmutableArray<ISymbol>.Empty)
            {
                _cuts.Add(member);
            }
        }

        private void AddSized(Compilation compilation, string name) => AddType(compilation, _sized, name);

        private static void AddType(Compilation compilation, HashSet<INamedTypeSymbol> into, string name)
        {
            if (compilation.GetTypeByMetadataName(name) is { } type)
            {
                into.Add(type);
            }
        }

        // An index counts where it says which element: on an array, a pointer, a string, a span or memory, or a list by its interface.
        // Anything else that takes it in brackets takes it as a key.
        private bool IsByPosition(ITypeSymbol? indexed) => indexed switch
        {
            IArrayTypeSymbol or IPointerTypeSymbol => true,
            INamedTypeSymbol named => named.SpecialType == SpecialType.System_String
                || _spans.Contains(named.OriginalDefinition)
                || _lists.Contains(named.OriginalDefinition)
                || named.AllInterfaces.Any(implemented => _lists.Contains(implemented.OriginalDefinition)),
            _ => false,
        };

        // Where the value of this expression goes. Each local, parameter and method is followed once on one way.
        private Fate Follow(ExpressionSyntax value, SemanticModel model, HashSet<ISymbol> entered)
        {
            SyntaxNode node = value;
            while (node.Parent is { } parent)
            {
                switch (parent)
                {
                    case ParenthesizedExpressionSyntax or CastExpressionSyntax or CheckedExpressionSyntax or RangeExpressionSyntax:
                    case PrefixUnaryExpressionSyntax unary when unary.IsKind(SyntaxKind.IndexExpression):
                    case BinaryExpressionSyntax sum when sum.IsKind(SyntaxKind.AddExpression) || sum.IsKind(SyntaxKind.SubtractExpression) || sum.IsKind(SyntaxKind.MultiplyExpression):
                        node = parent;
                        continue;
                    case BinaryExpressionSyntax comparison when IsLoopBound(comparison, node):
                        return Fate.Indexes;
                    case ArrayRankSpecifierSyntax { Parent: ArrayTypeSyntax { Parent: ArrayCreationExpressionSyntax or StackAllocArrayCreationExpressionSyntax } }:
                    case ArrayTypeSyntax { Parent: StackAllocArrayCreationExpressionSyntax }:
                        return Fate.Sizes;
                    case ArgumentSyntax { Parent: BracketedArgumentListSyntax { Parent: ElementAccessExpressionSyntax access } }:
                        return IsByPosition(model.GetTypeInfo(access.Expression).Type) ? Fate.Indexes : Fate.Passes;
                    case ArgumentSyntax argument:
                        return FollowArgument(argument, model, entered);
                    case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }:
                        return model.GetDeclaredSymbol(declarator) is ILocalSymbol local ? FollowName(local, declarator, declarator.Span.End, model, entered) : Fate.Settled;
                    case AssignmentExpressionSyntax { Left: ElementAccessExpressionSyntax element } filled
                        when filled.IsKind(SyntaxKind.SimpleAssignmentExpression) && filled.Right == node
                        && model.GetSymbolInfo(element.Expression).Symbol is ILocalSymbol { Type: IArrayTypeSymbol } array:
                        return FollowArray(array, filled, filled.Span.End, model, entered);
                    case AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && assignment.Right == node:
                        return model.GetSymbolInfo(assignment.Left).Symbol is ILocalSymbol target ? FollowName(target, assignment, assignment.Span.End, model, entered) : Fate.Settled;
                    case ReturnStatementSyntax or ArrowExpressionClauseSyntax:
                        return model.GetEnclosingSymbol(node.SpanStart) is IMethodSymbol method ? FollowReturn(method, entered) : Fate.Settled;
                    default:
                        return Fate.Passes;
                }
            }

            return Fate.Passes;
        }

        private static bool IsLoopBound(BinaryExpressionSyntax comparison, SyntaxNode side) =>
            (comparison.IsKind(SyntaxKind.LessThanExpression) || comparison.IsKind(SyntaxKind.LessThanOrEqualExpression)
                || comparison.IsKind(SyntaxKind.GreaterThanExpression) || comparison.IsKind(SyntaxKind.GreaterThanOrEqualExpression))
            && (comparison.Left == side || comparison.Right == side)
            && ((comparison.Parent is ForStatementSyntax counted && counted.Condition == comparison)
                || (comparison.Parent is WhileStatementSyntax repeated && repeated.Condition == comparison));

        private Fate FollowArgument(ArgumentSyntax argument, SemanticModel model, HashSet<ISymbol> entered)
        {
            if (model.GetOperation(argument) is not IArgumentOperation { Parameter: { } parameter })
            {
                return Fate.Settled;
            }

            if (parameter.ContainingSymbol is not IMethodSymbol method)
            {
                return Fate.Settled;
            }

            if (_cuts.Contains((method.ReducedFrom ?? method).OriginalDefinition))
            {
                return Fate.Indexes;
            }

            if (method.MethodKind == MethodKind.Constructor && _sized.Contains(method.ContainingType.OriginalDefinition) && parameter.Type.SpecialType == SpecialType.System_Int32)
            {
                return Fate.Sizes;
            }

            if (parameter.OriginalDefinition.DeclarationsIn(_state.Compilation) is not [var declared]
                || declared.GetSyntax().FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } member)
            {
                return Fate.Settled;
            }

            // What the method hands back is not followed from here to its other callers. A method that only reads the number leaves it to
            // the caller's next place.
            bool added = entered.Add(method.OriginalDefinition);
            Fate fate = FollowName(parameter.OriginalDefinition, member, member.SpanStart, _state.GetSemanticModel(member.SyntaxTree), entered);
            if (added)
            {
                entered.Remove(method.OriginalDefinition);
            }

            return fate;
        }

        private Fate FollowReturn(IMethodSymbol method, HashSet<ISymbol> entered)
        {
            if (!entered.Add(method.OriginalDefinition))
            {
                return Fate.Passes;
            }

            if (_state.Facts.AnalyzedCallersOf(method) is not { } sites)
            {
                return Fate.Settled;
            }

            // The worst of the callers: one that uses the number unchecked is enough.
            Fate worst = Fate.Passes;
            foreach (ExpressionSyntax call in sites.Select(site => site.Call.Syntax).OfType<ExpressionSyntax>())
            {
                Fate fate = Follow(call, _state.GetSemanticModel(call.SyntaxTree), entered);
                if (fate > worst)
                {
                    worst = fate;
                }
            }

            entered.Remove(method.OriginalDefinition);
            return worst;
        }

        // The places after `from` that read the name, in the order they are written: the first that matters decides.
        private Fate FollowName(ISymbol number, SyntaxNode start, int from, SemanticModel model, HashSet<ISymbol> entered)
        {
            if (!entered.Add(number) || start.FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } member)
            {
                return Fate.Settled;
            }

            Fate fate = Fate.Passes;
            foreach (IdentifierNameSyntax name in member.DescendantNodes().OfType<IdentifierNameSyntax>())
            {
                if (name.SpanStart < from || !SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, number))
                {
                    continue;
                }

                fate = IsTested(name, member, number, model) || IsWritten(name) ? Fate.Settled : Follow(name, model, entered);
                if (fate != Fate.Passes)
                {
                    break;
                }
            }

            entered.Remove(number);
            return fate;
        }

        // An array the reads are put into: what matters is what happens to an element of it. A test that runs over its elements and
        // throws, logs or prints checks them. Where the array goes anywhere but to a local of a caller or a method of the source,
        // nothing is said.
        private Fate FollowArray(ISymbol array, SyntaxNode start, int from, SemanticModel model, HashSet<ISymbol> entered)
        {
            if (!entered.Add(array) || start.FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } member)
            {
                return Fate.Settled;
            }

            Fate fate = Fate.Passes;
            foreach (IdentifierNameSyntax name in member.DescendantNodes().OfType<IdentifierNameSyntax>())
            {
                if (name.SpanStart < from || !SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, array) || IsOfTheArrayOnly(name, model))
                {
                    continue;
                }

                fate = IsTested(name, member, array, model) ? Fate.Settled : FollowUseOfArray(name, model, entered);
                if (fate != Fate.Passes)
                {
                    break;
                }
            }

            entered.Remove(array);
            return fate;
        }

        // How many elements there are and whether there is an array say nothing about their values: such a mention is neither a check
        // of them nor a use.
        private static bool IsOfTheArrayOnly(IdentifierNameSyntax name, SemanticModel model)
        {
            bool OfEveryArray(SyntaxNode member) => model.GetSymbolInfo(member).Symbol is IPropertySymbol { ContainingType.SpecialType: SpecialType.System_Array };

            return name.Parent switch
            {
                MemberAccessExpressionSyntax member when member.Expression == name => OfEveryArray(member),
                ConditionalAccessExpressionSyntax { WhenNotNull: MemberBindingExpressionSyntax member } conditional when conditional.Expression == name => OfEveryArray(member),
                BinaryExpressionSyntax comparison when comparison.IsKind(SyntaxKind.EqualsExpression) || comparison.IsKind(SyntaxKind.NotEqualsExpression) =>
                    comparison.Left.IsKind(SyntaxKind.NullLiteralExpression) || comparison.Right.IsKind(SyntaxKind.NullLiteralExpression),
                IsPatternExpressionSyntax test when test.Expression == name => IsOfTheArrayOnly(test.Pattern, OfEveryArray),
                _ => false,
            };
        }

        private static bool IsOfTheArrayOnly(PatternSyntax pattern, Func<SyntaxNode, bool> ofEveryArray) => pattern switch
        {
            ConstantPatternSyntax constant => constant.Expression.IsKind(SyntaxKind.NullLiteralExpression),
            UnaryPatternSyntax negated => IsOfTheArrayOnly(negated.Pattern, ofEveryArray),
            RecursivePatternSyntax { PositionalPatternClause: null, PropertyPatternClause: { } properties } =>
                properties.Subpatterns.All(part => part.NameColon is { } named && ofEveryArray(named.Name)),
            _ => false,
        };

        private Fate FollowUseOfArray(IdentifierNameSyntax name, SemanticModel model, HashSet<ISymbol> entered) => name.Parent switch
        {
            ElementAccessExpressionSyntax element when element.Expression == name =>
                element.Parent is AssignmentExpressionSyntax written && written.Left == element ? Fate.Passes : Follow(element, model, entered),
            MemberAccessExpressionSyntax member when member.Name == name =>
                member.Parent is ElementAccessExpressionSyntax element && element.Expression == member
                    ? (element.Parent is AssignmentExpressionSyntax written && written.Left == element ? Fate.Passes : Follow(element, model, entered))
                    : Fate.Passes,
            MemberAccessExpressionSyntax member when member.Parent is not InvocationExpressionSyntax => Fate.Passes,
            ForEachStatementSyntax loop when loop.Expression == name => Speaks(loop.Statement, model) ? Fate.Settled : Fate.Passes,
            ReturnStatementSyntax or ArrowExpressionClauseSyntax =>
                model.GetEnclosingSymbol(name.SpanStart) is IMethodSymbol method ? FollowReturnedArray(method, entered) : Fate.Settled,
            ArgumentSyntax { Parent: ArgumentListSyntax } argument => FollowArrayArgument(argument, model, entered),
            AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && assignment.Right == name =>
                FollowArrayTarget(assignment, model, entered),
            _ => Fate.Settled,
        };

        private Fate FollowArrayTarget(AssignmentExpressionSyntax assignment, SemanticModel model, HashSet<ISymbol> entered) =>
            model.GetSymbolInfo(assignment.Left).Symbol switch
            {
                ILocalSymbol { Type: IArrayTypeSymbol } local => FollowArray(local, assignment, assignment.Span.End, model, entered),
                IFieldSymbol { Type: IArrayTypeSymbol } field => FollowFieldArray(field, entered),
                _ => Fate.Settled,
            };

        private Fate FollowFieldArray(IFieldSymbol field, HashSet<ISymbol> entered)
        {
            if (!entered.Add(field.OriginalDefinition))
            {
                return Fate.Passes;
            }

            var settledMembers = new HashSet<MemberDeclarationSyntax>();
            Fate worst = Fate.Passes;
            foreach (IdentifierNameSyntax name in SymbolReads.ReferencesTo(_state.Compilation, field.OriginalDefinition)
                .OfType<IdentifierNameSyntax>()
                .OrderBy(static name => name.SyntaxTree.FilePath, StringComparer.Ordinal)
                .ThenBy(static name => name.SpanStart))
            {
                if (!_state.IsAnalyzed(name.SyntaxTree) || IsWritten(name) || IsWriteMember(name))
                {
                    continue;
                }

                SemanticModel model = _state.GetSemanticModel(name.SyntaxTree);
                if (IsOfTheArrayOnly(name, model) || name.FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } member || settledMembers.Contains(member))
                {
                    continue;
                }

                if (IsTested(name, member, field.OriginalDefinition, model))
                {
                    settledMembers.Add(member);
                    if (Fate.Settled > worst)
                    {
                        worst = Fate.Settled;
                    }

                    continue;
                }

                Fate fate = FollowUseOfArray(name, model, entered);
                if (fate > worst)
                {
                    worst = fate;
                }
            }

            entered.Remove(field.OriginalDefinition);
            return worst;
        }

        private static bool IsWriteMember(IdentifierNameSyntax name) =>
            name.Parent is MemberAccessExpressionSyntax access && access.Name == name
            && access.Parent is AssignmentExpressionSyntax assignment && assignment.Left == access;

        private Fate FollowReturnedArray(IMethodSymbol method, HashSet<ISymbol> entered)
        {
            if (!entered.Add(method.OriginalDefinition))
            {
                return Fate.Passes;
            }

            Fate worst = Fate.Settled;
            if (_state.Facts.AnalyzedCallersOf(method) is { } sites)
            {
                worst = Fate.Passes;
                foreach (ExpressionSyntax call in sites.Select(site => site.Call.Syntax).OfType<ExpressionSyntax>())
                {
                    SemanticModel model = _state.GetSemanticModel(call.SyntaxTree);
                    Fate fate = call.Parent switch
                    {
                        EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator } when model.GetDeclaredSymbol(declarator) is ILocalSymbol local =>
                            FollowArray(local, declarator, declarator.Span.End, model, entered),
                        ArgumentSyntax { Parent: ArgumentListSyntax } argument =>
                            FollowArrayArgument(argument, model, entered),
                        AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) && assignment.Right == call =>
                            FollowArrayTarget(assignment, model, entered),
                        _ => Fate.Settled,
                    };
                    if (fate > worst)
                    {
                        worst = fate;
                    }
                }
            }

            entered.Remove(method.OriginalDefinition);
            return worst;
        }

        private Fate FollowArrayArgument(ArgumentSyntax argument, SemanticModel model, HashSet<ISymbol> entered)
        {
            if (model.GetOperation(argument) is not IArgumentOperation { Parameter: { Type: IArrayTypeSymbol } parameter }
                || parameter.OriginalDefinition.DeclarationsIn(_state.Compilation) is not [var declared]
                || declared.GetSyntax().FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } member)
            {
                return Fate.Settled;
            }

            return FollowArray(parameter.OriginalDefinition, member, member.SpanStart, _state.GetSemanticModel(member.SyntaxTree), entered);
        }

        private static bool IsWritten(IdentifierNameSyntax name) =>
            (name.Parent is AssignmentExpressionSyntax assignment && assignment.Left == name)
            || name.Parent?.Kind() is SyntaxKind.PreIncrementExpression or SyntaxKind.PreDecrementExpression or SyntaxKind.PostIncrementExpression or SyntaxKind.PostDecrementExpression;

        // The name stands in the test of a branch one side of which throws, logs or prints.
        private static bool IsTested(IdentifierNameSyntax name, SyntaxNode member, ISymbol number, SemanticModel model) =>
            name.Ancestors().TakeWhile(ancestor => ancestor != member).Any(ancestor => ancestor switch
            {
                IfStatementSyntax branch => branch.Condition.Span.Contains(name.Span) && HasFailingSide(branch, number, model),
                ConditionalExpressionSyntax choice => choice.Condition.Span.Contains(name.Span) && (Speaks(choice.WhenTrue, model) || Speaks(choice.WhenFalse, model)),
                SwitchStatementSyntax choice => choice.Expression.Span.Contains(name.Span) && Speaks(choice, model),
                SwitchExpressionSyntax choice => choice.GoverningExpression.Span.Contains(name.Span) && Speaks(choice, model),
                _ => false,
            });

        // A side of the branch that throws, logs or prints: either of its own, or, where the number is used inside it, what follows it.
        private static bool HasFailingSide(IfStatementSyntax branch, ISymbol number, SemanticModel model)
        {
            if (Speaks(branch.Statement, model) || (branch.Else is { } other && Speaks(other, model)))
            {
                return true;
            }

            return branch.Else is null
                && branch.Parent is BlockSyntax block
                && branch.Statement.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(name => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, number))
                && block.Statements.Where(statement => statement.SpanStart >= branch.Span.End).Any(statement => Speaks(statement, model));
        }

        private static bool Speaks(SyntaxNode node, SemanticModel model) =>
            node.DescendantNodesAndSelf().Any(part => part is ThrowStatementSyntax or ThrowExpressionSyntax
                || (part is InvocationExpressionSyntax written
                    && model.GetOperation(written) is IInvocationOperation call
                    && (SiteColumnRules.IsLogging(model.Compilation, call) || SiteColumnRules.IsDiagnosticReport(model.Compilation, call))));
    }
}
