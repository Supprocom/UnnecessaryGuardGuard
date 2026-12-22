using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.ClassOne
{
    /// <summary>A shortcut past a walk that can find nothing; each twin lets the walk do something by one detail.</summary>
    [Trait("Area", "ExitEquivalence")]
    public sealed class InertWalkTests
    {
        private const string Shortcut = """
            using System.Linq;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Operations;

            public static class C
            {
                private static int _seen;

                public static void M(IOperation[] roots, IParameterSymbol[] all)
                {
                    foreach (IOperation root in roots)
                    {
                        IParameterSymbol[] wanted = all.Where(p => p.IsParams).ToArray();
                        if (wanted.Length == 0)
                        {
                            continue;
                        }

                        Finder finder = new(wanted);
                        finder.Visit(root);
                    }
                }

                private static void Report() => _seen++;

                private static bool Reads(IOperation value, IParameterSymbol[] wanted) =>
                    value is not null && value.DescendantsAndSelf().OfType<IParameterReferenceOperation>()
                        .FirstOrDefault(r => wanted.Any(p => SymbolEqualityComparer.Default.Equals(p, r.Parameter))) is not null;

                private sealed class Finder : OperationWalker
                {
                    private readonly IParameterSymbol[] _wanted;

                    internal Finder(IParameterSymbol[] wanted)
                    {
                        _wanted = wanted;
                    }

                    public override void VisitReturn(IReturnOperation operation)
                    {
                        if (Reads(operation.ReturnedValue!, _wanted))
                            Report();
                        base.VisitReturn(operation);
                    }
                }
            }
            """;

        [Fact]
        public async Task AShortcutPastAWalkThatFindsNothingIsReportedAsync() => Assert.True(await ReportsAsync(Shortcut).ConfigureAwait(true));

        // One detail each: a report that does not ask the set, one made when nothing is found, a set that is not empty,
        // and a walk that counts what it passes.
        [Theory]
        [InlineData("if (Reads(operation.ReturnedValue!, _wanted))", "if (operation.ReturnedValue is not null)")]
        [InlineData("if (Reads(operation.ReturnedValue!, _wanted))", "if (!Reads(operation.ReturnedValue!, _wanted))")]
        [InlineData("wanted.Length == 0", "wanted.Length == 1")]
        [InlineData("base.VisitReturn(operation);", "Report(); base.VisitReturn(operation);")]
        // A read that may throw: of what was only tested inside the branch before it, a cast, and a string that runs ToString.
        [InlineData("base.VisitReturn(operation);", "IOperation? returned = operation.ReturnedValue; if (returned is not null && Reads(returned, _wanted)) Report(); var type = returned!.Type; base.VisitReturn(operation);")]
        [InlineData("base.VisitReturn(operation);", "var cast = (ILiteralOperation)operation.ReturnedValue!; base.VisitReturn(operation);")]
        [InlineData("base.VisitReturn(operation);", "var text = \"kind \" + operation.Kind; base.VisitReturn(operation);")]
        public async Task AShortcutPastAWalkThatMayActIsKeptAsync(string from, string to)
        {
            var changed = Shortcut.Replace(from, to, StringComparison.Ordinal);
            Assert.NotEqual(Shortcut, changed, StringComparer.Ordinal);
            Assert.False(await ReportsAsync(changed).ConfigureAwait(true));
        }

        private static async Task<bool> ReportsAsync(string source)
        {
            var options = HarnessOptions.Default with
            {
                OutputKind = OutputKind.DynamicallyLinkedLibrary,
                ExtraReferences =
                [
                    MetadataReference.CreateFromFile(typeof(Compilation).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(CSharpCompilation).Assembly.Location),
                ],
            };
            var diagnostics = await AnalyzerHarness.RunAsync(options, new UggAnalyzer(), source).ConfigureAwait(false);
            return diagnostics.Any(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal));
        }
    }
}
