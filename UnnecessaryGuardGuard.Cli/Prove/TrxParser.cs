using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Xml.Linq;
using UnnecessaryGuardGuard;

namespace UnnecessaryGuardGuard.Cli.Prove
{
    /// <summary>
    /// Reads the results of a TRX file (spec 10.4): <c>UnitTestResult@testId</c> joined to <c>UnitTest@id</c>, whose
    /// <c>TestMethod</c> names the class and the method.
    /// </summary>
    internal static class TrxParser
    {
        [GuardBoundary]
        private static bool IsNamed(XElement element, string localName) => string.Equals(element.Name.LocalName, localName, StringComparison.Ordinal);

        [GuardBoundary]
        public static ImmutableArray<TrxRow> Parse(string trx)
        {
            var document = XDocument.Parse(trx);
            var methods = new Dictionary<string, (string ClassName, string Name)>(StringComparer.Ordinal);
            foreach (var test in document.Descendants().Where(e => IsNamed(e, "UnitTest")))
            {
                var id = (string?)test.Attribute("id");
                var method = test.Elements().FirstOrDefault(e => IsNamed(e, "TestMethod"));
                if (id is null || method is null)
                {
                    continue;
                }

                methods[id] = (((string?)method.Attribute("className")) ?? string.Empty, ((string?)method.Attribute("name")) ?? string.Empty);
            }

            var rows = ImmutableArray.CreateBuilder<TrxRow>();
            foreach (var result in document.Descendants().Where(e => IsNamed(e, "UnitTestResult")))
            {
                var testId = (string?)result.Attribute("testId");
                if (testId is not null && methods.TryGetValue(testId, out var method))
                {
                    rows.Add(new TrxRow(method.ClassName, method.Name, ((string?)result.Attribute("outcome")) ?? string.Empty));
                }
            }

            return rows.ToImmutable();
        }
    }
}
