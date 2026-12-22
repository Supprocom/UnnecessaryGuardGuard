using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Analysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        private Tracked<ThrowHelperSummary?> TrackThrowHelper(ISymbol symbol)
        {
            using Footprint.Recording recording = Footprint.Record(out Footprint reads);
            return new Tracked<ThrowHelperSummary?>(DetectThrowHelper(symbol), reads);
        }

        // Spec 15. A void method whose body is only tests that throw, written over its parameters.
        private ThrowHelperSummary? DetectThrowHelper(ISymbol symbol)
        {
            if (symbol is not IMethodSymbol { MethodKind: MethodKind.Ordinary, ReturnsVoid: true } method
                || method.IsAbstract || method.IsVirtual || method.IsOverride || method.IsExtern || method.IsAsync
                || method.Parameters.IsEmpty || method.Parameters.Any(p => p.RefKind != RefKind.None)
                || !HasOnlyThrowingTests(method))
            {
                return null;
            }

            var body = _bodies.BodyOf(method);
            if (body?.Root is not IMethodBodyOperation { BlockBody: { } block })
            {
                return null;
            }

            var conditions = ImmutableArray.CreateBuilder<IOperation>();
            ITypeSymbol? exceptionType = null;
            bool first = true;
            foreach (var statement in block.Operations)
            {
                if (statement is not IConditionalOperation { WhenFalse: null } test || ThrowOf(test.WhenTrue) is not { } thrown)
                {
                    return null;
                }

                if (IsRemovedCondition(body.Root.Syntax.SyntaxTree, test.Condition.Syntax.Span))
                {
                    continue;
                }

                if (!test.Condition.DescendantsAndSelf().Any(o => o is IParameterReferenceOperation))
                {
                    return null;
                }

                var thrownType = GuardWalker.ThrownType(thrown);
                exceptionType = first || SymbolEqualityComparer.Default.Equals(exceptionType, thrownType) ? thrownType : null;
                first = false;
                conditions.Add(test.Condition);
            }

            if (conditions.Count == 0)
            {
                return null;
            }

            return new ThrowHelperSummary(
                method,
                conditions.ToImmutable(),
                exceptionType,
                new Lazy<Tracked<(MethodFacts? Facts, ImmutableArray<ValueFact> ParameterDefaults)>>(
                    () => Detached(() => BuildThrowHelperFacts(method, body.Root)),
                    System.Threading.LazyThreadSafetyMode.PublicationOnly));
        }

        private Tracked<(MethodFacts? Facts, ImmutableArray<ValueFact> ParameterDefaults)> BuildThrowHelperFacts(IMethodSymbol method, IOperation root)
        {
            using var scope = AnalysisLimits.Enter(_limits);
            using Footprint.Recording recording = Footprint.Record(out Footprint reads);
            MethodFacts? helper = MethodFacts.Create(method, root, _isPackable, this, stepLimit: null, RemovedConditionsIn(root), Array.Empty<IOperation>());
            if (helper is null)
            {
                return new Tracked<(MethodFacts?, ImmutableArray<ValueFact>)>((null, ImmutableArray<ValueFact>.Empty), reads);
            }

            var defaults = new ValueFact[method.Parameters.Length];
            for (int i = 0; i < defaults.Length; i++)
            {
                defaults[i] = helper.Context.DefaultFor(TrackedValue.ForParameter(method.Parameters[i]));
            }

            return new Tracked<(MethodFacts?, ImmutableArray<ValueFact>)>((helper, ImmutableArray.Create(defaults)), reads);
        }

        // A cheap syntactic test first, so most methods never reach the operation tree.
        private static bool HasOnlyThrowingTests(IMethodSymbol method)
        {
            foreach (var declarationReference in method.DeclaringSyntaxReferences)
            {
                if (declarationReference.GetSyntax() is MethodDeclarationSyntax { Body: { } body })
                {
                    return body.Statements.Count > 0 && body.Statements.All(static statement =>
                        statement is IfStatementSyntax { Else: null, Statement: { } inner }
                        && (inner is ThrowStatementSyntax || inner is BlockSyntax { Statements: [ThrowStatementSyntax] }));
                }
            }

            return false;
        }

        // UGG override: UGG7001
        // Why: the source of the 1 is the meaning of "a block of one statement": a braced single-statement `if (...) { throw ...; }` holds one operation; no .NET symbol or setting defines this AST shape.
        private static IThrowOperation? ThrowOf(IOperation operation) =>
            operation switch
            {
                IThrowOperation thrown => thrown,
                IExpressionStatementOperation { Operation: IThrowOperation thrown } => thrown,
                IBlockOperation { Operations: [var only] } => ThrowOf(only),
                _ => null,
            };
    }
}
