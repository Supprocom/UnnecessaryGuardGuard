using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    /// <summary>
    /// Null checks on a value that reaches the method from outside its body (a caller's argument, a field or property written
    /// elsewhere, a field read through a call). Reflection, deserializers, constructor-skipping creation and other threads
    /// can all put null there, so the check is needed and must not be reported. Where no such route is in the code, the callers'
    /// and constructors' facts hold, and the check is reported (see the must-flag rows).
    /// </summary>
    [Trait("Area", "NullBlindSpots")]
    public sealed class NullProofMustNotFlagTests
    {
        private static readonly string[] NeverFires = { "UGG1001", "UGG1002", "UGG1003", "UGG1004" };

        public static TheoryData<string, string> Rows()
        {
            var rows = new TheoryData<string, string>();
            var forms = new (string Name, string Guard)[]
            {
                ("ThrowIfNull", "ArgumentNullException.ThrowIfNull(X);"),
                ("IsNullThrow", "if (X is null) throw new InvalidOperationException();"),
                ("CoalesceThrow", "_ = X ?? throw new InvalidOperationException();"),
            };
            var sources = new (string Name, string Members, string Target)[]
            {
                ("private-method-caller-passes-null", "private string P(Row p) { GUARD return \"ok\"; } public string M() { return P(null!); }", "p"),
                ("private-method-callers-pass-new-and-reflection-reaches-it", "private string P(Row p) { GUARD return \"ok\"; } public string M() { return P(new Row()); } public string N(object?[] a) { return (string)typeof(C).GetMethod(\"P\", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(this, a)!; }", "p"),
                ("field-set-in-every-constructor", "private Row _r; public C() { _r = new Row(); } public string M() { GUARD return \"ok\"; }", "_r"),
                ("field-read-through-a-call", "private static Row _field = new Row(); private static Row Read() => _field; public string M() { var y = Read(); GUARD return \"ok\"; }", "y"),
                ("property-set-in-every-constructor", "public Row R { get; private set; } public C() { R = new Row(); } public string M() { GUARD return \"ok\"; }", "R"),
            };
            foreach (var source in sources)
            {
                foreach (var form in forms)
                {
                    string members = source.Members.Replace("GUARD", form.Guard.Replace("X", source.Target, StringComparison.Ordinal), StringComparison.Ordinal);
                    rows.Add(source.Name + "/" + form.Name, members);
                }
            }

            return rows;
        }

        [Theory]
        [MemberData(nameof(Rows))]
        public async Task ACheckOnAValueFromOutsideTheBodyIsNotReportedAsync(string name, string members)
        {
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Wrap(members)).ConfigureAwait(true);
            var wrong = diagnostics.Where(d => NeverFires.Contains(d.Id, StringComparer.Ordinal)).ToList();
            Assert.True(
                wrong.Count == 0,
                name + ": a value from outside the body may be null at run time, yet UGG reports:\n"
                    + string.Join("\n", wrong.Select(d => $"  {d.Id} [{d.Location.SourceSpan.Start}..{d.Location.SourceSpan.End}) {d.GetMessage(CultureInfo.InvariantCulture)}")));
        }
    }
}
