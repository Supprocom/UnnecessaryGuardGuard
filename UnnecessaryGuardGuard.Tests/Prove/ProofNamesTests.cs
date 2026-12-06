using System;
using System.Linq;
using UnnecessaryGuardGuard.Cli.Prove;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.Prove
{
    public sealed class ProofNamesTests
    {
        [Fact]
        public void NamesAreCommaSeparatedAndTrimmed()
        {
            var names = ProofNames.Parse(TestAssert.Lines("Guard: x", "Proof: DeviceTests.A,  Ns.Sub.DeviceTests.B ,C.D"));

            TestAssert.SameStrings(names.ToArray(), "DeviceTests.A", "Ns.Sub.DeviceTests.B", "C.D");
        }

        [Fact]
        public void EmptyPartsAndRepeatsAreDropped()
        {
            var names = ProofNames.Parse(TestAssert.Lines("Proof: A.B,, A.B , "));

            TestAssert.SameStrings(names.ToArray(), "A.B");
        }

        [Fact]
        public void ProofLineWithoutNamesGivesNoNames()
        {
            Assert.True(ProofNames.HasProofLine(TestAssert.Lines("Proof:")));
            Assert.Empty(ProofNames.Parse(TestAssert.Lines("Proof:")));
        }

        [Fact]
        public void OtherLinesAreNotProofLines()
        {
            Assert.False(ProofNames.HasProofLine(TestAssert.Lines("Guard: x", "Trace: Proof: A.B", "proof: A.B")));
            Assert.Empty(ProofNames.Parse(TestAssert.Lines("Guard: x", "Trace: Proof: A.B")));
        }
    }
}
