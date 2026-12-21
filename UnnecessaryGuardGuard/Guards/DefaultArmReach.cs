using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>What the catch-all arm of a switch expression catches, computed exactly from the patterns of the arms before it.</summary>
    internal enum DefaultArmReach
    {
        /// <summary>The patterns are not constants, relations or their combinations: nothing is computed.</summary>
        NotComputable,

        /// <summary>The catch-all arm takes only the open range above the highest bound; everything at or below it is covered.</summary>
        RangeTail,

        /// <summary>The catch-all arm answers keys no arm considers: values below a bound, between arms, NaN, or members the arms don't name.</summary>
        Unlisted,

        /// <summary>The catch-all arm answers the named members of an enum the arms leave unlisted.</summary>
        UnlistedMembers,

        /// <summary>Every declared member of an enum is listed by an unguarded arm; the catch-all arm answers only values outside the declaration.</summary>
        EveryMemberListed,
    }
}
