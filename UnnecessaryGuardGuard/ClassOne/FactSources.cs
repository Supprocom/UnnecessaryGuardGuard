using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.ClassTwo;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Limits;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>Where a fact a message names comes from: the callers that pass the value, or the declaration of the constant.</summary>
    internal static class FactSources
    {
        /// <summary>
        /// " (from the caller at A.cs:3)" for a parameter of which the message says no more and no less than the callers give,
        /// otherwise nothing.
        /// </summary>
        public static string Callers(MethodFacts facts, IOperation operand, string brief)
        {
            if (Unconverted(operand) is not IParameterReferenceOperation { Parameter: { RefKind: RefKind.None } parameter }
                || !parameter.GetAttributes().IsEmpty
                || parameter.ContainingSymbol is not IMethodSymbol method
                || facts.Context.SymbolFacts.UnderlyingCompilationFacts?.AnalyzedCallersOf(method) is not { Count: > 0 } sites
                || string.Equals(brief, ProofText.Brief(parameter.Type, FactTypes.TopOf(parameter.Type)), StringComparison.Ordinal)
                || !string.Equals(brief, ProofText.Brief(parameter.Type, facts.Context.SymbolFacts.FactOf(parameter)), StringComparison.Ordinal)
                || IsWritten(operand.SemanticModel, parameter))
            {
                return string.Empty;
            }

            var places = sites.Select(site => PlacementArea.Where(site.Call.Syntax)).Distinct(StringComparer.Ordinal).ToList();
            var shown = places.Take(AnalysisLimits.Current.ValuesShown).ToList();
            var more = places.Count - shown.Count;
            var rest = more > 0 ? string.Format(CultureInfo.InvariantCulture, " and {0} more", more) : string.Empty;
            var noun = places.Count == 1 ? "caller" : "callers";
            return " (from the " + noun + " at " + string.Join(", ", shown) + rest + ")";
        }

        /// <summary>"Max is 10 (declared at A.cs:3)" for each integer constant of this code that the parts name.</summary>
        public static IEnumerable<string> Constants(IEnumerable<IOperation> operands)
        {
            foreach (var operand in operands)
            {
                var value = Unconverted(operand);
                ISymbol? constant = null;
                if (value is IFieldReferenceOperation fieldRef
                    && fieldRef.Field.IsConst
                    && fieldRef.Field.ContainingType?.TypeKind != TypeKind.Enum)
                {
                    constant = fieldRef.Field;
                }
                else if (value is ILocalReferenceOperation localRef && localRef.Local.IsConst)
                {
                    constant = localRef.Local;
                }
                if (value.SemanticModel is { } model
                    && constant?.DeclarationsIn(model.Compilation).FirstOrDefault() is { } declaration
                    && Literals.IntegerValue(value) is { } number)
                {
                    yield return value.Syntax + " is " + number.ToString(CultureInfo.InvariantCulture)
                        + " (declared at " + PlacementArea.Where(declaration.GetSyntax()) + ")";
                }
            }
        }

        private static IOperation Unconverted(IOperation operation)
        {
            while (operation is IConversionOperation { IsImplicit: true } conversion)
            {
                operation = conversion.Operand;
            }

            return operation;
        }

        // A parameter that the method writes may hold something no caller passed.
        private static bool IsWritten(SemanticModel? model, IParameterSymbol parameter) =>
            model is null
            || parameter.ContainingSymbol.DeclaringSyntaxReferences
                .SelectMany(reference => reference.GetSyntax().DescendantNodes().OfType<IdentifierNameSyntax>())
                .Where(name => name.SyntaxTree == model.SyntaxTree && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name).Symbol, parameter))
                .Any(CountAgainstOne.IsWrittenAt);
    }
}
