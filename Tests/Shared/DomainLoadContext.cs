//
// Copyright (c) 2012-2026 Antmicro
//
// This file is licensed under the MIT License.
// Full license text is available in the LICENSE file.

using System.Runtime.Loader;
using System.Reflection;
using System.IO;

namespace Antmicro.Migrant.Tests.Shared
{
    public class DomainLoadContext : AssemblyLoadContext
    {
        public DomainLoadContext(string name, string domainPath) : base(name, isCollectible: true)
        {
            this.domainPath = domainPath;
        }

        protected override Assembly Load(AssemblyName assemblyName)
        {
            // Prioritize assemblies located in domainPath over 'default' ones.
            var assemblyPath = Path.Combine(domainPath, $"{assemblyName.Name}.dll");
            if (File.Exists(assemblyPath))
            {
                return LoadFromFileCopy(assemblyPath);
            }

            // Missing assemblies will be searched for by a 'standard' runtime load.
            return null;
        }

        // Windows keeps a file loaded by path locked until its context is garbage collected, some time after `Unload`.
        // Loading a copy in memory leaves the file free, so the domain's folder can be deleted right after `Unload`.
        public Assembly LoadFromFileCopy(string path)
        {
            using var file = File.OpenRead(path);
            return LoadFromStream(file);
        }

        private readonly string domainPath;
    }
}
