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
    public class ChatUserEntityBuilder : DeletableAuditableBaseEntityBuilder<ChatUserEntityBuilder>
    {
        private const string _entityTableName = "ChatUser";
        private readonly PrimaryKey<ChatUserEntityBuilder> _primaryKey = new("PK_ChatUser", x => x.Id);
        private readonly ForeignKey<ChatUserEntityBuilder> _foreignKey1 = new("FK_FrameworkUserId", x => x.FrameworkUserId, "User", "UserId", ReferentialAction.Cascade);
        private readonly ForeignKey<ChatUserEntityBuilder> _foreignKey2 = new("FK_Room_Id", x => x.RoomId, "ChatRoom", "Id", ReferentialAction.Cascade);

        public ChatUserEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_foreignKey1);
            ForeignKeys.Add(_foreignKey2);
        }

        protected override ChatUserEntityBuilder BuildTable(ColumnsBuilder table)
        {
            Id = AddAutoIncrementColumn(table, "Id");
            FrameworkUserId = AddIntegerColumn(table, "FrameworkUserId", true);
            RoomId = AddIntegerColumn(table, "RoomId", true);
            DisplayName = AddStringColumn(table, "DisplayName", 256);
            UserType = AddStringColumn(table, "UserType", 500);

            AddAuditableColumns(table);
            AddDeletableColumns(table);

            return this;
        }


        public OperationBuilder<AddColumnOperation> Id { get; private set; }
        public OperationBuilder<AddColumnOperation> FrameworkUserId { get; private set; }
        public OperationBuilder<AddColumnOperation> RoomId { get; private set; }
        public OperationBuilder<AddColumnOperation> DisplayName { get; private set; }
        public OperationBuilder<AddColumnOperation> UserType { get; private set; }


    }
}
