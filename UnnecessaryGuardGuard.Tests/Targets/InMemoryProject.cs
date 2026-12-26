using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Build.Construction;
using Microsoft.Build.Evaluation;
using Microsoft.Build.Execution;
using Microsoft.Build.Framework;
using Microsoft.Build.Locator;

namespace UnnecessaryGuardGuard.Tests.Targets
{
    /// <summary>
    /// Builds the repo's targets file inside an in-memory project. The SDK targets the file hooks into are replaced by
    /// stubs with the same names and ordering: CoreCompile, GenerateMSBuildEditorConfigFile (before CoreCompile),
    /// GenerateMSBuildEditorConfigFileShouldRun and GenerateMSBuildEditorConfigFileCore (which records what it saw).
    /// </summary>
    internal sealed class InMemoryProject
    {
        private static readonly System.Threading.Lock BuildLock = new();
        private readonly ProjectRootElement _root;
        private readonly ProjectTargetElement _resolve;

        public InMemoryProject(ProjectCollection collection, string name)
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ugg-targets-" + Guid.NewGuid().ToString("N"), name + ".csproj");
            _root = ProjectRootElement.Create(Path, collection);
            _resolve = _root.AddTarget("ResolveAssemblyReferences");
            var core = _root.AddTarget("CoreCompile");
            core.DependsOnTargets = "GenerateMSBuildEditorConfigFile";
            var editor = _root.AddTarget("GenerateMSBuildEditorConfigFile");
            editor.BeforeTargets = "CoreCompile";
            editor.DependsOnTargets = "GenerateMSBuildEditorConfigFileShouldRun;GenerateMSBuildEditorConfigFileCore";
            _root.AddTarget("GenerateMSBuildEditorConfigFileShouldRun");
            var seen = _root.AddTarget("GenerateMSBuildEditorConfigFileCore");
            seen.AddPropertyGroup().AddProperty("SeenProjectReferences", "$(UnnecessaryGuardGuardProjectReferences)");
            seen.AddItemGroup().AddItem("SeenCompile", "@(Compile)");
        }

        public string Path { get; }

        public InMemoryProject Property(string name, string value)
        {
            _root.AddProperty(name, value);
            return this;
        }

        public InMemoryProject Item(string type, string include, params (string Name, string Value)[] metadata)
        {
            var item = _root.AddItem(type, include);
            foreach (var (name, value) in metadata)
            {
                item.AddMetadata(name, value);
            }

            return this;
        }

        /// <summary>A reference the stubbed ResolveAssemblyReferences reports, with the given ReferenceSourceTarget.</summary>
        public InMemoryProject Reference(string path, string? referenceSourceTarget)
        {
            var item = _resolve.AddItemGroup().AddItem("ReferencePath", path);
            if (referenceSourceTarget is not null)
            {
                item.AddMetadata("ReferenceSourceTarget", referenceSourceTarget);
            }

            return this;
        }

        /// <summary>Imports the repo's targets file (copied beside the tests) last, as a package's build asset would be.</summary>
        public InMemoryProject ImportTargets()
        {
            _root.AddImport(System.IO.Path.Combine(AppContext.BaseDirectory, "Targets", "UnnecessaryGuardGuard.targets"));
            return this;
        }

        public BuildOutcome Build(ProjectCollection collection, params string[] targets)
        {
            var instance = new ProjectInstance(_root, new Dictionary<string, string>(StringComparer.Ordinal), null, collection);
            var collector = new ErrorCollector();
            lock (BuildLock)
            {
                var success = instance.Build(targets, new ILogger[] { collector });
                return new BuildOutcome(success, collector.Errors, collector.Warnings, instance);
            }
        }
    }
}
