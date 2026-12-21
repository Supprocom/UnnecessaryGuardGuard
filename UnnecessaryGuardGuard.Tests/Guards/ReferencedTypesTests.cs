using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.FactEngine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// Identity is a type the compilation resolves from a reference that ships with the SDK, compared as a symbol: a type a user declares under the
    /// same namespace and name is not it, and a member with the same name on another type is not it.
    /// </summary>
    public sealed class ReferencedTypesTests
    {
        private static CSharpCompilation Compile(string source, OutputKind kind = OutputKind.DynamicallyLinkedLibrary) =>
            AnalyzerHarness.Compile(new HarnessOptions { OutputKind = kind }, source);

        private static ITypeSymbol TypeOf(CSharpCompilation compilation, string name) =>
            compilation.GetTypeByMetadataName(name) ?? throw new InvalidOperationException(name);

        [Fact]
        public void TheReferencedMathIsMathAndAUserSystemMathIsNot()
        {
            var compilation = Compile("namespace Mine { public class Holder { } }\n");
            Assert.True(UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsSdkType(compilation, compilation.GetSpecialType(SpecialType.System_Object), "System.Object"));
            Assert.True(UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsSdkType(compilation, TypeOf(compilation, "System.Math"), "System.Math"));

            var shadowed = Compile("namespace System { public static class Math { public static int Clamp(int v, int lo, int hi) => v; } }\n");
            var source = shadowed.SourceModule.GlobalNamespace.GetNamespaceMembers().First(n => string.Equals(n.Name, "System", StringComparison.Ordinal)).GetTypeMembers("Math").Single();
            Assert.False(UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsSdkType(shadowed, source, "System.Math"));
            Assert.False(UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(shadowed, source.ContainingAssembly));
        }

        [Fact]
        public void ACollectionStoreIsAMemberOfAReferencedCollectionAndAUserAddIsNot()
        {
            var compilation = Compile("using System.Collections.Generic;\npublic class Bag { public void Add(int x) { } }\npublic class C { public void M(List<int> list, Bag bag) { list.Add(1); bag.Add(1); } }\n");
            var model = compilation.GetSemanticModel(compilation.SyntaxTrees[0]);
            var calls = compilation.SyntaxTrees[0].GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax>()
                .Select(syntax => (IInvocationOperation)model.GetOperation(syntax, TestContext.Current.CancellationToken)!).ToList();
            Assert.True(CollectionStores.IsStore(calls[0]));
            Assert.False(CollectionStores.IsStore(calls[1]));
        }

        [Fact]
        public void AThrowHelperIsTheReferencedOneAndAUserMethodWithTheSameNameIsNot()
        {
            var compilation = Compile("using System;\npublic static class Mine { public static void ThrowIfNull(object o) { } }\npublic class C { public void M(object o) { ArgumentNullException.ThrowIfNull(o); Mine.ThrowIfNull(o); } }\n");
            var model = compilation.GetSemanticModel(compilation.SyntaxTrees[0]);
            var calls = compilation.SyntaxTrees[0].GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax>()
                .Select(syntax => (IInvocationOperation)model.GetOperation(syntax, TestContext.Current.CancellationToken)!).ToList();
            Assert.True(GuardWalker.IsThrowHelper(calls[0]));
            Assert.False(GuardWalker.IsThrowHelper(calls[1]));
        }

        [Fact]
        public void TheEntryPointIsWhatTheCompilationPicksAndNotEveryMethodCalledMain()
        {
            const string Source = "public static class Program { public static void Main() { } }\npublic class Other { private static void Main(int x) { } }\n";
            var compilation = Compile(Source, OutputKind.ConsoleApplication);
            var facts = new CompilationFacts(compilation, isPackable: false);
            var program = TypeOf(compilation, "Program").GetMembers("Main").OfType<IMethodSymbol>().Single();
            var other = TypeOf(compilation, "Other").GetMembers("Main").OfType<IMethodSymbol>().Single();
            Assert.False(facts.HasNoUnknownCallers(program));
            Assert.True(facts.HasNoUnknownCallers(other));
        }

        [Fact]
        public void TheValueOfANullableIsNotNullAndAValuePropertyOfAnotherTypeIsNot()
        {
            const string Members = "public struct Box { public string Value => null; }\n    static string M(int? n, Box b) { Probe(n.Value); Probe(b.Value); return null; }\n";
            var probe = FactProbe.Create(Members);
            Assert.Equal(NullState.NotNull, probe.At(0).Nullness);
            Assert.NotEqual(NullState.NotNull, probe.At(1).Nullness);
        }

        [Fact]
        public void AMathMemberIsTheMemberOfTheReferencedMathAndNotAMethodOfTheSameNameOnAnotherType()
        {
            var compilation = Compile("using System;\npublic static class MyMath { public static int Min(int a, int b) => a; }\npublic class C { public int M(int x) => Math.Min(x, 1) + MyMath.Min(x, 1) + Math.Max(x, 1); }\n");
            var model = compilation.GetSemanticModel(compilation.SyntaxTrees[0]);
            var calls = compilation.SyntaxTrees[0].GetRoot(TestContext.Current.CancellationToken).DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax>()
                .Select(syntax => (IInvocationOperation)model.GetOperation(syntax, TestContext.Current.CancellationToken)!).ToList();
            Assert.True(UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(calls[0].TargetMethod, "Min", "Max"));
            Assert.False(UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(calls[1].TargetMethod, "Min", "Max"));
            Assert.False(UnnecessaryGuardGuard.Facts.Engine.FactCalls.IsMathMember(calls[2].TargetMethod, "Min"));
        }

        [Fact]
        public async System.Threading.Tasks.Task ThrowingMathRoundWithDigitsAndDoubleSignBlockGuardCoveringWhileSingleArgRoundAllowsItAsync()
        {
            // Math.Round(x, digits) throws ArgumentOutOfRangeException on out-of-range digits, and double.Sign(x) throws ArithmeticException on NaN,
            // so moving a later guard above them would change which exception is thrown; single-argument Math.Round(x) never throws.
            const string Source = """
                using System;

                public static class Sample
                {
                    public static double GuardBlockedByRoundDigits(double x, int digits)
                    {
                        if (x < 0.0) throw new ArgumentOutOfRangeException(nameof(x));
                        double y = Math.Round(x, digits);
                        if (x < 0.0 || x > 10.0) throw new ArgumentOutOfRangeException(nameof(x));
                        return y;
                    }

                    public static double GuardBlockedByDoubleSign(double x)
                    {
                        if (x < 0.0) throw new ArgumentOutOfRangeException(nameof(x));
                        int s = double.Sign(x);
                        if (x < 0.0 || x > 10.0) throw new ArgumentOutOfRangeException(nameof(x));
                        return s;
                    }

                    public static double GuardCoveredAcrossSingleArgRound(double x)
                    {
                        if (x < 0.0) throw new ArgumentOutOfRangeException(nameof(x));
                        double y = Math.Round(x);
                        if (x < 0.0 || x > 10.0) throw new ArgumentOutOfRangeException(nameof(x));
                        return y;
                    }
                }
                """;
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Source).ConfigureAwait(true);
            var covered = diagnostics.Where(d => string.Equals(d.Id, "UGG1002", StringComparison.Ordinal)).ToList();
            var single = Assert.Single(covered);
            int line = single.Location.GetLineSpan().StartLinePosition.Line + 1;
            Assert.Equal(23, line);
        }
    }
}
