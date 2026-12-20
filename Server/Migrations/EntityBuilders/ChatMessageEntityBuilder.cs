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
    public class ChatMessageEntityBuilder : DeletableAuditableBaseEntityBuilder<ChatMessageEntityBuilder>
    {
        private const string _entityTableName = "ChatMessage";
        private readonly PrimaryKey<ChatMessageEntityBuilder> _primaryKey = new("PK_ChatMessage", x => x.Id);
        private readonly ForeignKey<ChatMessageEntityBuilder> _foreignKey1 = new("FK_RoomId", x => x.RoomId, "ChatRoom", "Id", ReferentialAction.Cascade);
        private readonly ForeignKey<ChatMessageEntityBuilder> _foreignKey2 = new("FK_UserId", x => x.UserId, "ChatUser", "Id", ReferentialAction.Cascade);

        public ChatMessageEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_foreignKey1);
            ForeignKeys.Add(_foreignKey2);
        }

        protected override ChatMessageEntityBuilder BuildTable(ColumnsBuilder table)
        {
            Id = AddAutoIncrementColumn(table, "Id");
            RoomId = AddIntegerColumn(table, "RoomId", true);
            UserId = AddIntegerColumn(table, "UserId", true);
            Description = AddStringColumn(table, "Description", 256);
            Type = AddStringColumn(table, "Type", 500);

            AddAuditableColumns(table);
            AddDeletableColumns(table);

            return this;
        }


        public OperationBuilder<AddColumnOperation> Id { get; private set; }
        public OperationBuilder<AddColumnOperation> RoomId { get; private set; }
        public OperationBuilder<AddColumnOperation> UserId { get; private set; }
        public OperationBuilder<AddColumnOperation> Description { get; private set; }
        public OperationBuilder<AddColumnOperation> Type { get; private set; }


    }
}
