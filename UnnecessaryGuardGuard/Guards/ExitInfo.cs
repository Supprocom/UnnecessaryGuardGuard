using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>How a branch leaves: the guard kind it gives and, for a refusal, the exception type thrown when known.</summary>
    internal sealed class ExitInfo
    {
        public ExitInfo(GuardKind kind, ITypeSymbol? exceptionType)
        {
            Kind = kind;
            ExceptionType = exceptionType;
        }

        public GuardKind Kind { get; }

        public ITypeSymbol? ExceptionType { get; }
    }
}
