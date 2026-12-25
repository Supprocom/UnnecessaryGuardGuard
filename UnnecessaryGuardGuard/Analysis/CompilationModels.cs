using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Analysis
{
    /// <summary>
    /// One cached <see cref="SemanticModel"/> per <see cref="SyntaxTree"/> of a <see cref="Compilation"/>, shared across areas and
    /// rules so bound member models, operations and nullable flow states are not rebuilt by fresh semantic model instances.
    /// </summary>
    internal static class CompilationModels
    {
        private static readonly ConditionalWeakTable<Compilation, ConcurrentDictionary<SyntaxTree, SemanticModel>> Models = new();

        /// <summary>The per-tree semantic model dictionary for <paramref name="compilation"/>.</summary>
        public static ConcurrentDictionary<SyntaxTree, SemanticModel> MapOf(Compilation compilation) =>
            Models.GetValue(compilation, static _ => new ConcurrentDictionary<SyntaxTree, SemanticModel>());

        /// <summary>
        /// Keeps the driver's own model of a tree, handed to UGG while the driver works on that tree. The driver forgets its model
        /// once it has finished the tree, so a model asked for later is a new one and binds every body it is asked about again.
        /// </summary>
        public static void Keep(Compilation compilation, SemanticModel model) => _ = MapOf(compilation).TryAdd(model.SyntaxTree, model);

        /// <summary>The cached <see cref="SemanticModel"/> of <paramref name="tree"/> in <paramref name="compilation"/>.</summary>
        public static SemanticModel Of(Compilation compilation, SyntaxTree tree)
        {
            ConcurrentDictionary<SyntaxTree, SemanticModel> map = MapOf(compilation);
            return map.TryGetValue(tree, out SemanticModel? existing)
                ? existing
                : map.GetOrAdd(tree, key => compilation.GetSemanticModel(key));
        }
    }
}
