using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Oqtane.Modules;
using Oqtane.Models;
using Oqtane.Infrastructure;
using Oqtane.Interfaces;
using Oqtane.Enums;
using Oqtane.Repository;
using Mihcelle.Module.Hwavmvid.Repository;
using System.Threading.Tasks;

namespace Mihcelle.Module.Hwavmvid.Manager
{
    public class HwavmvidManager : MigratableModuleBase, IInstallable, IPortable, ISearchable
    {
        private readonly IHwavmvidRepository _HwavmvidRepository;
        private readonly IDBContextDependencies _DBContextDependencies;

        public HwavmvidManager(IHwavmvidRepository HwavmvidRepository, IDBContextDependencies DBContextDependencies)
        {
            _HwavmvidRepository = HwavmvidRepository;
            _DBContextDependencies = DBContextDependencies;
        }

        public bool Install(Tenant tenant, string version)
        {
            return Migrate(new HwavmvidContext(_DBContextDependencies), tenant, MigrationType.Up);
        }

        public bool Uninstall(Tenant tenant)
        {
            return Migrate(new HwavmvidContext(_DBContextDependencies), tenant, MigrationType.Down);
        }

        public string ExportModule(Oqtane.Models.Module module)
        {
            string content = "";
            List<Models.Hwavmvid> Hwavmvids = _HwavmvidRepository.GetHwavmvids(module.ModuleId).ToList();
            if (Hwavmvids != null)
            {
                content = JsonSerializer.Serialize(Hwavmvids);
            }
            return content;
        }

        public void ImportModule(Oqtane.Models.Module module, string content, string version)
        {
            List<Models.Hwavmvid> Hwavmvids = null;
            if (!string.IsNullOrEmpty(content))
            {
                Hwavmvids = JsonSerializer.Deserialize<List<Models.Hwavmvid>>(content);
            }
            if (Hwavmvids != null)
            {
                foreach(var Hwavmvid in Hwavmvids)
                {
                    _HwavmvidRepository.AddHwavmvid(new Models.Hwavmvid { ModuleId = module.ModuleId, Name = Hwavmvid.Name });
                }
            }
        }

        public Task<List<SearchContent>> GetSearchContentsAsync(PageModule pageModule, DateTime lastIndexedOn)
        {
           var searchContentList = new List<SearchContent>();

           foreach (var Hwavmvid in _HwavmvidRepository.GetHwavmvids(pageModule.ModuleId))
           {
               if (Hwavmvid.ModifiedOn >= lastIndexedOn)
               {
                   searchContentList.Add(new SearchContent
                   {
                       EntityName = "MihcelleHwavmvid",
                       EntityId = Hwavmvid.HwavmvidId.ToString(),
                       Title = Hwavmvid.Name,
                       Body = Hwavmvid.Name,
                       ContentModifiedBy = Hwavmvid.ModifiedBy,
                       ContentModifiedOn = Hwavmvid.ModifiedOn
                   });
               }
           }

           return Task.FromResult(searchContentList);
        }
    }
}
