using System;
using System.Linq;
using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;
using static UnnecessaryGuardGuard.Tests.Limits.LimitsTestSupport;

namespace UnnecessaryGuardGuard.Tests.Limits
{
    /// <summary>UGG7001 and UGG7002: the literal forms (20.4), the fixed shapes that are not limits (20.3), one cause and one error.</summary>
    public sealed class LiteralBoundTests
    {
        [Theory]
        [InlineData("var r = seq.Take({|UGG7001:512 * 1024|});")]
        [InlineData("var r = seq.Take({|UGG7001:1 << 20|});")]
        [InlineData("var r = seq.Take((int){|UGG7001:Sizes.Big|});")]
        [InlineData("var r = seq.Take({|UGG7001:Cap|});")]
        [InlineData("cts.CancelAfter({|UGG7001:TimeSpan.FromSeconds(120)|});")]
        [InlineData("cts.CancelAfter({|UGG7001:new TimeSpan(0, 2, 0)|});")]
        [InlineData("cts.CancelAfter({|UGG7001:Timeout|});")]
        [InlineData("var k = {|UGG7001:16|}; var r = seq.Take(k);")]
        [InlineData("var k = {|UGG7001:16|}; var j = k; var r = seq.Take(j);")]
        [InlineData("var k = {|UGG7001:16|}; k = 32; var r = seq.Take(k);")]
        [InlineData("var k = 16; var j = {|UGG7001:k * 2|}; var r = seq.Take(j);")]
        public Task LiteralFormsAreFlaggedAsync(string statement) => VerifyAsync("""
            private static readonly int Cap = 8;
            private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

            """ + Method(statement));

        [Fact]
        public Task AConstantPassedToTakeIsAFindingAtTheDefinitionOnlyAsync() => VerifyAsync("""
            private const int {|UGG7001:Kb|} = 4;

            """ + Method("var r = seq.Take(Kb);"));

        [Theory]
        [InlineData("var r = seq.Take(seq.Count() / {|UGG7001:2|});")]
        [InlineData("var r = seq.Take(seq.Count() - {|UGG7001:5|});")]
        [InlineData("var r = seq.Take(seq.Count() / {|UGG7001:7|});")]
        public Task ACoefficientOrOffsetOfANonLiteralBoundIsAFindingAsync(string statement) => VerifyAsync("""
            private static readonly int Cores = Environment.ProcessorCount;

            """ + Method(statement));

        // Overwatch 19 Dec: a literal inside a bound stays a Warning, whatever the other operand is; a bound written only from named operands has no use-site finding, and
        // the finding is the definition of each literal-valued constant that is a factor of it.
        [Theory]
        [InlineData("var r = seq.Take(int.MaxValue / {|UGG7001:2|});")]
        [InlineData("var r = seq.Take(int.MaxValue - {|UGG7001:1|});")]
        [InlineData("long w = seq.Count(); long? r = w >= 0 && w <= long.MaxValue / {|UGG7001:1024|} ? w * 1024 : null;")]
        public Task ALiteralInsideABoundStaysAFindingAsync(string statement) => VerifyAsync("""
            private static readonly int Cores = Environment.ProcessorCount;

            """ + Method(statement));

        // Overwatch 21 Dec: a composite bound that contains a literal-valued constant is reported once, at the definition of each such constant (a Warning, L1a); the use has no row.
        [Fact]
        public Task AQuotientOfAMaxAndAConstantIsAFindingAtTheDefinitionOnlyAsync() => VerifyAsync("""
            private const int {|UGG7001:Bytes|} = 12;

            """ + Method("var r = seq.Take(int.MaxValue / Bytes);"));

        [Fact]
        public Task AStackallocSizeOfTwoConstantsIsAFindingAtEachDefinitionOnlyAsync() => VerifyAsync("""
            private const int {|UGG7001:Faces|} = 6;
            private const int {|UGG7001:Bytes|} = 12;

            """ + Method("Span<byte> r = stackalloc byte[Faces * Bytes]; var n = r.Length;"));

        [Fact]
        public Task AConstantUsedOnlyForIdentityHasNoFindingAsync() => VerifyAsync("""
            private const int Kind = 3;

            """ + Method("var r = seq.Where(x => x == Kind).ToList();"));

        [Theory]
        [InlineData("var k = 16; k++; var r = seq.Take(k);")]
        [InlineData("var k = 16; var r = seq.Take(Cores + k);")]
        [InlineData("var r = seq.Take(Cores);")]
        [InlineData("var r = bytes.AsSpan(0, bytes.Length / 2);")]
        [InlineData("var r = seq.First();")]
        public Task NonLiteralValuesAreNotFlaggedAsync(string statement) => VerifyAsync("""
            private static readonly int Cores = Environment.ProcessorCount;

            """ + Method(statement));

