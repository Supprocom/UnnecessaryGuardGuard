using System.Threading.Tasks;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.CanonicalCases
{
    [Trait("Lane", "Canonical")]
    public sealed class CanonicalCasesBatch36Tests
    {
        private const string Source1570 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1570
            {
                public sealed class Name2
                {
                    public string Name3 { get; set; } = string.Empty;
                }

                public sealed class Sink
                {
                    private string? _name;
                    private float[]? _data;

                    public void Name4(string name, float[] data)
                    {
                        _name = name;
                        _data = data;
                    }

                    public override string ToString() => _name + _data?.Length;
                }

                public sealed class Holder
                {
                    private readonly Sink _value5 = new Sink();

                    // BEGIN_CITED
                    public void Name1(IReadOnlyList<Name2> value1, float[] value2)
                    {
                        string? value3 = null;
                        foreach (var value4 in value1)
                        {
                            if (value3 is null)
                                value3 = value4.Name3;
                            else if (value3 != value4.Name3)
                                return;   // <- MUST-FIRE here
                        }
                        if (value3 is not null)
                            _value5.Name4(value3, value2);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1570")]
        public Task CC1570Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1570",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.ThrownAwayWorkAlone,
                Source1570);

        private const string Source1571 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1571
            {
                public sealed class Name2
                {
                    public string Name3 { get; set; } = string.Empty;
                }

                public sealed class Sink
                {
                    private string? _name;
                    private float[]? _data;

                    public void Name4(string name, float[] data)
                    {
                        _name = name;
                        _data = data;
                    }

                    public override string ToString() => _name + _data?.Length;
                }

                public sealed class Holder
                {
                    private readonly Sink _value5 = new Sink();

                    // BEGIN_CITED
                    public void Name1(IReadOnlyList<Name2> value1, float[] value2)
                    {
                        string? value3 = null;
                        var value4 = false;
                        foreach (var value6 in value1)
                        {
                            if (value3 is null)
                                value3 = value6.Name3;
                            else if (value3 != value6.Name3)
                                value4 = true;
                        }
                        if (value4 || value3 is null)
                            return;   // <- MUST-FIRE here
                        _value5.Name4(value3, value2);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1571")]
        public Task CC1571Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1571",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.ThrownAwayWorkAlone,
                Source1571);

        private const string Source1572 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1572
            {
                public sealed class Name2
                {
                    public string Name3 { get; set; } = string.Empty;
                }

                public sealed class Sink
                {
                    private string? _name;
                    private float[]? _data;

                    public void Name4(string name, float[] data)
                    {
                        _name = name;
                        _data = data;
                    }

                    public override string ToString() => _name + _data?.Length;
                }

                public sealed class Holder
                {
                    private readonly Sink _value5 = new Sink();

                    // BEGIN_CITED
                    public bool Name1(IReadOnlyList<Name2> value1, float[] value2)
                    {
                        string? value3 = null;
                        foreach (var value4 in value1)
                        {
                            if (value3 is null)
                                value3 = value4.Name3;
                            else if (value3 != value4.Name3)
                                return false;   // <- MUST-FIRE here
                        }
                        _value5.Name4(value3 ?? throw new ArgumentException("empty", nameof(value1)), value2);
                        return true;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1572")]
        public Task CC1572Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1572",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.ThrownAwayWorkAlone,
                Source1572);

        private const string Source1573 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1573
            {
                public sealed class Name2
                {
                    public string Name3 { get; set; } = string.Empty;
                }

                public sealed class Sink
                {
                    private string? _name;
                    private float[]? _data;

                    public void Name4(string name, float[] data)
                    {
                        _name = name;
                        _data = data;
                    }

                    public override string ToString() => _name + _data?.Length;
                }

                public sealed class Holder
                {
                    private readonly Sink _value5 = new Sink();
                    private int _value6;

                    // BEGIN_CITED
                    public void Name1(IReadOnlyList<Name2> value1, float[] value2)
                    {
                        string? value3 = null;
                        foreach (var value4 in value1)
                        {
                            if (value3 is null)
                            {
                                value3 = value4.Name3;
                            }
                            else if (value3 != value4.Name3)
                            {
                                _value6++;
                                return;   // <- MUST-FIRE here
                            }
                        }
                        _value5.Name4(value3 ?? throw new ArgumentException("empty", nameof(value1)), value2);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1573")]
        public Task CC1573Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1573",
                CanonicalCaseHarness.Verdict.MustFire,
                CanonicalCaseHarness.Expectation.ThrownAwayWorkAlone,
                Source1573);

        private const string Source1574 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1574
            {
                public sealed class Name2
                {
                    public string Name3 { get; set; } = string.Empty;
                }

                public sealed class Sink
                {
                    private string? _name;
                    private float[]? _data;

                    public void Name4(string name, float[] data)
                    {
                        _name = name;
                        _data = data;
                    }

                    public override string ToString() => _name + _data?.Length;
                }

                public sealed class Holder
                {
                    private readonly Sink _value5 = new Sink();

                    // BEGIN_CITED
                    public void Name1(IReadOnlyList<Name2> value1, float[] value2)
                    {
                        string? value3 = null;
                        foreach (var value4 in value1)
                        {
                            if (value3 is null)
                                value3 = value4.Name3;
                            else if (value3 != value4.Name3)
                                throw new ArgumentException($"'{value3}' and '{value4.Name3}' differ.", nameof(value1));   // <- MUST-NOT-FIRE here
                        }
                        _value5.Name4(value3 ?? throw new ArgumentException("empty", nameof(value1)), value2);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1574")]
        public Task CC1574Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1574",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoThrownAwayWorkOrSkip,
                Source1574);

        private const string Source1575 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1575
            {
                public sealed class Name2
                {
                    public string Name3 { get; set; } = string.Empty;
                }

                public sealed class Sink
                {
                    private string? _name;
                    private float[]? _data;

                    public void Name4(string name, float[] data)
                    {
                        _name = name;
                        _data = data;
                    }

                    public override string ToString() => _name + _data?.Length;
                }

                public sealed class Holder
                {
                    private readonly Sink _value5 = new Sink();

                    // BEGIN_CITED
                    public void Name1(IReadOnlyList<Name2> value1, IReadOnlyList<float[]> value2)
                    {
                        for (var value3 = 0; value3 < value1.Count; value3++)
                            _value5.Name4(value1[value3].Name3, value2[value3]);   // <- MUST-NOT-FIRE here
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1575")]
        public Task CC1575Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1575",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoFindingAtAnySeverity,
                Source1575);

        private const string Source1576 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1576
            {
                public sealed class Name9
                {
                    public string Name7 { get; set; } = string.Empty;
                }

                public sealed class Name5
                {
                    private string? _merged;

                    public IReadOnlyList<Name9> Name6 { get; set; } = Array.Empty<Name9>();

                    public void Name8(string value) => _merged = value;

                    public override string ToString() => _merged ?? string.Empty;
                }

                public static class Holder
                {
                    // BEGIN_CITED
                    public static void Name1(Name5 value1)
                    {
                        string? value2 = null;
                        foreach (var value3 in value1.Name6)
                        {
                            if (value2 is null)
                                value2 = value3.Name7;
                            else if (value2 != value3.Name7)
                                return;   // <- MUST-NOT-FIRE here
                        }
                        if (value2 is not null)
                            value1.Name8(value2);
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1576")]
        public Task CC1576Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1576",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoThrownAwayWork,
                Source1576);

        private const string Source1577 =
            """"
            using System;
            using System.Collections.Generic;
            namespace CanonicalCase_1577
            {
                public sealed class Name2
                {
                    public string Name3 { get; set; } = string.Empty;
                }

                public static class Holder
                {
                    // BEGIN_CITED
                    public static bool Name1(IReadOnlyList<Name2> value1)
                    {
                        foreach (var value2 in value1)
                        {
                            if (value2.Name3 != value1[0].Name3)
                                return false;   // <- MUST-NOT-FIRE here
                        }
                        return true;
                    }
                    // END_CITED
                }
            }
            """";

        [Fact(DisplayName = "CC-1577")]
        public Task CC1577Async() =>
            CanonicalCaseHarness.VerifyAsync(
                "CC-1577",
                CanonicalCaseHarness.Verdict.MustNotFire,
                CanonicalCaseHarness.Expectation.NoErrorOrWarning,
                Source1577);
    }
}
