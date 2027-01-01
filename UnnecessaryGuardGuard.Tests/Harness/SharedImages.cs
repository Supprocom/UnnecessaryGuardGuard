using System;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Tests.Harness
{
    /// <summary>
    /// References to assemblies on disk. Each call makes a reference of its own, with symbols of its own, but all of them read one copy
    /// of the file's bytes: a set of the framework's assemblies takes 60 MB, and a run makes about a hundred of them.
    /// </summary>
    internal static class SharedImages
    {
        private static readonly ConcurrentDictionary<string, Lazy<ImmutableArray<byte>>> Images = new(StringComparer.Ordinal);

        public static MetadataReference ReferenceOf(string path) =>
            MetadataReference.CreateFromImage(
                Images.GetOrAdd(path, static file => new Lazy<ImmutableArray<byte>>(() => ImmutableCollectionsMarshal.AsImmutableArray(File.ReadAllBytes(file)))).Value,
                filePath: path);
    }
}
