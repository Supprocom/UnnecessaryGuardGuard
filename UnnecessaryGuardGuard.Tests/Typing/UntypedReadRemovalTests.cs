using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    /// <summary>UGG4002 is not reported on a write into a document, nor on a checked read whose failing side is traced.</summary>
    public sealed class UntypedReadRemovalTests
    {
        private static Task CheckAsync(string body) => AnalyzerHarness.VerifyAsync(TypingSources.Preamble + body);

        [Fact]
        public async Task WritesIntoADocumentAreNotReads()
        {
            await CheckAsync("""
                class Writing
                {
                    static void Set(JsonNode node) { node["a"] = 1; }
                    static JsonObject Initialized() => new JsonObject { ["a"] = 1, ["b"] = "x" };
                    static JsonArray Collection() => new JsonArray { 1, 2 };
                    static void Append(JsonObject obj, JsonArray array) { obj.Add("a", 1); array.Add(2); }
                    static string Out(JsonNode node) => node.ToJsonString();
                    static void Xml(XElement element) { element.Add(new XElement("a")); }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ReadsNextToWritesAreStillReads()
        {
            await CheckAsync("""
                class Reading
                {
                    static JsonNode? Get(JsonNode node) => {|UGG4002:node["a"]|};
                    static void Compound(JsonNode node) { {|UGG4002:node["a"]|} ??= 1; }
                    static string? Chained(JsonNode node) => {|UGG4002:node["a"]|}?.ToJsonString();
                    static void Copy(JsonNode from, JsonNode to) { to["a"] = {|UGG4002:from["a"]|}; }
                    static string Value(XElement element) => {|UGG4002:element.Value|};
                    static void ByIndexer(JsonObject obj) { var value = {|UGG4002:obj["a"]|}; }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ACheckedReadWhoseFailingSideIsTracedIsNotReported()
        {
            await CheckAsync("""
                class Checked
                {
                    static int Pattern(object o)
                    {
                        if (o is not int i) throw new ArgumentException("not an int");
                        return i;
                    }

                    static int Later(object o)
                    {
                        if (o is int i)
                        {
                            return i;
                        }

                        throw new ArgumentException("not an int");
                    }

                    static int Else(object o)
                    {
                        if (o is int i)
                        {
                            return i;
                        }
                        else
                        {
                            throw new ArgumentException("not an int");
                        }
                    }

                    static int Ternary(object o) => o is int i ? i : throw new ArgumentException("not an int");

                    static int Logged(object o)
                    {
                        if (o is not int i)
                        {
                            Console.WriteLine("not an int");
                            return 0;
                        }

                        return i;
                    }

                    static int Try(JsonElement element)
                    {
                        if (!element.TryGetProperty("a", out _)) throw new InvalidOperationException("no a");
                        return 1;
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static int InsideABoundary(object o)
                    {
                        if (o is not int i) throw new ArgumentException("not an int");
                        return i;
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ACheckedReadWhoseFailingSideIsTracelessOrUnknownIsReported()
        {
            await CheckAsync("""
                class Unchecked
                {
                    static int Quiet(object o)
                    {
                        {|UGG3103:if ({|UGG4002:o is not int i|})|} { return 0; }
                        return i;
                    }

                    static int QuietAfter(object o)
                    {
                        {|UGG3103:if ({|UGG4002:o is int i|})|} { return i; }
                        return -1;
                    }

                    static bool Stored(object o) { var ok = {|UGG4002:o is int|}; return ok; }

                    static int Unknown(object o)
                    {
                        if ({|UGG4002:o is int i|} && i > 0) throw new ArgumentException("positive int");
                        return 0;
                    }

                    static int TypeTest(object o)
                    {
                        if ({|UGG4002:o is string|}) throw new ArgumentException("a string");
                        return 0;
                    }

                    static int Different(bool flag, object p)
                    {
                        if (flag) { if ({|UGG4002:p is int i|}) { return i; } }
                        return 0;
                    }

                    static int TryQuiet(JsonElement element)
                    {
                        {|UGG3103:if (!{|UGG4002:element.TryGetProperty("a", out _)|})|} { return 0; }
                        return 1;
                    }

                    static int Bytes(byte[] bytes)
                    {
                        if (!{|UGG4002:BinaryPrimitives.TryReadInt32LittleEndian(bytes, out var value)|}) throw new ArgumentException("short");
                        return value;
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ACheckedReadWhoseFailingSideReturnsFalseOrNullIsTracelessAndReported()
        {
            await CheckAsync("""
                class Rejecting
                {
                    static bool RejectFalseIsTraceless(object o)
                    {
                        {|UGG3102:if ({|UGG4002:o is not int _|})|} { return false; }
                        return true;
                    }

                    static int? RejectNullIsTraceless(object o)
                    {
                        {|UGG3102:if ({|UGG4002:o is not int i|})|} { return null; }
                        return i;
                    }
                }
                """).ConfigureAwait(true);
        }
    }
}
