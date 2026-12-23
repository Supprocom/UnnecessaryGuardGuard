#!/usr/bin/env python3
"""Writes UnnecessaryGuardGuard/Limits/SdkTimeouts.cs and SdkSizes.cs: the SDK members whose documentation says they take a
timeout, and the SDK constructor parameters it says give a size allocated up front.

Run from the repository root: python3 -I build/list-sdk-timeouts.py /usr/share/dotnet/packs

A parameter is listed when its <param> text speaks of a time-out or of time to wait, a property when its <summary> does.
No name of a member or a parameter is read to decide it; a parameter's name only says which parameter of the member it is,
because the XML files don't give the <param> elements in the order of the signature. The analyzer checks the type.
Where the documentation words it some other way, the member is added below by its exact ID, with the reason.

Not covered: Roslyn, MSBuild and Windows Desktop (no documentation of theirs is read here).
"""
import glob
import re
import sys
import xml.etree.ElementTree as ET

# The ways the documentation words a limit on waiting.
SAYS = re.compile(
    r"\btim(e|es|ed|ing)[- ]?outs?\b|\bto wait\b|\bwait time\b|\bwilling to wait\b|\bblocks waiting\b|\bthread is suspended\b"
    r"|\btime limit\b|\bwill wait\b|\bmaximum (amount of )?time\b|\bupper bound on time\b|\btime window\b",
    re.IGNORECASE)
# The ways it words a size allocated up front.
SIZE = re.compile(
    r"\binitial (internal )?(capacity|size)\b|\bstarting size\b|\binitial (number|size) of (elements|entries|items|query items|headers)\b"
    r"|\b(can|to) initially (contain|store)\b|\bbuffer size\b|\bsize(, in bytes,)? of (the )?buffer\b|\bsize of buffer\b"
    r"|\bcapacity with which to initialize\b|\bcapacity of the array to allocate\b",
    re.IGNORECASE)

# Timeouts the documentation doesn't word as one.
ADDED_TIMEOUTS = {
    "M:System.Net.Sockets.Socket.Close(System.Int32)#timeout": "the seconds allowed for queued data to be sent before closing",
    "P:System.Net.ServicePoint.ConnectionLeaseTimeout": "the milliseconds after which an active connection is closed",
    "P:System.Net.ServicePointManager.DnsRefreshTimeout": "how long, in milliseconds, a DNS resolution stays valid",
}

# Worded like a timeout and no duration.
NOT_TIMEOUTS = {
    "M:System.Threading.Thread.SpinWait(System.Int32)#iterations": "a count of loop iterations",
}

# Sizes the documentation doesn't word as allocated up front.
ADDED_SIZES = {
    "M:System.Net.CookieContainer.#ctor(System.Int32)#capacity": "the number of cookies the container holds",
    "M:System.Net.CookieContainer.#ctor(System.Int32,System.Int32,System.Int32)#capacity": "the number of cookies the container holds",
    "M:System.Reflection.Metadata.BlobBuilder.#ctor(System.Int32)#capacity": "the constructor has no documentation; the size of a chunk",
    "M:System.Security.AccessControl.DiscretionaryAcl.#ctor(System.Boolean,System.Boolean,System.Byte,System.Int32)#capacity": "the number of entries the list holds",
    "M:System.Security.AccessControl.DiscretionaryAcl.#ctor(System.Boolean,System.Boolean,System.Int32)#capacity": "the number of entries the list holds",
    "M:System.Security.AccessControl.RawAcl.#ctor(System.Byte,System.Int32)#capacity": "the number of entries the list holds",
    "M:System.Security.AccessControl.SystemAcl.#ctor(System.Boolean,System.Boolean,System.Byte,System.Int32)#capacity": "the number of entries the list holds",
    "M:System.Security.AccessControl.SystemAcl.#ctor(System.Boolean,System.Boolean,System.Int32)#capacity": "the number of entries the list holds",
    "M:System.Threading.Channels.BoundedChannelOptions.#ctor(System.Int32)#capacity": "the number of items the channel stores",
}

