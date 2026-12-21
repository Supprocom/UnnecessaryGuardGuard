using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Guards
{
    /// <summary>Runs the (i) and (iv) facts on the real marked lines of the S-ANALYZER twins (canonical cases) and checks the claimed catches.</summary>
    public sealed class OtherCodeTwinTests
    {
        public static TheoryData<string, string, string> Claimed => new()
        {
            { "CC-0651", "StateAdvancedByTheMethod", "None" },
            { "CC-0654", "StateAdvancedByTheMethod", "None" },
            { "CC-0676", "StateAdvancedByTheMethod", "None" },
            { "CC-1002", "StateAdvancedByTheMethod", "None" },
            { "CC-1071", "StateAdvancedByTheMethod", "None" },
            { "CC-1072", "StateAdvancedByTheMethod", "None" },
            { "CC-1151", "StateAdvancedByTheMethod", "None" },
            { "CC-1152", "StateAdvancedByTheMethod", "None" },
            { "CC-1155", "StateAdvancedByTheMethod", "None" },
            { "CC-1156", "StateAdvancedByTheMethod", "None" },
            { "CC-1158", "SetFilledByTheTest", "None" },
            { "CC-0653", "CountedBeforeTheExit", "None" },
            { "CC-0648", "BitmaskSetByTheMethod", "None" },
            { "CC-0414", "LaterCallIteratesTheSame", "None" },
            { "CC-0420", "BitmaskSetByTheMethod", "None" },
            { "CC-0424", "EntriesWrittenExplicitly", "None" },
            { "CC-1053", "LaterLoopOverTheSame", "None" },
            { "CC-0970", "CountedBeforeTheExit", "None" },
            { "CC-1055", "StateAdvancedByTheMethod", "None" },
            { "CC-1062", "StateAdvancedByTheMethod", "None" },
            { "CC-1016", "", "FallThroughTraces" },
            { "CC-0995", "AnotherMethodHandlesTheKind", "None" },
            { "CC-1013", "StateAdvancedByTheMethod", "None" },
            { "CC-1037", "TheConditionDoesTheWork", "None" },
            { "CC-1017", "", "FallThroughTraces" },
            { "CC-1034", "", "FallThroughTraces" },
            { "CC-1039", "", "FallThroughTraces" },
            { "CC-1040", "", "FallThroughTraces" },
            { "CC-1059", "", "FallThroughTraces" },
            { "CC-1079", "EveryCallerProcessedItFirst", "None" },
            { "CC-1082", "EveryCallerProcessedItFirst", "None" },
            { "CC-1083", "EveryCallerProcessedItFirst", "None" },
            { "CC-1084", "EveryCallerProcessedItFirst", "None" },
            { "CC-1085", "EveryCallerProcessedItFirst", "None" },
            { "CC-1100", "EveryCallerProcessedItFirst", "None" },
            { "CC-1101", "EveryCallerProcessedItFirst", "None" },
            { "CC-1102", "EveryCallerProcessedItFirst", "None" },
            { "CC-1103", "EveryCallerProcessedItFirst", "None" },
            { "CC-1051", "AnotherLoopConsumesTheElements", "None" },
            { "CC-0982", "", "StatusTraced" },
            { "CC-1221", "", "ExhaustionTraced" },
        };

        [Theory]
        [MemberData(nameof(Claimed))]
        public void TheTwinIsCaughtByItsOwnFact(string id, string handled, string traced)
        {
            var (actualHandled, actualTraced, _) = Run(id);
            Assert.Contains(handled, actualHandled, StringComparison.Ordinal);
            Assert.Equal(traced, actualTraced);
        }

        public static TheoryData<string, string> RouteClaimed => new()
        {
            { "CC-0656", "EnclosingLoopRerunsIt" },
            { "CC-0673", "EarlierLoopWritesTheSameOutputs" },
            { "CC-1074", "LaterMethodReadsTheSameCollection" },
            { "CC-1076", "LaterMethodReadsTheSameCollection" },
            { "CC-1173", "CallerLoopsToFixpoint" },
        };

        [Theory]
        [MemberData(nameof(RouteClaimed))]
        public void TheOtherRouteIsShown(string id, string route) => Assert.Equal(route, Run(id).Item3);

        [Theory]
        [InlineData("CC-1137")]
        [InlineData("CC-1139")]
        [InlineData("CC-1141")]
        [InlineData("CC-1095")]
        [InlineData("CC-1140")]
        [InlineData("CC-1161")]
        [InlineData("CC-1109")]
        [InlineData("CC-1112")]
        [InlineData("CC-1168")]
        [InlineData("CC-1190")]
        public void ThePositivesShowNoOtherCodeAndNoRoute(string id)
        {
            var (handled, traced, route) = Run(id);
            Assert.Equal(("None", "None", "None"), (handled, traced, route));
        }

        [Fact]
        public void DumpEveryTwin()
        {
            var path = Environment.GetEnvironmentVariable("UGG_TWIN_DUMP");
            if (path is null)
            {
                return;
            }

            var ids = ("CC-0648 CC-0653 CC-0656 CC-0673 CC-0970 CC-0995 CC-1037 CC-1051 CC-1053 CC-1055 CC-1062 CC-1074 CC-1076 CC-1099 CC-1146 CC-1173 "
                + "CC-0651 CC-0654 CC-0676 CC-1002 CC-1013 CC-1071 CC-1072 CC-1151 CC-1152 CC-1155 CC-1156 CC-1158 "
                + "CC-0982 CC-1016 CC-1017 CC-1034 CC-1039 CC-1040 CC-1059 CC-1221 CC-0414 CC-0420 CC-0424 CC-1124 "
                + "CC-1079 CC-1082 CC-1083 CC-1084 CC-1085 CC-1100 CC-1101 CC-1102 CC-1103 CC-1137 CC-1139 CC-1141 CC-1095 CC-1140 CC-1161 CC-1109 CC-1112 CC-1168 CC-1190").Split(' ');
            var lines = ids.Select(id =>
            {
                try
                {
                    var (handled, traced, route) = Run(id);
                    return id + "\t" + handled + "\t" + traced + "\t" + route;
                }
#pragma warning disable CA1031 // the dump records every failure of a twin as its own row
                catch (Exception exception)
                {
                    return id + "\tERROR " + exception.GetType().Name + " " + exception.Message.Replace('\n', ' ');
                }
#pragma warning restore CA1031
            });
            System.IO.File.WriteAllLines(path, lines);
        }

        private static IEnumerable<Type> LoadableTypes()
        {
            try
            {
                return typeof(OtherCodeTwinTests).Assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException exception)
            {
                return exception.Types.OfType<Type>();
            }
        }

        private static string SourceOf(string id)
        {
            var field = LoadableTypes()
                .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
                .First(candidate => string.Equals(candidate.Name, "Source" + id[3..], StringComparison.Ordinal));
            return (string)field.GetRawConstantValue()!;
        }

        private static (string, string, string) Run(string id)
        {
            var references = new List<MetadataReference>
            {
                MetadataReference.CreateFromFile(typeof(Compilation).Assembly.Location),
                MetadataReference.CreateFromFile(typeof(CSharpCompilation).Assembly.Location),
            };
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default with { ExtraReferences = references }, SourceOf(id));
            var tree = compilation.SyntaxTrees.First();
            var text = tree.GetText();
            var marked = text.Lines.First(line => line.ToString().Contains("// <- MUST-", StringComparison.Ordinal));
            var token = tree.GetRoot().FindToken(marked.Start + marked.ToString().Length - marked.ToString().TrimStart().Length);
            var statement = token.Parent!.AncestorsAndSelf().OfType<IfStatementSyntax>().First();
            var model = compilation.GetSemanticModel(tree);
            var conditional = (IConditionalOperation)model.GetOperation(statement)!;
            var exiting = GuardWalker.SkipExitOf(conditional.WhenTrue) is not null || ThrowExits.EndsInThrow(conditional.WhenTrue) ? conditional.WhenTrue : conditional.WhenFalse ?? conditional.WhenTrue;
            var region = GuardWalker.RegionOf(conditional);
            return (string.Join("+", OtherCodeHandles.All(compilation, conditional, exiting, region)) is { Length: > 0 } all ? all : "None", TracedExit.Find(compilation, conditional, exiting, region).ToString(), OtherRouteToTheElement.Find(compilation, conditional, region).ToString());
        }
    }
}
