using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Oqtane.Databases.Interfaces;
using Oqtane.Migrations;
using Oqtane.Migrations.EntityBuilders;

namespace Mihcelle.Module.Hwavmvid.Migrations.EntityBuilders
{
    public class HwavmvidEntityBuilder : AuditableBaseEntityBuilder<HwavmvidEntityBuilder>
    {
        private const string _entityTableName = "MihcelleHwavmvid";
        private readonly PrimaryKey<HwavmvidEntityBuilder> _primaryKey = new("PK_MihcelleHwavmvid", x => x.HwavmvidId);
        private readonly ForeignKey<HwavmvidEntityBuilder> _moduleForeignKey = new("FK_MihcelleHwavmvid_Module", x => x.ModuleId, "Module", "ModuleId", ReferentialAction.Cascade);

        public HwavmvidEntityBuilder(MigrationBuilder migrationBuilder, IDatabase database) : base(migrationBuilder, database)
        {
            EntityTableName = _entityTableName;
            PrimaryKey = _primaryKey;
            ForeignKeys.Add(_moduleForeignKey);
        }

        protected override HwavmvidEntityBuilder BuildTable(ColumnsBuilder table)
        {
            HwavmvidId = AddAutoIncrementColumn(table,"HwavmvidId");
            ModuleId = AddIntegerColumn(table,"ModuleId");
            Name = AddMaxStringColumn(table,"Name");
            AddAuditableColumns(table);
            return this;
        }

        public OperationBuilder<AddColumnOperation> HwavmvidId { get; set; }
        public OperationBuilder<AddColumnOperation> ModuleId { get; set; }
        public OperationBuilder<AddColumnOperation> Name { get; set; }
    }
}
