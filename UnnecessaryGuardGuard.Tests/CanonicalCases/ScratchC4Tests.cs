using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    public sealed class ScratchC4Tests
    {
        private const string S15 = """"
            using System;
            using System.Collections.Generic;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            namespace ScratchA
            {
                [Flags] internal enum ReachMask { None = 0, Parameters = 1, Members = 2 }
                internal static class P
                {
            // BEGIN_CITED
                    private const ReachMask Everything = ReachMask.Parameters | ReachMask.Members;   // <- MUST-NOT-FIRE here
            // END_CITED
                    internal static ReachMask Use(bool all) => all ? Everything : ReachMask.None;
                }
            }
            """";

        private const string S28 = """"
            using System;
            using System.Collections.Generic;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            namespace ScratchB
            {
                internal static class P
                {
                    internal static bool F(IOperation root)
                    {
                        foreach (var node in root.DescendantsAndSelf())
                        {
                            if (node is not (ILockOperation or ISimpleAssignmentOperation or ICompoundAssignmentOperation or IIncrementOrDecrementOperation))
                            {
                                continue;
                            }

                            if (node is ILockOperation)
                            {
                                return true;
                            }

                            var target = node switch
                            {
                                IAssignmentOperation assignment => assignment.Target,
                                IIncrementOrDecrementOperation step => step.Target,
                                _ => null,
                            };
            // BEGIN_CITED
                            if (target is IFieldReferenceOperation or IPropertyReferenceOperation)   // <- MUST-NOT-FIRE here
                            {
                                return true;
                            }
            // END_CITED
                        }

                        return false;
                    }
                }
            }
            """";

        private const string S30 = """"
            using System;
            using System.Collections.Generic;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            namespace ScratchC
            {
                internal static class P
                {
                    internal static bool F(IBlockOperation block, int index)
                    {
                        for (var i = 0; i < index; i++)
                        {
                            var node = block.Operations[i] is IExpressionStatementOperation expression ? expression.Operation : null;
            // BEGIN_CITED
                            if (node is IInvocationOperation call && call.Arguments.Length == 0)   // <- MUST-NOT-FIRE here
                            {
                                return true;
                            }
            // END_CITED
                        }

                        return false;
                    }
                }
            }
            """";

        private const string S31 = """"
            using System;
            using System.Collections.Generic;
            using Microsoft.CodeAnalysis;
            using Microsoft.CodeAnalysis.Operations;
            namespace ScratchD
            {
                internal static class P
                {
                    internal static bool F(IBinaryOperation comparison)
                    {
                        var left = comparison.LeftOperand;
                        var right = comparison.RightOperand;
                        var operand = left is not null && right is not null && right.ConstantValue.HasValue ? left : right is not null && left is not null && left.ConstantValue.HasValue ? right : null;
            // BEGIN_CITED
                        if (operand is null)   // <- MUST-NOT-FIRE here
                        {
                            return false;
                        }
            // END_CITED

                        return operand.Type is not null;
                    }
                }
            }
            """";

        [Fact(DisplayName = "CC-9915")] public Task A() => CanonicalCaseHarness.VerifyAsync("CC-9915", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity, S15, roslynReferences: true);
        [Fact(DisplayName = "CC-9928")] public Task B() => CanonicalCaseHarness.VerifyAsync("CC-9928", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity, S28, roslynReferences: true);
        [Fact(DisplayName = "CC-9930")] public Task C() => CanonicalCaseHarness.VerifyAsync("CC-9930", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity, S30, roslynReferences: true);
        [Fact(DisplayName = "CC-9931")] public Task D() => CanonicalCaseHarness.VerifyAsync("CC-9931", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity, S31, roslynReferences: true);
    }
}
