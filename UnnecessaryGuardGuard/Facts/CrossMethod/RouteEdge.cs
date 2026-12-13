
namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    /// <summary>One resolved route to one member: the value it gives it, or null when the value is unknown (grade 2).</summary>
    internal sealed class RouteEdge
    {
        public RouteEdge(RouteSite site, RouteValue? value)
        {
            Site = site;
            Value = value;
        }

        public RouteSite Site { get; }

        public RouteValue? Value { get; }
    }
}
