using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class ProofKeyTests
    {
        private static MethodDeclarationSyntax Method(string source, string name = "M") =>
            CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Single(m => string.Equals(m.Identifier.Text, name, StringComparison.Ordinal));

        private const string Guarded = "class C { void M(int x) { if (x < 0) throw new System.Exception(); } }";
        private const string Test = "class T { [Fact] void Proof() { C.Run(-1); } }";

        [Fact]
        public void KeyIsStable()
        {
            Assert.Equal(
                ProofKey.For(Method(Guarded), new SyntaxNode[] { Method(Test, "Proof") }),
                ProofKey.For(Method(Guarded), new SyntaxNode[] { Method(Test, "Proof") }));
        }

        [Fact]
        public void WhiteSpaceAndCommentsDoNotChangeTheKey()
        {
            var spaced = "class C\n{\n    // a comment\n    void M(int x)\n    {\n        if (x<0)   /* inline */ throw new System.Exception();\n    }\n}";

            Assert.Equal(ProofKey.For(Method(Guarded), Array.Empty<SyntaxNode>()), ProofKey.For(Method(spaced), Array.Empty<SyntaxNode>()));
        }

        [Fact]
        public void ChangingTheGuardedMethodChangesTheKey()
        {
            var changed = "class C { void M(int x) { if (x < 1) throw new System.Exception(); } }";

            TestAssert.Different(ProofKey.For(Method(Guarded), Array.Empty<SyntaxNode>()), ProofKey.For(Method(changed), Array.Empty<SyntaxNode>()));
        }

        [Fact]
        public void ChangingANamedTestChangesTheKey()
        {
            var changed = "class T { [Fact] void Proof() { C.Run(-2); } }";

            TestAssert.Different(
                ProofKey.For(Method(Guarded), new SyntaxNode[] { Method(Test, "Proof") }),
                ProofKey.For(Method(Guarded), new SyntaxNode[] { Method(changed, "Proof") }));
        }

        [Fact]
        public void TheOrderOfTheNamedTestsDoesNotChangeTheKey()
        {
            var a = Method(Test, "Proof");
            var b = Method("class T { [Fact] void Other() { } }", "Other");

            Assert.Equal(ProofKey.For(Method(Guarded), new SyntaxNode[] { a, b }), ProofKey.For(Method(Guarded), new SyntaxNode[] { b, a }));
        }

        [Fact]
        public void TokensThatWouldMergeWithoutAnySpaceHashApart()
        {
            TestAssert.Different(
                ProofKey.HashWithoutTrivia(Method("class C { void M() { int ab; } }")),
                ProofKey.HashWithoutTrivia(Method("class C { void M() { int a; int b; } }")));
        }
    }
}
