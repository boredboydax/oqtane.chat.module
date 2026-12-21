using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace Mihcelle.Module.Hwavmvid.Server.Migrations.EntityBuilders
{
    public class ChatRoomEntityBuilder : DeletableAuditableBaseEntityBuilder<ChatRoomEntityBuilder>
    {
        private const string _entityTableName = "ChatRoom";
        private readonly PrimaryKey<ChatRoomEntityBuilder> _primaryKey = new("PK_ChatRoom", x => x.Id);
        private readonly ForeignKey<ChatRoomEntityBuilder> _foreignKey1 = new("FK_ModuleId", x => x.ModuleId, "Module", "ModuleId", ReferentialAction.Cascade);
        //private readonly ForeignKey<ChatRoomEntityBuilder> _foreignKey2 = new("FK_RoomId", x => x.Id, "ChatUser", "RoomId", ReferentialAction.Cascade);


        public ChatRoomEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_foreignKey1);
            //ForeignKeys.Add(_foreignKey2);
        }

        protected override ChatRoomEntityBuilder BuildTable(ColumnsBuilder table)
        {
            Id = AddAutoIncrementColumn(table, "Id");
            ModuleId = AddIntegerColumn(table, "ModuleId", true);
            Title = AddStringColumn(table, "Title", 256);
            Description = AddStringColumn(table, "Description", 256);
            BackgroundColor = AddStringColumn(table, "BackgroundColor", 256);
            ImageUrl = AddIntegerColumn(table, "ImageUrl", true);
            Type = AddDateTimeColumn(table, "Type", true);
            Status = AddStringColumn(table, "Status", 50);
            CreatorId = AddIntegerColumn(table, "CreatorId", true);

            AddAuditableColumns(table);
            AddDeletableColumns(table);

            return this;
        }

        public OperationBuilder<AddColumnOperation> Id { get; private set; }
        public OperationBuilder<AddColumnOperation> ModuleId { get; private set; }
        public OperationBuilder<AddColumnOperation> Title { get; private set; }
        public OperationBuilder<AddColumnOperation> Description { get; private set; }
        public OperationBuilder<AddColumnOperation> BackgroundColor { get; private set; }
        public OperationBuilder<AddColumnOperation> ImageUrl { get; private set; }
        public OperationBuilder<AddColumnOperation> Type { get; private set; }
        public OperationBuilder<AddColumnOperation> Status { get; private set; }
        public OperationBuilder<AddColumnOperation> CreatorId { get; private set; }

    }
}
