using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    // Where a skip ends and where it only looks like one (0.1.3): the end of a recursion, a call that works and prints, an early return of a local.
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesSkipEndsTests
    {
        // CC-1994: a countdown ends where there is nothing left to count.
        private const string Source1994 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1994
            {
                // BEGIN_CITED
                public static class C
                {
                    public static void Loop(int n)
                    {
                        if (n > 0)   // <- MUST-NOT-FIRE here
                        {
                            Loop(n - 1);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1994")]
        public Task CC1994Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1994", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1994);

        // CC-1995: a depth limit cuts the tree off and says nothing.
        private const string Source1995 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1995
            {
                // BEGIN_CITED
                public sealed class Node { public List<Node> Children { get; } = new(); }
                public static class C
                {
                    public static void Walk(Node node, int depth, int most, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (depth < most)   // <- MUST-FIRE here
                        {
                            foreach (var child in node.Children)
                            {
                                Walk(child, depth + 1, most, found);
                            }
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1995")]
        public Task CC1995Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1995", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1995);

        // CC-2195: the recursion ends because the parameter has no more parts.
        private const string Source2195 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2195
            {
                // BEGIN_CITED
                public sealed class Node { public Node? Left { get; init; } }
                public static class C
                {
                    public static void Walk(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node.Left is not null)   // <- MUST-NOT-FIRE here
                        {
                            Walk(node.Left, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2195")]
        public Task CC2195Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2195", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2195);

        // CC-2284: CC-2195 with one fact changed: the part tested isn't the part walked, so a right branch is lost wherever there is no left one.
        private const string Source2284 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2284
            {
                // BEGIN_CITED
                public sealed class Node { public Node? Left { get; init; } public Node? Right { get; init; } }
                public static class C
                {
                    public static void Walk(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node.Left is not null)   // <- MUST-FIRE here
                        {
                            Walk(node.Right, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2284")]
        public Task CC2284Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2284", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2284);

        // CC-2285: a size limit other than "not empty" cuts off what lies under it.
        private const string Source2285 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2285
            {
                // BEGIN_CITED
                public sealed class Node { public List<Node> Children { get; } = new(); }
                public static class C
                {
                    public static void Walk(List<Node> nodes, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(nodes);
                        ArgumentNullException.ThrowIfNull(found);
                        found.AddRange(nodes);
                        if (nodes.Count > 3)   // <- MUST-FIRE here
                        {
                            foreach (var node in nodes)
                            {
                                Walk(node.Children, found);
                            }
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2285")]
        public Task CC2285Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2285", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2285);

        // CC-2286: a number that is no size says nothing about what lies under the node.
        private const string Source2286 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2286
            {
                // BEGIN_CITED
                public sealed class Node { public Node? Left { get; init; } public int Weight { get; init; } }
                public static class C
                {
                    public static void Walk(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node.Weight > 0)   // <- MUST-FIRE here
                        {
                            Walk(node.Left, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2286")]
        public Task CC2286Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2286", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2286);

        // CC-2287: CC-2195 written as a pattern.
        private const string Source2287 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2287
            {
                // BEGIN_CITED
                public sealed class Node { public Node? Left { get; init; } public Node? Right { get; init; } }
                public static class C
                {
                    public static void Walk(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node is { Left: not null })   // <- MUST-NOT-FIRE here
                        {
                            Walk(node.Left, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2287")]
        public Task CC2287Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2287", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2287);

        // CC-2288: CC-2284 written as a pattern.
        private const string Source2288 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2288
            {
                // BEGIN_CITED
                public sealed class Node { public Node? Left { get; init; } public Node? Right { get; init; } }
                public static class C
                {
                    public static void Walk(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node is { Left: not null })   // <- MUST-FIRE here
                        {
                            Walk(node.Right, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2288")]
        public Task CC2288Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2288", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2288);

        // CC-2289: only some nodes are branches, so the left part of every other node is passed over.
        private const string Source2289 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2289
            {
                // BEGIN_CITED
                public class Node { public Node? Left { get; init; } }
                public sealed class Branch : Node { }
                public static class C
                {
                    public static void Walk(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node is Branch)   // <- MUST-FIRE here
                        {
                            Walk(node.Left, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2289")]
        public Task CC2289Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2289", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2289);

        // CC-2290: CC-1995 with a second test: the depth still cuts the tree off.
        private const string Source2290 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2290
            {
                // BEGIN_CITED
                public sealed class Node { public Node? Left { get; init; } }
                public static class C
                {
                    public static void Walk(Node node, int depth, int most, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (depth < most && node.Left is not null)   // <- MUST-FIRE here
                        {
                            Walk(node.Left, depth + 1, most, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2290")]
        public Task CC2290Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2290", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2290);

        // CC-2291: both parts have to be there, so a left part without a right one is passed over.
        private const string Source2291 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2291
            {
                // BEGIN_CITED
                public sealed class Node { public Node? Left { get; init; } public Node? Right { get; init; } }
                public static class C
                {
                    public static void Walk(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node.Left is not null && node.Right is not null)   // <- MUST-FIRE here
                        {
                            Walk(node.Left, found);
                            Walk(node.Right, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2291")]
        public Task CC2291Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2291", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2291);

        // CC-2292: both tests say only that there is something left to walk.
        private const string Source2292 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2292
            {
                // BEGIN_CITED
                public sealed class Node { public Node? Left { get; init; } }
                public static class C
                {
                    public static void Walk(Node? node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(found);
                        if (node is not null && node.Left is not null)   // <- MUST-NOT-FIRE here
                        {
                            Walk(node.Left, found);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2292")]
        public Task CC2292Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2292", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2292);

        // CC-2293: an empty list has no child, so testing that it holds one passes nothing over, however the test is written.
        private const string Source2293 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_2293
            {
                // BEGIN_CITED
                public sealed class Node { public List<Node> Children { get; } = new(); }
                public static class C
                {
                    public static void Walk(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node.Children.Count > 0)   // <- MUST-NOT-FIRE here
                        {
                            foreach (var child in node.Children)
                            {
                                Walk(child, found);
                            }
                        }
                    }

                    public static void WalkByPattern(Node node, List<Node> found)
                    {
                        ArgumentNullException.ThrowIfNull(node);
                        ArgumentNullException.ThrowIfNull(found);
                        found.Add(node);
                        if (node is { Children.Count: > 0 })   // <- MUST-NOT-FIRE here
                        {
                            foreach (var child in node.Children)
                            {
                                WalkByPattern(child, found);
                            }
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2293")]
        public Task CC2293Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2293", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoThrownAwayWorkOrSkip, Source2293);

        // CC-1996: the sink works and prints: on the skipping side neither happens.
        private const string Source1996 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1996
            {
                // BEGIN_CITED
                public sealed class Sink
                {
                    private readonly List<ulong> _seen = new();
                    public void Offer(ulong seq) { _seen.Add(seq); Console.WriteLine(seq); }
                }
                public static class C
                {
                    public static void M(ulong seq, int kind, Sink sink)
                    {
                        ArgumentNullException.ThrowIfNull(sink);
                        if (kind != 2)   // <- MUST-FIRE here
                        {
                            sink.Offer(seq);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1996")]
        public Task CC1996Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1996", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1996);

        // CC-1997: the call only prints.
        private const string Source1997 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1997
            {
                // BEGIN_CITED
                public sealed class Sink
                {
                    private readonly List<ulong> _seen = new();
                    public void Offer(ulong seq) { Console.WriteLine(seq); }
                }
                public static class C
                {
                    public static void M(ulong seq, int kind, Sink sink)
                    {
                        ArgumentNullException.ThrowIfNull(sink);
                        if (kind != 2)   // <- MUST-NOT-FIRE here
                        {
                            sink.Offer(seq);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1997")]
        public Task CC1997Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1997", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source1997);

        // CC-1998: an early return of the local the method returns, which has one value, stops like return.
        private const string Source1998 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1998
            {
                // BEGIN_CITED
                public sealed class Learner { private readonly List<ulong> _seen = new(); public void Offer(ulong seq) { _seen.Add(seq); } }
                public static class C
                {
                    public static List<ulong> Observe(ulong seq, int kind, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(learner);
                        var kept = new List<ulong>();
                        if (kind == 2)   // <- MUST-FIRE here
                        {
                            return kept;
                        }

                        learner.Offer(seq);
                        return kept;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1998")]
        public Task CC1998Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1998", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1998);

        // CC-1999: what the early return passes over only fills the returned local, in a method without XML documentation (0.1.3 filter documentation rule: UGG3105 Warning).
        private const string Source1999 =
            """"
            #nullable enable
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1999
            {
                // BEGIN_CITED
                public sealed class Learner { private readonly List<ulong> _seen = new(); public void Offer(ulong seq) { _seen.Add(seq); } }
                public static class C
                {
                    public static List<ulong> Observe(ulong seq, int kind, Learner learner)
                    {
                        ArgumentNullException.ThrowIfNull(learner);
                        var kept = new List<ulong>();
                        if (kind == 2)   // <- MUST-FIRE here
                        {
                            return kept;
                        }

                        kept.Add(seq);
                        return kept;
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-1999")]
        public Task CC1999Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-1999", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source1999);

        // CC-2196: the sink writes a file through .NET and prints.
        private const string Source2196 =
            """"
            #nullable enable
            using System;
            using System.Globalization;
            using System.IO;
            namespace CanonicalCase_2196
            {
                // BEGIN_CITED
                public sealed class Sink
                {
                    private readonly string _path;
                    public Sink(string path) { _path = path; }
                    public void Offer(ulong seq) { File.AppendAllText(_path, seq.ToString(CultureInfo.InvariantCulture)); Console.WriteLine(seq); }
                }

                public static class C
                {
                    public static void M(ulong seq, int kind, Sink sink)
                    {
                        ArgumentNullException.ThrowIfNull(sink);
                        if (kind != 2)   // <- MUST-FIRE here
                        {
                            sink.Offer(seq);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2196")]
        public Task CC2196Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2196", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2196);

        // CC-2197: the sink only counts, and prints the count.
        private const string Source2197 =
            """"
            #nullable enable
            using System;
            using System.Globalization;
            using System.IO;
            namespace CanonicalCase_2197
            {
                // BEGIN_CITED
                public sealed class Sink
                {
                    private int _offered;
                    public void Offer(ulong seq) { _offered++; Console.WriteLine(_offered); }
                }

                public static class C
                {
                    public static void M(ulong seq, int kind, Sink sink)
                    {
                        ArgumentNullException.ThrowIfNull(sink);
                        if (kind != 2)   // <- MUST-NOT-FIRE here
                        {
                            sink.Offer(seq);
                        }
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2197")]
        public Task CC2197Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2197", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2197);
    }
}
