using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>
    /// CA1062 (ValidateArgumentsOfPublicMethods, with its ParameterValidationAnalysis): a method of the configured API surface
    /// dereferences a reference-typed parameter that is not validated on every path to that use. A check is demanded when no
    /// earlier check or use of the parameter stands before it on every path, and without it a use after it is unvalidated.
    /// A later check that only repeats it does not count, so of two checks the first is demanded and the second is not.
    /// </summary>
    internal sealed class Ca1062 : OtherRule
    {
        private readonly Compilation _compilation;
        private readonly Func<SyntaxTree, SemanticModel> _modelOf;
        private readonly AnalyzerOptions _options;

        public Ca1062(Compilation compilation, AnalyzerOptions options, Func<SyntaxTree, SemanticModel> modelOf)
            : base("CA1062", "Design", "Microsoft.CodeAnalysis.NetAnalyzers", enabledByDefault: false)
        {
            _compilation = compilation;
            _modelOf = modelOf;
            _options = options;
        }

        public override Location? WouldReportAt(Place place)
        {
            if (!TryGetBody(place, out var method, out var graph) || !Covers(method, place.Code.SyntaxTree))
            {
                return null;
            }

            foreach (var parameter in method.Parameters)
            {
                if (!parameter.Type.IsReferenceType || IsExcludedThis(method, parameter, place.Code.SyntaxTree) || IsValidatedByAttribute(parameter))
                {
                    continue;
                }

                var flow = new ParameterFlow(this, graph, parameter, followCalls: true);
                if (flow.UseThatNeeds(place.Code) is { } use)
                {
                    return use.GetLocation();
                }
            }

            return null;
        }

        private static bool TryGetBody(Place place, out IMethodSymbol method, out ControlFlowGraph graph)
        {
            method = null!;
            graph = null!;
            var declaration = place.Code.AncestorsAndSelf().FirstOrDefault(node =>
                node is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax
                || (node is ArrowExpressionClauseSyntax && node.Parent is BasePropertyDeclarationSyntax));
            if (declaration is null)
            {
                return false;
            }

            var symbol = declaration is ArrowExpressionClauseSyntax { Parent: { } property }
                ? (place.Model.GetDeclaredSymbol(property) as IPropertySymbol)?.GetMethod
                : place.Model.GetDeclaredSymbol(declaration) as IMethodSymbol;
            var created = place.Model.GetOperation(declaration) switch
            {
                IMethodBodyOperation body => ControlFlowGraph.Create(body),
                IConstructorBodyOperation body => ControlFlowGraph.Create(body),
                IBlockOperation { Parent: null } body => ControlFlowGraph.Create(body),
                _ => null,
            };
            if (symbol is null || created is null)
            {
                return false;
            }

            method = symbol;
            graph = created;
            return true;
        }

        // The rule's conditions on the method: api_surface, excluded symbols and types, sealed overrides, generated code.
        private bool Covers(IMethodSymbol method, SyntaxTree tree)
        {
            var provider = _options.AnalyzerConfigOptionsProvider;
            var surfaces = (RuleOptions.Value(provider, tree, this, "api_surface") ?? "public")
                .Split(',')
                .Select(surface => surface.Trim().ToUpperInvariant())
                .ToImmutableHashSet(StringComparer.Ordinal);
            var visibility = VisibilityOf(method);
            if (!surfaces.Contains("ALL") && !surfaces.Contains(visibility) && !(surfaces.Contains("FRIEND") && string.Equals(visibility, "INTERNAL", StringComparison.Ordinal)))
            {
                return false;
            }

            var symbols = RuleOptions.Names(provider, tree, this, "excluded_symbol_names");
            var types = RuleOptions.Names(provider, tree, this, "excluded_type_names_with_derived_types");
            for (ISymbol? symbol = method; symbol is not null and not INamespaceSymbol { IsGlobalNamespace: true }; symbol = symbol.ContainingSymbol)
            {
                if (RuleOptions.Matches(symbols, symbol) || HasMatchingBase(types, symbol as INamedTypeSymbol))
                {
                    return false;
                }
            }

            return !IsSealedOwnOverride(method) && !IsGenerated(method, tree);
        }

        private static bool HasMatchingBase(ImmutableArray<string> entries, INamedTypeSymbol? type)
        {
            for (var current = type; current is not null; current = current.BaseType)
            {
                if (RuleOptions.Matches(entries, current))
                {
                    return true;
                }
            }

            return false;
        }

        private static string VisibilityOf(ISymbol symbol)
        {
            var visibility = "PUBLIC";
            for (var current = symbol; current is not null and not INamespaceSymbol; current = current.ContainingSymbol)
            {
                switch (current.DeclaredAccessibility)
                {
                    case Accessibility.Private:
                        return "PRIVATE";
                    case Accessibility.Internal or Accessibility.ProtectedAndInternal:
                        visibility = "INTERNAL";
                        break;
                    default:
                        break;
                }
            }

            return visibility;
        }

        private static bool IsSealedOwnOverride(IMethodSymbol method)
        {
            if (!method.IsOverride || !method.ContainingType.IsSealed)
            {
                return false;
            }

            for (var overridden = method.OverriddenMethod; overridden is not null; overridden = overridden.OverriddenMethod)
            {
                if (!SymbolEqualityComparer.Default.Equals(overridden.ContainingAssembly, method.ContainingAssembly))
                {
                    return false;
                }
            }

            return true;
        }

        // The rule does not analyze generated code; this is how the compiler tells it apart.
        private bool IsGenerated(IMethodSymbol method, SyntaxTree tree)
        {
            if (_options.AnalyzerConfigOptionsProvider.GetOptions(tree).TryGetValue("generated_code", out var configured) && bool.TryParse(configured, out var generated))
            {
                return generated;
            }

            var path = tree.FilePath;
            string[] suffixes = { ".designer.cs", ".generated.cs", ".g.cs", ".g.i.cs" };
            var header = tree.GetRoot().GetLeadingTrivia().ToFullString();
            if (suffixes.Any(suffix => path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                || Path.GetFileName(path).StartsWith("TemporaryGeneratedFile_", StringComparison.OrdinalIgnoreCase)
                || header.Contains("<auto-generated", StringComparison.Ordinal)
                || header.Contains("<autogenerated", StringComparison.Ordinal))
            {
                return true;
            }

            for (ISymbol? symbol = method; symbol is not null; symbol = symbol.ContainingType)
            {
                if (symbol.GetAttributes().Any(attribute => string.Equals(attribute.AttributeClass?.ToDisplayString(), "System.CodeDom.Compiler.GeneratedCodeAttribute", StringComparison.Ordinal)))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsExcludedThis(IMethodSymbol method, IParameterSymbol parameter, SyntaxTree tree) =>
            method.IsExtensionMethod
            && SymbolEqualityComparer.Default.Equals(method.Parameters.FirstOrDefault(), parameter)
            && string.Equals(RuleOptions.Value(_options.AnalyzerConfigOptionsProvider, tree, this, "exclude_extension_method_this_parameter"), "true", StringComparison.OrdinalIgnoreCase);

        // The rule takes [NotNull] by symbol and any attribute called ValidatedNotNullAttribute by its name.
        private static bool IsValidatedByAttribute(IParameterSymbol parameter) =>
            parameter.GetAttributes().Any(attribute =>
                string.Equals(attribute.AttributeClass?.ToDisplayString(), "System.Diagnostics.CodeAnalysis.NotNullAttribute", StringComparison.Ordinal)
                || string.Equals(attribute.AttributeClass?.Name, "ValidatedNotNullAttribute", StringComparison.OrdinalIgnoreCase));

        /// <summary>One parameter's validations and uses over one method's control flow graph.</summary>
        private sealed class ParameterFlow
        {
            private readonly Ca1062 _rule;
            private readonly ControlFlowGraph _graph;
            private readonly IParameterSymbol _parameter;
            private readonly bool _followCalls;
            private readonly Dictionary<CaptureId, IOperation> _captures = new();
            private readonly HashSet<ILocalSymbol> _copies = new(SymbolEqualityComparer.Default);
            private readonly Dictionary<ILocalSymbol, IFlowAnonymousFunctionOperation> _lambdas = new(SymbolEqualityComparer.Default);
            private readonly List<Step>[] _steps;
            private readonly (SyntaxNode Syntax, bool OnTrue)?[] _branches;

            public ParameterFlow(Ca1062 rule, ControlFlowGraph graph, IParameterSymbol parameter, bool followCalls)
            {
                _rule = rule;
                _graph = graph;
                _parameter = parameter;
                _followCalls = followCalls;
                _steps = new List<Step>[graph.Blocks.Length];
                _branches = new (SyntaxNode, bool)?[graph.Blocks.Length];
                foreach (var block in graph.Blocks)
                {
                    var steps = new List<Step>();
                    var roots = block.BranchValue is { } branch ? block.Operations.Add(branch) : block.Operations;
                    foreach (var root in roots)
                    {
                        Collect(root, steps);
                    }

                    _steps[block.Ordinal] = steps;
                    _branches[block.Ordinal] = block.BranchValue is { } value && block.ConditionKind != ControlFlowConditionKind.None ? BranchValidation(value) : null;
                }
            }

            /// <summary>The first use that <paramref name="check"/> protects: validated with it, unvalidated without it; or null.</summary>
            public SyntaxNode? UseThatNeeds(SyntaxNode check)
            {
                bool InCheck(SyntaxNode syntax) => check.Span.Contains(syntax.Span);
                if (!Validates(InCheck))
                {
                    return null;
                }

                var repeated = RepeatedChecks(InCheck);
                return FirstUseLost(syntax => !InCheck(syntax) && !repeated.Contains(syntax));
            }

            // True when the checked code validates the parameter and nothing before it already has.
            private bool Validates(Func<SyntaxNode, bool> inCheck)
            {
                var all = Solve(_ => true, usesValidate: true);
                var found = false;
                foreach (var block in _graph.Blocks)
                {
                    var validated = all[block.Ordinal];
                    foreach (var step in _steps[block.Ordinal])
                    {
                        if (!step.IsUse && inCheck(step.Syntax))
                        {
                            if (validated)
                            {
                                return false;
                            }

                            found = true;
                        }

                        validated = After(validated, step, _ => true, usesValidate: true);
                    }

                    if (_branches[block.Ordinal] is { } branch && inCheck(branch.Syntax))
                    {
                        if (validated)
                        {
                            return false;
                        }

                        found = true;
                    }
                }

                return found;
            }

            private SyntaxNode? FirstUseLost(Func<SyntaxNode, bool> remains)
            {
                var all = Solve(_ => true, usesValidate: true);
                var without = Solve(remains, usesValidate: true);
                SyntaxNode? first = null;
                foreach (var block in _graph.Blocks)
                {
                    var with = all[block.Ordinal];
                    var lost = without[block.Ordinal];
                    foreach (var step in _steps[block.Ordinal])
                    {
                        if (step.IsUse && with && !lost && (first is null || step.Syntax.SpanStart < first.SpanStart))
                        {
                            first = step.Syntax;
                        }

                        with = After(with, step, _ => true, usesValidate: true);
                        lost = After(lost, step, remains, usesValidate: true);
                    }
                }

                return first;
            }

            // The other checks that the checked code already covers: with it in place, they are reached validated.
            private HashSet<SyntaxNode> RepeatedChecks(Func<SyntaxNode, bool> inCheck)
            {
                var only = Solve(inCheck, usesValidate: false);
                var repeated = new HashSet<SyntaxNode>();
                foreach (var block in _graph.Blocks)
                {
                    var validated = only[block.Ordinal];
                    foreach (var step in _steps[block.Ordinal])
                    {
                        if (validated && !step.IsUse && !inCheck(step.Syntax) && !IsTestOfAnAccess(step.Syntax))
                        {
                            repeated.Add(step.Syntax);
                        }

                        validated = After(validated, step, inCheck, usesValidate: false);
                    }

                    if (validated && _branches[block.Ordinal] is { } branch && !inCheck(branch.Syntax) && !IsTestOfAnAccess(branch.Syntax))
                    {
                        repeated.Add(branch.Syntax);
                    }
                }

                return repeated;
            }

            // The null test of a `?.`, `??` or `??=` is part of that expression: it stays when the check goes, so it is no repeat of it.
            private static bool IsTestOfAnAccess(SyntaxNode syntax)
            {
                while (syntax.Parent is ParenthesizedExpressionSyntax parenthesized)
                {
                    syntax = parenthesized;
                }

                return syntax.Parent switch
                {
                    ConditionalAccessExpressionSyntax access => access.Expression == syntax,
                    BinaryExpressionSyntax coalesce => coalesce.IsKind(SyntaxKind.CoalesceExpression) && coalesce.Left == syntax,
                    AssignmentExpressionSyntax assignment => assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression) && assignment.Left == syntax,
                    _ => false,
                };
            }

            private static bool After(bool validated, Step step, Func<SyntaxNode, bool> enabled, bool usesValidate) =>
                validated || (step.IsUse ? usesValidate : enabled(step.Syntax));

            // Whether the parameter is validated on every path to each block's start.
            private bool[] Solve(Func<SyntaxNode, bool> enabled, bool usesValidate)
            {
                var entry = Enumerable.Repeat(true, _graph.Blocks.Length).ToArray();
                var changed = true;
                while (changed)
                {
                    changed = false;
                    foreach (var block in _graph.Blocks)
                    {
                        var state = block.Kind != BasicBlockKind.Entry
                            && (block.Predecessors.IsEmpty ? HandlerState(block, entry) : block.Predecessors.All(branch => Along(branch, entry, enabled, usesValidate)));
                        if (state != entry[block.Ordinal])
                        {
                            entry[block.Ordinal] = state;
                            changed = true;
                        }
                    }
                }

                return entry;
            }

            // A catch or finally handler is entered from anywhere in its try: it has what the try started with.
            private static bool HandlerState(BasicBlock block, bool[] entry)
            {
                for (var region = block.EnclosingRegion; region?.EnclosingRegion is { } outer; region = outer)
                {
                    if (outer.Kind is ControlFlowRegionKind.TryAndCatch or ControlFlowRegionKind.TryAndFinally
                        && region.Kind != ControlFlowRegionKind.Try)
                    {
                        return entry[outer.FirstBlockOrdinal];
                    }
                }

                return false;
            }

            private bool Along(ControlFlowBranch branch, bool[] entry, Func<SyntaxNode, bool> enabled, bool usesValidate)
            {
                var source = branch.Source;
                var state = entry[source.Ordinal];
                foreach (var step in _steps[source.Ordinal])
                {
                    state = After(state, step, enabled, usesValidate);
                }

                if (!state && _branches[source.Ordinal] is { } condition && enabled(condition.Syntax))
                {
                    var truth = (source.ConditionKind == ControlFlowConditionKind.WhenTrue) == (branch == source.ConditionalSuccessor);
                    state = truth == condition.OnTrue;
                }

                return state || ValidatesInFinally(branch, enabled);
            }

            // The graph leads a normal exit from a try past its finally, so what the finally validates is added on the way.
            private bool ValidatesInFinally(ControlFlowBranch branch, Func<SyntaxNode, bool> enabled) =>
                branch.FinallyRegions.Any(region => _graph.Blocks
                    .Where(block => block.Ordinal >= region.FirstBlockOrdinal && block.Ordinal <= region.LastBlockOrdinal)
                    .Any(block => _steps[block.Ordinal].Any(step => !step.IsUse && enabled(step.Syntax))
                        || (_branches[block.Ordinal] is { } condition && enabled(condition.Syntax))));

            private void Collect(IOperation operation, List<Step> steps)
            {
                foreach (var child in operation.ChildOperations)
                {
                    Collect(child, steps);
                }

                switch (operation)
                {
                    case IFlowCaptureOperation capture:
                        _captures[capture.Id] = capture.Value;
                        break;
                    case IIsNullOperation test when IsParameter(test.Operand):
                        steps.Add(new Step(test.Syntax, IsUse: false));
                        break;
                    case ISimpleAssignmentOperation { Target: IParameterReferenceOperation target } assignment when IsParameter(target):
                        steps.Add(new Step(assignment.Syntax, IsUse: false));
                        break;
                    case ISimpleAssignmentOperation { Target: ILocalReferenceOperation local, Value: IDelegateCreationOperation { Target: IFlowAnonymousFunctionOperation lambda } }:
                        _lambdas[local.Local] = lambda;
                        break;
                    case ISimpleAssignmentOperation { Target: ILocalReferenceOperation local } assignment when IsParameter(assignment.Value):
                        _copies.Add(local.Local);
                        break;
                    default:
                        CollectUses(operation, steps);
                        break;
                }
            }

            // A dereference of the parameter, or a call that takes it.
            private void CollectUses(IOperation operation, List<Step> steps)
            {
                switch (operation)
                {
                    case IInvocationOperation { Instance: ILocalReferenceOperation invoked } call when _lambdas.TryGetValue(invoked.Local, out var lambda):
                        Body(_graph.GetAnonymousFunctionControlFlowGraph(lambda), call, steps);
                        break;
                    case IInvocationOperation call:
                        Use(call.Instance, steps);
                        Call(call.TargetMethod, call.Arguments, call, steps);
                        break;
                    case IObjectCreationOperation { Constructor: { } constructor } creation:
                        Call(constructor, creation.Arguments, creation, steps);
                        break;
                    case IMemberReferenceOperation member:
                        Use(member.Instance, steps);
                        break;
                    case IArrayElementReferenceOperation element:
                        Use(element.ArrayReference, steps);
                        break;
                    default:
                        break;
                }
            }

            private void Use(IOperation? receiver, List<Step> steps)
            {
                if (receiver is not null && IsParameter(receiver))
                {
                    steps.Add(new Step(receiver.Syntax, IsUse: true));
                }
            }

            private void Call(IMethodSymbol target, ImmutableArray<IArgumentOperation> arguments, IOperation call, List<Step> steps)
            {
                if (target.MethodKind == MethodKind.LocalFunction)
                {
                    LocalFunction(target.OriginalDefinition, call, steps);
                    return;
                }

                // The rule's own test of a null-check method is its name.
                if (target is { IsStatic: true, ReturnType.SpecialType: SpecialType.System_Boolean, Parameters: [{ Type.IsValueType: false }] }
                    && target.Name.StartsWith("IsNull", StringComparison.Ordinal)
                    && arguments is [var only]
                    && IsParameter(only.Value))
                {
                    steps.Add(new Step(call.Syntax, IsUse: false));
                    return;
                }

                var validators = RuleOptions.Names(_rule._options.AnalyzerConfigOptionsProvider, call.Syntax.SyntaxTree, _rule, "null_check_validation_methods");
                foreach (var argument in arguments)
                {
                    if (!IsParameter(argument.Value) || argument.Parameter is not { } received)
                    {
                        continue;
                    }

                    if (RuleOptions.Matches(validators, target) || IsValidatedByAttribute(received))
                    {
                        steps.Add(new Step(call.Syntax, IsUse: false));
                    }
                    else if (_followCalls && DereferencesArgument(target, received))
                    {
                        steps.Add(new Step(argument.Value.Syntax, IsUse: true));
                    }
                }
            }

            // A private or internal method that uses its argument unvalidated, one call deep, as the rule follows it.
            private bool DereferencesArgument(IMethodSymbol target, IParameterSymbol received)
            {
                if (target.IsVirtual || target.IsOverride || target.IsAbstract
                    || string.Equals(VisibilityOf(target), "PUBLIC", StringComparison.Ordinal)
                    || target.OriginalDefinition.DeclaringSyntaxReferences is not [var reference])
                {
                    return false;
                }

                var declaration = reference.GetSyntax();
                if (!_rule._compilation.ContainsSyntaxTree(declaration.SyntaxTree))
                {
                    return false;
                }

                var model = _rule._modelOf(declaration.SyntaxTree);
                if (model.GetOperation(declaration) is not IMethodBodyOperation body)
                {
                    return false;
                }

                var parameter = target.OriginalDefinition.Parameters.FirstOrDefault(candidate => candidate.Ordinal == received.Ordinal);
                return parameter is not null && new ParameterFlow(_rule, ControlFlowGraph.Create(body), parameter, followCalls: false).HasUnvalidatedUse();
            }

            private void LocalFunction(IMethodSymbol function, IOperation call, List<Step> steps)
            {
                if (!_followCalls || !_graph.LocalFunctions.Contains(function))
                {
                    return;
                }

                Body(_graph.GetLocalFunctionControlFlowGraph(function), call, steps);
            }

            // A local function or lambda the method invokes uses the parameter where it is invoked.
            private void Body(ControlFlowGraph body, IOperation call, List<Step> steps)
            {
                if (new ParameterFlow(_rule, body, _parameter, followCalls: false).HasUnvalidatedUse())
                {
                    steps.Add(new Step(call.Syntax, IsUse: true));
                }
            }

            private bool HasUnvalidatedUse()
            {
                var all = Solve(_ => true, usesValidate: true);
                foreach (var block in _graph.Blocks)
                {
                    var validated = all[block.Ordinal];
                    foreach (var step in _steps[block.Ordinal])
                    {
                        if (step.IsUse && !validated)
                        {
                            return true;
                        }

                        validated = After(validated, step, _ => true, usesValidate: true);
                    }
                }

                return false;
            }

            // A comparison or pattern validates on the side of the branch where the value is known not to be null.
            private (SyntaxNode Syntax, bool OnTrue)? BranchValidation(IOperation value) => value switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } comparison
                    when (IsNull(comparison.RightOperand) && IsParameter(comparison.LeftOperand)) || (IsNull(comparison.LeftOperand) && IsParameter(comparison.RightOperand))
                    => (value.Syntax, comparison.OperatorKind == BinaryOperatorKind.NotEquals),
                IIsPatternOperation test when IsParameter(test.Value) && NotNullSideOf(test.Pattern) is { } onTrue => (value.Syntax, onTrue),
                IIsTypeOperation test when IsParameter(test.ValueOperand) => (value.Syntax, !test.IsNegated),
                _ => null,
            };

            // The side of a pattern test on which the value is not null, when the pattern decides it.
            private static bool? NotNullSideOf(IPatternOperation pattern) => pattern switch
            {
                IConstantPatternOperation constant => !IsNull(constant.Value),
                INegatedPatternOperation negated => !NotNullSideOf(negated.Pattern),
                ITypePatternOperation or IRecursivePatternOperation => true,
                IDeclarationPatternOperation { MatchesNull: false } => true,
                _ => null,
            };

            private static bool IsNull(IOperation operation)
            {
                while (operation is IConversionOperation conversion)
                {
                    operation = conversion.Operand;
                }

                return operation.ConstantValue is { HasValue: true, Value: null };
            }

            private bool IsParameter(IOperation operation)
            {
                while (true)
                {
                    switch (operation)
                    {
                        case IConversionOperation { OperatorMethod: null } conversion:
                            operation = conversion.Operand;
                            break;
                        case IFlowCaptureReferenceOperation captured when _captures.TryGetValue(captured.Id, out var source):
                            operation = source;
                            break;
                        case IParameterReferenceOperation reference:
                            return SymbolEqualityComparer.Default.Equals(reference.Parameter, _parameter);
                        case ILocalReferenceOperation local:
                            return _copies.Contains(local.Local);
                        default:
                            return false;
                    }
                }
            }

            private readonly record struct Step(SyntaxNode Syntax, bool IsUse);
        }
    }
}
