using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddGeneralMedicalItemMastersAndUnitCostComponentCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "public",
                table: "MstUnitCostComponent",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            // Kolom kode dibuat NULL dulu: baris Komponen UC yang sudah ada harus diberi kode UCC-RSMMC-nnnnn
            // sebelum kolom dikunci NOT NULL dan index uniknya dibuat. Bila langsung NOT NULL dengan nilai awal "",
            // dua baris lama atau lebih sama-sama "" dan CREATE UNIQUE INDEX gagal (SQLSTATE 23505).
            migrationBuilder.AddColumn<string>(
                name: "UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            // Isi kode baris lama (urut tanggal pembuatan) dan naikkan pencacah deret MST_UNIT_COST_COMPONENT_ITEM
            // supaya nomor berikutnya dari aplikasi tidak bentrok. Aman-ulang; tidak melakukan apa pun bila tidak ada baris.
            migrationBuilder.Sql(@"DO $$
DECLARE
    v_start bigint;
    v_last  bigint;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM ""public"".""MstUnitCostComponent"" WHERE ""UnitCostComponentCode"" IS NULL) THEN
        RETURN;
    END IF;

    SELECT COALESCE(MAX(""CurrentValue""), 0) INTO v_start
    FROM ""public"".""NumNumberSeries""
    WHERE ""SequenceKey"" = 'MST_UNIT_COST_COMPONENT_ITEM' AND ""ScopeKey"" = 'GLOBAL';

    WITH numbered AS (
        SELECT ""Id"", v_start + ROW_NUMBER() OVER (ORDER BY ""CreateDateTime"", ""Id"") AS n
        FROM ""public"".""MstUnitCostComponent""
        WHERE ""UnitCostComponentCode"" IS NULL
    )
    UPDATE ""public"".""MstUnitCostComponent"" AS c
    SET ""UnitCostComponentCode"" = 'UCC-RSMMC-' || LPAD(numbered.n::text, 5, '0')
    FROM numbered
    WHERE c.""Id"" = numbered.""Id"";

    SELECT MAX(SUBSTRING(""UnitCostComponentCode"" FROM '[0-9]+$')::bigint) INTO v_last
    FROM ""public"".""MstUnitCostComponent""
    WHERE ""UnitCostComponentCode"" ~ '^UCC-RSMMC-[0-9]+$';

    IF EXISTS (
        SELECT 1 FROM ""public"".""NumNumberSeries""
        WHERE ""SequenceKey"" = 'MST_UNIT_COST_COMPONENT_ITEM' AND ""ScopeKey"" = 'GLOBAL'
    ) THEN
        UPDATE ""public"".""NumNumberSeries""
        SET ""CurrentValue"" = GREATEST(""CurrentValue"", v_last),
            ""LastAllocatedAt"" = now()
        WHERE ""SequenceKey"" = 'MST_UNIT_COST_COMPONENT_ITEM' AND ""ScopeKey"" = 'GLOBAL';
    ELSE
        INSERT INTO ""public"".""NumNumberSeries""
            (""Id"", ""SequenceKey"", ""ScopeKey"", ""ResetPolicy"", ""CurrentValue"", ""LastAllocatedAt"",
             ""CreateDateTime"", ""CreateBy"", ""UpdateDateTime"", ""UpdateBy"", ""DeleteDateTime"", ""DeleteBy"",
             ""CancelDateTime"", ""CancelBy"", ""IsCancel"", ""IsDelete"")
        VALUES
            (gen_random_uuid(), 'MST_UNIT_COST_COMPONENT_ITEM', 'GLOBAL', 'NEVER', v_last, now(),
             now(), '00000000-0000-0000-0000-000000000000', NULL, '00000000-0000-0000-0000-000000000000', NULL, '00000000-0000-0000-0000-000000000000',
             NULL, '00000000-0000-0000-0000-000000000000', false, false);
    END IF;
END $$;");

            migrationBuilder.AlterColumn<string>(
                name: "UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "MstGeneralItemCategory",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CategoryName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelBy = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCancel = table.Column<bool>(type: "boolean", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MstGeneralItemCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MstMedicalItemCategory",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CategoryName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelBy = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCancel = table.Column<bool>(type: "boolean", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MstMedicalItemCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MstGeneralItem",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemCategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ItemName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    BaseUnitMeasurementId = table.Column<Guid>(type: "uuid", nullable: false),
                    BrandName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ManufacturerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ItemSpecification = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ItemSize = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsExpiryDateTracked = table.Column<bool>(type: "boolean", nullable: false),
                    StorageInstruction = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelBy = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCancel = table.Column<bool>(type: "boolean", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MstGeneralItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MstGeneralItem_MstGeneralItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalSchema: "public",
                        principalTable: "MstGeneralItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MstGeneralItem_MstManufacturer_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalSchema: "public",
                        principalTable: "MstManufacturer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MstGeneralItem_MstMeasurement_BaseUnitMeasurementId",
                        column: x => x.BaseUnitMeasurementId,
                        principalSchema: "public",
                        principalTable: "MstMeasurement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MstMedicalItem",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemCategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ItemName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    BaseUnitMeasurementId = table.Column<Guid>(type: "uuid", nullable: false),
                    BrandName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ManufacturerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ItemSpecification = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ItemSize = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DistributionPermitNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SterilityStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    ReuseType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    MaxUsageCount = table.Column<int>(type: "integer", nullable: true),
                    IsBatchTracked = table.Column<bool>(type: "boolean", nullable: false),
                    IsExpiryDateTracked = table.Column<bool>(type: "boolean", nullable: false),
                    StorageInstruction = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelBy = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCancel = table.Column<bool>(type: "boolean", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MstMedicalItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MstMedicalItem_MstManufacturer_ManufacturerId",
                        column: x => x.ManufacturerId,
                        principalSchema: "public",
                        principalTable: "MstManufacturer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MstMedicalItem_MstMeasurement_BaseUnitMeasurementId",
                        column: x => x.BaseUnitMeasurementId,
                        principalSchema: "public",
                        principalTable: "MstMeasurement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MstMedicalItem_MstMedicalItemCategory_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalSchema: "public",
                        principalTable: "MstMedicalItemCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent",
                column: "UnitCostComponentCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneralItem_BaseUnitMeasurementId",
                schema: "public",
                table: "MstGeneralItem",
                column: "BaseUnitMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneralItem_IsActive_ItemName",
                schema: "public",
                table: "MstGeneralItem",
                columns: new[] { "IsActive", "ItemName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneralItem_ItemCategoryId",
                schema: "public",
                table: "MstGeneralItem",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneralItem_ItemCode",
                schema: "public",
                table: "MstGeneralItem",
                column: "ItemCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneralItem_ManufacturerId",
                schema: "public",
                table: "MstGeneralItem",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneralItemCategory_CategoryCode",
                schema: "public",
                table: "MstGeneralItemCategory",
                column: "CategoryCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneralItemCategory_IsActive_CategoryName",
                schema: "public",
                table: "MstGeneralItemCategory",
                columns: new[] { "IsActive", "CategoryName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalItem_BaseUnitMeasurementId",
                schema: "public",
                table: "MstMedicalItem",
                column: "BaseUnitMeasurementId");

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalItem_IsActive_ItemName",
                schema: "public",
                table: "MstMedicalItem",
                columns: new[] { "IsActive", "ItemName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalItem_ItemCategoryId",
                schema: "public",
                table: "MstMedicalItem",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalItem_ItemCode",
                schema: "public",
                table: "MstMedicalItem",
                column: "ItemCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalItem_ManufacturerId",
                schema: "public",
                table: "MstMedicalItem",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalItemCategory_CategoryCode",
                schema: "public",
                table: "MstMedicalItemCategory",
                column: "CategoryCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalItemCategory_IsActive_CategoryName",
                schema: "public",
                table: "MstMedicalItemCategory",
                columns: new[] { "IsActive", "CategoryName" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MstGeneralItem",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstMedicalItem",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstGeneralItemCategory",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstMedicalItemCategory",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_MstUnitCostComponent_UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropColumn(
                name: "UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent");
        }
    }
}
