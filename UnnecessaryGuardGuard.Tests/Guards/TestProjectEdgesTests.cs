using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Edges of the test-project checks: overrides on unreported sites, <c>finally</c>, and methods used without being named.</summary>
    public sealed class TestProjectEdgesTests
    {
        private const string ReturnStart = "[silent narrowing] The method ends here, the test still passes,";

        private const string LoggedCatchSource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Tests
            {
                [Check] public void Logs(int x)
                {
                    // UGG override: UGG3106
                    // Why: The message is all this test is after.
                    try { Console.WriteLine(checked(x + 1)); }
                    catch (OverflowException e) { Console.Error.WriteLine(e.Message); }
                }
            }
            """;

        private const string NothingThereSource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Tests
            {
                [Check] public void Writes(int x)
                {
                    // UGG override: UGG3106
                    // Why: Nothing is caught here.
                    Console.WriteLine(x);
                }
            }
            """;

        private const string FinallySource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Tests
            {
                [Check] public void Returns(int x) { try { if (x == 0) return; } finally { Console.WriteLine(x); } }
            }
            """;

        private const string AfterTheIfSource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Tests
            {
                [Check] public void Returns(int x) { try { if (x == 0) return; Console.WriteLine(x); } finally { } }
            }
            """;

        private const string DisposeSource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Resource : IDisposable
            {
                public int N { get; set; }
                [Check] public void Dispose() { if (N == 0) return; Console.WriteLine(N); }
            }
            public static class User { public static void Use() { using var resource = new Resource(); } }
            """;

        private const string PlainDisposeSource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Resource
            {
                public int N { get; set; }
                [Check] public void Dispose() { if (N == 0) return; Console.WriteLine(N); }
            }
            """;

        private const string InitializerAddSource = """
            #nullable enable
            using System;
            using System.Collections;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Bag : IEnumerable
            {
                [Check] public void Add(int x) { if (x == 0) return; Console.WriteLine(x); }
                public IEnumerator GetEnumerator() => Array.Empty<int>().GetEnumerator();
            }
            public static class User { public static Bag Make() => new Bag { 1 }; }
            """;

        private const string UnusedAddSource = """
            #nullable enable
            using System;
            using System.Collections;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Bag : IEnumerable
            {
                [Check] public void Add(int x) { if (x == 0) return; Console.WriteLine(x); }
                public IEnumerator GetEnumerator() => Array.Empty<int>().GetEnumerator();
            }
            public static class User { public static Bag Make() => new Bag(); }
            """;

        private const string OverrideSource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public abstract class Base { public abstract void Run(int x); }
            public sealed class Tests : Base
            {
                [Check] public override void Run(int x) { if (x == 0) return; Console.WriteLine(x); }
            }
            """;

        private const string NoOverrideSource = """
            #nullable enable
            using System;
            namespace T;
            public sealed class CheckAttribute : Attribute { }
            public sealed class Tests
            {
                [Check] public void Run(int x) { if (x == 0) return; Console.WriteLine(x); }
            }
            """;

        [Fact]
        public async Task AnOverrideOnALoggingCatchIsNotStaleAsync()
        {
            var found = await RunAsync(LoggedCatchSource).ConfigureAwait(true);

            Assert.DoesNotContain(found, d => d.Id is "UGG3004" or "UGG3106");
        }

        [Fact]
        public async Task AnOverrideWhereNothingIsFoundIsStaleAsync() =>
            Assert.Single(await RunAsync(NothingThereSource).ConfigureAwait(true), d => d.Id is "UGG3004");

        [Fact]
        public async Task ACallInAFinallyIsNotPassedOverAsync() =>
            Assert.Empty(await EarlyReturnsAsync(FinallySource).ConfigureAwait(true));

        [Fact]
        public async Task ACallAfterTheIfInATryIsPassedOverAsync() =>
            Assert.Single(await EarlyReturnsAsync(AfterTheIfSource).ConfigureAwait(true));

        [Fact]
        public async Task ADisposeUsedThroughUsingIsNotATestMethodAsync() =>
            Assert.Empty(await EarlyReturnsAsync(DisposeSource).ConfigureAwait(true));

        [Fact]
        public async Task ADisposeOfNoInterfaceThatNothingUsesIsReportedAsync() =>
            Assert.Single(await EarlyReturnsAsync(PlainDisposeSource).ConfigureAwait(true));

        [Fact]
        public async Task AnAddUsedThroughACollectionInitializerIsNotATestMethodAsync() =>
            Assert.Empty(await EarlyReturnsAsync(InitializerAddSource).ConfigureAwait(true));

        [Fact]
        public async Task AnAddThatNothingUsesIsReportedAsync() =>
            Assert.Single(await EarlyReturnsAsync(UnusedAddSource).ConfigureAwait(true));

        [Fact]
        public async Task AnOverridingMethodIsNotATestMethodAsync() =>
            Assert.Empty(await EarlyReturnsAsync(OverrideSource).ConfigureAwait(true));

        [Fact]
        public async Task AMethodThatOverridesNothingIsReportedAsync() =>
            Assert.Single(await EarlyReturnsAsync(NoOverrideSource).ConfigureAwait(true));

        private static Task<ImmutableArray<Diagnostic>> RunAsync(string source) =>
            AnalyzerHarness.RunAsync(new HarnessOptions { IsTestProject = true }, null, source);

        private static async Task<ImmutableArray<Diagnostic>> EarlyReturnsAsync(string source)
        {
            var all = await RunAsync(source).ConfigureAwait(false);
            return all.Where(d => d.GetMessage(CultureInfo.InvariantCulture).StartsWith(ReturnStart, StringComparison.Ordinal)).ToImmutableArray();
        }
    }
}
