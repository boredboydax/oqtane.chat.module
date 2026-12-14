using Microsoft.AspNetCore.Builder; 
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Oqtane.Infrastructure;
using Mihcelle.Module.Hwavmvid.Repository;
using Mihcelle.Module.Hwavmvid.Services;

namespace Mihcelle.Module.Hwavmvid.Startup
{
    public class ServerStartup : IServerStartup
    {
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // not implemented
        }

        public void ConfigureMvc(IMvcBuilder mvcBuilder)
        {
            // not implemented
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IHwavmvidService, ServerHwavmvidService>();
            services.AddDbContextFactory<HwavmvidContext>(opt => { }, ServiceLifetime.Transient);
        }
    }
}
