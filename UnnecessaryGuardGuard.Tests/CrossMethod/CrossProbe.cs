using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>
    /// Compiles a class <c>C</c> and answers what the cross-method facts say about its members, and what the fact engine
    /// knows at each <c>Probe(value)</c> call of a method, in source order.
    /// </summary>
    internal sealed class CrossProbe
    {
        private const string Prelude = "using System;\nusing System.Collections.Generic;\npublic class C\n{\n    static void Probe<T>(T value) { }\n";

        private readonly Dictionary<string, MethodFacts> _methodFacts = new(StringComparer.Ordinal);
        private readonly bool _isPackable;

        private CrossProbe(CSharpCompilation compilation, CompilationFacts facts, bool isPackable)
        {
            Compilation = compilation;
            Facts = facts;
            _isPackable = isPackable;
        }

        public CSharpCompilation Compilation { get; }

        public CompilationFacts Facts { get; }

        public INamedTypeSymbol Type => Compilation.GetTypeByMetadataName("C")!;

        /// <summary>Compiles the members of C (and any other types after the class, written in <paramref name="members"/>).</summary>
        public static CrossProbe Create(string members, bool isPackable = false, int? stepBudget = null, string after = "", string usings = "", bool ownReferences = false)
        {
            var options = new HarnessOptions { IsPackable = isPackable, OwnReferences = ownReferences };
            var compilation = AnalyzerHarness.Compile(options, usings + Prelude + members + "\n}\n" + after);
            Assert.Empty(AnalyzerHarness.CompilerErrors(compilation));
            var facts = stepBudget is { } limit ? new CompilationFacts(compilation, isPackable, limit) : new CompilationFacts(compilation, isPackable);
            return new CrossProbe(compilation, facts, isPackable);
        }

        public IMethodSymbol Method(string name) => Type.GetMembers(name).OfType<IMethodSymbol>().First();

        public IFieldSymbol Field(string name) => Type.GetMembers(name).OfType<IFieldSymbol>().First();

        public IPropertySymbol Property(string name) => Type.GetMembers(name).OfType<IPropertySymbol>().First();

        /// <summary>What the callers say about the first parameter of the method.</summary>
        public ValueFact Parameter(string method, int ordinal = 0) => Facts.FactOf(Method(method).Parameters[ordinal]);

        /// <summary>What is known about the argument of the probe call of a method, in the engine run with these facts.</summary>
        public ValueFact At(string method, int probe)
        {
            var (facts, call) = Locate(method, probe);
            var state = facts.FactsBefore(call);
            Assert.NotNull(state);
            return facts.Evaluate(state, call.Arguments[0].Value);
        }

        /// <summary>True when the probe call of the method is unreachable.</summary>
        public bool IsUnreachable(string method, int probe)
        {
            var (facts, call) = Locate(method, probe);
            return facts.FactsBefore(call)!.IsBottom;
        }

        /// <summary>The engine, the state before a probe call and the call (for the throw helper tests).</summary>
        public (MethodFacts Facts, FactState State, IInvocationOperation Call) Calls(string method, string callee, int index)
        {
            var facts = FactsFor(method);
            var root = RootOf(method);
            var call = root.DescendantsAndSelf().OfType<IInvocationOperation>()
                .Where(i => string.Equals(i.TargetMethod.Name, callee, StringComparison.Ordinal))
                .OrderBy(i => i.Syntax.SpanStart)
                .ElementAt(index);
            var state = facts.FactsBefore(call);
            Assert.NotNull(state);
            return (facts, state, call);
        }

        private IOperation RootOf(string method)
        {
            var symbol = Method(method);
            var syntax = symbol.DeclaringSyntaxReferences[0].GetSyntax();
            var model = Compilation.GetSemanticModel(syntax.SyntaxTree);
            var root = model.GetOperation(syntax);
            Assert.NotNull(root);
            return root;
        }

        private MethodFacts FactsFor(string method)
        {
            if (!_methodFacts.TryGetValue(method, out var facts))
            {
                facts = MethodFacts.Create(Method(method), RootOf(method), _isPackable, Facts)!;
                Assert.NotNull(facts);
                _methodFacts[method] = facts;
            }

            return facts;
        }

        private (MethodFacts Facts, IInvocationOperation Call) Locate(string method, int probe)
        {
            var root = RootOf(method);
            var facts = FactsFor(method);
            var calls = root.DescendantsAndSelf().OfType<IInvocationOperation>()
                .Where(i => string.Equals(i.TargetMethod.Name, "Probe", StringComparison.Ordinal))
                .OrderBy(i => i.Syntax.SpanStart)
                .ToList();
            return (facts, calls[probe]);
        }
    }
}
