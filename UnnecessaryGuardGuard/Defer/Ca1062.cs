using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>CA1062, ValidateArgumentsOfPublicMethods, with its documented settings.</summary>
    internal sealed class Ca1062 : ArgumentCheckRule
    {
        public Ca1062(Compilation compilation, AnalyzerOptions options, Func<SyntaxTree, SemanticModel> modelOf)
            : base("CA1062", "Design", "Microsoft.CodeAnalysis.NetAnalyzers", ReportDiagnostic.Suppress, compilation, options, modelOf)
        {
        }

        protected override ImmutableArray<string> ValidationMethods(SyntaxTree tree) =>
            RuleOptions.Names(Provider, tree, this, "null_check_validation_methods");

        protected override bool IsExcluded(IMethodSymbol method, IParameterSymbol parameter, SyntaxTree tree) =>
            method.IsExtensionMethod
            && SymbolEqualityComparer.Default.Equals(method.Parameters.FirstOrDefault(), parameter)
            && string.Equals(RuleOptions.Value(Provider, tree, this, "exclude_extension_method_this_parameter"), "true", StringComparison.OrdinalIgnoreCase);

        // The rule's conditions on the method: api_surface, excluded symbols and types, sealed overrides, generated code.
        protected override bool Covers(IMethodSymbol method, SyntaxTree tree)
        {
            var provider = Provider;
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

            return !IsSealedOwnOverride(method);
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
    }
}
