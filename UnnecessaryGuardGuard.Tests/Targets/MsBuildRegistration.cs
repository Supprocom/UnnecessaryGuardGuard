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
    /// <summary>Registers the installed SDK's MSBuild once, before any test touches a Microsoft.Build type.</summary>
    internal static class MsBuildRegistration
    {
        private static readonly System.Threading.Lock Gate = new();

        public static void EnsureRegistered()
        {
            lock (Gate)
            {
                if (!MSBuildLocator.IsRegistered)
                {
                    MSBuildLocator.RegisterDefaults();
                }
            }
        }
    }
}
