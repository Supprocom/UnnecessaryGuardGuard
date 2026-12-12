using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Whether a branch always ends in a throw.</summary>
    internal static class ThrowExits
    {
        /// <summary>True for a throw, a call that does not return, or a block whose last statement is one.</summary>
        public static bool EndsInThrow(IOperation? branch) =>
            branch switch
            {
                IThrowOperation => true,
                IBlockOperation block => EndsInThrow(block.Operations.LastOrDefault()),
                IExpressionStatementOperation { Operation: IThrowOperation } => true,
                IExpressionStatementOperation { Operation: IInvocationOperation call } => GuardWalker.IsDoesNotReturn(call.TargetMethod),
                _ => false,
            };
    }
}
