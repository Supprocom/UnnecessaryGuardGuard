using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>
    /// How many of UGG's own methods can reach the null and count pair, so that a solve of theirs may not be shared: written to the
    /// test output and to zero-partner-methods.txt beside the test binary.
    /// </summary>
    public sealed class ZeroPartnerReachTests
    {
        [Fact]
        public void CountOfUggsOwnMethodsThatCanReachThePair()
        {
            var directory = new DirectoryInfo(System.AppContext.BaseDirectory);
            while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "UnnecessaryGuardGuard.slnx")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            string[] sources = Directory.GetFiles(Path.Combine(directory.FullName, "UnnecessaryGuardGuard"), "*.cs", SearchOption.AllDirectories)
                .Where(path => !path.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar, System.StringComparison.Ordinal))
                .Select(File.ReadAllText)
                .ToArray();
            var options = HarnessOptions.Default with
            {
                ExtraReferences = new List<MetadataReference>
                {
                    MetadataReference.CreateFromFile(typeof(Compilation).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(CSharpCompilation).Assembly.Location),
                },
            };
            var compilation = AnalyzerHarness.Compile(options, sources);

            var reached = new List<string>();
            foreach (SyntaxTree tree in compilation.SyntaxTrees)
            {
                SemanticModel model = compilation.GetSemanticModel(tree);
                foreach (MethodDeclarationSyntax declaration in tree.GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<MethodDeclarationSyntax>())
                {
                    // The body is bound only for a method whose signature leaves the question open.
                    if (model.GetDeclaredSymbol(declaration, TestContext.Current.CancellationToken) is { } method
                        && method.Parameters.Any(CompilationFacts.MayHaveZeroPartnerBySignature)
                        && model.GetOperation(declaration, TestContext.Current.CancellationToken) is IMethodBodyOperation body
                        && method.Parameters.Any(parameter => CompilationFacts.MayHaveZeroPartner(parameter, body)))
                    {
                        reached.Add(method.ToDisplayString());
                    }
                }
            }

            string report = reached.Count + " methods" + System.Environment.NewLine + string.Join(System.Environment.NewLine, reached);
            TestContext.Current.TestOutputHelper?.WriteLine(report);
            File.WriteAllText(Path.Combine(System.AppContext.BaseDirectory, "zero-partner-methods.txt"), report);
            Assert.NotEmpty(sources);
        }
    }
}
