using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>
    /// The owner's rule against silent loss: an exception a catch turns into a value fixed in the code, and records nowhere, is lost, so
    /// the catch is a Warning.
    /// </summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesCatchReturnTests
    {
        // CC-1850: a catch that returns null for a failure and records nothing
        private const string Source1850 =
            """"
            using System;
            using System.IO;

            namespace CanonicalCase_1850
            {
                internal static class Holder
                {
                    public static byte[]? Run(byte[] content, byte[] old, byte[] key) => EncryptAgain(content, old, key);

            // BEGIN_CITED
                    private static byte[]? EncryptAgain(byte[] content, byte[] old, byte[] key)
                    {
                        try
                        {
                            return Cipher.Encrypt(Cipher.Decrypt(content, old), key);
                        }
                        catch (CipherException)    // <- MUST-FIRE here
                        {
                            return null;
                        }
                    }
            // END_CITED
                }

                internal sealed class CipherException : Exception
                {
                }

                internal static class Cipher
                {
                    public static byte[] Decrypt(byte[] content, byte[] key) => content.Length > key.Length ? content : throw new CipherException();

                    public static byte[] Encrypt(byte[] content, byte[] key) => content.Length > key.Length ? content : throw new CipherException();
                }
            }
            """";

        [Fact(DisplayName = "CC-1850")]
        public Task CC1850Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1850",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReject,
                Source1850);

        // CC-1851: a filtered catch that returns true, so the caller goes on without the lock it asked for
        private const string Source1851 =
            """"
            using System;
            using System.IO;

            namespace CanonicalCase_1851
            {
                internal static class Holder
                {
                    public static bool Run(string path, out IDisposable? file) => TryOpen(path, out file);

            // BEGIN_CITED
                    private static bool TryOpen(string path, out IDisposable? file)
                    {
                        file = null;
                        try
                        {
                            file = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Read, FileShare.None);
                            return true;
                        }
                        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)    // <- MUST-FIRE here
                        {
                            return true;
                        }
                    }
            // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1851")]
        public Task CC1851Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1851",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.SilentReplace,
                Source1851);
    }
}
