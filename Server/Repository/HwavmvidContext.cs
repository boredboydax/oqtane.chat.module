using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Oqtane.Modules;
using Oqtane.Repository;
using Oqtane.Infrastructure;
using Oqtane.Repository.Databases.Interfaces;
using Mihcelle.Module.Hwavmvid.Models;

namespace Mihcelle.Module.Hwavmvid.Repository
{
    public class HwavmvidContext : DBContextBase, ITransientService, IMultiDatabase
    {
        public virtual DbSet<Models.Hwavmvid> Hwavmvid { get; set; }
        public virtual DbSet<ChatUser> ChatUsers { get; set; }
        public virtual DbSet<ChatRoom> ChatRooms { get; set; }
        public virtual DbSet<ChatConnection> ChatConnections { get; set; }
        public virtual DbSet<ChatMessage> ChatMessages { get; set; }



        public HwavmvidContext(IDBContextDependencies DBContextDependencies) : base(DBContextDependencies)
        {
            // ContextBase handles multi-tenant database connections
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Models.Hwavmvid>().ToTable(ActiveDatabase.RewriteName("MihcelleHwavmvid"));
        }
    }
}
