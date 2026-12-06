using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Overrides;

namespace UnnecessaryGuardGuard.Tests.OverrideComments
{
    /// <summary>
    /// Test-only analyzer. It wires the real override index, diagnostic sink and finishing area, and reports one chosen
    /// diagnostic on every <c>if</c> condition (or on every <c>#nullable</c> directive) through the sink.
    /// </summary>
    internal sealed class ProbeAnalyzer : DiagnosticAnalyzer
    {
        private readonly string[] _ids;
        private readonly bool _onDirectives;
        private readonly Func<IfStatementSyntax, string, ImmutableDictionary<string, string?>>? _properties;

        private ProbeAnalyzer(string[] ids, bool onDirectives, Func<IfStatementSyntax, string, ImmutableDictionary<string, string?>>? properties)
        {
            _ids = ids;
            _onDirectives = onDirectives;
            _properties = properties;
        }

        /// <summary>Boundary names the probe adds, for the summary line.</summary>
        public IReadOnlyList<string> Boundaries { get; private set; } = new List<string>();

        /// <summary>Makes the probe add these boundary names to the compilation state.</summary>
        public ProbeAnalyzer WithBoundaries(params string[] names)
        {
            Boundaries = names;
            return this;
        }

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => UggDescriptors.All;

        /// <summary>Reports each of <paramref name="ids"/> at the condition of every <c>if</c> statement.</summary>
        public static ProbeAnalyzer OnIfConditions(params string[] ids) => new(ids, false, null);

        /// <summary>
        /// Reports each key of <paramref name="requiredLinesById"/> at every <c>if</c> condition, with the properties a
        /// guard has: its required lines, member <c>C.M</c>, kind and condition hash.
        /// </summary>
        public static ProbeAnalyzer OnGuards(IReadOnlyDictionary<string, string> requiredLinesById) =>
            new(
                requiredLinesById.Keys.ToArray(),
                false,
                (statement, id) => ImmutableDictionary<string, string?>.Empty
                    .Add(DiagnosticProperties.RequiredLines, requiredLinesById[id])
                    .Add(DiagnosticProperties.BaselineMember, "C.M")
                    .Add(DiagnosticProperties.BaselineKind, string.Equals(id, DiagnosticIds.DropWithoutOverride, StringComparison.Ordinal) ? "drop" : "refuse")
                    .Add(DiagnosticProperties.BaselineConditionHash, StableHash.OfCondition(statement.Condition.ToString())));

        /// <summary>Reports <paramref name="id"/> at every <c>#nullable</c> directive.</summary>
        public static ProbeAnalyzer OnNullableDirectives(string id) => new(new[] { id }, true, null);

        public override void Initialize(AnalysisContext context)
        {
            context.EnableConcurrentExecution();
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.Analyze | GeneratedCodeAnalysisFlags.ReportDiagnostics);
            context.RegisterCompilationStartAction(Start);
        }

        private void Start(CompilationStartAnalysisContext context)
        {
            var build = BuildProperties.Read(context.Options.AnalyzerConfigOptionsProvider);
            var provider = context.Options.AnalyzerConfigOptionsProvider;
            var overrides = new OverrideIndex(context.Compilation.SyntaxTrees.Where(tree => BuildProperties.IsCompileItem(provider, tree)));
            var state = new UggCompilationState(context.Compilation, context.Options, build, overrides);
            foreach (var name in Boundaries)
            {
                state.Boundaries.TryAdd(name, 0);
            }

            if (_onDirectives)
            {
                context.RegisterSyntaxTreeAction(tree =>
                {
                    var directives = tree.Tree.GetRoot().DescendantNodes(descendIntoTrivia: true).OfType<NullableDirectiveTriviaSyntax>();
                    foreach (var directive in directives)
                    {
                        state.Sink.Report(Diagnostic.Create(Descriptor(_ids[0]), directive.GetLocation(), "probe"), tree.ReportDiagnostic);
                    }
                });
            }
            else
            {
                context.RegisterSyntaxNodeAction(
                    node =>
                    {
                        var statement = (IfStatementSyntax)node.Node;
                        foreach (var id in _ids)
                        {
                            var properties = _properties?.Invoke(statement, id) ?? ImmutableDictionary<string, string?>.Empty;
                            var diagnostic = Diagnostic.Create(Descriptor(id), statement.Condition.GetLocation(), properties, "probe");
                            state.Sink.Report(diagnostic, node.ReportDiagnostic);
                        }
                    },
                    SyntaxKind.IfStatement);
            }

            var finish = new FinishArea();
            context.RegisterCompilationEndAction(end => finish.CompilationEnd(end, state));
        }

        private static DiagnosticDescriptor Descriptor(string id) =>
            UggDescriptors.Find(id) ?? throw new InvalidOperationException("Unknown probe ID " + id);
    }
}
