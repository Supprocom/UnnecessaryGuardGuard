using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    // Scratch, not committed: the chain of questions of every top-level request about ReadsOf.
    internal static class OrderProbe
    {
        public static ConcurrentQueue<string> Log = new();

        public static readonly bool NoUpperBound = Environment.GetEnvironmentVariable("UGG_NO_UPPER") == "1";

        [ThreadStatic]
        private static StringBuilder? _buffer;

        public static bool Tracing => _buffer is not null;

        public static bool Watched(ISymbol key) => (key is IParameterSymbol p ? p.ContainingSymbol : key).Name == "ReadsOf";

        [ThreadStatic]
        private static List<CheckScope>? _checks;

        private static int _checkIds;

        // Every caller of Stack logs a top-level request about ReadsOf: the checks open around it are named and marked.
        public static string Stack()
        {
            var open = _checks is { Count: > 0 } checks ? string.Join(", ", checks.Select(c => "#" + c.Id + " " + c.Kind)) : "none";
            _checks?.ForEach(c => c.Asked = true);
            return "INSIDE CHECK OF A KEPT SOLUTION: " + open + "\n" + string.Join("\n", Environment.StackTrace.Split('\n').Where(l => l.Contains("UnnecessaryGuardGuard", StringComparison.Ordinal) && !l.Contains("OrderProbe", StringComparison.Ordinal)).Take(200));
        }

        public static CheckScope Check(string kind)
        {
            var scope = new CheckScope(Interlocked.Increment(ref _checkIds), kind);
            (_checks ??= new List<CheckScope>()).Add(scope);
            return scope;
        }

        public sealed class CheckScope(int id, string kind) : IDisposable
        {
            public int Id { get; } = id;

            public string Kind { get; } = kind;

            public bool Asked { get; set; }

            public bool Fits { get; set; }

            public void Dispose()
            {
                _ = _checks!.Remove(this);
                if (Asked)
                {
                    Log.Enqueue($"CHECK #{Id} {Kind} {(Fits ? "SUCCEEDED" : "FAILED")}\n");
                }
            }
        }

        public static bool Open(ISymbol key, string header)
        {
            if (_buffer is not null || !Watched(key))
            {
                _buffer?.AppendLine("NESTED REQUEST " + key.ToDisplayString() + " " + header);
                return false;
            }

            _buffer = new StringBuilder();
            _buffer.AppendLine("REQUEST " + key.ToDisplayString() + " " + header);
            _buffer.AppendLine(Stack());
            return true;
        }

        public static void E(string line) => _buffer?.AppendLine(line);

        public static void Close(bool opened, string result)
        {
            if (opened)
            {
                Log.Enqueue(_buffer!.ToString() + "END " + result + "\n");
                _buffer = null;
            }
        }
    }
}
