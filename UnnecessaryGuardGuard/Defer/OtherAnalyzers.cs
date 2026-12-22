using System;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Defer
{
    /// <summary>
    /// The one question every finding that calls code unnecessary is asked before it is stored or reported: would a rule of
    /// another well-known analyzer demand this code here, were it gone? Such a rule counts only when it is shown in this file,
    /// its analyzer is loaded in this project, its own conditions hold, and nothing suppresses it at the place.
    /// </summary>
    internal sealed class OtherAnalyzers
    {
        private static readonly ImmutableHashSet<string> CallsCodeUnnecessary = ImmutableHashSet.Create(
            StringComparer.Ordinal,
            DiagnosticIds.NeverFires,
            DiagnosticIds.CoveredByLaterCheck,
            DiagnosticIds.CoveredInSomeCases,
            DiagnosticIds.AlwaysTrue,
            DiagnosticIds.PotentiallyNecessary,
            DiagnosticIds.LoopInvariant,
            DiagnosticIds.SameGuardOnEveryPath,
            DiagnosticIds.OutsideItsBoundary);

        private readonly Compilation _compilation;
        private readonly AnalyzerOptions _options;
        private readonly ImmutableHashSet<string> _loaded;
        private readonly Func<SyntaxTree, SemanticModel> _modelOf;
        private readonly ImmutableArray<OtherRule> _table;
        private readonly ConcurrentDictionary<(SyntaxTree Tree, TextSpan Span), bool> _answers = new();

        public OtherAnalyzers(Compilation compilation, AnalyzerOptions options, ImmutableHashSet<string> loaded, Func<SyntaxTree, SemanticModel> modelOf)
        {
            _compilation = compilation;
            _options = options;
            _loaded = loaded;
            _modelOf = modelOf;
            _table = ImmutableArray.Create<OtherRule>(
                // https://learn.microsoft.com/dotnet/fundamentals/code-analysis/quality-rules/ca1062
                new Ca1062(compilation, options, modelOf),
                // https://rules.sonarsource.com/csharp/RSPEC-3900
                new S3900(compilation, options, modelOf),
                // https://learn.microsoft.com/dotnet/fundamentals/code-analysis/style-rules/ide0010
                new MissingDefault("IDE0010", "Style", "Microsoft.CodeAnalysis.CSharp.CodeStyle", ReportDiagnostic.Hidden),
                // https://rules.sonarsource.com/csharp/RSPEC-131
                new MissingDefault("S131", "Critical Code Smell", "SonarAnalyzer.CSharp", ReportDiagnostic.Suppress),
                // https://rules.sonarsource.com/csharp/RSPEC-126
                new MissingElse());
        }

        /// <summary>True when another analyzer's rule would demand the code this finding calls unnecessary.</summary>
        public bool Demands(Diagnostic finding)
        {
            if (!CallsCodeUnnecessary.Contains(finding.Id) || finding.Location.SourceTree is not { } tree)
            {
                return false;
            }

            return _answers.GetOrAdd((tree, finding.Location.SourceSpan), key => AnyRuleDemands(key.Tree, key.Span));
        }

        private bool AnyRuleDemands(SyntaxTree tree, TextSpan span)
        {
            Place? place = null;
            foreach (var rule in _table)
            {
                if (!_loaded.Contains(rule.Assembly) || !RuleSeverity.IsShown(_compilation, _options.AnalyzerConfigOptionsProvider, tree, rule))
                {
                    continue;
                }

                if (place is null)
                {
                    var found = tree.GetRoot().FindNode(span, getInnermostNodeForTie: true);
                    place = new Place(_modelOf(tree), CheckedCode(found), found);
                }

                if (rule.WouldReportAt(place) is { } at && !Suppression.At(_compilation, at, rule.Id))
                {
                    return true;
                }
            }

            return false;
        }

        // A finding may stand on a check's throw or on its if statement: the code that checks is the condition.
        private static SyntaxNode CheckedCode(SyntaxNode node)
        {
            if (node is IfStatementSyntax statement)
            {
                return statement.Condition;
            }

            if (node is not (ThrowStatementSyntax or ThrowExpressionSyntax))
            {
                return node;
            }

            for (var current = node.Parent; current is not null and not MemberDeclarationSyntax; current = current.Parent)
            {
                switch (current)
                {
                    case IfStatementSyntax owner:
                        return owner.Condition;
                    case BinaryExpressionSyntax coalesce:
                        return coalesce;
                    case ConditionalExpressionSyntax conditional:
                        return conditional.Condition;
                    default:
                        break;
                }
            }

            return node;
        }
    }
}
