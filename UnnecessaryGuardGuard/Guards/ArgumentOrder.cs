using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The arguments of a call in the order of the parameters they fill; an argument that fills no parameter (a call with errors) comes first.</summary>
    internal static class ArgumentOrder
    {
        public static IOrderedEnumerable<IArgumentOperation> ByParameter(ImmutableArray<IArgumentOperation> arguments) =>
            arguments.OrderBy(argument => argument.Parameter?.Ordinal);
    }
}
