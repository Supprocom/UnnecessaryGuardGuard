using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The arguments of a call in the order of the parameters they fill.</summary>
    internal static class ArgumentOrder
    {
        // UGG override: UGG7001
        // Why: an argument that has no parameter sorts with the first one: zero is where parameter ordinals start.
        public static IOrderedEnumerable<IArgumentOperation> ByParameter(ImmutableArray<IArgumentOperation> arguments) =>
            arguments.OrderBy(argument => argument.Parameter is { } parameter ? parameter.Ordinal : 0);
    }
}
