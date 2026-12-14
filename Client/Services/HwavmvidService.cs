using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Oqtane.Services;
using Oqtane.Shared;

namespace Mihcelle.Module.Hwavmvid.Services
{
    public interface IHwavmvidService 
    {
        Task<List<Models.Hwavmvid>> GetHwavmvidsAsync(int ModuleId);

        Task<Models.Hwavmvid> GetHwavmvidAsync(int HwavmvidId, int ModuleId);

        Task<Models.Hwavmvid> AddHwavmvidAsync(Models.Hwavmvid Hwavmvid);

        Task<Models.Hwavmvid> UpdateHwavmvidAsync(Models.Hwavmvid Hwavmvid);

        Task DeleteHwavmvidAsync(int HwavmvidId, int ModuleId);
    }

    public class HwavmvidService : ServiceBase, IHwavmvidService
    {
        public HwavmvidService(HttpClient http, SiteState siteState) : base(http, siteState) { }

        private string Apiurl => CreateApiUrl("Hwavmvid");

        public async Task<List<Models.Hwavmvid>> GetHwavmvidsAsync(int ModuleId)
        {
            List<Models.Hwavmvid> Hwavmvids = await GetJsonAsync<List<Models.Hwavmvid>>(CreateAuthorizationPolicyUrl($"{Apiurl}?moduleid={ModuleId}", EntityNames.Module, ModuleId), Enumerable.Empty<Models.Hwavmvid>().ToList());
            return Hwavmvids.OrderBy(item => item.Name).ToList();
        }

        public async Task<Models.Hwavmvid> GetHwavmvidAsync(int HwavmvidId, int ModuleId)
        {
            return await GetJsonAsync<Models.Hwavmvid>(CreateAuthorizationPolicyUrl($"{Apiurl}/{HwavmvidId}/{ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task<Models.Hwavmvid> AddHwavmvidAsync(Models.Hwavmvid Hwavmvid)
        {
            return await PostJsonAsync<Models.Hwavmvid>(CreateAuthorizationPolicyUrl($"{Apiurl}", EntityNames.Module, Hwavmvid.ModuleId), Hwavmvid);
        }

        public async Task<Models.Hwavmvid> UpdateHwavmvidAsync(Models.Hwavmvid Hwavmvid)
        {
            return await PutJsonAsync<Models.Hwavmvid>(CreateAuthorizationPolicyUrl($"{Apiurl}/{Hwavmvid.HwavmvidId}", EntityNames.Module, Hwavmvid.ModuleId), Hwavmvid);
        }

        public async Task DeleteHwavmvidAsync(int HwavmvidId, int ModuleId)
        {
            await DeleteAsync(CreateAuthorizationPolicyUrl($"{Apiurl}/{HwavmvidId}/{ModuleId}", EntityNames.Module, ModuleId));
        }
    }
}
