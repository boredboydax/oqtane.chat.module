using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Mihcelle.Module.Hwavmvid.Models;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Modules;
using Oqtane.Repository;
using Oqtane.Repository.Databases.Interfaces;
using System.Reflection.Emit;

namespace Mihcelle.Module.Hwavmvid.Repository
{
    public class HwavmvidContext : DBContextBase, ITransientService, IMultiDatabase
    {
        public virtual DbSet<Models.Hwavmvid> Hwavmvid { get; set; }
        public virtual DbSet<ChatUser> ChatUser { get; set; }
        /*
        public virtual DbSet<ChatRoom> ChatRooms { get; set; }
        public virtual DbSet<ChatConnection> ChatConnections { get; set; }
        public virtual DbSet<ChatMessage> ChatMessages { get; set; }
        */


        public HwavmvidContext(IDBContextDependencies DBContextDependencies) : base(DBContextDependencies)
        {
            // ContextBase handles multi-tenant database connections
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            /*
            builder.Entity<User>().ToTable<User>("User");
            builder.Entity<ChatUser>().HasBaseType<User>().ToTable<ChatUser>("ChatUser");
                        
            builder.Entity<ChatUser>()
                .HasOne(user => user.Room)
                .WithMany(room => room.Users)
                .HasForeignKey(user => user.RoomId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ChatUser>()
                .HasMany(user => user.Connections)
                .WithOne(connection => connection.User)
                .HasForeignKey(connection => connection.ChatUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ChatRoom>()
                .HasMany(room => room.Messages)
                .WithOne(message => message.Room)
                .HasForeignKey(user => user.RoomId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ChatUser>()
                .HasMany(user => user.Messages)
                .WithOne(message => message.User)
                .HasForeignKey(user => user.UserId)
                .OnDelete(DeleteBehavior.NoAction);
            */



            builder.Entity<Models.Hwavmvid>().ToTable(ActiveDatabase.RewriteName("MihcelleHwavmvid"));
        }
    }
}
