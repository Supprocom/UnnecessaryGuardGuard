using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Emit;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.RouteRule
{
    /// <summary>Compiles a row's source in memory, loads it in a collectible context and calls its entry method.</summary>
    internal static class RouteRunner
    {
        /// <summary>The argument that is a new instance of <c>Entry</c>.</summary>
        public static Func<Assembly, object?[]> Self => assembly => new object?[] { Activator.CreateInstance(assembly.GetType("Entry")!) };

        public static string Execute(RouteRow row, HarnessOptions options)
        {
            string source = row.ExecutionSource ?? row.Source;
            var compilation = AnalyzerHarness.Compile(options, source);
            using var stream = new MemoryStream();
            EmitResult result = compilation.Emit(stream);
            Assert.True(result.Success, "Source does not compile:\n" + string.Join("\n", result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
            stream.Position = 0;
            var context = new CollectibleContext();
            try
            {
                Assembly assembly = context.LoadFromStream(stream);
                MethodInfo run = assembly.GetType(row.EntryType)!.GetMethod(row.Entry)!;
                object?[]? args = row.Args?.Invoke(assembly);
                try
                {
                    return "returned " + run.Invoke(null, args);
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
