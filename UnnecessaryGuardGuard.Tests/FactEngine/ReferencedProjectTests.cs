using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>
    /// A referenced project reaches the analyzer as its compilation in <c>ugg report</c> and an editor. Its symbols then have
    /// syntax of their own, which no model here reads.
    /// </summary>
    public sealed class ReferencedProjectTests
    {
        private const string Library =
            """
            namespace Lib
            {
                public sealed class Named
                {
                    public override string ToString() => "x";
                }

                public struct Sized
                {
                    public readonly int Size;
                    public Sized(int size) { Size = size; }
                }

                public class Holder
                {
                    public readonly string Name = "n";
                    public readonly int[] Items = new int[4];
                    public static readonly int Limit = 10;
                    public const int Most = 100;
                    public static readonly System.TimeSpan Wait = System.TimeSpan.Zero;
                }

                public class Prop
                {
                    private int _value;
                    public int Value { get => _value; set => _value = value < 0 ? 0 : value; }
                    public string Text { get; set; } = "t";
                    public int Twice => _value * 2;
                    public void Store(int value) => _value = value;
                }

                public class Base
                {
                    public Base() { Reset(); }
                    public virtual void Reset() { }
                }

                public static class Helper
                {
                    public static void Require(object value)
                    {
                        if (value == null) throw new System.ArgumentNullException(nameof(value));
                    }

                    public static int Zero() => 0;
                }
            }
            """;

        private const string Application =
            """
            using Lib;

            namespace App
            {
                public sealed class Text
                {
                    private int _n;
                    public int M(Named x)
                    {
                        _n = 1;
                        var s = $"{x}";
                        if (_n != 1) return 0;
                        if (s == null) return 0;
                        return s.Length;
                    }
                }

                public sealed class Struct
                {
                    private int _n;
                    public int M()
                    {
                        _n = 1;
                        var v = new Sized(2);
                        if (_n != 1) return 0;
                        if (v.Size < 0) return 0;
                        return v.Size;
                    }
                }

                public sealed class Field
                {
                    private int _n;
                    public int M()
                    {
                        _n = 1;
                        var h = new Holder();
                        if (_n != 1) return 0;
                        if (h.Name == null) return 0;
                        if (h.Items == null) return 0;
                        if (h.Items.Length != 4) return 0;
                        if (Holder.Limit != 10) return 0;
                        return h.Name.Length + Holder.Most;
                    }
                }

                public sealed class Setter
                {
                    private int _n;
                    public int M(Prop p)
                    {
                        _n = 1;
                        p.Value = 5;
                        p.Store(3);
                        if (_n != 1) return 0;
                        if (p.Value < 0) return 0;
                        if (p.Text == null) return 0;
                        if (p.Twice < 0) return 0;
                        return p.Value;
                    }
                }

                public sealed class Derived : Base
                {
                    private readonly string _name = "d";
                    private readonly object _gate;

                    public Derived() { _gate = new object(); }

                    public override void Reset()
                    {
                        if (_name == null) return;
                        if (_gate == null) return;
                        System.Console.WriteLine(_name.Length);
                    }
                }

                public sealed class Calls
                {
                    private int _n;
                    public int M(object o, string? s)
                    {
                        _n = 1;
                        Helper.Require(o);
                        if (o == null) return 0;
                        var zero = Helper.Zero();
                        if (_n != 1) return 0;
                        s ??= Holder.Wait.ToString();
                        if (s == null) return 0;
                        return zero;
                    }
                }
            }
            """;

        [Fact]
        public async Task AProjectReferenceRaisesNoAnalyzerExceptionAsync()
        {
            var library = AnalyzerHarness.Compile(HarnessOptions.Default with { AssemblyName = "Lib" }, Library);
            Assert.Empty(AnalyzerHarness.CompilerErrors(library));
            var options = HarnessOptions.Default with { ExtraReferences = new List<MetadataReference> { library.ToMetadataReference() } };
            Assert.Empty(AnalyzerHarness.CompilerErrors(AnalyzerHarness.Compile(options, Application)));

            var diagnostics = await AnalyzerHarness.RunAsync(options, null, Application).ConfigureAwait(true);

            Assert.DoesNotContain(diagnostics, found => string.Equals(found.Id, "AD0001", System.StringComparison.Ordinal));
        }
    }
}
