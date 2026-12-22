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
        private readonly FieldInfo _traceField;
        private readonly FieldInfo _firedField;
        private readonly FieldInfo _hitsField;
        private readonly FieldInfo _hitCountsField;
        private readonly FieldInfo _fireCountsField;

        private LoadedProgram(CollectibleContext context, Type type)
        {
            _context = context;
            _type = type;
            _traceField = type.GetField("Trace", BindingFlags.Public | BindingFlags.Static)
                ?? throw new InvalidOperationException("No Trace field.");
            _firedField = type.GetField("GuardFired", BindingFlags.Public | BindingFlags.Static)
                ?? throw new InvalidOperationException("No GuardFired field.");
            _hitsField = type.GetField("Hits", BindingFlags.Public | BindingFlags.Static)
                ?? throw new InvalidOperationException("No Hits field.");
            _hitCountsField = type.GetField("HitCounts", BindingFlags.Public | BindingFlags.Static)
                ?? throw new InvalidOperationException("No HitCounts field.");
            _fireCountsField = type.GetField("FireCounts", BindingFlags.Public | BindingFlags.Static)
                ?? throw new InvalidOperationException("No FireCounts field.");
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
            RunOutcome outcome = RunDetailed(program, input);
            return outcome.ExceptionType is null ? outcome.ReturnValue : "throws " + outcome.ExceptionType;
        }

        /// <summary>The return value or thrown exception type, with the recorded side-effect trace and guard-fired flag.</summary>
        public RunOutcome RunDetailed(ProgramSpec program, ProgramInput input)
        {
            var trace = (List<string>)(_traceField.GetValue(null) ?? throw new InvalidOperationException("Trace is null."));
            trace.Clear();
            _firedField.SetValue(null, false);
            var hits = (HashSet<int>)(_hitsField.GetValue(null) ?? throw new InvalidOperationException("Hits is null."));
            hits.Clear();
            var hitCounts = (Dictionary<int, int>)(_hitCountsField.GetValue(null) ?? throw new InvalidOperationException("HitCounts is null."));
            var fireCounts = (Dictionary<int, int>)(_fireCountsField.GetValue(null) ?? throw new InvalidOperationException("FireCounts is null."));
            hitCounts.Clear();
            fireCounts.Clear();
            MethodInfo method = _type.GetMethod(program.Name) ?? throw new InvalidOperationException("No method " + program.Name);
            object[] arguments = string.Equals(program.ElementType, "float", StringComparison.Ordinal)
                ? new object[] { input.A.Select(value => (float)value).ToArray(), input.B.Select(value => (float)value).ToArray(), input.K, input.Op }
                : new object[] { input.A, input.B, input.K, input.Op };
            try
            {
                string output = (string?)method.Invoke(null, arguments) ?? string.Empty;
                return new RunOutcome(exceptionType: null, output, trace.ToArray(), (bool)(_firedField.GetValue(null) ?? false), hits.ToHashSet(), new Dictionary<int, int>(hitCounts), new Dictionary<int, int>(fireCounts));
            }
            catch (TargetInvocationException exception)
            {
                return new RunOutcome(exception.InnerException?.GetType().FullName ?? "UnknownException", string.Empty, trace.ToArray(), (bool)(_firedField.GetValue(null) ?? false), hits.ToHashSet(), new Dictionary<int, int>(hitCounts), new Dictionary<int, int>(fireCounts));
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
