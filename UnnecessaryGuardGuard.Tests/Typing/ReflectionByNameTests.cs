using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    /// <summary>UGG4001 is not reported on reflection by name inside a boundary when every lookup that can fail is refused with a throw.</summary>
    public sealed class ReflectionByNameTests
    {
        private static Task CheckAsync(string body) => AnalyzerHarness.VerifyAsync(TypingSources.Preamble + body);

        [Fact]
        public async Task RefusedLookupsInABoundaryAreNotReported()
        {
            await CheckAsync("""
                class Target
                {
                    public static int Run() => 1;
                    public static int P => 2;
                }

                class Refused
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? Coalesce(string name)
                    {
                        var type = Type.GetType(name) ?? throw new TypeLoadException(name);
                        return Activator.CreateInstance(type);
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? NullTest()
                    {
                        var method = typeof(Target).GetMethod("Run");
                        if (method is null)
                        {
                            throw new MissingMethodException("Run");
                        }

                        return method.Invoke(null, null);
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? Helper()
                    {
                        var property = typeof(Target).GetProperty("P");
                        ArgumentNullException.ThrowIfNull(property);
                        return property.GetValue(null);
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static Type? ThrowOnError(string name) => Type.GetType(name, true);

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? Inline() => (typeof(Target).GetMethod("Run") ?? throw new MissingMethodException("Run")).Invoke(null, null);
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ALookupThatIsNotRefusedKeepsEveryReflectionCallOfTheMethod()
        {
            await CheckAsync("""
                class Target
                {
                    public static int Run() => 1;
                    public static int P => 2;
                }

                class Unrefused
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? Conditional()
                    {
                        var method = {|UGG4001:typeof(Target).GetMethod("Run")|};
                        return method?{|UGG4001:.Invoke(null, null)|};
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? OneOfTwo()
                    {
                        var first = {|UGG4001:typeof(Target).GetMethod("Run")|} ?? throw new MissingMethodException("Run");
                        var second = {|UGG4001:typeof(Target).GetProperty("P")|};
                        return {|UGG4001:first.Invoke(null, null)|};
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? LogsInsteadOfThrowing()
                    {
                        var method = {|UGG4001:typeof(Target).GetMethod("Run")|};
                        if (method is null)
                        {
                            Console.WriteLine("no Run");
                            return null;
                        }

                        return {|UGG4001:method.Invoke(null, null)|};
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? UsedBeforeTheCheck()
                    {
                        var method = {|UGG4001:typeof(Target).GetMethod("Run")|};
                        var shown = method;
                        if (method is null)
                        {
                            throw new MissingMethodException("Run");
                        }

                        return {|UGG4001:method.Invoke(null, null)|};
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static MemberInfo[] Members() => {|UGG4001:typeof(Target).GetMember("Run")|};
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ADispatchNotTiedToAnyLookupByNameIsStillReported()
        {
            await CheckAsync("""
                class Target
                {
                    public static int Run() => 1;
                }

                class Untied
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    static object? Parameter(MethodInfo method)
                    {
                        var checkedMethod = typeof(Target).GetMethod("Run") ?? throw new MissingMethodException("Run");
                        return {|UGG4001:method.Invoke(null, null)|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task TheSameCodeOutsideABoundaryIsReported()
        {
            await CheckAsync("""
                class Outside
                {
                    static object? Coalesce(string name)
                    {
                        var type = {|UGG4001:Type.GetType(name)|} ?? throw new TypeLoadException(name);
                        return {|UGG4001:Activator.CreateInstance(type)|};
                    }
                }
                """).ConfigureAwait(true);
        }
    }
}
