using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>A constant that stands where data would, on one side of <paramref name="Condition"/>, with nothing recording it.</summary>
    internal sealed record ReplacedValue(SyntaxNode Node, IOperation Choice, IOperation Condition, IOperation Constant, bool ConstantWhenFalse);
}