DURATIONS = {"System.Int16", "System.Int32", "System.Int64", "System.UInt16", "System.UInt32", "System.UInt64",
             "System.Single", "System.Double", "System.Decimal", "System.TimeSpan"}
PACKS = ("Microsoft.NETCore.App.Ref", "Microsoft.AspNetCore.App.Ref")
TIMEOUTS_OUTPUT = "UnnecessaryGuardGuard/Limits/SdkTimeouts.cs"
SIZES_OUTPUT = "UnnecessaryGuardGuard/Limits/SdkSizes.cs"


def text(element):
    return " ".join("".join(element.itertext()).split()) if element is not None else ""


def members(packs):
    for pack in PACKS:
        for path in sorted(glob.glob(f"{packs}/{pack}/*/ref/*/*.xml")):
            yield from ET.parse(path).getroot().iter("member")


def can_hold_a_duration(member):
    """Whether the method's documentation ID names a type of a duration among its parameters."""
    return any(re.search(r"[(,{]" + re.escape(type_id) + r"[,)}@]", member) for type_id in DURATIONS)


def parameter_ids(member, says):
    name = member.get("name", "")
    return {f"{name}#{parameter.get('name')}" for parameter in member.findall("param") if says.search(text(parameter))}


def write(output_path, summary, class_name, listed):
    entries = "".join(f'            "{entry}",\n' for entry in sorted(listed))
    with open(output_path, "w", encoding="utf-8", newline="\n") as output:
        output.write(HEADER.replace("SUMMARY", summary).replace("CLASS", class_name) + entries + FOOTER)
    print(f"{len(listed)} entries written to {output_path}", file=sys.stderr)


def main(packs):
    timeouts, sizes, documented = set(), set(), set()
    for member in members(packs):
        name = member.get("name", "")
        documented.add(name)
        if name.startswith("P:") and SAYS.search(text(member.find("summary"))):
            timeouts.add(name)
        elif name.startswith("M:"):
            if can_hold_a_duration(name):
                timeouts.update(parameter_ids(member, SAYS))
            if ".#ctor(" in name and "System.Int32" in name:
                sizes.update(parameter_ids(member, SIZE))

    # A hand-written ID that names nothing, or takes out nothing, is stale.
    stale = [entry for entry in [*ADDED_TIMEOUTS, *ADDED_SIZES]
             if (entry if entry.startswith("P:") else entry.rsplit("#", 1)[0]) not in documented]
    stale += [entry for entry in NOT_TIMEOUTS if entry not in timeouts]
    if stale:
        sys.exit("stale IDs: " + ", ".join(stale))

    write(TIMEOUTS_OUTPUT, TIMEOUTS_SUMMARY, "SdkTimeouts", (timeouts - set(NOT_TIMEOUTS)) | set(ADDED_TIMEOUTS))
    write(SIZES_OUTPUT, SIZES_SUMMARY, "SdkSizes", sizes | set(ADDED_SIZES))


TIMEOUTS_SUMMARY = """    /// The SDK members whose documentation says they take a timeout, by documentation ID: a property's ID, or a method's ID, '#' and the
    /// name of that method's parameter."""

SIZES_SUMMARY = """    /// The SDK constructor parameters whose documentation says they give a size allocated up front, by the constructor's documentation
    /// ID, '#' and the parameter's name."""

HEADER = """// <auto-generated>
// Written by build/list-sdk-timeouts.py from the documentation of the SDK's reference assemblies. Don't edit: run the script.
// </auto-generated>
using System;
using System.Collections.Generic;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
SUMMARY
    /// </summary>
    internal static class CLASS
    {
        public static readonly HashSet<string> Members = new(StringComparer.Ordinal)
        {
"""

FOOTER = """        };
    }
}
"""

if __name__ == "__main__":
    main(sys.argv[1])