        [Fact]
        public Task ArrayCreatedWithTheBoundsSizeIsStillALimitAsync() => VerifyAsync(Method("""
            var v = new double[{|UGG7001:3|}];
            for (var i = 0; i < {|UGG7001:3|}; i++)
            {
                v[i] = 1.5;
            }

            var w = new int[] { 1, 2, 3 };
            var r = w.Take({|UGG7001:3|});
            """));

        [Fact]
        public Task SameLiteralOnADifferentCollectionIsFlaggedAsync() => VerifyAsync(Method("""
            var r = a.Take({|UGG7001:3|});
            """));

        [Fact]
        public Task FixedSizeTypeBoundsAreLimitsUnlessWrittenAsTheirSourceAsync() => VerifyAsync(Method("""
            Vector3 v = default;
            var sum = 0f;
            for (var i = 0; i < {|UGG7001:3|}; i++)
            {
                sum += v[i];
            }

            Four four = default;
            for (var j = 0; j < {|UGG7001:4|}; j++)
            {
                four[j] = j;
            }
            """));

        [Fact]
        public Task BitWidthOfTheWalkedIntegerIsALimitUnlessWrittenAsItsSourceAsync() => VerifyAsync(Method("""
            var x = 5;
            for (var i = 0; i < {|UGG7001:32|}; i++)
            {
                {|UGG3105:if (((x >> i) & 1) != 0)|}
                {
                    list.Add(i);
                }
            }

            long y = 5;
            for (var j = 0; j < {|UGG7001:64|}; j++)
            {
                {|UGG3105:if (((y >> j) & 1) != 0)|}
                {
                    list.Add(j);
                }
            }
            """));

        [Fact]
        public Task WrongBitWidthIsStillALimitAsync() => VerifyAsync(Method("""
            var x = 5;
            for (var i = 0; i < {|UGG7001:16|}; i++)
            {
                {|UGG3105:if (((x >> i) & 1) != 0)|}
                {
                    list.Add(i);
                }
            }
            """));

        [Fact]
        public Task ComparisonAgainstZeroKeepsItsGuardErrorAsync() => VerifyAsync(Method("""
            foreach (var x in seq)
            {
                {|UGG3105:if (x <= 0)|} continue;
            }

            foreach (var y in seq)
            {
                {|UGG3105:if (y == 0)|} break;
            }

            var r = {|UGG3104:Math.Min(0m, (decimal)a.Length)|};
            """));

        [Fact]
        public Task AllocationsAndCapacitiesAreNotBoundPositionsAsync() => VerifyAsync(Method("""
            var buffer = new byte[{|UGG7001:4096|}];
            var items = new List<int>({|UGG7001:1000|});
            Span<byte> stack = stackalloc byte[{|UGG7001:256|}];
            """));

        [Fact]
        public Task DelayAloneAndStreamReadCountsAreNotBoundPositionsAsync() => VerifyAsync(Method("""
            var wait = Task.Delay({|UGG7001:1000|});
            var count = st.Read(bytes, 0, 4096);
            """));

        [Fact]
        public Task OneRefusalOfAConfiguredValueAgainstALiteralThatThrowsIsNoLimitFindingAsync() => VerifyAsync("""
            public void Check(Settings o, IEnumerable<int> seq)
            {
                var r = seq.Take({|UGG7006:o.Max|});
                if (o.Max > {|UGG7006:8|}) throw new InvalidOperationException();
            }
            """);

        [Fact]
        public Task LiteralParameterDefaultUsedAsABoundIsFlaggedAtTheDefaultAsync() => VerifyAsync("""
            public void Cut(IEnumerable<int> seq, int n = {|UGG7002:10|})
            {
                var r = seq.Take(n);
            }

            public void CutAssigned(IEnumerable<int> seq, int n = {|UGG7002:10|})
            {
                n = 5;
                var r = seq.Take(n);
            }

            public void NotABound(IEnumerable<int> seq, int n = {|UGG7002:10|})
            {
                var r = n + 1;
            }
            """);

        [Fact]
        public Task LiteralClampAndLiteralSkipBoundKeepBothTheLimitsErrorAndTheGuardErrorAsync() => VerifyAsync(Method("""
            var r = {|UGG3104:Math.Min(a.Length, {|UGG7001:6|})|};
            foreach (var x in seq)
            {
                list.Add(x);
                {|UGG3105:if (list.Count >= {|UGG7001:200_000|})|} break;
            }
            """));

