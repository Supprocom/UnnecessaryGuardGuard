using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>Builds the <c>dotnet test</c> arguments that run one test class and write one TRX file (spec 10.4).</summary>
    internal static class TestCommandLine
    {
        public const string SwitchVariable = "UGG_SWITCH_OFF";

        /// <summary>The selection arguments for a whole class, <paramref name="className"/> as <c>Ns.Class</c> or <c>Ns.Outer+Inner</c>.</summary>
        public static ImmutableArray<string> ClassFilter(TestPlatform platform, string className) => platform switch
        {
            TestPlatform.MicrosoftTestingPlatformXunitV3 => ImmutableArray.Create("--filter-query", XunitQuery(className)),
            TestPlatform.VsTest or TestPlatform.MicrosoftTestingPlatform => ImmutableArray.Create("--filter", "FullyQualifiedName~" + className + "."),
            _ => throw new System.Runtime.CompilerServices.SwitchExpressionException(platform),
        };

        /// <summary>The xUnit v3 query for a class: <c>/*/Ns/Class</c>, nested classes as <c>Outer+Inner</c>.</summary>
        public static string XunitQuery(string className)
        {
            var plus = className.IndexOf('+', StringComparison.Ordinal);
            var outerEnd = plus >= 0 ? plus : className.Length;
            var dot = className.LastIndexOf('.', outerEnd - 1);
            return dot < 0
                ? "/*/*/" + className
                : string.Concat("/*/", className.AsSpan(0, dot), "/", className.AsSpan(dot + 1));
        }

        /// <summary>
        /// The full argument list. <paramref name="switchOff"/> sets <c>UGG_SWITCH_OFF</c> for the test host; null leaves it unset. A null
        /// <paramref name="className"/> selects the whole project, or the tests named by <paramref name="methodNames"/> (<c>Ns.Class.Method</c>);
        /// <paramref name="traceFile"/> sets <c>UGG_SWITCH_TRACE</c>.
        /// </summary>
        public static ImmutableArray<string> Build(
            TestPlatform platform,
            string projectPath,
            string? className,
            string configuration,
            string resultsDirectory,
            string trxFileName,
            int? switchOff,
            IReadOnlyList<string>? methodNames = null,
            string? traceFile = null)
        {
            var args = ImmutableArray.CreateBuilder<string>();
            args.Add("test");
            if (platform == TestPlatform.VsTest)
            {
                args.Add(projectPath);
            }
            else
            {
                args.Add("--project");
                args.Add(projectPath);
            }

            args.Add("--no-build");
            args.Add("--configuration");
            args.Add(configuration);
            if (className is not null)
            {
                args.AddRange(ClassFilter(platform, className));
            }
            else if (methodNames is { Count: > 0 } && platform != TestPlatform.MicrosoftTestingPlatformXunitV3)
            {
                args.Add("--filter");
                args.Add(string.Join("|", methodNames.Select(name => "FullyQualifiedName~" + name)));
            }

            switch (platform)
            {
                case TestPlatform.VsTest:
                    args.Add("--logger");
                    args.Add("trx;LogFileName=" + trxFileName);
                    break;
                case TestPlatform.MicrosoftTestingPlatform:
                    args.Add("--report-trx");
                    args.Add("--report-trx-filename");
                    args.Add(trxFileName);
                    break;
                default:
                    args.Add("--report-xunit-trx");
                    args.Add("--report-xunit-trx-filename");
                    args.Add(trxFileName);
                    break;
            }

            args.Add("--results-directory");
            args.Add(resultsDirectory);
            if (switchOff is { } number)
            {
                args.Add("-e");
                args.Add(SwitchVariable + "=" + number.ToString(CultureInfo.InvariantCulture));
            }

            if (traceFile is not null)
            {
                args.Add("-e");
                args.Add(UggSwitchSource.TraceVariable + "=" + traceFile);
            }

            return args.ToImmutable();
        }
    }
}
