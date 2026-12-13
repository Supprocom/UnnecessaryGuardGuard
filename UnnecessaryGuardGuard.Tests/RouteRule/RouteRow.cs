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
    /// <summary>
    /// One row of the route rule: a source with one guard, whether UGG reports the guard (Class 1) and which Info it gives, and what the
    /// code does when it runs. The same guard stands in a must-flag row (no route in the code) and in a must-not-flag row (the route added).
    /// </summary>
    internal sealed record RouteRow(
        string Name,
        string Source,
        string Guard,
        bool Class1,
        string? Execution,
        Func<Assembly, object?[]>? Args = null,
        HarnessOptions? Options = null,
        string? ExecutionSource = null,
        string? InfoRoute = null,
        string Entry = "Run",
        string EntryType = "Entry")
    {
        public override string ToString() => Name;
    }
}
