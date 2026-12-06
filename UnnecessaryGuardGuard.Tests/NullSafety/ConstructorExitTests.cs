using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    public sealed class ConstructorExitTests
    {
        private static Task Verify(string body) => AnalyzerHarness.VerifyAsync(NullSafetySources.Preamble + body);

        [Fact]
        public async Task AMemberUnsetOnSomePathIsFlaggedAtTheConstructor()
        {
            await Verify("""
                class Branch
                {
                    private string _a;
                    private string B { get; set; }

                    public {|UGG5003:Branch|}(bool flag)
                    {
                        if (flag)
                        {
                            _a = "x";
                            B = "y";
                        }
                        else
                        {
                            _a = "z";
                        }
                    }
                }

                class Both
                {
                    private string _a;
                    private string B { get; set; }

                    public {|UGG5003:Both|}()
                    {
                    }
                }

                class Loop
                {
                    private string _a;

                    public {|UGG5003:Loop|}(bool flag)
                    {
                        while (flag)
                        {
                            _a = "x";
                            flag = false;
                        }
                    }
                }

                class CatchPath
                {
                    private string _a;

                    public {|UGG5003:CatchPath|}()
                    {
                        try
                        {
                            _a = "x";
                        }
                        catch (InvalidOperationException)
                        {
                        }
                    }
                }

                class {|UGG5003:ImplicitConstructor|}
                {
                    private string _name;
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task MembersAssignedOnEveryPathAreNotFlagged()
        {
            await Verify("""
                class AllAssigned
                {
                    private string _a;
                    private string B { get; set; }

                    public AllAssigned(bool flag)
                    {
                        if (flag)
                        {
                            _a = "x";
                            B = "y";
                        }
                        else
                        {
                            _a = "z";
                            this.B = "w";
                        }
                    }
                }

                class Throwing
                {
                    private string _a;

                    public Throwing(bool flag)
                    {
                        if (flag)
                        {
                            _a = "x";
                        }
                        else
                        {
                            throw new InvalidOperationException();
                        }
                    }
                }

                class FinallyAssigns
                {
                    private string _a;

                    public FinallyAssigns()
                    {
                        try
                        {
                        }
                        finally
                        {
                            _a = "x";
                        }
                    }
                }

                class OutAssigned
                {
                    private string _a;

                    private static void Make(out string value)
                    {
                        value = string.Empty;
                    }

                    public OutAssigned()
                    {
                        Make(out _a);
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task RequiredInitializedAndNullableMembersAreNotFlagged()
        {
            await Verify("""
                class RequiredMembers
                {
                    public required string A { get; set; }

                    public required string F;

                    public RequiredMembers()
                    {
                    }
                }

                class Initialized
                {
                    private string _a = string.Empty;
                    private string B { get; set; } = string.Empty;

                    public Initialized()
                    {
                    }
                }

                class NullableMembers
                {
                    private string? _a;
                    private int _n;
                    private static string _shared;

                    public NullableMembers()
                    {
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task MemberNotNullHelpersCountAsAssignments()
        {
            await Verify("""
                class Helper
                {
                    private string _a;

                    public Helper()
                    {
                        Init();
                    }

                    [MemberNotNull(nameof(_a))]
                    private void Init()
                    {
                        _a = "x";
                    }
                }

                class WhenHelper
                {
                    private string _a;

                    public WhenHelper()
                    {
                        TryInit();
                    }

                    [MemberNotNullWhen(true, nameof(_a))]
                    private bool TryInit()
                    {
                        _a = "x";
                        return true;
                    }
                }

                class Unrelated
                {
                    private string _a;

                    public {|UGG5003:Unrelated|}()
                    {
                        Other();
                    }

                    private void Other()
                    {
                        _a = "x";
                    }
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ConstructorsThatChainToThisAreNotFlagged()
        {
            await Verify("""
                class Chained
                {
                    private string _a;

                    public Chained() : this("x")
                    {
                    }

                    public Chained(string a)
                    {
                        _a = a;
                    }
                }
                """).ConfigureAwait(true);
        }
    }
}
