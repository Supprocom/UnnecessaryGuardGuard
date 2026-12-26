using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>Three findings of CSharp2CUDA ruled false, each with its twins (entries CSHARP2CUDA-1 to 3).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesRuledAnswersTests
    {
        // CC-2271: CSHARP2CUDA-1: every empty answer is logged where it is made, and the fourth is a full path; against CC-2272 no empty return lacks a log.
        private const string Source2271 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2271
            {
                public sealed class OutputTask : Microsoft.Build.Utilities.Task
                {
                    // BEGIN_CITED
                    public void Publish(string outputRoot, string relativePath, string source)
                    {
                        var outputPath = ResolveOutputPath(outputRoot, relativePath);
                        if (string.IsNullOrEmpty(outputPath))   // <- MUST-NOT-FIRE here
                            return;

                        File.WriteAllText(outputPath, source);
                        Console.WriteLine(outputPath);
                    }
                    // END_CITED

                    private string ResolveOutputPath(string outputRoot, string relativePath)
                    {
                        if (relativePath.Contains("..", StringComparison.Ordinal))
                            return ReportInvalidOutputPath(relativePath);

                        string outputPath;
                        try
                        {
                            outputPath = Path.GetFullPath(Path.Combine(outputRoot, relativePath));
                        }
                        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
                        {
                            return ReportInvalidOutputPath(relativePath);
                        }

                        if (!string.Equals(Path.GetExtension(outputPath), ".cu", StringComparison.Ordinal))
                        {
                            return ReportInvalidOutputPath(relativePath);
                        }

                        return outputPath;
                    }

                    private string ReportInvalidOutputPath(string relativePath)
                    {
                        Log.LogError(
                            subcategory: null,
                            errorCode: "CS2CUDA021",
                            helpKeyword: null,
                            file: null,
                            lineNumber: 0,
                            columnNumber: 0,
                            endLineNumber: 0,
                            endColumnNumber: 0,
                            message: $"error: '{relativePath}' is no output path");
                        return string.Empty;
                    }
                }
            }

            namespace Microsoft.Build.Framework
            {
                public enum MessageImportance { High, Normal, Low }
            }

            namespace Microsoft.Build.Utilities
            {
                public class TaskLoggingHelper
                {
                    public void LogError(string? subcategory, string? errorCode, string? helpKeyword, string? file, int lineNumber, int columnNumber, int endLineNumber, int endColumnNumber, string message, params object[] messageArgs) { }

                    public void LogMessage(Microsoft.Build.Framework.MessageImportance importance, string message, params object[] messageArgs) { }
                }

                public abstract class Task
                {
                    protected TaskLoggingHelper Log { get; } = new TaskLoggingHelper();
                }
            }
            """";

        [Fact(DisplayName = "CC-2271")]
        public Task CC2271Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2271",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source2271);

        // CC-2272: CSHARP2CUDA-1, the twin of CC-2271: one empty return has no log.
        private const string Source2272 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2272
            {
                public sealed class OutputTask : Microsoft.Build.Utilities.Task
                {
                    // BEGIN_CITED
                    public void Publish(string outputRoot, string relativePath, string source)
                    {
                        var outputPath = ResolveOutputPath(outputRoot, relativePath);
                        if (string.IsNullOrEmpty(outputPath))   // <- MUST-FIRE here
                            return;

                        File.WriteAllText(outputPath, source);
                        Console.WriteLine(outputPath);
                    }
                    // END_CITED

                    private string ResolveOutputPath(string outputRoot, string relativePath)
                    {
                        if (relativePath.Contains("..", StringComparison.Ordinal))
                            return ReportInvalidOutputPath(relativePath);

                        string outputPath;
                        try
                        {
                            outputPath = Path.GetFullPath(Path.Combine(outputRoot, relativePath));
                        }
                        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
                        {
                            return ReportInvalidOutputPath(relativePath);
                        }

                        if (!string.Equals(Path.GetExtension(outputPath), ".cu", StringComparison.Ordinal))
                        {
                            return string.Empty;
                        }

                        return outputPath;
                    }

                    private string ReportInvalidOutputPath(string relativePath)
                    {
                        Log.LogError(
                            subcategory: null,
                            errorCode: "CS2CUDA021",
                            helpKeyword: null,
                            file: null,
                            lineNumber: 0,
                            columnNumber: 0,
                            endLineNumber: 0,
                            endColumnNumber: 0,
                            message: $"error: '{relativePath}' is no output path");
                        return string.Empty;
                    }
                }
            }

            namespace Microsoft.Build.Framework
            {
                public enum MessageImportance { High, Normal, Low }
            }

            namespace Microsoft.Build.Utilities
            {
                public class TaskLoggingHelper
                {
                    public void LogError(string? subcategory, string? errorCode, string? helpKeyword, string? file, int lineNumber, int columnNumber, int endLineNumber, int endColumnNumber, string message, params object[] messageArgs) { }

                    public void LogMessage(Microsoft.Build.Framework.MessageImportance importance, string message, params object[] messageArgs) { }
                }

                public abstract class Task
                {
                    protected TaskLoggingHelper Log { get; } = new TaskLoggingHelper();
                }
            }
            """";

        [Fact(DisplayName = "CC-2272")]
        public Task CC2272Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2272",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source2272);

        // CC-2273: CSHARP2CUDA-1, the twin of CC-2271: one answer is a name handed on, which can be empty.
        private const string Source2273 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2273
            {
                public sealed class OutputTask : Microsoft.Build.Utilities.Task
                {
                    // BEGIN_CITED
                    public void Publish(string outputRoot, string relativePath, string source)
                    {
                        var outputPath = ResolveOutputPath(outputRoot, relativePath);
                        if (string.IsNullOrEmpty(outputPath))   // <- MUST-FIRE here
                            return;

                        File.WriteAllText(outputPath, source);
                        Console.WriteLine(outputPath);
                    }
                    // END_CITED

                    private string ResolveOutputPath(string outputRoot, string relativePath) =>
                        relativePath.Contains("..", StringComparison.Ordinal) ? ReportInvalidOutputPath(relativePath) : relativePath;

                    private string ReportInvalidOutputPath(string relativePath)
                    {
                        Log.LogError(
                            subcategory: null,
                            errorCode: "CS2CUDA021",
                            helpKeyword: null,
                            file: null,
                            lineNumber: 0,
                            columnNumber: 0,
                            endLineNumber: 0,
                            endColumnNumber: 0,
                            message: $"error: '{relativePath}' is no output path under the root");
                        return string.Empty;
                    }
                }
            }

            namespace Microsoft.Build.Framework
            {
                public enum MessageImportance { High, Normal, Low }
            }

            namespace Microsoft.Build.Utilities
            {
                public class TaskLoggingHelper
                {
                    public void LogError(string? subcategory, string? errorCode, string? helpKeyword, string? file, int lineNumber, int columnNumber, int endLineNumber, int endColumnNumber, string message, params object[] messageArgs) { }

                    public void LogMessage(Microsoft.Build.Framework.MessageImportance importance, string message, params object[] messageArgs) { }
                }

                public abstract class Task
                {
                    protected TaskLoggingHelper Log { get; } = new TaskLoggingHelper();
                }
            }
            """";

        [Fact(DisplayName = "CC-2273")]
        public Task CC2273Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2273",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source2273);

        // CC-2283: CSHARP2CUDA-1, the twin of CC-2271: the same code writes a message of low importance, which a build does not show.
        private const string Source2283 =
            """"
            #nullable enable
            using System;
            using System.IO;

            namespace CanonicalCase_2283
            {
                public sealed class OutputTask : Microsoft.Build.Utilities.Task
                {
                    // BEGIN_CITED
                    public void Publish(string outputRoot, string relativePath, string source)
                    {
                        var outputPath = ResolveOutputPath(outputRoot, relativePath);
                        if (string.IsNullOrEmpty(outputPath))   // <- MUST-FIRE here
                            return;

                        File.WriteAllText(outputPath, source);
                        Console.WriteLine(outputPath);
                    }
                    // END_CITED

                    private string ResolveOutputPath(string outputRoot, string relativePath)
                    {
                        if (relativePath.Contains("..", StringComparison.Ordinal))
                            return ReportInvalidOutputPath(relativePath);

                        string outputPath;
                        try
                        {
                            outputPath = Path.GetFullPath(Path.Combine(outputRoot, relativePath));
                        }
                        catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
                        {
                            return ReportInvalidOutputPath(relativePath);
                        }

                        if (!string.Equals(Path.GetExtension(outputPath), ".cu", StringComparison.Ordinal))
                        {
                            return ReportInvalidOutputPath(relativePath);
                        }

                        return outputPath;
                    }

                    private string ReportInvalidOutputPath(string relativePath)
                    {
                        Log.LogMessage(Microsoft.Build.Framework.MessageImportance.Low, $"error: '{relativePath}' is no output path");
                        return string.Empty;
                    }
                }
            }

            namespace Microsoft.Build.Framework
            {
                public enum MessageImportance { High, Normal, Low }
            }

            namespace Microsoft.Build.Utilities
            {
                public class TaskLoggingHelper
                {
                    public void LogError(string? subcategory, string? errorCode, string? helpKeyword, string? file, int lineNumber, int columnNumber, int endLineNumber, int endColumnNumber, string message, params object[] messageArgs) { }

                    public void LogMessage(Microsoft.Build.Framework.MessageImportance importance, string message, params object[] messageArgs) { }
                }

                public abstract class Task
                {
                    protected TaskLoggingHelper Log { get; } = new TaskLoggingHelper();
                }
            }
            """";

        [Fact(DisplayName = "CC-2283")]
        public Task CC2283Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2283",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentSkip,
                Source2283);

        // CC-2274: CSHARP2CUDA-2: the method is only ever made a DllImportResolver; against CC-2276 the delegate it becomes is that one.
        private const string Source2274 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;
            using System.Threading;

            namespace CanonicalCase_2274
            {
                public static class Libraries
                {
                    private static nint _compiler;
                    private static nint _driver;

                    public static void Register() => NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, ResolveLogicalName);

                    // BEGIN_CITED
                    private static nint ResolveLogicalName(string libraryName, Assembly assembly, DllImportSearchPath? searchPath) =>
                        libraryName switch
                        {
                            "compiler" => Volatile.Read(ref _compiler),
                            "driver" => Volatile.Read(ref _driver),
                            _ => 0,   // <- MUST-NOT-FIRE here
                        };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2274")]
        public Task CC2274Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2274",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source2274);

        // CC-2275: CSHARP2CUDA-2: a resolver lambda returns the answer of the method unchanged; against CC-2277 nothing else asks it.
        private const string Source2275 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;
            using System.Threading;

            namespace CanonicalCase_2275
            {
                public static class Libraries
                {
                    private static nint _compiler;
                    private static nint _driver;

                    public static void Register() => NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, static (name, assembly, path) => ResolveLogicalName(name, assembly, path));

                    // BEGIN_CITED
                    private static nint ResolveLogicalName(string libraryName, Assembly assembly, DllImportSearchPath? searchPath) =>
                        libraryName switch
                        {
                            "compiler" => Volatile.Read(ref _compiler),
                            "driver" => Volatile.Read(ref _driver),
                            _ => 0,   // <- MUST-NOT-FIRE here
                        };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2275")]
        public Task CC2275Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2275",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source2275);

        // CC-2276: CSHARP2CUDA-2, the twin of CC-2274: the method is made an ordinary delegate.
        private const string Source2276 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;
            using System.Threading;

            namespace CanonicalCase_2276
            {
                public static class Libraries
                {
                    private static nint _compiler;
                    private static nint _driver;

                    public static void Register() => Handle = ResolveLogicalName;

                    public static Func<string, Assembly, DllImportSearchPath?, nint>? Handle { get; private set; }

                    // BEGIN_CITED
                    private static nint ResolveLogicalName(string libraryName, Assembly assembly, DllImportSearchPath? searchPath) =>
                        libraryName switch
                        {
                            "compiler" => Volatile.Read(ref _compiler),
                            "driver" => Volatile.Read(ref _driver),
                            _ => 0,   // <- MUST-FIRE here
                        };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2276")]
        public Task CC2276Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2276",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source2276);

        // CC-2277: CSHARP2CUDA-2, the twin of CC-2275: ordinary code asks the method too and uses the answer.
        private const string Source2277 =
            """"
            #nullable enable
            using System;
            using System.Reflection;
            using System.Runtime.InteropServices;
            using System.Threading;

            namespace CanonicalCase_2277
            {
                public static class Libraries
                {
                    private static nint _compiler;
                    private static nint _driver;

                    public static void Register() => NativeLibrary.SetDllImportResolver(typeof(Libraries).Assembly, static (name, assembly, path) => ResolveLogicalName(name, assembly, path));

                    public static void Open(string name) => Console.WriteLine(ResolveLogicalName(name, typeof(Libraries).Assembly, null));

                    // BEGIN_CITED
                    private static nint ResolveLogicalName(string libraryName, Assembly assembly, DllImportSearchPath? searchPath) =>
                        libraryName switch
                        {
                            "compiler" => Volatile.Read(ref _compiler),
                            "driver" => Volatile.Read(ref _driver),
                            _ => 0,   // <- MUST-FIRE here
                        };
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2277")]
        public Task CC2277Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2277",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source2277);

        // CC-2278: CSHARP2CUDA-3: without the optional predicate every item passes Where; against CC-2279 the constant is true.
        private const string Source2278 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2278
            {
                public sealed record Item(string Name);

                public static class Items
                {
                    // BEGIN_CITED
                    public static List<Item> Pick(List<Item> items, Func<Item, bool>? predicate = null)
                    {
                        return items.Where(item => predicate?.Invoke(item) ?? true).ToList();   // <- MUST-NOT-FIRE here
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2278")]
        public Task CC2278Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2278",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source2278);

        // CC-2279: CSHARP2CUDA-3, the twin of CC-2278: false, so without the predicate every item is dropped.
        private const string Source2279 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2279
            {
                public sealed record Item(string Name);

                public static class Items
                {
                    // BEGIN_CITED
                    public static List<Item> Pick(List<Item> items, Func<Item, bool>? predicate = null)
                    {
                        return items.Where(item => predicate?.Invoke(item) ?? false).ToList();   // <- MUST-FIRE here
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2279")]
        public Task CC2279Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2279",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source2279);

        // CC-2280: CSHARP2CUDA-3, the twin of CC-2278: the predicate can itself answer null, which becomes true.
        private const string Source2280 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2280
            {
                public sealed record Item(string Name);

                public static class Items
                {
                    // BEGIN_CITED
                    public static List<Item> Pick(List<Item> items, Func<Item, bool?>? predicate = null)
                    {
                        return items.Where(item => predicate?.Invoke(item) ?? true).ToList();   // <- MUST-FIRE here
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2280")]
        public Task CC2280Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2280",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source2280);

        // CC-2281: CSHARP2CUDA-3, the twin of CC-2282: in RemoveAll true removes every item.
        private const string Source2281 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2281
            {
                public sealed record Item(string Name);

                public static class Items
                {
                    // BEGIN_CITED
                    public static List<Item> Pick(List<Item> items, Func<Item, bool>? predicate = null)
                    {
                        items.RemoveAll(item => predicate?.Invoke(item) ?? true);   // <- MUST-FIRE here
                        return items;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2281")]
        public Task CC2281Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2281",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.Class3Narrowing,
                Source2281);

        // CC-2282: CSHARP2CUDA-3: in RemoveAll false keeps every item; against CC-2281 the constant is false.
        private const string Source2282 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            using System.Linq;

            namespace CanonicalCase_2282
            {
                public sealed record Item(string Name);

                public static class Items
                {
                    // BEGIN_CITED
                    public static List<Item> Pick(List<Item> items, Func<Item, bool>? predicate = null)
                    {
                        items.RemoveAll(item => predicate?.Invoke(item) ?? false);   // <- MUST-NOT-FIRE here
                        return items;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-2282")]
        public Task CC2282Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-2282",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoClass3,
                Source2282);
    }
}
