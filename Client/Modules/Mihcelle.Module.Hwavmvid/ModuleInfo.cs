using Oqtane.Models;
using Oqtane.Modules;

namespace Mihcelle.Module.Hwavmvid
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Hwavmvid",
            Description = "Hwavmvid",
            Version = "1.0.0",
            ServerManagerType = "Mihcelle.Module.Hwavmvid.Manager.HwavmvidManager, Mihcelle.Module.Hwavmvid.Server.Oqtane",
            ReleaseVersions = "1.0.0",
            Dependencies = "Mihcelle.Module.Hwavmvid.Shared.Oqtane",
            PackageName = "Mihcelle.Module.Hwavmvid" 
        };
    }
}