        [Fact]
        public Task ClipWrittenAsAConditionalGetsBothTheLimitsErrorAndTheClampErrorAsync() => VerifyAsync("""
            public int Clip(int x) => {|UGG3104:x > {|UGG7001:32|} ? 32 : x|};

            public int ClipBoth(int x) => {|UGG3104:Math.Clamp(x, 0, {|UGG7001:16|})|};
            """);

        [Fact]
        public Task SkipAtAConfiguredBoundStillNeedsItsGuardExplanationAsync() => VerifyAsync(Method("""
            foreach (var x in seq)
            {
                list.Add(x);
                {|UGG3105:if (list.Count >= o.Max)|} break;
            }
            """));

        [Fact]
        public Task OverrideOfUggSevenThousandOneClearsItAsync() => VerifyAsync(Method("""
            // UGG override: UGG7001
            // Why: the format fixes the size.
            var r = seq.Take(16);
            """));

        [Fact]
        public Task OverrideOfTheLimitsErrorOnAClampLeavesTheGuardErrorReportedAsync() => VerifyAsync(Method("""
            // UGG override: UGG7001
            // Why: a device maximum.
            var r = {|UGG3104:Math.Min(a.Length, 6)|};
            """));

        [Fact]
        public Task TestProjectsAreSkippedAsync() => VerifyAsync(
            Method("var r = seq.Take(16);"),
            new HarnessOptions { IsTestProject = true });

        [Fact]
        public async Task MessageNamesThePositionAndTheLiteralAsync()
        {
            var diagnostics = await RunAsync(Method("var r = seq.Take(16);")).ConfigureAwait(true);
            var finding = Assert.Single(diagnostics, d => string.Equals(d.Id, "UGG7001", StringComparison.Ordinal));
            Assert.Equal(
                "This Take bound is the literal 16, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.",
                finding.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        }

        [Fact]
        public Task TracelessSkipOfFieldCountQuantityReportsBothUgg7001AndUgg3105Async() => VerifyAsync("""
            public void Parse(string[] lines)
            {
                foreach (var line in lines)
                {
                    var fields = line.Split('\t');
                    {|UGG3105:if (fields.Length != {|UGG7001:2|} || !int.TryParse(fields[0], out _))|}
                    {
                        continue;
                    }
                }
            }
            """);

        [Fact]
        public Task TracedSkipOfFieldCountQuantityIsNoFindingAsync() => VerifyAsync("""
            private int _malformed;

            public void PrintMalformed() => System.Console.WriteLine(_malformed);

            public void Parse(string[] lines)
            {
                foreach (var line in lines)
                {
                    var fields = line.Split('\t');
                    if (fields.Length != {|UGG7006:2|} || !int.TryParse(fields[0], out _))
                    {
                        _malformed++;
                        continue;
                    }
                }
            }
            """);

        // Spec 20.2 rule (a) (Owner ruling, 14 Dec 22:53:19Z): a literal bound in a check that throws is a Class 7 finding like any
        // other literal bound unless the value comes from configuration or the bound is 0 or written as its named source.
        [Fact]
        public Task RefusalOfFieldCountQuantityThrowsAndIsNoFindingAsync() => VerifyAsync("""
            public void Parse(string[] lines)
            {
                foreach (var line in lines)
                {
                    var fields = line.Split('\t');
                    if (fields.Length != {|UGG7006:2|} || !int.TryParse(fields[0], out _))
                    {
                        throw new InvalidDataException("expected two tab-separated fields");
                    }
                }
            }
            """);

        [Fact]
        public Task BoundsInChecksThatThrowAreNoFindingAsync() => VerifyAsync("""
            public void ValidateSettings(Settings cfg)
            {
                var min = cfg.Max;
                if (min <= {|UGG7006:1|})
                {
                    throw new InvalidDataException("minimum must exceed 1");
                }
            }

            public void CheckNamedSources(List<int> items, TimeSpan elapsed)
            {
                if (items.Count > int.MaxValue - 1)
                {
                    throw new InvalidDataException("overflow");
                }

                if (items.Count > {|UGG7006:sizeof(ulong) * 8|})
                {
                    throw new InvalidDataException("word bits");
                }

                if (elapsed > {|UGG7006:TimeSpan.FromSeconds(5)|})
                {
                    throw new TimeoutException();
                }
            }
            """);

        [Fact]
        public Task RefusalsThatThrowAtSeveralSitesAreNoFindingAsync() => VerifyAsync("""
            public void Use(Settings o, IEnumerable<int> seq)
            {
                _ = seq.Take({|UGG7006:o.Max|});
                if (o.Max != {|UGG7006:2|})
                {
                    throw new InvalidDataException("bad max");
                }
            }

            public void CheckAgain(Settings o)
            {
                if (o.Max > {|UGG7006:8|})
                {
                    throw new InvalidDataException("too large");
                }
            }
            """);
    }
}
