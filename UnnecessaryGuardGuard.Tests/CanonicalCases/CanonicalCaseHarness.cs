using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using UnnecessaryGuardGuard.Tests.Harness;
using UnnecessaryGuardGuard.Tests.Typing;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    internal static class CanonicalCaseHarness
    {
        internal enum Verdict
        {
            MustFire,
            MustNotFire,

            /// <summary>
            /// A MUST-NOT-FIRE case whose marked line is a guard that is needed or might be needed, and whose expectation
            /// forbids Class 1 and 2 there. The README states their number.
            /// </summary>
            MustNotFireNeededGuard,
        }

        internal enum Expectation
        {
            LimitOrChoice,
            LimitOrClamp,
            LimitAndClamp,
            LimitAndNoClass12,
            LimitAndNarrowing,
            LimitAndSkip,
            Class3Narrowing,
            SilentReplace,
            SilentClamp,
            SilentSkip,
            SilentSwallow,
            Class1Or2ImpliedError,
            Class1NeverTrue,
            Class1NeverTrueNoClass1Or2OnSilent,
            Class1Redundant,
            Class1AlwaysTrue,
            Class1PartlyRedundant,
            Class2LoopInvariant,
            Class2Duplicated,
            NoLimit,
            NoClass3,
            NoClass3Or7,
            NoErrorOrWarning,
            NoClass1Or2,
            SilentReplaceOrUnnecessaryGuard,
            Class1Implied,
            NoClass4,
            RightDropWarning,
            RightUntypedReadError,
            Class6PropagatesNonFinite,
            RightLimitError,
            InfoOnlyClass3,
            InfoOnlyClass7,
            NoDropAtAnySeverity,
            NoFindingAtAnySeverity,
            OtherFindingClass12NotClass3,
            OtherFindingClass7NotClass3,
            LimitNamedConstantMessage,

            /// <summary>UGG3102 at Warning: a catch that returns a fixed value and records nothing of the exception.</summary>
            SilentReject,

            /// <summary>No UGG7 finding on the marked lines at any severity: the limit is traced (owner, 23 Dec).</summary>
            NoLimitAtAnySeverity,

            /// <summary>No UGG7001..7004 finding on the marked lines at any severity; UGG7006 at Information is allowed.</summary>
            NoLimitExceptMissingHalf,

            /// <summary>No Class 3 finding on the marked lines at any severity: the skip is recorded (PR-M twins, 23 Dec).</summary>
            NoClass3AtAnySeverity,
            NoClass123,
            ThrownAwayWorkAlone,
            NoThrownAwayWork,
            NoThrownAwayWorkOrSkip,

            /// <summary>UGG3004 on the cited lines: an override there covers nothing.</summary>
            StaleOverride,

            /// <summary>No UGG3004 on the cited lines: every override there covers a finding.</summary>
            NoStaleOverride,

            /// <summary>UGG4002 at Warning: a number from bytes sizes an allocation.</summary>
            UntypedNumberSizes,

            /// <summary>UGG4002 at Information: a number from bytes is used as an index, offset or length.</summary>
            UntypedNumberIndexes,

            /// <summary>No UGG4002 at any severity.</summary>
            NoUntypedNumber,

            /// <summary>UGG7006 at Information asking for a log or a throw.</summary>
            MissingLimitTrace,

            /// <summary>UGG7006 at Information asking for configuration.</summary>
            MissingLimitConfiguration,

            /// <summary>No UGG7006 at any severity on the target lines.</summary>
            NoMissingLimitHalf,

            /// <summary>UGG7001 (>= Warning) on the target line and no UGG7006 at any severity on the cited lines.</summary>
            LiteralLimitWithoutMissingHalf,

            /// <summary>UGG7001 at Information and no Class 7 Warning or Error on the target line; a narrowing finding beside it is allowed.</summary>
            InfoLimitBesideNarrowing,
        }

        private static readonly Lazy<PortableExecutableReference> AliasHelperReference = new(BuildAliasHelperReference);
        private static readonly Lazy<ImmutableArray<MetadataReference>> RoslynReferences = new(() =>
            ImmutableArray.Create<MetadataReference>(
                MetadataReference.CreateFromFile(typeof(Compilation).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(CSharpCompilation).Assembly.Location)));

        private const string ReferencedProjectName = "ReferencedProject";

        /// <summary>What one analysis needs: a case's main source, the files beside it and how its project is built.</summary>
        internal sealed record Input
        {
            public required string Source { get; init; }

            public IReadOnlyList<string> FurtherSources { get; init; } = Array.Empty<string>();

            public string? ReferencingProject { get; init; }

            public string? ReferencedProject { get; init; }

            public IReadOnlyList<string> Libraries { get; init; } = Array.Empty<string>();

            public bool ExternAlias { get; init; }

            public bool IsPackable { get; init; }

            public bool RoslynReferences { get; init; }

            public bool IsExecutable { get; init; }
        }

        public static async Task VerifyAsync(
            string caseId,
            Verdict verdict,
            Expectation expectation,
            string source,
            string? referencingProjectSource = null,
            bool externAlias = false,
            bool isPackable = false,
            bool roslynReferences = false,
            bool eitherMarkedLine = false,
            bool isExecutable = false,
            string[]? libraries = null,
            string? referencedProjectSource = null)
        {
            CheckNeededGuard(caseId, verdict, expectation);
            var input = new Input
            {
                Source = source,
                ReferencingProject = referencingProjectSource,
                ReferencedProject = referencedProjectSource,
                Libraries = libraries ?? Array.Empty<string>(),
                ExternAlias = externAlias,
                IsPackable = isPackable,
                RoslynReferences = roslynReferences,
                IsExecutable = isExecutable,
            };
            var diagnostics = await AnalyzeAsync(string.Create(CultureInfo.InvariantCulture, $"[{caseId}] ({verdict} / {expectation})"), input).ConfigureAwait(false);
            Conclude(caseId, verdict, expectation, diagnostics, source, RecordedMissIds.Value, eitherMarkedLine);
        }

        /// <summary>
        /// One compilation and one run of the analyzer. Gives the findings in the main source and those without a place;
        /// a source that doesn't compile fails under <paramref name="label"/>.
        /// </summary>
        internal static async Task<ImmutableArray<Diagnostic>> AnalyzeAsync(string label, Input input)
        {
            var extraRefs = new List<MetadataReference>();
            if (input.ExternAlias)
            {
                extraRefs.Add(AliasHelperReference.Value);
            }

            if (input.RoslynReferences)
            {
                extraRefs.AddRange(RoslynReferences.Value);
            }

            // Referenced assemblies of the case's own, one for each source; "CanonicalCaseAssembly" is the name they may share internals with.
            foreach (var (library, index) in input.Libraries.Select((library, index) => (library, index)))
            {
                extraRefs.Add(InMemoryLibrary.Build(string.Create(CultureInfo.InvariantCulture, $"Library{index}"), library));
            }

            var projectReferences = new List<string>();
            if (input.ReferencedProject is not null)
            {
                // Another project of the solution, which the case's project references.
                extraRefs.Add(InMemoryLibrary.Build(ReferencedProjectName, input.ReferencedProject));
                projectReferences.Add(ReferencedProjectName);
            }

            var options = HarnessOptions.Default with
            {
                ProjectReferences = projectReferences,
                AssemblyName = input.ReferencingProject is null ? "CanonicalCaseAssembly" : "ProjectA",
                IsPackable = input.IsPackable,
                OutputKind = input.IsExecutable ? OutputKind.ConsoleApplication : OutputKind.DynamicallyLinkedLibrary,
                ExtraReferences = extraRefs,
            };

            var compilation = AnalyzerHarness.Compile(options, input.FurtherSources.Prepend(input.Source).ToArray());
            var (compilerErrors, allDiagnostics) = await AnalyzerHarness
                .CompileAndAnalyzeAsync(compilation, options, ImmutableArray.Create<DiagnosticAnalyzer>(new UggAnalyzer()))
                .ConfigureAwait(false);
            CheckCompiles(label, compilerErrors);
            AnalyzerHarness.FailOnAnalyzerCrash(allDiagnostics);
            if (input.ReferencingProject is not null)
            {
                CompileReferencingProject(label, compilation, input.ReferencingProject);
            }

            var main = compilation.SyntaxTrees[0];
            return allDiagnostics
                .Where(d => !string.Equals(d.Id, DiagnosticIds.Summary, StringComparison.Ordinal) && (d.Location.SourceTree is null || d.Location.SourceTree == main))
                .ToImmutableArray();
        }

        internal static void CheckNeededGuard(string caseId, Verdict verdict, Expectation expectation) =>
            Assert.True(
                verdict != Verdict.MustNotFireNeededGuard
                    || expectation is Expectation.NoClass1Or2 or Expectation.NoErrorOrWarning or Expectation.NoFindingAtAnySeverity or Expectation.NoClass123,
                caseId + " is counted as a needed guard but its expectation does not forbid Class 1 and 2");

        /// <summary>Case IDs that fired as expected misses in this run (a listed MUST-FIRE case whose finding is absent).</summary>
        internal static readonly ConcurrentQueue<string> ExpectedMisses = new();

        private const string DualMarkedBreach = "Unexpected Error or Warning on a MUST-NOT-FIRE line inside a dual-marked MUST-FIRE case.";

        internal static readonly Lazy<IReadOnlySet<string>> RecordedMissIds = new(() => LoadRecordedMissIds());

        private static HashSet<string> LoadRecordedMissIds()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "CanonicalCases", "RecordedMisses.txt");
            return File.ReadAllLines(path)
                .Select(line => line.Trim())
                .Where(line => line.Length > 0 && !line.StartsWith('#'))
                .ToHashSet(StringComparer.Ordinal);
        }

        /// <summary>
        /// Judges one case. A MUST-FIRE case listed in <paramref name="recordedMisses"/> whose finding is absent passes and is recorded;
        /// a listed case that passes fails (the list must not go stale); any other failure of a listed case still fails.
        /// </summary>
        internal static void Conclude(
            string caseId,
            Verdict verdict,
            Expectation expectation,
            ImmutableArray<Diagnostic> diagnostics,
            string source,
            IReadOnlySet<string> recordedMisses,
            bool eitherMarkedLine = false)
        {
            var (citedLines, mustFireLines, mustNotFireLines) = ParseLines(source);
            var failureReason = EvaluateMarked(verdict, expectation, diagnostics, citedLines, mustFireLines, mustNotFireLines, eitherMarkedLine);
            bool listed = recordedMisses.Contains(caseId);
            if (failureReason is null)
            {
                if (listed)
                {
                    Assert.Fail(string.Create(CultureInfo.InvariantCulture, $"{caseId} is listed as a recorded miss but now fires: remove it from RecordedMisses.txt"));
                }

                return;
            }

            if (listed
                && verdict == Verdict.MustFire
                && !string.Equals(failureReason, DualMarkedBreach, StringComparison.Ordinal)
                && !(mustNotFireLines.Count > 0 && HasOn(diagnostics, mustNotFireLines, AtLeastWarning)))
            {
                ExpectedMisses.Enqueue(caseId);
                Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"RECORDED_MISS {caseId} ({expectation}): {failureReason}"));
                return;
            }

            FailExpectation(caseId, verdict, expectation, failureReason, diagnostics, citedLines, mustFireLines, mustNotFireLines);
        }

        private static void CheckCompiles(string label, ImmutableArray<Diagnostic> compilerErrors)
        {
            if (!compilerErrors.IsEmpty)
            {
                var errorText = string.Join("\n", compilerErrors.Select(FormatCompilerError));
                Assert.Fail(string.Create(CultureInfo.InvariantCulture, $"{label} COMPILE_ERROR:\n{errorText}"));
            }
        }

        private static void CompileReferencingProject(string label, CSharpCompilation compilationA, string sourceB)
        {
            using var peStream = new MemoryStream();
            var emitResult = compilationA.Emit(peStream);
            if (!emitResult.Success)
            {
                var emitErrors = string.Join("\n", emitResult.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Select(FormatCompilerError));
                Assert.Fail(string.Create(CultureInfo.InvariantCulture, $"{label} COMPILE_ERROR (ProjectA emit):\n{emitErrors}"));
            }

            peStream.Position = 0;
            var projectARef = MetadataReference.CreateFromStream(peStream);
            var optionsB = HarnessOptions.Default with
            {
                AssemblyName = "ProjectB",
                IsPackable = false,
                OutputKind = OutputKind.DynamicallyLinkedLibrary,
                ProjectReferences = new[] { "ProjectA" },
                ExtraReferences = new MetadataReference[] { projectARef },
            };
            var compilationB = AnalyzerHarness.Compile(optionsB, sourceB);
            var errorsB = AnalyzerHarness.CompilerErrors(compilationB);
            if (!errorsB.IsEmpty)
            {
                var errorTextB = string.Join("\n", errorsB.Select(FormatCompilerError));
                Assert.Fail(string.Create(CultureInfo.InvariantCulture, $"{label} COMPILE_ERROR (ProjectB):\n{errorTextB}"));
            }
        }

        private static void FailExpectation(
            string caseId,
            Verdict verdict,
            Expectation expectation,
            string failureReason,
            ImmutableArray<Diagnostic> diagnostics,
            HashSet<int> citedLines,
            HashSet<int> mustFireLines,
            HashSet<int> mustNotFireLines)
        {
            var report = new StringBuilder();
            report.AppendLine(CultureInfo.InvariantCulture, $"[{caseId}] ({verdict} / {expectation}) EXPECTATION_FAILED: {failureReason}");
            report.AppendLine(CultureInfo.InvariantCulture, $"See the source: dotnet UnnecessaryGuardGuard.Tests.dll case {caseId.Replace("CC-", string.Empty, StringComparison.Ordinal)}");
            report.AppendLine(CultureInfo.InvariantCulture, $"MustFire lines: [{string.Join(", ", mustFireLines.OrderBy(x => x))}] | MustNotFire lines: [{string.Join(", ", mustNotFireLines.OrderBy(x => x))}] | Cited lines: [{string.Join(", ", citedLines.OrderBy(x => x))}]");
            if (diagnostics.IsEmpty)
            {
                report.AppendLine("Actual UGG output: <none>");
            }
            else
            {
                report.AppendLine("Actual UGG output:");
                foreach (var d in diagnostics)
                {
                    var line = LineOf(d);
                    var tag = mustFireLines.Contains(line)
                        ? "MUST-FIRE"
                        : mustNotFireLines.Contains(line)
                            ? "MUST-NOT-FIRE"
                            : citedLines.Contains(line)
                                ? "CITED"
                                : "WRAPPER";
                    report.AppendLine(CultureInfo.InvariantCulture, $"  {d.Id} | {d.Severity} | line {line} ({tag}) | {d.GetMessage(CultureInfo.InvariantCulture)}");
                }
            }

            Assert.Fail(report.ToString());
        }

        /// <summary>
        /// A MUST-FIRE case with marked lines passes only if its expectation holds at EACH marked line on its own; a finding on an unmarked
        /// cited line never counts. <paramref name="eitherMarkedLine"/> (declared on the case, set only where its recorded verdict says
        /// "at either marked line") lets one marked line that satisfies the expectation be enough. MUST-NOT-FIRE is judged as before.
        /// </summary>
        internal static string? EvaluateMarked(
            Verdict verdict,
            Expectation expectation,
            ImmutableArray<Diagnostic> diagnostics,
            HashSet<int> citedLines,
            HashSet<int> mustFireLines,
            HashSet<int> mustNotFireLines,
            bool eitherMarkedLine)
        {
            if (verdict != Verdict.MustFire || mustFireLines.Count == 0)
            {
                return Evaluate(verdict, expectation, diagnostics, citedLines, mustFireLines, mustNotFireLines, null);
            }

            string? firstFailure = null;
            foreach (var line in mustFireLines.OrderBy(x => x))
            {
                var failure = Evaluate(verdict, expectation, diagnostics, citedLines, mustFireLines, mustNotFireLines, new HashSet<int> { line });
                if (failure is null)
                {
                    if (eitherMarkedLine)
                    {
                        return null;
                    }

                    continue;
                }

                if (!eitherMarkedLine)
                {
                    return string.Create(CultureInfo.InvariantCulture, $"{failure} (at marked line {line})");
                }

                firstFailure ??= failure;
            }

            return eitherMarkedLine ? firstFailure : null;
        }

        private static string? Evaluate(
            Verdict verdict,
            Expectation expectation,
            ImmutableArray<Diagnostic> diagnostics,
            HashSet<int> citedLines,
            HashSet<int> mustFireLines,
            HashSet<int> mustNotFireLines,
            HashSet<int>? onlyMarkedLine)
        {
            var wholeRegion = mustNotFireLines.Count > 0 && mustFireLines.Count > 0 ? mustFireLines : citedLines;
            var fireRegion = onlyMarkedLine ?? wholeRegion;
            var exactFireLines = onlyMarkedLine ?? (mustFireLines.Count > 0 ? mustFireLines : citedLines);
            var forbidLines = mustNotFireLines.Count > 0 ? mustNotFireLines : citedLines;

            bool includeIfBody = verdict == Verdict.MustFire && mustNotFireLines.Count == 0;
            string? primary = expectation switch
            {
                Expectation.LimitOrChoice => HasLimit(diagnostics, fireRegion) ? null : "Expected Class 7 limit/choice finding (>= Warning) on target lines.",
                Expectation.LimitOrClamp => (HasLimit(diagnostics, fireRegion) || HasNarrowing(diagnostics, fireRegion, includeIfBody)) ? null : "Expected Class 7 or Class 3 finding (>= Warning) on target lines.",
                Expectation.LimitAndClamp => EvaluatePairWithMarkedCheck(HasLimit(diagnostics, wholeRegion), HasId(diagnostics, wholeRegion, "UGG3104", includeIfBody), onlyMarkedLine is null || HasLimit(diagnostics, fireRegion) || HasId(diagnostics, fireRegion, "UGG3104", includeIfBody), "Class 7 limit", "UGG3104 clamp"),
                Expectation.LimitAndNoClass12 => EvaluateLimitNoClass12(diagnostics, fireRegion),
                Expectation.LimitAndNarrowing => EvaluatePairWithMarkedCheck(HasLimit(diagnostics, wholeRegion), HasNarrowing(diagnostics, wholeRegion, includeIfBody), onlyMarkedLine is null || HasLimit(diagnostics, fireRegion) || HasNarrowing(diagnostics, fireRegion, includeIfBody), "Class 7 limit", "Class 3 narrowing"),
                Expectation.LimitAndSkip => EvaluatePairWithMarkedCheck(HasLimit(diagnostics, wholeRegion), HasId(diagnostics, wholeRegion, "UGG3105", includeIfBody), onlyMarkedLine is null || HasLimit(diagnostics, fireRegion) || HasId(diagnostics, fireRegion, "UGG3105", includeIfBody), "Class 7 limit", "UGG3105 skip"),
                Expectation.Class3Narrowing => HasNarrowing(diagnostics, exactFireLines, includeIfBody) ? null : "Expected Class 3 narrowing finding (>= Warning) on target line.",
                Expectation.SilentReject => HasId(diagnostics, exactFireLines, "UGG3102", includeIfBody) ? null : "Expected UGG3102 silent reject (>= Warning) on target line.",
                Expectation.SilentReplace => HasId(diagnostics, exactFireLines, "UGG3103", includeIfBody) ? null : "Expected UGG3103 silent replace (>= Warning) on target line.",
                Expectation.SilentClamp => HasId(diagnostics, exactFireLines, "UGG3104", includeIfBody) ? null : "Expected UGG3104 silent clamp (>= Warning) on target line.",
                Expectation.SilentSkip => HasId(diagnostics, exactFireLines, "UGG3105", includeIfBody) ? null : "Expected UGG3105 silent skip (>= Warning) on target line.",
                Expectation.SilentSwallow => HasId(diagnostics, exactFireLines, "UGG3106", includeIfBody) ? null : "Expected UGG3106 silent swallow (>= Warning) on target line.",
                Expectation.Class1Or2ImpliedError => HasOn(diagnostics, exactFireLines, d => IsClass1Or2(d) && AtLeastWarning(d)) ? null : "Expected Class 1 or Class 2 Error on target line.",
                Expectation.Class1NeverTrue or Expectation.Class1NeverTrueNoClass1Or2OnSilent => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG1001") && AtLeastWarning(d)) ? null : "Expected UGG1001 Error on target line.",
                Expectation.Class1AlwaysTrue => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG1005") && AtLeastWarning(d)) ? null : "Expected UGG1005 Error on target line.",
                Expectation.Class1Redundant => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG1002") && AtLeastWarning(d)) ? null : "Expected UGG1002 Error on target line.",
                Expectation.Class1PartlyRedundant => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG1003") && AtLeastWarning(d)) ? null : "Expected UGG1003 Error on target line.",
                Expectation.Class2LoopInvariant => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG2001") && AtLeastWarning(d)) ? null : "Expected UGG2001 Error on target line.",
                Expectation.Class2Duplicated => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG2002") && AtLeastWarning(d)) ? null : "Expected UGG2002 Error on target line.",
                Expectation.NoLimit => HasLimit(diagnostics, forbidLines) ? "Expected no UGG7* Error or Warning on target lines." : null,
                _ => EvaluateSecondary(expectation, diagnostics, fireRegion, exactFireLines, forbidLines, wholeRegion, includeIfBody),
            };

            return primary ?? SilentLinesBreach(verdict, expectation, diagnostics, mustNotFireLines);
        }

        private static string? EvaluateSecondary(
            Expectation expectation,
            ImmutableArray<Diagnostic> diagnostics,
            HashSet<int> fireRegion,
            HashSet<int> exactFireLines,
            HashSet<int> forbidLines,
            HashSet<int> wholeRegion,
            bool includeIfBody) =>
            expectation switch
            {
                Expectation.NoLimitAtAnySeverity => HasOn(diagnostics, forbidLines, d => IsClass(d, "UGG7") && !IsDotNetValue(d)) ? "Expected no UGG7* finding at any severity (other than .NET value Information) on target lines." : null,
                Expectation.NoLimitExceptMissingHalf => HasOn(diagnostics, forbidLines, d => IsClass(d, "UGG7") && !IsDotNetValue(d) && !(IsId(d, "UGG7006") && d.Severity == DiagnosticSeverity.Info)) ? "Expected no UGG7* finding at any severity (other than UGG7006 or .NET value Information) on target lines." : null,
                Expectation.NoClass3 => HasNarrowing(diagnostics, forbidLines) ? "Expected no Class 3 Error or Warning on target lines." : null,
                Expectation.NoClass3AtAnySeverity => HasOn(diagnostics, forbidLines, d => IsClass(d, "UGG3")) ? "Expected no Class 3 finding at any severity on target lines." : null,
                Expectation.NoDropAtAnySeverity => HasOn(diagnostics, forbidLines, d => IsId(d, "UGG3002")) ? "Expected no UGG3002 (a drop) at any severity on target lines." : null,
                Expectation.NoFindingAtAnySeverity => HasOn(diagnostics, forbidLines, d => !IsId(d, "UGG0001")) ? "Expected no finding of any ID on target lines." : null,
                Expectation.NoClass123 => HasOn(diagnostics, forbidLines, d => (IsClass1Or2(d) || IsClass(d, "UGG3")) && AtLeastWarning(d)) ? "Expected no Class 1, 2 or 3 Error or Warning on target lines." : null,
                Expectation.NoClass3Or7 => (HasLimit(diagnostics, forbidLines) || HasNarrowing(diagnostics, forbidLines)) ? "Expected no Class 3 or Class 7 Error or Warning on target lines." : null,
                Expectation.NoErrorOrWarning => HasOn(diagnostics, forbidLines, AtLeastWarning) ? "Expected no Error or Warning on target line." : null,
                Expectation.NoClass1Or2 => HasOn(diagnostics, forbidLines, d => IsClass1Or2(d) && AtLeastWarning(d)) ? "Expected no Class 1 or Class 2 Error or Warning on target line." : null,
                Expectation.SilentReplaceOrUnnecessaryGuard => (HasId(diagnostics, fireRegion, "UGG3103", includeIfBody) || HasOn(diagnostics, fireRegion, d => IsClass1Or2(d) && AtLeastWarning(d))) ? null : "Expected UGG3103 (>= Warning) or Class 1/2 (>= Warning) on target lines.",
                Expectation.Class1Implied => HasOn(diagnostics, exactFireLines, d => (IsId(d, "UGG1002") || IsId(d, "UGG1003")) && AtLeastWarning(d)) ? null : "Expected UGG1002 or UGG1003 Error on target line.",
                Expectation.NoClass4 => HasOn(diagnostics, forbidLines, d => IsClass(d, "UGG4") && AtLeastWarning(d)) ? "Expected no Class 4 Error or Warning on target line." : null,
                Expectation.RightDropWarning => HasId(diagnostics, exactFireLines, "UGG3002", includeIfBody) ? null : "Expected UGG3002 (>= Warning) on target line.",
                Expectation.RightUntypedReadError => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG4002") && AtLeastWarning(d)) ? null : "Expected UGG4002 (>= Warning) on target line.",
                Expectation.Class6PropagatesNonFinite => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG6003") && AtLeastWarning(d)) ? null : "Expected UGG6003 (>= Warning) on target line.",
                Expectation.RightLimitError => HasLimit(diagnostics, fireRegion) ? null : "Expected Class 7 limit (>= Warning) on target line.",
                Expectation.InfoOnlyClass3 => EvaluateInfoOnlyClass3(diagnostics, exactFireLines, includeIfBody),
                Expectation.InfoOnlyClass7 => EvaluateInfoOnlyClass7(diagnostics, exactFireLines, includeIfBody),
                Expectation.OtherFindingClass12NotClass3 => EvaluateOtherFinding(diagnostics, exactFireLines, d => IsClass1Or2(d) && AtLeastWarning(d), "Class 1/2", includeIfBody),
                Expectation.OtherFindingClass7NotClass3 => EvaluateOtherFinding(diagnostics, exactFireLines, d => IsClass(d, "UGG7") && AtLeastWarning(d), "Class 7", includeIfBody),
                Expectation.LimitNamedConstantMessage => EvaluateNamedConstantLimit(diagnostics, fireRegion),
                Expectation.ThrownAwayWorkAlone => EvaluateThrownAway(diagnostics, exactFireLines),
                Expectation.NoThrownAwayWork => HasOn(diagnostics, forbidLines, d => IsId(d, "UGG8001")) ? "Expected no UGG8001 on target line." : null,
                Expectation.NoThrownAwayWorkOrSkip => HasOn(diagnostics, forbidLines, d => IsId(d, "UGG8001") || IsId(d, "UGG3105")) ? "Expected no UGG8001 and no UGG3105 on target line." : null,
                Expectation.StaleOverride => HasId(diagnostics, exactFireLines, "UGG3004", includeIfBody) ? null : "Expected UGG3004 on the cited lines.",
                Expectation.NoStaleOverride => HasOn(diagnostics, forbidLines, d => IsId(d, "UGG3004")) ? "Expected no UGG3004 on the cited lines." : null,
                Expectation.InfoLimitBesideNarrowing => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG7001") && d.Severity == DiagnosticSeverity.Info, includeIfBody)
                    && !HasOn(diagnostics, exactFireLines, d => IsClass(d, "UGG7") && AtLeastWarning(d), includeIfBody)
                        ? null
                        : "Expected UGG7001 (Information) and no Class 7 Warning/Error on target line.",
                _ => EvaluateUntypedNumber(expectation, diagnostics, exactFireLines, forbidLines, wholeRegion),
            };

        private static string? EvaluateUntypedNumber(
            Expectation expectation,
            ImmutableArray<Diagnostic> diagnostics,
            HashSet<int> exactFireLines,
            HashSet<int> forbidLines,
            HashSet<int> wholeRegion) =>
            expectation switch
            {
                Expectation.UntypedNumberSizes => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG4002") && AtLeastWarning(d)) ? null : "Expected UGG4002 (>= Warning) on target line.",
                Expectation.UntypedNumberIndexes => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG4002") && !AtLeastWarning(d)) ? null : "Expected UGG4002 (Information) on target line.",
                Expectation.NoUntypedNumber => HasOn(diagnostics, forbidLines, d => IsId(d, "UGG4002")) ? "Expected no UGG4002 on target line." : null,
                _ => EvaluateMissingLimitHalf(expectation, diagnostics, exactFireLines, forbidLines, wholeRegion),
            };

        private static string? EvaluateMissingLimitHalf(
            Expectation expectation,
            ImmutableArray<Diagnostic> diagnostics,
            HashSet<int> exactFireLines,
            HashSet<int> forbidLines,
            HashSet<int> wholeRegion) =>
            expectation switch
            {
                Expectation.MissingLimitTrace => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG7006") && d.Severity == DiagnosticSeverity.Info && d.GetMessage(CultureInfo.InvariantCulture).Contains("Consider logging or throwing there.", StringComparison.Ordinal))
                    ? null
                    : "Expected UGG7006 (Information) asking to log or throw on target line.",
                Expectation.MissingLimitConfiguration => HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG7006") && d.Severity == DiagnosticSeverity.Info && d.GetMessage(CultureInfo.InvariantCulture).Contains("Consider taking it from configuration.", StringComparison.Ordinal))
                    ? null
                    : "Expected UGG7006 (Information) asking for configuration on target line.",
                Expectation.NoMissingLimitHalf => HasOn(diagnostics, forbidLines, d => IsId(d, "UGG7006"))
                    ? "Expected no UGG7006 at any severity on target line."
                    : null,
                Expectation.LiteralLimitWithoutMissingHalf => EvaluateLiteralLimitWithoutMissingHalf(diagnostics, exactFireLines, wholeRegion),
                _ => throw new InvalidOperationException("Unhandled expectation."),
            };

        private static string? EvaluateLiteralLimitWithoutMissingHalf(
            ImmutableArray<Diagnostic> diagnostics,
            HashSet<int> exactFireLines,
            HashSet<int> wholeRegion)
        {
            bool hasLiteral = HasOn(diagnostics, exactFireLines, d => IsId(d, "UGG7001") && AtLeastWarning(d));
            bool hasMissingHalf = HasOn(diagnostics, wholeRegion, d => IsId(d, "UGG7006"));
            return hasLiteral && !hasMissingHalf
                ? null
                : string.Create(CultureInfo.InvariantCulture, $"Expected UGG7001 (>= Warning) (got={hasLiteral}) and no UGG7006 (got={hasMissingHalf}) on target lines.");
        }

        // A must-fire case may also mark lines that stay silent.
        private static string? SilentLinesBreach(Verdict verdict, Expectation expectation, ImmutableArray<Diagnostic> diagnostics, HashSet<int> mustNotFireLines)
        {
            if (verdict != Verdict.MustFire || mustNotFireLines.Count == 0)
            {
                return null;
            }

            Func<Diagnostic, bool> forbidden = expectation == Expectation.Class1NeverTrueNoClass1Or2OnSilent
                ? d => IsClass1Or2(d) && AtLeastWarning(d)
                : AtLeastWarning;
            return HasOn(diagnostics, mustNotFireLines, forbidden) ? DualMarkedBreach : null;
        }

        private static string? EvaluatePair(bool firstOk, bool secondOk, string firstLabel, string secondLabel) =>
            firstOk && secondOk
                ? null
                : string.Create(CultureInfo.InvariantCulture, $"Expected both {firstLabel} (got={firstOk}) and {secondLabel} (got={secondOk}) on target lines.");

        private static string? EvaluatePairWithMarkedCheck(bool firstOk, bool secondOk, bool markedOk, string firstLabel, string secondLabel)
        {
            if (!markedOk)
            {
                return string.Create(CultureInfo.InvariantCulture, $"Expected {firstLabel} or {secondLabel} on marked line.");
            }

            return EvaluatePair(firstOk, secondOk, firstLabel, secondLabel);
        }

        private static string? EvaluateLimitNoClass12(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines)
        {
            bool hasLimit = HasLimit(diagnostics, lines);
            bool hasClass12 = HasOn(diagnostics, lines, d => IsClass1Or2(d) && AtLeastWarning(d));
            return hasLimit && !hasClass12
                ? null
                : string.Create(CultureInfo.InvariantCulture, $"Expected Class 7 limit (got={hasLimit}) and no Class 1/2 Error/Warning (got={hasClass12}) on target lines.");
        }

        private static string? EvaluateInfoOnlyClass3(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines, bool includeIfBody)
        {
            bool hasInfo = HasOn(diagnostics, lines, d => IsClass(d, "UGG3") && d.Severity == DiagnosticSeverity.Info, includeIfBody);
            bool hasWarnOrErr = HasNarrowing(diagnostics, lines, includeIfBody);
            return hasInfo && !hasWarnOrErr
                ? null
                : string.Create(CultureInfo.InvariantCulture, $"Expected Class 3 Info (got={hasInfo}) and no Class 3 Warning/Error (got={hasWarnOrErr}) on target line.");
        }

        private static string? EvaluateInfoOnlyClass7(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines, bool includeIfBody)
        {
            bool hasInfo = HasOn(diagnostics, lines, d => IsClass(d, "UGG7") && d.Severity == DiagnosticSeverity.Info, includeIfBody);
            bool hasWarnOrErr = HasOn(diagnostics, lines, d => (IsClass(d, "UGG7") || IsClass(d, "UGG3")) && AtLeastWarning(d), includeIfBody);
            return hasInfo && !hasWarnOrErr
                ? null
                : string.Create(CultureInfo.InvariantCulture, $"Expected Class 7 Info (got={hasInfo}) and no Class 7 or Class 3 Warning/Error (got={hasWarnOrErr}) on target line.");
        }

        private static string? EvaluateOtherFinding(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines, Func<Diagnostic, bool> wanted, string wantedLabel, bool includeIfBody)
        {
            bool hasWanted = HasOn(diagnostics, lines, wanted, includeIfBody);
            bool hasClass3 = HasNarrowing(diagnostics, lines, includeIfBody);
            return hasWanted && !hasClass3
                ? null
                : string.Create(CultureInfo.InvariantCulture, $"Expected {wantedLabel} finding (got={hasWanted}) and no Class 3 Warning/Error (got={hasClass3}) on target line.");
        }

        // UGG8001 as a Warning, and no reject, skip or drop on the same exit at any severity.
        private static string? EvaluateThrownAway(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines)
        {
            bool thrownAway = HasOn(diagnostics, lines, d => IsId(d, "UGG8001") && d.Severity == DiagnosticSeverity.Warning);
            bool beside = HasOn(diagnostics, lines, d => IsId(d, "UGG3102") || IsId(d, "UGG3105") || IsId(d, "UGG3002"), includeEnclosingIfBody: true);
            return thrownAway && !beside
                ? null
                : string.Create(CultureInfo.InvariantCulture, $"Expected UGG8001 Warning (got={thrownAway}) and no UGG3102, UGG3105 or UGG3002 (got={beside}) on target line.");
        }

        private static string? EvaluateNamedConstantLimit(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines)
        {
            bool ok = HasOn(
                diagnostics,
                lines,
                d => IsId(d, "UGG7001")
                    && AtLeastWarning(d)
                    && d.GetMessage(CultureInfo.InvariantCulture) is var msg
                    && msg.Contains("the constant ", StringComparison.Ordinal)
                    && !msg.Contains("the literal ", StringComparison.Ordinal));
            return ok ? null : "Expected UGG7001 (>= Warning) naming 'the constant ...' (not 'the literal ...') on target line.";
        }

        private static bool HasLimit(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines) =>
            HasOn(diagnostics, lines, d => IsClass(d, "UGG7") && AtLeastWarning(d));

        private static bool HasNarrowing(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines, bool includeEnclosingIfBody = false) =>
            HasOn(diagnostics, lines, d => IsClass(d, "UGG3") && AtLeastWarning(d), includeEnclosingIfBody);

        private static bool HasId(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines, string id, bool includeEnclosingIfBody = false) =>
            HasOn(diagnostics, lines, d => IsId(d, id) && AtLeastWarning(d), includeEnclosingIfBody);

        private static bool HasOn(ImmutableArray<Diagnostic> diagnostics, HashSet<int> lines, Func<Diagnostic, bool> predicate, bool includeEnclosingIfBody = false)
        {
            foreach (var diagnostic in diagnostics)
            {
                if (!predicate(diagnostic))
                {
                    continue;
                }

                var span = diagnostic.Location.GetLineSpan();
                int startLine = span.StartLinePosition.Line + 1;
                int endLine = span.EndLinePosition.Line + 1;
                if (includeEnclosingIfBody
                    && diagnostic.Location.SourceTree?.GetRoot().FindNode(diagnostic.Location.SourceSpan).FirstAncestorOrSelf<Microsoft.CodeAnalysis.CSharp.Syntax.IfStatementSyntax>() is { } ifStmt
                    && (diagnostic.Location.SourceSpan == Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(ifStmt.IfKeyword.SpanStart, ifStmt.CloseParenToken.Span.End)
                        || diagnostic.Location.SourceSpan == ifStmt.Condition.Span))
                {
                    var ifSpan = ifStmt.GetLocation().GetLineSpan();
                    endLine = Math.Max(endLine, ifSpan.EndLinePosition.Line + 1);
                }

                for (int line = startLine; line <= endLine; line++)
                {
                    if (lines.Contains(line))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static int LineOf(Diagnostic diagnostic) =>
            diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1;

        private static bool AtLeastWarning(Diagnostic diagnostic) =>
            diagnostic.Severity is DiagnosticSeverity.Warning or DiagnosticSeverity.Error;

        private static bool IsId(Diagnostic diagnostic, string id) =>
            string.Equals(diagnostic.Id, id, StringComparison.Ordinal);

        private static bool IsClass(Diagnostic diagnostic, string prefix) =>
            diagnostic.Id.StartsWith(prefix, StringComparison.Ordinal);

        private static bool IsClass1Or2(Diagnostic diagnostic) =>
            IsClass(diagnostic, "UGG1") || IsClass(diagnostic, "UGG2");

        private static bool IsDotNetValue(Diagnostic d) =>
            d.Properties.ContainsKey(Analysis.DiagnosticProperties.DotNetValue);

        private static (HashSet<int> CitedLines, HashSet<int> MustFireLines, HashSet<int> MustNotFireLines) ParseLines(string source)
        {
            var cited = new HashSet<int>();
            var mustFire = new HashSet<int>();
            var mustNotFire = new HashSet<int>();
            var lines = source.Split('\n');
            bool inCited = false;
            for (int index = 0; index < lines.Length; index++)
            {
                int lineNumber = index + 1;
                string trimmed = lines[index].Trim();
                if (string.Equals(trimmed, "// BEGIN_CITED", StringComparison.Ordinal))
                {
                    inCited = true;
                    continue;
                }

                if (string.Equals(trimmed, "// END_CITED", StringComparison.Ordinal))
                {
                    inCited = false;
                    continue;
                }

                if (inCited)
                {
                    cited.Add(lineNumber);
                }

                if (lines[index].Contains("<- MUST-FIRE here", StringComparison.Ordinal))
                {
                    mustFire.Add(lineNumber);
                }

                if (lines[index].Contains("<- MUST-NOT-FIRE here", StringComparison.Ordinal))
                {
                    mustNotFire.Add(lineNumber);
                }
            }

            return (cited, mustFire, mustNotFire);
        }

        private static string FormatCompilerError(Diagnostic diagnostic)
        {
            var span = diagnostic.Location.GetLineSpan();
            int line = span.StartLinePosition.Line + 1;
            int col = span.StartLinePosition.Character + 1;
            return string.Create(CultureInfo.InvariantCulture, $"  line {line}:{col} {diagnostic.Id}: {diagnostic.GetMessage(CultureInfo.InvariantCulture)}");
        }

        private static PortableExecutableReference BuildAliasHelperReference()
        {
            const string helperSource = """
                namespace Name1
                {
                    public static class ArgumentOutOfRangeException
                    {
                        public static void ThrowIfLessThan<T>(T value, T other, string? paramName = null)
                        {
                        }
                    }
                }

                namespace Name2
                {
                    public static class ArgumentOutOfRangeException
                    {
                        public static void ThrowIfLessThan<T>(T value, T other, string? paramName = null)
                        {
                        }
                    }
                }
                """;
            var options = HarnessOptions.Default with
            {
                AssemblyName = "AliasHelperAssembly",
                OutputKind = OutputKind.DynamicallyLinkedLibrary,
            };
            var compilation = AnalyzerHarness.Compile(options, helperSource);
            using var peStream = new MemoryStream();
            var result = compilation.Emit(peStream);
            Assert.True(result.Success, "Failed to emit AliasHelperAssembly.");
            peStream.Position = 0;
            return MetadataReference.CreateFromStream(
                peStream,
                new MetadataReferenceProperties(MetadataImageKind.Assembly, ImmutableArray.Create("value6", "value3", "value1")));
        }
    }
}
