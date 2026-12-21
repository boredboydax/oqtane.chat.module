using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Mihcelle.Module.Hwavmvid.Migrations.EntityBuilders;
using Mihcelle.Module.Hwavmvid.Repository;
using Mihcelle.Module.Hwavmvid.Server.Migrations.EntityBuilders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;
using System;

namespace Mihcelle.Module.Hwavmvid.Migrations
{
    [DbContext(typeof(HwavmvidContext))]
    [Migration("Mihcelle.Module.Hwavmvid.01.00.00.00")]
    public class InitializeModule : MultiDatabaseMigration
    {
        public InitializeModule(IDatabase database) : base(database)
        {
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var entityBuilder = new HwavmvidEntityBuilder(migrationBuilder, ActiveDatabase);
            entityBuilder.Create();

            var chatuserBuilder = new ChatUserEntityBuilder(migrationBuilder, ActiveDatabase);
            chatuserBuilder.Create();
            
            var chatroomBuilder = new ChatRoomEntityBuilder(migrationBuilder, ActiveDatabase);
            chatroomBuilder.Create();
            
            var chatconnectionBuilder = new ChatConnectionEntityBuilder(migrationBuilder, ActiveDatabase);
            chatconnectionBuilder.Create();
            
            var chatmessageBuilder = new ChatMessageEntityBuilder(migrationBuilder, ActiveDatabase);
            chatmessageBuilder.Create();
            
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

            var entityBuilder = new HwavmvidEntityBuilder(migrationBuilder, ActiveDatabase);
            entityBuilder.Drop();
        }
    }
}
