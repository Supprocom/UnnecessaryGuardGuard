using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// The buffer sizes of <c>FileStream</c> that .NET defines, found by the symbol (the containing type, the constructor and the
    /// parameter): https://learn.microsoft.com/en-us/dotnet/api/system.io.filestream.-ctor, "For .NET Core 3.1+, ... 0 or 1
    /// disables buffering".
    /// </summary>
    internal static class DocumentedBuffering
    {
        // Each is a name for "no buffer", tested only for identity.
        private const long NoBuffer = 0;
        private const long AlsoNoBuffer = 1;

        /// <summary>True when the number is passed as a buffer size that switches buffering off.</summary>
        public static bool IsNoBuffer(IOperation? number)
        {
            var current = number;
            while (current?.Parent is IConversionOperation or IParenthesizedOperation)
            {
                current = current.Parent;
            }

            return current?.Parent is IArgumentOperation { Parameter: { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType: { } owner } } parameter }
                && string.Equals(parameter.Name, "bufferSize", StringComparison.Ordinal)
                && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(owner, "System.IO.FileStream")
                && Literals.IntegerValue(number) is NoBuffer or AlsoNoBuffer;
        }
    }
}
