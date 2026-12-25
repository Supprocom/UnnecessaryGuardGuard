using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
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

        public static string Stack() => string.Join("\n", Environment.StackTrace.Split('\n').Where(l => l.Contains("UnnecessaryGuardGuard", StringComparison.Ordinal) && !l.Contains("OrderProbe", StringComparison.Ordinal)).Take(60));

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
