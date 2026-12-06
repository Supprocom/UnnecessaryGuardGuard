using System.Threading.Tasks;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.NullSafety
{
    public sealed class ConstructorExitTests
    {
        private static Task CheckAsync(string body) => AnalyzerHarness.VerifyAsync(NullSafetySources.Preamble + body);

        [Fact]
        public async Task AMemberUnsetOnSomePathIsFlaggedAtTheConstructor()
        {
            await CheckAsync("""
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

                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task LoopsFinallyAndImplicitConstructorsAreFlagged()
        {
            await CheckAsync("""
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

                class FinallyMisses
                {
                    private string _a;

                    public {|UGG5003:FinallyMisses|}(bool flag)
                    {
                        try
                        {
                            if (flag)
                            {
                                _a = "x";
                            }
                        }
                        finally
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
            await CheckAsync("""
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

                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ThrowingFinallyAndOutPathsAreNotFlagged()
        {
            await CheckAsync("""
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
            await CheckAsync("""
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
        public async Task OnlyMemberNotNullHelpersCountAsAssignments()
        {
            await CheckAsync("""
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

                    public {|UGG5003:WhenHelper|}()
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
            await CheckAsync("""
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

        [Fact]
        public async Task ACatchThatLeavesAMemberUnsetIsFlagged()
        {
            await CheckAsync("""
                class CatchLeavesUnset
                {
                    private string _a;

                    public {|UGG5003:CatchLeavesUnset|}()
                    {
                        // UGG override: UGG3001
                        // Guard: swallows a failed load so the constructor still finishes.
                        // From: the loader, which may throw for a missing resource.
                        // Not fixed there: the loader belongs to another component.
                        // Proof: ConstructorExitTests.CatchPath
                        // Trace: none; the member keeps its default.
                        try
                        {
                            _a = Load();
                        }
                        catch (InvalidOperationException)
                        {
                        }
                    }

                    private static string Load() => "x";
                }
                """).ConfigureAwait(true);
        }

        [Fact]
        public async Task ACatchThatAssignsTheMemberIsNotFlagged()
        {
            await CheckAsync("""
                class CatchAssigns
                {
                    private string _a;

                    public CatchAssigns()
                    {
                        // UGG override: UGG3001
                        // Guard: swallows a failed load so the constructor still finishes.
                        // From: the loader, which may throw for a missing resource.
                        // Not fixed there: the loader belongs to another component.
                        // Proof: ConstructorExitTests.CatchPath
                        // Trace: none; the member keeps its default.
                        try
                        {
                            _a = Load();
                        }
                        catch (InvalidOperationException)
                        {
                            _a = "fallback";
                        }
                    }

                    private static string Load() => "x";
                }
                """).ConfigureAwait(true);
        }
    }
}
