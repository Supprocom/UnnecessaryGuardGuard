using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    public sealed class DynamicDispatchTests
    {
        private static Task CheckAsync(string body) => AnalyzerHarness.VerifyAsync(TypingSources.Preamble + body);

        [Fact]
        public async Task EveryFormOfDynamicIsFlagged()
        {
            await CheckAsync("""
                class Dispatch
                {
                    class Target
                    {
                        public Target(object value) { }
                    }

                    static void Parameter({|UGG4001:dynamic|} value) { }

                    static void Call({|UGG4001:dynamic|} value) { {|UGG4001:value.Run()|}; }

                    static void Member({|UGG4001:dynamic|} value) { var name = {|UGG4001:value.Name|}; }

                    static void Index({|UGG4001:dynamic|} value) { var item = {|UGG4001:value[0]|}; }

                    static void Create({|UGG4001:dynamic|} value) { var target = {|UGG4001:new Target(value)|}; }

                    static void Cast(string text) { var value = {|UGG4001:({|UGG4001:dynamic|})text|}; }

                    static void Convert() { Parameter({|UGG4001:5|}); }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ExpandoObjectAndDynamicMetaObjectProvidersAreFlagged()
        {
            await CheckAsync("""
                class Bag : DynamicObject
                {
                }

                class Objects
                {
                    static object Make()
                    {
                        var expando = {|UGG4001:new ExpandoObject()|};
                        return {|UGG4001:expando|};
                    }

                    static object NewBag() => {|UGG4001:new Bag()|};

                    static void Unused(ExpandoObject expando) { }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ReflectionThatPicksCodeAtRunTimeIsFlagged()
        {
            await CheckAsync("""
                class Reflect
                {
                    static void Run(MethodInfo method, ConstructorInfo constructor, PropertyInfo property, FieldInfo field, Delegate callback, Type type, Assembly assembly, object target)
                    {
                        object? invoked = {|UGG4001:method.Invoke(target, null)|};
                        object? created = {|UGG4001:constructor.Invoke(null)|};
                        object? read = {|UGG4001:property.GetValue(target)|};
                        {|UGG4001:field.SetValue(target, 1)|};
                        object? dynamicInvoked = {|UGG4001:callback.DynamicInvoke()|};
                        object? member = {|UGG4001:type.InvokeMember("Run", BindingFlags.InvokeMethod, null, target, null)|};
                        object? instance = {|UGG4001:Activator.CreateInstance(type)|};
                        Type? byName = {|UGG4001:Type.GetType("System.String")|};
                        Type? inAssembly = {|UGG4001:assembly.GetType("X")|};
                        MethodInfo? methodByName = {|UGG4001:type.GetMethod("Run")|};
                        PropertyInfo? propertyByName = {|UGG4001:type.GetProperty("P")|};
                        FieldInfo? fieldByName = {|UGG4001:type.GetField("F")|};
                        MemberInfo[] membersByName = {|UGG4001:type.GetMember("M")|};
                        EventInfo? eventByName = {|UGG4001:type.GetEvent("E")|};
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ReflectionEmitIsFlagged()
        {
            await CheckAsync("""
                class Emit
                {
                    static void Run(System.Reflection.Emit.ILGenerator generator)
                    {
                        {|UGG4001:generator.Emit({|UGG4001:System.Reflection.Emit.OpCodes.Nop|})|};
                    }
                }
                """).ConfigureAwait(true);
        }

        // A namespace System.Reflection.Emit the code declares itself is not the framework's: nothing in it is flagged (twin of ReflectionEmitIsFlagged).
        [Fact]
        public async Task UserDeclaredReflectionEmitLookalikeIsNotFlagged()
        {
            await CheckAsync("""
                class EmitLookalike
                {
                    static void Run(System.Reflection.Emit.Generator generator)
                    {
                        generator.Emit(1);
                    }
                }

                namespace System.Reflection.Emit
                {
                    public sealed class Generator
                    {
                        public void Emit(int code) { }
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task TypedReflectionIsNotFlagged()
        {
            await CheckAsync("""
                class Typed
                {
                    static object Make() => Activator.CreateInstance<Typed>();

                    static int Count(Type type) => type.GetMethods().Length + type.GetProperties().Length;

                    static string Name(Typed value) => value.GetType().Name;
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task DynamicInsideABoundaryIsStillFlagged()
        {
            await CheckAsync("""
                class Inside
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    static void Run({|UGG4001:dynamic|} value) { {|UGG4001:value.Go()|}; }
                }
                """).ConfigureAwait(true);
        }
    }
}
