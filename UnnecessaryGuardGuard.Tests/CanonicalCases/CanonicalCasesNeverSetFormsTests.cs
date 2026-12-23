using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // A field nothing writes holds 0, so the check after it never fires (the ways something else sets it: FactEngine/NeverSetMemberTests).
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesNeverSetFormsTests
    {
        // CC-1766: Nothing writes _size, so n is 4 and the check never fires.
        private const string Source1766 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Serialization;
            using System.Threading;
            namespace CanonicalCase_1766
            {
                // BEGIN_CITED
                internal sealed class T { private int _size; public int Next() { int n = _size == 0 ? 4 : checked(_size * 2);
                 if (n > 1024) // <- MUST-FIRE here
                 throw new InvalidOperationException("x"); return n; } }
                public static class U { public static int Run() => new T().Next(); }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1766")]
        public Task CC1766Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1766",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class1NeverTrue,
                Source1766);
    }
}
