using System.Text;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>
    /// One place of a chain to a logging call and the rest of the chain, which methods share: a chain of any length costs one link for
    /// each method on it, and its text, <c>place &gt; place</c>, is written only where it is read.
    /// </summary>
    internal sealed class ChainLink
    {
        private readonly string _place;
        private readonly ChainLink? _next;

        public ChainLink(string place, ChainLink? next)
        {
            _place = place;
            _next = next;
        }

        public override string ToString()
        {
            var text = new StringBuilder(_place);
            for (var link = _next; link is not null; link = link._next)
            {
                text.Append(" > ").Append(link._place);
            }

            return text.ToString();
        }
    }
}
