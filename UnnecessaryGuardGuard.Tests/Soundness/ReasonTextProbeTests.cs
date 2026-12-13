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
    }
}
