using System.Threading.Tasks;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Guards.GuardTestSupport;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Spec 2.1, "Memoization": a lookup that stores its miss under the same key is no validity test.</summary>
    public sealed class MemoizationTests
    {
        private const string Fields = """
            private readonly Dictionary<int, string> _cache = new();
            private readonly Dictionary<int, string> _other = new();
            private static string Compute(int key) => key.ToString(System.Globalization.CultureInfo.InvariantCulture);
            """;

        private static Task VerifyWithFieldsAsync(string members) => VerifyAsync(Fields + "\n" + members);

        [Fact]
        public Task HitReturnsAndMissStoresByIndexerIsMemoizationAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                if (_cache.TryGetValue(key, out var value)) return value;
                value = Compute(key);
                _cache[key] = value;
                return value;
            }
            """);

        [Fact]
        public Task NegatedLookupWithStoreByAddIsMemoizationAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                if (!_cache.TryGetValue(key, out var value))
                {
                    value = Compute(key);
                    _cache.Add(key, value);
                }

                return value;
            }
            """);

        [Fact]
        public Task ElseBranchStoreByTryAddIsMemoizationAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                string result;
                if (_cache.TryGetValue(key, out var value))
                {
                    result = value;
                }
                else
                {
                    result = Compute(key);
                    _cache.TryAdd(key, result);
                }

                return result;
            }
            """);

        [Fact]
        public Task MissThatSetsAFallbackIsStillAGuardAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                {|UGG3103:if (!_cache.TryGetValue(key, out var value))|} value = "none";
                return value;
            }
            """);

        [Fact]
        public Task MissThatReturnsIsStillAGuardAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                {|UGG3103:if (!_cache.TryGetValue(key, out var value))|} return "";
                return value;
            }
            """);

        [Fact]
        public Task MissThatThrowsIsStillAGuardAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                {|UGG3101:if (!_cache.TryGetValue(key, out var value))|} throw new InvalidOperationException();
                return value;
            }
            """);

        [Fact]
        public Task TryParseIsStillAGuardAsync() => VerifyWithFieldsAsync("""
            public int M(string text)
            {
                {|UGG3101:if (!int.TryParse(text, out var number))|} throw new InvalidOperationException();
                return number;
            }
            """);

        [Fact]
        public Task StoreUnderADifferentKeyIsStillAGuardAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                {|UGG3103:if (_cache.TryGetValue(key, out var value))|} return value;
                value = Compute(key);
                _cache[key + 1] = value;
                return value;
            }
            """);

        [Fact]
        public Task StoreIntoADifferentCollectionIsStillAGuardAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                {|UGG3103:if (_cache.TryGetValue(key, out var value))|} return value;
                value = Compute(key);
                _other[key] = value;
                return value;
            }
            """);

        [Fact]
        public Task HitThatDoesNotUseTheValueIsStillAGuardAsync() => VerifyWithFieldsAsync("""
            public string M(int key)
            {
                {|UGG3103:if (_cache.TryGetValue(key, out _))|} return "hit";
                _cache[key] = Compute(key);
                return "miss";
            }
            """);
    }
}
