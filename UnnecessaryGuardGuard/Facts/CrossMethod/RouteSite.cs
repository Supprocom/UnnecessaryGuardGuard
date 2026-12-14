using System.Diagnostics;
using System.Globalization;
using System.IO;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>The place in the code where a route is.</summary>
    internal sealed class RouteSite
    {
        public RouteSite(RouteKind kind, Location location)
        {
            Kind = kind;
            Location = location;
        }

        public RouteKind Kind { get; }

        public Location Location { get; }

        /// <summary>The kind as the Info names it.</summary>
        public string KindName =>
            Kind switch
            {
                RouteKind.Reflection => "reflection",
                RouteKind.Deserialization => "deserialization",
                RouteKind.DeclaredDeserializable => "declared deserializable",
                RouteKind.UnsafeWrite => "unsafe write",
                RouteKind.Interop => "interop",
                RouteKind.Start => "thread or task start",
                RouteKind.Entry => "outside entry",
                _ => throw new UnreachableException("A RouteKind member has no branch here."),
            };

        /// <summary>The file name and line, like <c>SarifReader.cs:41</c>.</summary>
        public string Place
        {
            get
            {
                FileLinePositionSpan span = Location.GetLineSpan();
                return Path.GetFileName(span.Path) + ":" + (span.StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture);
            }
        }

        /// <summary>The route as the Info names it when its target cannot be resolved.</summary>
        public string DescribeUnresolved() => KindName + " at " + Place + " whose target cannot be resolved";

        /// <summary>The order of the Info: by file and line.</summary>
        public static int Compare(RouteSite left, RouteSite right)
        {
            FileLinePositionSpan a = left.Location.GetLineSpan();
            FileLinePositionSpan b = right.Location.GetLineSpan();
            int byPath = string.CompareOrdinal(a.Path, b.Path);
            return byPath != 0 ? byPath : a.StartLinePosition.CompareTo(b.StartLinePosition);
        }
    }
}
