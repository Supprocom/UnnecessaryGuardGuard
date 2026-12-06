using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>A generated class compiled in memory and loaded into its own collectible load context.</summary>
    internal sealed class LoadedProgram : IDisposable
    {
        private readonly CollectibleContext _context;
        private readonly Type _type;

        private LoadedProgram(CollectibleContext context, Type type)
        {
            _context = context;
            _type = type;
        }

        public static LoadedProgram Load(string source)
        {
            CSharpCompilation compilation = AnalyzerHarness.Compile(HarnessOptions.Default, source);
            using var stream = new MemoryStream();
            EmitResult result = compilation.Emit(stream);
            Assert.True(
                result.Success,
                "The generated program does not compile:\n" + string.Join("\n", result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)) + "\n" + source);
            stream.Position = 0;
            var context = new CollectibleContext();
            Assembly assembly = context.LoadFromStream(stream);
            return new LoadedProgram(context, assembly.GetType("Generated") ?? throw new InvalidOperationException("No Generated class."));
        }

        /// <summary>The output of the program, or "throws TypeName".</summary>
        public string Run(ProgramSpec program, ProgramInput input)
        {
            MethodInfo method = _type.GetMethod(program.Name) ?? throw new InvalidOperationException("No method " + program.Name);
            object[] arguments = string.Equals(program.ElementType, "float", StringComparison.Ordinal)
                ? new object[] { input.A.Select(value => (float)value).ToArray(), input.B.Select(value => (float)value).ToArray(), input.K, input.Op }
                : new object[] { input.A, input.B, input.K, input.Op };
            try
            {
                return (string?)method.Invoke(null, arguments) ?? string.Empty;
            }
            catch (TargetInvocationException exception)
            {
                return "throws " + exception.InnerException?.GetType().FullName;
            }
        }

        public void Dispose() => _context.Unload();

        private sealed class CollectibleContext : AssemblyLoadContext
        {
            public CollectibleContext()
                : base(isCollectible: true)
            {
            }
        }
    }
}
