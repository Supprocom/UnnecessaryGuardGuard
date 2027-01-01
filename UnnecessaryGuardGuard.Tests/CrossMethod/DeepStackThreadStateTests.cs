using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnnecessaryGuardGuard.Analysis;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CrossMethod
{
    /// <summary>Work that goes on on a new thread sees everything the analyzer keeps per thread.</summary>
    public sealed class DeepStackThreadStateTests
    {
        private static readonly Dictionary<string, string> StaysPerThread = new(StringComparer.Ordinal)
        {
            ["FactMap`1._spare"] = "only a pool of lists",
            ["DeepStack._justHopped"] = "says that this thread is the new one",
        };

        [Fact]
        public void EveryThreadStaticFieldGoesWithAHop()
        {
            var fields = typeof(UggAnalyzer).Assembly.GetTypes()
                .SelectMany(type => type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                .Where(field => field.IsDefined(typeof(ThreadStaticAttribute), inherit: false)
                    && !StaysPerThread.ContainsKey(field.DeclaringType?.Name + "." + field.Name))
                .ToArray();
            Assert.NotEmpty(fields);

            var before = fields.Select(field => field.GetValue(null)).ToArray();
            var set = fields.Select(field => Marker(field.FieldType)).ToArray();
            var seen = new object?[fields.Length];
            try
            {
                Put(fields, set);
                DeepStack.RunOnSufficientStack(
                    () =>
                    {
                        for (var index = 0; index < fields.Length; index++)
                        {
                            seen[index] = fields[index].GetValue(null);
                        }
                    },
                    static () => false);
            }
            finally
            {
                Put(fields, before);
            }

            Assert.All(
                Enumerable.Range(0, fields.Length),
                index => Assert.True(Equals(set[index], seen[index]), fields[index].DeclaringType?.Name + "." + fields[index].Name + " is not carried"));
        }

        private static void Put(FieldInfo[] fields, object?[] values)
        {
            for (var index = 0; index < fields.Length; index++)
            {
                fields[index].SetValue(null, values[index]);
            }
        }

        // A value the new thread would not have by itself; an object is only compared, never used.
        private static object Marker(Type type) =>
            type == typeof(int) ? 7
            : type == typeof(bool) ? true
            : RuntimeHelpers.GetUninitializedObject(type);
    }
}
