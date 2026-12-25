using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    /// <summary>
    /// Null checks that really are unnecessary because of a fact that holds at run time (a value from new, a non-null literal,
    /// an earlier check on every path) must still be reported.
    /// </summary>
    [Trait("Area", "NullBlindSpots")]
    public sealed class NullProofMustFlagTests
    {
        [Fact]
        public Task ThrowIfNullOnAParameterEveryCallerGivesANewValueIsReportedAsync() => VerifyAsync("""
            private string P(Row p) { {|UGG1001:ArgumentNullException.ThrowIfNull(p)|}; return "ok"; }
            public string M() { return P(new Row()); }
            """);

        [Fact]
        public Task IsNullThrowOnAParameterEveryCallerGivesANewValueIsReportedAsync() => VerifyAsync("""
            private string P(Row p) { if ({|UGG1001:p is null|}) throw new InvalidOperationException(); return "ok"; }
            public string M() { return P(new Row()); }
            """);

        [Fact]
        public Task CoalesceThrowOnAParameterEveryCallerGivesANewValueIsReportedAsync() => VerifyAsync("""
            private string P(Row p) { _ = {|UGG1001:p|} ?? throw new InvalidOperationException(); return "ok"; }
            public string M() { return P(new Row()); }
            """);

        [Fact]
        public Task ThrowIfNullOnANewValueIsReportedAsync() => VerifyAsync("""
            public string M()
            {
                var x = new Row();
                {|UGG1001:ArgumentNullException.ThrowIfNull(x)|};
                return "ok";
            }
            """);

        [Fact]
        public Task IsNullThrowOnANewValueIsReportedAsync() => VerifyAsync("""
            public string M()
            {
                var x = new Row();
                if ({|UGG1001:x is null|}) throw new InvalidOperationException();
                return "ok";
            }
            """);

        [Fact]
        public Task CoalesceOnANewValueIsNotAClassOneFormAsync() => VerifyAsync("""
            public Row M()
            {
                var x = new Row();
                return {|UGG1001:x ?? new Row()|};
            }
            """);

        [Fact]
        public Task ThrowIfNullOnALiteralIsReportedAsync() => VerifyAsync("""
            public string M()
            {
                string x = "a";
                {|UGG1001:ArgumentNullException.ThrowIfNull(x)|};
                return x;
            }
            """);

        [Fact]
        public Task IsNullThrowOnALiteralIsReportedAsync() => VerifyAsync("""
            public string M()
            {
                string x = "a";
                if ({|UGG1001:x is null|}) throw new InvalidOperationException();
                return x;
            }
            """);

        [Fact]
        public Task CoalesceOnALiteralIsNotAClassOneFormAsync() => VerifyAsync("""
            public string M()
            {
                string x = "a";
                return {|UGG1001:x ?? "fallback"|};
            }
            """);

        [Fact]
        public Task ThrowIfNullAfterAnEarlierCheckIsReportedAsync() => VerifyAsync("""
            public string M(string? x)
            {
                if (x is null) throw new InvalidOperationException();
                Use();
                {|UGG1001:ArgumentNullException.ThrowIfNull(x)|};
                return x;
            }
            """);

        [Fact]
        public Task IsNullThrowAfterAnEarlierCheckIsReportedAsync() => VerifyAsync("""
            public string M(string? x)
            {
                if (x is null) throw new InvalidOperationException();
                Use();
                if ({|UGG1001:x is null|}) throw new InvalidOperationException();
                return x;
            }
            """);

        [Fact]
        public Task CoalesceAfterAnEarlierCheckIsNotAClassOneFormAsync() => VerifyAsync("""
            public string M(string? x)
            {
                if (x is null) throw new InvalidOperationException();
                Use();
                return {|UGG1001:x ?? "fallback"|};
            }
            """);

        // The twin of the three: where the left side can be null, the default replaces a value and the check is needed.
        [Fact]
        public Task CoalesceOnAValueThatCanBeNullIsAReplaceAndNoClassOneFormAsync() => VerifyAsync("""
            public string M(string? x)
            {
                return {|UGG3103:x ?? "fallback"|};
            }
            """);

        [Fact]
        public Task CoalesceAssignmentOnALiteralIsOneFindingAsync() => VerifyAsync("""
            public string M()
            {
                string x = "a";
                {|UGG1001:x ??= "fallback"|};
                return x;
            }
            """);

        [Fact]
        public Task CoalesceThrowOnANewValueIsReportedAsync() => VerifyAsync("""
            public Row M()
            {
                var x = new Row();
                return {|UGG1001:x|} ?? throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task CoalesceThrowOnALiteralIsReportedAsync() => VerifyAsync("""
            public string M()
            {
                string x = "a";
                return {|UGG1001:x|} ?? throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task CoalesceThrowAfterAnEarlierCheckIsReportedAsync() => VerifyAsync("""
            public string M(string? x)
            {
                if (x is null) throw new InvalidOperationException();
                Use();
                return {|UGG1001:x|} ?? throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task ThrowIfNullOnAValueMadeInACalleeBodyIsReportedAsync() => VerifyAsync("""
            static Row Make() => new Row();

            public string M()
            {
                var x = Make();
                {|UGG1001:ArgumentNullException.ThrowIfNull(x)|};
                return "ok";
            }
            """);

        [Fact]
        public Task IsNullThrowOnAValueMadeInACalleeBodyIsReportedAsync() => VerifyAsync("""
            static Row Make() => new Row();

            public string M()
            {
                var x = Make();
                if ({|UGG1001:x is null|}) throw new InvalidOperationException();
                return "ok";
            }
            """);

        [Fact]
        public Task CoalesceThrowOnAValueMadeInACalleeBodyIsReportedAsync() => VerifyAsync("""
            static Row Make() => new Row();

            public Row M()
            {
                var x = Make();
                return {|UGG1001:x|} ?? throw new InvalidOperationException();
            }
            """);
    }
}
