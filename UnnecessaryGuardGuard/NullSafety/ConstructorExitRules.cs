using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.FlowAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.NullSafety
{
    /// <summary>UGG5003: a constructor's normal exit with a non-null member unset.</summary>
    internal sealed class ConstructorExitRules
    {
        private readonly UggCompilationState _state;

        public ConstructorExitRules(UggCompilationState state) => _state = state;

        public void Register(CompilationStartAnalysisContext context)
        {
            context.RegisterSyntaxNodeAction(AnalyzeConstructor, SyntaxKind.ConstructorDeclaration);
            context.RegisterSymbolAction(AnalyzeType, SymbolKind.NamedType);
        }

        private void AnalyzeConstructor(SyntaxNodeAnalysisContext context)
        {
            var declaration = (ConstructorDeclarationSyntax)context.Node;
            if (!_state.IsAnalyzed(declaration.SyntaxTree)
                || declaration.Modifiers.Any(SyntaxKind.StaticKeyword)
                || (declaration.Initializer is { } initializer && initializer.IsKind(SyntaxKind.ThisConstructorInitializer))
                || context.ContainingSymbol is not IMethodSymbol { ContainingType: { } type })
            {
                return;
            }

            var members = TrackedMembers.Of(type);
            if (members.Members.IsEmpty
                || context.SemanticModel.GetOperation(declaration, context.CancellationToken) is not IConstructorBodyOperation body)
            {
                return;
            }

            UnnecessaryGuardGuard.Facts.Engine.WellKnown.NoteFlowGraph(body);
            if (ControlFlowGraph.Create(body, context.CancellationToken) is not { } graph)
            {
                return;
            }

            var assigned = new ConstructorExitFlow(graph, members).AssignedAtExit();
            if (assigned is null)
            {
                return;
            }

            var unset = new List<string>();
            for (var i = 0; i < members.Members.Length; i++)
            {
                if (!assigned.Contains(i))
                {
                    unset.Add(members.Members[i].Name);
                }
            }

            Report(context.ReportDiagnostic, declaration.Identifier.GetLocation(), unset);
        }

        private void AnalyzeType(SymbolAnalysisContext context)
        {
            var type = (INamedTypeSymbol)context.Symbol;
            if (type.TypeKind != TypeKind.Class || type.DeclaringSyntaxReferences.IsEmpty)
            {
                return;
            }

            var declaration = type.DeclaringSyntaxReferences[0].GetSyntax(context.CancellationToken) as TypeDeclarationSyntax;
            if (declaration is null || !_state.IsAnalyzed(declaration.SyntaxTree) || !HasBodylessConstructor(type))
            {
                return;
            }

            var members = TrackedMembers.Of(type);
            var unset = new List<string>();
            foreach (var member in members.Members)
            {
                unset.Add(member.Name);
            }

            Report(context.ReportDiagnostic, declaration.Identifier.GetLocation(), unset);
        }

        /// <summary>True for an implicit parameterless constructor or a primary constructor: neither has a body that could assign a member.</summary>
        private static bool HasBodylessConstructor(INamedTypeSymbol type)
        {
            foreach (var constructor in type.InstanceConstructors)
            {
                if (constructor.IsImplicitlyDeclared)
                {
                    // A record's copy constructor takes the record itself and copies every member.
                    if (constructor.Parameters.IsEmpty)
                    {
                        return true;
                    }
                }
                else if (constructor.DeclaringSyntaxReferences.Length > 0
                    && constructor.DeclaringSyntaxReferences[0].GetSyntax() is TypeDeclarationSyntax)
                {
                    return true;
                }
            }

            return false;
        }

        private void Report(Action<Diagnostic> report, Location location, List<string> unset)
        {
            if (unset.Count == 0)
            {
                return;
            }

            var names = string.Join(", ", unset.ConvertAll(name => "'" + name + "'"));
            var message = $"The constructor can exit with {names} unset. Assign each on every path, give it an initializer, or mark it 'required'.";
            _state.Sink.Report(Diagnostic.Create(UggDescriptors.NonNullMemberUnset, location, message), report);
        }
    }
}
