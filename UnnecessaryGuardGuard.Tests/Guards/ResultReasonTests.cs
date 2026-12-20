using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>
    /// The result-reason trace (spec 2.2): a replacement value that carries a reason somebody can read is traced; a sentinel, or
    /// a reason nothing reads, is not. Every rule has a row that fires and a row that stays silent.
    /// </summary>
    public sealed class ResultReasonTests
    {
        private const string Types =
            "public sealed class Step { }\n"
            + "public sealed class Steps { public Step Add(string name, object? input, string state, string text) => new Step(); public string Summary() => string.Empty; }\n"
            + "public sealed class Verdict { public Verdict(string detail) { Detail = detail; } public string Detail { get; } }\n"
            + "public sealed class QuietVerdict { public QuietVerdict(string detail) { Detail = detail; } public string Detail { get; } }\n"
            + "public static Verdict Inconclusive(string text) => new Verdict(text);\n"
            + "private static string Name() => string.Empty;\n"
            + "private readonly Steps _log = new Steps();\n"
            + "private readonly Steps _unprinted = new Steps();\n"
            + "private readonly Steps _kept = new Steps();\n"
            + "public Steps Unprinted => _unprinted;\n"
            + "public void PrintRecorded(Verdict v) { Console.WriteLine(v.Detail); Console.WriteLine(_kept.Summary()); }\n";

        private const string NameSource = "private static string Name() => string.Empty;\n";

        private const string Map = "private (int, string) Map(string k) => k switch { \"a\" => (200, \"ok\"), _ => (502, \"venue-error\") };\n";

        private const string Named = NameSource + "private (int Code, string Why) Named(string k) => k switch { \"a\" => (200, \"ok\"), _ => (502, Name()) };\n";

        private const string Pick =
            "private sealed record Outcome(int Code, string Reason);\n"
            + "private Outcome Pick(string k) => k switch { \"a\" => new Outcome(1, \"fine\"), _ => new Outcome(0, \"unknown\") };\n";

        private const string Silent = "UGG3103";

        // member, the narrowing IDs reported, the rules of every site in source order.
        public static TheoryData<string, string, string> Rows() => new()
        {
            // a sentinel is no trace: a bool, a null that a success path also returns
            { NameSource + "private bool Ok(string k) => k switch { \"a\" => Name().Length > 0, _ => false };", Silent, "traceless:constant" },
            { "public async System.Threading.Tasks.Task<string?> Next(System.IO.TextReader r) { try { return await r.ReadLineAsync(); } catch (System.IO.IOException) { return null; } }", Silent, "traceless:catch-replace" },

            // R1, a tuple: the element is read by a caller and then logged, printed or thrown on (returning it alone is no trace)
            { Map + "public void A(string k) { var (status, error) = Map(k); Console.WriteLine(status + error); }", "", "trace:result-reason" },
            { Map + "public string A(string k) { var (status, error) = Map(k); return status + error; }", Silent, "traceless:computed-in-arm" },
            { Map + "public void A(string k) { var r = Map(k); Console.WriteLine(r.Item2); }", "", "trace:result-reason" },
            { Named + "public void A(string k) => Console.WriteLine(Named(k).Why);", "", "trace:result-reason" },
            { Named + "public string A(string k) => Named(k).Why;", Silent, "traceless:computed-in-arm" },
            { Map + "public int A(string k) { var (code, _) = Map(k); return code; }", Silent, "traceless:computed-in-arm" },
            { Map + "public int A(string k) { var (code, text) = Map(k); return code; }", Silent, "traceless:computed-in-arm" },
            { Map + "public int A(string k) => Map(k).Item1;", Silent, "traceless:computed-in-arm" },
            { Map + "public int A(string k) { var r = Map(k); return r.Item1; }", Silent, "traceless:computed-in-arm" },

            // R1, an object or a factory: the member that receives the reason is logged, printed or thrown on
            { Types + "public Verdict A(System.IO.TextReader r) { try { return new Verdict(r.ReadToEnd()); } catch (System.IO.IOException e) { return Inconclusive(\"could not read: \" + e.Message); } }", "", "trace:result-reason" },
            { Types + "public QuietVerdict A(System.IO.TextReader r) { try { return new QuietVerdict(r.ReadToEnd()); } catch (System.IO.IOException e) { return new QuietVerdict(\"could not read: \" + e.Message); } }", Silent, "traceless:catch-replace" },
            { "private sealed class Hidden { public Hidden(string detail) { Detail = detail; } public string Detail { get; } }\n"
                + "public object A(System.IO.TextReader r) { try { return new Hidden(r.ReadToEnd()); } catch (System.IO.IOException e) { return new Hidden(\"could not read: \" + e.Message); } }", Silent, "traceless:catch-replace" },
            { Pick + "public void A(string k) => Console.WriteLine(Pick(k).Reason);", "", "trace:result-reason" },
            { Pick + "public string A(string k) => Pick(k).Reason;", Silent, "traceless:computed-in-arm" },
            { Pick + "public int A(string k) => Pick(k).Code;", Silent, "traceless:computed-in-arm" },
            { Types + "public Verdict A(string k) => k switch { \"a\" => new Verdict(\"fine\"), _ => new Verdict(detail: Name()) };", "", "trace:result-reason" },
            { "private sealed class Quiet { public Quiet(string detail) { } }\npublic object A(string k) => k switch { \"a\" => new Quiet(\"fine\"), _ => new Quiet(\"unknown\") };", Silent, "traceless:computed-in-arm" },

            // R1, an initializer member
            { "public sealed class Box { public string Note { get; set; } = string.Empty; }\npublic Box A(string k) => k switch { \"a\" => new Box(), _ => new Box { Note = \"unknown\" } };\npublic void LogBox(Box b) => Console.WriteLine(b.Note);", "", "trace:result-reason" },
            { "public sealed class Box { public string Note { get; set; } = string.Empty; }\npublic Box A(string k) => k switch { \"a\" => new Box(), _ => new Box { Note = \"unknown\" } };", Silent, "traceless:computed-in-arm" },
            { NameSource + "public sealed class Box { public string Detail { get; set; } = string.Empty; }\npublic Box A(string k) => k switch { \"a\" => new Box(), _ => new Box { Detail = Name() } };\npublic void LogBox(Box b) => Console.WriteLine(b.Detail);", "", "trace:result-reason" },
            { NameSource + "private sealed class Box { public string Detail { get; set; } = string.Empty; }\nprivate Box A(string k) => k switch { \"a\" => new Box(), _ => new Box { Detail = Name() } };", Silent, "traceless:computed-in-arm" },
            { NameSource + "private sealed class Box { public string Detail { get; set; } = string.Empty; public string Own => Detail; }\nprivate Box A(string k) => k switch { \"a\" => new Box(), _ => new Box { Detail = Name() } };\npublic void B(string k) => Console.WriteLine(A(k).Own);", "", "trace:result-reason" },

            // R2, a recording call: the receiver is logged, printed or thrown on
            { Types + "public Step A(Steps steps, string k) => k switch { \"a\" => new Step(), _ => steps.Add(\"n\", null, \"inconclusive\", \"unknown\") };\npublic void Run(string k) { var s = new Steps(); A(s, k); Console.WriteLine(s.Summary()); }", "", "trace:result-reason" },
            { Types + "private Step A(Steps steps, string k) => k switch { \"a\" => new Step(), _ => steps.Add(\"n\", null, \"inconclusive\", \"unknown\") };", Silent, "traceless:computed-in-arm" },
            { Types + "private Step A(string k) => k switch { \"a\" => new Step(), _ => _kept.Add(\"n\", null, \"inconclusive\", \"unknown\") };", "", "trace:result-reason" },
            { Types + "private Step A(string k) => k switch { \"a\" => new Step(), _ => _unprinted.Add(\"n\", null, \"inconclusive\", \"unknown\") };", Silent, "traceless:computed-in-arm" },
            { Types + "private Step A(string k) => k switch { \"a\" => new Step(), _ => _log.Add(\"n\", null, \"inconclusive\", \"unknown\") };", Silent, "traceless:computed-in-arm" },
            { Types + "public Step A(string k) { var steps = new Steps(); return k switch { \"a\" => new Step(), _ => steps.Add(\"n\", null, \"inconclusive\", \"unknown\") }; }", Silent, "traceless:computed-in-arm" },
            { Types + "public Step A(Steps steps, string k) => k switch { \"a\" => new Step(), _ => steps.Add(Name(), null, Name(), Name()) };\npublic void Run(string k) { var s = new Steps(); A(s, k); Console.WriteLine(s.Summary()); }", Silent, "traceless:computed-in-arm" },

            // what counts as reason text, recorded as it stands: any non-empty literal does, a computed string with no reason words does not
            { Types + "private Step A(string k) => k switch { \"a\" => new Step(), _ => _kept.Add(Name(), null, Name(), \"x\") };", "", "trace:result-reason" },
            { Types + "private Step A(string k) => k switch { \"a\" => new Step(), _ => _kept.Add(Name(), null, Name(), 5.ToString()) };", Silent, "traceless:computed-in-arm" },
        };

        [Theory]
        [MemberData(nameof(Rows))]
        public async Task EveryResultReasonShapeIsDecidedByItsRuleAsync(string member, string reported, string rules)
        {
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var sites = await SitesAsync(member).ConfigureAwait(true);
            Assert.Equal(rules, string.Join(",", sites.Select(site => site.Rule)));
            Assert.Equal(reported, string.Join(",", diagnostics.Select(d => d.Id)));
        }

        private static async Task AssertRuleAsync(string member, string reported, string rule)
        {
            var diagnostics = await GuardDiagnosticsAsync(member).ConfigureAwait(true);
            var sites = await SitesAsync(member).ConfigureAwait(true);
            Assert.Equal(rule, Assert.Single(sites).Rule);
            Assert.Equal(reported, string.Join(",", diagnostics.Select(d => d.Id)));
        }

        private const string Chain =
            "public sealed class V { public V(string detail) { Detail = detail; } public string Detail { get; } }\n"
            + "private static V B1(string t) => B2(t);\n"
            + "private static V B2(string t) => B3(t);\n"
            + "private static V B3(string t) => B4(t);\n"
            + "private static V B4(string t) => B5(t);\n"
            + "private static V B5(string t) => new V(t);\n";

        [Fact]
        public Task ABoolSentinelCarriesNoReasonAsync() =>
            AssertRuleAsync(NameSource + "private bool Ok(string k) => k switch { \"a\" => Name().Length > 0, _ => false };", Silent, "traceless:constant");

        [Fact]
        public Task AReasonForwardedThroughFiveCallsIsFollowedToItsReaderAsync() =>
            AssertRuleAsync(Chain + "public V A(string k) => k switch { \"a\" => new V(\"fine\"), _ => B1(\"unknown\") };\npublic void PrintV(V v) => Console.WriteLine(v.Detail);", string.Empty, "trace:result-reason");

        private const string Failing =
            "public sealed class Fail { public int Code { get; } public string Reason { get; }\n"
            + "  {0}\n"
            + "}\n"
            + "public Fail Run(string k) { if (k is null) { return new Fail(1, \"no key\"); } return new Fail(0, string.Empty); }\n"
            + "public void Use(string k) { var f = Run(k); if (f.Code != 0) { Console.Error.WriteLine(f.Reason); } }\n";

        [Theory]
        [InlineData("public Fail(int code, string reason) { Code = code; Reason = reason; }")]
        [InlineData("public Fail(int code, string reason) { Code = code; var kept = reason; Reason = kept; }")]
        [InlineData("public Fail(int code, string reason) { Code = code; string kept; kept = reason; Reason = kept; }")]
        [InlineData("public Fail(int code, string reason) { Code = code; Reason = reason.Trim(); }")]
        public async Task AReasonKeptThroughALocalACallOrAReturnIsFollowedToItsReaderAsync(string constructor)
        {
            var sites = await SitesAsync(Failing.Replace("{0}", constructor, System.StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.Contains(sites, site => string.Equals(site.Rule, "trace:result-reason", System.StringComparison.Ordinal));
        }

        [Fact]
        public async Task AReasonHandedToACallWithNoSourceIsUnprovenNotSilentAsync()
        {
            var sites = await SitesAsync(Failing.Replace("{0}", "public Fail(int code, string reason) { Code = code; Console.WriteLine(reason); }", System.StringComparison.Ordinal)).ConfigureAwait(true);
            Assert.DoesNotContain(sites, site => string.Equals(site.Rule, "trace:result-reason", System.StringComparison.Ordinal));
        }

        [Fact]
        public Task ACycleOfForwardingCallsEndsAndStoresNothingAsync() =>
            AssertRuleAsync(
                "public sealed class V { public V(string detail) { Detail = detail; } public string Detail { get; } }\n"
                + "private static V Ping(string t) => Pong(t);\n"
                + "private static V Pong(string t) => Ping(t);\n"
                + "public V A(string k) => k switch { \"a\" => new V(\"fine\"), _ => Ping(\"unknown\") };",
                Silent,
                "traceless:computed-in-arm");

        [Fact]
        public Task AParameterUsedOnlyForItsLengthStoresNoReasonAsync() =>
            AssertRuleAsync(
                "public sealed class Lens { public Lens(int length) { Length = length; } public int Length { get; } }\n"
                + "public static Lens Make(string text) => new Lens(text.Length);\n"
                + "public Lens A(string k) => k switch { \"a\" => new Lens(1), _ => Make(\"unknown\") };",
                Silent,
                "traceless:computed-in-arm");

        [Fact]
        public Task ATupleHandedToAnotherCallIsNotFollowedAsync() =>
            AssertRuleAsync(Map + "private static void Take((int, string) t) { }\npublic void A(string k) { Take(Map(k)); }", Silent, "traceless:computed-in-arm");

        [Fact]
        public Task ADiscardedTupleElementIsNotReadAsync() =>
            AssertRuleAsync(Map + "public int A(string k) { var (code, _) = Map(k); return code; }", Silent, "traceless:computed-in-arm");

        [Fact]
        public Task AReasonRecordedOnALocalStaysReportedAsync() =>
            AssertRuleAsync(
                Types + "public Step A(string k) { var steps = new Steps(); return k switch { \"a\" => new Step(), _ => steps.Add(\"n\", null, \"inconclusive\", \"unknown\") }; }",
                Silent,
                "traceless:computed-in-arm");

        [Fact]
        public Task AnErrorTupleThatTheCallerReadsIsTracedAsync() =>
            AssertRuleAsync(Map + "public void A(string k) { var (status, error) = Map(k); Console.WriteLine(status + error); }", string.Empty, "trace:result-reason");

        [Fact]
        public Task AResultMadeWithTheReasonIsTracedWhenItsDetailIsPrintedAsync() =>
            AssertRuleAsync(
                Types + "public Verdict A(System.IO.TextReader r) { try { return new Verdict(r.ReadToEnd()); } catch (System.IO.IOException e) { return Inconclusive(\"could not read: \" + e.Message); } }",
                string.Empty,
                "trace:result-reason");

        [Fact]
        public Task AStepRecordedWithTheReasonIsTracedWhenTheReceiverIsPrintedAsync() =>
            AssertRuleAsync(
                Types + "public Step A(Steps steps, string k) => k switch { \"a\" => new Step(), _ => steps.Add(\"n\", null, \"inconclusive\", \"unknown\") };\npublic void Run(string k) { var s = new Steps(); A(s, k); Console.WriteLine(s.Summary()); }",
                string.Empty,
                "trace:result-reason");

        [Fact]
        public Task AReasonThatNothingReadsStaysTracelessAndReportedAsync() =>
            AssertRuleAsync(Pick + "public int A(string k) => Pick(k).Code;", Silent, "traceless:computed-in-arm");

        [Fact]
        public async Task AResultReasonSiteIsListedAsTracedAsync()
        {
            var sites = await SitesAsync(Map + "public void A(string k) { var (status, error) = Map(k); Console.WriteLine(status + error); }").ConfigureAwait(true);
            var site = Assert.Single(sites);
            Assert.Equal("traced, not reported", site.Status);
            Assert.Equal("trace:result-reason", site.Rule);
        }
    }
}
