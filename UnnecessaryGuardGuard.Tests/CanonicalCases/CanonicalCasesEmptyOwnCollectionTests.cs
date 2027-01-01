using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    /// <summary>A method without parameters that returns when its own collection is empty (CC-2410 through CC-2419).</summary>
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesEmptyOwnCollectionTests
    {
        // CC-2410: nothing waits, so there is nothing to write: the skipped code only goes through the empty list.
        private const string Source2410 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2410
            {
                // BEGIN_CITED
                public sealed class Buffer(Stream target)
                {
                    private readonly List<byte> waiting = new();

                    public void Flush()
                    {
                        if (waiting.Count == 0)   // <- MUST-NOT-FIRE here
                            return;
                        target.Write(waiting.ToArray());
                        waiting.Clear();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2410")]
        public Task CC2410Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2410", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2410);

        // CC-2411: a store that sorts, merges and writes what waits, and counts the run: all of it is work on the empty list.
        private const string Source2411 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;
            using System.Runtime.InteropServices;

            namespace CanonicalCase_2411
            {
                // BEGIN_CITED
                public readonly record struct Entry(int Key, long Count);

                public sealed class Manifest
                {
                    public int NextRunId { get; set; }

                    public List<string> Runs { get; } = new();
                }

                public sealed class Store(Manifest manifest, string folder)
                {
                    private readonly List<Entry> pending = new();
                    private bool sorted;
                    private bool changed;

                    public void Add(Entry entry)
                    {
                        pending.Add(entry);
                        sorted = false;
                    }

                    public bool Changed => changed;

                    public void Flush()
                    {
                        if (pending.Count == 0)   // <- MUST-NOT-FIRE here
                            return;

                        if (!sorted)
                            pending.Sort((left, right) => left.Key.CompareTo(right.Key));

                        var merged = new List<Entry>(pending.Count);
                        foreach (var entry in CollectionsMarshal.AsSpan(pending))
                        {
                            if (merged.Count > 0 && merged[^1].Key == entry.Key)
                                merged[^1] = new Entry(entry.Key, merged[^1].Count + entry.Count);
                            else
                                merged.Add(entry);
                        }

                        var name = "run-" + manifest.NextRunId++;
                        File.WriteAllLines(Path.Combine(folder, name), merged.ConvertAll(entry => entry.Key + " " + entry.Count));
                        manifest.Runs.Add(name);
                        sorted = true;
                        changed = true;
                        pending.Clear();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2411")]
        public Task CC2411Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2411", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2411);

        // CC-2412: Twin of CC-2410: the list tested is not the one the rest works through.
        private const string Source2412 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2412
            {
                // BEGIN_CITED
                public sealed class Buffer(Stream target)
                {
                    private readonly List<byte> waiting = new();
                    private readonly List<byte> ready = new();

                    public void Flush()
                    {
                        if (waiting.Count == 0)   // <- MUST-FIRE here
                            return;
                        target.Write(ready.ToArray());
                        ready.Clear();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2412")]
        public Task CC2412Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2412", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2412);

        // CC-2413: Twin of CC-2410: the return also depends on a flag, and once it is set the bytes that wait are lost with no record.
        private const string Source2413 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2413
            {
                // BEGIN_CITED
                public sealed class Buffer(Stream target)
                {
                    private readonly List<byte> waiting = new();
                    private bool closed;

                    public void Close() => closed = true;

                    public void Flush()
                    {
                        if (waiting.Count == 0 || closed)   // <- MUST-FIRE here
                            return;
                        target.Write(waiting.ToArray());
                        waiting.Clear();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2413")]
        public Task CC2413Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2413", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.SilentSkip, Source2413);

        // CC-2414: Twin of CC-2410: the method takes a parameter that the rest uses.
        private const string Source2414 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2414
            {
                // BEGIN_CITED
                public sealed class Buffer
                {
                    private readonly List<byte> waiting = new();

                    public void Flush(Stream target)
                    {
                        if (waiting.Count == 0)   // <- MUST-FIRE here
                            return;
                        target.Write(waiting.ToArray());
                        waiting.Clear();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2414")]
        public Task CC2414Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2414", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2414);

        // CC-2415: an async method that returns when its own queue is empty, and otherwise sends what is queued.
        private const string Source2415 =
            """"
            #nullable enable
            using System.Collections.Concurrent;
            using System.IO;
            using System.Threading.Tasks;

            namespace CanonicalCase_2415
            {
                // BEGIN_CITED
                public sealed class Sender(TextWriter target)
                {
                    private readonly ConcurrentQueue<string> queued = new();

                    public void Add(string line) => queued.Enqueue(line);

                    public async Task SendAsync()
                    {
                        if (queued.IsEmpty)   // <- MUST-NOT-FIRE here
                            return;

                        foreach (var line in queued)
                            await target.WriteLineAsync(line);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2415")]
        public Task CC2415Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2415", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2415);

        // CC-2416: the rest also works through a second list, whose elements the return passes over.
        private const string Source2416 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2416
            {
                // BEGIN_CITED
                public sealed class Buffer(Stream target)
                {
                    private readonly List<byte> _waiting = new();
                    private readonly List<byte> _failed = new();

                    public void Flush()
                    {
                        if (_waiting.Count == 0)   // <- MUST-FIRE here
                            return;
                        target.Write(_waiting.ToArray());
                        foreach (var x in _failed)
                            target.WriteByte(x);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2416")]
        public Task CC2416Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2416", CanonicalCaseHarness.Verdict.MustFire, CanonicalCaseHarness.Expectation.InfoOnlyClass3, Source2416);

        // CC-2417: Twin of CC-2416: the rest only adds to the second list.
        private const string Source2417 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;

            namespace CanonicalCase_2417
            {
                // BEGIN_CITED
                public sealed class Buffer(Stream target)
                {
                    private readonly List<byte> _waiting = new();
                    private readonly List<byte> _done = new();

                    public void Flush()
                    {
                        if (_waiting.Count == 0)   // <- MUST-NOT-FIRE here
                            return;
                        target.Write(_waiting.ToArray());
                        _done.Add(0);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2417")]
        public Task CC2417Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2417", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2417);

        // CC-2418: no element waits, asked with Any().
        private const string Source2418 =
            """"
            #nullable enable
            using System.Collections.Generic;
            using System.IO;
            using System.Linq;

            namespace CanonicalCase_2418
            {
                // BEGIN_CITED
                public sealed class Buffer(Stream target)
                {
                    private readonly List<byte> _waiting = new();

                    public void Flush()
                    {
                        if (!_waiting.Any())   // <- MUST-NOT-FIRE here
                            return;
                        target.Write(_waiting.ToArray());
                        _waiting.Clear();
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2418")]
        public Task CC2418Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2418", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2418);

        // CC-2419: the array is empty, asked with Length.
        private const string Source2419 =
            """"
            #nullable enable
            using System.IO;

            namespace CanonicalCase_2419
            {
                // BEGIN_CITED
                public sealed class Buffer(Stream target, byte[] waiting)
                {
                    private readonly byte[] _waiting = waiting;

                    public void Flush()
                    {
                        if (_waiting.Length == 0)   // <- MUST-NOT-FIRE here
                            return;
                        target.Write(_waiting);
                    }
                }
                // END_CITED
            }
            """";

        [Fact(DisplayName = "CC-2419")]
        public Task CC2419Async() =>
            CanonicalCaseHarness.VerifyAsync("CC-2419", CanonicalCaseHarness.Verdict.MustNotFire, CanonicalCaseHarness.Expectation.NoClass3AtAnySeverity, Source2419);
    }
}
