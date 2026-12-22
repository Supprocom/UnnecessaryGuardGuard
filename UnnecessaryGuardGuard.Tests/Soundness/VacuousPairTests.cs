using System.Collections.Generic;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A paired check whose reported guard never runs is not a pass: it is NotExercised.</summary>
    [Trait("Area", "LaneVacuous")]
    public sealed class VacuousPairTests
    {
        private static readonly string[] LiveParts = { "k[i] < 0", "k[i] < -5" };
        private static readonly string[] NeededPart = { "k[i] < 0" };

        [Fact]
        public void AGuardTheFirstGuardAlwaysSkipsIsNotExercised()
        {
            ProgramSpec program = ChainProgram();

            // Guard 1 part 0 is `P38_Chain.S < 0`; c.G is always -1, so guard 0 always continues and guard 1 never runs.
            PairResult result = Check(program, new ProgramEdit(1, new HashSet<int> { 0 }, onlyWhen: null));

            Assert.Equal(PairOutcome.NotExercised, result.Outcome);
            Assert.Null(result.Failure);
        }

        [Fact]
        public void ALiveGuardWhosePartIsCoveredPasses()
        {
            ProgramSpec program = LiveProgram(LiveParts);

            // Part 1 (`k[i] < -5`) is covered by part 0: removing it changes nothing, and the guard is reached on every iteration.
            PairResult result = Check(program, new ProgramEdit(0, new HashSet<int> { 1 }, onlyWhen: null));

            Assert.Equal(PairOutcome.Pass, result.Outcome);
        }

        [Fact]
        public void ALiveGuardWhosePartIsNeededFails()
        {
            ProgramSpec program = LiveProgram(NeededPart);

            PairResult result = Check(program, new ProgramEdit(0, new HashSet<int> { 0 }, onlyWhen: null));

            Assert.Equal(PairOutcome.Fail, result.Outcome);
            Assert.Contains("PROOF DEFECT", result.Failure, System.StringComparison.Ordinal);
        }

        [Fact]
        public void AnAlwaysTrueGuardMadeUnconditionalWithItsDeadRegionRemovedPasses()
        {
            var program = new ProgramSpec("AlwaysTrue", "double", new List<ProgramItem>
            {
                new RawItem("int n = k[i] & 0;"),
                new GuardItem(new List<string> { "n <= 7" }, "continue;"),
                new RawItem("Step(\"dead\");"),
                new RawItem("result[i] = (double)(a[i] + 1);"),
            }) { Shape = "probe" };

            // `n` is always 0, so the guard always continues and the two statements after it never run; removing them changes nothing.
            PairResult result = Check(program, ProgramEdit.MakeUnconditional(0));

            Assert.Equal(PairOutcome.Pass, result.Outcome);
        }

        [Fact]
        public void AGuardThatIsNotAlwaysTrueFailsWhenMadeUnconditional()
        {
            var program = new ProgramSpec("NotAlways", "double", new List<ProgramItem>
            {
                new GuardItem(new List<string> { "k[i] < 0" }, "continue;"),
                new RawItem("result[i] = (double)(a[i] + 1);"),
            }) { Shape = "probe" };

            PairResult result = Check(program, ProgramEdit.MakeUnconditional(0));

            Assert.Equal(PairOutcome.Fail, result.Outcome);
            Assert.Contains("PROOF DEFECT", result.Failure, System.StringComparison.Ordinal);
        }

        private static PairResult Check(ProgramSpec program, ProgramEdit edit)
        {
            string source = ProgramRenderer.RenderBatch(new[] { program }, new List<PartSpan>(), null, null, instrument: true);
            using LoadedProgram original = LoadedProgram.Load(source);
            var inputs = ProgramInput.Make(new SoundnessRandom(1), 60, 3);
            return PairedCheck.Compare(original, program, edit, inputs, "UGG1001 probe");
        }

        private static ProgramSpec LiveProgram(string[] parts) =>
            new("Live", "double", new List<ProgramItem> { new GuardItem(parts, "valid = 0;") }) { Shape = "probe" };

        private static ProgramSpec ChainProgram()
        {
            string members = "    private static int P38_Mix(int x) => x < 0 ? 0 : x;\n\n"
                + "    public sealed class P38_Chain\n    {\n        public static readonly int S;\n        public readonly int F;\n        public int G { get; }\n\n"
                + "        static P38_Chain() { S = 5; }\n\n        public P38_Chain(int a, int b) { F = P38_Mix(a); G = b; }\n\n        public P38_Chain(int a) : this(a, -1) { }\n    }\n\n";
            var items = new List<ProgramItem>
            {
                new RawItem("var c = new P38_Chain(k[i]);"),
                new GuardItem(new List<string> { "c.G > 3", "c.G < 0", "P38_Chain.S < 0" }, "continue;"),
                new RawItem("result[i] = (float)(c.F + c.G + P38_Chain.S);"),
                new GuardItem(new List<string> { "P38_Chain.S < 0", "c.G < -1" }, "throw new InvalidOperationException();"),
            };
            return new ProgramSpec("P38", "float", items) { Shape = "constructor-chain-static", Members = members };
        }
    }
}
