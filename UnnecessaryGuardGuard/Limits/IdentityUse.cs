using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// A named constant (or enum member) that is only an identity value: compared with <c>==</c> or <c>!=</c>, matched by a
    /// constant pattern or a case label, stored as a tag (a plain assignment, an initializer of a variable, an argument of an
    /// <c>Interlocked</c> or <c>Volatile</c> call), returned or selected by a ternary or a switch arm, or composed or tested with
    /// <c>|</c>, <c>&amp;</c> or <c>^</c>. It is never an arithmetic operand, an ordering comparison, an index, a size, a bound or a
    /// count, so it limits nothing. A bare literal written as an identity value is not covered: it has no name to look up.
    /// </summary>
    internal sealed class IdentityUse
    {
        private readonly Compilation _compilation;
        private readonly Func<SyntaxTree, SemanticModel> _modelOf;
        private readonly System.Collections.Concurrent.ConcurrentDictionary<IFieldSymbol, bool> _verdicts = new(SymbolEqualityComparer.Default);

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, IdentityUse> ForCompilation = new();

        /// <summary>The identity judgement of a compilation, one per compilation.</summary>
        public static IdentityUse For(Compilation compilation) =>
            ForCompilation.GetValue(compilation, key => new IdentityUse(key, tree => key.GetSemanticModel(tree)));

        public IdentityUse(Compilation compilation, Func<SyntaxTree, SemanticModel> modelOf)
        {
            _compilation = compilation;
            _modelOf = modelOf;
        }

        /// <summary>True when the operation names a constant whose every use in the compilation is an identity use.</summary>
        public bool IsIdentityOnlyConstant(IOperation? origin)
        {
            if (ValidityTests.StripConversions(origin) is not IFieldReferenceOperation { Field: { IsConst: true } field })
            {
                return false;
            }

            var definition = field.OriginalDefinition;
            return _verdicts.GetOrAdd(definition, ComputeVerdict);
        }

        /// <summary>
        /// True when every use of the field or local in the compilation is a comparison with a constant (== or !=, a constant pattern, a
        /// case label) or an assignment of a constant: a tag that is never counted, ordered or computed with, so it is not a quantity.
        /// </summary>
        public bool IsOnlyComparedWithConstants(ISymbol symbol)
        {
            var definition = symbol.OriginalDefinition;
            foreach (var reference in symbol.DeclaringSyntaxReferences)
            {
                // A pattern variable, an out variable, a foreach variable or a parameter gets its value from somewhere else: not proven.
                if (reference.GetSyntax() is not VariableDeclaratorSyntax)
                {
                    return false;
                }

                // A declaration that sets the value from something that is not a constant makes it a computed value.
                if (reference.GetSyntax() is VariableDeclaratorSyntax { Initializer: { } initializer }
                    && !_modelOf(reference.SyntaxTree).GetConstantValue(initializer.Value).HasValue)
                {
                    return false;
                }
            }

            var uses = 0;
            foreach (var tree in symbol is ILocalSymbol ? symbol.Locations.Select(location => location.SourceTree).OfType<SyntaxTree>() : _compilation.SyntaxTrees)
            {
                SemanticModel? model = null;
                foreach (var name in tree.GetRoot().DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (!string.Equals(name.Identifier.ValueText, symbol.Name, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    model ??= _modelOf(tree);
                    if (!SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, definition))
                    {
                        continue;
                    }

                    uses++;
                    if (!IsConstantComparisonOrAssignment(name, model))
                    {
                        return false;
                    }
                }
            }

            return uses > 0;
        }

        private static bool IsConstantComparisonOrAssignment(IdentifierNameSyntax name, SemanticModel model)
        {
            SyntaxNode node = name;
            if (node.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, node))
            {
                node = access;
            }

            while (node.Parent is ParenthesizedExpressionSyntax or CastExpressionSyntax)
            {
                node = node.Parent;
            }

            return node.Parent switch
            {
                BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression) =>
                    model.GetConstantValue(ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left).HasValue,
                ConstantPatternSyntax or CaseSwitchLabelSyntax => true,
                AssignmentExpressionSyntax assignment when assignment.IsKind(SyntaxKind.SimpleAssignmentExpression) =>
                    ReferenceEquals(assignment.Left, node) && model.GetConstantValue(assignment.Right).HasValue,
                _ => false,
            };
        }

        private bool ComputeVerdict(IFieldSymbol field)
        {
            // A constant of this assembly, or a member of an enum (even a .NET or Roslyn one): its uses are the uses in this compilation.
            if (!SymbolEqualityComparer.Default.Equals(field.ContainingAssembly, _compilation.Assembly) && field.ContainingType?.TypeKind != TypeKind.Enum)
            {
                return false;
            }

            var uses = 0;
            foreach (var tree in _compilation.SyntaxTrees)
            {
                SemanticModel? model = null;
                foreach (var name in tree.GetRoot().DescendantNodes().OfType<IdentifierNameSyntax>())
                {
                    if (!string.Equals(name.Identifier.ValueText, field.Name, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    model ??= _modelOf(tree);
                    if (!SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol?.OriginalDefinition, field))
                    {
                        continue;
                    }

                    uses++;
                    if (!IsIdentityUse(name, model))
                    {
                        return false;
                    }
                }
            }

            return uses > 0;
        }

        // A pattern's governing expression: the tested value of an is-pattern, the switch value, or the property a subpattern reads.
        private static bool IsQuantityPattern(PatternSyntax pattern, SemanticModel model)
        {
            SyntaxNode? current = pattern;
            while (current?.Parent is BinaryPatternSyntax or ParenthesizedPatternSyntax or UnaryPatternSyntax)
            {
                current = current.Parent;
            }

            return current?.Parent switch
            {
                IsPatternExpressionSyntax isPattern => IsQuantity(isPattern.Expression, model),
                CasePatternSwitchLabelSyntax { Parent.Parent: SwitchStatementSyntax statement } => IsQuantity(statement.Expression, model),
                SwitchExpressionArmSyntax { Parent: SwitchExpressionSyntax switchExpression } => IsQuantity(switchExpression.GoverningExpression, model),
                SubpatternSyntax { NameColon.Name: { } member } => model.GetSymbolInfo(member).Symbol is IPropertySymbol property
                    && PropertyFact(property, property.ContainingType, model.Compilation) is not null,
                _ => false,
            };
        }

        private static bool IsQuantity(ExpressionSyntax expression, SemanticModel model) => QuantityFact(expression, model) is not null;

        /// <summary>
        /// The fact that makes the expression a quantity (a size, a count, a counter or arithmetic), so that a constant it is compared
        /// with is a size or a limit and not an identity value: array-length, span-length, string-length, collection-count,
        /// linq-count, arithmetic, for-counter, mutated-local or sizeof. A local or field that is only called count or size is none.
        /// </summary>
        internal static string? QuantityFact(ExpressionSyntax expression, SemanticModel model)
        {
            var operation = ValidityTests.StripConversions(model.GetOperation(expression));
            switch (operation)
            {
                case IPropertyReferenceOperation property:
                    return PropertyFact(property.Property, property.Instance?.Type, model.Compilation);
                case IInvocationOperation { TargetMethod: { Name: "Count" or "LongCount", ContainingType: { } owner } }
                    when LimitNames.QualifiedName(owner) is "System.Linq.Enumerable" or "System.Linq.Queryable":
                    return "linq-count";
                case IBinaryOperation binary when IsArithmetic(binary.OperatorKind):
                    return "arithmetic";
                case IIncrementOrDecrementOperation:
                    return "mutated-local";
                case ISizeOfOperation:
                    return "sizeof";
                case ILocalReferenceOperation local:
                    return LocalFact(local.Local, model);
                default:
                    return null;
            }
        }

        private static bool IsArithmetic(BinaryOperatorKind kind) =>
            kind is BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide
                or BinaryOperatorKind.Remainder or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift;

        internal static string? PropertyFact(IPropertySymbol property, ITypeSymbol? instanceType, Compilation compilation)
        {
            var owner = property.ContainingType;
            if (property.Name is "Length" or "LongLength")
            {
                if (owner.SpecialType == SpecialType.System_Array)
                {
                    return "array-length";
                }

                if (owner.SpecialType == SpecialType.System_String)
                {
                    return "string-length";
                }

                return string.Equals(property.Name, "Length", StringComparison.Ordinal)
                    && IsMetadataType(owner, compilation, "System.Span`1", "System.ReadOnlySpan`1", "System.Memory`1", "System.ReadOnlyMemory`1")
                        ? "span-length"
                        : null;
            }

            return string.Equals(property.Name, "Count", StringComparison.Ordinal) && ImplementsCollectionCount(property, instanceType ?? owner, compilation) ? "collection-count" : null;
        }

        // The property is the Count of ICollection, ICollection<T> or IReadOnlyCollection<T>, or implements it on the instance's type.
        /// <summary>True when the type is, by symbol identity, one of the named metadata types of the compilation (a generic one by its definition).</summary>
        internal static bool IsMetadataType(ITypeSymbol type, Compilation compilation, params string[] metadataNames) =>
            metadataNames.Any(name => compilation.GetTypeByMetadataName(name) is { } known && SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, known));

        private static bool ImplementsCollectionCount(IPropertySymbol property, ITypeSymbol type, Compilation compilation)
        {
            var candidates = type.TypeKind == TypeKind.Interface ? type.AllInterfaces.Add((INamedTypeSymbol)type) : type.AllInterfaces;
            foreach (var contract in candidates)
            {
                if (!IsMetadataType(contract, compilation, "System.Collections.ICollection", "System.Collections.Generic.ICollection`1", "System.Collections.Generic.IReadOnlyCollection`1"))
                {
                    continue;
                }

                foreach (var member in contract.GetMembers("Count").OfType<IPropertySymbol>())
                {
                    var implementation = type.TypeKind == TypeKind.Interface ? member : type.FindImplementationForInterfaceMember(member);
                    if (SymbolEqualityComparer.Default.Equals(implementation?.OriginalDefinition, property.OriginalDefinition))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // A local that is the counter of a for loop, a local changed by ++, --, += or -= in its method, or a local whose every assignment is arithmetic.
        private static string? LocalFact(ILocalSymbol local, SemanticModel model)
        {
            if (local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not VariableDeclaratorSyntax declaration
                || declaration.FirstAncestorOrSelf<MemberDeclarationSyntax>() is not { } member)
            {
                return null;
            }

            if (declaration.Parent?.Parent is ForStatementSyntax loop
                && loop.Incrementors.Any(incrementor => incrementor.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(name => IsLocal(name, local, model))))
            {
                return "for-counter";
            }

            var assigned = new List<ExpressionSyntax>();
            if (declaration.Initializer is { } initializer)
            {
                assigned.Add(initializer.Value);
            }

            var otherwiseWritten = false;
            foreach (var node in member.DescendantNodes())
            {
                switch (node)
                {
                    case PostfixUnaryExpressionSyntax { Operand: IdentifierNameSyntax postfixTarget } step
                        when (step.IsKind(SyntaxKind.PostIncrementExpression) || step.IsKind(SyntaxKind.PostDecrementExpression)) && IsLocal(postfixTarget, local, model):
                        return "mutated-local";
                    case PrefixUnaryExpressionSyntax { Operand: IdentifierNameSyntax prefixTarget } step
                        when (step.IsKind(SyntaxKind.PreIncrementExpression) || step.IsKind(SyntaxKind.PreDecrementExpression)) && IsLocal(prefixTarget, local, model):
                        return "mutated-local";
                    case AssignmentExpressionSyntax { Left: IdentifierNameSyntax target } assignment when IsLocal(target, local, model):
                        if (assignment.IsKind(SyntaxKind.AddAssignmentExpression) || assignment.IsKind(SyntaxKind.SubtractAssignmentExpression))
                        {
                            return "mutated-local";
                        }

                        if (assignment.IsKind(SyntaxKind.SimpleAssignmentExpression))
                        {
                            assigned.Add(assignment.Right);
                        }
                        else
                        {
                            otherwiseWritten = true;
                        }

                        break;
                    case ArgumentSyntax { Expression: IdentifierNameSyntax passed, RefKindKeyword.RawKind: not 0 } when IsLocal(passed, local, model):
                        otherwiseWritten = true;
                        break;
                    default:
                        break;
                }
            }

            return !otherwiseWritten && assigned.Count > 0
                && assigned.All(value => ValidityTests.StripConversions(model.GetOperation(value)) is IBinaryOperation binary && IsArithmetic(binary.OperatorKind))
                ? "arithmetic"
                : null;
        }

        private static bool IsLocal(IdentifierNameSyntax name, ILocalSymbol local, SemanticModel model) =>
            string.Equals(name.Identifier.ValueText, local.Name, StringComparison.Ordinal)
            && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, local);

        // The whole chain of | and ^ (through parentheses) has only constants as operands: Neg | Zero | Pos, and not K | (x << 32) | y.
        private static bool IsConstantsOnlyJoin(BinaryExpressionSyntax binary, SemanticModel model)
        {
            SyntaxNode top = binary;
            while (top.Parent is ParenthesizedExpressionSyntax || (top.Parent is BinaryExpressionSyntax parent && (parent.IsKind(SyntaxKind.BitwiseOrExpression) || parent.IsKind(SyntaxKind.ExclusiveOrExpression))))
            {
                top = top.Parent;
            }

            return AllConstant((ExpressionSyntax)top, model);
        }

        private static bool AllConstant(ExpressionSyntax expression, SemanticModel model) =>
            expression switch
            {
                ParenthesizedExpressionSyntax parenthesized => AllConstant(parenthesized.Expression, model),
                BinaryExpressionSyntax joined when joined.IsKind(SyntaxKind.BitwiseOrExpression) || joined.IsKind(SyntaxKind.ExclusiveOrExpression) =>
                    AllConstant(joined.Left, model) && AllConstant(joined.Right, model),
                _ => model.GetConstantValue(expression).HasValue,
            };

        // (flags & mask) != 0, (flags & mask) == mask: the mask is tested, not used as a quantity.
        private static bool IsMaskTest(BinaryExpressionSyntax mask)
        {
            SyntaxNode node = mask;
            while (node.Parent is ParenthesizedExpressionSyntax)
            {
                node = node.Parent;
            }

            return node.Parent is BinaryExpressionSyntax test && (test.IsKind(SyntaxKind.EqualsExpression) || test.IsKind(SyntaxKind.NotEqualsExpression))
                || node.Parent is IsPatternExpressionSyntax;
        }

        private static bool IsIdentityUse(IdentifierNameSyntax name, SemanticModel model)
        {
            SyntaxNode node = name;
            if (node.Parent is MemberAccessExpressionSyntax access && ReferenceEquals(access.Name, node))
            {
                node = access;
            }
            else if (node.Parent is QualifiedNameSyntax)
            {
                return false;
            }

            while (node.Parent is ParenthesizedExpressionSyntax or CastExpressionSyntax)
            {
                node = node.Parent;
            }

            switch (node.Parent)
            {
                case BinaryExpressionSyntax binary:
                    // Flag constants joined with | or ^ (every operand a constant), or tested with & against a result, are tags: the constants in them are only operands.
                    return binary.IsKind(SyntaxKind.BitwiseOrExpression) || binary.IsKind(SyntaxKind.ExclusiveOrExpression)
                        ? IsConstantsOnlyJoin(binary, model)
                        : binary.IsKind(SyntaxKind.BitwiseAndExpression)
                            ? IsMaskTest(binary)
                            : (binary.IsKind(SyntaxKind.EqualsExpression) || binary.IsKind(SyntaxKind.NotEqualsExpression))
                                && !IsQuantity(ReferenceEquals(binary.Left, node) ? binary.Right : binary.Left, model);
                case ReturnStatementSyntax:
                case ArrowExpressionClauseSyntax:
                    // A tag returned is a tag passed on.
                    return true;
                case ConditionalExpressionSyntax conditional:
                    // A tag selected by a ternary; the tested condition is another matter.
                    return !ReferenceEquals(conditional.Condition, node);
                case SwitchExpressionArmSyntax arm:
                    return ReferenceEquals(arm.Expression, node);
                case ConstantPatternSyntax pattern:
                    return !IsQuantityPattern(pattern, model);
                case CaseSwitchLabelSyntax label:
                    return !(label.Parent?.Parent is SwitchStatementSyntax statement && IsQuantity(statement.Expression, model));
                case AssignmentExpressionSyntax assignment:
                    return assignment.IsKind(SyntaxKind.SimpleAssignmentExpression)
                        && ReferenceEquals(assignment.Right, node)
                        && assignment.Left is not ElementAccessExpressionSyntax;
                case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax declarator }:
                    return model.GetDeclaredSymbol(declarator) is IFieldSymbol { IsConst: false } or ILocalSymbol { IsConst: false };
                case ArgumentSyntax { Parent: ArgumentListSyntax { Parent: InvocationExpressionSyntax invocation } }:
                    return model.GetSymbolInfo(invocation).Symbol is IMethodSymbol { ContainingType: { } owner }
                        && LimitNames.QualifiedName(owner) is "System.Threading.Interlocked" or "System.Threading.Volatile";
                default:
                    return false;
            }
        }
    }
}
