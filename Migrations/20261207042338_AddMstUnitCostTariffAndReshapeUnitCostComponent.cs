using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddMstUnitCostTariffAndReshapeUnitCostComponent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MstUnitCostComponent_CreateDateTime",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropIndex(
                name: "IX_MstUnitCostComponent_IsActive_UnitCostComponentName",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropIndex(
                name: "IX_MstUnitCostComponent_UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropIndex(
                name: "IX_MstUnitCostComponent_UnitCostComponentName",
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

            migrationBuilder.AddColumn<decimal>(
                name: "UnitCostComponentRate",
                schema: "public",
                table: "MstUnitCostComponent",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "UnitCostTariffId",
                schema: "public",
                table: "MstUnitCostComponent",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "MstUnitCostTariff",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitCostTariffCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ProcedureId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitCostAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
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
                    table.PrimaryKey("PK_MstUnitCostTariff", x => x.Id);
                    table.CheckConstraint("CK_MstUnitCostTariff_UnitCostAmount_NonNegative", "\"UnitCostAmount\" >= 0");
                    table.ForeignKey(
                        name: "FK_MstUnitCostTariff_MstProcedure_ProcedureId",
                        column: x => x.ProcedureId,
                        principalSchema: "public",
                        principalTable: "MstProcedure",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_UnitCostTariffId_IsActive",
                schema: "public",
                table: "MstUnitCostComponent",
                columns: new[] { "UnitCostTariffId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_UnitCostTariffId_UnitCostComponentName",
                schema: "public",
                table: "MstUnitCostComponent",
                columns: new[] { "UnitCostTariffId", "UnitCostComponentName" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MstUnitCostComponent_UnitCostComponentRate_NonNegative",
                schema: "public",
                table: "MstUnitCostComponent",
                sql: "\"UnitCostComponentRate\" >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostTariff_CreateDateTime",
                schema: "public",
                table: "MstUnitCostTariff",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostTariff_IsActive",
                schema: "public",
                table: "MstUnitCostTariff",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostTariff_ProcedureId",
                schema: "public",
                table: "MstUnitCostTariff",
                column: "ProcedureId",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostTariff_UnitCostTariffCode",
                schema: "public",
                table: "MstUnitCostTariff",
                column: "UnitCostTariffCode",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MstUnitCostComponent_MstUnitCostTariff_UnitCostTariffId",
                schema: "public",
                table: "MstUnitCostComponent",
                column: "UnitCostTariffId",
                principalSchema: "public",
                principalTable: "MstUnitCostTariff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MstUnitCostComponent_MstUnitCostTariff_UnitCostTariffId",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropTable(
                name: "MstUnitCostTariff",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_MstUnitCostComponent_UnitCostTariffId_IsActive",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropIndex(
                name: "IX_MstUnitCostComponent_UnitCostTariffId_UnitCostComponentName",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MstUnitCostComponent_UnitCostComponentRate_NonNegative",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropColumn(
                name: "UnitCostComponentRate",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.DropColumn(
                name: "UnitCostTariffId",
                schema: "public",
                table: "MstUnitCostComponent");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "public",
                table: "MstUnitCostComponent",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_CreateDateTime",
                schema: "public",
                table: "MstUnitCostComponent",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_IsActive_UnitCostComponentName",
                schema: "public",
                table: "MstUnitCostComponent",
                columns: new[] { "IsActive", "UnitCostComponentName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent",
                column: "UnitCostComponentCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_UnitCostComponentName",
                schema: "public",
                table: "MstUnitCostComponent",
                column: "UnitCostComponentName",
                unique: true,
                filter: "\"IsDelete\" = false");
        }
    }
}
