using System;
using System.Collections.Generic;
using System.Linq;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Where the guards and clamps of a program stand, in the order the renderer writes them: which function body each is in and
    /// its position. Class 1 reports one finding per body, so what follows a kept part in the same body is hidden by it.
    /// </summary>
    internal sealed class GuardMap
    {
        private static readonly string[] SameBodyHeaders = { "for", "foreach", "if", "while", "switch", "do", "else", "using", "lock" };

        private readonly Dictionary<int, (int Body, int Order)> _guards = new();
        private readonly Dictionary<int, (int Body, int Order)> _clamps = new();
        private readonly Dictionary<int, string> _texts = new();
        private readonly Dictionary<int, int> _partCounts = new();
        private int _helpers;
        private int _mainBody;
        private int _bodies;
        private int _order;
        private int _guardIndex;
        private int _clampIndex;

        private GuardMap()
        {
        }

        public static GuardMap Of(ProgramSpec program)
        {
            var map = new GuardMap();
            foreach (HelperSpec helper in program.Helpers)
            {
                map.Walk(helper.Items, map._bodies++);
            }

            map._helpers = program.Helpers.Count;
            map._mainBody = map._bodies;
            map.Walk(program.Items, map._bodies++);
            return map;
        }

        /// <summary>The body and position of a guard (a part index of -1 stands for a clamp, whose index is then the clamp's).</summary>
        public (int Body, int Order)? Find(int guardIndex, int index) =>
            (guardIndex >= 0 ? _guards : _clamps).TryGetValue(guardIndex >= 0 ? guardIndex : index, out (int Body, int Order) place) ? place : null;

        /// <summary>The text of a guard (its parts joined by ||, or the call).</summary>
        public string TextOf(int guardIndex) => _texts.GetValueOrDefault(guardIndex, string.Empty);

        public int PartsOf(int guardIndex) => _partCounts.GetValueOrDefault(guardIndex);

        /// <summary>
        /// The guards that can keep the guard from being reached: those before it in its body; for a guard in a helper method, the
        /// guards of the program's own body (a helper runs only when the body calls it).
        /// </summary>
        public IReadOnlyList<int> GuardsInFront(int guardIndex)
        {
            if (_guards.TryGetValue(guardIndex, out (int Body, int Order) place) && place.Body < _helpers)
            {
                return _guards.Where(pair => pair.Value.Body == _mainBody).Select(pair => pair.Key).OrderBy(index => index).ToList();
            }

            return GuardsBefore(guardIndex);
        }

        /// <summary>The guards in the same body that come before the guard, in program order.</summary>
        public IReadOnlyList<int> GuardsBefore(int guardIndex)
        {
            if (!_guards.TryGetValue(guardIndex, out (int Body, int Order) place))
            {
                return Array.Empty<int>();
            }

            var before = new List<int>();
            foreach (var pair in _guards)
            {
                if (pair.Value.Body == place.Body && pair.Value.Order < place.Order)
                {
                    before.Add(pair.Key);
                }
            }

            before.Sort();
            return before;
        }

        private void Walk(IReadOnlyList<ProgramItem> items, int body)
        {
            foreach (ProgramItem item in items)
            {
                switch (item)
                {
                    case GuardItem or CallGuardItem:
                        _texts[_guardIndex] = item is GuardItem guardItem ? string.Join(" || ", guardItem.Parts) : ((CallGuardItem)item).CallText;
                        _partCounts[_guardIndex] = item is GuardItem parts ? parts.Parts.Count : 1;
                        _guards[_guardIndex++] = (body, _order++);
                        break;
                    case ClampItem:
                        _clamps[_clampIndex++] = (body, _order++);
                        break;
                    case NestedItem nested:
                        Walk(nested.Items, StartsSameBody(nested.Header) ? body : _bodies++);
                        break;
                    default:
                        break;
                }
            }
        }

        private static bool StartsSameBody(string header)
        {
            string first = header.TrimStart().Split(' ', '(')[0];
            return Array.IndexOf(SameBodyHeaders, first) >= 0;
        }
    }
}
