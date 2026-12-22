using System;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    public sealed class GuardShapeTests
    {
        [Fact]
        public Task IfThatThrowsWithoutElseIsAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s == null) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task IfWhoseElseExitsFiresOnTheFalseSideAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s != null)
                {
                    Use();
                }
                else
                {
                    throw new InvalidOperationException();
                }
            }
            """);

        [Fact]
        public Task IfWhoseThenExitsAndElseContinuesIsAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s == null)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    Use();
                }
            }
            """);

        [Fact]
        public Task IfWhoseBothBranchesExitIsNotAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s == null)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    throw new ArgumentException("x");
                }
            }
            """);

        [Fact]
        public Task IfWithoutAValidityTestIsNotAGuardAsync() => VerifyAsync("""
            public void M(bool flag)
            {
                if (flag) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ValidityTestInsideAnOrPartMakesAGuardAsync() => VerifyAsync("""
            public void M(string? s, bool flag)
            {
                if (s == null || flag) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ValidityTestUnderANegationMakesAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (!(s != null)) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public async Task AssignmentOnlyThenBranchIsAReplaceGuardAsync()
        {
            await VerifyAsync("""
                public void M(int i)
                {
                    {|UGG3103:if (i < 0)|} i = 0;
                    if (i > {|UGG7001:9|}) { i += 1; i++; }
                }
                """).ConfigureAwait(true);
            var sites = await SitesAsync("""
                public void M(int i)
                {
                    if (i > 9) { i += 1; i++; }
                }
                """).ConfigureAwait(true);
            Assert.Equal("replace", Assert.Single(sites).Kind);
            Assert.Equal("own-meaning:computed-in-if", sites[0].Rule);
        }

        [Fact]
        public async Task RefOrOutCallThenBranchIsAReplaceGuardAsync()
        {
            var members = """
            public void M(int i)
            {
                if (i < 0) Fill(out i);
            }
            """;
            var sites = await SitesAsync(members).ConfigureAwait(true);
            Assert.Equal("replace", Assert.Single(sites).Kind);
            Assert.Equal("own-meaning:computed-in-if", sites[0].Rule);
        }

        [Fact]
        public Task ThenBranchWithAnOrdinaryCallIsNotAGuardAsync() => VerifyAsync("""
            public void M(int i)
            {
                if (i < 0) Use();
            }
            """);

        [Fact]
        public Task ThenBranchWithWritesAndAnElseIsNotAGuardAsync() => VerifyAsync("""
            public void M(int i)
            {
                if (i < 0) i = 0; else Use();
            }
            """);

        [Fact]
        public Task CoalesceThrowIsAGuardAsync() => VerifyAsync("""
            public string M(string? s) => s ?? throw new ArgumentNullException(nameof(s));
            """);

        [Fact]
        public Task CoalesceWithADefaultIsAReplaceNarrowingAsync() => VerifyAsync("""
            public string M(string? s) => {|UGG3103:s ?? "x"|};
            """);

        [Fact]
        public Task CoalesceWithAComputedValueIsNotAGuardAsync() => VerifyAsync("""
            public string M(string? s, string fallback) => s ?? fallback;
            """);

        [Fact]
        public Task NullConditionalIsNotAGuardAsync() => VerifyAsync("""
            public int? M(string? s) => s?.Length;
            """);

        [Fact]
        public Task ConditionalWithAThrowingArmIsAGuardAsync() => VerifyAsync("""
            public int M(int? n) => n.HasValue ? n.Value : throw new InvalidOperationException();
            public int M2(int? n) => n == null ? throw new InvalidOperationException() : n.Value;
            """);

        [Fact]
        public Task ConditionalThrowWithoutAValidityTestIsNotAGuardAsync() => VerifyAsync("""
            public int M(bool flag) => flag ? throw new InvalidOperationException() : 1;
            """);

        [Fact]
        public Task ThrowHelpersAreGuardsAsync() => VerifyAsync("""
            public void M(string? s, string? t, bool disposed)
            {
                ArgumentNullException.ThrowIfNull(s);
                ObjectDisposedException.ThrowIf(disposed, this);
                Require(t != null);
            }
            """);

        [Fact]
        public Task DebugAssertIsNotAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                Debug.Assert(s != null);
            }
            """);

        [Fact]
        public Task ThrowIfOnANonExceptionTypeIsNotAGuardAsync() => VerifyAsync("""
            public void M(int i)
            {
                ThrowIfBad(i);
            }
            """);

        [Fact]
        public Task GuardInsideALocalFunctionAndALambdaIsFoundOnceAsync() => VerifyAsync("""
            public void M(string? arg)
            {
                void Local(string? s)
                {
                    if (s == null) throw new InvalidOperationException();
                }

                Action<string?> action = s =>
                {
                    if (s == null) throw new InvalidOperationException();
                };
                Local(arg);
                action(arg);
            }
            """);

        // The old input of the test above: every call passes null, so each check is true in every state that reaches it (UGG1005, R3).
        [Fact]
        public async Task AGuardInALocalFunctionAndALambdaThatEveryCallerPassesNullToIsAlwaysTrueAsync()
        {
            var all = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap("""
                public void M()
                {
                    void Local(string? s)
                    {
                        if (s == null) throw new InvalidOperationException();
                    }

                    Action<string?> action = s =>
                    {
                        if (s == null) throw new InvalidOperationException();
                    };
                    Local(null);
                    action(null);
                }
                """)).ConfigureAwait(true);
            Assert.Contains(all, d => string.Equals(d.Id, "UGG1005", StringComparison.Ordinal) && d.GetMessage(System.Globalization.CultureInfo.InvariantCulture).Contains("'s == null' is always true here", StringComparison.Ordinal));
        }

        [Fact]
        public Task ExpressionBodiedPropertyAccessorIsAnalyzedAsync() => VerifyAsync("""
            private string? _name;
            public string Name => _name ?? throw new InvalidOperationException();
            """);

        // Spec 2.2: what decides is what happens to the value on the failing branch.
        [Fact]
        public Task ASearchHitReturnFollowedByWorkIsNotAGuardAsync() => VerifyAsync("""
            public string M(Dictionary<string, string> d, string k)
            {
                if (d.TryGetValue(k, out var v)) return v;
                Use();
                return k + k;
            }
            """);

        [Fact]
        public Task APatternHitReturnFollowedByWorkIsNotAGuardAsync() => VerifyAsync("""
            public object? M(object? o)
            {
                if ({|UGG4002:o is { } hit|}) return hit;
                Use();
                return Make();
            }
            private static object? Make() => null;
            """);

        [Fact]
        public Task APassingSideThenThatWritesIsExtraWorkNotAGuardAsync() => VerifyAsync("""
            private string? _content;
            public void M(string? requestBody)
            {
                if (requestBody is not null)
                {
                    _content = requestBody.Trim();
                }
            }
            """);

        [Fact]
        public Task APassingSideElseThatExitsIsNotAGuardAsync() => VerifyAsync("""
            public void M(string? s)
            {
                if (s == null)
                {
                    Use();
                }
                else
                {
                    return;
                }
            }
            """);

        [Fact]
        public Task APassingThenThatExitsWithAnElseThatWorksIsNotAGuardAsync() => VerifyAsync("""
            public int M(object? o)
            {
                if ({|UGG4002:o is { }|})
                {
                    return 1;
                }
                else
                {
                    Use();
                }

                return 0;
            }
            """);

        // A type test that binds nothing may test for a wanted kind or an unwanted one: its failing side is unknown.
        [Fact]
        public Task ABareTypeTestThatReturnsNullStaysARejectAsync() => VerifyAsync("""
            public object? M(object? parent)
            {
                {|UGG3102:if ({|UGG4002:parent is Row or string|})|}
                {
                    return null;
                }

                Use();
                return parent;
            }
            """);

        // A conjunct that is no validity test can flip which side fails: the branch that exits stays the guard.
        [Fact]
        public Task AConjunctionWithACallKeepsTheThenThatExitsAsync() => VerifyAsync("""
            public bool M(object? symbol, string target)
            {
                {|UGG3102:if ({|UGG4002:symbol is Row local|} && !Check(local, target))|} return false;
                return true;
            }
            private static bool Check(Row r, string t) => r != null && t != null;
            """);

        [Fact]
        public Task ABindingPatternWithAMethodTestKeepsTheThenThatExitsAsync() => VerifyAsync("""
            public bool M(string? s, string x)
            {
                {|UGG3102:if (s is { } t && !t.Contains(x, StringComparison.Ordinal))|} return false;
                return true;
            }
            """);

        [Fact]
        public Task APassingConjunctionOfValidityTestsMakesTheCodeAfterTheGuardAsync() => VerifyAsync("""
            public int M(List<int>? l)
            {
                {|UGG3103:if (l is not null && l.Count != 0)|} return 1;
                return 0;
            }
            """);

        // "Null means fine" (a reason, an error): the branch that throws or returns false is the guard.
        [Fact]
        public Task ANotNullReasonThatThrowsIsARefuseAsync() => VerifyAsync("""
            public int M(string? input)
            {
                string? reason = Reason(input);
                if (reason is not null)
                {
                    throw new InvalidOperationException(reason);
                }

                return 1;
            }
            private static string? Reason(string? s) => s;
            """);

        [Fact]
        public Task ANotNullErrorThatReturnsFalseIsARejectAsync() => VerifyAsync("""
            public bool M(string? error)
            {
                {|UGG3102:if (error is not null)|} return false;
                return true;
            }
            """);

        [Fact]
        public Task ANullTestWhoseElseThrowsIsARefuseAsync() => VerifyAsync("""
            public void M(string? reason)
            {
                if (reason == null)
                {
                    Use();
                }
                else
                {
                    throw new InvalidOperationException(reason);
                }
            }
            """);

        [Fact]
        public Task APassingHitReturnThenNullIsARejectOnTheIfAsync() => VerifyAsync("""
            public string? M(Dictionary<string, string> d, string k)
            {
                {|UGG3102:if (d.TryGetValue(k, out var v))|} return v;
                return null;
            }
            """);

        [Fact]
        public Task APassingHitReturnThenAValueIsAReplaceAsync() => VerifyAsync("""
            public int M(string s)
            {
                {|UGG3103:if (int.TryParse(s, out var n))|} return n;
                return -1;
            }
            """);

        [Fact]
        public Task APassingHitReturnThenAThrowIsARefuseAsync() => VerifyAsync("""
            public int M(string s)
            {
                if (int.TryParse(s, out var n)) return n;
                throw new FormatException();
            }
            """);

        [Fact]
        public Task APassingHitReturnThenContinueIsASkipAsync() => VerifyAsync("""
            public void M(string[] items)
            {
                foreach (var item in items)
                {
                    {|UGG3105:if (int.TryParse(item, out var n))|} { Use(); return; }
                    continue;
                }
            }
            """);

        [Fact]
        public Task AFailingSideThenThatExitsIsUnchangedAsync() => VerifyAsync("""
            public int M(string s)
            {
                {|UGG3103:if (!int.TryParse(s, out var n))|} return -1;
                return n;
            }
            """);

        [Fact]
        public async Task AnOrderComparisonKeepsTheBranchThatExitsAsync()
        {
            var members = """
            public int M(int x)
            {
                if (x >= 0) return x;
                return 0;
            }
            """;
            var sites = await SitesAsync(members).ConfigureAwait(true);
            Assert.Equal("replace", Assert.Single(sites).Kind);
            Assert.Equal("own-meaning:computed-in-if", sites[0].Rule);
        }

        [Fact]
        public Task AnOrderComparisonWithTheElseThatExitsKeepsItAsync() => VerifyAsync("""
            public int M(int x)
            {
                {|UGG3103:if (x >= 0)|}
                {
                    Use();
                }
                else
                {
                    return 0;
                }

                return x;
            }
            """);

        [Fact]
        public Task APassingSideWriteThenIsStillAReplaceWhenTheThenIsTheFailingSideAsync() => VerifyAsync("""
            public int M(object? value)
            {
                var n = 1;
                {|UGG3103:if ({|UGG4002:value is not int|})|} { Use(); n = 0; }
                return n;
            }
            """);
    }
}
