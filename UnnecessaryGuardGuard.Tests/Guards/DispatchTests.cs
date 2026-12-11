using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Spec 2.1, "Dispatch is not a guard; ending early is".</summary>
    public sealed class DispatchTests
    {
        private const string Types = """
            public abstract class Animal { }
            public class Dog : Animal { public Kind Kind; }
            public class Cat : Animal { }
            public enum Kind { Small, Big }
            public sealed class Leaf { }
            public sealed class Stone { }
            """;

        private static Task VerifyWithTypesAsync(string members) => VerifyAsync(members + "\n" + Types);

        // Not flagged: every outcome handles the value.

        [Fact]
        public Task ChainWhereEveryArmWorksIsDispatchAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                if (a is Dog) Use();
                else if (a is Cat) Use();
                else Use();
            }
            """);

        [Fact]
        public Task ChainWithoutAnElseGoesOnToOtherWorkAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                if (a is Dog d) { Use(); }
                else if (a is Cat c) { Use(); }
                Use();
            }
            """);

        [Fact]
        public Task NotMatchedCaseThatContinuesWithOtherWorkIsDispatchAsync() => VerifyWithTypesAsync("""
            public void M(List<Animal> animals)
            {
                foreach (var a in animals)
                {
                    if (a is Dog d) { Use(); }
                    Use();
                }
            }
            """);

        [Fact]
        public Task TypeSwitchWhereEveryArmWorksIsDispatchAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                switch (a)
                {
                    case Dog d: Use(); break;
                    case Cat c: Use(); break;
                    default: Use(); break;
                }
            }
            """);

        [Fact]
        public Task TypeSwitchWithoutADefaultOverAnOpenHierarchyIsASkipAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                {|UGG3105:switch (a)|}
                {
                    case Dog d: Use(); break;
                    case Cat c: Use(); break;
                }
            }
            """);

        [Fact]
        public Task TypeSwitchExpressionWithAFallbackArmIsAReplaceAsync() => VerifyWithTypesAsync("""
            public int M(Animal a) => a switch { Dog d => 1, Cat c => 2, {|UGG3103:_ => 3|} };
            """);

        // Flagged: ending early, or refusing.

        [Fact]
        public Task IsNotTThenReturnIsASkipGuardAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                {|UGG3105:if (a is not Dog)|} return;
                Use();
            }
            """);

        [Fact]
        public Task AsFollowedByANullTestAndContinueIsASkipGuardAsync() => VerifyWithTypesAsync("""
            public void M(List<Animal> animals)
            {
                foreach (var a in animals)
                {
                    var d = a as Dog;
                    {|UGG3105:if (d == null)|} continue;
                    Use();
                }
            }
            """);

        [Fact]
        public Task TypeSwitchWithAnEmptyDefaultIsASkipGuardAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                switch (a)
                {
                    case Dog d: Use(); break;
                    case Cat c: Use(); break;
                    {|UGG3105:default:|} break;
                }
            }
            """);

        [Fact]
        public Task TypeSwitchWithADefaultThatReturnsIsASkipGuardAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                switch (a)
                {
                    case Dog d: Use(); break;
                    {|UGG3105:default:|} return;
                }
            }
            """);

        [Fact]
        public Task TypeSwitchExpressionWithAThrowingDefaultIsAGuardAsync() => VerifyWithTypesAsync("""
            public int M(Animal a) => a switch { Dog d => 1, Cat c => 2, {|UGG3101:_ => throw new InvalidOperationException()|} };
            """);

        [Fact]
        public Task ChainEndingInElseReturnIsASkipGuardAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                if (a is Dog) Use();
                else {|UGG3105:if (a is Cat)|} Use();
                else return;
            }
            """);

        [Fact]
        public Task ChainEndingInAnEmptyElseIsASkipGuardAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                {|UGG3105:if (a is Dog d)|} { Use(); }
                else { }
            }
            """);

        [Fact]
        public Task TypeTestWhoseFailureThrowsIsARefusalAsync() => VerifyWithTypesAsync("""
            public void M(Animal a)
            {
                {|UGG3101:if (a is not Dog)|} throw new InvalidOperationException();
                Use();
            }
            """);

        [Fact]
        public Task TypeTestThatReturnsFalseIsARejectAsync() => VerifyWithTypesAsync("""
            public bool TryM(Animal a)
            {
                {|UGG3102:if (a is not Dog)|} return false;
                return true;
            }
            """);

        // Unchanged rules.

        [Fact]
        public Task CarrierTypeTestStaysUnderClassFourAsync() => VerifyWithTypesAsync("""
            public void M(object? o)
            {
                {|UGG3105:if ({|UGG4002:o is not string|})|} return;
            }
            """);

        [Fact]
        public Task IsNullStaysANullTestAsync() => VerifyWithTypesAsync("""
            public void M(Animal? a)
            {
                {|UGG3105:if (a is null)|} return;
            }
            """);

        [Fact]
        public Task IsNotNullStaysANullTestAsync() => VerifyWithTypesAsync("""
            public void M(Animal? a)
            {
                {|UGG3105:if (a is not null)|} return;
                return;
            }
            """);

        [Fact]
        public Task IsEmptyPropertyPatternStaysANullTestAsync() => VerifyWithTypesAsync("""
            public void M(Animal? a)
            {
                {|UGG3105:if (a is not { })|} return;
            }
            """);

        [Fact]
        public Task LengthPartOfAPropertyPatternStaysAValidityTestAsync() => VerifyWithTypesAsync("""
            public void M(string s)
            {
                {|UGG3105:if (s is not string { Length: > 0 })|} return;
            }
            """);

        [Fact]
        public Task StaticallyKnownTypeTestIsReportedByClassOneAsync() => VerifyWithTypesAsync("""
            public void M(string s)
            {
                {|UGG3105:if ({|UGG1001:s is not string|})|} return;
                Use();
            }
            """);

        [Fact]
        public Task SealedUnrelatedTypeTestIsReportedByClassOneAsync() => VerifyWithTypesAsync("""
            public void M(Leaf leaf)
            {
                {|UGG3105:if ({|UGG1001:leaf is not Leaf|})|} return;
                Use();
            }
            """);
    }
}
