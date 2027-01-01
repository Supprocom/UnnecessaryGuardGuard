using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts;
using UnnecessaryGuardGuard.ClassOne;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Probes for the reason text of a Class 1 message. Asserts nothing. The first writes (UGG_REASON_FILE) what the message code
    /// sees for the part `c.G > 3`: the tracked values the part reads, the clause each gives, and the fact that really proves it.
    /// The second counts, over the default seed's programs, the messages that name a nullness fact for a part that reads a member.
    /// </summary>
    [Trait("Area", "GeneratorProbe")]
    [Trait("Slow", "true")]
    public sealed class ReasonTextProbeTests
    {
        private const int DefaultSeedPrograms = 6000;
        private const int BatchSize = 20;
        private const ulong DefaultSeed = 20260101;
        private static readonly Lock SharedRunLock = new();
        private static Task<SharedDefaultSeedResult>? _sharedDefaultSeedRun;

        private const string Source = "using System;\n"
            + "public static class H { public static int Mix(int x) => x < 0 ? 0 : x; }\n"
            + "public sealed class Chain\n{\n    public readonly int F;\n    public int G { get; }\n\n"
            + "    public Chain(int a, int b) { F = H.Mix(a); G = b; }\n\n    public Chain(int a) : this(a, -1) { }\n}\n\n"
            + "public static class Probe\n{\n"
            + "    public static void A(int a)\n    {\n        var c = new Chain(a);\n        if (c.G > 3) throw new InvalidOperationException();\n    }\n}\n";

        [Fact]
        public async Task ProbeWhatTheMessageCodeSeesAsync()
        {
            CancellationToken token = TestContext.Current.CancellationToken;
            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, Source);
            SyntaxTree tree = compilation.SyntaxTrees[0];
            SemanticModel model = compilation.GetSemanticModel(tree);
            MethodDeclarationSyntax declaration = (await tree.GetRootAsync(token).ConfigureAwait(true)).DescendantNodes().OfType<MethodDeclarationSyntax>().First(m => string.Equals(m.Identifier.Text, "A", StringComparison.Ordinal));
            var method = (IMethodSymbol)model.GetDeclaredSymbol(declaration, token)!;
            var outside = new CompilationFacts(compilation, isPackable: false, AnalysisLimits.Defaults);
            MethodFacts facts = MethodFacts.Create(method, model.GetOperation(declaration, token)!, isPackable: false, outside)!;
            IfStatementSyntax ifStatement = declaration.DescendantNodes().OfType<IfStatementSyntax>().First();
            IOperation condition = model.GetOperation(ifStatement.Condition, token)!;
            FactState state = facts.FactsBefore(model.GetOperation(ifStatement, token)!)!;

            var text = new StringBuilder();
            text.Append("part: ").Append(ifStatement.Condition).Append('\n');
            text.Append("tracked values the part reads (FactContext.ReadsOf, the keys ProofText.Describe walks):\n");
            foreach (TrackedValue key in facts.Context.ReadsOf(condition))
            {
                text.Append("  ").Append(key).Append(" : ").Append(ProofText.Brief(key.Type, state.Get(key))).Append('\n');
            }

            foreach (IPropertyReferenceOperation property in condition.DescendantsAndSelf().OfType<IPropertyReferenceOperation>())
            {
                text.Append("expression `").Append(property.Syntax).Append("`: TryGetKey=").Append(facts.Context.TryGetKey(property)?.ToString() ?? "null (not tracked)")
                    .Append(", Evaluate => ").Append(ProofText.Brief(property.Type, facts.Evaluate(state, property))).Append('\n');
            }

            var (errors, diagnostics) = await AnalyzerHarness.CompileAndAnalyzeAsync(
                compilation,
                HarnessOptions.Default,
                ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer())).ConfigureAwait(true);
            Assert.True(errors.IsEmpty, "Test source does not compile:\n" + string.Join("\n", errors));
            AnalyzerHarness.FailOnAnalyzerCrash(diagnostics);
            foreach (Diagnostic d in diagnostics.Where(d => d.Id is "UGG1001"))
            {
                text.Append("message: ").Append(d.GetMessage(CultureInfo.InvariantCulture)).Append('\n');
            }

            if (Environment.GetEnvironmentVariable("UGG_REASON_FILE") is { Length: > 0 } file)
            {
                await File.WriteAllTextAsync(file, text.ToString(), TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
        }

        [Fact]
        public async Task ProbeWhichReducedProgramKnowsGAsync()
        {
            string chainBody = "    public readonly int F;\n    public int G { get; }\n\n    public Chain(int a, int b) { F = FWRITE; G = b; }\n\n    public Chain(int a) : this(a, -1) { }\n";
            string probe = "public static class Probe\n{\n    public static void A(int a)\n    {\n        var c = new Chain(a);\n        if (c.G > 3) throw new InvalidOperationException();\n    }\n}\n";
            var sources = new List<(string Name, string Source)>
            {
                ("R1 as in the reduced test", "using System;\npublic sealed class Chain\n{\n" + chainBody.Replace("FWRITE", "a", StringComparison.Ordinal) + "}\n\n" + probe),
                ("R2 F = Mix(a)", "using System;\npublic static class H { public static int Mix(int x) => x < 0 ? 0 : x; }\npublic sealed class Chain\n{\n" + chainBody.Replace("FWRITE", "H.Mix(a)", StringComparison.Ordinal) + "}\n\n" + probe),
                ("R3 Chain nested in a static class", "using System;\npublic static class Outer\n{\n    public sealed class Chain\n    {\n" + chainBody.Replace("FWRITE", "a", StringComparison.Ordinal) + "    }\n\n    public static void A(int a)\n    {\n        var c = new Chain(a);\n        if (c.G > 3) throw new InvalidOperationException();\n    }\n}\n"),
                ("R4 with a static readonly S set in a static constructor", "using System;\npublic sealed class Chain\n{\n    public static readonly int S;\n    static Chain() { S = 5; }\n" + chainBody.Replace("FWRITE", "a", StringComparison.Ordinal) + "}\n\n" + probe),
                ("R5 the guard is a continue in a loop", "using System;\npublic sealed class Chain\n{\n" + chainBody.Replace("FWRITE", "a", StringComparison.Ordinal) + "}\n\npublic static class Probe\n{\n    public static void A(int[] k)\n    {\n        for (int i = 0; i < k.Length; i++)\n        {\n            var c = new Chain(k[i]);\n            if (c.G > 3) continue;\n        }\n    }\n}\n"),
            };
            var diagnosticSets = await Task.WhenAll(sources.Select(static item => AnalyzerHarness.RunAsync(HarnessOptions.Default, null, item.Source))).ConfigureAwait(true);
            var text = new StringBuilder();
            for (int i = 0; i < sources.Count; i++)
            {
                text.Append(sources[i].Name).Append(": ");
                var reports = diagnosticSets[i].Where(d => d.Id is "UGG1001" or "UGG1002").ToList();
                text.Append(reports.Count == 0 ? "no Class 1 report" : string.Join(" | ", reports.Select(d => d.Id + " " + d.GetMessage(CultureInfo.InvariantCulture)))).Append('\n');
            }

            if (Environment.GetEnvironmentVariable("UGG_REASON_VARIANTS_FILE") is { Length: > 0 } file)
            {
                await File.WriteAllTextAsync(file, text.ToString(), TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
        }

        [Fact]
        public async Task CountTheNullnessReasonsForMemberPartsAsync()
        {
            SharedDefaultSeedResult shared = await GetSharedDefaultSeedResultAsync().ConfigureAwait(true);
            if (Environment.GetEnvironmentVariable("UGG_REASON_COUNT_FILE") is { Length: > 0 } file)
            {
                await File.WriteAllTextAsync(file, shared.NullnessSummary, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
        }

        private sealed record BatchProbeResult(
            int Produced,
            int NullnessTotal,
            int NullnessCount,
            int MemberPartCount,
            List<string> MemberPartExamples,
            int ReasonsCount,
            int ChangedCount,
            int EmptyReasonCount,
            int LostCount,
            List<string> ChangedExamples,
            List<string> LostExamples,
            List<string> Undecided,
            Dictionary<string, int> Categories);

        private sealed record SharedDefaultSeedResult(
            string NullnessSummary,
            string ReasonCheckSummary,
            List<string> Undecided);

        private static Task<SharedDefaultSeedResult> GetSharedDefaultSeedResultAsync()
        {
            lock (SharedRunLock)
            {
                return _sharedDefaultSeedRun ??= Task.Run(ComputeDefaultSeedResultAsync);
            }
        }

        /// <summary>Runs the default seed's programs once in bounded parallel batches, streaming per-batch stats so graphs are freed immediately.</summary>
        private static async Task<SharedDefaultSeedResult> ComputeDefaultSeedResultAsync()
        {
            var generator = new ProgramGenerator(new SoundnessRandom(DefaultSeed));
            var batches = new List<List<ProgramSpec>>(DefaultSeedPrograms / BatchSize);
            int produced = 0;
            while (produced < DefaultSeedPrograms)
            {
                var batch = Enumerable.Range(0, BatchSize).Select(_ => generator.Next()).ToList();
                produced += batch.Count;
                batches.Add(batch);
            }

            var batchResults = new BatchProbeResult[batches.Count];
            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = HeavyTestGate.InnerParallelism,
            };
            using (await HeavyTestGate.AcquireAsync(CancellationToken.None).ConfigureAwait(false))
            {
                await Parallel.ForEachAsync(Enumerable.Range(0, batches.Count), parallelOptions, async (batchIndex, _) =>
                {
                    batchResults[batchIndex] = await ProcessBatchAsync(batches[batchIndex]).ConfigureAwait(false);
                }).ConfigureAwait(false);
            }

            return AggregateDefaultSeedResults(batchResults);
        }

        private static async Task<BatchProbeResult> ProcessBatchAsync(List<ProgramSpec> batch)
        {
            var batchReasons = new ConcurrentQueue<ProofReason>();
            string source = ProgramRenderer.RenderBatch(batch, new List<PartSpan>());
            var diagnostics = await AnalyzerHarness.RunAsync(GeneratedLibraries.Options, new UggAnalyzer(batchReasons.Enqueue), source).ConfigureAwait(false);

            int nullnessTotal = 0;
            int nullnessCount = 0;
            int memberPartCount = 0;
            var memberPartExamples = new List<string>();
            foreach (Diagnostic d in diagnostics.Where(static d => d.Id is "UGG1001" or "UGG1002"))
            {
                nullnessTotal++;
                string message = d.GetMessage(CultureInfo.InvariantCulture);
                Match match = Regex.Match(message, @"is never true here: (?<reason>.*)$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(30));
                if (!match.Success || !match.Groups["reason"].Value.Contains("is not null", StringComparison.Ordinal))
                {
                    continue;
                }

                nullnessCount++;
                string part = source.Substring(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length);
                string variable = match.Groups["reason"].Value.Split(' ')[0];
                if (part.Contains(variable + ".", StringComparison.Ordinal) && !part.Contains("null", StringComparison.Ordinal))
                {
                    memberPartCount++;
                    if (memberPartExamples.Count < 5)
                    {
                        memberPartExamples.Add(d.Id + " `" + part + "`: " + message);
                    }
                }
            }

            ReasonEvaluation eval = EvaluateBatchReasons(batchReasons.ToArray());
            return new BatchProbeResult(
                batch.Count,
                nullnessTotal,
                nullnessCount,
                memberPartCount,
                memberPartExamples,
                eval.ReasonsCount,
                eval.ChangedCount,
                eval.EmptyReasonCount,
                eval.LostCount,
                eval.ChangedExamples,
                eval.LostExamples,
                eval.Undecided,
                eval.Categories);
        }

        private readonly record struct ReasonEvaluation(
            int ReasonsCount,
            int ChangedCount,
            int EmptyReasonCount,
            int LostCount,
            List<string> ChangedExamples,
            List<string> LostExamples,
            List<string> Undecided,
            Dictionary<string, int> Categories);

        private static ReasonEvaluation EvaluateBatchReasons(ProofReason[] snapshot)
        {
            int changedCount = 0;
            int emptyReasonCount = 0;
            int lostCount = 0;
            var undecided = new List<string>();
            var changedExamples = new List<string>();
            var lostExamples = new List<string>();
            var categories = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (ProofReason reason in snapshot)
            {
                string before = DescribeBefore(reason.State, reason.Facts.Context, reason.Part);
                string after = ProofText.Describe(reason.State, reason.Facts, new[] { reason.Part });
                if (!string.Equals(before, after, StringComparison.Ordinal))
                {
                    changedCount++;
                    if (changedExamples.Count < 10)
                    {
                        changedExamples.Add(reason.Part.Text + "\n    before: " + before + "\n    after:  " + after);
                    }
                }

                if (!DecidesByItself(reason) && !(reason.NamedKeys.Count == 0 && string.Equals(after, GeneralText, StringComparison.Ordinal)))
                {
                    undecided.Add(Explain(reason, after));
                    string category = reason.Part.Source.Kind + "/" + (reason.NamedKeys.Count > 0 ? "named keys" : "no key");
                    categories[category] = categories.GetValueOrDefault(category) + 1;
                }

                if (after.StartsWith("the facts at this point", StringComparison.Ordinal))
                {
                    emptyReasonCount++;
                    if (!before.StartsWith("the facts at this point", StringComparison.Ordinal))
                    {
                        lostCount++;
                        if (lostExamples.Count < 10)
                        {
                            lostExamples.Add(reason.Part.Text + "   before: " + before);
                        }
                    }
                }
            }

            return new ReasonEvaluation(
                snapshot.Length,
                changedCount,
                emptyReasonCount,
                lostCount,
                changedExamples,
                lostExamples,
                undecided,
                categories);
        }

        private static SharedDefaultSeedResult AggregateDefaultSeedResults(BatchProbeResult[] batchResults)
        {
            int produced = 0;
            int nullnessTotal = 0;
            int nullnessCount = 0;
            int memberPartCount = 0;
            var memberPartExamples = new List<string>();
            int reasonsCount = 0;
            int changedCount = 0;
            int emptyReasonCount = 0;
            int lostCount = 0;
            var changedExamples = new List<string>();
            var lostExamples = new List<string>();
            var undecided = new List<string>();
            var categories = new SortedDictionary<string, int>(StringComparer.Ordinal);

            foreach (BatchProbeResult item in batchResults)
            {
                produced += item.Produced;
                nullnessTotal += item.NullnessTotal;
                nullnessCount += item.NullnessCount;
                memberPartCount += item.MemberPartCount;
                AppendUpTo(memberPartExamples, item.MemberPartExamples, 5);

                reasonsCount += item.ReasonsCount;
                changedCount += item.ChangedCount;
                emptyReasonCount += item.EmptyReasonCount;
                lostCount += item.LostCount;
                AppendUpTo(changedExamples, item.ChangedExamples, 10);
                AppendUpTo(lostExamples, item.LostExamples, 10);
                undecided.AddRange(item.Undecided);
                foreach (KeyValuePair<string, int> pair in item.Categories)
                {
                    categories[pair.Key] = categories.GetValueOrDefault(pair.Key) + pair.Value;
                }
            }

            string nullnessSummary = "programs: " + produced.ToString(CultureInfo.InvariantCulture)
                + "\nUGG1001/1002 'never true' messages: " + nullnessTotal.ToString(CultureInfo.InvariantCulture)
                + "\nof which the reason names an 'is not null' fact: " + nullnessCount.ToString(CultureInfo.InvariantCulture)
                + "\nof which the part reads a member of that variable (and is not a null test): " + memberPartCount.ToString(CultureInfo.InvariantCulture)
                + "\n" + string.Join("\n", memberPartExamples) + "\n";

            string reasonCheckSummary = "programs: " + DefaultSeedPrograms.ToString(CultureInfo.InvariantCulture)
                + "\nreasons built: " + reasonsCount.ToString(CultureInfo.InvariantCulture)
                + "\nreasons whose named facts do not decide the part by themselves: " + undecided.Count.ToString(CultureInfo.InvariantCulture)
                + "\nreasons that name no fact: " + emptyReasonCount.ToString(CultureInfo.InvariantCulture)
                + "\nof which the text before named a fact: " + lostCount.ToString(CultureInfo.InvariantCulture) + "\n" + string.Join("\n", lostExamples)
                + "\nreasons whose text changed against the text before: " + changedCount.ToString(CultureInfo.InvariantCulture)
                + "\nexamples of a changed text:\n" + string.Join("\n", changedExamples)
                + "\nwhere the undecided reasons come from: " + string.Join(", ", categories.Select(pair => pair.Key + "=" + pair.Value.ToString(CultureInfo.InvariantCulture)))
                + "\nexamples that do not decide:\n" + string.Join("\n", undecided.Take(30)) + "\n";

            return new SharedDefaultSeedResult(nullnessSummary, reasonCheckSummary, undecided);
        }

        private static void AppendUpTo(List<string> target, List<string> source, int limit)
        {
            for (int i = 0; i < source.Count && target.Count < limit; i++)
            {
                target.Add(source[i]);
            }
        }

        /// <summary>The reason as the analyzer built it before: one clause per tracked value the part reads.</summary>
        private static string DescribeBefore(FactState state, FactContext context, FirePart part)
        {
            var clauses = new List<string>();
            var seen = new HashSet<TrackedValue>();
            foreach (TrackedValue key in context.ReadsOf(part.Source).Where(key => key.Kind != TrackedKind.Capture && seen.Add(key)))
            {
                string brief = ProofText.Brief(key.Type, state.Get(key).WithFloatRange(FloatInterval.Top));
                if (brief.Length > 0)
                {
                    clauses.Add(key + " " + brief);
                }
            }

            return clauses.Count == 0 ? "the facts at this point leave it no way to be true" : string.Join("; ", clauses.Take(4));
        }

        /// <summary>True when the facts the reason names decide the part: its operands', or the tracked values it names, alone.</summary>
        // Overwatch ruling 21 Dec (ruling-2026-12-21-probe-0165.md): a part that only a relation between values decides says the general text and names no
        // fact; a text that names facts which do not decide the part by themselves still fails here.
        private const string GeneralText = "the facts at this point leave it no way to be true";

        private static bool DecidesByItself(ProofReason reason)
        {
            if (reason.DecidedByOperands)
            {
                return true;
            }

            FactState only = reason.NamedKeys.Aggregate(FactState.Entry(reason.Facts.Context), (state, key) => state.With(key, reason.State.Get(key)));
            return reason.NamedKeys.Count > 0 && reason.Part.Assume(new ProofContext(reason.Facts), only, truth: true).IsBottom;
        }

        private static string Explain(ProofReason reason, string text) =>
            reason.Part.Text + ": " + text;

        /// <summary>
        /// Over the default seed's 6000 programs: every reason a never-true message gives must be decided by the facts it names.
        /// A reason built from the operands is checked with the operand facts; one that names tracked values is checked on a
        /// state that holds only those values. The count of reasons that fail must be 0. Prints how many reasons changed text.
        /// </summary>
        [Fact]
        public async Task EveryNeverTrueReasonNamesFactsThatDecideThePartAsync()
        {
            SharedDefaultSeedResult shared = await GetSharedDefaultSeedResultAsync().ConfigureAwait(true);
            if (Environment.GetEnvironmentVariable("UGG_REASON_CHECK_FILE") is { Length: > 0 } file)
            {
                await File.WriteAllTextAsync(file, shared.ReasonCheckSummary, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }

            Assert.Empty(shared.Undecided);
        }
    }
}
