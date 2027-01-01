using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Deleting a null check of a value the compiler still sees as maybe null leaves a CS86xx behind. A finding that asks for
    /// that names the way out: drop the '?' where every write to the declaration is non-null and all of them are seen, and
    /// otherwise '!' with its override.
    /// </summary>
    internal static class NullableEnding
    {
        private const string Override = " where the compiler then warns, with '// UGG override: UGG4003' and a Why: that says why it can't be null";

        /// <summary>The finding's message: its proof, then what to do.</summary>
        public static string Message(ClassOneFinding finding, UggCompilationState? state)
        {
            if (finding.Removal == Removal.None)
            {
                return finding.Reason;
            }

            var steps = finding.Removal switch
            {
                Removal.Delete => new List<string> { "Delete this check" },
                Removal.MoveAndDelete => new List<string> { "Move that guard up to this point", "delete this check" },
                Removal.Unconditional => new List<string> { "Make the branch unconditional", "delete the code after it" },
                _ => throw new System.Diagnostics.UnreachableException(),
            };
            var check = state?.GetSemanticModel(finding.Syntax.SyntaxTree).GetOperation(finding.Syntax);
            if (state is not null && check is not null
                && WayFor(new[] { check }, state, onlyNotNullTests: finding.Removal == Removal.Unconditional, argumentsChecked: false, finding.Kept) is { } way)
            {
                steps.Add(way.Declared is null ? "write '" + way.Operand + "!'" + Override : "declare '" + way.Declared + "' without '?'");
            }

            var last = steps[steps.Count - 1];
            steps.RemoveAt(steps.Count - 1);
            return finding.Reason + " " + (steps.Count == 0 ? last : string.Join(", ", steps) + " and " + last) + ".";
        }

        /// <summary>A sentence that moves a guard's test elsewhere, with the way out where the test goes.</summary>
        public static string Moved(string sentence, GuardSite guard, UggCompilationState state, bool argumentsChecked)
        {
            var checks = guard.FireConditionParts.IsEmpty ? new[] { guard.Operation } : guard.FireConditionParts.ToArray();
            if (WayFor(checks, state, onlyNotNullTests: false, argumentsChecked) is not { } way)
            {
                return sentence + ".";
            }

            return sentence + (way.Declared is null ? ", and '" + way.Operand + "!' is written" + Override : ", and '" + way.Declared + "' is declared without '?'") + ".";
        }

        // The first tested value the compiler sees as maybe null, and the declaration whose '?' can go, or null when none can.
        // With `argumentsChecked` every caller has tested what it passes, so only the other writes count.
        private static (string Operand, string? Declared)? WayFor(IEnumerable<IOperation> checks, UggCompilationState state, bool onlyNotNullTests, bool argumentsChecked, KeptTest? kept = null)
        {
            foreach (var operand in checks.SelectMany(check => TestedForNull(check, onlyNotNullTests)))
            {
                var model = state.GetSemanticModel(operand.SyntaxTree);
                if (model.GetTypeInfo(operand).Nullability.FlowState != Microsoft.CodeAnalysis.NullableFlowState.MaybeNull
                    || (kept is not null && CompilerStillKnows(kept, operand, state)))
                {
                    continue;
                }

                var declared = SourceOfTheMark(model, model.GetSymbolInfo(operand).Symbol);
                return (operand.ToString(), declared is not null && CanDropTheMark(declared, state, argumentsChecked) ? declared.Name : null);
            }

            return null;
        }

        // The kept guard tests the value in a form the compiler follows, so it sees the value as non-null without the removed part.
        private static bool CompilerStillKnows(KeptTest kept, ExpressionSyntax value, UggCompilationState state)
        {
            var symbol = state.GetSemanticModel(value.SyntaxTree).GetSymbolInfo(value).Symbol;
            if (symbol is null)
            {
                return false;
            }

            bool Is(IOperation operation)
            {
                var syntax = Unconverted(operation).Syntax;
                return SyntaxFactory.AreEquivalent(syntax, value)
                    && SymbolEqualityComparer.Default.Equals(state.GetSemanticModel(syntax.SyntaxTree).GetSymbolInfo(syntax).Symbol, symbol);
            }

            // True when the compiler knows the value is not null once the condition has given `result`.
            bool TellsOnFreshStack(IOperation condition, bool result) => DeepStack.RunOnSufficientStack(() => Tells(condition, result));

            bool Tells(IOperation condition, bool result)
            {
                if (!DeepStack.HasSufficientExecutionStack())
                {
                    return TellsOnFreshStack(condition, result);
                }

                var operation = Unconverted(condition);
                if (kept.Removed.Contains(operation.Syntax))
                {
                    return false;
                }

                return operation switch
                {
                    IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not => Tells(not.Operand, !result),
                    IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } either => !result && (Tells(either.LeftOperand, result) || Tells(either.RightOperand, result)),
                    IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } both => result && (Tells(both.LeftOperand, result) || Tells(both.RightOperand, result)),
                    IBinaryOperation comparison => Compares(comparison, result, Is),
                    IIsPatternOperation pattern => Is(pattern.Value) && NotNullWhenPatternGives(pattern.Pattern) == result,
                    IIsTypeOperation type => Is(type.ValueOperand) && result != type.IsNegated,
                    IInvocationOperation call => call.Arguments.Any(argument => Is(argument.Value) && Promises(argument.Parameter, result)),
                    _ => false,
                };
            }

            var guard = kept.Guard;
            var tells = guard.Operation switch
            {
                IConditionalOperation conditional => Tells(conditional.Condition, guard.FiresWhenConditionFalse),
                ICoalesceOperation coalesce => Is(coalesce.Value),
                IInvocationOperation call => call.Arguments.Any(argument => Is(argument.Value) && Promises(argument.Parameter, result: null)),
                _ => false,
            };

            // A kept guard on a later line leaves the lines before it without the test.
            return tells && (kept.After is null || !NamedBetween(kept.After, guard.Node, symbol, state));
        }

        // `x != null`, and `x?.Member` compared with a constant that a null `x` cannot give.
        private static bool Compares(IBinaryOperation comparison, bool result, Func<IOperation, bool> isValue)
        {
            bool Sides(IOperation side, IOperation other) =>
                IsNull(other)
                    ? isValue(side) && comparison.OperatorKind is BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals
                        && result == (comparison.OperatorKind == BinaryOperatorKind.NotEquals)
                    : Unconverted(side) is IConditionalAccessOperation access && isValue(access.Operation) && other.ConstantValue.HasValue
                        && result == (comparison.OperatorKind != BinaryOperatorKind.NotEquals);

            return Sides(comparison.LeftOperand, comparison.RightOperand) || Sides(comparison.RightOperand, comparison.LeftOperand);
        }

        // The result of the pattern that says the value is not null, or null when neither does.
        private static bool? NotNullWhenPatternGives(IPatternOperation pattern) => pattern switch
        {
            IConstantPatternOperation constant => !IsNull(constant.Value),
            INegatedPatternOperation negated => !NotNullWhenPatternGives(negated.Pattern),
            IBinaryPatternOperation { OperatorKind: BinaryOperatorKind.Or } either => (NotNullWhenPatternGives(either.LeftPattern), NotNullWhenPatternGives(either.RightPattern)) switch
            {
                (false, _) or (_, false) => false,
                (true, true) => true,
                _ => null,
            },
            ITypePatternOperation or IRecursivePatternOperation or IRelationalPatternOperation => true,
            IDeclarationPatternOperation { MatchesNull: false } => true,
            _ => null,
        };

        /// <summary>
        /// <c>[NotNull]</c> says it however the call returns; <c>[NotNullWhen]</c> only for the result it names.
        /// </summary>
        // UGG override: UGG3103
        // Why: false is the answer for every other attribute: it promises nothing about null.
        private static bool Promises(IParameterSymbol? parameter, bool? result) =>
            parameter is not null && parameter.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() switch
            {
                "System.Diagnostics.CodeAnalysis.NotNullAttribute" => true,
                "System.Diagnostics.CodeAnalysis.NotNullWhenAttribute" => result is not null && attribute.ConstructorArguments.Any(argument => Equals(argument.Value, result.Value)),
                _ => false,
            });

        private static bool NamedBetween(SyntaxNode from, SyntaxNode to, ISymbol symbol, UggCompilationState state)
        {
            var model = state.GetSemanticModel(from.SyntaxTree);
            return from.SyntaxTree.GetRoot().DescendantNodes()
                .OfType<IdentifierNameSyntax>()
                .Any(name => name.SpanStart >= from.Span.End && name.SpanStart < to.SpanStart
                    && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, symbol));
        }

        private static IOperation Unconverted(IOperation operation)
        {
            while (operation is IConversionOperation conversion)
            {
                operation = conversion.Operand;
            }

            return operation;
        }

        // The expressions the check compares with null, matches against null, or hands to a parameter that says so.
        private static IEnumerable<ExpressionSyntax> TestedForNull(IOperation check, bool onlyNotNullTests)
        {
            foreach (var operation in check.DescendantsAndSelf())
            {
                if (onlyNotNullTests && SaysNull(operation))
                {
                    continue;
                }

                var tested = operation switch
                {
                    IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison when IsNull(comparison.RightOperand) => comparison.LeftOperand,
                    IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison when IsNull(comparison.LeftOperand) => comparison.RightOperand,
                    IIsPatternOperation pattern => pattern.Value,
                    ICoalesceOperation coalesce => coalesce.Value,
                    ICoalesceAssignmentOperation assignment => assignment.Target,
                    IConditionalAccessOperation access => access.Operation,
                    IArgumentOperation { Parameter: { } parameter } argument when SaysNullness(parameter) => argument.Value,
                    _ => null,
                };
                while (tested is IConversionOperation conversion)
                {
                    tested = conversion.Operand;
                }

                if (tested?.Syntax is ExpressionSyntax expression)
                {
                    yield return expression;
                }
            }
        }

        // `== null` or `is null`: true when the value is null, so nothing after it leans on the value.
        private static bool SaysNull(IOperation operation) => operation switch
        {
            IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } comparison => IsNull(comparison.LeftOperand) || IsNull(comparison.RightOperand),
            IIsPatternOperation { Pattern: IConstantPatternOperation constant } => IsNull(constant.Value),
            _ => false,
        };

        private static bool SaysNullness(IParameterSymbol parameter) =>
            parameter.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString()
                is "System.Diagnostics.CodeAnalysis.NotNullAttribute" or "System.Diagnostics.CodeAnalysis.NotNullWhenAttribute");

        private static bool IsNull(IOperation operation) => Unconverted(operation).ConstantValue is { HasValue: true, Value: null };

        // A `var` or pattern local takes its '?' from what it is made of.
        private static ISymbol? SourceOfTheMark(SemanticModel model, ISymbol? symbol)
        {
            var seen = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            while (symbol is ILocalSymbol local && seen.Add(local) && local.DeclaringSyntaxReferences is [var reference])
            {
                var source = reference.GetSyntax() switch
                {
                    VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Type.IsVar: true }, Initializer.Value: var value } => value,
                    SingleVariableDesignationSyntax designation => designation.FirstAncestorOrSelf<IsPatternExpressionSyntax>()?.Expression,
                    _ => null,
                };
                if (source is null || !model.SyntaxTree.Equals(source.SyntaxTree))
                {
                    break;
                }

                symbol = model.GetSymbolInfo(source).Symbol;
            }

            return symbol;
        }

        // True when the '?' stands in this project's source, nothing else fixes the signature, and every write is non-null.
        private static bool CanDropTheMark(ISymbol declared, UggCompilationState state, bool argumentsChecked)
        {
            // UGG override: UGG7001
            // Why: the 1 is the one place the question mark stands: each source parameter, local, field or method symbol asked about here has one declaration to edit.
            if (declared.DeclarationsIn(state.Compilation) is not [var reference])
            {
                return false;
            }

            var declaration = reference.GetSyntax();
            var tree = declaration.SyntaxTree;
            if (!state.Compilation.ContainsSyntaxTree(tree) || !state.IsAnalyzed(tree) || MarkOf(declaration) is not NullableTypeSyntax)
            {
                return false;
            }

            var member = declared is IParameterSymbol or ILocalSymbol ? declared.ContainingSymbol : declared;
            if (FixedElsewhere(member, state.Compilation))
            {
                return false;
            }

            return declared switch
            {
                IParameterSymbol parameter => ParameterTakesOnlyNonNull(parameter, declaration, state, argumentsChecked),
                ILocalSymbol local => declaration.FirstAncestorOrSelf<MemberDeclarationSyntax>() is { } owner
                    && declaration is VariableDeclaratorSyntax { Initializer: { } initializer }
                    && IsNotNull(initializer.Value, state)
                    && AssignmentsAreNotNull(owner, local, state),
                IFieldSymbol { DeclaredAccessibility: Accessibility.Private } field => declaration is VariableDeclaratorSyntax { Initializer: { } initializer }
                    && IsNotNull(initializer.Value, state)
                    && TypeAssignmentsAreNotNull(field, state),
                IMethodSymbol method => ReturnsOnlyNonNull(method, declaration, state),
                _ => false,
            };
        }

        private static TypeSyntax? MarkOf(SyntaxNode declaration) => declaration switch
        {
            ParameterSyntax parameter => parameter.Type,
            VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax variables } => variables.Type,
            MethodDeclarationSyntax method => method.ReturnType,
            LocalFunctionStatementSyntax function => function.ReturnType,
            _ => null,
        };

        // A signature a base class, an interface or another part gives.
        private static bool FixedElsewhere(ISymbol member, Compilation compilation)
        {
            if (member.IsOverride || (member is IMethodSymbol method && (method.ExplicitInterfaceImplementations.Length > 0 || method.PartialDefinitionPart is not null || method.PartialImplementationPart is not null)))
            {
                return true;
            }

            return member switch
            {
                IMethodSymbol implementation => InterfaceImplementations.Includes(compilation, implementation),
                IPropertySymbol property => new[] { property.GetMethod, property.SetMethod }
                    .Any(accessor => accessor is not null && InterfaceImplementations.Includes(compilation, accessor)),
                _ => false,
            };
        }

        private static bool ParameterTakesOnlyNonNull(IParameterSymbol parameter, SyntaxNode declaration, UggCompilationState state, bool argumentsChecked)
        {
            if (parameter.RefKind != RefKind.None
                || parameter.ContainingSymbol is not IMethodSymbol method
                || parameter is { HasExplicitDefaultValue: true, ExplicitDefaultValue: null }
                || state.Facts.AnalyzedCallersOf(method) is not { } sites)
            {
                return false;
            }

            var passed = sites.SelectMany(site => site.Arguments)
                .Where(argument => argument.Parameter is { } received && received.Ordinal == parameter.Ordinal && argument.ArgumentKind != ArgumentKind.DefaultValue);
            return (argumentsChecked || passed.All(argument => argument.Value.Syntax is ExpressionSyntax value && IsNotNull(value, state)))
                && declaration.Parent?.Parent is { } body
                && AssignmentsAreNotNull(body, parameter, state);
        }

        private static bool ReturnsOnlyNonNull(IMethodSymbol method, SyntaxNode declaration, UggCompilationState state)
        {
            if (method.IsAsync || method.DeclaredAccessibility is Accessibility.Public && state.Facts.AnalyzedCallersOf(method) is null)
            {
                return false;
            }

            var returned = declaration.DescendantNodes(node => node == declaration || node is not (LocalFunctionStatementSyntax or LambdaExpressionSyntax))
                .Select(node => node switch
                {
                    ReturnStatementSyntax { Expression: { } value } => value,
                    ArrowExpressionClauseSyntax arrow when arrow.Parent == declaration => arrow.Expression,
                    _ => null,
                })
                .OfType<ExpressionSyntax>()
                .ToList();
            return returned.Count > 0 && returned.All(value => IsNotNull(value, state));
        }

        private static bool TypeAssignmentsAreNotNull(IFieldSymbol field, UggCompilationState state) =>
            field.ContainingType.DeclarationsIn(state.Compilation).All(part => AssignmentsAreNotNull(part.GetSyntax(), field, state));

        // Every assignment to the symbol below the node gives a non-null value, and nothing writes it by reference.
        private static bool AssignmentsAreNotNull(SyntaxNode scope, ISymbol symbol, UggCompilationState state)
        {
            var model = state.GetSemanticModel(scope.SyntaxTree);
            bool Names(ExpressionSyntax expression) => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(expression).Symbol, symbol);
            return scope.DescendantNodes().All(node => node switch
            {
                AssignmentExpressionSyntax { Left: TupleExpressionSyntax tuple } => !tuple.Arguments.Any(argument => Names(argument.Expression)),
                AssignmentExpressionSyntax assignment when Names(assignment.Left) => IsNotNull(assignment.Right, state),
                ArgumentSyntax argument when !argument.RefOrOutKeyword.IsKind(SyntaxKind.None) && !argument.RefOrOutKeyword.IsKind(SyntaxKind.InKeyword) => !Names(argument.Expression),
                RefExpressionSyntax reference => !Names(reference.Expression),
                _ => true,
            });
        }

        private static bool IsNotNull(ExpressionSyntax value, UggCompilationState state) =>
            state.GetSemanticModel(value.SyntaxTree).GetTypeInfo(value).Nullability.FlowState == Microsoft.CodeAnalysis.NullableFlowState.NotNull;
    }
}
