using System;
using System.Collections.Generic;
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
        private readonly List<string> _trace;
        private readonly FieldInfo _firedField;
        private readonly Dictionary<string, MethodInfo> _methods = new(StringComparer.Ordinal);
        private readonly object[] _arguments = new object[4];

        private LoadedProgram(CollectibleContext context, Type type)
        {
            _context = context;
            _type = type;
            FieldInfo traceField = type.GetField("Trace", BindingFlags.Public | BindingFlags.Static)
                ?? throw new InvalidOperationException("No Trace field.");
            _trace = (List<string>)(traceField.GetValue(null) ?? throw new InvalidOperationException("Trace is null."));
            _firedField = type.GetField("GuardFired", BindingFlags.Public | BindingFlags.Static)
                ?? throw new InvalidOperationException("No GuardFired field.");
        }

        public static LoadedProgram Load(string source) =>
            Load(AnalyzerHarness.Compile(HarnessOptions.Default, source));

        public static LoadedProgram Load(CSharpCompilation compilation)
        {
            using var stream = new MemoryStream();
            EmitResult result = compilation.Emit(stream);
            if (!result.Success)
            {
                string sourceText = compilation.SyntaxTrees.Length > 0 ? "\n" + compilation.SyntaxTrees[0] : string.Empty;
                Assert.Fail(
                    "The generated program does not compile:\n"
                        + string.Join("\n", result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error))
                        + sourceText);
            }

            stream.Position = 0;
            var context = new CollectibleContext();
            Assembly assembly = context.LoadFromStream(stream);
            return new LoadedProgram(context, assembly.GetType("Generated") ?? throw new InvalidOperationException("No Generated class."));
        }

        /// <summary>The output of the program, or "throws TypeName".</summary>
        public string Run(ProgramSpec program, ProgramInput input)
        {
            RunOutcome outcome = RunDetailed(program, input);
            return outcome.ExceptionType is null ? outcome.ReturnValue : "throws " + outcome.ExceptionType;
        }

        /// <summary>The return value or thrown exception type, with the recorded side-effect trace and guard-fired flag.</summary>
        public RunOutcome RunDetailed(ProgramSpec program, ProgramInput input)
        {
            _trace.Clear();
            _firedField.SetValue(null, false);
            if (!_methods.TryGetValue(program.Name, out MethodInfo? method))
            {
                method = _type.GetMethod(program.Name) ?? throw new InvalidOperationException("No method " + program.Name);
                _methods[program.Name] = method;
            }

            if (string.Equals(program.ElementType, "float", StringComparison.Ordinal))
            {
                _arguments[0] = ToFloatArray(input.A);
                _arguments[1] = ToFloatArray(input.B);
            }
            else
            {
                _arguments[0] = input.A;
                _arguments[1] = input.B;
            }

            _arguments[2] = input.K;
            _arguments[3] = input.Op;
            try
            {
                string output = (string?)method.Invoke(null, _arguments) ?? string.Empty;
                return new RunOutcome(exceptionType: null, output, _trace.ToArray(), (bool)(_firedField.GetValue(null) ?? false));
            }
            catch (TargetInvocationException exception)
            {
                return new RunOutcome(exception.InnerException?.GetType().FullName ?? "UnknownException", string.Empty, _trace.ToArray(), (bool)(_firedField.GetValue(null) ?? false));
            }
        }

        private static float[] ToFloatArray(double[] values)
        {
            var floats = new float[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                floats[i] = (float)values[i];
            }

            return floats;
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
