using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Oqtane.Services;
using Mihcelle.Module.Hwavmvid.Services;

namespace Mihcelle.Module.Hwavmvid.Startup
{
    public class ClientStartup : IClientStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            if (!services.Any(s => s.ServiceType == typeof(IHwavmvidService)))
            {
                services.AddScoped<IHwavmvidService, HwavmvidService>();
            }
        }
    }
}
