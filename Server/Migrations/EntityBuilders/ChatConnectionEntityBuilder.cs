using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;
using System.Net;

namespace Mihcelle.Module.Hwavmvid.Server.Migrations.EntityBuilders
{
    public class ChatConnectionEntityBuilder : DeletableAuditableBaseEntityBuilder<ChatConnectionEntityBuilder>
    {
        private const string _entityTableName = "ChatConnection";
        private readonly PrimaryKey<ChatConnectionEntityBuilder> _primaryKey = new("PK_ChatConnection", x => x.Id);
        //private readonly ForeignKey<ChatConnectionEntityBuilder> _foreignKey1 = new("ChatConnection_ChatUser", x => x.ChatUserId, "ChatUser", "Id", ReferentialAction.Cascade);

        public ChatConnectionEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            //ForeignKeys.Add(_foreignKey1);
        }

        protected override ChatConnectionEntityBuilder BuildTable(ColumnsBuilder table)
        {
            Id = AddAutoIncrementColumn(table, "Id");
            ChatUserId = AddIntegerColumn(table, "ChatUserId", true);
            ConnectionId = AddStringColumn(table, "ConnectionId", 256);
            UserAgent = AddStringColumn(table, "UserAgent", 256);
            IpAddress = AddStringColumn(table, "IpAddress", 256);
            Status = AddStringColumn(table, "Status", 256);

            AddAuditableColumns(table);
            AddDeletableColumns(table);

            return this;
        }


        public OperationBuilder<AddColumnOperation> Id { get; private set; }
        public OperationBuilder<AddColumnOperation> ChatUserId { get; private set; }
        public OperationBuilder<AddColumnOperation> ConnectionId { get; private set; }
        public OperationBuilder<AddColumnOperation> UserAgent { get; private set; }
        public OperationBuilder<AddColumnOperation> IpAddress { get; private set; }
        public OperationBuilder<AddColumnOperation> Status { get; private set; }


    }
}
