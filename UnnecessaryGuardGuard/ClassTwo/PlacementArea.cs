using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassTwo
{
    /// <summary>
    /// UGG2002 and UGG2003 (spec 4): a guard that stands on every path from one point belongs at that point, and a check
    /// of a value that only a boundary makes belongs in the boundary. Both are decided at the end of the compilation from
    /// the guards every operation block holds; they report in addition to UGG3101-UGG3106.
    /// </summary>
    internal sealed class PlacementArea : UggArea
    {
        private readonly ConcurrentBag<GuardBlock> _blocks = new();

        /// <inheritdoc />
        public override void Register(CompilationStartAnalysisContext context, UggCompilationState state) =>
            context.RegisterOperationBlockAction(blockContext => Collect(blockContext, state));

        /// <inheritdoc />
        public override void CompilationEnd(CompilationAnalysisContext context, UggCompilationState state)
        {
            var blocks = _blocks
                .OrderBy(b => b.Block.Syntax.SyntaxTree.FilePath, StringComparer.Ordinal)
                .ThenBy(b => b.Block.Syntax.SpanStart)
                .ToList();
            var reported = new HashSet<GuardSite>();
            void Report(GuardSite guard, DiagnosticDescriptor descriptor, string message)
            {
                state.Sink.Report(Diagnostic.Create(descriptor, guard.Location, message), context.ReportDiagnostic);
            }

            // Each block is decided by itself, in parallel; what it found is reported in the blocks' order.
            var sameInMethod = ProgramIndex.InParallel(blocks, block =>
            {
                var found = new List<(GuardSite Guard, string Message)>();
                SameGuardInMethod.Run(block, new HashSet<GuardSite>(), (guard, message) => found.Add((guard, message)));
                return found;
            });
            foreach (var (guard, message) in sameInMethod.SelectMany(found => found))
            {
                if (reported.Add(guard))
                {
                    Report(guard, UggDescriptors.SameGuardOnEveryPath, message);
                }
            }

            SameGuardAcrossCalls.Run(blocks, state, reported, (guard, message) => Report(guard, UggDescriptors.SameGuardOnEveryPath, message));
            if (!state.HasBoundaryAttribute)
            {
                return;
            }

            OutsideBoundary.Run(blocks, state, (guard, message, isUnprovenMaybe) =>
            {
                if (isUnprovenMaybe)
                {
                    var properties = System.Collections.Immutable.ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.UnprovenMaybe, "true");
                    state.Sink.Report(
                        Diagnostic.Create(UggDescriptors.For(DiagnosticIds.OutsideItsBoundary, DiagnosticSeverity.Info), guard.Location, properties, message),
                        context.ReportDiagnostic);
                }
                else
                {
                    Report(guard, UggDescriptors.OutsideItsBoundary, message);
                }
            });
        }

        /// <summary>Where a site is, as <c>File.cs:12</c>.</summary>
        public static string Where(Location location)
        {
            var span = location.GetLineSpan();
            var path = span.Path.Replace('\\', '/');
            return path.Substring(path.LastIndexOf('/') + 1) + ":" + (span.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <summary>Where a syntax node is, as <c>File.cs:12</c>.</summary>
        public static string Where(SyntaxNode node) => Where(node.GetLocation());

        private void Collect(OperationBlockAnalysisContext context, UggCompilationState state)
        {
            foreach (var block in context.OperationBlocks)
            {
                if (!state.IsAnalyzed(block.Syntax.SyntaxTree) || block.SemanticModel is not { } model)
                {
                    continue;
                }

                var (guards, _) = state.FindGuards(block, model, context.OwningSymbol);
                if (!guards.IsEmpty)
                {
                    _blocks.Add(new GuardBlock(block, context.OwningSymbol, guards));
                }
            }
        }
    }
}
