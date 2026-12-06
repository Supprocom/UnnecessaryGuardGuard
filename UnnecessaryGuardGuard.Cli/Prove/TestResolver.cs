using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Resolves <c>Proof:</c> names to test methods (spec 10.4).</summary>
    internal static class TestResolver
    {
        private static readonly HashSet<string> TestAttributes = new(StringComparer.Ordinal)
        {
            "FactAttribute", "TheoryAttribute", "TestAttribute", "TestCaseAttribute", "TestCaseSourceAttribute", "TestMethodAttribute", "DataTestMethodAttribute",
        };

        /// <summary>Every test method of the compilation.</summary>
        public static ImmutableArray<ResolvedTest> FindTests(string projectName, Compilation compilation)
        {
            var tests = ImmutableArray.CreateBuilder<ResolvedTest>();
            foreach (var tree in compilation.SyntaxTrees)
            {
                var model = compilation.GetSemanticModel(tree);
                foreach (var declaration in tree.GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>())
                {
                    if (model.GetDeclaredSymbol(declaration) is { ContainingType: { } type } method && IsTest(method))
                    {
                        tests.Add(new ResolvedTest(projectName, ClassName(type), method.Name, declaration));
                    }
                }
            }

            return tests.ToImmutable();
        }

        /// <summary>
        /// A name matches a test whose <c>Class.Method</c> or <c>Ns.Class.Method</c> ends with it on a dot boundary. One match
        /// resolves; none or several do not.
        /// </summary>
        public static TestResolution Resolve(string name, IReadOnlyCollection<ResolvedTest> tests)
        {
            var matches = tests.Where(test => Matches(test, name)).ToList();
            return new TestResolution(name, matches.Count == 1 ? matches[0] : null);
        }

        private static bool Matches(ResolvedTest test, string name)
        {
            var full = test.ClassName.Replace('+', '.') + "." + test.MethodName;
            var wanted = name.Replace('+', '.');
            return string.Equals(full, wanted, StringComparison.Ordinal) || full.EndsWith("." + wanted, StringComparison.Ordinal);
        }

        private static bool IsTest(IMethodSymbol method) =>
            method.GetAttributes().Any(attribute =>
            {
                for (var type = attribute.AttributeClass; type is not null; type = type.BaseType)
                {
                    if (TestAttributes.Contains(type.Name))
                    {
                        return true;
                    }
                }

                return false;
            });

        /// <summary>The class's name as TRX files and test filters write it: namespace, then nested classes joined by <c>+</c>.</summary>
        public static string ClassName(INamedTypeSymbol type)
        {
            var name = new StringBuilder(type.Name);
            var outer = type.ContainingType;
            for (; outer is not null; outer = outer.ContainingType)
            {
                name.Insert(0, outer.Name + "+");
                type = outer;
            }

            var ns = type.ContainingNamespace;
            return ns is null || ns.IsGlobalNamespace ? name.ToString() : ns.ToDisplayString() + "." + name;
        }
    }
}
