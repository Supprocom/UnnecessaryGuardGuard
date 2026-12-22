using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Tests.Harness;
using Xunit;

namespace UnnecessaryGuardGuard.Tests.FactEngine
{
    /// <summary>The interface taken for each OperationKind is the one Roslyn's own documentation of that kind names.</summary>
    public sealed class OperationKindInterfaceTests
    {
        [Fact]
        public void EveryInterfaceTakenForAKindIsTheDocumentedOne()
        {
            Assembly roslyn = typeof(Compilation).Assembly;
            var compilation = AnalyzerHarness.Compile(
                HarnessOptions.Default with { ExtraReferences = new[] { MetadataReference.CreateFromFile(roslyn.Location), MetadataReference.CreateFromFile(typeof(CSharpCompilation).Assembly.Location) }.ToList<MetadataReference>() },
                "class C { }");
            var symbols = compilation.GetTypeByMetadataName("Microsoft.CodeAnalysis.OperationKind")!.ContainingAssembly;
            string version = roslyn.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('-', '+')[0];
            string packages = Environment.GetEnvironmentVariable("NUGET_PACKAGES")
                ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".nuget", "packages");
            string documentation = Directory.GetFiles(Path.Combine(packages, "microsoft.codeanalysis.common", version, "lib"), "Microsoft.CodeAnalysis.xml", SearchOption.AllDirectories)[0];
            var members = XDocument.Load(documentation).Descendants("member").ToDictionary(m => m.Attribute("name")!.Value, StringComparer.Ordinal);

            int taken = 0;
            foreach (FieldInfo kind in typeof(OperationKind).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (RegisteredOperation.InterfaceOfKind(symbols, kind.Name) is not { } found)
                {
                    continue;
                }

                taken++;
                var named = members["F:Microsoft.CodeAnalysis.OperationKind." + kind.Name].Descendants("see").Select(see => see.Attribute("cref")?.Value);
                Assert.Contains("T:Microsoft.CodeAnalysis.Operations." + found.Name, named, StringComparer.Ordinal);
            }

            Assert.NotEqual(0, taken);
        }
    }
}
