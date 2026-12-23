using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Spec 2.1, "A switch that doesn't cover every value is a skip", and the replace shape of spec 2.2.</summary>
    public sealed class SwitchCoverageTests
    {
        private const string Types = """
            public enum Kind { A, B, Unknown }
            public interface IShape { }
            public sealed class Circle : IShape { }
            public sealed class Square : IShape { }
            public abstract record Closed
            {
                private Closed() { }
                public sealed record One : Closed;
                public sealed record Two : Closed;
            }
            public abstract record Open { }
            public sealed record OpenOne : Open;
            public interface IOp { }
            public interface IInvocationOp : IOp { }
            public interface IConditionalOp : IOp { }
            """;

        private static Task VerifyWithTypesAsync(string members) => VerifyAsync(members + "\n" + Types);

        [Fact]
        public Task EnumSwitchListingEveryMemberWithoutADefaultIsASkipAsync() => VerifyWithTypesAsync("""
            public void M(Kind k)
            {
                {|UGG3105:switch (k)|}
                {
                    case Kind.A: Use(); break;
                    case Kind.B: Use(); break;
                    case Kind.Unknown: Use(); break;
                }
            }
            """);

        [Fact]
        public Task EnumSwitchWithAnUnreachableDefaultIsLoudAsync() => VerifyWithTypesAsync("""
            public void M(Kind k)
            {
                switch (k)
                {
                    case Kind.A: Use(); break;
                    case Kind.B: Use(); break;
                    case Kind.Unknown: Use(); break;
                    default: throw new System.Diagnostics.UnreachableException();
                }
            }
            """);

        [Fact]
        public Task InterfaceSwitchWithoutADefaultIsASkipAsync() => VerifyWithTypesAsync("""
            public void M(IShape s)
            {
                {|UGG3105:switch (s)|}
                {
                    case Circle c: Use(); break;
                    case Square q: Use(); break;
                }
            }
            """);

        [Fact]
        public Task OpenRecordHierarchyIsNeverClosedAsync() => VerifyWithTypesAsync("""
            public void M(Open o)
            {
                {|UGG3105:switch (o)|}
                {
                    case OpenOne x: Use(); break;
                }
            }
            """);

        [Fact]
        public Task SealedHierarchyFullyCoveredIsClosedAsync() => VerifyWithTypesAsync("""
            public void M(Closed c)
            {
                switch (c)
                {
                    case Closed.One one: Use(); break;
                    case Closed.Two two: Use(); break;
                }
            }
            """);

        [Fact]
        public Task SealedHierarchyMissingAMemberIsASkipAsync() => VerifyWithTypesAsync("""
            public void M(Closed c)
            {
                {|UGG3105:switch (c)|}
                {
                    case Closed.One one: Use(); break;
                }
            }
            """);

        [Fact]
        public Task BoolCoveredBothWaysIsClosedAsync() => VerifyWithTypesAsync("""
            public void M(bool b)
            {
                switch (b)
                {
                    case true: Use(); break;
                    case false: Use(); break;
                }
            }
            """);

        [Fact]
        public Task IntSwitchWithoutADefaultIsASkipAsync() => VerifyWithTypesAsync("""
            public void M(int i)
            {
                {|UGG3105:switch (i)|}
                {
                    case {|UGG7001:1|}: Use(); break;
                }
            }
            """);

        [Fact]
        public Task DefaultThatDoesNothingIsASkipAsync() => VerifyWithTypesAsync("""
            public void M(int i)
            {
                switch (i)
                {
                    case {|UGG7001:1|}: Use(); break;
                    {|UGG3105:default:|} break;
                }
            }
            """);

        [Fact]
        public Task DefaultThatContinuesOverALoopElementIsADropAsync() => VerifyWithTypesAsync("""
            public void M(List<string> items)
            {
                foreach (var item in items)
                {
                    switch (item.Length)
                    {
                        case {|UGG7001:1|}: Use(); break;
                        {|UGG3002:default:|} continue;
                    }
                }
            }
            """);

        [Fact]
        public async Task DefaultThatOnlyLogsIsASkipAsync()
        {
            var members = """
            public void M(int i)
            {
                switch (i)
                {
                    case 1: Use(); break;
                    default: Console.WriteLine(i); break;
                }
            }
            """;
            var sites = await SitesAsync(members).ConfigureAwait(true);
            Assert.Equal("skip", Assert.Single(sites).Kind);
            Assert.Equal("trace:logs", sites[0].Rule);
        }

        [Fact]
        public Task DefaultThatDoesRealWorkIsDispatchAsync() => VerifyWithTypesAsync("""
            public void M(int i)
            {
                switch (i)
                {
                    case {|UGG7001:1|}: Use(); break;
                    default: Use(); Use(); break;
                }
            }
            """);

        [Fact]
        public Task SwitchOverALoopElementWithoutADefaultIsADropAsync() => VerifyWithTypesAsync("""
            public void M(List<int> items)
            {
                foreach (var item in items)
                {
                    {|UGG3002:switch (item)|}
                    {
                        case {|UGG7001:1|}: Use(); break;
                    }
                }
            }
            """);

        [Fact]
        public Task SwitchOverTypesWithoutADefaultOnAnOperationTypeIsASkipAsync() => VerifyWithTypesAsync("""
            public void M(IOp op)
            {
                {|UGG3105:switch (op)|}
                {
                    case IInvocationOp i: Use(); break;
                    case IConditionalOp c: Use(); break;
                }
            }
            """);

        [Fact]
        public Task SwitchExpressionWithoutADiscardArmIsLoudAsync() => VerifyWithTypesAsync("""
            public int M(Kind k) => k switch { Kind.A => 1, Kind.B => 2, Kind.Unknown => 3 };
            """);

        [Fact]
        public Task SwitchExpressionWithAThrowingSwitchExpressionExceptionDefaultIsLoudAsync() => VerifyWithTypesAsync("""
            public int M(Kind k) => k switch { Kind.A => 1, _ => throw new System.Runtime.CompilerServices.SwitchExpressionException(k) };
            """);

        [Fact]
        public Task SwitchExpressionWithAFallbackNumberIsAReplaceAsync() => VerifyWithTypesAsync("""
            public int M(Kind k) => k switch { Kind.A => 1, {|UGG3103:_ => 0|} };
            """);

        [Fact]
        public Task SwitchExpressionWithAFallbackUnknownMemberIsAReplaceAsync() => VerifyWithTypesAsync("""
            public Kind M(int i) => i switch { {|UGG7001:1|} => Kind.A, {|UGG3103:_ => Kind.Unknown|} };
            """);

        [Fact]
        public Task SwitchExpressionWithANullFallbackIsAGuardAsync() => VerifyWithTypesAsync("""
            public string? M(int i) => i switch { {|UGG7001:1|} => "a", {|UGG3102:_ => null|} };
            """);

        [Fact]
        public Task SwitchExpressionWithADefaultThatDoesWorkIsDispatchAsync() => VerifyWithTypesAsync("""
            public string M(int i) => i switch { {|UGG7001:1|} => "a", _ => i.ToString(System.Globalization.CultureInfo.InvariantCulture) };
            """);

        [Fact]
        public Task SwitchExpressionOfBoolConstantsIsAMembershipPredicateAsync() => VerifyWithTypesAsync("""
            public bool M(Kind k) => k switch { Kind.A or Kind.B => true, _ => false };
            """);

        [Fact]
        public Task IsOrPatternIsAMembershipPredicateAsync() => VerifyWithTypesAsync("""
            public bool M(Kind k) => k is Kind.A or Kind.B;
            """);

        [Fact]
        public Task SwitchExpressionDefaultWithAnUnrelatedCallIsAPlaceholderAsync() => VerifyWithTypesAsync("""
            private static string Fallback() => "x";
            public string M(int i) => i switch { {|UGG7001:1|} => "a", {|UGG3103:_ => Fallback()|} };
            """);

        [Fact]
        public Task SwitchExpressionDefaultWithAnUnrelatedNewIsAPlaceholderAsync() => VerifyWithTypesAsync("""
            public string M(int i) => i switch { {|UGG7001:1|} => "a", {|UGG3103:_ => new string('x', 3)|} };
            """);

        [Fact]
        public Task SwitchExpressionDefaultPassingTheValueOnIsDispatchAsync() => VerifyWithTypesAsync("""
            public string M(int i) => i switch { {|UGG7001:1|} => "a", _ => new string('x', i) };
            """);

        [Fact]
        public Task SwitchStatementDefaultReturningAPlaceholderIsAReplaceAsync() => VerifyWithTypesAsync("""
            private static string Fallback() => "x";
            public string M(int i)
            {
                switch (i)
                {
                    case {|UGG7001:1|}: return "a";
                    {|UGG3103:default:|} return Fallback();
                }
            }
            """);

        [Fact]
        public Task SwitchStatementDefaultReturningAValueBuiltFromTheSwitchedOneIsDispatchAsync() => VerifyWithTypesAsync("""
            public string M(int i)
            {
                switch (i)
                {
                    case {|UGG7001:1|}: return "a";
                    default: return i.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
            }
            """);

        [Fact]
        public Task LazyInitializationIsNotReportedAsync() => VerifyWithTypesAsync("""
            private object? _x;
            public object M()
            {
                if (_x == null) _x = new object();
                return _x;
            }
            """);

        [Fact]
        public Task LazyInitializationWithBracesIsNotReportedAsync() => VerifyWithTypesAsync("""
            private object? _x;
            public object M()
            {
                if (_x == null) { _x = new object(); }
                return _x;
            }
            """);

        [Fact]
        public Task LazyInitializationInsideALockIsNotReportedAsync() => VerifyWithTypesAsync("""
            private object? _x;
            private readonly object _gate = new();
            public object M()
            {
                if (_x == null)
                {
                    lock (_gate)
                    {
                        if (_x == null) _x = new object();
                    }
                }

                return _x;
            }
            """);

        [Fact]
        public async Task LogThenAssignIsAReplaceAsync()
        {
            var members = """
            private object? _x;
            public object M()
            {
                if (_x == null) { Use(); _x = new object(); }
                return _x;
            }
            """;
            var sites = await SitesAsync(members).ConfigureAwait(true);
            Assert.Equal("replace", Assert.Single(sites).Kind);
            Assert.Equal("own-meaning:computed-in-if", sites[0].Rule);
        }

        [Fact]
        public async Task AssigningAnotherVariableIsAReplaceAsync()
        {
            var members = """
            private object? _x;
            private object? _y;
            public object M()
            {
                if (_x == null) _y = new object();
                return _y!;
            }
            """.Replace("_y!", "_y ?? new object()", System.StringComparison.Ordinal);
            var sites = await SitesAsync(members).ConfigureAwait(true);
            Assert.Equal("replace", Assert.Single(sites).Kind);
            Assert.Equal("own-meaning:computed-in-if", sites[0].Rule);
        }

        [Fact]
        public async Task AssignPlusOtherWorkIsAReplaceAsync()
        {
            var members = """
            private object? _x;
            public object M()
            {
                if (_x == null) { _x = new object(); Use(); }
                return _x;
            }
            """;
            var sites = await SitesAsync(members).ConfigureAwait(true);
            Assert.Equal("replace", Assert.Single(sites).Kind);
            Assert.Equal("own-meaning:computed-in-if", sites[0].Rule);
        }

        [Fact]
        public Task RangeTestWithASubstituteIsStillAReplaceAsync() => VerifyWithTypesAsync("""
            public int M(int x)
            {
                {|UGG3103:if (x < 0)|} x = 0;
                return x;
            }
            """);

        [Fact]
        public Task MemoizationHitThatContinuesIsNotADropAsync() => VerifyWithTypesAsync("""
            private readonly Dictionary<int, string> _cache = new();
            public int M(List<int> keys)
            {
                var total = 0;
                foreach (var key in keys)
                {
                    if (_cache.TryGetValue(key, out var value))
                    {
                        total += value.Length;
                        continue;
                    }

                    _cache[key] = "v";
                }

                return total;
            }
            """);

        [Fact]
        public Task ReplaceAfterLoggingIsAGuardAsync() => VerifyWithTypesAsync("""
            public int M(object? value)
            {
                {|UGG3103:if ({|UGG4002:value is not int n|})|} { Use(); n = 0; }
                return n;
            }
            """);

        [Fact]
        public Task ReplaceAfterCountingIsAGuardAsync() => VerifyWithTypesAsync("""
            public int M(int[] a, int i, ref int count)
            {
                int x = a[i];
                {|UGG3103:if (x < 0)|} { count++; x = 0; }
                return x;
            }
            """);

        [Fact]
        public Task ExtraWorkWithTheValueUnchangedIsNotAGuardAsync() => VerifyWithTypesAsync("""
            public void M(IOp op)
            {
                if (op is not IInvocationOp) { Use(); }
                Use();
            }
            """);

        private const string ValidatedSwitch = """
            using System;
            public enum Mode { A, B, C }
            public static class P
            {
                private static void Check(Mode mode)
                {
                    if (mode is not (Mode.A or Mode.B)) { throw new ArgumentOutOfRangeException(nameof(mode)); }
                }

                public static int Run(Mode mode, Mode next)
                {
                    Check(mode);
                    WRITE
                    switch (mode)
                    {
                        case Mode.A:
                            return 1;
                        case Mode.B:
                            return 2;
                    }

                    return (int)next;
                }
            }
            """;

        // A deconstruction into the switched value undoes the validator, so the switch narrows; into another value it stays closed.
        [Theory]
        [InlineData("(mode, next) = (next, mode);", true)]
        [InlineData("(next, _) = (Mode.C, 0);", false)]
        public async Task ADeconstructionIsAWriteOfTheSwitchedValueAsync(string write, bool narrows)
        {
            var diagnostics = await UnnecessaryGuardGuard.Tests.Harness.AnalyzerHarness.RunAsync(ValidatedSwitch.Replace("WRITE", write, System.StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Equal(narrows, System.Linq.Enumerable.Any(diagnostics, d => DiagnosticIds.IsNarrowing(d.Id)
                && d.Location.SourceTree is { } tree
                && tree.GetText().Lines[d.Location.GetLineSpan().StartLinePosition.Line].ToString().Contains("switch (mode)", System.StringComparison.Ordinal)));
        }
    }
}
