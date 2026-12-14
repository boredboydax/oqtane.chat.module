using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Security;
using Oqtane.Shared;
using Mihcelle.Module.Hwavmvid.Repository;

namespace Mihcelle.Module.Hwavmvid.Services
{
    public class ServerHwavmvidService : IHwavmvidService
    {
        private readonly IHwavmvidRepository _HwavmvidRepository;
        private readonly IUserPermissions _userPermissions;
        private readonly ILogManager _logger;
        private readonly IHttpContextAccessor _accessor;
        private readonly Alias _alias;

        public ServerHwavmvidService(IHwavmvidRepository HwavmvidRepository, IUserPermissions userPermissions, ITenantManager tenantManager, ILogManager logger, IHttpContextAccessor accessor)
        {
            _HwavmvidRepository = HwavmvidRepository;
            _userPermissions = userPermissions;
            _logger = logger;
            _accessor = accessor;
            _alias = tenantManager.GetAlias();
        }

        public Task<List<Models.Hwavmvid>> GetHwavmvidsAsync(int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_HwavmvidRepository.GetHwavmvids(ModuleId).ToList());
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Get Attempt {ModuleId}", ModuleId);
                return null;
            }
        }

        public Task<Models.Hwavmvid> GetHwavmvidAsync(int HwavmvidId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_HwavmvidRepository.GetHwavmvid(HwavmvidId));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Get Attempt {HwavmvidId} {ModuleId}", HwavmvidId, ModuleId);
                return null;
            }
        }

        public Task<Models.Hwavmvid> AddHwavmvidAsync(Models.Hwavmvid Hwavmvid)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, Hwavmvid.ModuleId, PermissionNames.Edit))
            {
                Hwavmvid = _HwavmvidRepository.AddHwavmvid(Hwavmvid);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "Hwavmvid Added {Hwavmvid}", Hwavmvid);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Add Attempt {Hwavmvid}", Hwavmvid);
                Hwavmvid = null;
            }
            return Task.FromResult(Hwavmvid);
        }

        public Task<Models.Hwavmvid> UpdateHwavmvidAsync(Models.Hwavmvid Hwavmvid)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, Hwavmvid.ModuleId, PermissionNames.Edit))
            {
                Hwavmvid = _HwavmvidRepository.UpdateHwavmvid(Hwavmvid);
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "Hwavmvid Updated {Hwavmvid}", Hwavmvid);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Update Attempt {Hwavmvid}", Hwavmvid);
                Hwavmvid = null;
            }
            return Task.FromResult(Hwavmvid);
        }

        public Task DeleteHwavmvidAsync(int HwavmvidId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.Edit))
            {
                _HwavmvidRepository.DeleteHwavmvid(HwavmvidId);
                _logger.Log(LogLevel.Information, this, LogFunction.Delete, "Hwavmvid Deleted {HwavmvidId}", HwavmvidId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Delete Attempt {HwavmvidId} {ModuleId}", HwavmvidId, ModuleId);
            }
            return Task.CompletedTask;
        }
    }
}
