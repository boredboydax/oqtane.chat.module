using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Oqtane.Shared;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Mihcelle.Module.Hwavmvid.Services;
using Oqtane.Controllers;
using System.Net;
using System.Threading.Tasks;

namespace Mihcelle.Module.Hwavmvid.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class HwavmvidController : ModuleControllerBase
    {
        private readonly IHwavmvidService _HwavmvidService;

        public HwavmvidController(IHwavmvidService HwavmvidService, ILogManager logger, IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _HwavmvidService = HwavmvidService;
        }

        // GET: api/<controller>?moduleid=x
        [HttpGet]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<IEnumerable<Models.Hwavmvid>> Get(string moduleid)
        {
            int ModuleId;
            if (int.TryParse(moduleid, out ModuleId) && IsAuthorizedEntityId(EntityNames.Module, ModuleId))
            {
                return await _HwavmvidService.GetHwavmvidsAsync(ModuleId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Get Attempt {ModuleId}", moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // GET api/<controller>/5
        [HttpGet("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<Models.Hwavmvid> Get(int id, int moduleid)
        {
            Models.Hwavmvid Hwavmvid = await _HwavmvidService.GetHwavmvidAsync(id, moduleid);
            if (Hwavmvid != null && IsAuthorizedEntityId(EntityNames.Module, Hwavmvid.ModuleId))
            {
                return Hwavmvid;
            }
            else
            { 
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Get Attempt {HwavmvidId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // POST api/<controller>
        [HttpPost]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Models.Hwavmvid> Post([FromBody] Models.Hwavmvid Hwavmvid)
        {
            if (ModelState.IsValid && IsAuthorizedEntityId(EntityNames.Module, Hwavmvid.ModuleId))
            {
                Hwavmvid = await _HwavmvidService.AddHwavmvidAsync(Hwavmvid);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Post Attempt {Hwavmvid}", Hwavmvid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                Hwavmvid = null;
            }
            return Hwavmvid;
        }

        // PUT api/<controller>/5
        [HttpPut("{id}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Models.Hwavmvid> Put(int id, [FromBody] Models.Hwavmvid Hwavmvid)
        {
            if (ModelState.IsValid && Hwavmvid.HwavmvidId == id && IsAuthorizedEntityId(EntityNames.Module, Hwavmvid.ModuleId))
            {
                Hwavmvid = await _HwavmvidService.UpdateHwavmvidAsync(Hwavmvid);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Put Attempt {Hwavmvid}", Hwavmvid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                Hwavmvid = null;
            }
            return Hwavmvid;
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task Delete(int id, int moduleid)
        {
            Models.Hwavmvid Hwavmvid = await _HwavmvidService.GetHwavmvidAsync(id, moduleid);
            if (Hwavmvid != null && IsAuthorizedEntityId(EntityNames.Module, Hwavmvid.ModuleId))
            {
                await _HwavmvidService.DeleteHwavmvidAsync(id, Hwavmvid.ModuleId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Hwavmvid Delete Attempt {HwavmvidId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            }
        }
    }
}
