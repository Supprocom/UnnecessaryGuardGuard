using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Typing
{
    public sealed class UntypedReadTests
    {
        private static Task CheckAsync(string body) => AnalyzerHarness.VerifyAsync(TypingSources.Preamble + body);

        [Fact]
        public async Task ObjectLikeValueReadsAreFlagged()
        {
            await CheckAsync("""
                class Reader
                {
                    static int Unbox(object payload) => {|UGG4002:(int)payload|};
                    static string? Safe(object payload) => {|UGG4002:payload as string|};
                    static bool IsText(object payload) => {|UGG4002:payload is string|};
                    static bool IsNull(object payload) => {|UGG4002:payload is null|};

                    static bool Pattern(object payload) => {|UGG4002:payload is int i|} && i > 0;

                    static int Switch(object payload)
                    {
                        switch ({|UGG4002:payload|})
                        {
                            case int i:
                                return i;
                            {|UGG3103:default:|}
                                return 0;
                        }
                    }

                    static int SwitchExpression(object payload) => {|UGG4002:payload|} switch { int i => i, {|UGG3103:_ => 0|} };

                    static Type TypeOf(object payload) => {|UGG4002:payload.GetType()|};

                    static string? Text(object payload) => {|UGG4002:payload.ToString()|};
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task EveryObjectLikeCarrierIsRead()
        {
            await CheckAsync("""
                class Carriers
                {
                    static int[] ToInts(Array array) => {|UGG4002:(int[])array|};
                    static Action ToAction(Delegate callback) => {|UGG4002:(Action)callback|};
                    static string? EnumText(Enum value) => {|UGG4002:value.ToString()|};
                    static int FromValueType(ValueType value) => {|UGG4002:(int)value|};
                    static string? FromList(ArrayList list) => {|UGG4002:(string?)list[0]|};
                    static IList FromEnumerable(IEnumerable items) => {|UGG4002:(IList)items|};
                    static IDictionary FromHashtable(Hashtable table) => table;
                    static ICollection FromList(IList list) => list;
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ForeachThatConvertsUntypedElementsIsFlagged()
        {
            await CheckAsync("""
                class Loops
                {
                    static void Typed(ArrayList list)
                    {
                        foreach (string item in {|UGG4002:list|})
                        {
                            Console.WriteLine(item);
                        }
                    }

                    static void Untyped(ArrayList list)
                    {
                        foreach (var item in list)
                        {
                            Console.WriteLine(item);
                        }
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task AnyMemberAccessOnDocumentCarriersIsFlagged()
        {
            await CheckAsync("""
                class Documents
                {
                    static int Count(JsonElement element) => {|UGG4002:element.GetArrayLength()|};
                    static JsonValueKind Kind(JsonElement element) => {|UGG4002:element.ValueKind|};
                    static JsonElement Root(JsonDocument document) => {|UGG4002:document.RootElement|};
                    static JsonNode? Child(JsonNode node) => {|UGG4002:node["a"]|};
                    static bool Advance(ref Utf8JsonReader reader) => {|UGG4002:reader.Read()|};
                    static string Inner(XmlNode node) => {|UGG4002:node.InnerText|};
                    static string Text(XElement element) => {|UGG4002:element.Value|};
                    static string Chained(JsonElement element) => {|UGG4002:{|UGG4002:element.GetProperty("a")|}.GetRawText()|};
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task YamlNodesAreDocumentCarriers()
        {
            var yaml = InMemoryLibrary.Build("YamlDotNet", """
                namespace YamlDotNet.RepresentationModel
                {
                    public abstract class YamlNode
                    {
                        public string Anchor => string.Empty;
                    }

                    public sealed class YamlScalarNode : YamlNode
                    {
                    }
                }
                """);
            var options = new HarnessOptions { ExtraReferences = new[] { yaml } };
            await AnalyzerHarness.VerifyAsync(TypingSources.Preamble + """
                class Yaml
                {
                    static string Anchor(YamlDotNet.RepresentationModel.YamlScalarNode node) => {|UGG4002:node.Anchor|};
                }
                """, options).ConfigureAwait(true);
        }

        [Fact]
        public async Task CarryingIsNotReading()
        {
            await CheckAsync("""
                class Carrying
                {
                    private object? _stored;
                    private static readonly object Gate = new object();

                    static object Pass(object value) => value;
                    void Store(object value) { _stored = value; }
                    static void Take(object value) { }
                    static void Forward(object value) { Take(value); }
                    static bool Same(object left, object right) => ReferenceEquals(left, right);
                    static bool Equal(object left, object right) => left == right;
                    static void Locked(object value) { lock (value) { } }
                    static bool EqualsCall(object left, object right) => left.Equals(right);
                    static int Hash(object value) => value.GetHashCode();
                    static string Format(int number) => string.Format("{0}", number);
                    static void Log(string text) { Console.WriteLine((object)text); }
                    static T Generic<T>(T value) => value;
                    static JsonElement PassJson(JsonElement element) => element;
                    static void SendJson(JsonElement element) { Take(element); }
                    static JsonDocument Parse(string text) => JsonDocument.Parse(text);
                    static void Boxed() { object boxed = 5; Take(boxed); }
                    static object Gated() { lock (Gate) { return Gate; } }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task BytesReadAsStructuredValuesAreFlagged()
        {
            await CheckAsync("""
                unsafe class Bytes
                {
                    static int Read(ReadOnlySpan<byte> bytes) => {|UGG4002:MemoryMarshal.Read<int>(bytes)|};
                    static ReadOnlySpan<int> Cast(ReadOnlySpan<byte> bytes) => {|UGG4002:MemoryMarshal.Cast<byte, int>(bytes)|};
                    static ref int AsRef(Span<byte> bytes) => ref {|UGG4002:MemoryMarshal.AsRef<int>(bytes)|};
                    static int Unaligned(byte[] bytes) => {|UGG4002:Unsafe.ReadUnaligned<int>(ref bytes[0])|};
                    static int ReadPointer(void* pointer) => {|UGG4002:Unsafe.Read<int>(pointer)|};
                    static int Convert(byte[] bytes) => {|UGG4002:BitConverter.ToInt32(bytes, 0)|};
                    static int Primitive(ReadOnlySpan<byte> bytes) => {|UGG4002:BinaryPrimitives.ReadInt32LittleEndian(bytes)|};
                    static int Reader(BinaryReader reader) => {|UGG4002:reader.ReadInt32()|};
                    static object? Structure(IntPtr pointer) => {|UGG4002:Marshal.PtrToStructure(pointer, typeof(int))|};
                    static uint Reinterpret(ref int value) => {|UGG4002:Unsafe.As<int, uint>(ref value)|};
                    static ReadOnlySpan<uint> CastTyped(ReadOnlySpan<int> values) => {|UGG4002:MemoryMarshal.Cast<int, uint>(values)|};
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task MemoryReinterpretationIsFlagged()
        {
            await CheckAsync("""
                unsafe class Pointers
                {
                    static int* FromBytePointer(byte* pointer) => {|UGG4002:(int*)pointer|};
                    static int* FromVoidPointer(void* pointer) => {|UGG4002:(int*)pointer|};
                    static long* Different(int* pointer) => {|UGG4002:(long*)pointer|};
                    static int* FromNative(nint address) => {|UGG4002:(int*)address|};
                    static int* FromIntPtr(IntPtr address) => {|UGG4002:(int*)address|};
                    static Span<int> SpanOf(void* pointer) => {|UGG4002:new Span<int>(pointer, 4)|};
                    static ReadOnlySpan<int> ReadOnlySpanOf(void* pointer) => {|UGG4002:new ReadOnlySpan<int>(pointer, 4)|};
                    static ref int AsRef(void* pointer) => ref {|UGG4002:Unsafe.AsRef<int>(pointer)|};
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task TypedDataWrittenOutAsBytesIsNotFlagged()
        {
            await CheckAsync("""
                unsafe class Writing
                {
                    static ReadOnlySpan<byte> AsBytes(ReadOnlySpan<int> values) => MemoryMarshal.AsBytes(values);
                    static Span<byte> CastToBytes(Span<int> values) => MemoryMarshal.Cast<int, byte>(values);
                    static ReadOnlySpan<int> SameType(ReadOnlySpan<int> values) => MemoryMarshal.Cast<int, int>(values);
                    static byte[] GetBytes(int value) => BitConverter.GetBytes(value);
                    static byte One(BinaryReader reader) => reader.ReadByte();
                    static byte[] Many(BinaryReader reader) => reader.ReadBytes(4);
                    static ref int Same(ref int value) => ref Unsafe.As<int, int>(ref value);
                    static void ToVoid(int* pointer) { void* untyped = (void*)pointer; }
                    static void ToByte(int* pointer) { byte* bytes = (byte*)pointer; }
                    static void ToSame(int* pointer) { int* same = (int*)pointer; }
                    static void BytesFromVoid(void* pointer) { byte* bytes = (byte*)pointer; }
                    static void BytesFromNative(nint address) { byte* bytes = (byte*)address; }
                    static void BytesFromIntPtr(IntPtr address) { byte* bytes = (byte*)address; }
                    static Span<byte> SpanOfBytes(void* pointer) => new Span<byte>(pointer, 4);
                    static ReadOnlySpan<byte> ReadOnlySpanOfBytes(void* pointer) => new ReadOnlySpan<byte>(pointer, 4);
                    static string Hex(byte[] bytes) => BitConverter.ToString(bytes);
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task BytesMadeOnTheSpotFromATypedValueOfTheSameWidthAreNotFlagged()
        {
            // No outside input: BitConverter.GetBytes(x) is exactly the bytes of x, and every bit pattern of that width is a value of the type read.
            await CheckAsync("""
                class OwnBits
                {
                    static int FloatBits(float value) => BitConverter.ToInt32(BitConverter.GetBytes(value), 0);
                    static float BitsFloat(int bits) => BitConverter.ToSingle(BitConverter.GetBytes(bits), 0);
                    static long DoubleBits(double value) => BitConverter.ToInt64(BitConverter.GetBytes(value));
                    static ushort CharBits(char value) => BitConverter.ToUInt16(BitConverter.GetBytes(value), 0);
                    static bool Flag(bool value) => BitConverter.ToBoolean(BitConverter.GetBytes(value), 0);
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task BytesNotMadeFromATypedValueOfTheSameWidthAreFlagged()
        {
            await CheckAsync("""
                class NotOwnBits
                {
                    static byte[] Stored(float value) => BitConverter.GetBytes(value);
                    static int FromLocal(float value) { var bytes = BitConverter.GetBytes(value); return {|UGG4002:BitConverter.ToInt32(bytes, 0)|}; }
                    static int FromParameter(byte[] bytes) => {|UGG4002:BitConverter.ToInt32(bytes, 0)|};
                    static long WiderThanWritten(float value) => {|UGG4002:BitConverter.ToInt64(BitConverter.GetBytes(value), 0)|};
                    static int NarrowerThanWritten(double value) => {|UGG4002:BitConverter.ToInt32(BitConverter.GetBytes(value), 0)|};
                    static int FromAnOffset(float value, int offset) => {|UGG4002:BitConverter.ToInt32(BitConverter.GetBytes(value), offset)|};
                    static int FromOffsetOne(double value) => {|UGG4002:BitConverter.ToInt32(BitConverter.GetBytes(value), 1)|};
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ReadsInsideABoundaryAreNotFlagged()
        {
            await CheckAsync("""
                unsafe class Boundaries
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    static int Unbox(object payload) => (int)payload;

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static string? Text(object payload)
                    {
                        Func<string?> lambda = () => payload.ToString();
                        return lambda();
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static int Json(JsonElement element)
                    {
                        int Local() => element.GetInt32();
                        return Local();
                    }

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static int Bytes(byte[] bytes) => BitConverter.ToInt32(bytes, 0);

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static int* Pointer(byte* pointer) => (int*)pointer;

                    [UnnecessaryGuardGuard.GuardBoundary]
                    static bool IsText(object payload) => payload is string;
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task TheSameReadsOutsideABoundaryAreFlagged()
        {
            await CheckAsync("""
                class Outside
                {
                    [UnnecessaryGuardGuard.GuardBoundary]
                    static int Inside(object payload) => (int)payload;

                    static int Beside(object payload) => {|UGG4002:(int)payload|};
                }
                """).ConfigureAwait(true);
        }
    }
}
