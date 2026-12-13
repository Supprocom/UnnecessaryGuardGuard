using System;
using System.Collections.Generic;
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
    public sealed class ReasonTextProbeTests
    {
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
            var outside = new CompilationFacts(compilation, isPackable: false, Budgets.CrossMethodSteps, Budgets.RefinementDepth);
            MethodFacts facts = MethodFacts.Create(method, model.GetOperation(declaration, token)!, isPackable: false, outside, Budgets.RefinementDepth)!;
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

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, Source).ConfigureAwait(true);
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
            var text = new StringBuilder();
            foreach ((string name, string source) in sources)
            {
                var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
                text.Append(name).Append(": ");
                var reports = diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002").ToList();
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
            var generator = new ProgramGenerator(new SoundnessRandom(20260101));
            var examples = new List<string>();
            int total = 0;
            int nullness = 0;
            int memberPart = 0;
            int produced = 0;
            while (produced < 6000)
            {
                var batch = Enumerable.Range(0, 20).Select(_ => generator.Next()).ToList();
                produced += batch.Count;
                string source = ProgramRenderer.RenderBatch(batch, new List<PartSpan>());
                var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
                foreach (Diagnostic d in diagnostics.Where(d => d.Id is "UGG1001" or "UGG1002"))
                {
                    total++;
                    string message = d.GetMessage(CultureInfo.InvariantCulture);
                    Match match = Regex.Match(message, @"is never true here: (?<reason>.*)$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(2));
                    if (!match.Success || !match.Groups["reason"].Value.Contains("is not null", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    nullness++;
                    string part = source.Substring(d.Location.SourceSpan.Start, d.Location.SourceSpan.Length);
                    string variable = match.Groups["reason"].Value.Split(' ')[0];
                    if (part.Contains(variable + ".", StringComparison.Ordinal) && !part.Contains("null", StringComparison.Ordinal))
                    {
                        memberPart++;
                        if (examples.Count < 5)
                        {
                            examples.Add(d.Id + " `" + part + "`: " + message);
                        }
                    }
                }
            }

            string result = "programs: " + produced.ToString(CultureInfo.InvariantCulture) + "\nUGG1001/1002 'never true' messages: " + total.ToString(CultureInfo.InvariantCulture)
                + "\nof which the reason names an 'is not null' fact: " + nullness.ToString(CultureInfo.InvariantCulture)
                + "\nof which the part reads a member of that variable (and is not a null test): " + memberPart.ToString(CultureInfo.InvariantCulture) + "\n" + string.Join("\n", examples) + "\n";
            if (Environment.GetEnvironmentVariable("UGG_REASON_COUNT_FILE") is { Length: > 0 } file)
            {
                await File.WriteAllTextAsync(file, result, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }
        }

        /// <summary>Runs the default seed's programs and returns every reason the Class 1 messages built.</summary>
        private static async Task<List<ProofReason>> CollectReasonsAsync(int programs)
        {
            var generator = new ProgramGenerator(new SoundnessRandom(20260101));
            var reasons = new System.Collections.Concurrent.ConcurrentQueue<ProofReason>();
            int produced = 0;
            ProofText.Observer = reasons.Enqueue;
            try
            {
                while (produced < programs)
                {
                    var batch = Enumerable.Range(0, 20).Select(_ => generator.Next()).ToList();
                    produced += batch.Count;
                    await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, ProgramRenderer.RenderBatch(batch, new List<PartSpan>())).ConfigureAwait(true);
                }
            }
            finally
            {
                ProofText.Observer = null;
            }

            return reasons.ToList();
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
            reason.Part.Text + ": " + text + "   [" + reason.Part.Source.Kind + " "
            + string.Join(", ", reason.Part.Operands.Select(operand => operand.Syntax + ":" + operand.Type + ":" + ProofText.Brief(operand.Type, OperandProof.FactOf(reason.Facts, reason.State, operand))))
            + "; decided by operands=" + (reason.Part.Deciding(reason.Facts, reason.State) is not null).ToString() + "; state: " + reason.State + "]\n"
            + reason.Part.Syntax.Ancestors().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.MemberDeclarationSyntax>().First().ToFullString();

        /// <summary>
        /// Over the default seed's 6000 programs: every reason a never-true message gives must be decided by the facts it names.
        /// A reason built from the operands is checked with the operand facts; one that names tracked values is checked on a
        /// state that holds only those values. The count of reasons that fail must be 0. Prints how many reasons changed text.
        /// </summary>
        [Fact]
        public async Task EveryNeverTrueReasonNamesFactsThatDecideThePartAsync()
        {
            const int Programs = 6000;
            List<ProofReason> reasons = await CollectReasonsAsync(Programs).ConfigureAwait(true);
            int changed = 0;
            int emptyReason = 0;
            var undecided = new List<string>();
            var examples = new List<string>();
            var categories = new SortedDictionary<string, int>(StringComparer.Ordinal);
            int lost = 0;
            var lostExamples = new List<string>();
            foreach (ProofReason reason in reasons)
            {
                string before = DescribeBefore(reason.State, reason.Facts.Context, reason.Part);
                string after = ProofText.Describe(reason.State, reason.Facts, new[] { reason.Part });
                if (!string.Equals(before, after, StringComparison.Ordinal))
                {
                    changed++;
                    if (examples.Count < 10)
                    {
                        examples.Add(reason.Part.Text + "\n    before: " + before + "\n    after:  " + after);
                    }
                }

                if (!DecidesByItself(reason))
                {
                    undecided.Add(Explain(reason, after));
                    string category = reason.Part.Source.Kind + "/" + (reason.NamedKeys.Count > 0 ? "named keys" : "no key");
                    categories[category] = categories.GetValueOrDefault(category) + 1;
                }

                if (after.StartsWith("the facts at this point", StringComparison.Ordinal))
                {
                    emptyReason++;
                    if (!before.StartsWith("the facts at this point", StringComparison.Ordinal))
                    {
                        lost++;
                        if (lostExamples.Count < 10)
                        {
                            lostExamples.Add(reason.Part.Text + "   before: " + before);
                        }
                    }
                }
            }

            string result = "programs: " + Programs.ToString(CultureInfo.InvariantCulture)
                + "\nreasons built: " + reasons.Count.ToString(CultureInfo.InvariantCulture)
                + "\nreasons whose named facts do not decide the part by themselves: " + undecided.Count.ToString(CultureInfo.InvariantCulture)
                + "\nreasons that name no fact: " + emptyReason.ToString(CultureInfo.InvariantCulture)
                + "\nof which the text before named a fact: " + lost.ToString(CultureInfo.InvariantCulture) + "\n" + string.Join("\n", lostExamples)
                + "\nreasons whose text changed against the text before: " + changed.ToString(CultureInfo.InvariantCulture)
                + "\nexamples of a changed text:\n" + string.Join("\n", examples)
                + "\nwhere the undecided reasons come from: " + string.Join(", ", categories.Select(pair => pair.Key + "=" + pair.Value.ToString(CultureInfo.InvariantCulture)))
                + "\nexamples that do not decide:\n" + string.Join("\n", undecided.Take(30)) + "\n";
            if (Environment.GetEnvironmentVariable("UGG_REASON_CHECK_FILE") is { Length: > 0 } file)
            {
                await File.WriteAllTextAsync(file, result, TestContext.Current.CancellationToken).ConfigureAwait(true);
            }

            Assert.Empty(undecided);
        }
    }
}
