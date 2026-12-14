using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Prove.ProveTestSource;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    /// <summary>Each guard shape of spec 10.3, in both modes: the rewritten text has the expected form and still compiles with the added UggSwitch class.</summary>
    public sealed class SwitchRewriterTests
    {
        private static string Method(string signature, string statement) =>
            signature + "\n{\n" + Override("T.A", "    ", statement) + "    " + statement + "\n}\n";

        private static string Rewritten(string members, SwitchMode mode)
        {
            var (result, guards, errors) = Rewrite(members, mode);

            Assert.Single(guards);
            Assert.Empty(result.Unsupported);
            Assert.True(errors.IsEmpty, string.Join("\n", errors) + "\n" + result.Text);
            return Squash(result.Text);
        }

        [Fact]
        public void IfThatThrowsFiresOnlyWhenItsSwitchIsNotOff()
        {
            var text = Rewritten(Method("public void M(string? s)", "if (s == null) throw new InvalidOperationException();"), SwitchMode.Switch);

            Assert.Contains("if(((s==null)&&!global::UggSwitch.Off(1)))thrownewInvalidOperationException();", text, System.StringComparison.Ordinal);
        }

        [Fact]
        public void IfWhoseElseThrowsFiresOnTheFalseSide()
        {
            var text = Rewritten(
                Method("public void M(string? s)", "if (s != null) { Use(); } else { throw new InvalidOperationException(); }"),
                SwitchMode.Switch);

            Assert.Contains("if(((s!=null)||global::UggSwitch.Off(1)))", text, System.StringComparison.Ordinal);
        }

        [Fact]
        public void SkipAndReplaceIfsAreSwitchedTheSameWay()
        {
            var skip = Rewritten(
                "public void M(int[] a, string? s)\n{\n    foreach (var x in a)\n    {\n" + Override("T.A", "        ", "continue") + "        if (s == null) continue;\n        Use();\n    }\n}\n",
                SwitchMode.Switch);
            var replace = Rewritten(Method("public void M(string s)", "if (s.Length == 0) s = \"x\";"), SwitchMode.Switch);

            Assert.Contains("if(((s==null)&&!global::UggSwitch.Off(1)))continue;", skip, System.StringComparison.Ordinal);
            Assert.Contains("if(((s.Length==0)&&!global::UggSwitch.Off(1)))s=\"x\";", replace, System.StringComparison.Ordinal);
        }

        [Fact]
        public void CoalesceThrowGetsADefaultWhenItsSwitchIsOff()
        {
            var text = Rewritten(
                "public string M(string? s)\n{\n" + Override("T.A", "    ", "throw") + "    return s ?? throw new ArgumentNullException(nameof(s));\n}\n",
                SwitchMode.Switch);

            Assert.Contains("s??(global::UggSwitch.Off(1)?default:thrownewArgumentNullException(nameof(s)))", text, System.StringComparison.Ordinal);
        }

        [Fact]
        public void ConditionalWithAThrowingArmIsSwitchedOnTheThrowingSide()
        {
            var whenFalse = Rewritten(
                "public int M(int? n)\n{\n" + Override("T.A", "    ", "throw") + "    return n.HasValue ? n.Value : throw new InvalidOperationException();\n}\n",
                SwitchMode.Switch);
            var whenTrue = Rewritten(
                "public int M(int? n)\n{\n" + Override("T.A", "    ", "throw") + "    return n == null ? throw new InvalidOperationException() : n.Value;\n}\n",
                SwitchMode.Switch);

            Assert.Contains("((n.HasValue)||global::UggSwitch.Off(1))?n.Value:throw", whenFalse, System.StringComparison.Ordinal);
            Assert.Contains("((n==null)&&!global::UggSwitch.Off(1))?throw", whenTrue, System.StringComparison.Ordinal);
        }

        [Fact]
        public void ThrowHelperCallRunsOnlyWhenItsSwitchIsNotOff()
        {
            var text = Rewritten(Method("public void M(string? s)", "ArgumentNullException.ThrowIfNull(s);"), SwitchMode.Switch);

            Assert.Contains("{if(!global::UggSwitch.Off(1))ArgumentNullException.ThrowIfNull(s);}", text, System.StringComparison.Ordinal);
        }

        [Fact]
        public void HelperInsideAnIfKeepsAnElseWhereItWas()
        {
            var members = "public void M(string? s, bool flag)\n{\n    if (flag)\n"
                + Override("T.A", "        ", "ThrowIf") + "        ArgumentNullException.ThrowIfNull(s);\n    else\n        Use();\n}\n";

            var text = Rewritten(members, SwitchMode.Switch);

            Assert.Contains("{if(!global::UggSwitch.Off(1))ArgumentNullException.ThrowIfNull(s);}elseUse();", text, System.StringComparison.Ordinal);
        }

        [Theory]
        [InlineData("return Math.Clamp(i, 0, 5);", "return(global::UggSwitch.Off(1)?(i):(Math.Clamp(i,0,5)));")]
        [InlineData("return Math.Min(i, 10);", "return(global::UggSwitch.Off(1)?(i):(Math.Min(i,10)));")]
        [InlineData("return Math.Max(0, i);", "return(global::UggSwitch.Off(1)?(i):(Math.Max(0,i)));")]
        [InlineData("return i < 0 ? 0 : i;", "return(global::UggSwitch.Off(1)?(i):(i<0?0:i));")]
        public void ClampReturnsItsInputWhenItsSwitchIsOff(string statement, string expected)
        {
            var text = Rewritten(Method("public int M(int i)", statement), SwitchMode.Switch);

            Assert.Contains(expected, text, System.StringComparison.Ordinal);
        }

        [Fact]
        public void CatchGetsAFilterThatTheSwitchTurnsOff()
        {
            var text = Rewritten(Method("public void M()", "try { Use(); } catch (InvalidOperationException) { }"), SwitchMode.Switch);

            Assert.Contains("catch(InvalidOperationException)when(!global::UggSwitch.Off(1)){}", text, System.StringComparison.Ordinal);
        }

        [Fact]
        public void CatchWithAFilterKeepsItAndAddsTheSwitch()
        {
            var text = Rewritten(
                "public void M(bool flag)\n{\n" + Override("T.A", "    ", "try") + "    try { Use(); } catch (InvalidOperationException) when (flag) { }\n}\n",
                SwitchMode.Switch);

            Assert.Contains("catch(InvalidOperationException)when((flag)&&!global::UggSwitch.Off(1)){}", text, System.StringComparison.Ordinal);
        }

        [Fact]
        public void DeleteModeMakesTheFireConditionFalse()
        {
            var ifThrow = Rewritten(Method("public void M(string? s)", "if (s == null) throw new InvalidOperationException();"), SwitchMode.Delete);
            var ifElse = Rewritten(
                Method("public void M(string? s)", "if (s != null) { Use(); } else { throw new InvalidOperationException(); }"),
                SwitchMode.Delete);

            Assert.Contains("if(false)thrownew", ifThrow, System.StringComparison.Ordinal);
            Assert.Contains("if(true){Use();}else", ifElse, System.StringComparison.Ordinal);
        }

        [Fact]
        public void DeleteModeRemovesTheOtherShapes()
        {
            var helper = Rewritten(Method("public void M(string? s)", "ArgumentNullException.ThrowIfNull(s);"), SwitchMode.Delete);
            var clamp = Rewritten(Method("public int M(int i)", "return Math.Clamp(i, 0, 5);"), SwitchMode.Delete);
            var swallow = Rewritten(Method("public void M()", "try { Use(); } catch (InvalidOperationException) { }"), SwitchMode.Delete);
            var coalesce = Rewritten(
                "public string M(string? s)\n{\n" + Override("T.A", "    ", "throw") + "    return s ?? throw new ArgumentNullException(nameof(s));\n}\n",
                SwitchMode.Delete);

            Assert.DoesNotContain("ThrowIfNull(s)", helper, System.StringComparison.Ordinal);
            Assert.Contains("return(i);", clamp, System.StringComparison.Ordinal);
            Assert.Contains("catch(InvalidOperationException)when(false){}", swallow, System.StringComparison.Ordinal);
            Assert.Contains("returns??default;", coalesce, System.StringComparison.Ordinal);
        }

        [Fact]
        public void SeveralGuardsInOneFileGetTheirOwnNumbers()
        {
            var members = Method("public void A(string? s)", "if (s == null) throw new InvalidOperationException();")
                + Method("public void B(string? s)", "if (s == null) throw new InvalidOperationException();");
            var (result, guards, errors) = Rewrite(members, SwitchMode.Switch);

            Assert.Equal(2, guards.Length);
            Assert.True(errors.IsEmpty, string.Join("\n", errors));
            var text = Squash(result.Text);
            Assert.Contains("UggSwitch.Off(1)", text, System.StringComparison.Ordinal);
            Assert.Contains("UggSwitch.Off(2)", text, System.StringComparison.Ordinal);
            Assert.Empty(result.Unsupported);
        }

        [Fact]
        public void TheOriginalTextOutsideTheGuardsIsKept()
        {
            var members = Method("public void M(string? s)", "if (s == null) throw new InvalidOperationException();");
            var (result, _, _) = Rewrite(members, SwitchMode.Switch);

            Assert.Contains("// Guard: g", result.Text, System.StringComparison.Ordinal);
            Assert.Contains("public class Row", result.Text, System.StringComparison.Ordinal);
            Assert.Equal(1, result.Text.Split("UggSwitch").Length - 1);
        }

        [Fact]
        public void SwitchExpressionDiscardThrowsWhenItsSwitchIsOff()
        {
            var switched = Rewritten(
                "public int M(int x)\n{\n" + Override("T.A", "    ") + "    return x switch { 1 => 10, _ => 0 };\n}\n",
                SwitchMode.Switch);
            var deleted = Rewritten(
                "public int M(int x)\n{\n" + Override("T.A", "    ") + "    return x switch { 1 => 10, _ => 0 };\n}\n",
                SwitchMode.Delete);

            Assert.Contains("_whenglobal::UggSwitch.Off(1)=>throwglobal::UggSwitch.Unhandled(),_=>0", switched, System.StringComparison.Ordinal);
            Assert.Contains("_=>throwglobal::UggSwitch.Unhandled()", deleted, System.StringComparison.Ordinal);
        }

        [Fact]
        public void SwitchStatementDefaultThrowsWhenItsSwitchIsOff()
        {
            var switched = Rewritten(
                Method("public int M(int x)", "switch (x) { case 1: return 10; default: return 0; }"),
                SwitchMode.Switch);
            var deleted = Rewritten(
                Method("public int M(int x)", "switch (x) { case 1: return 10; default: return 0; }"),
                SwitchMode.Delete);

            Assert.Contains("default:if(global::UggSwitch.Off(1))throwglobal::UggSwitch.Unhandled();return0;", switched, System.StringComparison.Ordinal);
            Assert.Contains("default:throwglobal::UggSwitch.Unhandled();", deleted, System.StringComparison.Ordinal);
        }

        [Fact]
        public void SwitchStatementSharedDefaultKeepsTheBodyOnceAndRoutesDefaultToIt()
        {
            var switched = Rewritten(
                Method("public int M(int x)", "switch (x) { case 1: return 10; case 2: default: return 0; }"),
                SwitchMode.Switch);

            Assert.Contains("default:if(global::UggSwitch.Off(1))throwglobal::UggSwitch.Unhandled();gotocase2;case2:return0;", switched, System.StringComparison.Ordinal);
            Assert.Equal(1, switched.Split("return0;").Length - 1);
        }

        [Fact]
        public void SwitchStatementSharedSectionDeclaringALocalStillCompiles()
        {
            var statement = "switch (x) { case 1: return 10; case 2: default: var doubled = \"bad\"; throw new InvalidOperationException(doubled); }";
            var switched = Rewritten(Method("public int M(int x)", statement), SwitchMode.Switch);
            var deleted = Rewritten(Method("public int M(int x)", statement), SwitchMode.Delete);

            Assert.Equal(1, switched.Split("vardoubled=\"bad\";").Length - 1);
            Assert.Equal(1, deleted.Split("vardoubled=\"bad\";").Length - 1);
            Assert.Contains("default:throwglobal::UggSwitch.Unhandled();case2:vardoubled=\"bad\";", deleted, System.StringComparison.Ordinal);
        }

        [Fact]
        public void SwitchStatementSharedSectionWithoutAConstantCaseIsLeftUnsupported()
        {
            var members = Method("public int M(int x)", "switch (x) { case 1: return 10; case int n when n > 5: default: return 0; }");
            var (result, guards, _) = Rewrite(members, SwitchMode.Switch);

            Assert.Single(guards);
            Assert.Single(result.Unsupported);
        }

        [Fact]
        public void DeleteModeDropsTheDefaultBodyOfASwitchStatement()
        {
            var deleted = Rewritten(
                Method("public int M(int x)", "switch (x) { case 1: return 10; default: Use(); return 0; }"),
                SwitchMode.Delete);

            Assert.DoesNotContain("Use();", deleted, System.StringComparison.Ordinal);
            Assert.Contains("default:throwglobal::UggSwitch.Unhandled();", deleted, System.StringComparison.Ordinal);
        }

        [Fact]
        public void SwitchStatementWithoutDefaultAddsThrowingDefaultWhenItsSwitchIsOff()
        {
            var switched = Rewritten(
                Method("public void M(int x)", "switch (x) { case 1: Use(); break; }"),
                SwitchMode.Switch);
            var deleted = Rewritten(
                Method("public void M(int x)", "switch (x) { case 1: Use(); break; }"),
                SwitchMode.Delete);

            Assert.Contains("default:if(global::UggSwitch.Off(1))throwglobal::UggSwitch.Unhandled();break;", switched, System.StringComparison.Ordinal);
            Assert.Contains("default:throwglobal::UggSwitch.Unhandled();", deleted, System.StringComparison.Ordinal);
        }

        [Fact]
        public void PatternGuardKeepsDeclaredVariableDefinitelyAssignedWhenSwitchedOrDeleted()
        {
            var body = "public int M(object? x)\n{\n"
                + Override("T.A", "    ")
                + "    if (x is not string text) return 0;\n"
                + "    return text.Length;\n}\n";
            var switched = Rewritten(body, SwitchMode.Switch);
            var deleted = Rewritten(body, SwitchMode.Delete);

            Assert.Contains("!(global::UggSwitch.Off(1)&&global::UggSwitch.Default(outtext))", switched, System.StringComparison.Ordinal);
            Assert.Contains("!(true&&global::UggSwitch.Default(outtext))", deleted, System.StringComparison.Ordinal);
        }
    }
}
