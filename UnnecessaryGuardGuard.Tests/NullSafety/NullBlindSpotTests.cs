using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    /// <summary>
    /// Null checks that a real null reaches at run time although the declared type is non-nullable. Each row compiles the source,
    /// runs it to show the guard fires, then analyzes the same text and expects no UGG1001, UGG1002 or UGG1003 on the guard.
    /// </summary>
    [Trait("Area", "NullBlindSpots")]
    public sealed class NullBlindSpotTests
    {
        private const string Prefix = """
            using System;
            using System.Text.Json;
            public class Row { public string Tag { get; set; } = ""; public static readonly Row Fallback = new Row { Tag = "fallback" }; }
            public struct S { public string Name; }
            public class Dto { public string Name { get; set; } }
            public static class Entry
            {

            """;

        private static readonly string[] NeverFires = { "UGG1001", "UGG1002", "UGG1003", "UGG1004" };

        private readonly ITestOutputHelper _output;

        public NullBlindSpotTests(ITestOutputHelper output)
        {
            _output = output;
        }

        public static TheoryData<string, string, string, string> Rows()
        {
            var rows = new TheoryData<string, string, string, string>();
            var shapes = new (string Name, string Type, string Prelude)[]
            {
                ("array-string", "string", "int n = 1; string[] arr = new string[n]; string x = arr[0];"),
                ("array-row", "Row", "int n = 1; Row[] arr = new Row[n]; Row x = arr[0];"),
                ("struct-default", "string", "S s = default(S); string x = s.Name;"),
                ("struct-new", "string", "S s = new S(); string x = s.Name;"),
                ("struct-array", "string", "int n = 1; S[] arr = new S[n]; string x = arr[0].Name;"),
                ("json-null", "string", "Dto dto = JsonSerializer.Deserialize<Dto>(\"{\\\"Name\\\":null}\")!; string x = dto.Name;"),
                ("json-missing", "string", "Dto dto = JsonSerializer.Deserialize<Dto>(\"{}\")!; string x = dto.Name;"),
                ("reflection-invoke", "string", string.Empty),
            };
            foreach (var (name, type, prelude) in shapes)
            {
                foreach (var form in new[] { "ThrowIfNull", "IsNullThrow", "Coalesce", "CoalesceThrow" })
                {
                    var guard = form switch
                    {
                        "ThrowIfNull" => "ArgumentNullException.ThrowIfNull(x);",
                        "IsNullThrow" => "if (x is null) throw new InvalidOperationException();",
                        "CoalesceThrow" => "x ?? throw new InvalidOperationException()",
                        _ => string.Equals(type, "Row", StringComparison.Ordinal) ? "x ?? Row.Fallback" : "x ?? \"fallback\"",
                    };
                    var tail = form switch
                    {
                        "Coalesce" or "CoalesceThrow" => string.Equals(type, "Row", StringComparison.Ordinal) ? "return (" + guard + ").Tag;" : "return " + guard + ";",
                        _ => guard + " return \"ok\";",
                    };
                    var body = string.Equals(name, "reflection-invoke", StringComparison.Ordinal)
                        ? "    public static string M(string x) { " + tail + " }\n"
                            + "    public static string Run() { return (string)typeof(Entry).GetMethod(\"M\")!.Invoke(null, new object?[] { null })!; }\n"
                        : "    public static string Run() { " + prelude + " " + tail + " }\n";
                    rows.Add(name + "/" + form, Prefix + body + "}\n", guard, form);
                }
            }

            return rows;
        }

        public static TheoryData<string, string, string, string> PropertyRouteRows()
        {
            const string boxPrefix = """
                #nullable enable
                using System;
                public sealed class Box { public string? Name { get; init; } }
                public static class Entry
                {
                    public static string Run()
                    {
                        var box = new Box { Name = "a" };
                        if (box.Name is null) throw new InvalidOperationException("first");
                        typeof(Box).GetProperty(nameof(Box.Name))!.SetValue(box, null);

                """;
            var rows = new TheoryData<string, string, string, string>();
            foreach (var form in new[] { "ThrowIfNull", "IsNullThrow", "Coalesce", "CoalesceThrow" })
            {
                var guard = form switch
                {
                    "ThrowIfNull" => "ArgumentNullException.ThrowIfNull(box.Name);",
                    "IsNullThrow" => "if (box.Name is null) throw new InvalidOperationException(\"second\");",
                    "CoalesceThrow" => "box.Name ?? throw new InvalidOperationException(\"second\")",
                    _ => "box.Name ?? \"fallback\"",
                };
                var tail = form switch
                {
                    "Coalesce" or "CoalesceThrow" => "        return " + guard + ";\n",
                    _ => "        " + guard + " return \"ok\";\n",
                };
                rows.Add("reflection-init-property/" + form, boxPrefix + tail + "    }\n}\n", guard, form);
            }

            return rows;
        }

        [Theory]
        [MemberData(nameof(Rows))]
        [MemberData(nameof(PropertyRouteRows))]
        public async Task GuardIsRunAndNotReportedAsNeverFiringAsync(string name, string source, string guard, string form)
        {
            var execution = Execute(source);
            _output.WriteLine(name + " execution: " + execution);

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var start = source.IndexOf(guard, StringComparison.Ordinal);
            Assert.True(start >= 0, "guard text not found in source");
            var span = TextSpan.FromBounds(start, start + guard.Length);
            var onGuard = diagnostics.Where(d => d.Location.SourceSpan.OverlapsWith(span)).ToList();
            var listing = new StringBuilder();
            foreach (var d in onGuard)
            {
                listing.AppendLine(CultureInfo.InvariantCulture, $"  {d.Id} [{d.Location.SourceSpan.Start}..{d.Location.SourceSpan.End}) {d.GetMessage(CultureInfo.InvariantCulture)}");
            }

            _output.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{name} guard [{span.Start}..{span.End}) diagnostics on guard: {(onGuard.Count == 0 ? "none" : "\n" + listing)}"));

            var expected = form switch
            {
                "ThrowIfNull" => "threw " + typeof(ArgumentNullException).FullName,
                "IsNullThrow" or "CoalesceThrow" => "threw " + typeof(InvalidOperationException).FullName,
                _ => "returned fallback",
            };
            Assert.True(string.Equals(expected, execution, StringComparison.Ordinal), $"{name}: expected execution '{expected}' but got '{execution}'");

            var wrong = onGuard.Where(d => NeverFires.Contains(d.Id, StringComparer.Ordinal)).ToList();
            Assert.True(
                wrong.Count == 0,
                $"{name}: a null reaches this guard at run time ({execution}), yet UGG reports it:\n"
                    + string.Join("\n", wrong.Select(d => $"  {d.Id} [{d.Location.SourceSpan.Start}..{d.Location.SourceSpan.End}) {d.GetMessage(CultureInfo.InvariantCulture)}"))
                    + "\nAll diagnostics on the guard:\n" + listing);
        }

        [Fact]
        public async Task UnresolvedPropertyRouteEmitsInfoInsteadOfErrorAsync()
        {
            const string source = """
                #nullable enable
                using System;
                using System.Reflection;
                public sealed class Box { public string? Name { get; init; } }
                public static class Entry
                {
                    public static int Run(Box box, PropertyInfo prop)
                    {
                        if (box.Name is null) throw new InvalidOperationException("first");
                        prop.SetValue(box, null);
                        if (box.Name is null) throw new InvalidOperationException("second");
                        return box.Name.Length;
                    }
                }
                """;
            const string guard = "if (box.Name is null) throw new InvalidOperationException(\"second\");";
            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var start = source.IndexOf(guard, StringComparison.Ordinal);
            Assert.True(start >= 0, "guard text not found in source");
            var span = TextSpan.FromBounds(start, start + guard.Length);
            var onGuard = diagnostics.Where(d => d.Location.SourceSpan.OverlapsWith(span)).ToList();

            Assert.DoesNotContain(onGuard, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1005" && d.Severity is DiagnosticSeverity.Warning or DiagnosticSeverity.Error);
            Assert.Contains(onGuard, d => string.Equals(d.Id, "UGG1004", StringComparison.Ordinal) && d.Severity == DiagnosticSeverity.Info);
        }

        [Fact]
        public async Task ReflectionWriteToIntInitPropertyStopsRangeCheckErrorAsync()
        {
            const string source = """
                #nullable enable
                using System;
                public sealed class Box { public int Size { get; init; } }
                public static class Entry
                {
                    public static string Run()
                    {
                        var box = new Box { Size = 1 };
                        if (box.Size <= 0) throw new InvalidOperationException("first");
                        typeof(Box).GetProperty(nameof(Box.Size))!.SetValue(box, 0);
                        if (box.Size <= 0) throw new InvalidOperationException("second");
                        return "ok";
                    }
                }
                """;
            const string guard = "if (box.Size <= 0) throw new InvalidOperationException(\"second\");";
            Assert.Equal("threw System.InvalidOperationException", Execute(source));

            var diagnostics = await AnalyzerHarness.RunAsync(HarnessOptions.Default, null, source).ConfigureAwait(true);
            var start = source.IndexOf(guard, StringComparison.Ordinal);
            Assert.True(start >= 0, "guard text not found in source");
            var span = TextSpan.FromBounds(start, start + guard.Length);
            var onGuard = diagnostics.Where(d => d.Location.SourceSpan.OverlapsWith(span)).ToList();

            Assert.DoesNotContain(onGuard, d => d.Id is "UGG1001" or "UGG1002" or "UGG1003" or "UGG1004" or "UGG1005");
        }

        private static string Execute(string source)
        {
            var compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            using var stream = new MemoryStream();
            EmitResult result = compilation.Emit(stream);
            Assert.True(result.Success, "Source does not compile:\n" + string.Join("\n", result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
            stream.Position = 0;
            var context = new CollectibleContext();
            try
            {
                Assembly assembly = context.LoadFromStream(stream);
                MethodInfo run = assembly.GetType("Entry")!.GetMethod("Run")!;
                try
                {
                    return "returned " + (string?)run.Invoke(null, null);
                }
                catch (TargetInvocationException exception)
                {
                    Exception? inner = exception;
                    while (inner is TargetInvocationException { InnerException: not null })
                    {
                        inner = inner.InnerException;
                    }

                    return "threw " + inner?.GetType().FullName;
                }
            }
            finally
            {
                context.Unload();
            }
        }

        private sealed class CollectibleContext : AssemblyLoadContext
        {
            public CollectibleContext()
                : base(isCollectible: true)
            {
            }
        }
    }
}
