using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using Oqtane.Modules;

namespace Mihcelle.Module.Hwavmvid.Repository
{
    public interface IHwavmvidRepository
    {
        IEnumerable<Models.Hwavmvid> GetHwavmvids(int ModuleId);
        Models.Hwavmvid GetHwavmvid(int HwavmvidId);
        Models.Hwavmvid GetHwavmvid(int HwavmvidId, bool tracking);
        Models.Hwavmvid AddHwavmvid(Models.Hwavmvid Hwavmvid);
        Models.Hwavmvid UpdateHwavmvid(Models.Hwavmvid Hwavmvid);
        void DeleteHwavmvid(int HwavmvidId);
    }

    public class HwavmvidRepository : IHwavmvidRepository, ITransientService
    {
        private readonly IDbContextFactory<HwavmvidContext> _factory;

        public HwavmvidRepository(IDbContextFactory<HwavmvidContext> factory)
        {
            _factory = factory;
        }

        public IEnumerable<Models.Hwavmvid> GetHwavmvids(int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            return db.Hwavmvid.Where(item => item.ModuleId == ModuleId).ToList();
        }

        public Models.Hwavmvid GetHwavmvid(int HwavmvidId)
        {
            return GetHwavmvid(HwavmvidId, true);
        }

        public Models.Hwavmvid GetHwavmvid(int HwavmvidId, bool tracking)
        {
            using var db = _factory.CreateDbContext();
            if (tracking)
            {
                return db.Hwavmvid.Find(HwavmvidId);
            }
            else
            {
                return db.Hwavmvid.AsNoTracking().FirstOrDefault(item => item.HwavmvidId == HwavmvidId);
            }
        }

        public Models.Hwavmvid AddHwavmvid(Models.Hwavmvid Hwavmvid)
        {
            using var db = _factory.CreateDbContext();
            db.Hwavmvid.Add(Hwavmvid);
            db.SaveChanges();
            return Hwavmvid;
        }

        public Models.Hwavmvid UpdateHwavmvid(Models.Hwavmvid Hwavmvid)
        {
            using var db = _factory.CreateDbContext();
            db.Entry(Hwavmvid).State = EntityState.Modified;
            db.SaveChanges();
            return Hwavmvid;
        }

        public void DeleteHwavmvid(int HwavmvidId)
        {
            using var db = _factory.CreateDbContext();
            Models.Hwavmvid Hwavmvid = db.Hwavmvid.Find(HwavmvidId);
            db.Hwavmvid.Remove(Hwavmvid);
            db.SaveChanges();
        }
    }
}
