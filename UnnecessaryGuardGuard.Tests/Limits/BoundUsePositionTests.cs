using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Limits;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>
    /// The word a finding names a constant's bound with is its first bounding use in source order, whatever was asked before it and on
    /// whichever thread.
    /// </summary>
    public sealed class BoundUsePositionTests
    {
        // The trees are given to the compilation in an order that is not their path order.
        private static readonly (string Path, string Text)[] Sources =
        {
            ("z.cs", "static class Z { public static void Use(int v) { var a = new int[C.Both]; if (v > C.Again) { } } }"),
            ("a.cs", "static class A { public static void Use(int v) { if (v > C.Both) { } } }"),
            ("c.cs", @"static class C
{
    public const int Cap = 5;
    public const int Size = 7;
    public const int Other = 9;
    public const int Again = 11;
    public const int Both = 13;
    public const int IntoP = 3;
    public const int IntoQ = 4;
}"),
            ("h.cs", @"static class H
{
    public static bool Over(int x, int limit) => x > limit;
    public static int[] Make(int count) => new int[count];
    public static void P(int p, int v) { Q(p, v); if (v > p) { } }
    public static void Q(int q, int v) { P(q, v); var x = new int[q]; }
}"),
            ("m.cs", @"static class M
{
    public static void Use(int v)
    {
        _ = H.Over(v, C.Cap);
        _ = H.Make(C.Size);
        _ = H.Make(C.Other);
        _ = H.Over(v, C.Again);
        H.P(C.IntoP, v);
        H.Q(C.IntoQ, v);
    }
}"),
        };

        private static (CSharpCompilation Compilation, IFieldSymbol[] Constants) Compile()
        {
            var trees = Sources.Select(source => CSharpSyntaxTree.ParseText(source.Text, path: source.Path)).ToArray();
            var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(SharedImages.ReferenceOf);
            var compilation = CSharpCompilation.Create("positions", trees, references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var constants = compilation.GetTypeByMetadataName("C")!.GetMembers().OfType<IFieldSymbol>().ToArray();
            return (compilation, constants);
        }

        private static BoundUse UseOf(CSharpCompilation compilation) => new(compilation, tree => compilation.GetSemanticModel(tree));

        private static string Word(BoundUse use, IFieldSymbol constant) => use.Of(constant) + " " + use.PositionOf(constant);

        private static Dictionary<string, string> Alone(CSharpCompilation compilation, IEnumerable<IFieldSymbol> constants) =>
            constants.ToDictionary(constant => constant.Name, constant => Word(UseOf(compilation), constant), StringComparer.Ordinal);

        [Fact]
        public void TheWordIsTheFirstBoundingUseInSourceOrder()
        {
            var (compilation, constants) = Compile();
            var words = Alone(compilation, constants);
            Assert.Equal("Bound comparison", words["Cap"]);
            Assert.Equal("Bound size", words["Size"]);
            Assert.Equal("Bound size", words["Other"]);
            Assert.Equal("Bound comparison", words["Both"]);
        }

        [Fact]
        public void TheWordDoesNotDependOnWhatWasAskedBefore()
        {
            var (compilation, constants) = Compile();
            var alone = Alone(compilation, constants);
            foreach (var first in constants)
            {
                foreach (var second in constants)
                {
                    var use = UseOf(compilation);
                    foreach (var constant in new[] { first, second }.Concat(constants).Concat(constants.Reverse()))
                    {
                        Assert.Equal(constant.Name + " " + alone[constant.Name], constant.Name + " " + Word(use, constant));
                    }
                }
            }
        }

        [Fact]
        public void TheWordIsTheSameAskedInParallel()
        {
            var (compilation, constants) = Compile();
            var alone = Alone(compilation, constants);
            var asked = Enumerable.Range(0, constants.Length * constants.Length).Select(i => constants[i % constants.Length]).ToArray();
            for (var round = 0; round < constants.Length; round++)
            {
                var use = UseOf(compilation);
                Parallel.ForEach(asked, constant => Assert.Equal(constant.Name + " " + alone[constant.Name], constant.Name + " " + Word(use, constant)));
            }
        }
    }
}
