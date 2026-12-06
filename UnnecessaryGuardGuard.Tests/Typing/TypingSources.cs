namespace UnnecessaryGuardGuard.Tests.Typing
{
    /// <summary>Source text shared by the Class 4 tests.</summary>
    internal static class TypingSources
    {
        /// <summary>Usings every Class 4 test source starts with, and the boundary attribute a project may declare itself.</summary>
        public const string Preamble = """
            using System;
            using System.Buffers.Binary;
            using System.Collections;
            using System.Collections.Generic;
            using System.Diagnostics.CodeAnalysis;
            using System.Dynamic;
            using System.IO;
            using System.Reflection;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using System.Text.Json;
            using System.Text.Json.Nodes;
            using System.Xml;
            using System.Xml.Linq;

            namespace UnnecessaryGuardGuard
            {
                [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor)]
                public sealed class GuardBoundaryAttribute : Attribute
                {
                }
            }

            """;
    }
}
