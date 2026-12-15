using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Mihcelle.Module.Hwavmvid.Migrations.EntityBuilders;
using Mihcelle.Module.Hwavmvid.Repository;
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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn("ChatMessage", "ChatMessage");
            migrationBuilder.DropColumn("ChatConnection", "ChatConnection");
            migrationBuilder.DropColumn("ChatRoom", "ChatRoom");
            migrationBuilder.DropColumn("ChatUser", "ChatUser");

            var entityBuilder = new HwavmvidEntityBuilder(migrationBuilder, ActiveDatabase);
            entityBuilder.Drop();
        }
    }
}
